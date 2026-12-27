namespace HireFlow.Domain.Entities;

public sealed class Feedback
{
    public Guid Id { get; private set; }

    public Guid StudentId { get; private set; }

    public Guid? ApplicationId { get; private set; }

    public string Content { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public Feedback(
        Guid studentId,
        Guid? applicationId,
        string content)
    {
        if (studentId == Guid.Empty)
            throw new ArgumentException("Student ID is required.");

        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Feedback content is required.");

        Id = Guid.NewGuid();
        StudentId = studentId;
        ApplicationId = applicationId;
        Content = content;
        CreatedAt = DateTime.UtcNow;
    }
}