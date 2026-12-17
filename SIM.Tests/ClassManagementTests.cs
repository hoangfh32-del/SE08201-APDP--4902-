
using System.ComponentModel.DataAnnotations;
using SIM.Models.Academic;

namespace SIM.Tests;

public class ClassManagementTests
{
    private static List<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();

        Validator.TryValidateObject(
            model,
            new ValidationContext(model),
            results,
            true
        );

        return results;
    }

    [Fact]
    public void SectionForm_WithValidData_ShouldPass()
    {
        // Arrange
        var form = new SectionForm
        {
            Code = "CS01",
            CourseCode = "C01",
            StartsOn = new DateOnly(2026, 1, 1),
            EndsOn = new DateOnly(2026, 5, 1),
            Credits = 3,
            Capacity = 30,
            TeacherIds = new[] { 1 }
        };

        // Act
        var results = Validate(form);

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public void SectionForm_WithInvalidCapacity_ShouldFail()
    {
        // Arrange
        var form = new SectionForm
        {
            Code = "CS01",
            CourseCode = "C01",
            StartsOn = new DateOnly(2026, 1, 1),
            EndsOn = new DateOnly(2026, 5, 1),
            Credits = 3,
            Capacity = 0,
            TeacherIds = new[] { 1 }
        };

        // Act
        var results = Validate(form);

        // Assert
        Assert.Contains(results,
            r => r.MemberNames.Contains(nameof(SectionForm.Capacity)));
    }

    [Fact]
    public void SectionForm_WithoutTeacher_ShouldFail()
    {
        // Arrange
        var form = new SectionForm
        {
            Code = "CS01",
            CourseCode = "C01",
            StartsOn = new DateOnly(2026, 1, 1),
            EndsOn = new DateOnly(2026, 5, 1),
            Credits = 3,
            Capacity = 30,
            TeacherIds = Array.Empty<int>()
        };

        // Act
        var results = Validate(form);

        // Assert
        Assert.Contains(results,
            r => r.MemberNames.Contains(nameof(SectionForm.TeacherIds)));
    }

    [Fact]
    public void MeetingForm_WithValidData_ShouldPass()
    {
        // Arrange
        var form = new MeetingForm
        {
            Day = 2,
            Slot = 1,
            Room = "A101"
        };

        // Act
        var results = Validate(form);

        // Assert
        Assert.Empty(results);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(8, 1)]
    [InlineData(2, 9)]
    public void MeetingForm_WithInvalidDayOrSlot_ShouldFail(
        int day, int slot)
    {
        // Arrange
        var form = new MeetingForm
        {
            Day = day,
            Slot = slot,
            Room = "A101"
        };

        // Act
        var results = Validate(form);

        // Assert
        Assert.NotEmpty(results);
    }

    [Fact]
    public void MeetingForm_WithEmptyRoom_ShouldFail()
    {
        // Arrange
        var form = new MeetingForm
        {
            Day = 2,
            Slot = 1,
            Room = ""
        };

        // Act
        var results = Validate(form);

        // Assert
        Assert.Contains(results,
            r => r.MemberNames.Contains(nameof(MeetingForm.Room)));
    }
}
