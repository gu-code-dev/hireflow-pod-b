namespace HireFlow.Domain.Entities;

public sealed class Profile
{
    public Guid Id { get; private set; }

    public Guid StudentId { get; private set; }

    public string? Bio { get; private set; }

    public string? ResumeUrl { get; private set; }

    public string? Location { get; private set; }

    public Profile(Guid studentId)
    {
        if (studentId == Guid.Empty)
            throw new ArgumentException("Student ID is required.");

        Id = Guid.NewGuid();
        StudentId = studentId;
    }

    public void UpdateDetails(
        string? bio,
        string? resumeUrl,
        string? location)
    {
        Bio = bio;
        ResumeUrl = resumeUrl;
        Location = location;
    }
}