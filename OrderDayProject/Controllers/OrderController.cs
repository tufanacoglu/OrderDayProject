using Microsoft.AspNetCore.Mvc;

namespace OrderDayProject.Controllers
{
    public class OrderController : Controller
    {
        public IActionResult OrderDashboard()
        {
            return View();
        }
        public IActionResult OrderList()
        {
            return View();
        }   
    }
}
