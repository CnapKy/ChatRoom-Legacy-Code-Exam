using System.Linq;
using System.Threading.Tasks;
using ChatRoom.Services.Contracts;
using ChatRoom.WebApp.Claims;
using ChatRoom.WebApp.Models.Message;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.WebApp.Controllers
{
    [Authorize]
    [AutoValidateAntiforgeryToken]
    public class MessagesController : Controller
    {
        private readonly IMessageService messageService;

        public MessagesController(IMessageService messageService)
        {
            this.messageService = messageService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(int chatRoomId, MessageFormModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = ModelState.Values.SelectMany(entry => entry.Errors).First().ErrorMessage;
                return RedirectToRoom(chatRoomId);
            }

            var result = await messageService.CreateMessageAsync(chatRoomId, User.Id(), model.NewMessage);
            return result switch
            {
                RoomResult.Success => RedirectToRoom(chatRoomId),
                RoomResult.RoomNotFound => NotFound(),
                RoomResult.Unauthorized => Unauthorized(),
                _ => throw new System.ArgumentOutOfRangeException(nameof(result), result, null)
            };
        }

        private IActionResult RedirectToRoom(int id)
            => RedirectToAction(nameof(ChatRoomController.Details), "ChatRoom", new { id });
    }
}
