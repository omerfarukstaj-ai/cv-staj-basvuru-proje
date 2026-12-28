using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IsbulNet.Models;
using IsbulNet.Services;

namespace IsbulNet.Controllers;

public class InternshipsController(JsonDataStore store) : Controller
{
    public async Task<IActionResult> Index() => View((await store.GetAll<Internship>()).Where(x => x.IsActive).OrderByDescending(x => x.CreatedAt).ToList());

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Apply(string id)
    {
        var jobs = await store.GetAll<Internship>();
        if (!jobs.Any(x => x.Id == id && x.IsActive)) return NotFound();
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var apps = await store.GetAll<InternshipApplication>();
        if (!apps.Any(x => x.UserId == userId && x.InternshipId == id))
        { apps.Add(new InternshipApplication { UserId = userId, InternshipId = id }); await store.SaveAll(apps); TempData["Message"] = "Başvurunuz alındı."; }
        else TempData["Message"] = "Bu ilana zaten başvurdunuz.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize, HttpGet]
    public async Task<IActionResult> MyApplications()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var apps = (await store.GetAll<InternshipApplication>()).Where(x => x.UserId == userId).ToList();
        var jobs = await store.GetAll<Internship>();
        ViewBag.Jobs = jobs;
        return View(apps);
    }
}
