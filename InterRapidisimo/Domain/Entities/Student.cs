using Domain.Common;
using System.Net.NetworkInformation;

namespace Domain.Entities
{
    public class Student:AuditableBaseEntity
    {
        public string FirstName { get; set; }
        public string? SecondName { get; set; }
        public string FirstLastName { get; set; }
        public string? SecondLastName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime BirthDate { get; set; }
        public int Status { get; set; } = 1;
        public int ProgramId { get; set; }
        public AcademicProgram Program { get; set; }
        public ICollection<StudentSubject> StudentSubjects { get; set; } = new List<StudentSubject>();
    }
}
