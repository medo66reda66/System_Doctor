using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System_Doctor.Models;

namespace System_Doctor.Datebase.Entity_configuration
{
    public class DoctorEntitytypeConfiguration : IEntitytypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.HasKey(d => d.Id);
        }
    }
}
