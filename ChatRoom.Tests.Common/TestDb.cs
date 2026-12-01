using System;
using System.Threading.Tasks;
using ChatRoom.Data;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Tests.Common
{
    public class TestDb
    {
        private readonly DbContextOptions<ApplicationDbContext> options =
            new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase($"ChatRoom-TestDb-{Guid.NewGuid():N}")
                .Options;

        private TestDb()
        {
            GuestUser = new ChatUser { UserName = "guest", Email = "guest@mail.com" };
            GuestUserTwo = new ChatUser { UserName = "guest2", Email = "guest2@mail.com" };
            UserMaria = new ChatUser { UserName = "maria", Email = "maria@mail.com" };
            LondonChatRoom = new Data.ChatRoom { Id = 1, Name = "Our Journey to London", OwnerId = GuestUser.Id };
            UniChatRoom = new Data.ChatRoom { Id = 2, Name = "Informatics University Group", OwnerId = GuestUserTwo.Id };
        }

        public ChatUser GuestUser { get; }
        public ChatUser GuestUserTwo { get; }
        public ChatUser UserMaria { get; }
        public Data.ChatRoom LondonChatRoom { get; }
        public Data.ChatRoom UniChatRoom { get; }

        public static async Task<TestDb> CreateAsync()
        {
            var database = new TestDb();
            await database.SeedDatabaseAsync();
            return database;
        }

        public ApplicationDbContext CreateDbContext() => new ApplicationDbContext(options, seedDb: false);

        private async Task SeedDatabaseAsync()
        {
            await using var dbContext = CreateDbContext();

            dbContext.Users.AddRange(GuestUser, GuestUserTwo, UserMaria);
            dbContext.ChatRooms.AddRange(LondonChatRoom, UniChatRoom);
            dbContext.ChatRoomsUsers.AddRange(
                new ChatRoomUser { ChatRoomId = LondonChatRoom.Id, ChatUserId = GuestUser.Id },
                new ChatRoomUser { ChatRoomId = LondonChatRoom.Id, ChatUserId = GuestUserTwo.Id },
                new ChatRoomUser { ChatRoomId = UniChatRoom.Id, ChatUserId = GuestUser.Id },
                new ChatRoomUser { ChatRoomId = UniChatRoom.Id, ChatUserId = GuestUserTwo.Id });
            dbContext.Messages.Add(new Message
            {
                Content = "Hello Guest Two",
                OwnerId = GuestUser.Id,
                ChatRoomId = LondonChatRoom.Id
            });

            await dbContext.SaveChangesAsync();
        }
    }
}
