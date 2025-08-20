using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.RegularExpressions;

namespace CuslidatorsDbFirst.CustomValidators
{
    public class StrongPasswordAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return new ValidationResult("Please enter your password.");
            }

            string password = value as string;
            var messageBuilder = new StringBuilder();

            if (password.Length < 8)
            {
                messageBuilder.AppendLine("Password must be at least 8 characters long.");
            }

            if (!Regex.IsMatch(password, @"[A-Z]"))
            {
                messageBuilder.AppendLine("Password must contain at least one uppercase letter.");
            }

            if (!Regex.IsMatch(password, @"\d"))
            {
                messageBuilder.AppendLine("Password must contain at least one number.");
            }

            if (!Regex.IsMatch(password, @"[^a-zA-Z0-9]"))
            {
                messageBuilder.AppendLine("Password must contain at least one special character.");
            }

            string message = messageBuilder.ToString().Trim();
            return string.IsNullOrEmpty(message)
                ? ValidationResult.Success
                : new ValidationResult(message);
        }
    }
}
