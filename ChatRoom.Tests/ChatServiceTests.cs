using System.Linq;
using System.Threading.Tasks;
using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class ChatServiceTests : UnitTestsBase
    {
        private IChatService chatService = null!;

        [SetUp]
        public void SetUp()
        {
            chatService = new ChatService(dbContext);
        }

        [Test]
        public async Task Test_GetChatDetails_ReturnsCorrectInfo()
        {
            var (result, room) = await chatService.GetChatDetailsAsync(testDb.LondonChatRoom.Id, testDb.GuestUserTwo.Id);

            Assert.That(result, Is.EqualTo(RoomResult.Success));
            Assert.That(room, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(room!.Id, Is.EqualTo(testDb.LondonChatRoom.Id));
                Assert.That(room.OwnerId, Is.EqualTo(testDb.GuestUser.Id));
                Assert.That(room.CurrentUser, Is.EqualTo(testDb.GuestUserTwo.UserName));
                Assert.That(room.Members, Is.EquivalentTo(new[] { testDb.GuestUser.UserName, testDb.GuestUserTwo.UserName }));
                Assert.That(room.Messages.Select(message => (message.Content, message.Owner)),
                    Is.EqualTo(new[] { ("Hello Guest Two", testDb.GuestUser.UserName) }));
            });
        }

        [Test]
        public async Task Test_GetChatDetails_RejectsMissingRoomAndNonMember()
        {
            var missing = await chatService.GetChatDetailsAsync(999, testDb.GuestUser.Id);
            var forbidden = await chatService.GetChatDetailsAsync(testDb.LondonChatRoom.Id, testDb.UserMaria.Id);

            Assert.Multiple(() =>
            {
                Assert.That(missing.Result, Is.EqualTo(RoomResult.RoomNotFound));
                Assert.That(missing.Room, Is.Null);
                Assert.That(forbidden.Result, Is.EqualTo(RoomResult.Unauthorized));
                Assert.That(forbidden.Room, Is.Null);
            });
        }

        [Test]
        public async Task Test_GetOwnedRoom_ReturnsCorrectInfoToOwner()
        {
            var (result, room) = await chatService.GetOwnedRoomAsync(testDb.LondonChatRoom.Id, testDb.GuestUser.Id);

            Assert.That(result, Is.EqualTo(RoomResult.Success));
            Assert.That(room, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(room!.Id, Is.EqualTo(testDb.LondonChatRoom.Id));
                Assert.That(room.Name, Is.EqualTo(testDb.LondonChatRoom.Name));
                Assert.That(room.Owner, Is.EqualTo(testDb.GuestUser.UserName));
            });
        }

        [Test]
        public async Task Test_SaveChatRoom_AddsCorrectly()
        {
            var roomId = await chatService.CreateChatRoomAsync("New chat room", testDb.UserMaria.Id);

            await using var saved = testDb.CreateDbContext();
            var room = await saved.ChatRooms.Include(room => room.Members).SingleAsync(room => room.Id == roomId);
            Assert.Multiple(() =>
            {
                Assert.That(room.Name, Is.EqualTo("New chat room"));
                Assert.That(room.OwnerId, Is.EqualTo(testDb.UserMaria.Id));
                Assert.That(room.Members.Select(member => member.ChatUserId), Is.EqualTo(new[] { testDb.UserMaria.Id }));
            });
        }

        [Test]
        public async Task Test_DeleteChatRoom_RemovesCorrectly()
        {
            var result = await chatService.DeleteChatRoomAsync(testDb.LondonChatRoom.Id, testDb.GuestUser.Id);

            await using var saved = testDb.CreateDbContext();
            var remainingRoomIds = await saved.ChatRooms.Select(room => room.Id).ToListAsync();
            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(RoomResult.Success));
                Assert.That(remainingRoomIds, Is.EqualTo(new[] { testDb.UniChatRoom.Id }));
            });
        }

        [Test]
        public async Task Test_EditChatRoom_ChangesCorrectly()
        {
            var result = await chatService.EditChatRoomAsync(testDb.LondonChatRoom.Id, testDb.GuestUser.Id, "London chat");

            await using var saved = testDb.CreateDbContext();
            var room = await saved.ChatRooms.SingleAsync(room => room.Id == testDb.LondonChatRoom.Id);
            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(RoomResult.Success));
                Assert.That(room.Name, Is.EqualTo("London chat"));
                Assert.That(room.OwnerId, Is.EqualTo(testDb.GuestUser.Id));
            });
        }

        [Test]
        public async Task Test_EditAndDelete_RejectNonOwnerWithoutChangingRoom()
        {
            var id = testDb.LondonChatRoom.Id;
            var userId = testDb.GuestUserTwo.Id;
            var details = await chatService.GetOwnedRoomAsync(id, userId);
            var edit = await chatService.EditChatRoomAsync(id, userId, "A different name");
            var delete = await chatService.DeleteChatRoomAsync(id, userId);

            await using var saved = testDb.CreateDbContext();
            var name = await saved.ChatRooms.Where(room => room.Id == id).Select(room => room.Name).SingleAsync();
            Assert.Multiple(() =>
            {
                Assert.That(details.Result, Is.EqualTo(RoomResult.Unauthorized));
                Assert.That(details.Room, Is.Null);
                Assert.That(edit, Is.EqualTo(RoomResult.Unauthorized));
                Assert.That(delete, Is.EqualTo(RoomResult.Unauthorized));
                Assert.That(name, Is.EqualTo(testDb.LondonChatRoom.Name));
            });
        }
    }
}
