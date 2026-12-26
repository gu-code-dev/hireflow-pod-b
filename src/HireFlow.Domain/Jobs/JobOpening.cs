
namespace HireFlow.Domain.Jobs;

public class JobOpening
{
    public int Id { get; set; }

    public string Company { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public bool IsRemote { get; set; }

    public List<string> RequiredSkills { get; set; } = [];

    public int Stipend { get; set; }

    public string Description { get; set; } = string.Empty;

    public string Source { get; set; } = string.Empty;

    public string SourceUrl { get; set; } = string.Empty;
}
