using HireFlow.DataGen.Configuration;
using HireFlow.DataGen.Models;

namespace HireFlow.DataGen.Generators;

public class SyntheticDataGenerator
{
    private readonly Random _random;
    private readonly GeneratorSettings _settings;

    private readonly string[] _names =
    [
        "Aarav", "Priya", "Rahul", "Ananya", "Rohan",
        "Sneha", "Arjun", "Neha", "Karan", "Ishita",
        "Aditya", "Kavya", "Vikram", "Meera", "Sahil"
    ];

    private readonly string[] _roles =
    [
        "Software Engineer",
        "Backend Developer",
        "Frontend Developer",
        "Data Analyst",
        "AI Engineer"
    ];

    private readonly string[] _locations =
    [
        "Delhi",
        "Noida",
        "Bangalore",
        "Hyderabad",
        "Pune",
        "Mumbai"
    ];

    private readonly string[] _skills =
    [
        "C#", ".net", "javascript", "react",
        "python", "sql", "machine learning",
        "java", "node.js", "html"
    ];

    private readonly string[] _companies =
    [
        "TechNova",
        "CloudWorks",
        "DataSphere",
        "InnovateLabs",
        "NextGen Solutions",
        "CodeCraft"
    ];

    public SyntheticDataGenerator(
        int seed,
        GeneratorSettings settings)
    {
        _random = new Random(seed);
        _settings = settings;
    }

    public List<StudentProfile> GenerateProfiles()
    {
        var profiles = new List<StudentProfile>();

        for (int i = 1; i <= _settings.ProfileCount; i++)
        {
            var role = _roles[_random.Next(_roles.Length)];

            profiles.Add(new StudentProfile
            {
                Id = i,
                Name = _names[_random.Next(_names.Length)] + $" {i}",
                PreferredRoles = [role],
                PreferredLocations =
                [
                    _locations[_random.Next(_locations.Length)]
                ],
                PrefersRemote = _random.Next(2) == 0,
                Skills = _skills
                    .OrderBy(_ => _random.Next())
                    .Take(3)
                    .ToList(),
                MinimumStipend = _random.Next(10000, 40001)
            });
        }

        return profiles;
    }

    public List<JobOpening> GenerateOpenings()
    {
        var openings = new List<JobOpening>();

        for (int i = 1; i <= _settings.OpeningCount; i++)
        {
            var role = _roles[_random.Next(_roles.Length)];

            openings.Add(new JobOpening
            {
                Id = i,
                Company = _companies[_random.Next(_companies.Length)],
                Title = role,
                Role = role,
                Location = _locations[_random.Next(_locations.Length)],
                IsRemote = _random.Next(2) == 0,
                RequiredSkills = _skills
                    .OrderBy(_ => _random.Next())
                    .Take(3)
                    .ToList(),
                Stipend = _random.Next(10000, 50001),
                Description = $"Opportunity for a {role}.",
                Source = "Synthetic"
            });
        }

        return openings;
    }

    public List<StudentFeedback> GenerateFeedback(
        List<StudentProfile> profiles,
        List<JobOpening> openings)
    {
        var feedback = new List<StudentFeedback>();
        int feedbackId = 1;

        foreach (var profile in profiles)
        {
            var candidates = openings
                .OrderBy(_ => _random.Next())
                .Take(_settings.FeedbackPerStudent);

            foreach (var opening in candidates)
            {
                bool roleMatch = profile.PreferredRoles
                    .Contains(opening.Role);

                bool locationMatch = profile.PreferredLocations
                    .Contains(opening.Location);

                bool skillMatch = profile.Skills
                    .Intersect(opening.RequiredSkills,
                        StringComparer.OrdinalIgnoreCase)
                    .Any();

                bool stipendMatch =
                    opening.Stipend >= profile.MinimumStipend;

                bool remoteMatch =
                    !profile.PrefersRemote || opening.IsRemote;

                bool accepted =
                    roleMatch && locationMatch &&
                    skillMatch && stipendMatch && remoteMatch;

                feedback.Add(new StudentFeedback
                {
                    Id = feedbackId++,
                    StudentId = profile.Id,
                    OpeningId = opening.Id,
                    Decision = accepted ? "Accept" : "Reject",
                    CreatedAt = DateTime.UnixEpoch.AddDays(
                        _random.Next(1, 365))
                });
            }
        }

        return feedback;
    }
}