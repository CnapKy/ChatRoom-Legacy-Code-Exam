using System.Linq;
using System.Threading.Tasks;
using ChatRoom.Data;
using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class HomeServiceTests : UnitTestsBase
    {
        private IHomeService homeService = null!;

        [SetUp]
        public void SetUp()
        {
            homeService = new HomeService(dbContext);
        }

        [Test]
        public async Task Test_GetUserRooms_ReturnsCorrectChatRooms()
        {
            dbContext.ChatRoomsUsers.Add(new ChatRoomUser
            {
                ChatRoomId = testDb.UniChatRoom.Id,
                ChatUserId = testDb.UserMaria.Id
            });
            await dbContext.SaveChangesAsync();

            var home = await homeService.GetUserRoomsAsync(testDb.UserMaria.Id);

            Assert.That(home.ChatRooms.Select(room => (room.Id, room.Name, room.Owner)),
                Is.EqualTo(new[] { (testDb.UniChatRoom.Id, testDb.UniChatRoom.Name, testDb.GuestUserTwo.UserName) }));
        }

        [Test]
        public async Task Test_GetUserRooms_ReturnsEmptyListForUserWithoutMemberships()
        {
            var home = await homeService.GetUserRoomsAsync(testDb.UserMaria.Id);

            Assert.That(home.ChatRooms, Is.Empty);
        }
    }
}
