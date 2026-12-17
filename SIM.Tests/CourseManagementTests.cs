
using System.ComponentModel.DataAnnotations;
using SIM.Models.Academic;

namespace SIM.Tests;

public class CourseManagementTests
{
    private static List<ValidationResult> Validate(CourseForm form)
    {
        var results = new List<ValidationResult>();

        Validator.TryValidateObject(
            form,
            new ValidationContext(form),
            results,
            true
        );

        return results;
    }

    [Fact]
    public void CourseForm_WithValidData_ShouldPass()
    {
        // Arrange
        var form = new CourseForm
        {
            Code = "CS01",
            Name = "Lap trinh C#",
            Program = "Computing",
            IsOpen = true
        };

        // Act
        var results = Validate(form);

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public void CourseForm_WithEmptyName_ShouldFail()
    {
        // Arrange
        var form = new CourseForm
        {
            Code = "CS01",
            Name = "",
            Program = "Computing"
        };

        // Act
        var results = Validate(form);

        // Assert
        Assert.Contains(results,
            r => r.MemberNames.Contains(nameof(CourseForm.Name)));
    }

    [Fact]
    public void CourseForm_WithInvalidCode_ShouldFail()
    {
        // Arrange
        var form = new CourseForm
        {
            Code = "CS@01",
            Name = "Lap trinh C#",
            Program = "Computing"
        };

        // Act
        var results = Validate(form);

        // Assert
        Assert.Contains(results,
            r => r.MemberNames.Contains(nameof(CourseForm.Code)));
    }
}
