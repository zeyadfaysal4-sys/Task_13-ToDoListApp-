using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task_13_ToDoListApp_.Data;
using Task_13_ToDoListApp_.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Task_13_ToDoListApp_.Areas.Dolist.Controllers
{
    [Area("Dolist")]
    public class HomeController : Controller
    {
        ApplicationDbContext _context = new ApplicationDbContext();
        public IActionResult Index()
        {
            var data = _context.ToDoItems.AsQueryable();
            return View(data);
        }
        [HttpGet]
        public IActionResult Create(int id)
        {
            var data = _context.ToDoItems.FirstOrDefault(x => x.Id == id);
            
            return View(data);
        }
        [HttpPost]
        public IActionResult Create(Todoitem model,IFormFile file)
        {
            var data = _context.ToDoItems.FirstOrDefault(x => x.Id == model.Id);
            if(file!=null&&file.Length>0)
            {
                var filename = Guid.NewGuid().ToString() + "-" +file.FileName;
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Images", filename);
                using (var stream = System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }

                model.FilePath = filename;
            }
            _context.ToDoItems.Add(model);
            _context.SaveChanges();
            TempData["Success"] = "Saved Successfully";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var data = _context.ToDoItems.FirstOrDefault(x => x.Id == id);

            return View(data);
        }
        [HttpPost]
        public IActionResult Edit(Todoitem model, IFormFile file)
        {
            var data = _context.ToDoItems.FirstOrDefault(x => x.Id == model.Id);

            if (data == null)
                return NotFound();

            if (file != null && file.Length > 0)
            {
                var filename = Guid.NewGuid().ToString() + "-" + file.FileName;
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Images", filename);

                using (var stream = System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }
                data.FilePath = filename;

                var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Images", data.FilePath);

                if(System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            data.Title = model.Title;
            data.Description = model.Description;
            data.DeadLine = model.DeadLine;

            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var data = _context.ToDoItems.FirstOrDefault(x => x.Id == id);
            var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Images", data.FilePath);

            if (System.IO.File.Exists(oldPath))
            {
                System.IO.File.Delete(oldPath);
            }
            _context.ToDoItems.Remove(data);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Search(string title, string description, DateTime? deadline)
        {
            var data = _context.ToDoItems.AsQueryable();

            if (!string.IsNullOrEmpty(title))
                data = data.Where(x => x.Title.Contains(title));

            if (!string.IsNullOrEmpty(description))
                data = data.Where(x => x.Description.Contains(description));

            if (deadline.HasValue)
                data = data.Where(x => x.DeadLine.Date == deadline.Value.Date);

            return View("Index", data.ToList());
        }
    
    }
}
