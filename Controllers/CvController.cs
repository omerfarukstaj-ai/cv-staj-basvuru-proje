using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IsbulNet.Models;
using IsbulNet.Services;

namespace IsbulNet.Controllers;

[Authorize]
public class CvController(JsonDataStore store) : Controller
{
    public async Task<IActionResult> Index()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var cv = (await store.GetAll<CvProfile>()).FirstOrDefault(x => x.UserId == id) ?? new CvProfile { UserId = id, FullName = User.Identity?.Name ?? "", Email = User.FindFirstValue(ClaimTypes.Email) ?? "" };
        return View(cv);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(CvProfile model)
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var list = await store.GetAll<CvProfile>();
        var cv = list.FirstOrDefault(x => x.UserId == id);
        if (cv == null) { cv = new CvProfile { UserId = id }; list.Add(cv); }
        cv.FullName = model.FullName; cv.Email = model.Email; cv.Phone = model.Phone; cv.City = model.City;
        cv.About = model.About; cv.Education = model.Education; cv.Skills = model.Skills; cv.Projects = model.Projects;
        cv.Experience = model.Experience; cv.Certificates = model.Certificates;
        cv.Template = model.Template == "classic" ? "classic" : "modern";
        await store.SaveAll(list);
        TempData["Message"] = "CV bilgileriniz kaydedildi.";
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Preview()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var cv = (await store.GetAll<CvProfile>()).FirstOrDefault(x => x.UserId == id);
        if (cv == null) return RedirectToAction(nameof(Index));
        return View(cv);
    }
}
