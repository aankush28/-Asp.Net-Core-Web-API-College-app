using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DemoNeoGovTest.Data.config
{
    public class DepartmentConfig : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("Departments");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).UseIdentityColumn();
            builder.Property(e => e.DepartmentName).IsRequired().HasMaxLength(200);
            builder.Property(e => e.Description).HasMaxLength(550).IsRequired(false);

            builder.HasData(new List<Department>()
            {
             new Department {
                 Id = 1,
                 DepartmentName = "Computer Science",
                 Description = "Department of Computer Science"
             },
             new Department {
                 Id = 2,
                 DepartmentName = "Mathematics",
                 Description = "Department of Mathematics"
             },
             });
        }
    }
}
