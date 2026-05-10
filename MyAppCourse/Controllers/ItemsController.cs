using Microsoft.AspNetCore.Mvc;
using MyAppCourse.Models;

namespace MyAppCourse.Controllers
{
    public class ItemsController : Controller
    {
        public IActionResult Overview()
        {
            var item = new ItemViewModel() { Name = "Pizza"};
            return View(item);
        }
        public IActionResult Edit(int id)
        {
            return Content($"id={id}");
        }
    }
}
