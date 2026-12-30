namespace SwBuild;

/// <summary>
/// 1:1 paper templates for hand fabrication, drawn from the same Layout as the CAD so they cannot
/// drift from it: the lid from the experiment side (cut to drop inside the rib), the lid from the
/// underside (cut to the lid edge), the FR-4 plane (cut line and holes), the PTFE plate (a hole and drill
/// reference beside the jig), and a coordinate table for marking out with a rule and square instead of paper.
/// </summary>
static class Templates
{
    /// <summary>A hole to mark: centre (fixture X, Y), final diameter, label, and for D holes the flat (centre-to-flat, facing ±X).</summary>
    sealed record Hole(string Group, string Label, double X, double Y, double D, double Flat = 0, int FlatDir = 0, bool Existing = false, string Note = "", double UnderD = 0);

    public static string Write(Layout L, string outDir, bool a4)
    {
        var p = L.P;
        double pw = a4 ? 297 : 279.4, ph = a4 ? 210 : 215.9;   // landscape
        string paper = a4 ? "A4" : "US Letter";
        var lid = LidHoles(L).ToList();
        var fr4 = Fr4Holes(L).ToList();
        double yc = L.Yc;

        var pdf = new Pdf();

        // 1. Lid, experiment side: cut to the rib's inner outline so the sheet registers on the rib.
        {
            var pg = Sheet(pdf, pw, ph, paper,
                "LID - EXPERIMENT SIDE (rib up) - 1:1",
                "Triax end LEFT, far wall at the TOP. Cut on the heavy line: the sheet drops inside the rib, which locates it.",
                "Dashed circles are the lid's existing screw holes: check that they line up before punching anything.");
            var map = Map(pw, ph, 0, yc, +1);
            double hl = L.RibInnerHalfLength, hw = L.RibInnerHalfWidth;
            pg.Pen(0.15, 0.6, 1.5, 1.5);
            Outline(pg, map, -p.Lid.Length / 2, yc - p.Lid.Width / 2, p.Lid.Length / 2, yc + p.Lid.Width / 2);
            pg.Pen(0.6);
            Outline(pg, map, -hl, yc - hw, hl, yc + hw);
            CentreLines(pg, map, -hl, yc - hw, hl, yc + hw);
            foreach (var h in lid) Mark(pg, map, h, 0);
            Label(pg, map, -hl + 2, yc + hw - 4, "CUT: rib inner face");
        }

        // 2. Lid, underside: the lid flipped over its long edge, so Y is mirrored; cut to the lid edge.
        {
            var pg = Sheet(pdf, pw, ph, paper,
                "LID - UNDERSIDE (rail side, lid flipped over its long edge) - 1:1",
                "Triax end LEFT, far wall at the BOTTOM. Cut on the heavy line and align it with the lid's edges.",
                "Use this page OR the experiment-side page, not both. Dashed circles are the existing screw holes: a check.");
            var map = Map(pw, ph, 0, yc, -1);
            pg.Pen(0.6);
            Outline(pg, map, -p.Lid.Length / 2, yc - p.Lid.Width / 2, p.Lid.Length / 2, yc + p.Lid.Width / 2);
            CentreLines(pg, map, -p.Lid.Length / 2, yc - p.Lid.Width / 2, p.Lid.Length / 2, yc + p.Lid.Width / 2);
            pg.Pen(0.15, 0.6, 1.5, 1.5);
            Outline(pg, map, -L.RibInnerHalfLength, yc - L.RibInnerHalfWidth, L.RibInnerHalfLength, yc + L.RibInnerHalfWidth);
            foreach (var h in lid) Mark(pg, map, h, 0);
            Label(pg, map, -p.Lid.Length / 2 + 2, yc - p.Lid.Width / 2 + 3, "CUT: lid edge (far wall edge is at the bottom)");
        }

        // 3. FR-4, copper side up.
        {
            var f = p.Fr4; double cx = (f.X0 + f.X1) / 2;
            var pg = Sheet(pdf, pw, ph, paper,
                "FR-4 PLANE - COPPER SIDE UP - 1:1",
                $"Triax (HI) end LEFT, far wall at the TOP. Cut outside the heavy line (keep the stud tab, near-left) and file to it; drill the {fr4.Count} holes Ø3.2.",
                "Dashed: the PTFE plate's footprint above. Deburr the copper around every hole so no burr reaches a standoff. Round the tab's outer corners.");
            var map = Map(pw, ph, cx, yc, +1);
            pg.Pen(0.6);
            pg.Polyline(L.Fr4Outline().Select(q => map(q.X, q.Y)).ToList(), closed: true);
            CentreLines(pg, map, f.X0, yc - f.Width / 2, f.X1, yc + f.Width / 2);
            pg.Pen(0.15, 0.6, 1.5, 1.5);
            Outline(pg, map, p.Ptfe.X0, yc - p.Ptfe.Width / 2, p.Ptfe.X1, yc + p.Ptfe.Width / 2);
            foreach (var h in fr4) Mark(pg, map, h, cx);
            Label(pg, map, f.X0 + 1, yc + f.Width / 2 + 2, "CUT: FR-4 edge   (triax / HI end <-)");
        }

        // 4. PTFE plate, flange side up: every hole at its final size, with its own table and the drill steps.
        // The plate is used as received, so the outline is for laying the plate on, not a cut line.
        {
            var t = p.Ptfe; double h = t.Width / 2, x0 = t.X0, cx = L.PtfeCx;
            var holes = PtfeHoles(L).ToList();
            var pg = Sheet(pdf, pw, ph, paper,
                "PTFE PLATE - FLANGE SIDE UP - 1:1 - hole reference",
                $"HI edge LEFT, far wall at the TOP. The plate is used as received ({t.X1 - t.X0:0} x {t.Width:0} x {t.Thickness}): lay it on the heavy outline, nothing to cut.",
                $"The jig drills every pilot at Ø{p.Jig.PilotD} first. Without the jig, centre-punch through this sheet instead. Full steps: hardware/mechanical/README.md.");
            var map = Map(pw, ph, cx + 62, yc, +1);   // plate left of centre, table on the right
            pg.Pen(0.6);
            Outline(pg, map, x0, yc - h, t.X1, yc + h);
            CentreLines(pg, map, x0, yc - h, t.X1, yc + h);
            // A 20 mm grid: side labels would collide, so label above, or below near the top edge.
            foreach (var hole in holes) Mark(pg, map, hole, cx, vert: hole.Y > yc + h - 12 ? -1 : 1);
            Label(pg, map, x0, yc + h + 2, "HI EDGE <-   (mark it on the plate when the pilots are in)");

            double tx = pw / 2 - 2, y = ph - 34, row = 3.9;
            double[] col = [tx, tx + 12, tx + 30, tx + 46, tx + 62, tx + 80];
            void Row(bool bold, params string[] cells)
            {
                for (int i = 0; i < cells.Length; i++) pg.Text(col[i], y, 6, cells[i], bold: bold);
                y -= row;
            }
            pg.Pen(0.1);
            Row(true, "Hole", "Final size", "X from CL", "Y from CL", "From HI edge", "From far edge");
            string[] order = ["T", "TEST", "SO", "M3"];
            foreach (var hole in holes.OrderBy(q => Array.IndexOf(order, q.Label)).ThenBy(q => q.X).ThenByDescending(q => q.Y))
                Row(false, hole.Label, $"Ø{hole.D:0.0#}", $"{hole.X - cx:0.0}", $"{hole.Y - yc:0.0}", $"{hole.X - x0:0.0}", $"{yc + h - hole.Y:0.0}");
            y -= 2;
            var tu = p.Turret;
            foreach (var (bold, text) in new (bool, string)[]
            {
                (true, "Drill steps (all through, peck every 2-3 mm, backing board under the plate)"),
                (false, $"T, TEST  Keystone 11306 turret: Ø{p.Jig.PilotD} > {tu.HoleD}, light chamfer, then press in with light pressure."),
                (false, $"              Datasheet hole Ø3.45 (#29, 0.136 in), 60° entry chamfer to Ø4.06. Chamfer each about 4 mm across."),
                (false, $"SO       M3 standoff clearance: Ø{p.Jig.PilotD} > {t.HoleD}, light chamfer. Generous on purpose. Ø7 washer under each head, hand-tight."),
                (false, $"M3       Accessory grid: Ø{p.Jig.PilotD} > {p.M3Grid.TapDrillD} tap drill, light chamfer, then tap M3 right through."),
                (false, "Used on Rev A with a firm fit. On a different plate, drill and fit the TEST hole first."),
            })
            { pg.Text(tx, y, 6, text, bold: bold); y -= row; }
        }

        // 5. Coordinate table, for marking out with a rule and square.
        HoleTable(pdf, pw, ph, paper, L, lid, fr4);

        string path = Path.Combine(outDir, "templates", "fabrication-templates.pdf");
        pdf.Save(path);
        return path;
    }

