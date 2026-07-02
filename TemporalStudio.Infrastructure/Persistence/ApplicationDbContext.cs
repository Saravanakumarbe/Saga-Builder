using Microsoft.EntityFrameworkCore;
using TemporalStudio.Domain.Entities;

namespace TemporalStudio.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<Plugin> Plugins => Set<Plugin>();
    public DbSet<PluginVersion> PluginVersions => Set<PluginVersion>();
    public DbSet<WorkflowDefinition> WorkflowDefinitions => Set<WorkflowDefinition>();
    public DbSet<WorkflowVersion> WorkflowVersions => Set<WorkflowVersion>();
    public DbSet<WorkflowExecution> WorkflowExecutions => Set<WorkflowExecution>();
    public DbSet<WorkflowExecutionStep> WorkflowExecutionSteps => Set<WorkflowExecutionStep>();
    public DbSet<WorkflowVariable> WorkflowVariables => Set<WorkflowVariable>();
    public DbSet<ExecutionLog> ExecutionLogs => Set<ExecutionLog>();
    public DbSet<ExecutionEvent> ExecutionEvents => Set<ExecutionEvent>();
    public DbSet<Secret> Secrets => Set<Secret>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasPostgresExtension("uuid-ossp");

        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.ToTable("Tenant");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Slug).HasMaxLength(120).IsRequired();
            entity.HasIndex(e => e.Slug).IsUnique();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("User");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UserName).HasMaxLength(120).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(320).IsRequired();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasOne(e => e.Tenant).WithMany(e => e.Users).HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("Role");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(120).IsRequired();
            entity.HasOne(e => e.Tenant).WithMany(e => e.Roles).HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.ToTable("Permission");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(120).IsRequired();
            entity.Property(e => e.Resource).HasMaxLength(120).IsRequired();
            entity.Property(e => e.Action).HasMaxLength(120).IsRequired();
            entity.HasOne(e => e.Tenant).WithMany(e => e.Permissions).HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.ToTable("UserRole");
            entity.HasKey(e => new { e.UserId, e.RoleId });
            entity.HasOne(e => e.User).WithMany(e => e.UserRoles).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Role).WithMany(e => e.UserRoles).HasForeignKey(e => e.RoleId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.ToTable("RolePermission");
            entity.HasKey(e => new { e.RoleId, e.PermissionId });
            entity.HasOne(e => e.Role).WithMany(e => e.RolePermissions).HasForeignKey(e => e.RoleId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Permission).WithMany(e => e.RolePermissions).HasForeignKey(e => e.PermissionId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Plugin>(entity =>
        {
            entity.ToTable("Plugin");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.HasOne(e => e.Tenant).WithMany(e => e.Plugins).HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PluginVersion>(entity =>
        {
            entity.ToTable("PluginVersion");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Version).HasMaxLength(50).IsRequired();
            entity.HasOne(e => e.Plugin).WithMany(e => e.Versions).HasForeignKey(e => e.PluginId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<WorkflowDefinition>(entity =>
        {
            entity.ToTable("WorkflowDefinition");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.TriggerType).HasMaxLength(100).IsRequired();
            entity.HasOne(e => e.Tenant).WithMany(e => e.WorkflowDefinitions).HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<WorkflowVersion>(entity =>
        {
            entity.ToTable("WorkflowVersion");
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.WorkflowDefinition).WithMany(e => e.Versions).HasForeignKey(e => e.WorkflowDefinitionId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<WorkflowExecution>(entity =>
        {
            entity.ToTable("WorkflowExecution");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CorrelationId).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
            entity.HasOne(e => e.Tenant).WithMany(e => e.WorkflowExecutions).HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.WorkflowDefinition).WithMany(e => e.Executions).HasForeignKey(e => e.WorkflowDefinitionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.WorkflowVersion).WithMany(e => e.Executions).HasForeignKey(e => e.WorkflowVersionId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<WorkflowExecutionStep>(entity =>
        {
            entity.ToTable("WorkflowExecutionStep");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
            entity.HasOne(e => e.WorkflowExecution).WithMany(e => e.Steps).HasForeignKey(e => e.WorkflowExecutionId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<WorkflowVariable>(entity =>
        {
            entity.ToTable("WorkflowVariable");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(120).IsRequired();
            entity.HasOne(e => e.WorkflowVersion).WithMany(e => e.Variables).HasForeignKey(e => e.WorkflowVersionId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ExecutionLog>(entity =>
        {
            entity.ToTable("ExecutionLog");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Level).HasMaxLength(50).IsRequired();
            entity.HasOne(e => e.WorkflowExecution).WithMany(e => e.Logs).HasForeignKey(e => e.WorkflowExecutionId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ExecutionEvent>(entity =>
        {
            entity.ToTable("ExecutionEvent");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.EventType).HasMaxLength(120).IsRequired();
            entity.HasOne(e => e.WorkflowExecution).WithMany(e => e.Events).HasForeignKey(e => e.WorkflowExecutionId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Secret>(entity =>
        {
            entity.ToTable("Secret");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Key).HasMaxLength(200).IsRequired();
            entity.HasOne(e => e.Tenant).WithMany(e => e.Secrets).HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
