using System.Text.Json;

namespace SwBuild;

// Mirrors hardware/mechanical/params.json. All values in mm.

public sealed record LidP(double Length, double Width, double Plate, double RibOuterLength, double RibOuterWidth,
    double RibWall, double RibHeight, double ScrewHoleD, double ScrewReliefD);
public sealed record CastingP(double Height, double InnerLength, double InnerWidth, double Floor, double BossD, double BossHoleDepth);
/// <summary>Planned M4 thumb-screw upgrade for the lid screws: head envelope, lid clearance hole, boss tap drill, thread length.</summary>
public sealed record ThumbScrewP(double HeadD, double HeadH, double HoleD, double TapDrillD, double ThreadL);
public sealed record ScrewsP(double SpanX, double SpanY, double HeadD, double HeadH, ThumbScrewP Thumb);
public sealed record RailsP(double Height, double PostW, double Recess, double YInner, double YOuter, double X0, double X1,
    double TopSkin, double BottomFlange, double Strut, int Panels, double WindowRadius, double ScrewL, double ScrewHoleD, double ScrewHeadD, double ScrewHeadH);
public sealed record BeamsP(double X, double Width, double ScrewL, double ScrewHoleD, double CounterboreD);
public sealed record InsertP(double Od, double Length, double Hole, double BossOd);
public sealed record InsertsP(InsertP M4);
public sealed record Fr4P(double X0, double X1, double Width, double Thickness, double Copper, double Standoff, double StandoffInset,
    double TabX0, double TabY1);
public sealed record StandoffP(double D, double ScrewHoleD);
public sealed record PtfeP(double X0, double X1, double Width, double Thickness, double Standoff, double HolePattern, double HoleD);
public sealed record TurretP(double FlangeD, double FlangeH, double PinD, double PinH, double BushingD, double BushingL, double HoleD);
public sealed record PressToolP(double BoreD, double BoreDepth, double BodyD, double BodyL, double ShankD, double ShankL);
public sealed record JigP(double Clearance, double Top, double Skirt, double Wall, double PilotD, double PrintUnder, double SightWindow, double NotchW);
/// <summary>Tapping jig for the M3 grid: the tap as measured, guide bore and pin sizes, and the X-shaped body (heights above the plate).</summary>
public sealed record TapJigP(double TapShankD, double TapL, double TapThreadL, double TapSquareL, double TapChamferL, double WrenchBelowSquare,
    double BoreD, double PinD, double PrintUnder, double Base, double Top, double PinTop, double TowerD, double ArmW, double Centre, double Relief);
public sealed record M3GridP(double Pitch, int Count, double TapDrillD, double MinToTurret);
public sealed record BlockP(double X0, double X1, double Length, double Thickness,
    double BushingD, double BushingH, double BushingFromEnd, double ScrewHoleD,
    int Posts, double Pitch, double RowSpacing, double PostD, double PostH, double PostFlangeD, double PostFlangeH,
    double ScrewHeadD, double ScrewHeadH);
/// <summary>
/// A bulkhead connector: the D-shaped panel cutout (HoleD, and Flat from the centre), above the lid
/// (nut, body), below the lid (flange, front), and the mated plug envelope.
/// </summary>
public sealed record ConnP(double HoleD, double Flat, double NutD, double NutH, double BodyD, double BodyH,
    double FlangeD, double FlangeH, double FrontD, double FrontH, double PlugD, double PlugL, double CableD, double X = 0);
public sealed record BananaP(double HoleD, double Flat, double RingD, double RingH, double BodyD, double BodyH,
    double FlangeD, double FlangeH, double PlugD, double PlugL, double CableD);
public sealed record ExcitationP(double X, double Pitch, string[] Order);
/// <summary>
/// The braided plane link and its two M3 studs (chassis in the lid, plane on the FR-4 tab), as (X, Y).
/// Each stud: pan-head screw from below, hex nut on top, then ring terminals and a knurled thumb nut.
/// </summary>
public sealed record LinkP(double[] Chassis, double[] Plane, double HoleD, double HeadD, double HeadH, double NutD, double NutH,
    double WasherH, double LugD, double LugH, double ThumbD, double ThumbH, double ChassisScrewL, double PlaneScrewL);

public sealed record Params(
    LidP Lid, CastingP Casting, ScrewsP Screws, RailsP Rails, BeamsP Beams, InsertsP Inserts, Fr4P Fr4, StandoffP Standoff, PtfeP Ptfe,
    TurretP Turret, double[][] ModuleTurrets, double[] TestTurret, M3GridP M3Grid, JigP Jig, TapJigP TapJig, PressToolP PressTool, BlockP Block, ConnP Triax, ConnP Bnc, BananaP Banana,
    ExcitationP Excitation, LinkP Link, double CableDrop)
{
    public static Params Load(string path)
    {
        var opts = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
        };
        var p = JsonSerializer.Deserialize<Params>(File.ReadAllText(path), opts)
            ?? throw new InvalidDataException($"Could not read {path}.");
        new Layout(p).Check();
        return p;
    }
}
