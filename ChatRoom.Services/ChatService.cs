using System.Linq;
using System.Threading.Tasks;
using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.Message;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class ChatService : IChatService
    {
        private readonly ApplicationDbContext dbContext;

        public ChatService(ApplicationDbContext context)
        {
            dbContext = context;
        }

        public async Task<(RoomResult Result, ChatRoomViewModel? Room)> GetChatDetailsAsync(int roomId, string userId)
        {
            var room = await dbContext.ChatRooms
                .AsSplitQuery()
                .Where(room => room.Id == roomId && room.Members.Any(member => member.ChatUserId == userId))
                .Select(room => new ChatRoomViewModel
                {
                    Id = room.Id,
                    CurrentUser = room.Members
                        .Where(member => member.ChatUserId == userId)
                        .Select(member => member.ChatUser.UserName)
                        .FirstOrDefault() ?? string.Empty,
                    OwnerId = room.OwnerId,
                    Messages = room.Messages
                        .OrderBy(message => message.Id)
                        .Select(message => new MessageViewModel
                        {
                            Content = message.Content,
                            Owner = message.Owner.UserName ?? string.Empty
                        })
                        .ToList(),
                    Members = room.Members
                        .OrderBy(member => member.ChatUser.UserName)
                        .Select(member => member.ChatUser.UserName ?? string.Empty)
                        .ToList()
                })
                .SingleOrDefaultAsync();

            if (room != null)
            {
                return (RoomResult.Success, room);
            }

            var exists = await dbContext.ChatRooms.AnyAsync(room => room.Id == roomId);
            return (exists ? RoomResult.Unauthorized : RoomResult.RoomNotFound, null);
        }

        public async Task<(RoomResult Result, ChatRoomModel? Room)> GetOwnedRoomAsync(int roomId, string ownerId)
        {
            var room = await dbContext.ChatRooms
                .Where(room => room.Id == roomId)
                .Select(room => new
                {
                    room.OwnerId,
                    Room = new ChatRoomModel
                    {
                        Id = room.Id,
                        Name = room.Name,
                        Owner = room.Owner.UserName ?? string.Empty
                    }
                })
                .SingleOrDefaultAsync();

            if (room == null)
            {
                return (RoomResult.RoomNotFound, null);
            }

            return room.OwnerId == ownerId
                ? (RoomResult.Success, room.Room)
                : (RoomResult.Unauthorized, null);
        }

        public async Task<int> CreateChatRoomAsync(string name, string ownerId)
        {
            var room = new Data.ChatRoom
            {
                Name = name,
                OwnerId = ownerId,
                Members = { new ChatRoomUser { ChatUserId = ownerId } }
            };

            dbContext.ChatRooms.Add(room);
            await dbContext.SaveChangesAsync();
            return room.Id;
        }

        public async Task<RoomResult> EditChatRoomAsync(int roomId, string ownerId, string name)
        {
            var (result, room) = await GetOwnedEntityAsync(roomId, ownerId);
            if (room == null)
            {
                return result;
            }

            room.Name = name;
            await dbContext.SaveChangesAsync();
            return RoomResult.Success;
        }

        public async Task<RoomResult> DeleteChatRoomAsync(int roomId, string ownerId)
        {
            var (result, room) = await GetOwnedEntityAsync(roomId, ownerId);
            if (room == null)
            {
                return result;
            }

            dbContext.ChatRooms.Remove(room);
            await dbContext.SaveChangesAsync();
            return RoomResult.Success;
        }

        private async Task<(RoomResult Result, Data.ChatRoom? Room)> GetOwnedEntityAsync(int roomId, string ownerId)
        {
            var room = await dbContext.ChatRooms.FindAsync(roomId);
            if (room == null)
            {
                return (RoomResult.RoomNotFound, null);
            }

            return room.OwnerId == ownerId
                ? (RoomResult.Success, room)
                : (RoomResult.Unauthorized, null);
        }
    }
}
