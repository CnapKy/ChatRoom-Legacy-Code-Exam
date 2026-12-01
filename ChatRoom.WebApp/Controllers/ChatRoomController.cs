using System.Threading.Tasks;
using ChatRoom.Services.Contracts;
using ChatRoom.WebApp.Claims;
using ChatRoom.WebApp.Models.ChatRoom;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.WebApp.Controllers
{
    [Authorize]
    [AutoValidateAntiforgeryToken]
    public class ChatRoomController : Controller
    {
        private readonly IChatService chatService;
        private readonly IUserService userService;

        public ChatRoomController(IChatService chatService, IUserService userService)
        {
            this.chatService = chatService;
            this.userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var (result, room) = await chatService.GetChatDetailsAsync(id, User.Id());
            return result == RoomResult.Success ? View(room) : RoomError(result);
        }

        [HttpGet]
        public IActionResult Create() => View(new ChatRoomFormModel());

        [HttpPost]
        public async Task<IActionResult> Create(ChatRoomFormModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await chatService.CreateChatRoomAsync(model.Name, User.Id());
            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var (result, room) = await chatService.GetOwnedRoomAsync(id, User.Id());
            return result == RoomResult.Success ? View(room) : RoomError(result);
        }

        [HttpPost]
        [ActionName(nameof(Delete))]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await chatService.DeleteChatRoomAsync(id, User.Id());
            return result == RoomResult.Success
                ? RedirectToAction(nameof(HomeController.Index), "Home")
                : RoomError(result);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var (result, room) = await chatService.GetOwnedRoomAsync(id, User.Id());
            return result == RoomResult.Success
                ? View(new ChatRoomFormModel { Id = room.Id, Name = room.Name })
                : RoomError(result);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, ChatRoomFormModel model)
        {
            if (!ModelState.IsValid)
            {
                var (roomResult, _) = await chatService.GetOwnedRoomAsync(id, User.Id());
                if (roomResult != RoomResult.Success)
                {
                    return RoomError(roomResult);
                }

                model.Id = id;
                return View(model);
            }

            var result = await chatService.EditChatRoomAsync(id, User.Id(), model.Name);
            return result == RoomResult.Success
                ? RedirectToAction(nameof(HomeController.Index), "Home")
                : RoomError(result);
        }

        [HttpGet]
        public async Task<IActionResult> AddUser(int chatRoomId)
        {
            var (result, form) = await userService.GetUsersToAddAsync(chatRoomId, User.Id());
            return result == RoomResult.Success ? View(form) : RoomError(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddUser(int chatRoomId, [FromForm] string userId)
        {
            var result = await userService.AddUserToRoomAsync(chatRoomId, User.Id(), userId);
            return result == RoomResult.Success
                ? RedirectToAction(nameof(Details), new { id = chatRoomId })
                : RoomError(result);
        }

        [HttpGet]
        public async Task<IActionResult> RemoveUser(int chatRoomId)
        {
            var (result, form) = await userService.GetUsersToRemoveAsync(chatRoomId, User.Id());
            return result == RoomResult.Success ? View(form) : RoomError(result);
        }

        [HttpPost]
        public async Task<IActionResult> RemoveUser(int chatRoomId, [FromForm] string userId)
        {
            var result = await userService.RemoveUserFromRoomAsync(chatRoomId, User.Id(), userId);
            return result == RoomResult.Success
                ? RedirectToAction(nameof(Details), new { id = chatRoomId })
                : RoomError(result);
        }

        private IActionResult RoomError(RoomResult result) => result switch
        {
            RoomResult.RoomNotFound or RoomResult.UserNotFound => NotFound(),
            RoomResult.Unauthorized => Unauthorized(),
            RoomResult.AlreadyMember => Conflict("The selected user is already a room member."),
            RoomResult.NotMember => Conflict("The selected user is not a room member."),
            RoomResult.CannotRemoveOwner => BadRequest("The room owner cannot be removed."),
            _ => throw new System.ArgumentOutOfRangeException(nameof(result), result, null)
        };
    }
}
