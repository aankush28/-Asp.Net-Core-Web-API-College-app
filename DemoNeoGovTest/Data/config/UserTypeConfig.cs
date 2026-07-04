using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DemoNeoGovTest.Data.config
{
    public class UserTypeConfig: IEntityTypeConfiguration<UserType>
    {
        public void Configure(EntityTypeBuilder<UserType> builder)
        {
            builder.ToTable("UserTypes");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).UseIdentityColumn();
            builder.Property(e => e.Name).IsRequired();
            builder.Property(e => e.Description).IsRequired();

            builder.HasData(new List<UserType>()
            {
                new UserType { Id = 1, Name = "Student", Description = "Student user with full access" },
                new UserType { Id = 2, Name = "Faculty", Description = "Faculty user with limited access" },
                new UserType { Id = 3, Name = "Supporting Staff", Description = "Supporting staff user with minimal access" },
                new UserType { Id = 4, Name = "Parents", Description = "Parent user with minimal access" }
            }
            );
            
        }
    }
}
