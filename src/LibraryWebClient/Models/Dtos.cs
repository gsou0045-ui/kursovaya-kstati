namespace LibraryWebClient.Models;
public class BookListItem
{
    public int Id {get;set;}
    public string Title {get;set;} = "";
    public string Author {get;set;} = "";
    public int TotalCopies {get;set;}
    public int AvailableCopies {get;set;}
}