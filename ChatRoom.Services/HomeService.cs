using System.Linq;
using System.Threading.Tasks;
using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.Home;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class HomeService : IHomeService
    {
        private readonly ApplicationDbContext dbContext;

        public HomeService(ApplicationDbContext context)
        {
            dbContext = context;
        }

        public async Task<HomeViewModel> GetUserRoomsAsync(string userId)
        {
            return new HomeViewModel
            {
                ChatRooms = await dbContext.ChatRooms
                    .Where(room => room.Members.Any(member => member.ChatUserId == userId))
                    .OrderBy(room => room.Id)
                    .Select(room => new ChatRoomModel
                    {
                        Id = room.Id,
                        Name = room.Name,
                        Owner = room.Owner.UserName ?? string.Empty
                    })
                    .ToListAsync()
            };
        }
    }
}
