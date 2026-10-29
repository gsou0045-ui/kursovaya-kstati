namespace LibraryServer.Dtos;
public record RegisterDto(string Username, string Password, string FullName);
public record LoginDto(string Username, string Password);
public record ChangePasswordDto(string OldPassword, string NewPassword);
public record AuthResponseDto(string Token, int UserId, string Username, string FullName, string Role);
public record BookCreateDto(
    string Title, string Author, string? ISBN, int? Year, string? Description,
    string? CoverImageUrl, string? InternationalTitle, string? ExternalLink);
public record BookUpdateDto(
    string Title, string Author, string? ISBN, int? Year, string? Description,
    string? CoverImageUrl, string? InternationalTitle, string? ExternalLink);
public record BookListItemDto(
    int Id, string Title, string Author, string? ISBN, int? Year, 
    int TotalCopies, int AvailableCopies,
    string? CoverImageUrl, string? InternationalTitle, double AverageRating, int BorrowCount);
public record BookDetailsDto(
    int Id, string Title, string Author, string? ISBN, int? Year, string? Description, 
    List<CopyDto> Copies,
    string? CoverImageUrl, string? InternationalTitle, string? ExternalLink, double AverageRating, int BorrowCount);
public record CopyDto(
    int Id,
    string InventoryNumber,
    string Status,
    int? ReservedForUserId,
    DateTime? ReservedUntil);
public record CopyCreateDto(string InventoryNumber);
public record CopyStatusUpdateDto(string Status);
public record BorrowCreateDto(int CopyId);
public record BorrowDto(
    int Id,
    int CopyId,
    string InventoryNumber,
    int BookId,
    string BookTitle,
    DateTime BorrowedAt,
    DateTime DueDate,
    DateTime? ReturnedAt);
public record ReturnResultDto(
    int BorrowId,
    DateTime ReturnedAt,
    string? NextReservedFor);
public record HoldCreateDto(int BookId);
public record HoldDto(
    int Id,
    int BookId,
    string BookTitle,
    int OrderNumber,
    DateTime CreatedAt);
public record HoldCreateResultDto(
    int HoldId,
    int Position,
    string? Message);
public record RateDto(int Rating);