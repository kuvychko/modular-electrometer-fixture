using SwBuild;

string command = args.Length > 0 ? args[0] : "help";
string mechDir = FindMechDir();
string outDir = Path.Combine(mechDir, "out");
string paramsPath = Path.Combine(mechDir, "params.json");

switch (command)
{
    case "check":
    {
        var L = new Layout(Params.Load(paramsPath));
        Console.WriteLine(L);
        Console.WriteLine("params.json OK");
        return 0;
    }

    case "assembly":
    {
        var L = new Layout(Params.Load(paramsPath));
        Console.WriteLine(L);
        bool probe = args.Contains("--probe");
        var app = Connect();
        int n;
        try { n = Assembly.Build(app, L, outDir, probe); }
        catch
        {
            // Don't leave half-built documents behind to bog SOLIDWORKS down.
            Console.WriteLine($"  build failed; closed {Sw.CloseOurs(app, Path.Combine(outDir, "sldprt"))} generator document(s)");
            throw;
        }
        if (probe)
        {
            Console.WriteLine(n == 1 ? "probe detected: interference check works" : $"probe FAILED: expected 1 interference, got {n}");
            return n == 1 ? 0 : 1;
        }
        Console.WriteLine(n == 0 ? "assembly OK" : "assembly built WITH INTERFERENCE");
        return n == 0 ? 0 : 1;
    }

    case "templates":
    {
        var L = new Layout(Params.Load(paramsPath));
        string path = Templates.Write(L, outDir, a4: args.Contains("--a4"));
        Console.WriteLine($"wrote {Path.GetRelativePath(mechDir, path)}");
        return 0;
    }

    case "close":
    {
        var app = Connect();
        Console.WriteLine($"closed {Sw.CloseOurs(app, Path.Combine(outDir, "sldprt"))} generator document(s)");
        // Report the rest without touching it: it may be the user's own work.
        var rest = ((object[]?)app.GetDocuments() ?? []).Cast<SolidWorks.Interop.sldworks.ModelDoc2>().Where(d => d.Visible).ToList();
        foreach (var d in rest)
            Console.WriteLine($"  still open: {d.GetTitle()}{(d.GetPathName() == "" ? " (never saved)" : "")}");
        if (rest.Count > 0) Console.WriteLine("  left as is: not tagged as the generator's; close them in SOLIDWORKS if they are leftovers");
        int hidden = (((object[]?)app.GetDocuments() ?? []).Length) - rest.Count;
        if (hidden > 0) Console.WriteLine($"  {hidden} more loaded without a window (referenced by an open assembly)");
        return 0;
    }

    default:
        Console.WriteLine("""
            usage: SwBuild <command>
              check              validate params.json design rules (no SOLIDWORKS needed)
              assembly           build all parts, check interference, export STEP/PNG, leave the
                                 review assembly (casting lifted) open in SOLIDWORKS
              assembly --probe   same, plus a deliberate overlap the check must report
              templates [--a4]   write 1:1 fabrication templates (lid, FR-4, PTFE, hole table) to
                                 out/templates/fabrication-templates.pdf (US Letter by default)
              close              close every document the generator opened, including the
                                 review assembly; never touches your own documents
            """);
        return command == "help" ? 0 : 2;
}

static SolidWorks.Interop.sldworks.SldWorks Connect()
{
    var app = Sw.Connect();
    Console.WriteLine($"Connected to SOLIDWORKS {app.RevisionNumber()}");
    return app;
}

// hardware/mechanical is the directory that holds params.json and SwBuild/.
static string FindMechDir()
{
    for (var dir = new DirectoryInfo(Directory.GetCurrentDirectory()); dir != null; dir = dir.Parent)
    {
        if (File.Exists(Path.Combine(dir.FullName, "params.json")) && Directory.Exists(Path.Combine(dir.FullName, "SwBuild")))
            return dir.FullName;
        var m = Path.Combine(dir.FullName, "hardware", "mechanical");
        if (File.Exists(Path.Combine(m, "params.json"))) return m;
    }
    throw new DirectoryNotFoundException("Run from inside the modular-electrometer-fixture repository.");
}
