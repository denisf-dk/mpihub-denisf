using Mpihub.Bff.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Mpihub.Bff.Data;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Workspace> Workspaces => Set<Workspace>();
    public DbSet<WorkspaceMember> WorkspaceMembers => Set<WorkspaceMember>();
    public DbSet<Channel> Channels => Set<Channel>();
    public DbSet<Message> Messages => Set<Message>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>()
            .HasIndex(x => x.KeycloakSub)
            .IsUnique();

        b.Entity<Workspace>()
            .HasIndex(x => x.Slug)
            .IsUnique();

        b.Entity<WorkspaceMember>()
            .HasKey(x => new { x.WorkspaceId, x.UserId });

        b.Entity<Channel>()
            .HasIndex(x => new { x.WorkspaceId, x.Name })
            .IsUnique(false);

        b.Entity<Message>()
            .HasIndex(x => new { x.WorkspaceId, x.ChannelId, x.CreatedAt });

        base.OnModelCreating(b);
    }
}
