using System.ComponentModel.DataAnnotations;

namespace DemoNeoGovTest.Models
{
    public class RoleDTO
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Role Name is required.")]
        public string RoleName { get; set; }

        public string Description { get; set; }
        [Required(ErrorMessage = "IsActive is required.")]
        public bool IsActive { get; set; }

    }
}
