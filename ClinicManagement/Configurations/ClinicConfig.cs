using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagement.Configurations
{
    public class ClinicConfig : IEntityTypeConfiguration<Clinic>
    {
        public void Configure(EntityTypeBuilder<Clinic> builder)
        {
            builder.Property(C => C.Name).IsRequired(true).HasMaxLength(100);
            builder.HasIndex(C => C.Name).IsUnique();
            builder.Property(C => C.specialty).IsRequired(true).HasMaxLength(100);
            builder.Property(C => C.Location).IsRequired(true).HasMaxLength(200);
            builder.Property(C => C.Phone).IsRequired(true).HasMaxLength(20);

        }
    }
}
