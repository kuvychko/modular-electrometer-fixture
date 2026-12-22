namespace SwBuild;

using Look = Solid.Look;

/// <summary>
/// Every part of the review model, as vertical prisms in the shared fixture frame. Purchased parts
/// (casting, connectors, terminal block) are simplified envelopes from datasheets and calipers;
/// plug and cable envelopes are clearance volumes, not parts.
/// </summary>
static class Parts
{
    // Colour key (also in hardware/mechanical/README.md).
    public static readonly Look Aluminum = new(0.78, 0.79, 0.82);
    public static readonly Look Casting = new(0.55, 0.58, 0.63, 0.35);
    public static readonly Look Pla = new(0.95, 0.50, 0.10);
    public static readonly Look Nylon = new(0.95, 0.92, 0.80);
    public static readonly Look Fr4 = new(0.45, 0.60, 0.30);
    public static readonly Look Copper = new(0.85, 0.45, 0.20);
    public static readonly Look Ptfe = new(0.98, 0.98, 0.98);
    public static readonly Look Turret = new(0.85, 0.80, 0.55);
    public static readonly Look Fiberglass = new(0.80, 0.80, 0.55);
    public static readonly Look Brass = new(0.80, 0.60, 0.25);
    public static readonly Look Steel = new(0.35, 0.36, 0.40);
    public static readonly Look Triax = new(0.55, 0.30, 0.75);
    public static readonly Look Nickel = new(0.70, 0.72, 0.75);
    public static readonly Look Red = new(0.85, 0.10, 0.10);
    public static readonly Look Black = new(0.12, 0.12, 0.12);
    public static readonly Look Blue = new(0.10, 0.30, 0.85);
    public static readonly Look Link = new(0.10, 0.80, 0.20);
    public static readonly Look Envelope = new(0.20, 0.80, 0.95, 0.65);

    public sealed record Def(string Name, Solid Solid, Look Look, bool IsCasting = false, bool Print = false, bool Assemble = true);

