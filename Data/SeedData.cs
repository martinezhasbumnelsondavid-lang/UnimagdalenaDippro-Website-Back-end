using dippro_website_backEnd.Models.Auth;
using Microsoft.EntityFrameworkCore;

namespace dippro_website_backEnd.Data;

public static class SeedData
{
    public static async Task SeedAsync(SliderDbContext context)
    {
        if (!await context.Roles.AnyAsync())
        {
            var newSuperAdminRole = new Role
            {
                Name = "SuperAdmin",
                Description = "Super Administrador con acceso completo al sistema"
            };

            context.Roles.Add(newSuperAdminRole);
            await context.SaveChangesAsync();
        }
        
        if (!await context.Permissions.AnyAsync())
        {
            var permissions = new List<Permission>
            {
                new Permission { Name = "ManageConvocatorias", Description = "Gestionar convocatorias" },
                new Permission { Name = "ManageCompanies", Description = "Gestionar empresas" },
                new Permission { Name = "ManageUsers", Description = "Gestionar usuarios" },
                new Permission { Name = "ManageRoles", Description = "Gestionar roles y permisos" },
                new Permission { Name = "ManageStatistics", Description = "Gestionar estadísticas" },
                new Permission { Name = "ManageCalendar", Description = "Gestionar calendario" },
                new Permission { Name = "ManageTestimonies", Description = "Gestionar testimonios" },
                new Permission { Name = "ManageModalities", Description = "Gestionar modalidades" },
                new Permission { Name = "ManageTeam", Description = "Gestionar equipo" },
                new Permission { Name = "ViewAuditLogs", Description = "Ver logs de auditoría" }
            };

            context.Permissions.AddRange(permissions);
            await context.SaveChangesAsync();
        }
        
        var superAdminRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == "SuperAdmin");
        if (superAdminRole != null)
        {
            var existingRolePermissions = await context.RolePermissions
                .Where(rp => rp.RoleId == superAdminRole.Id)
                .ToListAsync();

            if (!existingRolePermissions.Any())
            {
                var allPermissions = await context.Permissions.ToListAsync();
                var rolePermissions = allPermissions.Select(p => new RolePermission
                {
                    RoleId = superAdminRole.Id,
                    PermissionId = p.Id
                }).ToList();

                context.RolePermissions.AddRange(rolePermissions);
                await context.SaveChangesAsync();
            }
        }
    }
}
