namespace RoadmapHub.Web.Services;

public class InMemoryRoadmapService : IRoadmapService
{
    private readonly List<string> _roadmaps =
    [
        "Backend Developer",
        "Frontend Developer",
        "DevOps Engineer"
    ];

    public List<string> GetAll()
    {
        return _roadmaps;
    }

    public string? GetBySlug(string slug)
    {
        return _roadmaps.FirstOrDefault(roadmap => roadmap.ToLower().Replace(" ", "-") == slug);
    }

    public void Add(string title)
    {
        _roadmaps.Add(title);
    }

}
