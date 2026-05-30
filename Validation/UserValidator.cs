using System.Net.Mail;
using UserManagementAPI.Models;

namespace UserManagementAPI.Validation;

public static class UserValidator
{
    public static List<string> Validate(User? user, bool isUpdate = false)
    {
        var errors = new List<string>();

        if (user is null)
        {
            errors.Add("Request body is required.");
            return errors;
        }

        if (string.IsNullOrWhiteSpace(user.FirstName))
        {
            errors.Add("FirstName is required.");
        }
        else if (user.FirstName.Length > 100)
        {
            errors.Add("FirstName must not exceed 100 characters.");
        }

        if (string.IsNullOrWhiteSpace(user.LastName))
        {
            errors.Add("LastName is required.");
        }
        else if (user.LastName.Length > 100)
        {
            errors.Add("LastName must not exceed 100 characters.");
        }

        if (string.IsNullOrWhiteSpace(user.Email))
        {
            errors.Add("Email is required.");
        }
        else if (!IsValidEmail(user.Email))
        {
            errors.Add("Email must be a valid email address.");
        }
        else if (user.Email.Length > 255)
        {
            errors.Add("Email must not exceed 255 characters.");
        }

        if (!string.IsNullOrWhiteSpace(user.Department) && user.Department.Length > 100)
        {
            errors.Add("Department must not exceed 100 characters.");
        }

        if (!isUpdate && user.Id != 0)
        {
            errors.Add("Id should not be provided when creating a user.");
        }

        return errors;
    }

    public static bool IsValidEmail(string email)
    {
        try
        {
            _ = new MailAddress(email);
            return email.Contains('@') && !email.StartsWith('@') && !email.EndsWith('@');
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
