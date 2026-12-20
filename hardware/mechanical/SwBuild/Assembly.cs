using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

namespace SwBuild;

/// <summary>
/// Builds every part, assembles them (all modelled in one frame, so every component sits at the
/// origin), runs interference detection, and adds an exploded view that lifts the casting straight
/// up off the base. Saves out/sldprt/fixture.SLDASM and leaves it open for review.
/// </summary>
static class Assembly
{
    /// <summary>Height the casting is lifted to in the exploded view, mm.</summary>
    const double Lift = 150;

    public static int Build(SldWorks app, Layout L, string outDir, bool probe)
    {
        string sldprt = Path.Combine(outDir, "sldprt");
        CloseLeftovers(app, sldprt);
        SelfTest(app);

        var defs = Parts.All(L).ToList();
        if (probe)   // Deliberate 10 × 5 × 2 mm overlap with the lid plate: the check must report 100 mm³.
            defs.Add(new("probe", new Solid().Box(-5, L.Yc - 2.5, 5, L.Yc + 2.5, -2, 0), Parts.Red));
        string printDir = Path.Combine(outDir, "print");
        Directory.CreateDirectory(sldprt);
        DeleteStale(sldprt, defs.Select(d => d.Name));
        var built = defs.Select(d => (d.Name, Path: d.Solid.Build(app, sldprt, d.Name, d.Look, d.Print && !probe ? printDir : null), d.IsCasting, d.Assemble)).ToList();
        var parts = built.Where(b => b.Assemble).Select(b => (b.Name, b.Path, b.IsCasting)).ToList();

        var opened = new List<ModelDoc2>();
        foreach (var (_, path, _) in parts)
        {
            int err = 0, warn = 0;
            opened.Add(app.OpenDoc6(path, (int)swDocumentTypes_e.swDocPART, (int)swOpenDocOptions_e.swOpenDocOptions_Silent, "", ref err, ref warn)
                ?? throw new InvalidOperationException($"Could not open {path} (error 0x{err:X})."));
        }

        int year = 1992 + int.Parse(app.RevisionNumber().Split('.')[0]);
        var asmDoc = (ModelDoc2)app.NewDocument($@"C:\ProgramData\SolidWorks\SOLIDWORKS {year}\templates\Assembly.asmdot", 0, 0, 0);
        var asm = (AssemblyDoc)asmDoc;
        var math = (MathUtility)app.GetMathUtility();
        var identity = (MathTransform)math.CreateTransform(new double[] { 1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0 });

        var comps = new Dictionary<string, Component2>();
        foreach (var (name, path, _) in parts)
        {
            var comp = asm.AddComponent4(path, "", 0, 0, 0) ?? throw new InvalidOperationException($"Could not add {path}.");
            comp.Transform2 = identity;
            comps[name] = comp;
        }
        foreach (var d in opened) app.CloseDoc(d.GetTitle());
        app.ActivateDoc3(asmDoc.GetTitle(), false, (int)swRebuildOnActivation_e.swDontRebuildActiveDoc, 0);
        asmDoc.ForceRebuild3(false);

        int clashes = Interference(asm);

        string asmPath = Path.Combine(sldprt, "fixture.SLDASM");
        int e1 = 0, w1 = 0;
        asmDoc.ClearSelection2(true);
        if (!asmDoc.Extension.SaveAs3(asmPath, (int)swSaveAsVersion_e.swSaveAsCurrentVersion,
                (int)swSaveAsOptions_e.swSaveAsOptions_Silent, null, null, ref e1, ref w1))
            throw new InvalidOperationException($"Saving {asmPath} failed (errors=0x{e1:X}).");
        Sw.Log("wrote sldprt/fixture.SLDASM");

        if (!probe)
        {
            app.SetUserPreferenceIntegerValue((int)swUserPreferenceIntegerValue_e.swStepAP, 214);
            Sw.SaveAs(asmDoc, Path.Combine(outDir, "fixture.step"));
            Sw.Log("wrote fixture.step");
            View(app, asmDoc, Path.Combine(outDir, "fixture.png"), (0.8, -1.0, 0.7));
            // Plan view of the open fixture: casting hidden, far wall at the top, triax on the left.
            var casting = comps["casting"];
            casting.Visible = (int)swComponentVisibilityState_e.swComponentHidden;
            Sw.SaveViewAlong(app, asmDoc, Path.Combine(outDir, "fixture-plan.png"), 0, 0, 1, 0, -1, 0);
            View(app, asmDoc, Path.Combine(outDir, "fixture-open.png"), (0.6, -1.0, 0.9));
            View(app, asmDoc, Path.Combine(outDir, "fixture-underside.png"), (0.6, -1.0, -0.6));
            casting.Visible = (int)swComponentVisibilityState_e.swComponentVisible;
            Sw.Log("wrote fixture.png, fixture-plan.png, fixture-open.png, fixture-underside.png");
        }

        // Exploded view: the casting lifts straight up; everything else stays assembled.
        asmDoc.ClearSelection2(true);
        asm.CreateExplodedView();
        var config = (Configuration)asmDoc.GetActiveConfiguration();
        for (int i = config.GetNumberOfExplodeSteps() - 1; i >= 0; i--)
            config.DeleteExplodeStep(((ExplodeStep)config.GetExplodeStep(i)).Name);
        var selMgr = (SelectionMgr)asmDoc.SelectionManager;
        var data = selMgr.CreateSelectData();
        data.Mark = 1;
        asmDoc.ClearSelection2(true);
        if (!comps["casting"].Select4(true, data, false)) throw new InvalidOperationException("Could not select the casting.");
        // Fixture +Z is model −Z (see Solid), so "up" is the reversed model Z axis.
        var step = config.AddExplodeStep2(Lift / 1000.0, 2, true, 0, 0, false, false, false, out int err2);
        if (step == null || err2 != 0) throw new InvalidOperationException($"Explode step failed (error {err2}).");
        asmDoc.ClearSelection2(true);
        asm.ShowExploded2(true, "");
        Sw.Log($"exploded view: casting lifted {Lift} mm");
        if (!probe)
        {
            View(app, asmDoc, Path.Combine(outDir, "fixture-exploded.png"), (0.8, -1.0, 0.55));
            Sw.Log("wrote fixture-exploded.png");
        }
        asmDoc.Save3((int)swSaveAsOptions_e.swSaveAsOptions_Silent, ref e1, ref w1);
        Sw.Log("saved; assembly left open in SOLIDWORKS (exploded)");
        return clashes;
    }

