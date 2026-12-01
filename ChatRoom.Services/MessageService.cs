using System.Linq;
using System.Threading.Tasks;
using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class MessageService : IMessageService
    {
        private readonly ApplicationDbContext dbContext;

        public MessageService(ApplicationDbContext context)
        {
            dbContext = context;
        }

        public async Task<RoomResult> CreateMessageAsync(int roomId, string ownerId, string content)
        {
            var isMember = await dbContext.ChatRooms
                .Where(room => room.Id == roomId)
                .Select(room => (bool?)room.Members.Any(member => member.ChatUserId == ownerId))
                .SingleOrDefaultAsync();

            if (isMember == null)
            {
                return RoomResult.RoomNotFound;
            }

            if (!isMember.Value)
            {
                return RoomResult.Unauthorized;
            }

            dbContext.Messages.Add(new Message
            {
                Content = content,
                ChatRoomId = roomId,
                OwnerId = ownerId
            });
            await dbContext.SaveChangesAsync();
            return RoomResult.Success;
        }
    }
}
