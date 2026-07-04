using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DemoNeoGovTest.Data.config
{
    public class UserRoleMappingConfig: IEntityTypeConfiguration<UserRoleMapping>
    {
        public void Configure(EntityTypeBuilder<UserRoleMapping> builder)
        {
            builder.ToTable("UserRoleMappings");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).UseIdentityColumn();
            builder.HasIndex(e => new { e.UserId, e.RoleId },"UK_UserRoleMapping").IsUnique();
            builder.Property(e => e.UserId).IsRequired();
            builder.Property(e => e.RoleId).IsRequired();
            builder.HasOne(n=> n.Role)
                .WithMany(n => n.UserRoleMappings)
                .HasForeignKey(n => n.RoleId)
                .HasConstraintName("FK_UserRoleMapping_Role");
            builder.HasOne(n => n.User)
                .WithMany(n => n.UserRoleMappings)
                .HasForeignKey(n => n.UserId)
                .HasConstraintName("FK_UserRoleMapping_User"); 
        }
}
}
