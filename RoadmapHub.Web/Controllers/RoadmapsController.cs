using Microsoft.AspNetCore.Mvc;
using RoadmapHub.Web.Services;

namespace RoadmapHub.Web.Controllers;


[Route("roadmap")]
public class RoadmapsController(IRoadmapService roadmapService) : Controller
{
    private readonly IRoadmapService _roadmapService = roadmapService;



    [HttpGet("")]
    public IActionResult Index()
    {
        var roadmaps = _roadmapService.GetAll();
        return View(roadmaps);
    }



    [HttpGet("{slug}")]
    public IActionResult Details(string slug)
    {
        var roadmap = _roadmapService.GetBySlug(slug);

        if (roadmap is null)
        {
            return NotFound();
        }

        return View((object)roadmap);
    }
}


