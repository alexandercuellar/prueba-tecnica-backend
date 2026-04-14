using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration
{
    public class AcademicProgramConfig : IEntityTypeConfiguration<AcademicProgram>
    {

        public void Configure(EntityTypeBuilder<AcademicProgram> builder)
        {
            builder.ToTable("AcademicPrograms");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.Credits);

            builder.Property(x => x.Status)
                .IsRequired()
                .HasDefaultValue(1);
        }
    }
}
