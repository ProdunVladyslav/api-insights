using System.ComponentModel.DataAnnotations;

namespace AppInsign.DTOs.Requests
{
    public sealed class CreateTeacherRequest
    {
        [Required]
        [MinLength(1)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MinLength(1)]
        public string Subject { get; set; } = string.Empty;
    }

    public sealed class UpdateTeacherRequest
    {
        [MinLength(1)]
        public string? Name { get; set; }

        [MinLength(1)]
        public string? Subject { get; set; }
    }

    public sealed class AddStudentRequest
    {
        [Range(1, int.MaxValue)]
        public int StudentId { get; set; }
    }
}
