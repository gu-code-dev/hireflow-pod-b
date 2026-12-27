using System.Text.Json;

using HireFlow.DataGen.Configuration;
using HireFlow.DataGen.Generators;
using HireFlow.Domain.Jobs;
using HireFlow.Domain.Skills;
using HireFlow.Infrastructure.Importers;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

var options = Options.Create(
    configuration.GetSection("GeneratorSettings")
        .Get<GeneratorSettings>() ?? new GeneratorSettings());

var command = args.Length > 0
    ? args[0].ToLowerInvariant()
    : "help";

switch (command)
{
    case "help":
        ShowHelp();
        return 0;

    case "skills":
        return ShowSkills();

    case "generate":
        return GenerateData(args, options);

    case "import":
        return ImportData(args);

    default:
        Console.WriteLine($"Unknown command: {command}");
        ShowHelp();
        return 1;
}

static void ShowHelp()
{
    Console.WriteLine("HireFlow DataGen CLI");
    Console.WriteLine();
    Console.WriteLine("Available commands:");
    Console.WriteLine("  help     Show available commands");
    Console.WriteLine("  skills   Test skill normalization");
    Console.WriteLine("  generate --seed 42 --out data/generated");
    Console.WriteLine("  import --source greenhouse --file data/sample-feeds/greenhouse.json --out data/imported");
    Console.WriteLine("  import --source lever --file data/sample-feeds/lever.json --out data/imported");
}

static int GenerateData(
    string[] args,
    IOptions<GeneratorSettings> settingsOptions)
{
    try
    {
        var settings = settingsOptions.Value;
        int seed = settings.DefaultSeed;
        string outputPath = "data/generated";

        for (int i = 1; i < args.Length; i++)
        {
            if (args[i] == "--seed" && i + 1 < args.Length)
            {
                seed = int.Parse(args[++i]);
            }
            else if (args[i] == "--out" && i + 1 < args.Length)
            {
                outputPath = args[++i];
            }
            else
            {
                Console.WriteLine($"Unknown or incomplete option: {args[i]}");
                return 1;
            }
        }

        var generator = new SyntheticDataGenerator(seed, settings);

        var profiles = generator.GenerateProfiles();
        var openings = generator.GenerateOpenings();
        var feedback = generator.GenerateFeedback(profiles, openings);

        var fullOutputPath = Path.GetFullPath(outputPath);
        Directory.CreateDirectory(fullOutputPath);

        var jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        File.WriteAllText(
            Path.Combine(fullOutputPath, "profiles.json"),
            JsonSerializer.Serialize(profiles, jsonOptions));

        File.WriteAllText(
            Path.Combine(fullOutputPath, "openings.json"),
            JsonSerializer.Serialize(openings, jsonOptions));

        File.WriteAllText(
            Path.Combine(fullOutputPath, "feedback.json"),
            JsonSerializer.Serialize(feedback, jsonOptions));

        Console.WriteLine("Data generation completed!");
        Console.WriteLine($"Seed: {seed}");
        Console.WriteLine($"Output: {fullOutputPath}");
        Console.WriteLine();

        Console.WriteLine($"Profiles generated: {profiles.Count}");
        Console.WriteLine($"Openings generated: {openings.Count}");
        Console.WriteLine($"Feedback generated: {feedback.Count}");

        Console.WriteLine();
        Console.WriteLine("Feedback summary:");

        var summary = feedback
            .GroupBy(item => item.Decision)
            .Select(group => new
            {
                Decision = group.Key,
                Count = group.Count()
            });

        foreach (var item in summary)
        {
            Console.WriteLine($"{item.Decision}: {item.Count}");
        }

        return 0;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Generation failed: {ex.Message}");
        return 1;
    }
}

static int ImportData(string[] args)
{
    try
    {
        string source = "";
        string filePath = "";
        string outputPath = "data/imported";

        for (int i = 1; i < args.Length; i++)
        {
            if (args[i] == "--source" && i + 1 < args.Length)
                source = args[++i].ToLowerInvariant();

            else if (args[i] == "--file" && i + 1 < args.Length)
                filePath = args[++i];

            else if (args[i] == "--out" && i + 1 < args.Length)
                outputPath = args[++i];

            else
            {
                Console.WriteLine($"Unknown or incomplete option: {args[i]}");
                return 1;
            }
        }

        if (string.IsNullOrWhiteSpace(filePath) ||
            string.IsNullOrWhiteSpace(source))
        {
            Console.WriteLine(
                "Usage: import --source greenhouse|lever --file path [--out path]");
            return 1;
        }

        var fullFilePath = Path.GetFullPath(filePath);

        if (!File.Exists(fullFilePath))
        {
            Console.WriteLine($"Input file not found: {fullFilePath}");
            return 1;
        }

        List<JobOpening> openings;

        switch (source)
        {
            case "greenhouse":
                openings = new GreenhouseImporter().Import(fullFilePath);
                break;

            case "lever":
                openings = new LeverImporter().Import(fullFilePath);
                break;

            default:
                Console.WriteLine("Supported sources: greenhouse, lever.");
                return 1;
        }

        var fullOutputPath = Path.GetFullPath(outputPath);
        Directory.CreateDirectory(fullOutputPath);

        var jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        var outputFile = Path.Combine(
            fullOutputPath,
            $"{source}-openings.json");

        File.WriteAllText(
            outputFile,
            JsonSerializer.Serialize(openings, jsonOptions));

        Console.WriteLine();
        Console.WriteLine($"Imported openings: {openings.Count}");
        Console.WriteLine($"Saved to: {outputFile}");

        return 0;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Import failed: {ex.Message}");
        return 1;
    }
}


static int ShowSkills()
{
    var csvPath = Path.GetFullPath(
        Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..", "..", "..",
            "data", "skills.csv"));

    if (!File.Exists(csvPath))
    {
        Console.WriteLine($"Skills file not found: {csvPath}");
        return 1;
    }

    var skills = new Dictionary<string, string>(
        StringComparer.OrdinalIgnoreCase);

    foreach (var line in File.ReadLines(csvPath).Skip(1))
    {
        if (string.IsNullOrWhiteSpace(line))
            continue;

        var parts = line.Split(',', 2);

        if (parts.Length != 2)
            continue;

        var alias = parts[0].Trim();
        var canonical = parts[1].Trim();

        if (!string.IsNullOrWhiteSpace(alias) &&
            !string.IsNullOrWhiteSpace(canonical))
        {
            skills[alias] = canonical;
        }
    }

    var dictionary = new SkillDictionary(skills);

    string[] examples =
    {
        "ML",
        "machine-learning",
        "JS",
        "C Sharp",
        "React",
        "Python"
    };

    Console.WriteLine("Skill normalization test:");
    Console.WriteLine();

    foreach (var skill in examples)
    {
        Console.WriteLine($"{skill} => {dictionary.Normalize(skill)}");
    }

    return 0;
}