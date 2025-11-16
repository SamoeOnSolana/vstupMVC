using App1.Models;
using Microsoft.AspNetCore.Mvc;

namespace App1.Controllers;

public class TodoController : Controller
{
    private static readonly List<TodoItem> items = new()
    {
        new TodoItem { Id = 1, Title = "вивчити mvc", IsCompleted = false },
        new TodoItem { Id = 2, Title = "зробити дз", IsCompleted = true }
    };

    public IActionResult Index()
    {
        return View(items);
    }

    [HttpPost]
    public IActionResult Add(string title)
    {
        if (string.IsNullOrWhiteSpace(title)) return RedirectToAction("Index");
        var id = items.Count == 0 ? 1 : items.Max(x => x.Id) + 1;
        items.Add(new TodoItem { Id = id, Title = title.Trim(), IsCompleted = false });
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult ToggleComplete(int id)
    {
        var item = items.FirstOrDefault(x => x.Id == id);
        if (item != null) item.IsCompleted = !item.IsCompleted;
        return RedirectToAction("Index");
    }
}

