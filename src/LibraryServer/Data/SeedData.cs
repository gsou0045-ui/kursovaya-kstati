using LibraryServer.Models;
using LibraryServer.Services;
using Microsoft.EntityFrameworkCore;
namespace LibraryServer.Data;
public static class SeedData
{
    public static async Task InitializeAsync(LibraryDbContext db)
    {
        if (await db.Users.AnyAsync())
            return;
        var (adminHash, adminSalt) = PasswordHasher.Hash("admin");
        var (readerHash, readerSalt) = PasswordHasher.Hash("reader");
        var admin = new User
        {
            Username = "admin",
            PasswordHash = adminHash,
            Salt = adminSalt,
            FullName = "Админ",
            Role = UserRole.Admin
        };
        var reader1 = new User
        {
            Username = "reader1",
            PasswordHash = readerHash,
            Salt = readerSalt,
            FullName = "Кто-то-там Кто-то-там Кто-то-тамович",
            Role = UserRole.Reader
        };
        var reader2 = new User
        {
            Username = "reader2",
            PasswordHash = readerHash,
            Salt = readerSalt,
            FullName = "Фамилия Имя Отчество",
            Role = UserRole.Reader
        };
        db.Users.AddRange(admin, reader1, reader2);
        await db.SaveChangesAsync();
        var book1 = new Book
        {
            Title = "Монолог фармацевта",
            Author = "Нацу Хьюга",
            ISBN = "978-5-605-18231-3",
            Year = 2017,
            Description = "Исторический детектив о молодой травнице Маомао."
        };
        var book2 = new Book
        {
            Title = "Евангелион нового поколения",
            Author = "Ёшиюки Садамото",
            ISBN = "978-5-91996-248-9",
            Year = 1994,
            Description = "Культовая научно-фантастическая драма о 14-летнем Синдзи Икари."

        };
        var book3 = new Book
        {
            Title = "Провожающая в последний путь Фрирен",
            Author = "Канэхито Ямада (сюжет), Цукаса Абэ (отрисовка)",
            ISBN = "978-5-0000-0000-1",
            Year = 2020,
            Description = "Философское фэнтези о бессмертной эльфийке Фрирен."
        };
        var book4 = new Book
        {
            Title = "Клеймор",
            Author = "Норихиро Яги",
            ISBN = "978-5-91996-000-0",
            Year = 2001,
            Description = "Средневековый мир терроризируют Йома - оборотни, пожирающие людей. Единственная защита человечества - созданные тайной Организацией воительницы."    
        };
        var book5 = new Book
        {
            Title = "Тетрадь смерти",
            Author = "Цугуми Оба (сюжет), Такэси Обата (отрисовка)",
            ISBN = "978-5-389-12242-0",
            Year = 2003,
            Description = "Мрачный мистический детектив о лучшем ученике Японии Лайте Ягами, в руки которого попадает блокнот бога смерти. Любое имя, вписанное туда, обрекает человека на гибель."
        };
        db.Books.AddRange(book1, book2, book3, book4, book5);
        await db.SaveChangesAsync();
        db.BookCopies.AddRange(
            new BookCopy { BookId = book1.Id, InventoryNumber = "INV-001", Status = CopyStatus.Available },
            new BookCopy { BookId = book1.Id, InventoryNumber = "INV-002", Status = CopyStatus.Available },
            new BookCopy { BookId = book2.Id, InventoryNumber = "INV-003", Status = CopyStatus.Available },
            new BookCopy { BookId = book3.Id, InventoryNumber = "INV-004", Status = CopyStatus.Available },
            new BookCopy { BookId = book3.Id, InventoryNumber = "INV-005", Status = CopyStatus.Available },
            new BookCopy { BookId = book3.Id, InventoryNumber = "INV-006", Status = CopyStatus.Available }
        );

        await db.SaveChangesAsync();
    }
}