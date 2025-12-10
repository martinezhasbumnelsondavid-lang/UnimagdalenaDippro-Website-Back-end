namespace dippro_website_backEnd.Models.Auth;

public class Permission
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    
    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
