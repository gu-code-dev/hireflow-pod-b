
using HireFlow.Domain.Skills;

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
        Console.WriteLine("Generate command is not implemented yet.");
        return 0;

    case "import":
        Console.WriteLine("Import command is not implemented yet.");
        return 0;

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
    Console.WriteLine("  generate Generate synthetic data (coming soon)");
    Console.WriteLine("  import   Import job openings (coming soon)");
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
