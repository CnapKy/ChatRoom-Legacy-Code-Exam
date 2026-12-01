using System.Threading.Tasks;
using ChatRoom.Services.Models.ChatRoom;

namespace ChatRoom.Services.Contracts
{
    public interface IUserService
    {
        Task<(RoomResult Result, UserFormModel? Form)> GetUsersToAddAsync(int roomId, string ownerId);
        Task<(RoomResult Result, UserFormModel? Form)> GetUsersToRemoveAsync(int roomId, string ownerId);
        Task<RoomResult> AddUserToRoomAsync(int roomId, string ownerId, string userId);
        Task<RoomResult> RemoveUserFromRoomAsync(int roomId, string ownerId, string userId);
    }
}
