using SolidWorks.Interop.sldworks;

namespace SwBuild;

/// <summary>
/// A part described as prisms (boxes, rings, cylinders, polygons) and prism cuts in the fixture
/// frame. Every feature is a sketch on a default reference plane, extruded or cut between two
/// levels along that plane's normal, using the direction flags measured by Sw.CalibratePrisms.
///
/// Frame mapping: fixture (X, Y, Z) → Sw design (X, −Y, Z) → model (X, −Y, −Z). That is a 180°
/// rotation about X, so nothing is mirrored.
/// </summary>
public sealed class Solid
{
    /// <summary>Prism axis in the fixture frame.</summary>
    public enum Axis { X = 0, Y = 1, Z = 2 }

    // Shapes are in the plane's own (u, v) coordinates: Z prisms (X, Y), Y prisms (X, Z), X prisms (Y, Z).
    abstract record Shape;
    sealed record Rect(double U0, double V0, double U1, double V1) : Shape;
    sealed record RingShape(double U0, double V0, double U1, double V1, double Wall) : Shape;
    sealed record Circle(double U, double V, double D) : Shape;
    sealed record Poly((double U, double V)[] Pts, double Radius) : Shape;
    /// <summary>Circle of diameter D with one flat at distance Flat from the centre, on the side (NU, NV) points to.</summary>
    sealed record DCircle(double U, double V, double D, double Flat, double NU, double NV) : Shape;
    sealed record Op(bool Cut, Axis Axis, double A0, double A1, Shape Shape, bool Alone);

    readonly List<Op> _ops = [];

    static Rect R(double u0, double v0, double u1, double v1) => new(Math.Min(u0, u1), Math.Min(v0, v1), Math.Max(u0, u1), Math.Max(v0, v1));

    public Solid Box(double x0, double y0, double x1, double y1, double z0, double z1) => Add(new(false, Axis.Z, z0, z1, R(x0, y0, x1, y1), false));

    public Solid CutBox(double x0, double y0, double x1, double y1, double z0, double z1) => Add(new(true, Axis.Z, z0, z1, R(x0, y0, x1, y1), false));

    /// <summary>Rectangular wall of the given thickness, inside the outer rectangle (Z prism).</summary>
    public Solid Ring(double x0, double y0, double x1, double y1, double wall, double z0, double z1)
    {
        var r = R(x0, y0, x1, y1);
        return Add(new(false, Axis.Z, z0, z1, new RingShape(r.U0, r.V0, r.U1, r.V1, wall), true));
    }

    /// <summary>Polygon prism along Z, sharp corners; points are (X, Y) and need not be convex.</summary>
    public Solid PolyZ(IEnumerable<(double X, double Y)> pts, double z0, double z1) =>
        Add(new(false, Axis.Z, z0, z1, new Poly(pts.Select(q => (q.X, q.Y)).ToArray(), 0), false));

    public Solid Cyl(double x, double y, double d, double z0, double z1) => Add(new(false, Axis.Z, z0, z1, new Circle(x, y, d), false));

    public Solid CutCyl(double x, double y, double d, double z0, double z1) => Add(new(true, Axis.Z, z0, z1, new Circle(x, y, d), false));

    /// <summary>D-shaped hole along Z: diameter d, one flat `flat` from the centre, facing the unit direction (nx, ny).</summary>
    public Solid CutDHole(double x, double y, double d, double flat, double nx, double ny, double z0, double z1)
    {
        if (flat <= 0 || flat >= d / 2) throw new ArgumentException($"D hole Ø{d}: flat {flat} must be between 0 and the radius");
        return Add(new(true, Axis.Z, z0, z1, new DCircle(x, y, d, flat, nx, ny), false));
    }

    /// <summary>Box along Y, from y0 to y1, with section x0…x1 × z0…z1.</summary>
    public Solid BoxY(double x0, double z0, double x1, double z1, double y0, double y1) =>
        Add(new(false, Axis.Y, Math.Min(y0, y1), Math.Max(y0, y1), R(x0, z0, x1, z1), false));

    /// <summary>Cylinder along Y at (x, z), from y0 to y1.</summary>
    public Solid CylY(double x, double z, double d, double y0, double y1) =>
        Add(new(false, Axis.Y, Math.Min(y0, y1), Math.Max(y0, y1), new Circle(x, z, d), false));

    public Solid CutCylY(double x, double z, double d, double y0, double y1) =>
        Add(new(true, Axis.Y, Math.Min(y0, y1), Math.Max(y0, y1), new Circle(x, z, d), false));

