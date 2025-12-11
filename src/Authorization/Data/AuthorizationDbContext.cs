using BuildingBlocks.Persistence;
using Authorization.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace Authorization.Data;

/// <summary>
/// Authorization database context
/// </summary>
public class AuthorizationDbContext : BaseDbContext
{
    public AuthorizationDbContext(DbContextOptions<AuthorizationDbContext> options, IHttpContextAccessor httpContextAccessor)
        : base(options, httpContextAccessor)
    {
    }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<Menu> Menus => Set<Menu>();
    public DbSet<RoleMenuPermission> RoleMenuPermissions => Set<RoleMenuPermission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<UserGroup> UserGroups => Set<UserGroup>();
    public DbSet<GroupRole> GroupRoles => Set<GroupRole>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Role configuration
        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("Roles");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);
            
            entity.HasIndex(e => e.Name)
                .IsUnique();
            
            entity.Property(e => e.Description)
                .HasMaxLength(500);
        });

        // Group configuration
        modelBuilder.Entity<Group>(entity =>
        {
            entity.ToTable("Groups");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);
            
            entity.HasIndex(e => e.Name)
                .IsUnique();
            
            entity.Property(e => e.Description)
                .HasMaxLength(500);
        });

        // Menu configuration
        modelBuilder.Entity<Menu>(entity =>
        {
            entity.ToTable("Menus");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);
            
            entity.Property(e => e.DisplayName)
                .HasMaxLength(100);
            
            entity.Property(e => e.Icon)
                .HasMaxLength(50);
            
            entity.Property(e => e.Route)
                .HasMaxLength(500);

            entity.HasOne(e => e.Parent)
                .WithMany(e => e.Children)
                .HasForeignKey(e => e.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // RoleMenuPermission configuration
        modelBuilder.Entity<RoleMenuPermission>(entity =>
        {
            entity.ToTable("RoleMenuPermissions");
            entity.HasKey(e => e.Id);
            
            entity.HasIndex(e => new { e.RoleId, e.MenuId })
                .IsUnique();

            entity.HasOne(e => e.Role)
                .WithMany(e => e.RoleMenuPermissions)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Menu)
                .WithMany(e => e.RoleMenuPermissions)
                .HasForeignKey(e => e.MenuId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // UserRole configuration
        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.ToTable("UserRoles");
            entity.HasKey(e => e.Id);
            
            entity.HasIndex(e => new { e.UserId, e.RoleId })
                .IsUnique();

            entity.HasOne(e => e.Role)
                .WithMany(e => e.UserRoles)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // UserGroup configuration
        modelBuilder.Entity<UserGroup>(entity =>
        {
            entity.ToTable("UserGroups");
            entity.HasKey(e => e.Id);
            
            entity.HasIndex(e => new { e.UserId, e.GroupId })
                .IsUnique();

            entity.HasOne(e => e.Group)
                .WithMany(e => e.UserGroups)
                .HasForeignKey(e => e.GroupId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // GroupRole configuration
        modelBuilder.Entity<GroupRole>(entity =>
        {
            entity.ToTable("GroupRoles");
            entity.HasKey(e => e.Id);
            
            entity.HasIndex(e => new { e.GroupId, e.RoleId })
                .IsUnique();

            entity.HasOne(e => e.Group)
                .WithMany(e => e.GroupRoles)
                .HasForeignKey(e => e.GroupId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Role)
                .WithMany(e => e.GroupRoles)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
