using System.Text.Json;

using HireFlow.Domain.Jobs;
using HireFlow.Infrastructure.Skills;

namespace HireFlow.Infrastructure.Importers;

public class LeverImporter
{
    public List<JobOpening> Import(string filePath)
    {
        var skillsPath = Path.GetFullPath(
      Path.Combine(
          AppContext.BaseDirectory,
          "..", "..", "..", "..", "..",
          "data", "skills.csv"));

        var skillExtractor = new SkillExtractor(skillsPath);

        using var document = JsonDocument.Parse(
            File.ReadAllText(filePath));

        var jobs = document.RootElement;
        var openings = new List<JobOpening>();
        int badRows = 0;

        foreach (var job in jobs.EnumerateArray())
        {
            try
            {
                var title = GetString(job, "text");
                var idText = GetString(job, "id");

                if (!job.TryGetProperty("categories", out var categories))
                    throw new FormatException("Missing categories.");

                var location = GetString(categories, "location");

                if (string.IsNullOrWhiteSpace(title) ||
                    string.IsNullOrWhiteSpace(idText) ||
                    string.IsNullOrWhiteSpace(location))
                    throw new FormatException("Missing required job details.");

                var description = GetString(job, "descriptionPlain");
                var workplaceType = GetString(job, "workplaceType");

                openings.Add(new JobOpening
                {
                    Id = StableId(idText),
                    Company = "Lever",
                    Title = title,
                    Role = title,
                    Location = location,
                    IsRemote = workplaceType.Equals(
                        "remote", StringComparison.OrdinalIgnoreCase)
                        || location.Contains(
                            "remote", StringComparison.OrdinalIgnoreCase),
                    Description = description,
                    RequiredSkills = skillExtractor.Extract(description),
                    Source = "Lever",
                    SourceUrl = GetString(job, "hostedUrl")
                });
            }
            catch (Exception ex) when (
                ex is FormatException ||
                ex is InvalidOperationException ||
                ex is KeyNotFoundException)
            {
                badRows++;
                Console.WriteLine(
                    $"Skipping invalid Lever job: {ex.Message}");
            }
        }

        Console.WriteLine(
            $"Lever import completed: {openings.Count} valid, {badRows} invalid.");

        return openings;
    }

    private static string GetString(JsonElement element, string property)
    {
        if (!element.TryGetProperty(property, out var value) ||
            value.ValueKind != JsonValueKind.String)
            return "";

        return value.GetString() ?? "";
    }

    private static int StableId(string value)
    {
        var bytes = System.Security.Cryptography.SHA256.HashData(
            System.Text.Encoding.UTF8.GetBytes(value));

        return BitConverter.ToInt32(bytes, 0) & int.MaxValue;
    }
}