namespace HireFlow.DataGen.Models;

public class StudentProfile
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public List<string> PreferredRoles { get; set; } = [];

    public List<string> PreferredLocations { get; set; } = [];

    public bool PrefersRemote { get; set; }

    public List<string> Skills { get; set; } = [];

    public int MinimumStipend { get; set; }
}