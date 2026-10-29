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
            Description = "Исторический детектив о молодой травнице Маомао.",
            CoverImageUrl = "https://rm.one-way.work/uploads/pics/02/38/012_o.jpg",
            InternationalTitle = "The Apothecary Diaries",
            ExternalLink = "https://mangalib.me/ru/manga/6192--kusuriya-no-hitorigoto?section=chapters",
            AverageRating = 9.79,
            BorrowCount = 42
        };
        var book2 = new Book
        {
            Title = "Евангелион",
            Author = "Ёшиюки Садамото",
            ISBN = "978-5-91996-248-9",
            Year = 1994,
            Description = "Культовая научно-фантастическая драма о 14-летнем Синдзи Икари.",
            CoverImageUrl = "https://sei.one-way.work/uploads/pics/01/09/441_o.jpg",
            InternationalTitle = "Neon Genesis Evangelion",
            ExternalLink = "https://mangalib.me/ru/manga/197--evangelion?section=chapters&ui=12127738",
            AverageRating = 9.38,
            BorrowCount = 127

        };
        var book3 = new Book
        {
            Title = "Фрирен, провожающая в последний путь",
            Author = "Канэхито Ямада (сюжет), Цукаса Абэ (отрисовка)",
            ISBN = "978-5-0000-0000-1",
            Year = 2020,
            Description = "Философское фэнтези о бессмертной эльфийке Фрирен.",
            CoverImageUrl = "https://rm.one-way.work/uploads/pics/01/78/809_o.jpg",
            InternationalTitle = "Frieren: Beyond Journey's End",
            ExternalLink = "https://mangalib.me/ru/manga/31604--sousou-no-frieren?section=chapters&ui=12127738",
            AverageRating = 9.53,
            BorrowCount = 45
        };
        var book4 = new Book
        {
            Title = "Клеймор",
            Author = "Норихиро Яги",
            ISBN = "978-5-91996-000-0",
            Year = 2001,
            Description = "Средневековый мир терроризируют Йома - оборотни, пожирающие людей. Единственная защита человечества - созданные тайной Организацией воительницы.",
            CoverImageUrl = "https://rm.one-way.work/uploads/pics/01/06/761_o.jpg",
            InternationalTitle = "Claymore",
            ExternalLink = "https://mangalib.me/ru/manga/69--claymore?section=chapters&ui=12127738",
            AverageRating = 9.14,
            BorrowCount = 21
        };
        var book5 = new Book
        {
            Title = "Тетрадь смерти",
            Author = "Цугуми Оба (сюжет), Такэси Обата (отрисовка)",
            ISBN = "978-5-389-12242-0",
            Year = 2003,
            Description = "Мрачный мистический детектив о лучшем ученике Японии Лайте Ягами, в руки которого попадает блокнот бога смерти. Любое имя, вписанное туда, обрекает человека на гибель.",
            CoverImageUrl = "https://rm.one-way.work/uploads/pics/00/29/598_o.jpg",
            InternationalTitle = "Death note",
            ExternalLink = "https://1.readmanga.club/tetrad_smerti__A5327/vol1/1",
            AverageRating = 9.5,
            BorrowCount = 98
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