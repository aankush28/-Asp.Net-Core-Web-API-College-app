using CollegeApp.Data;
using DemoNeoGovTest.Data.config;
using Microsoft.EntityFrameworkCore;

namespace DemoNeoGovTest.Data
{
    public class CollegeDBContext : DbContext
    {
        public CollegeDBContext(DbContextOptions<CollegeDBContext> options) : base(options)
        {
            
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }

        public DbSet<User> User { get; set; }

        public DbSet<Role> Role { get; set; }

        public DbSet<RolePrivilege> RolePrivilege { get; set; }

        public DbSet<UserRoleMapping> UserRoleMapping { get; set; }
        public DbSet<UserType> UserTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           modelBuilder.ApplyConfiguration(new StudentConfig());
           modelBuilder.ApplyConfiguration(new DepartmentConfig());
           modelBuilder.ApplyConfiguration(new UserConfig());
           modelBuilder.ApplyConfiguration(new RoleConfig());
           modelBuilder.ApplyConfiguration(new RolePrivilegeConfig());
           modelBuilder.ApplyConfiguration(new UserRoleMappingConfig());
           modelBuilder.ApplyConfiguration(new UserTypeConfig());
        }
    }
}