    /// <summary>PNG viewed from a fixture-frame direction, fixture +Z up on screen.</summary>
    static void View(SldWorks app, ModelDoc2 doc, string path, (double X, double Y, double Z) from) =>
        Sw.SaveViewAlong(app, doc, path, from.X, -from.Y, from.Z, 0, 0, 1);

    static int Interference(AssemblyDoc asm)
    {
        var mgr = asm.InterferenceDetectionManager;
        mgr.TreatCoincidenceAsInterference = false;
        var found = (object[]?)mgr.GetInterferences() ?? [];
        foreach (Interference i in found)
        {
            var names = ((object[])i.Components).Cast<Component2>().Select(c => c.Name2);
            Console.WriteLine($"  INTERFERENCE {string.Join(" × ", names)}: {i.Volume * 1e9:0.###} mm³");
        }
        mgr.Done();
        Console.WriteLine(found.Length == 0 ? "  no interference" : $"  {found.Length} interference(s)");
        return found.Length;
    }

    /// <summary>
    /// Measures and verifies the extrude and cut direction flags on the planes normal to Y and Z
    /// (the only prism axes used) before anything real is built. See Sw.CalibratePrisms.
    /// </summary>
    static void SelfTest(SldWorks app)
    {
        Sw.CalibratePrisms(app, 1, 2);
        Sw.Log("self-test OK (prism directions measured and verified on Y and Z planes)");
    }

    /// <summary>Delete native parts left from an earlier design (a renamed or removed part), so out/sldprt matches the build.</summary>
    static void DeleteStale(string sldprt, IEnumerable<string> current)
    {
        var keep = new HashSet<string>(current, StringComparer.OrdinalIgnoreCase);
        foreach (var f in Directory.EnumerateFiles(sldprt, "*.SLDPRT"))
        {
            string n = Path.GetFileNameWithoutExtension(f);
            if (n.StartsWith("~$") || keep.Contains(n)) continue;
            File.Delete(f);
            Sw.Log($"deleted stale sldprt/{n}.SLDPRT");
        }
    }

    /// <summary>Close a previous run's assembly and any part loaded from out/sldprt, so the files can be rewritten.</summary>
    internal static void CloseLeftovers(SldWorks app, string sldprt)
    {
        string root = Path.GetFullPath(sldprt);
        foreach (ModelDoc2 d in (object[]?)app.GetDocuments() ?? [])
        {
            string path = d.GetPathName();
            bool ours = path.StartsWith(root, StringComparison.OrdinalIgnoreCase)
                || (path == "" && d.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY);
            if (ours && d.Visible) app.CloseDoc(d.GetTitle());
        }
        foreach (ModelDoc2 d in (object[]?)app.GetDocuments() ?? [])
            if (d.GetPathName().StartsWith(root, StringComparison.OrdinalIgnoreCase)) app.CloseDoc(d.GetTitle());
    }
}
