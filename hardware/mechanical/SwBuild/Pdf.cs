using System.Globalization;
using System.Text;

namespace SwBuild;

/// <summary>
/// Minimal vector PDF writer for 1:1 paper templates: lines, polylines, circles and Helvetica text,
/// all in millimetres from the page's bottom-left corner. No metadata is written (no author, no dates).
/// </summary>
sealed class Pdf
{
    const double Pt = 72 / 25.4;   // points per mm
    readonly List<(double W, double H, StringBuilder Ops)> _pages = [];

    public Page AddPage(double widthMm, double heightMm)
    {
        var ops = new StringBuilder();
        _pages.Add((widthMm, heightMm, ops));
        return new Page(ops, widthMm, heightMm);
    }

    public sealed class Page(StringBuilder ops, double width, double height)
    {
        public double Width { get; } = width;
        public double Height { get; } = height;

        static string F(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
        void Op(string s) => ops.Append(s).Append('\n');

        /// <summary>Stroke width (mm), grey level (0 black – 1 white) and dash pattern (mm on, mm off; none = solid).</summary>
        public Page Pen(double widthMm, double grey = 0, params double[] dash)
        {
            Op($"{F(widthMm * Pt)} w {F(grey)} G {F(grey)} g");
            Op(dash.Length == 0 ? "[] 0 d" : $"[{string.Join(" ", dash.Select(d => F(d * Pt)))}] 0 d");
            return this;
        }

        public Page Line(double x1, double y1, double x2, double y2)
        {
            Op($"{F(x1 * Pt)} {F(y1 * Pt)} m {F(x2 * Pt)} {F(y2 * Pt)} l S");
            return this;
        }

        public Page Polyline(IReadOnlyList<(double X, double Y)> pts, bool closed)
        {
            var sb = new StringBuilder($"{F(pts[0].X * Pt)} {F(pts[0].Y * Pt)} m");
            for (int i = 1; i < pts.Count; i++) sb.Append($" {F(pts[i].X * Pt)} {F(pts[i].Y * Pt)} l");
            Op(sb.Append(closed ? " h S" : " S").ToString());
            return this;
        }

        public Page Rect(double x0, double y0, double x1, double y1) =>
            Polyline([(x0, y0), (x1, y0), (x1, y1), (x0, y1)], closed: true);

        /// <summary>Circle from four Bézier quadrants; fill draws a solid disc instead of an outline.</summary>
        public Page Circle(double cx, double cy, double d, bool fill = false)
        {
            double r = d / 2 * Pt, k = 0.5523 * r, x = cx * Pt, y = cy * Pt;
            Op($"{F(x + r)} {F(y)} m " +
               $"{F(x + r)} {F(y + k)} {F(x + k)} {F(y + r)} {F(x)} {F(y + r)} c " +
               $"{F(x - k)} {F(y + r)} {F(x - r)} {F(y + k)} {F(x - r)} {F(y)} c " +
               $"{F(x - r)} {F(y - k)} {F(x - k)} {F(y - r)} {F(x)} {F(y - r)} c " +
               $"{F(x + k)} {F(y - r)} {F(x + r)} {F(y - k)} {F(x + r)} {F(y)} c " + (fill ? "f" : "S"));
            return this;
        }

        /// <summary>Helvetica text; align 0 = left, 0.5 = centre, 1 = right (approximate widths).</summary>
        public Page Text(double x, double y, double sizePt, string text, double align = 0, bool bold = false)
        {
            double w = text.Length * sizePt * 0.52 / Pt;
            Op($"BT /{(bold ? "F2" : "F1")} {F(sizePt)} Tf {F((x - w * align) * Pt)} {F(y * Pt)} Td ({Escape(text)}) Tj ET");
            return this;
        }

        static string Escape(string s)
        {
            var sb = new StringBuilder();
            foreach (char c0 in s)
            {
                char c = c0 switch { '−' or '–' or '—' => '-', '…' => '.', '’' => '\'', _ => c0 };
                if (c is '(' or ')' or '\\') sb.Append('\\');
                sb.Append(c > 255 ? '?' : c);
            }
            return sb.ToString();
        }
    }

    public void Save(string path)
    {
        var objs = new List<string>
        {
            "<< /Type /Catalog /Pages 2 0 R >>",
            "",   // pages, filled in below
            "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>",
            "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>",
        };
        var kids = new List<int>();
        foreach (var (w, h, ops) in _pages)
        {
            string content = ops.ToString();
            objs.Add($"<< /Length {Encoding.Latin1.GetByteCount(content)} >>\nstream\n{content}endstream");
            int contentId = objs.Count;
            objs.Add($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {Page_F(w * Pt)} {Page_F(h * Pt)}] " +
                     $"/Resources << /Font << /F1 3 0 R /F2 4 0 R >> >> /Contents {contentId} 0 R >>");
            kids.Add(objs.Count);
        }
        objs[1] = $"<< /Type /Pages /Kids [{string.Join(" ", kids.Select(k => $"{k} 0 R"))}] /Count {kids.Count} >>";

        using var ms = new MemoryStream();
        void Write(string s) { var b = Encoding.Latin1.GetBytes(s); ms.Write(b); }
        Write("%PDF-1.4\n");
        var offsets = new List<long>();
        for (int i = 0; i < objs.Count; i++)
        {
            offsets.Add(ms.Position);
            Write($"{i + 1} 0 obj\n{objs[i]}\nendobj\n");
        }
        long xref = ms.Position;
        Write($"xref\n0 {objs.Count + 1}\n0000000000 65535 f \n");
        foreach (var o in offsets) Write($"{o:D10} 00000 n \n");
        Write($"trailer\n<< /Size {objs.Count + 1} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF\n");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllBytes(path, ms.ToArray());
    }

    static string Page_F(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
}
