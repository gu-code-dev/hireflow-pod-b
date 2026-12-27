namespace HireFlow.Domain.Skills;

public class SkillDictionary
{
    private readonly Dictionary<string, string> _skills;

    public SkillDictionary(IEnumerable<KeyValuePair<string, string>> skills)
    {
        _skills = new Dictionary<string, string>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var skill in skills)
        {
            if (!string.IsNullOrWhiteSpace(skill.Key) &&
                !string.IsNullOrWhiteSpace(skill.Value))
            {
                _skills[skill.Key.Trim()] = skill.Value.Trim();
            }
        }
    }

    public string Normalize(string skill)
    {
        if (string.IsNullOrWhiteSpace(skill))
            return string.Empty;

        var cleanedSkill = skill.Trim();

        return _skills.TryGetValue(cleanedSkill, out var canonical)
            ? canonical
            : cleanedSkill.ToLowerInvariant();
    }
}