namespace SwBuild;

/// <summary>
/// Positions shared by every part, derived from params.json, plus the design rules that must hold.
/// Fixture frame (see measurements.md): origin on the length mid-line at the far long wall, on the
/// lid plate surface; +X toward the excitation end, +Y away from the viewer, +Z up into the shield.
/// </summary>
public sealed class Layout(Params p)
{
    public Params P { get; } = p;

    /// <summary>Width center line: the cavity spans Y = 0 (far wall) to −InnerWidth.</summary>
    public double Yc => -P.Casting.InnerWidth / 2;

    // Z levels.
    public double LidZ0 => -P.Lid.Plate;
    public double Fr4Z0 => P.Fr4.Standoff;
    public double Fr4Z1 => Fr4Z0 + P.Fr4.Thickness;
    public double PtfeZ0 => Fr4Z1 + P.Ptfe.Standoff;
    public double PtfeZ1 => PtfeZ0 + P.Ptfe.Thickness;
    public double BlockZ0 => P.Block.BushingH;
    public double BlockZ1 => BlockZ0 + P.Block.Thickness;
    public double RailTop => LidZ0;
    /// <summary>Bench level: the end posts stand on it; between them the bottom edge is recessed.</summary>
    public double RailBottom => LidZ0 - P.Rails.Height;
    /// <summary>Underside of the bottom flange between the end posts.</summary>
    public double ChordBottom => RailBottom + P.Rails.Recess;
    public double CastingInnerTop => P.Casting.Height - P.Casting.Floor;

    public double RibInnerHalfLength => P.Lid.RibOuterLength / 2 - P.Lid.RibWall;
    public double RibInnerHalfWidth => P.Lid.RibOuterWidth / 2 - P.Lid.RibWall;
    public double PtfeCx => (P.Ptfe.X0 + P.Ptfe.X1) / 2;
    public double BlockCx => (P.Block.X0 + P.Block.X1) / 2;

    /// <summary>The six lid screws: corners plus mid-sides.</summary>
    public IEnumerable<(double X, double Y)> LidScrews()
    {
        double hx = P.Screws.SpanX / 2, hy = P.Screws.SpanY / 2;
        foreach (var x in new[] { -hx, 0, hx })
            foreach (var s in new[] { -1, 1 })
                yield return (x, Yc + s * hy);
    }

    public IEnumerable<(double X, double Y)> LowerStandoffs()
    {
        double i = P.Fr4.StandoffInset, hy = P.Fr4.Width / 2 - i;
        foreach (var x in new[] { P.Fr4.X0 + i, P.Fr4.X1 - i })
            foreach (var s in new[] { -1, 1 })
                yield return (x, Yc + s * hy);
    }

    public IEnumerable<(double X, double Y)> UpperStandoffs()
    {
        double h = P.Ptfe.HolePattern / 2;
        foreach (var sx in new[] { -1, 1 })
            foreach (var sy in new[] { -1, 1 })
                yield return (PtfeCx + sx * h, Yc + sy * h);
    }

    public IEnumerable<(double X, double Y)> BlockBushings()
    {
        double h = P.Block.Length / 2 - P.Block.BushingFromEnd;
        yield return (BlockCx, Yc - h);
        yield return (BlockCx, Yc + h);
    }

    public IEnumerable<(double X, double Y)> BlockPosts()
    {
        var b = P.Block;
        double span = (b.Posts - 1) * b.Pitch;
        foreach (var sx in new[] { -1, 1 })
            for (int i = 0; i < b.Posts; i++)
                yield return (BlockCx + sx * b.RowSpacing / 2, Yc - span / 2 + i * b.Pitch);
    }

    /// <summary>Rail-to-lid screws: heads on top of the lid, into inserts in the rails.</summary>
    public IEnumerable<(double X, double Y)> RailScrews()
    {
        double ym = (P.Rails.YInner + P.Rails.YOuter) / 2;
        foreach (var x in new[] { -55.0, 0, 55.0 })
            foreach (var s in new[] { -1, 1 })
                yield return (x, Yc + s * ym);
    }

    /// <summary>Excitation connectors across Y, listed from the far wall (largest Y) toward the viewer.</summary>
    public IEnumerable<(string Name, double Y)> Excitation()
    {
        var e = P.Excitation;
        double first = Yc + e.Pitch * (e.Order.Length - 1) / 2;
        for (int i = 0; i < e.Order.Length; i++) yield return (e.Order[i], first - i * e.Pitch);
    }

