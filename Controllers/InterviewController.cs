using Microsoft.AspNetCore.Mvc;
using IsbulNet.Models;
using IsbulNet.Services;

namespace IsbulNet.Controllers;

public class InterviewController(JsonDataStore store) : Controller
{
    public async Task<IActionResult> Index()
    {
        var questions = await store.GetAll<InterviewQuestion>();
        return View(questions);
    }
}
