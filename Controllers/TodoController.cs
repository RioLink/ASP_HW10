using ASP_HW10.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP_HW10.Controllers
{
    public class TodoController : Controller
    {
        private static List<TodoItem> _todos = new()
        {
            new TodoItem { Id = 1, Title = "Вивчити ASP.NET Core", IsCompleted = false }
        };

        public IActionResult Index() => View(_todos);

        [HttpPost]
        public IActionResult Add(string title)
        {
            if (!string.IsNullOrEmpty(title))
            {
                _todos.Add(new TodoItem { Id = _todos.Count + 1, Title = title, IsCompleted = false });
            }
            return RedirectToAction("Index");
        }

        public IActionResult ToggleComplete(int id)
        {
            var item = _todos.FirstOrDefault(t => t.Id == id);
            if (item != null) item.IsCompleted = !item.IsCompleted;
            return RedirectToAction("Index");
        }
    }
}