    public static IEnumerable<Def> All(Layout L)
    {
        var p = L.P; double yc = L.Yc, z0 = L.LidZ0;

        // --- Lid (the base): plate, rib with reliefs at the casting screw bosses, and every hole. ---
        var lid = new Solid()
            .Box(-p.Lid.Length / 2, yc - p.Lid.Width / 2, p.Lid.Length / 2, yc + p.Lid.Width / 2, z0, 0)
            .Ring(-p.Lid.RibOuterLength / 2, yc - p.Lid.RibOuterWidth / 2, p.Lid.RibOuterLength / 2, yc + p.Lid.RibOuterWidth / 2,
                  p.Lid.RibWall, 0, p.Lid.RibHeight);
        foreach (var (x, y) in L.LidScrews())
            lid.CutCyl(x, y, p.Lid.ScrewReliefD, 0, p.Lid.RibHeight).CutCyl(x, y, p.Lid.ScrewHoleD, z0, 0);
        // Connector cutouts are D holes (the datasheet cutouts), flats facing the nearer lid end.
        lid.CutDHole(p.Triax.X, yc, p.Triax.HoleD, p.Triax.Flat, -1, 0, z0, 0);
        foreach (var (n, y) in L.Excitation())
        {
            var (d, f) = n == "bnc" ? (p.Bnc.HoleD, p.Bnc.Flat) : (p.Banana.HoleD, p.Banana.Flat);
            lid.CutDHole(p.Excitation.X, y, d, f, 1, 0, z0, 0);
        }
        foreach (var (x, y) in L.BlockBushings()) lid.CutCyl(x, y, p.Block.ScrewHoleD, z0, 0);
        foreach (var (x, y) in L.LowerStandoffs()) lid.CutCyl(x, y, p.Standoff.ScrewHoleD, z0, 0);
        foreach (var (x, y) in L.RailScrews()) lid.CutCyl(x, y, p.Rails.ScrewHoleD, z0, 0);
        lid.CutCyl(L.ChassisStud.X, L.ChassisStud.Y, p.Link.HoleD, z0, 0);
        yield return new("lid", lid, Aluminum);

        // --- Casting (the shield), simplified: straight walls, floor, screw bosses with tapped holes. ---
        double wall = (p.Lid.Length - p.Casting.InnerLength) / 2, inTop = L.CastingInnerTop;
        var casting = new Solid()
            .Ring(-p.Lid.Length / 2, yc - p.Lid.Width / 2, p.Lid.Length / 2, yc + p.Lid.Width / 2, wall, 0, inTop)
            .Box(-p.Lid.Length / 2, yc - p.Lid.Width / 2, p.Lid.Length / 2, yc + p.Lid.Width / 2, inTop, p.Casting.Height);
        foreach (var (x, y) in L.LidScrews()) casting.Cyl(x, y, p.Casting.BossD, 0, inTop);
        foreach (var (x, y) in L.LidScrews()) casting.CutCyl(x, y, 3.5, 0, p.Casting.BossHoleDepth);
        yield return new("casting", casting, Casting, IsCasting: true);

        // --- Rails (PLA), one part each so each exports for printing: a Warren truss with triangular
        // windows through the thickness. Printed on its side, the windows are vertical holes, so nothing
        // overhangs. M4 × 8 × 6 knurled inserts in the top flange take M4 × 10 screws down through the lid. ---
        var m4 = p.Inserts.M4; var rp = p.Rails;
        foreach (var s in new[] { 1, -1 })
        {
            double y0 = L.RailY0(s), y1 = L.RailY1(s);
            var rail = new Solid().Box(rp.X0, y0, rp.X1, y1, L.RailBottom, L.RailTop);
            foreach (var w in L.RailWindows()) rail.CutPolyY(w, y0, y1, rp.WindowRadius);
            // Recess the bottom edge between the end posts, so the rail stands on its two posts and a
            // slightly warped print cannot rock. It is part of the flat profile: no support, no draft.
            rail.CutBox(rp.X0 + rp.PostW, y0, rp.X1 - rp.PostW, y1, L.RailBottom, L.ChordBottom);
            foreach (var (x, y, d, depth) in L.RailPockets())
                if (y > y0 - d && y < y1 + d) rail.CutCyl(x, y, d + 1.5, L.RailTop - depth - 0.5, L.RailTop);
            foreach (var (x, y) in L.RailScrews())
                if (y > y0 && y < y1) rail.CutCyl(x, y, m4.Hole, L.RailTop - m4.Length - 1, L.RailTop);
            // Cross beams: grown from rail-far (2 mm into its bottom flange) to rail-near's inner face,
            // with an insert hole in the free end; rail-near takes the screw through a counterbore.
            var bm = p.Beams; double near = L.RailY1(-1), nearOuter = L.RailY0(-1);
            foreach (var x in L.BeamXs())
            {
                if (s > 0)
                    rail.BoxY(x - bm.Width / 2, L.BeamZ0, x + bm.Width / 2, L.BeamZ1, near, y0 + 2)
                        .CutCylY(x, L.BeamAxisZ, m4.Hole, near, near + m4.Length + 1);
                else
                    rail.CutCylY(x, L.BeamAxisZ, bm.ScrewHoleD, y0, y1)
                        .CutCylY(x, L.BeamAxisZ, bm.CounterboreD, nearOuter, nearOuter + L.BeamCounterbore);
            }
            yield return new(s > 0 ? "rail-far" : "rail-near", rail, Pla, Print: true);
        }

        // --- Nylon standoffs and screw heads. ---
        var lower = new Solid();
        foreach (var (x, y) in L.LowerStandoffs())
            lower.Cyl(x, y, p.Standoff.D, 0, L.Fr4Z0)
                 .Cyl(x, y, p.Standoff.D, z0 - 2, z0)
                 .Cyl(x, y, p.Standoff.D, L.Fr4Z1, L.Fr4Z1 + 2);
        yield return new("standoffs-lower", lower, Nylon);

        var upper = new Solid();
        foreach (var (x, y) in L.UpperStandoffs())
            upper.Cyl(x, y, p.Standoff.D, L.Fr4Z1, L.PtfeZ0)
                 .Cyl(x, y, p.Standoff.D, L.PtfeZ1, L.PtfeZ1 + 2);
        yield return new("standoffs-upper", upper, Nylon);

        // --- FR-4 plane: laminate plus a separate copper layer on top, so each gets its own colour. The
        // tab at the near-left corner carries the plane stud. ---
        double fy0 = yc - p.Fr4.Width / 2, fy1 = yc + p.Fr4.Width / 2, cu = L.Fr4Z1 - p.Fr4.Copper;
        var outline = L.Fr4Outline().ToList();
        var fr4 = new Solid().PolyZ(outline, L.Fr4Z0, cu);
        var copper = new Solid().PolyZ(outline, cu, L.Fr4Z1);
        fr4.CutCyl(L.PlaneStud.X, L.PlaneStud.Y, p.Link.HoleD, L.Fr4Z0, cu);
        copper.CutCyl(L.PlaneStud.X, L.PlaneStud.Y, p.Link.HoleD, cu, L.Fr4Z1);
        foreach (var (x, y) in L.LowerStandoffs().Concat(L.UpperStandoffs()))
        {
            fr4.CutCyl(x, y, p.Standoff.ScrewHoleD, L.Fr4Z0, cu);
            copper.CutCyl(x, y, p.Standoff.ScrewHoleD, cu, L.Fr4Z1);
        }
        yield return new("fr4", fr4, Fr4);
        yield return new("fr4-copper", copper, Copper);

        // --- PTFE module and its turrets (above-surface part only; the bushing is press-fit, blind). ---
        var ptfe = new Solid().Box(p.Ptfe.X0, yc - p.Ptfe.Width / 2, p.Ptfe.X1, yc + p.Ptfe.Width / 2, L.PtfeZ0, L.PtfeZ1);
        foreach (var (x, y) in L.UpperStandoffs()) ptfe.CutCyl(x, y, p.Ptfe.HoleD, L.PtfeZ0, L.PtfeZ1);
        foreach (var (x, y, _) in L.TurretHoles()) ptfe.CutCyl(x, y, p.Turret.HoleD, L.PtfeZ0, L.PtfeZ1);
        foreach (var (x, y) in L.M3Holes()) ptfe.CutCyl(x, y, p.M3Grid.TapDrillD, L.PtfeZ0, L.PtfeZ1);   // tapped M3 through
        yield return new("ptfe-plate", ptfe, Ptfe);

        // Turrets above the surface only (the press-fit bushing would show as interference with its hole).
        var turrets = new Solid();
        double tf = L.PtfeZ1 + p.Turret.FlangeH;
        foreach (var (x, y, _) in L.TurretHoles())
            turrets.Cyl(x, y, p.Turret.FlangeD, L.PtfeZ1, tf).Cyl(x, y, p.Turret.PinD, tf, tf + p.Turret.PinH);
        yield return new("turrets", turrets, Turret);

        // --- Drilling jig (printed, not assembled): a cap over the PTFE plate with pilot guide holes at
        // every turret, standoff and M3 grid position. Printed top-face down. The skirt is shorter than the
        // plate, so a clamp on the jig bears on the plate. A notch in the skirt marks the HI (−X) edge; small
        // sight windows between the grid holes show that the plate is seated. ---
        var j = p.Jig;
        double hx = p.Ptfe.Width / 2 + j.Clearance, ox = hx + j.Wall, cx = L.PtfeCx, jt = L.PtfeZ1 + j.Top;
        var jig = new Solid()
            .Box(cx - ox, yc - ox, cx + ox, yc + ox, L.PtfeZ1, jt)
            .Ring(cx - ox, yc - ox, cx + ox, yc + ox, j.Wall, L.PtfeZ1 - j.Skirt, L.PtfeZ1)
            .CutBox(cx - ox - 1, yc - j.NotchW / 2, cx - hx + 0.01, yc + j.NotchW / 2, L.PtfeZ1 - j.Skirt, L.PtfeZ1);
        foreach (var (x, y, _) in L.TurretHoles()) jig.CutCyl(x, y, j.PilotD - j.PrintUnder, L.PtfeZ1, jt);
        foreach (var (x, y) in L.UpperStandoffs()) jig.CutCyl(x, y, j.PilotD - j.PrintUnder, L.PtfeZ1, jt);
        foreach (var (x, y) in L.M3Holes()) jig.CutCyl(x, y, j.PilotD - j.PrintUnder, L.PtfeZ1, jt);
        double sw = j.SightWindow / 2;
        foreach (var (x, y) in L.JigWindows()) jig.CutBox(x - sw, y - sw, x + sw, y + sw, L.PtfeZ1, jt);
        yield return new("ptfe-drill-jig", jig, Pla, Print: true, Assemble: false);

        // --- Tapping jig (printed, not assembled): a flat X on the PTFE plate, located by drill-shank pins in
        // two or four standoff holes. A tower over each grid hole guides the tap's shank. Bores and pin holes
        // are printed small and reamed; a shallow relief at the bottom of each keeps first-layer squish
        // from gripping the tap or pin. Printed flat face down. ---
        var tj = p.TapJig; double tz = L.PtfeZ1;
        var tap = new Solid()
            .PolyZ(L.TapJigOutline(), tz, tz + tj.Base);
        foreach (var (x, y) in L.M3Holes()) tap.Cyl(x, y, tj.TowerD, tz + tj.Base, tz + tj.Top);
        foreach (var (x, y) in L.UpperStandoffs()) tap.Cyl(x, y, tj.TowerD, tz + tj.Base, tz + tj.PinTop);
        foreach (var (x, y) in L.M3Holes()) tap.CutCyl(x, y, tj.BoreD - tj.PrintUnder, tz, tz + tj.Top);
        foreach (var (x, y) in L.UpperStandoffs()) tap.CutCyl(x, y, tj.PinD - tj.PrintUnder, tz, tz + tj.PinTop);
        foreach (var (x, y) in L.M3Holes()) tap.CutCyl(x, y, tj.BoreD + 0.8, tz, tz + tj.Relief);
        foreach (var (x, y) in L.UpperStandoffs()) tap.CutCyl(x, y, tj.PinD + 0.8, tz, tz + tj.Relief);
        yield return new("ptfe-tap-jig", tap, Pla, Print: true, Assemble: false);

        // --- Turret press tool (printed, not assembled), standing on its tip at the origin: body with a
        // blind bore for the turret pin, then the chuck shank; the body's top face is the lip on the chuck. ---
        var t = p.PressTool;
        var press = new Solid()
            .Cyl(0, 0, t.BodyD, 0, t.BodyL)
            .Cyl(0, 0, t.ShankD, t.BodyL, t.BodyL + t.ShankL)
            .CutCyl(0, 0, t.BoreD, 0, t.BoreDepth);
        yield return new("turret-press-tool", press, Pla, Print: true, Assemble: false);

        // --- Terminal block on the lid: plate, aluminum bushings, posts. ---
        var b = p.Block;
        yield return new("block-plate",
            new Solid().Box(b.X0, yc - b.Length / 2, b.X1, yc + b.Length / 2, L.BlockZ0, L.BlockZ1), Fiberglass);
        var bush = new Solid();
        foreach (var (x, y) in L.BlockBushings()) bush.Cyl(x, y, b.BushingD, 0, L.BlockZ0);
        yield return new("block-bushings", bush, Aluminum);
        var posts = new Solid();
        double pf = L.BlockZ1 + b.PostFlangeH;
        foreach (var (x, y) in L.BlockPosts())
            posts.Cyl(x, y, b.PostFlangeD, L.BlockZ1, pf).Cyl(x, y, b.PostD, pf, L.BlockZ1 + b.PostH);
        yield return new("block-posts", posts, Brass);

        // --- Steel hardware: lid screws, block screws, rail screw heads, link stud screw heads and hex nuts. ---
        var hw = new Solid();
        foreach (var (x, y) in L.LidScrews())
            hw.Cyl(x, y, p.Screws.HeadD, z0 - p.Screws.HeadH, z0).Cyl(x, y, 3.4, z0, 9);
        foreach (var (x, y) in L.BlockBushings()) hw.Cyl(x, y, b.ScrewHeadD, z0 - b.ScrewHeadH, z0);
        foreach (var (x, y) in L.RailScrews()) hw.Cyl(x, y, p.Rails.ScrewHeadD, 0, p.Rails.ScrewHeadH);
        double cbFloor = L.RailY0(-1) + L.BeamCounterbore;   // beam screw heads, seated in rail-near's counterbores
        foreach (var x in L.BeamXs()) hw.CylY(x, L.BeamAxisZ, p.Rails.ScrewHeadD, cbFloor - p.Rails.ScrewHeadH, cbFloor);
        var l = p.Link; var (sx, sy) = L.ChassisStud; var (px, py) = L.PlaneStud;
        hw.Cyl(sx, sy, l.HeadD, z0 - l.HeadH, z0).Cyl(sx, sy, l.NutD, 0, L.ChassisNutTop);              // chassis stud
        hw.Cyl(px, py, l.HeadD, L.Fr4Z0 - l.HeadH, L.Fr4Z0).Cyl(px, py, l.NutD, L.PlaneNutTop - l.NutH, L.PlaneNutTop);   // plane stud
        yield return new("hardware", hw, Steel);

        // --- Plane link, parked: both braid terminals on the plane stud (the braid itself is not modelled),
        // the upper one under the knurled brass thumb nut. To link the plane to chassis, the upper terminal
        // and the thumb nut move to the chassis stud. The INNER lead's terminal sits on the braid's fixed
        // terminal, under the hex nut: permanent, but removable with a wrench for the cable-only test. ---
        double inner0 = L.Fr4Z1 + l.LugH;
        yield return new("plane-link",
            new Solid().Cyl(px, py, l.LugD, L.Fr4Z1, inner0).Cyl(px, py, l.LugD, L.PlaneNutTop, L.PlaneNutTop + l.LugH), Link);
        yield return new("inner-terminal", new Solid().Cyl(px, py, l.LugD, inner0, inner0 + l.LugH), Triax);
        yield return new("thumb-nut",
            new Solid().Cyl(px, py, l.ThumbD, L.PlaneNutTop + l.LugH, L.PlaneThumbTop).CutCyl(px, py, l.HoleD, L.PlaneNutTop + l.LugH, L.PlaneThumbTop), Brass);

        // --- Connectors: above the lid (nut, body), below (flange, front). ---
        yield return new("triax", Bulkhead(p.Triax, p.Triax.X, yc, z0), Triax);
        foreach (var (n, y) in L.Excitation())
        {
            if (n == "bnc") yield return new("bnc", Bulkhead(p.Bnc, p.Excitation.X, y, z0), Nickel);
            else yield return new("banana-" + n, Banana(p.Banana, p.Excitation.X, y, z0),
                n switch { "red" => Red, "black" => Black, _ => Blue });
        }

        // --- Clearance envelopes below the lid: mated plugs and the first run of cable. ---
        var env = new Solid();
        double cableEnd = z0 - p.CableDrop;
        void Plug(double x, double y, double d, double top, double len, double cable)
        {
            double bottom = z0 - len;
            env.Cyl(x, y, d, bottom, top).Cyl(x, y, cable, cableEnd, bottom);
        }
        Plug(p.Triax.X, yc, p.Triax.PlugD, z0 - p.Triax.FrontH, p.Triax.PlugL, p.Triax.CableD);
        foreach (var (n, y) in L.Excitation())
        {
            if (n == "bnc") Plug(p.Excitation.X, y, p.Bnc.PlugD, z0 - p.Bnc.FrontH, p.Bnc.PlugL, p.Bnc.CableD);
            else Plug(p.Excitation.X, y, p.Banana.PlugD, z0 - p.Banana.FlangeH, p.Banana.PlugL, p.Banana.CableD);
        }
        yield return new("plug-envelopes", env, Envelope);

        // --- Clearance for the planned M4 thumb-screw upgrade: each lid screw's thumb head, less the
        // fitted M3.5 head it would replace. The interference check keeps the rails and beams out of it. ---
        var th = p.Screws.Thumb; var thumbs = new Solid();
        foreach (var (x, y) in L.LidScrews())
            thumbs.Cyl(x, y, th.HeadD, z0 - th.HeadH, z0).CutCyl(x, y, p.Screws.HeadD + 0.2, z0 - p.Screws.HeadH - 0.1, z0);
        yield return new("thumb-screw-envelopes", thumbs, Envelope);
    }

    static Solid Bulkhead(ConnP c, double x, double y, double z0) => new Solid()
        .Cyl(x, y, c.NutD, 0, c.NutH)
        .Cyl(x, y, c.BodyD, c.NutH, c.BodyH)
        .Cyl(x, y, c.FlangeD, z0 - c.FlangeH, z0)
        .Cyl(x, y, c.FrontD, z0 - c.FrontH, z0 - c.FlangeH);

    static Solid Banana(BananaP c, double x, double y, double z0) => new Solid()
        .Cyl(x, y, c.RingD, 0, c.RingH)
        .Cyl(x, y, c.BodyD, c.RingH, c.BodyH)
        .Cyl(x, y, c.FlangeD, z0 - c.FlangeH, z0);
}
