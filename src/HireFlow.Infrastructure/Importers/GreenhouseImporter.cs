using System.Text.Json;

using HireFlow.Domain.Jobs;
using HireFlow.Infrastructure.Skills;

namespace HireFlow.Infrastructure.Importers;

public class GreenhouseImporter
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

        var jobs = document.RootElement.GetProperty("jobs");
        var openings = new List<JobOpening>();
        int badRows = 0;

        foreach (var job in jobs.EnumerateArray())
        {
            try
            {
                if (!job.TryGetProperty("id", out var idElement) ||
                    !idElement.TryGetInt32(out var id))
                    throw new FormatException("Invalid job ID.");

                if (!job.TryGetProperty("title", out var titleElement))
                    throw new FormatException("Missing job title.");

                var title = titleElement.GetString();

                if (string.IsNullOrWhiteSpace(title))
                    throw new FormatException("Empty job title.");

                if (!job.TryGetProperty("location", out var locationElement) ||
                    !locationElement.TryGetProperty("name", out var locationName))
                    throw new FormatException("Missing job location.");

                var location = locationName.GetString();

                if (string.IsNullOrWhiteSpace(location))
                    throw new FormatException("Empty job location.");

                var description = job.TryGetProperty(
                    "content", out var contentElement)
                    ? contentElement.GetString() ?? ""
                    : "";

                var sourceUrl = job.TryGetProperty(
                    "absolute_url", out var urlElement)
                    ? urlElement.GetString() ?? ""
                    : "";

                openings.Add(new JobOpening
                {
                    Id = id,
                    Company = "Greenhouse",
                    Title = title,
                    Role = title,
                    Location = location,
                    IsRemote = location.Contains(
                        "remote", StringComparison.OrdinalIgnoreCase),
                    Description = description,
                    RequiredSkills = skillExtractor.Extract(description),
                    Source = "Greenhouse",
                    SourceUrl = sourceUrl
                });
            }
            catch (Exception ex) when (
                ex is FormatException ||
                ex is InvalidOperationException ||
                ex is KeyNotFoundException)
            {
                badRows++;
                Console.WriteLine(
                    $"Skipping invalid Greenhouse job: {ex.Message}");
            }
        }

        Console.WriteLine(
            $"Greenhouse import completed: {openings.Count} valid, {badRows} invalid.");

        return openings;
    }
}