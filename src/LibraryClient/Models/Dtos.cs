namespace LibraryClient.Models;
public class AuthResponse
{
    public string Token {get;set;} = "";
    public int UserId {get;set;}
    public string Username {get;set;} = "";
    public string FullName {get;set;} = "";
    public string Role {get;set;} = "";
}
public class BookListItem
{
    public int Id {get;set;}
    public string Title {get;set;} = "";
    public string Author {get;set;} = "";
    public string? Isbn {get;set;}
    public int? Year {get;set;}
    public int TotalCopies {get;set;}
    public int AvailableCopies {get;set;}
}
public class BookDetails
{
    public int Id {get;set;}
    public string Title {get;set;} = "";
    public string Author {get;set;} = "";
    public string? Isbn {get;set;}
    public int? Year {get;set;}
    public string? Description {get;set;}
    public List<CopyInfo> Copies {get;set;} = new();
}
public class CopyInfo
{
    public int Id {get;set;}
    public string InventoryNumber {get;set;} = "";
    public string Status {get;set;} = "";
    public int? ReservedForUserId {get;set;}
    public DateTime? ReservedUntil {get;set;}
}
public class BorrowInfo
{
    public int Id {get;set;}
    public int CopyId {get;set;}
    public string InventoryNumber {get;set;} = "";
    public int BookId {get;set;}
    public string BookTitle {get;set;} = "";
    public DateTime BorrowedAt {get;set;}
    public DateTime DueDate {get;set;}
    public DateTime? ReturnedAt {get;set;}
}
public class ReturnResult
{
    public int BorrowId {get;set;}
    public DateTime ReturnedAt {get;set;}
    public string? NextReservedFor {get;set;}
}
public class HoldInfo
{
    public int Id {get;set;}
    public int BookId {get;set;}
    public string BookTitle {get;set;} = "";
    public int OrderNumber {get;set;}
    public DateTime CreatedAt {get;set;}
}
public class HoldCreateResult
{
    public int HoldId {get;set;}
    public int Position {get;set;}
    public string? Message {get;set;}
}
public class HistoryEntry
{
    public int Id {get;set;}
    public string ActionType {get;set;} = "";
    public DateTime Timestamp {get;set;}
    public string? Details {get;set;}
}
public class ErrorResponse
{
    public string? Error {get;set;}
}