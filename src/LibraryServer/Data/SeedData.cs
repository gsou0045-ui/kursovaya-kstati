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
            Description = "Внутренний дворец императора - место, скрывающее сотни политических интриг. Именно туда в качестве служанки попадает Маомао, скромная дочь аптекаря. Она планирует тихо отработать свой срок, но когда наследники престола начинают умирать от загадочной болезни, девушка использует свои познания в фармакологии и анонимно вычисляет причину отравления. Её действия привлекают внимание проницательного управляющего Жэньши. Теперь прагматичной травнице предстоит стать личным дегустатором ядов и распутывать сложные заговоры, скрытые за стенами гарема.",
            CoverImageUrl = "/images/covers/pharmacist.jpg",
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
            Description = "Человечество оказывается на грани выживания, когда Землю атакуют Ангелы - колоссальные и непостижимые биоформы. Единственным средством противостояния им становятся Евангелионы - гигантские машины, разработанные секретным агентством «NERV». Однако управлять ими способны только избранные подростки. Замкнутый юноша Синдзи Икари по приказу своего жестокого отца вынужден сесть в кокпит Евы-01. Теперь ему предстоит вести войну не только с внешним врагом, но и с пучинами собственного разума, пытаясь справиться с тотальным одиночеством.",
            CoverImageUrl = "/images/covers/Eva.jpg",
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
            Description = "После победы над Королём Демонов отряд героев распадается. Для бессмертной эльфийки Фрирен десятилетний поход кажется лишь незначительным эпизодом, и она спокойно уходит на поиски новой магии. Реальность настигает её спустя полвека, когда лидер их отряда умирает от старости. Столкнувшись с потерей, Фрирен осознаёт, насколько быстротечна человеческая жизнь и как мало внимания она уделяла товарищам. Испытывая глубокое сожаление, она отправляется в новое странствие по старому маршруту, чтобы изучить природу человеческих чувств.",
            CoverImageUrl = "/images/covers/Friren.jpg",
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
            Description = "Средневековый мир терроризируют Йома - монстры-оборотни, пожирающие людей. Единственной защитой человечества становится тайная Организация, которая создаёт воительниц Клеймор, имплантируя обычным девушкам кровь и плоть чудовищ. Клэр - молодая воительница низшего ранга, обладающая слабыми физическими показателями. Балансируя на грани потери рассудка из-за сдерживания внутренней демонической энергии, Клэр выполняет опасные заказы, ведомая долгосрочной стратегией мести конкретному существу из своего прошлого.",
            CoverImageUrl = "/images/covers/Claymore.jpg",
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
            Description = "Гениальный старшеклассник Лайт Ягами, разочарованный в судебной системе, находит чёрную записную книжку, обронённую богом смерти. Инструкция гласит: человек, чьё имя будет вписано в тетрадь, умрёт. Лайт решает провести глобальную зачистку криминального мира и построить идеальное общество под именем нового бога - Киры. Массовые смертоносные приговоры привлекают внимание Интерпола, который подключает к делу эксцентричного детектива L. Между двумя аналитиками начинается жестокий интеллектуальный поединок.",
            CoverImageUrl = "/images/covers/Deathnote.jpg",
            InternationalTitle = "Death note",
            ExternalLink = "https://1.readmanga.club/tetrad_smerti__A5327",
            AverageRating = 9.5,
            BorrowCount = 98
        };
        db.Books.AddRange(book1, book2, book3, book4, book5);
        await db.SaveChangesAsync();
        db.BookCopies.AddRange(
            new BookCopy {BookId = book1.Id, InventoryNumber = "INV-001", Status = CopyStatus.Available},
            new BookCopy {BookId = book1.Id, InventoryNumber = "INV-002", Status = CopyStatus.Available},
            new BookCopy {BookId = book2.Id, InventoryNumber = "INV-003", Status = CopyStatus.Available},
            new BookCopy {BookId = book3.Id, InventoryNumber = "INV-004", Status = CopyStatus.Available},
            new BookCopy {BookId = book3.Id, InventoryNumber = "INV-005", Status = CopyStatus.Available},
            new BookCopy {BookId = book3.Id, InventoryNumber = "INV-006", Status = CopyStatus.Available}
        );
        await db.SaveChangesAsync();
    }
}