    /// <summary>Convex polygon window through Y, from y0 to y1; points are (X, Z). Corners are rounded to `radius` (0 = sharp).</summary>
    public Solid CutPolyY(IEnumerable<(double X, double Z)> pts, double y0, double y1, double radius = 0) =>
        Add(new(true, Axis.Y, Math.Min(y0, y1), Math.Max(y0, y1), new Poly(pts.ToArray(), radius), false));

    Solid Add(Op op)
    {
        if (op.A1 <= op.A0) throw new ArgumentException($"empty range {op.A0}…{op.A1} along {op.Axis}");
        _ops.Add(op);
        return this;
    }

    /// <summary>Part appearance: RGB 0–1 and transparency 0 (opaque) – 1.</summary>
    public sealed record Look(double R, double G, double B, double Transparency = 0);

    /// <summary>
    /// Builds the part, colours it, saves {dir}/{name}.SLDPRT and closes it; printable parts also get
    /// a 3MF, a STEP and a PNG in printDir. Returns the SLDPRT path.
    /// </summary>
    public string Build(SldWorks app, string dir, string name, Look look, string? printDir = null)
    {
        ModelDoc2 doc = Sw.NewPart(app);
        try
        {
            using (Sw.Quiet(app, doc))
            {
                // Adds first, then cuts. Shapes sharing an axis and range go into one sketch (they must
                // not overlap); rings always get their own sketch.
                foreach (var group in Groups(cut: false)) Feature(app, doc, group, cut: false);
                foreach (var group in Groups(cut: true))
                {
                    double before = Sw.VolumeMm3(doc);
                    Feature(app, doc, group, cut: true);
                    if (Sw.VolumeMm3(doc) > before - 1e-3)
                        throw new InvalidOperationException($"{name}: cut along {group[0].Axis} at {group[0].A0}…{group[0].A1} removed no material.");
                }
            }
            double v = Sw.VolumeMm3(doc);
            if (v <= 0) throw new InvalidOperationException($"{name}: empty part.");
            Sw.Colour(doc, look.R, look.G, look.B, look.Transparency);
            string path = Path.Combine(dir, name + ".SLDPRT");
            Sw.SaveAs(doc, path);
            if (printDir != null)
            {
                Sw.SolidBody(doc);   // a printed part must be exactly one body
                // Printable copies in the fixture frame; the slicer lays them on the face named in the README.
                Directory.CreateDirectory(printDir);
                Sw.SaveAs(doc, Path.Combine(printDir, name + ".3mf"));
                Sw.SaveAs(doc, Path.Combine(printDir, name + ".step"));
                Sw.SaveViewAlong(app, doc, Path.Combine(printDir, name + ".png"), 0.6, 1.0, 0.9, 0, 0, 1);
            }
            Sw.Log($"{name}: {v:N0} mm³");
            return path;
        }
        finally
        {
            app.CloseDoc(doc.GetTitle());
        }
    }

    IEnumerable<List<Op>> Groups(bool cut)
    {
        var ops = _ops.Where(o => o.Cut == cut).ToList();
        foreach (var alone in ops.Where(o => o.Alone)) yield return [alone];
        foreach (var g in ops.Where(o => !o.Alone).GroupBy(o => (o.Axis, o.A0, o.A1))) yield return g.ToList();
    }

    /// <summary>Design point for in-plane (u, v) on the plane normal to the given fixture axis.</summary>
    static (double X, double Y, double Z) Design(Axis axis, double u, double v) => axis switch
    {
        Axis.Z => (u, -v, 0),   // (X, Y)
        Axis.Y => (u, 0, v),    // (X, Z)
        _ => (0, -u, v),        // (Y, Z)
    };

