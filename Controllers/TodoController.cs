using Microsoft.AspNetCore.Mvc;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Controllers
{
    public class TodoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TodoController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var todos = _context.TodoItems.ToList();
            return View(todos);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(TodoItem item)
        {
            if (ModelState.IsValid)
            {
                _context.TodoItems.Add(item);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(item);
        }

        public IActionResult Delete(int id)
        {
            var todo = _context.TodoItems.Find(id);

            if (todo != null)
            {
                _context.TodoItems.Remove(todo);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Complete(int id)
        {
            var todo = _context.TodoItems.Find(id);

            if (todo != null)
            {
                todo.IsCompleted = true;

                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var todo = _context.TodoItems.Find(id);

            if (todo == null)
            {
                return NotFound();
            }

            return View(todo);
        }

        [HttpPost]
        public IActionResult Edit(TodoItem item)
        {
            if (ModelState.IsValid)
            {
                _context.TodoItems.Update(item);

                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(item);
        }
    }
}