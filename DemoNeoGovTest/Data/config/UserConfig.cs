using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DemoNeoGovTest.Data.config
{
    public class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).UseIdentityColumn();

            builder.Property(e => e.Username).IsRequired();
            builder.Property(e => e.Password).IsRequired();
            builder.Property(e => e.PasswordSalt).IsRequired();
            builder.Property(e => e.IsActive).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.CreatedDate).IsRequired();
            builder.Property(e => e.UserTypeId).IsRequired();

            builder.HasOne(n => n.UserType)
                .WithMany(n => n.Users)
                .HasForeignKey(n => n.UserTypeId)
                .HasConstraintName("FK_Users_UserTypes");
        }
    }
}

