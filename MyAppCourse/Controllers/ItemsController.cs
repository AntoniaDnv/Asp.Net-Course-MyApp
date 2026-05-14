using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAppCourse.Data;
using MyAppCourse.Data.Entities;
using MyAppCourse.Models;

namespace MyAppCourse.Controllers
{
    public class ItemsController : Controller
    {
        private readonly MyAppContext _context;
        public ItemsController(MyAppContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _context.Items
                .Select(item => new ItemViewModel
                {
                   Id = item.Id,
                   Name = item.Name,
                   Price = item.Price

                })
                .ToListAsync();
            return View(items);
        }

        public  IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create([Bind("Id, Name, Price")] ItemViewModel item)
        {
            if (ModelState.IsValid) 
            {
                var entities = new Item
                {
                    Name = item.Name,
                    Price = item.Price
                };
                _context.Items.Add(entities);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(item);
        }
    }
}
