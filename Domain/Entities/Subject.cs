using Domain.Common;

namespace Domain.Entities
{
    public class Subject : AuditableBaseEntity
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int Credits { get; set; } = 3;
        public int Status { get; set; } = 1;
        public int ProfessorId { get; set; }
        public Professor Professor { get; set; }
        public ICollection<StudentSubject> StudentSubjects { get; set; } = new List<StudentSubject>();

    }
}
