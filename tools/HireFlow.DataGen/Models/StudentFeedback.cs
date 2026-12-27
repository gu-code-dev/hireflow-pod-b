namespace HireFlow.DataGen.Models;

public class StudentFeedback
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public int OpeningId { get; set; }

    public string Decision { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}