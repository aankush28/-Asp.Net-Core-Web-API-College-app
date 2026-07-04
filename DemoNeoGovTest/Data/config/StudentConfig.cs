using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DemoNeoGovTest.Data.config
{
    public class StudentConfig:IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.ToTable("Students");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).UseIdentityColumn();
            builder.Property(e => e.StudentName).IsRequired().HasMaxLength(100);
            builder.Property(e => e.Email).IsRequired().HasMaxLength(100);
            builder.Property(e => e.Address).HasMaxLength(200);
            builder.Property(e => e.DOB).IsRequired();

            builder.HasData(new List<Student>()
            {
             new Student {
                 Id = 1,
                 StudentName = "Ankush",
                 Email = "ankush@gmail.com",
                 Address = "H72 new Delhi",
                 DOB = new DateTime(2004, 02, 29)
             },
             new Student {
                 Id = 2,
                 StudentName = "Gupta",
                 Email = "gupta@gmail.com",
                 Address = "H72 new Delhi",
                 DOB = new DateTime(2004, 02, 29)
             },
             });

            builder.HasOne(s => s.Department)
                .WithMany(d => d.Students)
                .HasForeignKey(s => s.DepartmentId)
                .HasConstraintName("FK_Student_Department");

        }
    }
}
