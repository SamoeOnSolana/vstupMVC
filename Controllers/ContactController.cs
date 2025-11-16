using App1.Models;
using Microsoft.AspNetCore.Mvc;

namespace App1.Controllers;

public class ContactController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Submit(ContactForm form)
    {
        if (!ModelState.IsValid) return View("Index", form);
        return View("Submit", form);
    }
}

