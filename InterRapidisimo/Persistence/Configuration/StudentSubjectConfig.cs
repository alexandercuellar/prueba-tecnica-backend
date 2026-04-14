using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration
{
    public class StudentSubjectConfig : IEntityTypeConfiguration<StudentSubject>
    {
        public void Configure(EntityTypeBuilder<StudentSubject> builder)
        {
            builder.ToTable("StudentSubjects");

            builder.HasKey(x => x.Id);

            builder.HasOne(x=>x.Student)
                .WithMany(x=>x.StudentSubjects)
                .HasForeignKey(x=>x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x=>x.Subject)
                .WithMany(x=>x.StudentSubjects)
                .HasForeignKey(x=>x.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.Status)
                .IsRequired()
                .HasDefaultValue(1);

            builder.HasIndex(x => new { x.StudentId, x.SubjectId })
                .IsUnique();
        }
    }
}
