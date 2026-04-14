using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration
{
    public class SubjectConfig : IEntityTypeConfiguration<Subject>
    {
        public void Configure(EntityTypeBuilder<Subject> builder)
        {
            builder.ToTable("Subjects");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Code)
                .IsRequired();

            builder.HasIndex(x => x.Code)
                .IsUnique();

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Description)
                .HasMaxLength(120);

            builder.Property(x => x.Status)
                .IsRequired()
                .HasDefaultValue(1);

            builder.Property(x => x.Credits)
                .IsRequired()
                .HasDefaultValue(3);

            builder.HasOne(x=>x.Professor)
                .WithMany(x=>x.Subjects)
                .HasForeignKey(x=>x.ProfessorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