    /// <summary>
    /// Hardware that hangs below the lid where a rail might sit: (x, y, clearance diameter, depth).
    /// The rails get a pocket wherever one of these lands on them.
    /// </summary>
    public IEnumerable<(double X, double Y, double D, double Depth)> UnderLidHardware()
    {
        var b = P.Block; var l = P.Link;
        foreach (var (x, y) in BlockBushings()) yield return (x, y, b.ScrewHeadD, b.ScrewHeadH);
        foreach (var (x, y) in LowerStandoffs()) yield return (x, y, P.Standoff.D, 2.0);   // nylon screw heads
        yield return (ChassisStud.X, ChassisStud.Y, l.NutD, l.HeadH + 0.6);                // chassis stud screw head
    }

    // --- Plane link studs (see params.json "link"). ---
    public (double X, double Y) ChassisStud => (P.Link.Chassis[0], P.Link.Chassis[1]);
    public (double X, double Y) PlaneStud => (P.Link.Plane[0], P.Link.Plane[1]);
    /// <summary>FR-4 tab outline: X from TabX0 to the board's edge, Y from the near edge to TabY1.</summary>
    public (double X0, double Y0, double X1, double Y1) Fr4Tab => (P.Fr4.TabX0, Yc - P.Fr4.Width / 2, P.Fr4.X0, P.Fr4.TabY1);
    /// <summary>FR-4 outline with the tab, counter-clockwise from the tab's near-left corner.</summary>
    public IEnumerable<(double X, double Y)> Fr4Outline()
    {
        var f = P.Fr4; var t = Fr4Tab; double y1 = Yc + f.Width / 2;
        return [(t.X0, t.Y0), (f.X1, t.Y0), (f.X1, y1), (f.X0, y1), (f.X0, t.Y1), (t.X0, t.Y1)];
    }
    /// <summary>Chassis stud, above the lid: star washer, hex nut, then the terminal and thumb nut when linked.</summary>
    public double ChassisNutTop => P.Link.WasherH + P.Link.NutH;
    /// <summary>Plane stud, above the copper: braid's fixed terminal, INNER lead terminal, hex nut, then the parked terminal and thumb nut.</summary>
    public double PlaneNutTop => Fr4Z1 + 2 * P.Link.LugH + P.Link.NutH;
    public double PlaneThumbTop => PlaneNutTop + P.Link.LugH + P.Link.ThumbH;

