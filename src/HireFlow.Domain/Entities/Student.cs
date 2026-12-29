namespace HireFlow.Domain.Entities;

public sealed class Student
{
    public Guid Id { get; private set; }

    public string FullName { get; private set; }

    public string Email { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public Student(string fullName, string email)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Student name is required.");

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Student email is required.");

        Id = Guid.NewGuid();
        FullName = fullName;
        Email = email;
        CreatedAt = DateTime.UtcNow;
    }
}