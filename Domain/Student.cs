using Domain.Policy;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public sealed class Student
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public int Age { get; private set; }
        public int? TeacherId { get; private set; }
        public Teacher? Teacher { get; private set; }

        private Student () { } // Ef

        private Student (string name, int age)
        {
            Name = name;
            Age = age;
        }

        public static Student Create(string name, int age) 
        { 
            name = name?.Trim() ?? "";

            if (!StudentValidation.NameRegex.IsMatch(name)) 
            {
                throw new ValidationException("Invalid name syntax");
            }

            if (age < 16 || age > 99)
            {
                throw new ValidationException("Invalid age");
            }

            return new Student (name, age);
        }

        public void UpdateName(string name)
        {
            name = name?.Trim() ?? "";

            if (!StudentValidation.NameRegex.IsMatch(name))
            {
                throw new ValidationException("Invalid name syntax");
            }

            Name = name;
        }

        public void UpdateAge(int age) 
        {
            if (age < 16 || age > 99)
            {
                throw new ValidationException("Invalid age");
            }

            Age = age;
        }
    }
}
