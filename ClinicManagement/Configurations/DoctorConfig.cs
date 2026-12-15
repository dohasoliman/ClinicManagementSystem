using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagement.Configurations
{
    public class DoctorConfig : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.HasOne(D => D.Clinic)
                .WithMany(C => C.Doctors)
                .HasForeignKey(D => D.ClinicId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(D => D.FullName).IsRequired(true).HasMaxLength(100);
            builder.HasIndex(D => D.FullName).IsUnique();

            builder.Property(D => D.Email).IsRequired(true).HasMaxLength(100);
            builder.HasIndex(D => D.Email).IsUnique();

            builder.Property(D => D.Phone).IsRequired(true).HasMaxLength(20);
            builder.HasIndex(D => D.Phone).IsUnique();

            builder.Property(D => D.Title).HasConversion<string>().HasMaxLength(20);
        }
    }
}
