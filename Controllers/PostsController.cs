using App1.Models;
using Microsoft.AspNetCore.Mvc;

namespace App1.Controllers;

public class PostsController : Controller
{
    private static readonly List<Post> posts = new()
    {
        new Post { Title = "перший пост", Content = "це мій контент", Author = "anna" },
        new Post { Title = "другий пост", Content = "тут трошки тексту", Author = "ivan" }
    };

    public IActionResult Index()
    {
        return View(posts);
    }

    public IActionResult Details(int id)
    {
        if (id < 0 || id >= posts.Count) return NotFound();
        return View(posts[id]);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Post model)
    {
        if (!ModelState.IsValid) return View(model);
        posts.Add(model);
        return RedirectToAction("Index");
    }
}

