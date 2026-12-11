namespace RoadmapHub.Web.Services;

public interface IRoadmapService
{
    List<string> GetAll();
    string? GetBySlug(string slug);
    void Add (string title);
}