    static IEnumerable<Hole> LidHoles(Layout L)
    {
        var p = L.P; double yc = L.Yc;
        foreach (var (x, y) in L.LidScrews()) yield return new("lid", "existing", x, y, p.Lid.ScrewHoleD, Existing: true, Note: $"M3.5 lid screw, check only (M4 thumb-screw upgrade: drill Ø{p.Screws.Thumb.HoleD})");
        yield return new("lid", "TRIAX D", p.Triax.X, yc, p.Triax.HoleD, p.Triax.Flat, -1, Note: "BJ770; drill 11 / 7/16 in, file", UnderD: 11);
        foreach (var (n, y) in L.Excitation())
            yield return n == "bnc"
                ? new("lid", "BNC D", p.Excitation.X, y, p.Bnc.HoleD, p.Bnc.Flat, +1, Note: "031-10-RFXG1; drill 9 / 9.5, file", UnderD: 9)
                : new("lid", n.ToUpperInvariant() + " D", p.Excitation.X, y, p.Banana.HoleD, p.Banana.Flat, +1, Note: "Pomona 5931; drill 11 / 11.5, file", UnderD: 11);
        foreach (var (x, y) in L.RailScrews()) yield return new("lid", "RAIL", x, y, p.Rails.ScrewHoleD, Note: "M4 x 10 to rail insert");
        foreach (var (x, y) in L.LowerStandoffs()) yield return new("lid", "FR-4 SO", x, y, p.Standoff.ScrewHoleD, Note: "nylon M3 to FR-4 standoff");
        foreach (var (x, y) in L.BlockBushings()) yield return new("lid", "BLOCK", x, y, p.Block.ScrewHoleD, Note: "4-40; transfer-punch from the block");
        yield return new("lid", "CHASSIS STUD", L.ChassisStud.X, L.ChassisStud.Y, p.Link.HoleD, Note: $"M3 x {p.Link.ChassisScrewL:0} pan head up; star washer, nut");
    }

