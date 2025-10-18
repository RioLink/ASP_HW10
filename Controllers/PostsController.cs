using Microsoft.AspNetCore.Mvc;
using ASP_HW10.Models;

namespace ASP_HW10.Controllers
{
    public class PostsController : Controller
    {
        private static List<Post> _posts = new List<Post>
        {
            new Post { Id = 1, Title = "Перший пост", Content = "Це мій перший блоговий пост!", Author = "Олександр" }
        };

        public IActionResult Index()
        {
            return View(_posts);
        }

        public IActionResult Details(int id)
        {
            var post = _posts.FirstOrDefault(p => p.Id == id);
            if (post == null) return NotFound();
            return View(post);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Post post)
        {
            post.Id = _posts.Count + 1;
            _posts.Add(post);
            return RedirectToAction("Index");
        }
    }
}
