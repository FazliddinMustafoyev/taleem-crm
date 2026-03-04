using System;
using Taleem.Domain.Entities.Common;

namespace Taleem.Domain.Entities;

public class News : BaseEntity
{
    public required string Title { get; set; }
    public required string Content { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsPublished { get; set; } = true;
    public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
}
