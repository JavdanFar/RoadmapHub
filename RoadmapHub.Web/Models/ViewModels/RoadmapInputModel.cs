using System.ComponentModel.DataAnnotations;

namespace RoadmapHub.Web.Models.ViewModels;

public class RoadmapInputModel
{
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;


    [Required(ErrorMessage = "Phase count is required.")]
    public int? PhaseCount { get; set; }

    public bool IsPublished { get; set; }
}