    static void Feature(SldWorks app, ModelDoc2 doc, List<Op> group, bool cut)
    {
        var axis = group[0].Axis;
        Sw.SelectEntities(doc, [Sw.PlaneNormalTo(doc, (int)axis)]);
        using (var sk = new Sw.ModelSketch(app, doc))
        {
            void Rect(double u0, double v0, double u1, double v1)
            {
                var a = Design(axis, u0, v0); var b = Design(axis, u1, v1);
                sk.Rect(a.X, a.Y, a.Z, b.X, b.Y, b.Z);
            }
            foreach (var op in group)
            {
                switch (op.Shape)
                {
                    case Rect r:
                        Rect(r.U0, r.V0, r.U1, r.V1);
                        break;
                    case RingShape g:
                        Rect(g.U0, g.V0, g.U1, g.V1);
                        Rect(g.U0 + g.Wall, g.V0 + g.Wall, g.U1 - g.Wall, g.V1 - g.Wall);
                        break;
                    case Circle c:
                        var p = Design(axis, c.U, c.V);
                        sk.Circle(p.X, p.Y, p.Z, c.D);
                        break;
                    case DCircle dc:
                    {
                        // Chord at Flat along the normal; the arc runs round the far side.
                        double r = dc.D / 2, h = Math.Sqrt(r * r - dc.Flat * dc.Flat);
                        double fu = dc.U + dc.NU * dc.Flat, fv = dc.V + dc.NV * dc.Flat;
                        var e1 = Design(axis, fu - dc.NV * h, fv + dc.NU * h);
                        var e2 = Design(axis, fu + dc.NV * h, fv - dc.NU * h);
                        var mid = Design(axis, dc.U - dc.NU * r, dc.V - dc.NV * r);
                        sk.Arc3(e1.X, e1.Y, e1.Z, e2.X, e2.Y, e2.Z, mid.X, mid.Y, mid.Z);
                        sk.Line(e1.X, e1.Y, e1.Z, e2.X, e2.Y, e2.Z);
                        break;
                    }
                    case Poly poly when poly.Radius <= 0:
                        sk.Polygon(poly.Pts.Select(q => Design(axis, q.U, q.V)).ToArray());
                        break;
                    case Poly poly:
                        // Each corner becomes a tangent arc; straight lines join the tangent points.
                        var corners = RoundCorners(poly.Pts, poly.Radius);
                        for (int i = 0; i < corners.Length; i++)
                        {
                            var c = corners[i]; var n = corners[(i + 1) % corners.Length];
                            var (t1, t2, m) = (Design(axis, c.In.U, c.In.V), Design(axis, c.Out.U, c.Out.V), Design(axis, c.Mid.U, c.Mid.V));
                            sk.Arc3(t1.X, t1.Y, t1.Z, t2.X, t2.Y, t2.Z, m.X, m.Y, m.Z);
                            var nx = Design(axis, n.In.U, n.In.V);
                            sk.Line(t2.X, t2.Y, t2.Z, nx.X, nx.Y, nx.Z);
                        }
                        break;
                }
            }
        }
        // Fixture Y is design −Y, so a fixture Y range [a0, a1] is design [−a1, −a0].
        double a0 = group[0].A0, a1 = group[0].A1;
        double start = axis == Axis.Y ? -a1 : a0;
        Sw.Prism(doc, (int)axis, cut, start, a1 - a0);
    }

    /// <summary>
    /// Tangent points and arc midpoint for rounding each corner of a convex polygon to radius r:
    /// In lies on the edge from the previous corner, Out on the edge to the next one.
    /// </summary>
    public static ((double U, double V) In, (double U, double V) Out, (double U, double V) Mid)[] RoundCorners((double U, double V)[] p, double r)
    {
        int n = p.Length;
        var result = new ((double U, double V), (double U, double V), (double U, double V))[n];
        for (int i = 0; i < n; i++)
        {
            var c = p[i]; var a = p[(i + n - 1) % n]; var b = p[(i + 1) % n];
            (double U, double V) ua = Unit(a.U - c.U, a.V - c.V), ub = Unit(b.U - c.U, b.V - c.V);
            double half = Math.Acos(Math.Clamp(ua.U * ub.U + ua.V * ub.V, -1, 1)) / 2;
            double t = r / Math.Tan(half), toCentre = r / Math.Sin(half);
            if (t >= Dist(a, c) / 2 || t >= Dist(b, c) / 2)
                throw new InvalidOperationException($"corner radius {r} does not fit the polygon corner at ({c.U:0.#}, {c.V:0.#}).");
            var bis = Unit(ua.U + ub.U, ua.V + ub.V);
            result[i] = ((c.U + ua.U * t, c.V + ua.V * t), (c.U + ub.U * t, c.V + ub.V * t),
                         (c.U + bis.U * (toCentre - r), c.V + bis.V * (toCentre - r)));
        }
        return result;
    }

    static (double U, double V) Unit(double u, double v) { double l = Math.Sqrt(u * u + v * v); return (u / l, v / l); }
    static double Dist((double U, double V) a, (double U, double V) b) => Math.Sqrt(Math.Pow(a.U - b.U, 2) + Math.Pow(a.V - b.V, 2));
}
