using HireFlow.Domain.ValueObjects;

namespace HireFlow.Domain.Services;

public class SkillNormaliser
{
    private readonly Dictionary<string, string> _skills =
        new(StringComparer.OrdinalIgnoreCase)
        {
            { "react", "React" },
            { "reactjs", "React" },

            { "csharp", "C#" },
            { "c#", "C#" },

            { "javascript", "JavaScript" },
            { "js", "JavaScript" },

            { "typescript", "TypeScript" },
            { "ts", "TypeScript" },

            { "nodejs", "Node.js" },
            { "node", "Node.js" }
        };

    public Skill Normalise(string skillName)
    {
        if (string.IsNullOrWhiteSpace(skillName))
            throw new ArgumentException("Skill name cannot be empty.");

        string key = skillName
            .Trim()
            .Replace(".", "")
            .Replace(" ", "");

        if (_skills.TryGetValue(key, out string? standardName))
            return new Skill(standardName);

        return new Skill(skillName.Trim());
    }
}