    static IEnumerable<Hole> Fr4Holes(Layout L)
    {
        var p = L.P;
        foreach (var (x, y) in L.LowerStandoffs()) yield return new("fr4", "TO LID", x, y, p.Standoff.ScrewHoleD, Note: "standoff down to the lid");
        foreach (var (x, y) in L.UpperStandoffs()) yield return new("fr4", "TO PTFE", x, y, p.Standoff.ScrewHoleD, Note: "standoff up to the PTFE plate");
        yield return new("fr4", "PLANE STUD", L.PlaneStud.X, L.PlaneStud.Y, p.Link.HoleD, Note: $"on the tab; M3 x {p.Link.PlaneScrewL:0} pan head up");
    }

    /// <summary>PTFE plate holes at their final sizes: turrets (T, plus the TEST position), standoffs (SO), M3 grid (tap drill).</summary>
    static IEnumerable<Hole> PtfeHoles(Layout L)
    {
        var p = L.P;
        foreach (var (x, y, test) in L.TurretHoles()) yield return new("ptfe", test ? "TEST" : "T", x, y, p.Turret.HoleD);
        foreach (var (x, y) in L.UpperStandoffs()) yield return new("ptfe", "SO", x, y, p.Ptfe.HoleD);
        foreach (var (x, y) in L.M3Holes()) yield return new("ptfe", "M3", x, y, p.M3Grid.TapDrillD);
    }

