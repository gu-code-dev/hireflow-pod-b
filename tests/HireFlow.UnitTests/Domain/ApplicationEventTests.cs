
using HireFlow.Domain.Entities;
using HireFlow.Domain.Enums;
using HireFlow.Domain.Exceptions;

namespace HireFlow.UnitTests.Domain;

public class ApplicationEventTests
{
    [Fact]
    public void MoveTo_ValidTransition_CreatesApplicationMovedEvent()
    {
        // Arrange
        var application = new Application(Guid.NewGuid(), Guid.NewGuid());

        // Act
        application.MoveTo(ApplicationStatus.Applied);

        // Assert
        var domainEvent = Assert.Single(application.DomainEvents);

        Assert.Equal(application.Id, domainEvent.ApplicationId);
        Assert.Equal(ApplicationStatus.Saved, domainEvent.PreviousStatus);
        Assert.Equal(ApplicationStatus.Applied, domainEvent.NewStatus);
    }

    [Fact]
    public void MoveTo_InvalidTransition_DoesNotCreateEvent()
    {
        // Arrange
        var application = new Application(Guid.NewGuid(), Guid.NewGuid());

        // Act
        Assert.Throws<InvalidStatusTransitionException>(
            () => application.MoveTo(ApplicationStatus.Offer));

        // Assert
        Assert.Empty(application.DomainEvents);
    }

    [Fact]
    public void MoveTo_MultipleValidTransitions_CreatesMultipleEvents()
    {
        // Arrange
        var application = new Application(Guid.NewGuid(), Guid.NewGuid());

        // Act
        application.MoveTo(ApplicationStatus.Applied);
        application.MoveTo(ApplicationStatus.Screening);

        // Assert
        Assert.Equal(2, application.DomainEvents.Count);
    }
}
