using System;

namespace Taleem.Application.DTOs.News;

public class NewsDto
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Content { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime PublishedAt { get; set; }
    public bool IsPublished { get; set; }
}

public class CreateNewsDto
{
    public required string Title { get; set; }
    public required string Content { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsPublished { get; set; } = true;
}
