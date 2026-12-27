using HireFlow.Domain.Events;

using HireFlow.Domain.Enums;
using HireFlow.Domain.Exceptions;

namespace HireFlow.Domain.Entities;

public sealed class Application
{
    public List<ApplicationMoved> DomainEvents { get; private set; } = new();
    public Guid Id { get; private set; }

    public Guid StudentId { get; private set; }

    public Guid OpeningId { get; private set; }

    public ApplicationStatus Status { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime UpdatedAt { get; private set; }

    public Application(Guid studentId, Guid openingId)
    {
        if (studentId == Guid.Empty)
            throw new ArgumentException("Student ID is required.");

        if (openingId == Guid.Empty)
            throw new ArgumentException("Opening ID is required.");

        Id = Guid.NewGuid();
        StudentId = studentId;
        OpeningId = openingId;
        Status = ApplicationStatus.Saved;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public void MoveTo(ApplicationStatus newStatus)
    {
        bool isAllowed = (Status, newStatus) switch
        {
            (ApplicationStatus.Saved,
                ApplicationStatus.Applied or ApplicationStatus.Withdrawn) => true,

            (ApplicationStatus.Applied,
                ApplicationStatus.Screening or
                ApplicationStatus.Rejected or
                ApplicationStatus.Withdrawn) => true,

            (ApplicationStatus.Screening,
                ApplicationStatus.Interview or
                ApplicationStatus.Rejected or
                ApplicationStatus.Withdrawn) => true,

            (ApplicationStatus.Interview,
                ApplicationStatus.Offer or
                ApplicationStatus.Rejected or
                ApplicationStatus.Withdrawn) => true,

            _ => false
        };

        if (!isAllowed)
        {
            throw new InvalidStatusTransitionException(
                $"Cannot move application from {Status} to {newStatus}."
            );
        }

        

        var previousStatus = Status;
        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;

       DomainEvents.Add(new ApplicationMoved(
       Id,
       previousStatus,
       newStatus,
       UpdatedAt
       ));
    }
}
