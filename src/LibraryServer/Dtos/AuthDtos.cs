namespace LibraryServer.Dtos;
public record RegisterDto(string Username, string Password, string FullName);
public record LoginDto(string Username, string Password);
public record ChangePasswordDto(string OldPassword, string NewPassword);
public record AuthResponseDto(string Token, int UserId, string Username, string FullName, string Role);
public record BookCreateDto(string Title, string Author, string? ISBN, int? Year, string? Description);
public record BookUpdateDto(string Title, string Author, string? ISBN, int? Year, string? Description);
public record BookListItemDto(
    int Id,
    string Title,
    string Author,
    string? ISBN,
    int? Year,
    int TotalCopies,
    int AvailableCopies);
public record BookDetailsDto(
    int Id,
    string Title,
    string Author,
    string? ISBN,
    int? Year,
    string? Description,
    List<CopyDto> Copies);

public record CopyDto(
    int Id,
    string InventoryNumber,
    string Status,
    int? ReservedForUserId,
    DateTime? ReservedUntil);
public record CopyCreateDto(string InventoryNumber);
public record CopyStatusUpdateDto(string Status);