using Microsoft.AspNetCore.Mvc;
using RoadmapHub.Web.Models.ViewModels;
using RoadmapHub.Web.Services;

namespace RoadmapHub.Web.Controllers;

[Route("roadmap")]
public class RoadmapsController(IRoadmapService roadmapService) : Controller
{
    [HttpGet("")]
    public IActionResult Index()
    {
        var roadmaps = roadmapService.GetAll();
        return View(roadmaps);
    }



    [HttpGet("{slug}")]
    public IActionResult Details(string slug)
    {
        var roadmap = roadmapService.GetBySlug(slug);
        if (roadmap is null)
        {
            return NotFound();
        }
        return View((object)roadmap);
    }



    [HttpGet("create")]
    public IActionResult Create()
    {
        return View();
    }




    [HttpPost("create")]
    public IActionResult Create(RoadmapInputModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        roadmapService.Add(model.Title);
        TempData["Success"] = $"Roadmap \"{model.Title}\" added successfully.";
        return RedirectToAction(nameof(Index));
    }
}