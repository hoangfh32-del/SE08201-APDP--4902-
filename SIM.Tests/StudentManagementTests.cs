using System.ComponentModel.DataAnnotations;
using SIM.Models.Academic;

namespace SIM.Tests
{
    public class StudentManagementTests
    {
        [Theory]
        [InlineData("an@example.test", true)]
        [InlineData("an@", false)]
        [InlineData("", false)]
        public void StudentForm_ValidatesEmail(string email, bool valid)
        {
            var form = new StudentForm { Code = "SV01", FullName = "An", Email = email, Program = "Computing" };
            var results = new List<ValidationResult>();
            Validator.TryValidateObject(form, new ValidationContext(form), results, true);
            Assert.Equal(valid, !results.Any(r => r.MemberNames.Contains(nameof(StudentForm.Email))));
        }
    }
}