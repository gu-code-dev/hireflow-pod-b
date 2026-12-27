namespace HireFlow.Domain.Entities;

public sealed class Opening
{
    public Guid Id { get; private set; }

    public Guid CompanyId { get; private set; }

    public string Title { get; private set; }

    public string Description { get; private set; }

    public string Location { get; private set; }

    public decimal Salary { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public Opening(
        Guid companyId,
        string title,
        string description,
        string location,
        decimal salary)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Job title is required.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Job description is required.");

        if (string.IsNullOrWhiteSpace(location))
            throw new ArgumentException("Job location is required.");

        if (salary < 0)
            throw new ArgumentException("Salary cannot be negative.");

        Id = Guid.NewGuid();
        CompanyId = companyId;
        Title = title;
        Description = description;
        Location = location;
        Salary = salary;
        CreatedAt = DateTime.UtcNow;
    }
}