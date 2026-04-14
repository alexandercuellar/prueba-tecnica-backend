using Domain.Common;
using System.Reflection.Metadata.Ecma335;

namespace Domain.Entities
{
    public class StudentSubject:AuditableBaseEntity
    {
        public int Status { get; set; } = 1;
        public int StudentId { get; set; }
        public Student Student { get; set; }
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }
    }
}
