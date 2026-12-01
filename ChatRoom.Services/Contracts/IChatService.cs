using System.Threading.Tasks;
using ChatRoom.Services.Models.ChatRoom;

namespace ChatRoom.Services.Contracts
{
    public interface IChatService
    {
        Task<(RoomResult Result, ChatRoomViewModel? Room)> GetChatDetailsAsync(int roomId, string userId);
        Task<(RoomResult Result, ChatRoomModel? Room)> GetOwnedRoomAsync(int roomId, string ownerId);
        Task<int> CreateChatRoomAsync(string name, string ownerId);
        Task<RoomResult> EditChatRoomAsync(int roomId, string ownerId, string name);
        Task<RoomResult> DeleteChatRoomAsync(int roomId, string ownerId);
    }
}
