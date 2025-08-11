using MeetingApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace MeetingApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            int saat = DateTime.Now.Hour;
            if (saat > 12)
            {
                ViewBag.Mesaj = "İyi günler";
            }
            else
            {
                ViewBag.Mesaj = "Günaydın";
            }
            int UserCount = Repository.Users.Where(info => info.WillAttend == true).Count();
            var meetingInfo = new MeetingInfo()
            {
                Id = 1,
                Location = "Malatya, ABC Kongresi",
                Date = new DateTime(2024, 01, 20, 20, 0, 0),
                NumberOfPeople = UserCount
            };
            return View(meetingInfo);
        }
    }
}