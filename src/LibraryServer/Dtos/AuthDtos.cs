namespace LibraryServer.Dtos;
public record RegisterDto(string Username, string Password, string FullName);
public record LoginDto(string Username, string Password);
public record ChangePasswordDto(string OldPassword, string NewPassword);
public record AuthResponseDto(string Token, int UserId, string Username, string FullName, string Role);