    /// <summary>Fixture (X, Y) to page mm: (cx, cy) lands mid-page, a little below centre; ySign −1 mirrors for the underside.</summary>
    static Func<double, double, (double X, double Y)> Map(double pw, double ph, double cx, double cy, int ySign) =>
        (x, y) => (pw / 2 + (x - cx), ph / 2 - 6 + ySign * (y - cy));

    static void Outline(Pdf.Page pg, Func<double, double, (double X, double Y)> map, double x0, double y0, double x1, double y1)
    {
        var a = map(x0, y0); var b = map(x1, y1);
        pg.Rect(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Max(a.X, b.X), Math.Max(a.Y, b.Y));
    }

    static void CentreLines(Pdf.Page pg, Func<double, double, (double X, double Y)> map, double x0, double y0, double x1, double y1)
    {
        double cx = (x0 + x1) / 2, cy = (y0 + y1) / 2;
        pg.Pen(0.1, 0.5, 6, 1.5, 1, 1.5);
        var a = map(cx, y0); var b = map(cx, y1); pg.Line(a.X, a.Y, b.X, b.Y);
        a = map(x0, cy); b = map(x1, cy); pg.Line(a.X, a.Y, b.X, b.Y);
        var c = map(cx, cy);
        pg.Pen(0.1, 0.4).Text(c.X + 1, c.Y + 1, 5, "CL");
    }

    static void Label(Pdf.Page pg, Func<double, double, (double X, double Y)> map, double x, double y, string text)
    {
        var q = map(x, y);
        pg.Pen(0.1, 0).Text(q.X, q.Y, 6, text, bold: true);
    }

    /// <summary>Centre-punch cross, final outline (circle or D), and a label on the side toward midX, or centred above (vert +1) or below (vert -1).</summary>
    static void Mark(Pdf.Page pg, Func<double, double, (double X, double Y)> map, Hole h, double midX, int vert = 0)
    {
        var c = map(h.X, h.Y); double r = h.D / 2;
        if (h.Existing)
        {
            pg.Pen(0.2, 0.3, 0.8, 0.8).Circle(c.X, c.Y, h.D);
            return;
        }
        pg.Pen(0.25);
        if (h.Flat > 0)
        {
            // D outline: arc around the far side, chord at Flat on the FlatDir side (fixture ±X = page ±X).
            double a0 = Math.Acos(h.Flat / r);
            var pts = new List<(double X, double Y)>();
            for (int i = 0; i <= 72; i++)
            {
                double a = a0 + i * (2 * Math.PI - 2 * a0) / 72;
                pts.Add((c.X + h.FlatDir * r * Math.Cos(a), c.Y + r * Math.Sin(a)));
            }
            pg.Polyline(pts, closed: true);
            pg.Pen(0.1, 0.4, 0.6, 0.6).Circle(c.X, c.Y, h.UnderD);   // the undersize drill: drill to here, file to the D
        }
        else pg.Circle(c.X, c.Y, h.D);
        double arm = r + 3;
        pg.Pen(0.1).Line(c.X - arm, c.Y, c.X + arm, c.Y).Line(c.X, c.Y - arm, c.X, c.Y + arm);
        pg.Circle(c.X, c.Y, 0.5, fill: true);
        string text = h.Flat > 0 ? $"{h.Label} Ø{h.D:0.##} flat {h.Flat:0.##}" : $"{h.Label} Ø{h.D:0.#}";
        if (vert != 0) { pg.Text(c.X, vert > 0 ? c.Y + arm + 1 : c.Y - arm - 3, 5.5, text, align: 0.5); return; }
        bool left = h.X > midX;   // label toward the middle of the part, away from the cut line
        pg.Text(left ? c.X - r - 1.5 : c.X + r + 1.5, c.Y + 1.2, 5.5, text, align: left ? 1 : 0);
    }

