using Microsoft.AspNetCore.Mvc;

namespace MVC_1._2.Controllers
{
    public class MemberController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult GetMemberById(int id)
        {
            // Logic to retrieve member by ID
            return View();
        }
    }
}
