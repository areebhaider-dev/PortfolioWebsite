namespace Portfolio.Models;

public record ProjectItem(string Title, string Problem, string Approach, string Result, string Technologies, string RepoUrl);
public record ExperienceItem(string Role, string Problem, string Approach, string Result);
public record ServiceItem(string Title, string Deliverables, string IdealFor, string Pricing);