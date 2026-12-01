using System.Linq;
using System.Threading.Tasks;
using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class UserServiceTests : UnitTestsBase
    {
        private IUserService userService = null!;

        [SetUp]
        public void SetUp()
        {
            userService = new UserService(dbContext, new ChatService(dbContext));
        }

        [Test]
        public async Task Test_GetUsersToAdd_ReturnsCorrectUsers()
        {
            var (result, form) = await userService.GetUsersToAddAsync(testDb.LondonChatRoom.Id, testDb.GuestUser.Id);

            Assert.That(result, Is.EqualTo(RoomResult.Success));
            Assert.That(form, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(form!.Id, Is.EqualTo(testDb.LondonChatRoom.Id));
                Assert.That(form.RoomName, Is.EqualTo(testDb.LondonChatRoom.Name));
                Assert.That(form.Users.Select(user => (user.Id, user.UserName)),
                    Is.EqualTo(new[] { (testDb.UserMaria.Id, testDb.UserMaria.UserName) }));
            });
        }

        [Test]
        public async Task Test_AddUserToRoom_AddsCorrectly()
        {
            var result = await userService.AddUserToRoomAsync(testDb.LondonChatRoom.Id, testDb.GuestUser.Id, testDb.UserMaria.Id);

            await using var saved = testDb.CreateDbContext();
            var mariaRooms = await saved.ChatRoomsUsers
                .Where(member => member.ChatUserId == testDb.UserMaria.Id)
                .Select(member => member.ChatRoomId)
                .ToListAsync();
            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(RoomResult.Success));
                Assert.That(mariaRooms, Is.EqualTo(new[] { testDb.LondonChatRoom.Id }));
            });
        }

        [Test]
        public async Task Test_GetUsersToRemove_ReturnsCorrectUsers()
        {
            var (result, form) = await userService.GetUsersToRemoveAsync(testDb.LondonChatRoom.Id, testDb.GuestUser.Id);

            Assert.That(result, Is.EqualTo(RoomResult.Success));
            Assert.That(form, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(form!.Id, Is.EqualTo(testDb.LondonChatRoom.Id));
                Assert.That(form.RoomName, Is.EqualTo(testDb.LondonChatRoom.Name));
                Assert.That(form.Users.Select(user => (user.Id, user.UserName)),
                    Is.EqualTo(new[] { (testDb.GuestUserTwo.Id, testDb.GuestUserTwo.UserName) }));
            });
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_RemovesCorrectly()
        {
            var result = await userService.RemoveUserFromRoomAsync(testDb.LondonChatRoom.Id, testDb.GuestUser.Id, testDb.GuestUserTwo.Id);

            await using var saved = testDb.CreateDbContext();
            var remainingRooms = await saved.ChatRoomsUsers
                .Where(member => member.ChatUserId == testDb.GuestUserTwo.Id)
                .Select(member => member.ChatRoomId)
                .ToListAsync();
            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(RoomResult.Success));
                Assert.That(remainingRooms, Is.EqualTo(new[] { testDb.UniChatRoom.Id }));
            });
        }

        [Test]
        public async Task Test_AddUserToRoom_RejectsDuplicateMembership()
        {
            var roomId = testDb.LondonChatRoom.Id;
            var result = await userService.AddUserToRoomAsync(roomId, testDb.GuestUser.Id, testDb.GuestUserTwo.Id);

            await using var saved = testDb.CreateDbContext();
            var count = await saved.ChatRoomsUsers.CountAsync(member =>
                member.ChatRoomId == roomId && member.ChatUserId == testDb.GuestUserTwo.Id);
            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(RoomResult.AlreadyMember));
                Assert.That(count, Is.EqualTo(1));
            });
        }

        [Test]
        public async Task Test_ManageMembership_RejectsMissingRoom()
        {
            const int missingRoom = 999;
            var ownerId = testDb.GuestUser.Id;
            var userId = testDb.GuestUserTwo.Id;
            var toAdd = await userService.GetUsersToAddAsync(missingRoom, ownerId);
            var toRemove = await userService.GetUsersToRemoveAsync(missingRoom, ownerId);
            var added = await userService.AddUserToRoomAsync(missingRoom, ownerId, userId);
            var removed = await userService.RemoveUserFromRoomAsync(missingRoom, ownerId, userId);
            var exists = await dbContext.ChatRoomsUsers.AnyAsync(member => member.ChatRoomId == missingRoom);

            Assert.Multiple(() =>
            {
                Assert.That(toAdd.Result, Is.EqualTo(RoomResult.RoomNotFound));
                Assert.That(toAdd.Form, Is.Null);
                Assert.That(toRemove.Result, Is.EqualTo(RoomResult.RoomNotFound));
                Assert.That(toRemove.Form, Is.Null);
                Assert.That(added, Is.EqualTo(RoomResult.RoomNotFound));
                Assert.That(removed, Is.EqualTo(RoomResult.RoomNotFound));
                Assert.That(exists, Is.False);
            });
        }

        [Test]
        public async Task Test_ManageMembership_RejectsMissingUser()
        {
            var roomId = testDb.LondonChatRoom.Id;
            var ownerId = testDb.GuestUser.Id;
            var added = await userService.AddUserToRoomAsync(roomId, ownerId, "missing");
            var removed = await userService.RemoveUserFromRoomAsync(roomId, ownerId, "missing");
            var memberCount = await dbContext.ChatRoomsUsers.CountAsync(member => member.ChatRoomId == roomId);

            Assert.Multiple(() =>
            {
                Assert.That(added, Is.EqualTo(RoomResult.UserNotFound));
                Assert.That(removed, Is.EqualTo(RoomResult.UserNotFound));
                Assert.That(memberCount, Is.EqualTo(2));
            });
        }

        [Test]
        public async Task Test_ManageMembership_RejectsNonOwnerForBothListsAndChanges()
        {
            var roomId = testDb.LondonChatRoom.Id;
            var nonOwnerId = testDb.GuestUserTwo.Id;
            var toAdd = await userService.GetUsersToAddAsync(roomId, nonOwnerId);
            var toRemove = await userService.GetUsersToRemoveAsync(roomId, nonOwnerId);
            var added = await userService.AddUserToRoomAsync(roomId, nonOwnerId, testDb.UserMaria.Id);
            var removed = await userService.RemoveUserFromRoomAsync(roomId, nonOwnerId, testDb.GuestUser.Id);
            var memberIds = await dbContext.ChatRoomsUsers.Where(member => member.ChatRoomId == roomId)
                .Select(member => member.ChatUserId).ToListAsync();

            Assert.Multiple(() =>
            {
                Assert.That(toAdd.Result, Is.EqualTo(RoomResult.Unauthorized));
                Assert.That(toAdd.Form, Is.Null);
                Assert.That(toRemove.Result, Is.EqualTo(RoomResult.Unauthorized));
                Assert.That(toRemove.Form, Is.Null);
                Assert.That(added, Is.EqualTo(RoomResult.Unauthorized));
                Assert.That(removed, Is.EqualTo(RoomResult.Unauthorized));
                Assert.That(memberIds, Is.EquivalentTo(new[] { testDb.GuestUser.Id, nonOwnerId }));
            });
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_RejectsOwnerAndNonMember()
        {
            var roomId = testDb.LondonChatRoom.Id;
            var ownerId = testDb.GuestUser.Id;
            var owner = await userService.RemoveUserFromRoomAsync(roomId, ownerId, ownerId);
            var nonMember = await userService.RemoveUserFromRoomAsync(roomId, ownerId, testDb.UserMaria.Id);
            var ownerIsMember = await dbContext.ChatRoomsUsers.AnyAsync(member =>
                member.ChatRoomId == roomId && member.ChatUserId == ownerId);

            Assert.Multiple(() =>
            {
                Assert.That(owner, Is.EqualTo(RoomResult.CannotRemoveOwner));
                Assert.That(nonMember, Is.EqualTo(RoomResult.NotMember));
                Assert.That(ownerIsMember, Is.True);
            });
        }
    }
}
