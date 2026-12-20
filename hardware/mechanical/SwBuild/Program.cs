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
        int n = Assembly.Build(Connect(), L, outDir, probe);
        if (probe)
        {
            Console.WriteLine(n == 1 ? "probe detected: interference check works" : $"probe FAILED: expected 1 interference, got {n}");
            return n == 1 ? 0 : 1;
        }
        Console.WriteLine(n == 0 ? "assembly OK" : "assembly built WITH INTERFERENCE");
        return n == 0 ? 0 : 1;
    }

    default:
        Console.WriteLine("""
            usage: SwBuild <command>
              check              validate params.json design rules (no SOLIDWORKS needed)
              assembly           build all parts, check interference, export STEP/PNG, leave the
                                 review assembly (casting lifted) open in SOLIDWORKS
              assembly --probe   same, plus a deliberate overlap the check must report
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
