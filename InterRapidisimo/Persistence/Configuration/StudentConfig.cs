using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Data.SqlClient;

namespace Persistence.Configuration
{
    public class StudentConfig : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.ToTable("Students");

            builder.HasKey(x => x.Id);
            builder.Property(x=>x.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x=>x.SecondName)
                .HasMaxLength(100);
            
            builder.Property(x=>x.FirstLastName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x=>x.SecondLastName)
                .HasMaxLength(100);
            
            builder.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength (120);

            builder.HasIndex(x => x.Email)
                .IsUnique();

            builder.Property(x => x.Phone)
                .IsRequired();

            builder.Property(x=>x.Password)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Status)
                .IsRequired()
                .HasDefaultValue(1);

            builder.HasOne(x => x.Program)
                .WithMany(p => p.Students)
                .HasForeignKey(x=>x.ProgramId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
