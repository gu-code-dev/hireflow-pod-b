namespace HireFlow.Domain.Entities;

public sealed class Project
{
    public Guid Id { get; private set; }

    public Guid StudentId { get; private set; }

    public string Title { get; private set; }

    public string Description { get; private set; }

    public string? ProjectUrl { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public Project(
        Guid studentId,
        string title,
        string description,
        string? projectUrl)
    {
        if (studentId == Guid.Empty)
            throw new ArgumentException("Student ID is required.");

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Project title is required.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Project description is required.");

        Id = Guid.NewGuid();
        StudentId = studentId;
        Title = title;
        Description = description;
        ProjectUrl = projectUrl;
        CreatedAt = DateTime.UtcNow;
    }
}