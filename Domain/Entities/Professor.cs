using Domain.Common;

namespace Domain.Entities
{
    public class Professor : AuditableBaseEntity
    {
        public string ContractNumber { get; set; }
        public string FirstName { get; set; }
        public string? SecondName { get; set; }
        public string FirstLastName { get; set; }
        public string? SecondLastName { get; set; }
        public int Status { get; set; } = 1;
        public ICollection<Subject> Subjects { get; set; } = new List<Subject>();

    }
}
