namespace Portfolio.Models;

public record ProjectItem(string Title, string Problem, string Approach, string Result, string Technologies, string RepoUrl, bool? Pending = false);
public record ExperienceItem(string Role, string Problem, string Approach, string Result, string Source);
public record ServiceItem(string Title, string Deliverables, string IdealFor, string Pricing);
public sealed record ReviewItem(
    string AuthorName,
    string Role,
    string Quote,
    string? ProjectContext = null,
    string? ReferenceUrl = null,
    string? Company = null,
    int Rating = 5
);