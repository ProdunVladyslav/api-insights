using Domain.Policy;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public sealed class Teacher
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Subject { get; private set; }
        public ICollection<Student> Students { get; private set; } = new List<Student>();

        private Teacher() { } // EF
        private Teacher(string name, string subject)
        {
            Name = name;
            Subject = subject;
        }

        public static Teacher Create(string name, string subject)
        {
            name = name?.Trim() ?? "";
            subject = subject?.Trim() ?? "";

            if (!TeacherValidation.NameRegex.IsMatch(name)) {
                throw new ValidationException("Invalid teacher name.");
            }

            if (!TeacherValidation.SubjectRegex.IsMatch(subject)) {
                throw new ValidationException("Invalid subject name;");
            }

            return new Teacher(
                name,
                subject
            );
        }

        public void AddStudent(Student student)
        {
            Students.Add(student);
        }

        public void RemoveStudent(Student student) { 
            Students.Remove(student);
        }

        public void UpdateName(string name) 
        { 
            name = name?.Trim() ?? "";

            if (!TeacherValidation.NameRegex.IsMatch(name))
            {
                throw new ValidationException("Invalid teacher name.");
            }

            Name = name;
        }

        public void UpdateSubject(string subject) 
        {
            subject = subject?.Trim() ?? "";

            if (!TeacherValidation.SubjectRegex.IsMatch(subject))
            {
                throw new ValidationException("Invalid subject name;");
            }

            Subject = subject;
        }
    }
}
