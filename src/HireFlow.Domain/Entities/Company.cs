namespace HireFlow.Domain.Entities;

public sealed class Company
{
    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public string? Website { get; private set; }

    public string? Description { get; private set; }

    public Company(string name, string? website, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Company name is required.");

        Id = Guid.NewGuid();
        Name = name;
        Website = website;
        Description = description;
    }
}