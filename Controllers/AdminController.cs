using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IsbulNet.Models;
using IsbulNet.Services;

namespace IsbulNet.Controllers;

[Authorize(Roles = "Employer")]
public class AdminController(JsonDataStore store) : Controller
{
    public async Task<IActionResult> Index()
    {
        var apps = await store.GetAll<InternshipApplication>();
        ViewBag.Users = await store.GetAll<AppUser>();
        ViewBag.Jobs = await store.GetAll<Internship>();
        return View(apps.OrderByDescending(x => x.AppliedAt).ToList());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(string id, string status, string note)
    {
        var allowed = new[] { "Beklemede", "İnceleniyor", "Mülakata Çağrıldı", "Kabul Edildi", "Reddedildi" };
        if (!allowed.Contains(status)) return BadRequest();
        var apps = await store.GetAll<InternshipApplication>();
        var app = apps.FirstOrDefault(x => x.Id == id);
        if (app == null) return NotFound();
        app.Status = status; app.EmployerNote = note ?? "";
        await store.SaveAll(apps);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateInternship(string company, string title, string city, string description)
    {
        if (string.IsNullOrWhiteSpace(company) || string.IsNullOrWhiteSpace(title)) return RedirectToAction(nameof(Index));
        var jobs = await store.GetAll<Internship>();
        jobs.Add(new Internship { Company = company.Trim(), Title = title.Trim(), City = city?.Trim() ?? "", Description = description?.Trim() ?? "" });
        await store.SaveAll(jobs);
        return RedirectToAction(nameof(Index));
    }
}
