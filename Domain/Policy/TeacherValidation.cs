using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Domain.Policy
{
    public static class TeacherValidation
    {
        public static readonly Regex NameRegex = new(
            pattern: @"^(?=.{2,60}$)\p{L}+(?:[ '\.-]\p{L}+)*$",
            options: RegexOptions.Compiled | RegexOptions.CultureInvariant
        );

        public static readonly Regex SubjectRegex = new(
            pattern: @"^(?=.{2,80}$)[\p{L}\p{N}]+(?:[ &/\.-][\p{L}\p{N}]+)*$",
            options: RegexOptions.Compiled | RegexOptions.CultureInvariant
        );

        public static bool IsValidName(string? value) =>
            !string.IsNullOrWhiteSpace(value) && NameRegex.IsMatch(value.Trim());

        public static bool IsValidSubject(string? value) =>
            !string.IsNullOrWhiteSpace(value) && SubjectRegex.IsMatch(value.Trim());
    }
}
