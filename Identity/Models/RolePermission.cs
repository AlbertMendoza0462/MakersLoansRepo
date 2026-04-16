using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Models
{
    public class RolePermission
    {
        public string RoleId { get; set; } = default!;

        public IdentityRole Role { get; set; } = default!;

        public Guid PermissionId { get; set; }

        public Permission Permission { get; set; } = default!;
    }
}
