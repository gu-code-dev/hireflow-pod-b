
using HireFlow.Domain.Entities;
using HireFlow.Domain.Enums;
using HireFlow.Domain.Exceptions;

namespace HireFlow.UnitTests.Domain;

public class ApplicationStatusTests
{
    public static TheoryData<ApplicationStatus, ApplicationStatus> ValidMoves => new()
    {
        { ApplicationStatus.Saved, ApplicationStatus.Applied },
        { ApplicationStatus.Saved, ApplicationStatus.Withdrawn },

        { ApplicationStatus.Applied, ApplicationStatus.Screening },
        { ApplicationStatus.Applied, ApplicationStatus.Rejected },
        { ApplicationStatus.Applied, ApplicationStatus.Withdrawn },

        { ApplicationStatus.Screening, ApplicationStatus.Interview },
        { ApplicationStatus.Screening, ApplicationStatus.Rejected },
        { ApplicationStatus.Screening, ApplicationStatus.Withdrawn },

        { ApplicationStatus.Interview, ApplicationStatus.Offer },
        { ApplicationStatus.Interview, ApplicationStatus.Rejected },
        { ApplicationStatus.Interview, ApplicationStatus.Withdrawn }
    };

    [Theory]
    [MemberData(nameof(ValidMoves))]
    public void MoveTo_ValidTransition_UpdatesStatus(
        ApplicationStatus currentStatus,
        ApplicationStatus newStatus)
    {
        // Arrange
        var application = new Application(Guid.NewGuid(), Guid.NewGuid());

        // Move to the required starting status.
        if (currentStatus != ApplicationStatus.Saved)
        {
            application.MoveTo(ApplicationStatus.Applied);

            if (currentStatus == ApplicationStatus.Screening ||
                currentStatus == ApplicationStatus.Interview)
            {
                application.MoveTo(ApplicationStatus.Screening);
            }

            if (currentStatus == ApplicationStatus.Interview)
            {
                application.MoveTo(ApplicationStatus.Interview);
            }
        }

        // Act
        application.MoveTo(newStatus);

        // Assert
        Assert.Equal(newStatus, application.Status);
    }

    public static TheoryData<ApplicationStatus, ApplicationStatus> InvalidMoves => new()
    {
        { ApplicationStatus.Saved, ApplicationStatus.Screening },
        { ApplicationStatus.Saved, ApplicationStatus.Offer },
        { ApplicationStatus.Applied, ApplicationStatus.Offer },
        { ApplicationStatus.Screening, ApplicationStatus.Applied },
        { ApplicationStatus.Interview, ApplicationStatus.Saved },
        { ApplicationStatus.Offer, ApplicationStatus.Rejected },
        { ApplicationStatus.Rejected, ApplicationStatus.Applied },
        { ApplicationStatus.Withdrawn, ApplicationStatus.Applied }
    };

    [Theory]
    [MemberData(nameof(InvalidMoves))]
    public void MoveTo_InvalidTransition_ThrowsException(
        ApplicationStatus currentStatus,
        ApplicationStatus newStatus)
    {
        // Arrange
        var application = new Application(Guid.NewGuid(), Guid.NewGuid());

        SetStatus(application, currentStatus);

        // Act & Assert
        Assert.Throws<InvalidStatusTransitionException>(
            () => application.MoveTo(newStatus));
    }

    private static void SetStatus(
        Application application,
        ApplicationStatus status)
    {
        var path = status switch
        {
            ApplicationStatus.Saved => Array.Empty<ApplicationStatus>(),
            ApplicationStatus.Applied => new[] { ApplicationStatus.Applied },
            ApplicationStatus.Screening => new[]
            {
                ApplicationStatus.Applied,
                ApplicationStatus.Screening
            },
            ApplicationStatus.Interview => new[]
            {
                ApplicationStatus.Applied,
                ApplicationStatus.Screening,
                ApplicationStatus.Interview
            },
            ApplicationStatus.Offer => new[]
            {
                ApplicationStatus.Applied,
                ApplicationStatus.Screening,
                ApplicationStatus.Interview,
                ApplicationStatus.Offer
            },
            ApplicationStatus.Rejected => new[]
            {
                ApplicationStatus.Applied,
                ApplicationStatus.Rejected
            },
            ApplicationStatus.Withdrawn => new[]
            {
                ApplicationStatus.Withdrawn
            },
            _ => throw new ArgumentOutOfRangeException(nameof(status))
        };

        foreach (var nextStatus in path)
        {
            application.MoveTo(nextStatus);
        }
    }
}