    /// <summary>Page frame: title, notes, scale-check bars and the printing instruction.</summary>
    static Pdf.Page Sheet(Pdf pdf, double pw, double ph, string paper, string title, string note1, string note2)
    {
        var pg = pdf.AddPage(pw, ph);
        pg.Pen(0.1).Text(10, ph - 10, 11, title, bold: true);
        pg.Text(10, ph - 15, 7, note1).Text(10, ph - 19, 7, note2);
        ScaleBars(pg, 10, 7, paper);
        pg.Text(pw - 10, 7, 6, "+ centre-punch through the paper at each cross, then drill. D holes: drill to the dashed inner circle, then file to the heavy D.", align: 1);
        pg.Text(pw - 10, 3.5, 6, "Generated from params.json (SwBuild templates); see hardware/mechanical/README.md.", align: 1);
        return pg;
    }

    static void ScaleBars(Pdf.Page pg, double x, double y, string paper)
    {
        pg.Pen(0.3).Line(x, y, x + 100, y);
        for (int i = 0; i <= 10; i++) pg.Line(x + i * 10, y, x + i * 10, y + (i % 5 == 0 ? 2.5 : 1.5));
        pg.Pen(0.1).Text(x + 101.5, y - 0.8, 6, "100 mm");
        double yi = y + 6;
        pg.Pen(0.3).Line(x, yi, x + 4 * 25.4, yi);
        for (int i = 0; i <= 4; i++) pg.Line(x + i * 25.4, yi, x + i * 25.4, yi + 2);
        pg.Pen(0.1).Text(x + 4 * 25.4 + 1.5, yi - 0.8, 6, "4 in");
        pg.Text(x, yi + 4, 6.5, $"Print on {paper} at 100 % (Actual size, no fit-to-page). Measure both bars before you cut.", bold: true);
    }

    static void HoleTable(Pdf pdf, double pw, double ph, string paper, Layout L, List<Hole> lid, List<Hole> fr4)
    {
        var p = L.P; double yc = L.Yc;
        var pg = Sheet(pdf, pw, ph, paper,
            "HOLE TABLE - for marking out with a rule and square",
            "Experiment-side view: X runs toward the excitation end (triax at -X), Y toward the far wall. All in mm.",
            "'From triax edge' and 'from far edge' are measured from the part's own edges; mark from those with a square.");
        double y = ph - 28, row = 4.1;
        double[] col = [10, 32, 64, 84, 104, 128, 152, 172];
        void Row(bool bold, params string[] cells)
        {
            for (int i = 0; i < cells.Length; i++) pg.Text(col[i], y, 6.5, cells[i], bold: bold);
            y -= row;
        }
        void Table(string heading, List<Hole> holes, double x0, double far)
        {
            pg.Text(10, y, 8, heading, bold: true); y -= row + 0.5;
            Row(true, "Feature", "Size", "X from CL", "Y from CL", "From triax edge", "From far edge", "Note");
            foreach (var h in holes.Where(h => !h.Existing).OrderBy(h => h.X).ThenByDescending(h => h.Y))
            {
                string size = h.Flat > 0 ? $"D Ø{h.D:0.##}, flat {h.Flat:0.##}" : $"Ø{h.D:0.#}";
                Row(false, h.Label, size, $"{h.X - (h.Group == "lid" ? 0 : (p.Fr4.X0 + p.Fr4.X1) / 2):0.00}", $"{h.Y - yc:0.00}",
                    $"{h.X - x0:0.00}", $"{far - h.Y:0.00}", h.Note);
            }
            y -= 2;
        }
        Table("Lid (222 x 146; existing screw holes on a 206 x 130 pattern plus the mid-sides)", lid, -p.Lid.Length / 2, yc + p.Lid.Width / 2);
        Table($"FR-4 ({p.Fr4.X1 - p.Fr4.X0:0} x {p.Fr4.Width:0} plus the stud tab, copper up; triax edge is the main edge, so the tab hole is negative)", fr4, p.Fr4.X0, yc + p.Fr4.Width / 2);
    }
}
