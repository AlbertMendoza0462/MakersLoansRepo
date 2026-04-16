using Application.Interfaces;
using Identity.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Services
{
    public class PermissionService : IPermissionService
    {
        private readonly IdentityContext _context;

        public PermissionService(IdentityContext context)
        {
            _context = context;
        }

        public async Task<bool> RoleHasPermissionAsync(string role, string permission)
        {
            return await _context.RolePermissions
                .Include(rp => rp.Role)
                .Include(rp => rp.Permission)
                .AnyAsync(rp =>
                    rp.Role.Name == role &&
                    rp.Permission.Name == permission);
        }
    }
}
