using System.Threading.Tasks;

namespace ChatRoom.Services.Contracts
{
    public interface IMessageService
    {
        Task<RoomResult> CreateMessageAsync(int roomId, string ownerId, string content);
    }
}
