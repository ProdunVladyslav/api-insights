using System.ComponentModel.DataAnnotations;

namespace AppInsign.DTOs.Requests
{
    public sealed class CreateStudentRequest
    {
        [Required]
        [MinLength(1)]
        public string Name { get; set; } = string.Empty;

        [Range(16, 99)]
        public int Age { get; set; }
    }

    public sealed class UpdateStudentRequest
    {
        [MinLength(1)]
        public string? Name { get; set; }

        [Range(16, 99)]
        public int? Age { get; set; }
    }
}
