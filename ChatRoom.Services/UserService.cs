using System.Linq;
using System.Threading.Tasks;
using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext dbContext;
        private readonly IChatService chatService;

        public UserService(ApplicationDbContext context, IChatService chatService)
        {
            dbContext = context;
            this.chatService = chatService;
        }

        public Task<(RoomResult Result, UserFormModel? Form)> GetUsersToAddAsync(int roomId, string ownerId)
            => GetCandidatesAsync(roomId, ownerId, members: false);

        public Task<(RoomResult Result, UserFormModel? Form)> GetUsersToRemoveAsync(int roomId, string ownerId)
            => GetCandidatesAsync(roomId, ownerId, members: true);

        public async Task<RoomResult> AddUserToRoomAsync(int roomId, string ownerId, string userId)
        {
            var (result, _) = await chatService.GetOwnedRoomAsync(roomId, ownerId);
            if (result != RoomResult.Success)
            {
                return result;
            }

            var selectedUserId = await dbContext.Users
                .Where(user => user.Id == userId)
                .Select(user => user.Id)
                .SingleOrDefaultAsync();
            if (selectedUserId == null)
            {
                return RoomResult.UserNotFound;
            }

            var memberships = dbContext.ChatRoomsUsers
                .Where(member => member.ChatRoomId == roomId && member.ChatUserId == selectedUserId);

            if (await memberships.AnyAsync())
            {
                return RoomResult.AlreadyMember;
            }

            var membership = new ChatRoomUser { ChatRoomId = roomId, ChatUserId = selectedUserId };
            dbContext.ChatRoomsUsers.Add(membership);

            try
            {
                await dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                dbContext.Entry(membership).State = EntityState.Detached;
                if (await memberships.AnyAsync())
                {
                    return RoomResult.AlreadyMember;
                }

                if (!await dbContext.ChatRooms.AnyAsync(room => room.Id == roomId))
                {
                    return RoomResult.RoomNotFound;
                }

                if (!await dbContext.Users.AnyAsync(user => user.Id == selectedUserId))
                {
                    return RoomResult.UserNotFound;
                }

                throw;
            }

            return RoomResult.Success;
        }

        public async Task<RoomResult> RemoveUserFromRoomAsync(int roomId, string ownerId, string userId)
        {
            var (result, _) = await chatService.GetOwnedRoomAsync(roomId, ownerId);
            if (result != RoomResult.Success)
            {
                return result;
            }

            var selectedUserId = await dbContext.Users
                .Where(user => user.Id == userId)
                .Select(user => user.Id)
                .SingleOrDefaultAsync();
            if (selectedUserId == null)
            {
                return RoomResult.UserNotFound;
            }

            if (selectedUserId == ownerId)
            {
                return RoomResult.CannotRemoveOwner;
            }

            var membership = await dbContext.ChatRoomsUsers.FindAsync(roomId, selectedUserId);
            if (membership == null)
            {
                return RoomResult.NotMember;
            }

            dbContext.ChatRoomsUsers.Remove(membership);
            try
            {
                await dbContext.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                dbContext.Entry(membership).State = EntityState.Detached;
                return RoomResult.NotMember;
            }

            return RoomResult.Success;
        }

        private async Task<(RoomResult Result, UserFormModel? Form)> GetCandidatesAsync(
            int roomId, string ownerId, bool members)
        {
            var (result, room) = await chatService.GetOwnedRoomAsync(roomId, ownerId);
            if (room == null)
            {
                return (result, null);
            }

            var candidates = dbContext.Users.Where(user => user.IsMemberOf.Any(member => member.ChatRoomId == roomId) == members);
            if (members)
            {
                candidates = candidates.Where(user => user.Id != ownerId);
            }

            var users = await candidates
                .OrderBy(user => user.UserName)
                .Select(user => new MemberCandidate { Id = user.Id, UserName = user.UserName ?? string.Empty })
                .ToListAsync();

            return (RoomResult.Success, new UserFormModel { Id = room.Id, RoomName = room.Name, Users = users });
        }
    }
}
