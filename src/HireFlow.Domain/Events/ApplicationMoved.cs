using HireFlow.Domain.Enums;

namespace HireFlow.Domain.Events;

public sealed record ApplicationMoved(
    Guid ApplicationId,
    ApplicationStatus PreviousStatus,
    ApplicationStatus NewStatus,
    DateTime MovedAt
);