    static double Dist((double X, double Y) a, (double X, double Y) b) => Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));

    /// <summary>Plan gap between a circle and an axis-aligned rectangle (negative when they overlap).</summary>
    static double GapToRect((double X, double Y) c, double d, (double X0, double Y0, double X1, double Y1) r)
    {
        double dx = Math.Max(Math.Max(r.X0 - c.X, c.X - r.X1), 0), dy = Math.Max(Math.Max(r.Y0 - c.Y, c.Y - r.Y1), 0);
        return Math.Sqrt(dx * dx + dy * dy) - d / 2;
    }

    public double RailY0(int side) => side < 0 ? Yc - P.Rails.YOuter : Yc + P.Rails.YInner;
    public double RailY1(int side) => side < 0 ? Yc - P.Rails.YInner : Yc + P.Rails.YOuter;

    public bool OnRail(double x, double y, double d)
    {
        var r = P.Rails;
        if (x + d / 2 < r.X0 || x - d / 2 > r.X1) return false;
        foreach (var s in new[] { -1, 1 })
            if (y + d / 2 > RailY0(s) && y - d / 2 < RailY1(s)) return true;
        return false;
    }

    /// <summary>Under-lid hardware that lands on a rail and needs a pocket in its top.</summary>
    public IEnumerable<(double X, double Y, double D, double Depth)> RailPockets() =>
        UnderLidHardware().Where(h => OnRail(h.X, h.Y, h.D));

    /// <summary>End posts: solid full height; the rail stands on them alone.</summary>
    public double RailEndBand => P.Rails.PostW;

    /// <summary>Top flange depth: the insert hole plus a skin, so every insert sits in solid material.</summary>
    public double RailTopFlange => P.Inserts.M4.Length + 1 + P.Rails.TopSkin;

    /// <summary>
    /// Triangular windows through each rail, as (X, Z) polygons: a Warren truss between the end posts
    /// and the flanges, Panels panels, struts Strut wide. Each window is the
    /// panel triangle shrunk about its incentre by half a strut, so every member (flange, post,
    /// diagonal) comes out at its nominal width.
    /// </summary>
    public IEnumerable<(double X, double Z)[]> RailWindows()
    {
        var r = P.Rails; double d = r.Strut / 2;
        double a = r.X0 + RailEndBand - d, b = r.X1 - RailEndBand + d;
        double zt = RailTop - RailTopFlange + d, zb = ChordBottom + r.BottomFlange - d;
        int m = r.Panels;
        double X(int j) => a + j * (b - a) / m;
        double Z(int j) => j % 2 == 0 ? zb : zt;   // even nodes on the bottom chord, odd on the top

        var tris = new List<(double X, double Z)[]>
        {
            new[] { (a, zb), (a, zt), (X(1), zt) },                                   // left end
            m % 2 == 0 ? new[] { (X(m - 1), zt), (b, zt), (b, zb) }                   // right end
                       : new[] { (X(m - 1), zb), (b, zb), (b, zt) },
        };
        for (int j = 0; j + 2 <= m; j++) tris.Add(new[] { (X(j), Z(j)), (X(j + 2), Z(j)), (X(j + 1), Z(j + 1)) });
        return tris.Select(t => Shrink(t, d));
    }

    static (double X, double Z)[] Shrink((double X, double Z)[] t, double d)
    {
        double L(int i, int j) => Math.Sqrt(Math.Pow(t[i].X - t[j].X, 2) + Math.Pow(t[i].Z - t[j].Z, 2));
        double l0 = L(1, 2), l1 = L(0, 2), l2 = L(0, 1), per = l0 + l1 + l2;
        double ix = (l0 * t[0].X + l1 * t[1].X + l2 * t[2].X) / per, iz = (l0 * t[0].Z + l1 * t[1].Z + l2 * t[2].Z) / per;
        double area = Math.Abs((t[1].X - t[0].X) * (t[2].Z - t[0].Z) - (t[2].X - t[0].X) * (t[1].Z - t[0].Z)) / 2;
        double k = (2 * area / per - d) / (2 * area / per);
        return t.Select(p => (ix + (p.X - ix) * k, iz + (p.Z - iz) * k)).ToArray();
    }

    static double Inradius((double X, double Z)[] t)
    {
        double L(int i, int j) => Math.Sqrt(Math.Pow(t[i].X - t[j].X, 2) + Math.Pow(t[i].Z - t[j].Z, 2));
        double area = Math.Abs((t[1].X - t[0].X) * (t[2].Z - t[0].Z) - (t[2].X - t[0].X) * (t[1].Z - t[0].Z)) / 2;
        return 2 * area / (L(0, 1) + L(1, 2) + L(0, 2));
    }

    /// <summary>Diagonal angle from horizontal, in degrees, between the flange centre lines.</summary>
    public double StrutAngle()
    {
        var r = P.Rails; double d = r.Strut / 2;
        double span = r.X1 - r.X0 - 2 * RailEndBand + 2 * d;
        double rise = (RailTop - RailTopFlange + d) - (ChordBottom + r.BottomFlange - d);
        return Math.Atan2(rise, span / r.Panels) * 180 / Math.PI;
    }

    // Cross beams: part of rail-far, spanning the gap to rail-near's inner face, flush with the bottom flange.
    public IEnumerable<double> BeamXs() => [-P.Beams.X, P.Beams.X];
    public double BeamZ0 => ChordBottom;
    public double BeamZ1 => ChordBottom + P.Rails.BottomFlange;
    public double BeamAxisZ => (BeamZ0 + BeamZ1) / 2;
    /// <summary>Counterbore depth in rail-near's outer face, so the screw engages the full insert length.</summary>
    public double BeamCounterbore => (P.Rails.YOuter - P.Rails.YInner) - (P.Beams.ScrewL - P.Inserts.M4.Length);

    /// <summary>Fraction of the plain rail block the windows remove.</summary>
    public double RailHollowFraction()
    {
        var r = P.Rails;
        double area = RailWindows().Sum(t => Math.Abs((t[1].X - t[0].X) * (t[2].Z - t[0].Z) - (t[2].X - t[0].X) * (t[1].Z - t[0].Z)) / 2);
        return area / ((r.X1 - r.X0) * (RailTop - RailBottom));
    }

    /// <summary>Turret holes in the PTFE plate (absolute X, Y): the module set plus the press-fit test hole.</summary>
    public IEnumerable<(double X, double Y, bool Test)> TurretHoles() =>
        P.ModuleTurrets.Select(t => (PtfeCx + t[0], Yc + t[1], false))
            .Append((PtfeCx + P.TestTurret[0], Yc + P.TestTurret[1], true));

    /// <summary>Sparse M3 accessory grid (absolute X, Y): Count × Count tapped holes at Pitch, centred on the plate.</summary>
    public IEnumerable<(double X, double Y)> M3Holes()
    {
        var g = P.M3Grid; double first = -(g.Count - 1) * g.Pitch / 2;
        for (int i = 0; i < g.Count; i++)
            for (int k = 0; k < g.Count; k++)
                yield return (PtfeCx + first + i * g.Pitch, Yc + first + k * g.Pitch);
    }

    /// <summary>Jig sight windows (centre X, Y; square of side SightWindow): one in the middle of each grid cell.</summary>
    public IEnumerable<(double X, double Y)> JigWindows()
    {
        var g = P.M3Grid; double first = -(g.Count - 2) * g.Pitch / 2;
        for (int i = 0; i < g.Count - 1; i++)
            for (int k = 0; k < g.Count - 1; k++)
                yield return (PtfeCx + first + i * g.Pitch, Yc + first + k * g.Pitch);
    }

    /// <summary>
    /// Tapping jig footprint (absolute X, Y, counter-clockwise): a square of half-side Centre over the grid,
    /// with an arm of width ArmW along each diagonal out to a standoff pin, squared off ArmW/2 past it.
    /// </summary>
    public List<(double X, double Y)> TapJigOutline()
    {
        var t = P.TapJig; double c = t.Centre, w = t.ArmW / 2, k = w * Math.Sqrt(2);
        double e = P.Ptfe.HolePattern / 2 + w;
        (double X, double Y)[] q = [(c, c - k), (e, e - k), (e, e), (e - k, e), (c - k, c)];
        var pts = new List<(double X, double Y)>();
        foreach (var (sx, sy) in new[] { (1, 1), (-1, 1), (-1, -1), (1, -1) })
            foreach (var (x, y) in sx * sy > 0 ? q : q.Reverse())
                pts.Add((PtfeCx + sx * x, Yc + sy * y));
        return pts;
    }

    /// <summary>Distance from a point to a polygon's boundary; negative inside.</summary>
    static double PolyGap((double X, double Y) a, IReadOnlyList<(double X, double Y)> poly)
    {
        double best = double.MaxValue; bool inside = false;
        for (int i = 0, j = poly.Count - 1; i < poly.Count; j = i++)
        {
            var (p, q) = (poly[i], poly[j]);
            if ((p.Y > a.Y) != (q.Y > a.Y) && a.X < (q.X - p.X) * (a.Y - p.Y) / (q.Y - p.Y) + p.X) inside = !inside;
            double dx = q.X - p.X, dy = q.Y - p.Y;
            double u = Math.Clamp(((a.X - p.X) * dx + (a.Y - p.Y) * dy) / (dx * dx + dy * dy), 0, 1);
            best = Math.Min(best, Dist(a, (p.X + u * dx, p.Y + u * dy)));
        }
        return inside ? -best : best;
    }

    /// <summary>Tapping jig rules: the bore guides the shank and clears the thread, the tower top stays under the
    /// wrench for the whole stroke, and the jig keeps clear of every turret and inside the plate.</summary>
    void CheckTapJig()
    {
        var t = P.TapJig; var g = P.M3Grid;
        Require(t.BoreD - t.TapShankD >= 0.05 && t.BoreD - t.TapShankD <= 0.3,
            $"tap guide bore Ø{t.BoreD} should run 0.05–0.3 over the Ø{t.TapShankD} tap shank");
        Require(t.BoreD >= 3.0 + 0.2, $"tap guide bore Ø{t.BoreD} must clear the M3 thread by 0.2");
        double stroke = P.Ptfe.Thickness + t.TapChamferL;
        double wrenchLow = t.TapL - t.TapSquareL - t.WrenchBelowSquare - stroke;
        Require(t.Top <= wrenchLow - 1, $"tap jig top {t.Top} above the plate meets the wrench at the end of the stroke (wrench nose ends at {wrenchLow:0.#}; keep 1 clear)");
        Require(t.Top - t.TapThreadL >= 4, $"tap jig guides only {t.Top - t.TapThreadL:0.#} mm of shank when the tap starts (keep 4)");
        Require(t.TowerD - t.BoreD >= 2 * 2 && t.TowerD - t.PinD >= 2 * 2, $"tap jig tower Ø{t.TowerD} leaves under 2 mm of wall");
        Require(g.Pitch - t.TowerD >= 2, $"tap jig towers Ø{t.TowerD} at {g.Pitch} pitch are under 2 mm apart");
        Require(t.TowerD <= t.ArmW, "tap jig pin bosses are wider than the arms");
        Require((g.Count - 1) * g.Pitch / 2 + t.TowerD / 2 <= t.Centre, "tap jig towers overhang the centre square");
        Require(t.Base >= 4 && t.PinTop >= t.Base + 4 && t.PinTop <= t.Top, "tap jig base under 4, or pin bosses not 4 above it and below the tops");
        var outline = TapJigOutline();
        Require(outline.All(q => Math.Abs(q.X - PtfeCx) <= P.Ptfe.Width / 2 - 1 && Math.Abs(q.Y - Yc) <= P.Ptfe.Width / 2 - 1),
            "tap jig overhangs the PTFE plate");
        foreach (var (x, y, _) in TurretHoles())
        {
            double gap = PolyGap((x, y), outline) - P.Turret.FlangeD / 2;
            Require(gap >= 2, $"tap jig comes {gap:0.#} mm from the turret at ({x - PtfeCx:0.#}, {y - Yc:0.#}); keep 2, so it fits with turrets in");
        }
    }

    /// <summary>Design rules; fail early with the reason.</summary>
    public void Check()
    {
        var p = P;
        Require(p.Lid.Plate <= 3.18, $"lid plate {p.Lid.Plate} exceeds the BJ770 maximum panel thickness 3.18");
        Require(p.Fr4.X0 >= -RibInnerHalfLength && p.Fr4.X1 <= RibInnerHalfLength, "FR-4 extends past the lid rib");
        double bossInner = p.Screws.SpanY / 2 - p.Casting.BossD / 2;
        Require(p.Fr4.Width / 2 + 1 <= bossInner, $"FR-4 half-width {p.Fr4.Width / 2} needs notches: mid-side bosses start at {bossInner:0.#}");
        Require(p.Ptfe.X0 >= p.Fr4.X0 && p.Ptfe.X1 <= p.Fr4.X1 && p.Ptfe.Width <= p.Fr4.Width, "PTFE plate overhangs the FR-4");
        Require(p.Block.Length <= p.Lid.RibOuterWidth, $"terminal block {p.Block.Length} is longer than the rib's outer width {p.Lid.RibOuterWidth}: the casting would hit it");
        double bushEdge = p.Block.Length / 2 - p.Block.BushingFromEnd + p.Block.BushingD / 2;
        Require(bushEdge <= RibInnerHalfWidth - 0.3, $"terminal block bushings ({bushEdge:0.##} from center) hit the rib (inner face at {RibInnerHalfWidth:0.##})");
        Require(BlockZ0 - 0.35 > p.Lid.RibHeight, "terminal block tails do not clear the rib");
        Require(p.Block.X0 > p.Ptfe.X1 && p.Block.X0 > p.Fr4.X1, "terminal block overlaps the FR-4 or PTFE plate");
        Require(p.Triax.X + p.Triax.BodyD / 2 < p.Fr4.X0 - 1, "triax body reaches the FR-4 edge");
        CheckLink();
        double exHalf = Math.Max(p.Banana.RingD, p.Bnc.NutD) / 2;
        Require(p.Block.X1 < p.Excitation.X - exHalf - 1, "terminal block crowds the excitation connectors");
        Require(Math.Abs(p.Triax.X) + p.Triax.NutD / 2 <= RibInnerHalfLength, "triax nut outside the rib");
        foreach (var (name, d, f) in new[] { ("triax", p.Triax.HoleD, p.Triax.Flat), ("bnc", p.Bnc.HoleD, p.Bnc.Flat), ("banana", p.Banana.HoleD, p.Banana.Flat) })
            Require(f >= d / 2 * 0.6 && f < d / 2 - 0.2, $"{name} D-cutout flat {f} must sit inside the Ø{d} circle (is `flat` missing from params.json?)");
        Require(p.Excitation.X + exHalf <= RibInnerHalfLength, "excitation connectors outside the rib");
        Require(p.Rails.YOuter + 2 <= p.Screws.SpanY / 2 - p.Screws.HeadD / 2, "rails cover the lid screw heads");
        // Planned M4 thumb screws: heads clear of the rails by 2 mm, a sound boss wall, and reach inside the boss hole.
        var thumb = p.Screws.Thumb;
        foreach (var (x, y) in LidScrews())
            foreach (var s in new[] { -1, 1 })
            {
                double gap = GapToRect((x, y), thumb.HeadD, (p.Rails.X0, RailY0(s), p.Rails.X1, RailY1(s)));
                Require(gap >= 2, $"M4 thumb screw head Ø{thumb.HeadD} at ({x:0}, {y:0.#}) comes {gap:0.#} mm from a rail (keep 2)");
            }
        Require(thumb.HoleD >= 4.3 && thumb.HoleD <= 4.8, $"M4 lid clearance hole Ø{thumb.HoleD} should be 4.3–4.8");
        Require((p.Casting.BossD - 4) / 2 >= 2, $"Ø{p.Casting.BossD} boss leaves under 2 mm of wall round an M4 thread");
        double reach = thumb.ThreadL - p.Lid.Plate;
        Require(reach >= 6 && reach <= p.Casting.BossHoleDepth - 1, $"M4 × {thumb.ThreadL} thumb screw reaches {reach:0.#} mm into the boss: keep 6 … {p.Casting.BossHoleDepth - 1} (boss hole depth less 1)");
        var rl = p.Rails; var m4 = p.Inserts.M4;
        Require(rl.YOuter - rl.YInner >= m4.BossOd, "rail is narrower than the M4 insert boss");
        Require(rl.TopSkin >= 1.2, "rail top skin under 1.2 mm is too thin to carry the lid");
        Require(rl.Recess >= 0.5 && rl.Recess <= 3, $"rail bottom recess {rl.Recess} should be 0.5–3 mm: enough to stop rocking, not enough to weaken the chord");
        Require(rl.PostW >= 14, $"rail end posts {rl.PostW} wide cannot take a 12 mm stick-on bumper");
        double engage = rl.ScrewL - p.Lid.Plate;
        Require(engage >= 0.8 * m4.Length && engage <= m4.Length + 0.8, $"M4 × {rl.ScrewL} rail screw engages {engage:0.#} mm of the {m4.Length} mm insert");
        foreach (var (x, y) in RailScrews())
            Require(!UnderLidHardware().Any(h => Math.Abs(h.X - x) < (h.D + m4.Hole) / 2 + 1 && Math.Abs(h.Y - y) < (h.D + m4.Hole) / 2 + 1),
                $"rail insert at X {x} collides with a pocket");
        foreach (var h in RailPockets())
            Require(h.Depth + 0.5 < RailTopFlange - 1, "a rail pocket breaks through the top flange");
        Require(rl.Panels >= 2 && rl.Panels % 2 == 0, "rails.panels must be even and at least 2, so the truss is symmetric");
        double ang = StrutAngle();
        Require(ang >= 45 && ang <= 70, $"truss diagonals at {ang:0}° from horizontal; keep 45–70° (change rails.panels)");
        foreach (var w in RailWindows())
            Require(Inradius(w) >= Math.Max(3, P.Rails.WindowRadius + 1), "a rail window is too small for its corner radius; raise panels' size, or lower strut or windowRadius");
        // Cross beams.
        var bm = p.Beams;
        Require(bm.Width >= m4.BossOd && rl.BottomFlange >= m4.BossOd, $"beam {bm.Width} × {rl.BottomFlange} is smaller than the M4 insert boss {m4.BossOd}");
        Require(rl.BottomFlange - bm.CounterboreD >= 2 * 2, $"beam counterbore Ø{bm.CounterboreD} leaves under 2 mm of bottom flange above and below it");
        Require(bm.CounterboreD >= rl.ScrewHeadD + 0.4 && bm.ScrewHoleD > 4, "beam counterbore or clearance hole too small for the M4 screw");
        double clamp = rl.YOuter - rl.YInner - BeamCounterbore;
        Require(BeamCounterbore >= rl.ScrewHeadH + 0.5, $"M4 × {bm.ScrewL} beam screw: the counterbore ({BeamCounterbore:0.#}) cannot sink its head; use a longer screw");
        Require(clamp >= 4, $"M4 × {bm.ScrewL} beam screw clamps only {clamp:0.#} mm of rail-near; use a shorter screw");
        double cableEdge = Math.Min(p.Excitation.X - Math.Max(p.Bnc.PlugD, p.Banana.PlugD) / 2, -p.Triax.X - p.Triax.PlugD / 2);
        Require(bm.X + bm.Width / 2 + 5 <= cableEdge, $"cross beams at ±{bm.X} reach within 5 mm of the cable drops (from {cableEdge:0.#})");
        Require(bm.X + bm.Width / 2 <= rl.X1 && bm.X - bm.Width / 2 >= 0, "cross beams are off the rails");
        foreach (var w in RailWindows()) Solid.RoundCorners(w.Select(q => (q.X, q.Z)).ToArray(), P.Rails.WindowRadius);   // throws if a corner arc does not fit
        // PTFE plate: every hole inside the plate with an edge margin, and clear of the others.
        var g = p.M3Grid;
        Require(g.Count >= 2 && g.TapDrillD >= 2.4 && g.TapDrillD <= 2.6, $"M3 grid: at least 2 × 2, tap drill 2.4–2.6 (is {g.TapDrillD})");
        foreach (var (x, y) in M3Holes())
            foreach (var t in TurretHoles())
            {
                double dist = Math.Sqrt(Math.Pow(t.X - x, 2) + Math.Pow(t.Y - y, 2));
                Require(dist >= g.MinToTurret, $"M3 hole at ({x - PtfeCx:0.#}, {y - Yc:0.#}) from the plate centre is {dist:0.#} mm from a turret; keep {g.MinToTurret}");
            }
        // M3 holes count as Ø5.5 (a screw head or washer) for spacing.
        var holes = TurretHoles().Select(t => (t.X, t.Y, D: p.Turret.FlangeD))
            .Concat(UpperStandoffs().Select(s => (s.X, s.Y, D: p.Standoff.D)))
            .Concat(M3Holes().Select(m => (m.X, m.Y, D: 5.5))).ToList();
        foreach (var h in holes)
        {
            double margin = Math.Min(Math.Min(h.X - p.Ptfe.X0, p.Ptfe.X1 - h.X), p.Ptfe.Width / 2 - Math.Abs(h.Y - Yc)) - h.D / 2;
            Require(margin >= 2, $"PTFE hole at ({h.X:0.#}, {h.Y:0.#}) is {margin:0.#} mm from the plate edge");
            foreach (var o in holes)
                if (o != h) Require(Math.Sqrt(Math.Pow(o.X - h.X, 2) + Math.Pow(o.Y - h.Y, 2)) >= (o.D + h.D) / 2 + 2, $"PTFE holes at ({h.X:0.#}, {h.Y:0.#}) and ({o.X:0.#}, {o.Y:0.#}) are too close");
        }
        var j = p.Jig;
        Require(p.Turret.HoleD < p.Turret.BushingD, "turret hole must be smaller than the bushing for a press fit");
        Require(j.Skirt < p.Ptfe.Thickness - 1, "jig skirt must be shorter than the plate so the clamp bears on the plate");
        foreach (var (wx, wy) in JigWindows())
            Require(holes.All(h => Math.Max(Math.Abs(h.X - wx), Math.Abs(h.Y - wy)) - 1 >= j.SightWindow / 2 + 2),
                $"jig sight window at ({wx - PtfeCx:0.#}, {wy - Yc:0.#}) comes within 2 mm of a guide hole");
        CheckTapJig();
        // Turret press tool: the bore swallows the pin, the tip bears on the flange, and the body clears
        // turrets already pressed in.
        var pt = p.PressTool; var tu = p.Turret;
        Require(pt.BoreD >= tu.PinD + 0.5, $"press tool bore Ø{pt.BoreD} is too tight for the Ø{tu.PinD} turret pin (printed holes shrink)");
        Require((tu.FlangeD - pt.BoreD) / 2 >= 0.5, $"press tool bore Ø{pt.BoreD} leaves under 0.5 mm of the Ø{tu.FlangeD} flange to push on");
        Require(pt.BoreDepth >= tu.PinH + 0.25 + 1, $"press tool bore depth {pt.BoreDepth} would bottom on the pin ({tu.PinH} + 0.25 tolerance)");
        Require(pt.ShankD <= 13 && pt.BodyD >= pt.ShankD + 4, "press tool shank must fit a 13 mm chuck, with at least a 2 mm lip");
        var th = TurretHoles().ToList();
        double nearest = th.SelectMany(a => th.Where(b => b != a).Select(b => Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2)))).Min();
        Require(pt.BodyD / 2 <= nearest - tu.FlangeD / 2 - 1, $"press tool body Ø{pt.BodyD} hits a neighbouring turret ({nearest:0.#} mm away)");
        double top = PtfeZ1 + p.Turret.FlangeH + p.Turret.PinH;
        Require(top < CastingInnerTop - 10, $"module turrets ({top:0.#}) leave under 10 mm below the casting floor ({CastingInnerTop:0.#})");
    }

    /// <summary>
    /// Plane link studs. Both positions of the free terminal must fit: parked on the plane stud (as
    /// modelled) and linked to the chassis stud, each time with the thumb nut on top. Finger room is a
    /// 2 mm plan gap around each Ø11 thumb nut, more toward the other stud.
    /// </summary>
    void CheckLink()
    {
        var p = P; var l = p.Link; var f = p.Fr4; var tab = Fr4Tab;
        var cs = ChassisStud; var ps = PlaneStud; double r = l.ThumbD / 2;
        Require(f.TabX0 < f.X0 && f.TabX0 >= -RibInnerHalfLength + 2, $"FR-4 tab x0 {f.TabX0} must lie between the rib and the board edge {f.X0}");
        Require(f.TabY1 > tab.Y0, "FR-4 tab: tabY1 must lie above the board's near edge");
        Require(GapToRect((p.Triax.X, Yc), p.Triax.NutD, tab) >= 5, "FR-4 tab comes within 5 mm of the triax nut");
        // Plane stud: on the tab, terminals on copper, thumb nut outside the PTFE plate and clear of the standoffs.
        double lugEdge = Math.Min(Math.Min(ps.X - tab.X0, tab.Y1 - ps.Y), ps.Y - tab.Y0) - l.LugD / 2;
        Require(ps.X < f.X0 && lugEdge >= 1, $"plane stud ring terminal comes {lugEdge:0.#} mm from the tab edge (keep 1)");
        var ptfe = (p.Ptfe.X0, Yc - p.Ptfe.Width / 2, p.Ptfe.X1, Yc + p.Ptfe.Width / 2);
        double gPtfe = GapToRect(ps, l.ThumbD, ptfe);
        Require(PlaneThumbTop < PtfeZ0 || gPtfe >= 2, $"plane stud thumb nut (top Z {PlaneThumbTop:0.#}) comes {gPtfe:0.#} mm from the PTFE plate (keep 2)");
        foreach (var s in LowerStandoffs().Concat(UpperStandoffs()))
            Require(Dist(ps, s) - r - p.Standoff.D / 2 >= 2, $"plane stud thumb nut comes within 2 mm of the standoff at ({s.X:0.#}, {s.Y:0.#})");
        // Chassis stud: in the lid, clear of the tab (its screw tip rises toward it), the triax nut and the rib.
        Require(GapToRect(cs, l.ThumbD, tab) >= 2 && GapToRect(cs, l.ThumbD, (f.X0, tab.Y0, f.X1, Yc + f.Width / 2)) >= 2,
            "chassis stud thumb nut comes within 2 mm of the FR-4 in plan");
        Require(Dist(cs, (p.Triax.X, Yc)) - r - p.Triax.NutD / 2 >= 5, "chassis stud thumb nut comes within 5 mm of the triax nut");
        Require(RibInnerHalfLength - Math.Abs(cs.X) - r >= 2 && RibInnerHalfWidth - Math.Abs(cs.Y - Yc) - r >= 2, "chassis stud thumb nut is within 2 mm of the rib");
        Require(Dist(cs, ps) >= l.ThumbD + 5, $"link studs {Dist(cs, ps):0.#} apart leave under 5 mm of finger room between the thumb nuts");
        // Screw lengths: each thumb nut takes 3 mm of thread to its full height, and the chassis screw tip stays under the FR-4.
        double planeEngage = l.PlaneScrewL - f.Thickness - (PlaneNutTop - Fr4Z1) - l.LugH;
        double chassisEngage = l.ChassisScrewL - p.Lid.Plate - ChassisNutTop - l.LugH;
        Require(planeEngage >= 3 && planeEngage <= l.ThumbH, $"M3 × {l.PlaneScrewL} plane stud engages {planeEngage:0.#} mm of the thumb nut (3 … {l.ThumbH})");
        Require(chassisEngage >= 3 && chassisEngage <= l.ThumbH, $"M3 × {l.ChassisScrewL} chassis stud engages {chassisEngage:0.#} mm of the thumb nut (3 … {l.ThumbH})");
        Require(Fr4Z0 - l.HeadH >= 2, "plane stud screw head under the FR-4 comes within 2 mm of the lid");
    }

    static void Require(bool ok, string why)
    {
        if (!ok) throw new InvalidDataException("params.json: " + why);
    }

    public override string ToString() =>
        $"  Yc {Yc:0.##}; FR-4 Z {Fr4Z0}…{Fr4Z1}; PTFE Z {PtfeZ0}…{PtfeZ1:0.##}; block Z {BlockZ0}…{BlockZ1}; rails Z {RailBottom}…{RailTop} (recess {P.Rails.Recess} between the posts)\n" +
        $"  excitation: {string.Join(", ", Excitation().Select(e => $"{e.Name}@Y{e.Y:0.##}"))}\n" +
        $"  rails: {RailWindows().Count()} truss windows, diagonals {StrutAngle():0}°, {RailHollowFraction():P0} open; " +
        $"beams at X ±{P.Beams.X}, Z {BeamZ0}…{BeamZ1}, counterbore {BeamCounterbore:0.#} deep\n  PTFE turret holes {TurretHoles().Count()} (incl. test), M3 tapped {M3Holes().Count()} at {P.M3Grid.Pitch} pitch, standoff {UpperStandoffs().Count()}";
}
