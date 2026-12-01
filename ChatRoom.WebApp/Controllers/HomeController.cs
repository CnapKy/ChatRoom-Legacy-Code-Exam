using System.Threading.Tasks;
using ChatRoom.Services.Contracts;
using ChatRoom.WebApp.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.WebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHomeService homeService;

        public HomeController(IHomeService homeService)
        {
            this.homeService = homeService;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return View();
            }

            return View(await homeService.GetUserRoomsAsync(User.Id()));
        }

        [Route("Home/Error{statusCode:int}")]
        public IActionResult Error([FromRoute] int statusCode)
        {
            if (statusCode is < 400 or > 599)
            {
                return NotFound();
            }

            Response.StatusCode = statusCode;
            return statusCode switch
            {
                StatusCodes.Status401Unauthorized => View("Error401"),
                StatusCodes.Status404NotFound => View("Error404"),
                _ => new EmptyResult()
            };
        }
    }
}
