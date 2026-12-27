
using HireFlow.Domain.Entities;

namespace HireFlow.UnitTests.Domain;

public class EntityTests
{
    [Fact]
    public void Student_ValidDetails_CreatesStudent()
    {
        var student = new Student("Archana", "archana@example.com");

        Assert.NotEqual(Guid.Empty, student.Id);
        Assert.Equal("Archana", student.FullName);
        Assert.Equal("archana@example.com", student.Email);
    }

    [Fact]
    public void Student_EmptyName_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => new Student("", "archana@example.com"));
    }

    [Fact]
    public void Profile_ValidStudentId_CreatesProfile()
    {
        var studentId = Guid.NewGuid();

        var profile = new Profile(studentId);

        Assert.Equal(studentId, profile.StudentId);
    }

    [Fact]
    public void Experience_EndDateBeforeStartDate_ThrowsException()
    {
        var studentId = Guid.NewGuid();

        Assert.Throws<ArgumentException>(() =>
            new Experience(
                studentId,
                "ABC Company",
                "Developer",
                new DateTime(2026, 5, 1),
                new DateTime(2026, 4, 1),
                "Development work"));
    }

    [Fact]
    public void Project_ValidDetails_CreatesProject()
    {
        var project = new Project(
            Guid.NewGuid(),
            "HireFlow",
            "A job portal",
            "https://example.com");

        Assert.Equal("HireFlow", project.Title);
    }

    [Fact]
    public void Company_EmptyName_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => new Company("", null, null));
    }

    [Fact]
    public void Opening_NegativeSalary_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Opening(
                Guid.NewGuid(),
                "Developer",
                "Software development",
                "Noida",
                -1000));
    }

    [Fact]
    public void WeeklyPlan_MarkCompleted_ChangesCompletionStatus()
    {
        var plan = new WeeklyPlan(
            Guid.NewGuid(),
            DateTime.UtcNow,
            "Complete domain model");

        plan.MarkCompleted();

        Assert.True(plan.IsCompleted);
    }

    [Fact]
    public void Feedback_ValidContent_CreatesFeedback()
    {
        var feedback = new Feedback(
            Guid.NewGuid(),
            null,
            "Good interview experience");

        Assert.Equal("Good interview experience", feedback.Content);
    }
}
