namespace HireFlow.Domain.Entities;

public sealed class Experience
{
    public Guid Id { get; private set; }

    public Guid StudentId { get; private set; }

    public string CompanyName { get; private set; }

    public string JobTitle { get; private set; }

    public DateTime StartDate { get; private set; }

    public DateTime? EndDate { get; private set; }

    public string? Description { get; private set; }

    public Experience(
        Guid studentId,
        string companyName,
        string jobTitle,
        DateTime startDate,
        DateTime? endDate,
        string? description)
    {
        if (studentId == Guid.Empty)
            throw new ArgumentException("Student ID is required.");

        if (string.IsNullOrWhiteSpace(companyName))
            throw new ArgumentException("Company name is required.");

        if (string.IsNullOrWhiteSpace(jobTitle))
            throw new ArgumentException("Job title is required.");

        if (endDate.HasValue && endDate.Value < startDate)
            throw new ArgumentException("End date cannot be before start date.");

        Id = Guid.NewGuid();
        StudentId = studentId;
        CompanyName = companyName;
        JobTitle = jobTitle;
        StartDate = startDate;
        EndDate = endDate;
        Description = description;
    }
}