using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Validation;

/// <summary>Ensures a string is not null, empty, or whitespace-only (after typical model binding).</summary>
public sealed class NotWhitespaceAttribute : ValidationAttribute
{
    public NotWhitespaceAttribute() : base("The {0} field cannot be empty or whitespace.")
    {
    }

    public override bool IsValid(object? value)
    {
        if (value is null)
            return false;
        if (value is string s)
            return !string.IsNullOrWhiteSpace(s);
        return true;
    }
}
