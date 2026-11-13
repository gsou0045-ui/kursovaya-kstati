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

        var admin = new User { Username = "admin", PasswordHash = adminHash, Salt = adminSalt, FullName = "Админ", Role = UserRole.Admin };
        var reader1 = new User { Username = "reader1", PasswordHash = readerHash, Salt = readerSalt, FullName = "Кто То Там", Role = UserRole.Reader };
        var reader2 = new User { Username = "reader2", PasswordHash = readerHash, Salt = readerSalt, FullName = "Фамилия Имя Отчество", Role = UserRole.Reader };
        var reader3 = new User { Username = "reader3", PasswordHash = readerHash, Salt = readerSalt, FullName = "Некоторый Алексей О-вич", Role = UserRole.Reader };
        var reader4 = new User { Username = "reader4", PasswordHash = readerHash, Salt = readerSalt, FullName = "Подозрительная Елена Т-вна", Role = UserRole.Reader };
        var reader5 = new User { Username = "reader5", PasswordHash = readerHash, Salt = readerSalt, FullName = "Безфамильный Дмитрий Е-вич", Role = UserRole.Reader };
        var reader6 = new User { Username = "reader6", PasswordHash = readerHash, Salt = readerSalt, FullName = "Вот-Она Ольга Ц-вна", Role = UserRole.Reader };
        var reader7 = new User { Username = "reader7", PasswordHash = readerHash, Salt = readerSalt, FullName = "Не-такси Максим З-вич", Role = UserRole.Reader };
        
        db.Users.AddRange(admin, reader1, reader2, reader3, reader4, reader5, reader6, reader7);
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
            ExternalLink = "https://mangalib.me/ru/manga/197--evangelion?ui=12127738",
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
            Title = "Цветы для Элджернона",
            Author = "Дэниел Киз",
            ISBN = "978-5-17-092572-8",
            Year = 1959,
            Description = "Учёные совершают революционный прорыв в нейробиологии, разработав операцию по искусственному увеличению интеллекта. После успешного теста на мыши по имени Элджернон исследователи проводят эксперимент на умственно отсталом Чарли Гордоне, который обладает непреодолимым желанием учиться. Операция проходит успешно, и Чарли стремительно превращается в гения, превосходящего умы своих создателей. Однако вместе с феноменальным IQ он приобретает способность трезво анализировать окружающих и с когнитивным диссонансом осознаёт, что мир вовсе не так добр, а учёные видели в нём лишь биологический инструмент. Ситуация выходит из-под контроля, когда Элджернон начинает стремительно терять рассудок. Понимая, что его собственный разум обречён, Чарли включает холодную логику и начинает гонку со временем, чтобы успеть завершить исследование собственного угасания.",
            CoverImageUrl = "/images/covers/FfA.jpg",
            InternationalTitle = "Flowers for Algernon",
            ExternalLink = "https://litmir.club/br/?b=14257",
            AverageRating = 9.4,
            BorrowCount = 112
        };

        db.Books.AddRange(book1, book2, book3, book4, book5);
        await db.SaveChangesAsync();

        var copies = new List<BookCopy>();
        int invCounter = 1;
        var allBooks = new[] { book1, book2, book3, book4, book5 };
        
        foreach (var book in allBooks)
        {
            int copiesCount = new Random().Next(10, 15);
            for (int i = 0; i < copiesCount; i++)
            {
                copies.Add(new BookCopy { BookId = book.Id, InventoryNumber = $"INV-{invCounter++:D3}", Status = CopyStatus.Available });
            }
        }
        
        db.BookCopies.AddRange(copies);
        await db.SaveChangesAsync();

        var random = new Random();
        var readersList = new[] { reader1, reader2, reader3, reader4, reader5, reader6, reader7 };
        var borrows = new List<Borrow>();

        int[] dailyBorrowCounts = { 5, 22, 4, 18, 8, 25, 12 };

        for (int dayOffset = 6; dayOffset >= 0; dayOffset--)
        {
            int borrowsToday = dailyBorrowCounts[6 - dayOffset];
            
            for (int i = 0; i < borrowsToday; i++)
            {
                var copy = copies[random.Next(copies.Count)];
                var reader = readersList[random.Next(readersList.Length)];
                var borrowDate = DateTime.UtcNow.AddDays(-dayOffset).AddHours(-random.Next(1, 12));

                bool isReturned = random.Next(100) < 60; 
                
                var borrow = new Borrow
                {
                    CopyId = copy.Id,
                    UserId = reader.Id,
                    BorrowedAt = borrowDate,
                    DueDate = borrowDate.AddDays(14),
                    ReturnedAt = isReturned ? borrowDate.AddHours(random.Next(2, 48)) : null
                };

                borrows.Add(borrow);

                if (!isReturned) copy.Status = CopyStatus.Borrowed;
            }
        }

        for (int i = 0; i < 4; i++)
        {
            var copy = copies[random.Next(copies.Count)];
            if (copy.Status != CopyStatus.Available) continue;

            var reader = readersList[random.Next(readersList.Length)];
            var borrowDate = DateTime.UtcNow.AddDays(-random.Next(20, 30));
            
            var overdueBorrow = new Borrow
            {
                CopyId = copy.Id,
                UserId = reader.Id,
                BorrowedAt = borrowDate,
                DueDate = borrowDate.AddDays(14),
                ReturnedAt = null
            };
            borrows.Add(overdueBorrow);
            copy.Status = CopyStatus.Borrowed;
        }

        db.Borrows.AddRange(borrows);
        await db.SaveChangesAsync();

        var popularBooks = new[] { book2, book3 }; 

        foreach (var popBook in popularBooks)
        {
            var popCopies = copies.Where(c => c.BookId == popBook.Id).ToList();
            foreach (var c in popCopies) c.Status = CopyStatus.Borrowed;

            int queueLength = random.Next(3, 5);
            var shuffledReaders = readersList.OrderBy(x => random.Next()).Take(queueLength).ToList();

            for (int i = 0; i < shuffledReaders.Count; i++)
            {
                db.HoldQueue.Add(new HoldQueue
                {
                    BookId = popBook.Id,
                    UserId = shuffledReaders[i].Id,
                    OrderNumber = i + 1,
                    CreatedAt = DateTime.UtcNow.AddHours(-random.Next(1, 48))
                });
            }
        }

        await db.SaveChangesAsync();


        var shopItems = new List<ShopItem>
        {
  
            new ShopItem { Name = "Пакет данных", Description = "Обычный пакет. Содержит базовых и редких сущностей.", Price = 100, Type = "LootBox", Rarity = "Common" },
            new ShopItem { Name = "Пакет АСУ ТП", Description = "Промышленный пакет. Шанс выпадения экзотических сущностей.", Price = 300, Type = "LootBox", Rarity = "Rare" },
            new ShopItem { Name = "Рут-доступ", Description = "Доступ к корню системы. Содержит аномалии.", Price = 1000, Type = "LootBox", Rarity = "Exotic" },

  
            new ShopItem { Name = "Улитка переполнения стека", Description = "Сборщик. Медленно ползет к синим нейронам. Дает +5 очков. Уязвима для красных ошибок.", Price = 50, Type = "Specimen", Rarity = "Common", Category = "Bottom-dweller", VisualValue = "snail" },
            new ShopItem { Name = "Узел-интроверт", Description = "Сборщик. Любит одиночество. Собирает данные. Дает +5 очков. Уязвим для красных ошибок.", Price = 40, Type = "Specimen", Rarity = "Common", Category = "Flora", VisualValue = "moss" },
            new ShopItem { Name = "Синхро-минноу", Description = "Сборщик. Плывет строго по TCP. Собирает данные. Дает +5 очков. Уязвим для красных ошибок.", Price = 60, Type = "Specimen", Rarity = "Common", Category = "Pelagic", VisualValue = "minnow" },


            new ShopItem { Name = "Рекурсивная медуза", Description = "Инженер. Ускоряет сборщиков в радиусе действия в 2 раза. Не собирает сама.", Price = 120, Type = "Specimen", Rarity = "Rare", Category = "Pelagic", VisualValue = "jelly" },
            new ShopItem { Name = "Демон-архитектор", Description = "Инженер. Строит ауру ускорения. Баффает сборщиков рядом.", Price = 140, Type = "Specimen", Rarity = "Rare", Category = "Bottom-dweller", VisualValue = "shrimp" },
            new ShopItem { Name = "Сниффер пакетов", Description = "Инженер. Пассивно ускоряет движение обычных существ.", Price = 130, Type = "Specimen", Rarity = "Rare", Category = "Flora", VisualValue = "cucumber" },


            new ShopItem { Name = "Скат с плавающей запятой", Description = "Охотник. Очень быстрый. Ловит синие нейроны. Дает +15 очков.", Price = 300, Type = "Specimen", Rarity = "Exotic", Category = "Pelagic", VisualValue = "manta" },
            new ShopItem { Name = "Часовое ядро", Description = "Охотник. Очень быстрый. Избегает красных ошибок. Дает +15 очков.", Price = 350, Type = "Specimen", Rarity = "Exotic", Category = "Anomaly", VisualValue = "nautilus" },
            new ShopItem { Name = "Телепатический API", Description = "Охотник. Активно ищет данные. Передает их без запроса. Дает +15 очков.", Price = 320, Type = "Specimen", Rarity = "Exotic", Category = "Bottom-dweller", VisualValue = "axolotl" },


            new ShopItem { Name = "Байт Шрёдингера", Description = "Пожиратель. Иммунитет аквариума. Ест только красные ошибки. Дает +30 очков.", Price = 800, Type = "Specimen", Rarity = "Anomalous", Category = "Anomaly", VisualValue = "octopus" },
            new ShopItem { Name = "Левиафан нулевого дня", Description = "Пожиратель. Апекс-хищник. Очищает аквариум от сбоев. Дает +30 очков.", Price = 900, Type = "Specimen", Rarity = "Anomalous", Category = "Anomaly", VisualValue = "leviathan" }
        };

        db.ShopItems.AddRange(shopItems);
        await db.SaveChangesAsync();
    }
}