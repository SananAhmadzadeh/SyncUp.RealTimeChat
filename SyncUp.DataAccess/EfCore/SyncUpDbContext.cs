using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SyncUp.Entities.Concrete;

namespace SyncUp.DataAccess.EfCore;

public class SyncUpDbContext : IdentityDbContext<AppUser>
{
    public SyncUpDbContext(DbContextOptions<SyncUpDbContext> options) : base(options)
    {
    }
    public DbSet<Message> Messages => Set<Message>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); 

        //Mesaj silinəndə user silinməsin (Restrict)
        builder.Entity<Message>()
            .HasOne(m => m.Sender)
            .WithMany()
            .HasForeignKey(m => m.SenderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
