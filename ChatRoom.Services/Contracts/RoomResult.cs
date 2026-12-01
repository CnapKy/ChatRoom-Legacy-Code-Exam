namespace ChatRoom.Services.Contracts
{
    public enum RoomResult
    {
        Success,
        RoomNotFound,
        Unauthorized,
        UserNotFound,
        AlreadyMember,
        NotMember,
        CannotRemoveOwner
    }
}
