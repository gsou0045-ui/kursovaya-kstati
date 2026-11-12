using LibraryServer.Models;
using Microsoft.EntityFrameworkCore;
namespace LibraryServer.Data;
public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }
    public DbSet<User> Users => Set<User>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<BookCopy> BookCopies => Set<BookCopy>();
    public DbSet<Borrow> Borrows => Set<Borrow>();
    public DbSet<HoldQueue> HoldQueue => Set<HoldQueue>();
    public DbSet<History> History => Set<History>();
    public DbSet<ShopItem> ShopItems => Set<ShopItem>(); 
    public DbSet<UserInventory> UserInventories => Set<UserInventory>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<User>(e =>
        {
            e.HasIndex(u => u.Username).IsUnique();
            e.Property(u => u.Username).HasMaxLength(100).IsRequired();
            e.Property(u => u.FullName).HasMaxLength(200).IsRequired();
            e.Property(u => u.PasswordHash).HasMaxLength(200).IsRequired();
            e.Property(u => u.Salt).HasMaxLength(100).IsRequired();
            e.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
        });
        mb.Entity<Book>(e =>
        {
            e.HasQueryFilter(b => !b.IsDeleted);
            e.HasIndex(b => b.ISBN).IsUnique();
            e.Property(b => b.Title).HasMaxLength(300).IsRequired();
            e.Property(b => b.Author).HasMaxLength(200).IsRequired();
            e.Property(b => b.ISBN).HasMaxLength(20);
        });
        mb.Entity<BookCopy>(e =>
        {
            e.HasIndex(c => c.InventoryNumber).IsUnique();
            e.Property(c => c.InventoryNumber).HasMaxLength(50).IsRequired();
            e.Property(c => c.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne(c => c.Book).WithMany(b => b.Copies).HasForeignKey(c => c.BookId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(c => c.ReservedForUser).WithMany().HasForeignKey(c => c.ReservedForUserId).OnDelete(DeleteBehavior.SetNull);
        });
        mb.Entity<Borrow>(e =>
        {
            e.HasOne(b => b.Copy).WithMany(c => c.Borrows).HasForeignKey(b => b.CopyId);
            e.HasOne(b => b.User).WithMany(u => u.Borrows).HasForeignKey(b => b.UserId);
        });
        mb.Entity<HoldQueue>(e =>
        {
            e.HasIndex(h => new { h.UserId, h.BookId }).IsUnique();
            e.HasOne(h => h.Book).WithMany(b => b.Holds).HasForeignKey(h => h.BookId);
            e.HasOne(h => h.User).WithMany(u => u.Holds).HasForeignKey(h => h.UserId);
        });
        mb.Entity<History>(e =>
        {
            e.Property(h => h.ActionType).HasConversion<string>().HasMaxLength(50);
            e.Property(h => h.Details).HasMaxLength(500);
            e.HasOne(h => h.User).WithMany(u => u.History).HasForeignKey(h => h.UserId);
        });
        mb.Entity<UserInventory>(e =>
        {
            e.HasOne(ui => ui.User).WithMany(u => u.Inventory).HasForeignKey(ui => ui.UserId);
            e.HasOne(ui => ui.Item).WithMany().HasForeignKey(ui => ui.ShopItemId);
        });
    }
}