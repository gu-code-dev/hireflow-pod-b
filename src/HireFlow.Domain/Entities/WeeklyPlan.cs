namespace HireFlow.Domain.Entities;

public sealed class WeeklyPlan
{
    public Guid Id { get; private set; }

    public Guid StudentId { get; private set; }

    public DateTime WeekStartDate { get; private set; }

    public string Goals { get; private set; }

    public bool IsCompleted { get; private set; }

    public WeeklyPlan(
        Guid studentId,
        DateTime weekStartDate,
        string goals)
    {
        if (studentId == Guid.Empty)
            throw new ArgumentException("Student ID is required.");

        if (string.IsNullOrWhiteSpace(goals))
            throw new ArgumentException("Weekly goals are required.");

        Id = Guid.NewGuid();
        StudentId = studentId;
        WeekStartDate = weekStartDate;
        Goals = goals;
        IsCompleted = false;
    }

    public void MarkCompleted()
    {
        IsCompleted = true;
    }
}