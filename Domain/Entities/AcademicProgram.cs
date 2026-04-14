using Domain.Common;

namespace Domain.Entities
{
    public class AcademicProgram : AuditableBaseEntity
    {
        public string Name { get; set; }
        public int Credits { get; set; }
        public int Status { get; set; } = 1;
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
