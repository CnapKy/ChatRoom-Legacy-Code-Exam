using System.Linq;
using System.Threading.Tasks;
using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class MessageServiceTests : UnitTestsBase
    {
        private IMessageService messageService = null!;

        [SetUp]
        public void SetUp()
        {
            messageService = new MessageService(dbContext);
        }

        [Test]
        public async Task Test_SaveComment_AddsCorrectly()
        {
            var roomId = testDb.LondonChatRoom.Id;
            var authorId = testDb.GuestUserTwo.Id;
            var result = await messageService.CreateMessageAsync(roomId, authorId, "See you in London!");

            await using var saved = testDb.CreateDbContext();
            var message = await saved.Messages.SingleAsync(message => message.Content == "See you in London!");
            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(RoomResult.Success));
                Assert.That(message.ChatRoomId, Is.EqualTo(roomId));
                Assert.That(message.OwnerId, Is.EqualTo(authorId));
            });
        }

        [Test]
        public async Task Test_CreateMessage_RejectsMissingRoomAndNonMember()
        {
            var missing = await messageService.CreateMessageAsync(999, testDb.GuestUser.Id, "Missing room");
            var forbidden = await messageService.CreateMessageAsync(testDb.LondonChatRoom.Id, testDb.UserMaria.Id, "Outside the room");

            await using var saved = testDb.CreateDbContext();
            var contents = await saved.Messages.Select(message => message.Content).ToListAsync();
            Assert.Multiple(() =>
            {
                Assert.That(missing, Is.EqualTo(RoomResult.RoomNotFound));
                Assert.That(forbidden, Is.EqualTo(RoomResult.Unauthorized));
                Assert.That(contents, Is.EqualTo(new[] { "Hello Guest Two" }));
            });
        }
    }
}
