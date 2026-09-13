namespace LibraryServer.Models;
public enum UserRole
{
    Reader,
    Admin
}
public enum CopyStatus
{
    Available,
    Borrowed,
    Reserved,
    Damaged
}
public enum ActionType
{
    Borrow,
    Return,
    HoldAdd,
    HoldRemove,
    BookAdd,
    BookUpdate,
    BookDelete,
    CopyAdd,
    CopyStatusChange
}