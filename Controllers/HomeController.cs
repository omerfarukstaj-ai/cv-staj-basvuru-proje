using Microsoft.AspNetCore.Mvc;
using IsbulNet.Services;
using IsbulNet.Models;

namespace IsbulNet.Controllers;

public class HomeController(JsonDataStore store) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Internships = (await store.GetAll<Internship>()).Where(x => x.IsActive).Take(3).ToList();
        return View();
    }
    public IActionResult Error() => View();
}
