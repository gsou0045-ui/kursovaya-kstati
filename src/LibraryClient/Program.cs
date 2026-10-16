using LibraryClient.Models;
using LibraryClient.Services;
namespace LibraryClient;
public class Program
{
    private static ApiClient _api = null!;
    public static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Библиотечная система");
        Console.Write("Адрес сервера: ");
        var input = Console.ReadLine();
        var baseUrl = string.IsNullOrWhiteSpace(input)
            ? "https://curly-dollop-pj4xxjj46w4vhjw9-5000.app.github.dev"
            : input.TrimEnd('/');
        _api = new ApiClient(baseUrl);
        await MainMenuAsync();
    }
    private static async Task MainMenuAsync()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Главное меню");
            if (_api.CurrentUserId > 0)
                Console.WriteLine($"Вы вошли как: {_api.CurrentFullName} (@{_api.CurrentUsername})");
            Console.WriteLine("[1] Вход");
            Console.WriteLine("[2] Регистрация");
            Console.WriteLine("[3] Просмотреть каталог");
            Console.WriteLine("[0] Выход");
            Console.Write("Выбор: ");
            var choice = Console.ReadLine();
            Console.WriteLine();
            switch (choice)
            {
                case "1": await LoginAsync(); break;
                case "2": await RegisterAsync(); break;
                case "3": await ShowCatalogAsync(); break;
                case "0": return;
                default:
                    Console.WriteLine("Нет такого пункта");
                    break;
            }
        }
    }
    private static async Task LoginAsync()
    {
        Console.Write("Логин: ");
        var username = Console.ReadLine() ?? "";
        Console.Write("Пароль: ");
        var password = Console.ReadLine() ?? "";
        var (status, body) = await _api.PostAsync<AuthResponse>("/api/auth/login",
            new {username, password});
        if (status == 200 && body is not null)
        {
            _api.CurrentUserId = body.UserId;
            _api.CurrentUsername = body.Username;
            _api.CurrentFullName = body.FullName;
            _api.CurrentRole = body.Role;
            Console.WriteLine($"Добро пожаловать, {body.FullName}!");
            Console.WriteLine($"Роль: {body.Role}");
            if (body.Role == "Admin")
                await AdminMenuAsync();
            else
                await ReaderMenuAsync();
        }
        else
        {
            Console.WriteLine("Не удалось войти. Проверьте логин/пароль");
        }
    }
    private static async Task RegisterAsync()
    {
        Console.Write("Логин: ");
        var username = Console.ReadLine() ?? "";
        Console.Write("Пароль: ");
        var password = Console.ReadLine() ?? "";
        Console.Write("ФИО: ");
        var fullName = Console.ReadLine() ?? "";
        var (status, body) = await _api.PostAsync<AuthResponse>("/api/auth/register",
            new { username, password, fullName });
        if (status == 200 && body is not null)
        {
            _api.CurrentUserId = body.UserId;
            _api.CurrentUsername = body.Username;
            _api.CurrentFullName = body.FullName;
            _api.CurrentRole = body.Role;
            Console.WriteLine($"Регистрация успешна. Добро пожаловать, {body.FullName}");
            await ReaderMenuAsync();
        }
        else
        {
            Console.WriteLine("Ошибка регистрации. Возможно, логин уже занят");
        }
    }
    private static async Task ReaderMenuAsync()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Меню читателя");
            Console.WriteLine("[1] Каталог книг");
            Console.WriteLine("[2] Детали книги");
            Console.WriteLine("[3] Взять книгу");
            Console.WriteLine("[4] Вернуть книгу");
            Console.WriteLine("[5] Встать в очередь");
            Console.WriteLine("[6] Мои выдачи");
            Console.WriteLine("[7] Моя очередь");
            Console.WriteLine("[8] Выйти из очереди");
            Console.WriteLine("[9] История действий");
            Console.WriteLine("[0] Выйти из аккаунта");
            Console.Write("Выбор: ");
            var choice = Console.ReadLine();
            Console.WriteLine();
            switch (choice)
            {
                case "1": await ShowCatalogAsync(); break;
                case "2": await ShowBookDetailsAsync(); break;
                case "3": await BorrowAsync(); break;
                case "4": await ReturnAsync(); break;
                case "5": await HoldAsync(); break;
                case "6": await ShowMyBorrowsAsync(); break;
                case "7": await ShowMyHoldsAsync(); break;
                case "8": await CancelHoldAsync(); break;
                case "9": await ShowHistoryAsync(); break;
                case "0":
                    _api.CurrentUserId = 0;
                    _api.CurrentUsername = null;
                    _api.CurrentFullName = null;
                    _api.CurrentRole = null;
                    return;
                default:
                    Console.WriteLine("Нет такого пункта");
                    break;
            }
        }
    }
    private static async Task ShowCatalogAsync()
    {
        var (status, books) = await _api.GetAsync<List<BookListItem>>("/api/books");
        if (status != 200 || books is null)
        {
            Console.WriteLine($"Не удалось получить каталог. Код: {status}");
            return;
        }
        if (books.Count == 0)
        {
            Console.WriteLine("Каталог пуст");
            return;
        }
        Console.WriteLine($"{"ID",-5} {"Название",-40} {"Автор",-25} {"Год",-6} {"Свободно",-10}");
        Console.WriteLine(new string('─', 90));
        foreach (var b in books)
        {
            Console.WriteLine($"{b.Id,-5} {Trunc(b.Title, 40),-40} {Trunc(b.Author, 25),-25} {b.Year?.ToString() ?? "—",-6} {b.AvailableCopies}/{b.TotalCopies,-8}");
        }
    }
    private static async Task ShowBookDetailsAsync()
    {
        Console.Write("ID книги: ");
        if (!int.TryParse(Console.ReadLine(), out var id)) return;
        var (status, book) = await _api.GetAsync<BookDetails>($"/api/books/{id}");
        if (status != 200 || book is null)
        {
            Console.WriteLine($"Книга не найдена. Код: {status}");
            return;
        }
        Console.WriteLine($"Название: {book.Title}");
        Console.WriteLine($"Автор: {book.Author}");
        Console.WriteLine($"ISBN: {book.Isbn ?? "-"}");
        Console.WriteLine($"Год: {book.Year?.ToString() ?? "-"}");
        Console.WriteLine($"Описание: {book.Description ?? "-"}");
        Console.WriteLine();
        Console.WriteLine("Экземпляры:");
        Console.WriteLine($"{"ID",-5} {"Инв. номер",-20} {"Статус",-12} {"Резерв для",-12} {"До",-20}");
        Console.WriteLine(new string('─', 75));
        foreach (var c in book.Copies)
        {
            var reservedUntil = c.ReservedUntil?.ToString("dd.MM.yyyy HH:mm") ?? "-";
            var reservedFor = c.ReservedForUserId?.ToString() ?? "-";
            Console.WriteLine($"{c.Id,-5} {c.InventoryNumber,-20} {c.Status,-12} {reservedFor,-12} {reservedUntil,-20}");
        }
    }
    private static async Task BorrowAsync()
    {
        Console.Write("ID экземпляра: ");
        if (!int.TryParse(Console.ReadLine(), out var copyId)) return;
        var (status, body) = await _api.PostAsync<BorrowInfo>("/api/borrows",
            new { copyId });
        if (status == 201 && body is not null)
        {
            Console.WriteLine($"Книга выдана: {body.BookTitle}");
            Console.WriteLine($"Вернуть до: {body.DueDate:dd.MM.yyyy}");
        }
        else if (status == 409)
        {
            Console.WriteLine("Экземпляр занят или зарезервирован за другим");
        }
        else
        {
            Console.WriteLine($"Ошибка. Код: {status}");
        }
    }
    private static async Task ReturnAsync()
    {
        Console.Write("ID выдачи: ");
        if (!int.TryParse(Console.ReadLine(), out var borrowId)) return;
        var (status, body) = await _api.PatchAsync<ReturnResult>($"/api/borrows/{borrowId}/return");
        if (status == 200 && body is not null)
        {
            Console.WriteLine("Книга возвращена");
            if (!string.IsNullOrEmpty(body.NextReservedFor))
                Console.WriteLine($"Следующий в очереди: {body.NextReservedFor} (резерв на 48 часов)");
            else
                Console.WriteLine("Очередь пуста, экземпляр доступен");
        }
        else
        {
            Console.WriteLine($"Ошибка возврата. Код: {status}");
        }
    }
    private static async Task HoldAsync()
    {
        Console.Write("ID книги: ");
        if (!int.TryParse(Console.ReadLine(), out var bookId)) return;
        var (status, body) = await _api.PostAsync<HoldCreateResult>("/api/holds",
            new { bookId });
        if (status == 201 && body is not null)
        {
            Console.WriteLine($"Вы в очереди. Позиция: {body.Position}");
        }
        else if (status == 200 && body is not null)
        {
            Console.WriteLine(body.Message ?? "Книга выдана сразу");
        }
        else if (status == 409)
        {
            Console.WriteLine("Вы уже в очереди на эту книгу");
        }
        else
        {
            Console.WriteLine($"Ошибка. Код: {status}");
        }
    }
    private static async Task ShowMyBorrowsAsync()
    {
        var (status, borrows) = await _api.GetAsync<List<BorrowInfo>>("/api/borrows/my");
        if (status != 200 || borrows is null)
        {
            Console.WriteLine($"Ошибка. Код: {status}");
            return;
        }
        if (borrows.Count == 0)
        {
            Console.WriteLine("У вас нет активных выдач");
            return;
        }
        Console.WriteLine($"{"ID",-5} {"Книга",-40} {"Инв. номер",-15} {"Выдана",-12} {"Вернуть до",-12}");
        Console.WriteLine(new string('─', 90));
        foreach (var b in borrows)
        {
            Console.WriteLine($"{b.Id,-5} {Trunc(b.BookTitle, 40),-40} {b.InventoryNumber,-15} {b.BorrowedAt:dd.MM.yyyy,-12} {b.DueDate:dd.MM.yyyy,-12}");
        }
    }
    private static async Task ShowMyHoldsAsync()
    {
        var (status, holds) = await _api.GetAsync<List<HoldInfo>>("/api/holds/my");
        if (status != 200 || holds is null)
        {
            Console.WriteLine($"Ошибка. Код: {status}");
            return;
        }
        if (holds.Count == 0)
        {
            Console.WriteLine("Вы не стоите в очереди");
            return;
        }
        Console.WriteLine($"{"ID",-5} {"Книга",-40} {"Позиция",-10} {"Встал",-20}");
        Console.WriteLine(new string('─', 80));
        foreach (var h in holds)
        {
            Console.WriteLine($"{h.Id,-5} {Trunc(h.BookTitle, 40),-40} {h.OrderNumber,-10} {h.CreatedAt:dd.MM.yyyy HH:mm,-20}");
        }
    }
    private static async Task CancelHoldAsync()
    {
        Console.Write("ID записи в очереди: ");
        if (!int.TryParse(Console.ReadLine(), out var holdId)) return;
        var status = await _api.DeleteAsync($"/api/holds/{holdId}");
        if (status == 204)
            Console.WriteLine("Вы вышли из очереди");
        else
            Console.WriteLine($"Ошибка. Код: {status}");
    }
    private static async Task ShowHistoryAsync()
    {
        var (status, entries) = await _api.GetAsync<List<HistoryEntry>>("/api/history");
        if (status != 200 || entries is null)
        {
            Console.WriteLine($"Ошибка. Код: {status}");
            return;
        }
        if (entries.Count == 0)
        {
            Console.WriteLine("История пуста");
            return;
        }
        Console.WriteLine($"{"Дата",-20} {"Действие",-18} {"Описание",-50}");
        Console.WriteLine(new string('─', 90));
        foreach (var e in entries)
        {
            Console.WriteLine($"{e.Timestamp:dd.MM.yyyy HH:mm,-20} {e.ActionType,-18} {Trunc(e.Details ?? "", 50),-50}");
        }
    }
    private static async Task AdminMenuAsync()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Меню администратора");
            Console.WriteLine($"Вы вошли как: {_api.CurrentFullName} (@{_api.CurrentUsername})");
            Console.WriteLine("[1] Каталог книг");
            Console.WriteLine("[2] Детали книги");
            Console.WriteLine("[3] Добавить книгу");
            Console.WriteLine("[4] Обновить книгу");
            Console.WriteLine("[5] Удалить книгу");
            Console.WriteLine("[6] Добавить экземпляр");
            Console.WriteLine("[7] Изменить статус экземпляра");
            Console.WriteLine("[8] Удалить экземпляр");
            Console.WriteLine("[9] Очередь на книгу");
            Console.WriteLine("[A] Читательское меню");
            Console.WriteLine("[0] Выйти из аккаунта");
            Console.Write("Выбор: ");
            var choice = Console.ReadLine()?.ToUpper();
            Console.WriteLine();
            switch (choice)
            {
                case "1": await ShowCatalogAsync(); break;
                case "2": await ShowBookDetailsAsync(); break;
                case "3": await CreateBookAsync(); break;
                case "4": await UpdateBookAsync(); break;
                case "5": await DeleteBookAsync(); break;
                case "6": await CreateCopyAsync(); break;
                case "7": await ChangeCopyStatusAsync(); break;
                case "8": await DeleteCopyAsync(); break;
                case "9": await ShowBookQueueAsync(); break;
                case "A": await ReaderMenuAsync(); break;
                case "0":
                    _api.CurrentUserId = 0;
                    _api.CurrentUsername = null;
                    _api.CurrentFullName = null;
                    _api.CurrentRole = null;
                    return;
                default:
                    Console.WriteLine("Нет такого пункта");
                    break;
            }
        }
    }
    private static async Task CreateBookAsync()
    {
        Console.Write("Название: ");
        var title = Console.ReadLine() ?? "";
        Console.Write("Автор: ");
        var author = Console.ReadLine() ?? "";
        Console.Write("ISBN: ");
        var isbn = Console.ReadLine();
        Console.Write("Год: ");
        var yearInput = Console.ReadLine();
        int? year = int.TryParse(yearInput, out var y) ? y : null;
        Console.Write("Описание: ");
        var description = Console.ReadLine();
        var (status, body) = await _api.PostAsync<BookDetails>("/api/books",
            new
            {
                title,
                author,
                isbn = string.IsNullOrWhiteSpace(isbn) ? null : isbn,
                year,
                description = string.IsNullOrWhiteSpace(description) ? null : description
            });
        if (status == 201 && body is not null)
            Console.WriteLine($"Книга создана. ID: {body.Id}");
        else if (status == 400)
            Console.WriteLine("ISBN занят");
        else
            Console.WriteLine($"Ошибка. Код: {status}");
    }
    private static async Task UpdateBookAsync()
    {
        Console.Write("ID книги: ");
        if (!int.TryParse(Console.ReadLine(), out var id)) return;
        var (getStatus, book) = await _api.GetAsync<BookDetails>($"/api/books/{id}");
        if (getStatus != 200 || book is null)
        {
            Console.WriteLine($"Книга не найдена. Код: {getStatus}");
            return;
        }
        Console.WriteLine($"Текущее название: {book.Title}");
        Console.Write("Новое название: ");
        var title = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(title)) title = book.Title;
        Console.WriteLine($"Текущий автор: {book.Author}");
        Console.Write("Новый автор: ");
        var author = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(author)) author = book.Author;
        Console.WriteLine($"Текущий ISBN: {book.Isbn ?? "-"}");
        Console.Write("Новый ISBN: ");
        var isbn = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(isbn)) isbn = book.Isbn;
        Console.WriteLine($"Текущий год: {book.Year}");
        Console.Write("Новый год: ");
        var yearInput = Console.ReadLine();
        int? year = string.IsNullOrWhiteSpace(yearInput) ? book.Year
            : int.TryParse(yearInput, out var y) ? y : book.Year;
        Console.WriteLine($"Текущее описание: {book.Description ?? "-"}");
        Console.Write("Новое описание: ");
        var description = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(description)) description = book.Description;
        var (status, _) = await _api.PutAsync<BookDetails>($"/api/books/{id}",
            new
            {
                title,
                author,
                isbn = string.IsNullOrWhiteSpace(isbn) ? null : isbn,
                year,
                description
            });
        if (status == 200)
            Console.WriteLine("Книга обновлена");
        else
            Console.WriteLine($"Ошибка. Код: {status}");
    }
    private static async Task DeleteBookAsync()
    {
        Console.Write("ID книги: ");
        if (!int.TryParse(Console.ReadLine(), out var id)) return;
        Console.Write($"Удалить книгу id={id}? (y/n): ");
        if (Console.ReadLine()?.ToLower() != "y") return;
        var status = await _api.DeleteAsync($"/api/books/{id}");
        if (status == 204)
            Console.WriteLine("Книга удалена");
        else if (status == 400)
            Console.WriteLine("Нельзя удалить: есть активные выдачи, резервы или очередь");
        else
            Console.WriteLine($"Ошибка. Код: {status}");
    }
    private static async Task CreateCopyAsync()
    {
        Console.Write("ID книги: ");
        if (!int.TryParse(Console.ReadLine(), out var bookId)) return;
        Console.Write("Инвентарный номер: ");
        var inv = Console.ReadLine() ?? "";
        var (status, body) = await _api.PostAsync<CopyInfo>($"/api/copies?bookId={bookId}",
            new { inventoryNumber = inv });
        if (status == 201 && body is not null)
            Console.WriteLine($"Экземпляр создан. ID: {body.Id}");
        else if (status == 400)
            Console.WriteLine("Такой инвентарный номер уже есть");
        else
            Console.WriteLine($"Ошибка. Код: {status}");
    }
    private static async Task ChangeCopyStatusAsync()
    {
        Console.Write("ID экземпляра: ");
        if (!int.TryParse(Console.ReadLine(), out var id)) return;
        Console.WriteLine("Допустимые статусы: Available, Borrowed, Reserved, Damaged");
        Console.Write("Новый статус: ");
        var status = Console.ReadLine() ?? "";
        var (code, body) = await _api.PatchAsync<CopyInfo>($"/api/copies/{id}",
            new { status });
        if (code == 200 && body is not null)
            Console.WriteLine($"Статус изменён: {body.Status}");
        else
            Console.WriteLine($"Ошибка. Код: {code}");
    }
    private static async Task DeleteCopyAsync()
    {
        Console.Write("ID экземпляра: ");
        if (!int.TryParse(Console.ReadLine(), out var id)) return;
        var status = await _api.DeleteAsync($"/api/copies/{id}");
        if (status == 204)
            Console.WriteLine("Экземпляр удалён");
        else if (status == 400)
            Console.WriteLine("Нельзя удалить: активная выдача или резерв");
        else
            Console.WriteLine($"Ошибка. Код: {status}");
    }
    private static async Task ShowBookQueueAsync()
    {
        Console.Write("ID книги: ");
        if (!int.TryParse(Console.ReadLine(), out var bookId)) return;
        var (status, holds) = await _api.GetAsync<List<HoldInfo>>($"/api/holds/book/{bookId}");
        if (status != 200 || holds is null)
        {
            Console.WriteLine($"Ошибка. Код: {status}");
            return;
        }
        if (holds.Count == 0)
        {
            Console.WriteLine("Очередь пуста");
            return;
        }
        Console.WriteLine($"{"Позиция",-10} {"ID записи",-12} {"Встал",-20}");
        Console.WriteLine(new string('-', 45));
        foreach (var h in holds)
        {
            Console.WriteLine($"{h.OrderNumber,-10} {h.Id,-12} {h.CreatedAt:dd.MM.yyyy HH:mm,-20}");
        }
    }
    private static string Trunc(string s, int max)
        => s.Length <= max ? s : s.Substring(0, max - 1) + "…";
}