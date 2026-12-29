namespace HireFlow.Domain.Events;

public sealed record ShortlistReady(
    Guid OpeningId,
    IReadOnlyCollection<Guid> StudentIds,
    DateTime ReadyAt
);