using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration
{
    public class ProfeSsorConfig : IEntityTypeConfiguration<Professor>
    {
        public void Configure(EntityTypeBuilder<Professor> builder)
        {
            builder.ToTable("Professors");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.ContractNumber)
                .IsRequired();

            builder.HasIndex(x => x.ContractNumber)
              .IsUnique();

            builder.Property(x => x.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x=>x.SecondName)
                .HasMaxLength(100);

            builder.Property(x => x.FirstLastName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x=>x.SecondLastName)
                .HasMaxLength(100);

            builder.Property(x => x.Status)
                .IsRequired()
                .HasDefaultValue(1);
        }
    }
}
