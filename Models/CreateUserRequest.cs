using System.ComponentModel.DataAnnotations;
using UserManagementAPI.Validation;

namespace UserManagementAPI.Models;

public class CreateUserRequest : IValidatableObject
{
    [Required]
    [NotWhitespace]
    [StringLength(200, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [NotWhitespace]
    [EmailAddress]
    [StringLength(320)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [NotWhitespace]
    [StringLength(100, MinimumLength = 1)]
    public string Department { get; set; } = string.Empty;

    [Required]
    [NotWhitespace]
    [StringLength(100, MinimumLength = 1)]
    public string JobTitle { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FullName.Trim().Length < 2)
            yield return new ValidationResult("Full name must be at least 2 characters after trimming.", [nameof(FullName)]);
        if (Department.Trim().Length < 1)
            yield return new ValidationResult("Department cannot be empty after trimming.", [nameof(Department)]);
        if (JobTitle.Trim().Length < 1)
            yield return new ValidationResult("Job title cannot be empty after trimming.", [nameof(JobTitle)]);
    }
}
