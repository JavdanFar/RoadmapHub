using Microsoft.AspNetCore.Mvc;

namespace RoadmapHub.Web.Controllers;


[Route("roadmap")]
public class RoadmapsController : Controller
{
    [HttpGet("")]
    public IActionResult Index()
    {
        var roadmaps = new List<string>
        {
            "Roadmap 1",
            "Roadmap 2",
            "Roadmap 3"
        };
        return View(roadmaps);
    }



    [HttpGet("{id}")]
    public IActionResult Details(string id)
    {
        object detail = $"this is roadmap detail with {id}.";
        return View(detail);
    }



    [HttpGet("{slug}/phase/{phaseNumber:int}")]
    public IActionResult Phase(string slug, int phaseNumber)
    {
        return View((object)$"{slug} - Phase {phaseNumber}");
    }
}


