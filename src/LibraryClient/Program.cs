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
            new { username, password });
        if (status == 200 && body is not null)
        {
            _api.CurrentUserId = body.UserId;
            _api.CurrentUsername = body.Username;
            _api.CurrentFullName = body.FullName;
            Console.WriteLine($"Добро пожаловать, {body.FullName}!");
            Console.WriteLine($"Роль: {body.Role}");
            await ReaderMenuAsync();
        }
        else
        {
            var err = await _api.PostAsync<ErrorResponse>("/api/auth/login",
                new { username, password });
            Console.WriteLine($"Не удалось войти. Проверьте логин/пароль");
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
            Console.WriteLine($"Регистрация успешна. Добро пожаловать, {body.FullName}");
            await ReaderMenuAsync();
        }
        else
        {
            Console.WriteLine("Ошибка регистрации. Возможно, логин уже занят");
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
                    return;
                default:
                    Console.WriteLine("Нет такого пункта");
                    break;
            }
        }
    }
    private static Task ShowBookDetailsAsync() {Console.WriteLine("TODO"); return Task.CompletedTask;}
    private static Task BorrowAsync() {Console.WriteLine("TODO"); return Task.CompletedTask;}
    private static Task ReturnAsync() {Console.WriteLine("TODO"); return Task.CompletedTask;}
    private static Task HoldAsync() {Console.WriteLine("TODO"); return Task.CompletedTask;}
    private static Task ShowMyBorrowsAsync() {Console.WriteLine("TODO"); return Task.CompletedTask;}
    private static Task ShowMyHoldsAsync() {Console.WriteLine("TODO"); return Task.CompletedTask;}
    private static Task CancelHoldAsync() {Console.WriteLine("TODO"); return Task.CompletedTask;}
    private static Task ShowHistoryAsync() {Console.WriteLine("TODO"); return Task.CompletedTask;}
    private static string Trunc(string s, int max)
        => s.Length <= max ? s : s.Substring(0, max - 1) + "…";
}