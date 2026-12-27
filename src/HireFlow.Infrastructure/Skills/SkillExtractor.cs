using HireFlow.Domain.Skills;

namespace HireFlow.Infrastructure.Skills;

public class SkillExtractor
{
    private readonly SkillDictionary _dictionary;
    private readonly List<string> _aliases;

    public SkillExtractor(string csvPath)
    {
        var skills = File.ReadLines(csvPath)
            .Skip(1)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(line => line.Split(',', 2))
            .Where(parts => parts.Length == 2)
            .Select(parts =>
                new KeyValuePair<string, string>(
                    parts[0].Trim(),
                    parts[1].Trim()))
            .ToList();

        _dictionary = new SkillDictionary(skills);

        _aliases = skills
            .Select(skill => skill.Key)
            .OrderByDescending(alias => alias.Length)
            .ToList();
    }

    public List<string> Extract(string description)
    {
        var found = new HashSet<string>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var alias in _aliases)
        {
            if (System.Text.RegularExpressions.Regex.IsMatch(
                description,
                $@"(?<![\w]){System.Text.RegularExpressions.Regex.Escape(alias)}(?![\w])",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase))
            {
                found.Add(_dictionary.Normalize(alias));
            }
        }

        return found.OrderBy(skill => skill).ToList();
    }
}