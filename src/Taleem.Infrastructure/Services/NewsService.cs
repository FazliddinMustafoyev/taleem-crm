using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Taleem.Application.DTOs.News;
using Taleem.Application.Interfaces.Services;
using Taleem.Domain.Entities;
using Taleem.Infrastructure.Persistence;

namespace Taleem.Infrastructure.Services;

public class NewsService : INewsService
{
    private readonly TaleemDbContext _context;

    public NewsService(TaleemDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<NewsDto>> GetAllNewsAsync(bool onlyPublished = true)
    {
        var query = _context.News.AsQueryable();
        
        if (onlyPublished)
            query = query.Where(n => n.IsPublished);
            
        return await query
            .OrderByDescending(n => n.PublishedAt)
            .Select(n => new NewsDto
            {
                Id = n.Id,
                Title = n.Title,
                Content = n.Content,
                ImageUrl = n.ImageUrl,
                PublishedAt = n.PublishedAt,
                IsPublished = n.IsPublished
            })
            .ToListAsync();
    }

    public async Task<NewsDto> GetNewsByIdAsync(int id)
    {
        var n = await _context.News.FindAsync(id);
        if (n == null) return null!;

        return new NewsDto
        {
            Id = n.Id,
            Title = n.Title,
            Content = n.Content,
            ImageUrl = n.ImageUrl,
            PublishedAt = n.PublishedAt,
            IsPublished = n.IsPublished
        };
    }

    public async Task<NewsDto> CreateNewsAsync(CreateNewsDto dto)
    {
        var news = new News
        {
            Title = dto.Title,
            Content = dto.Content,
            ImageUrl = dto.ImageUrl,
            IsPublished = dto.IsPublished,
            PublishedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.News.Add(news);
        await _context.SaveChangesAsync();

        return new NewsDto
        {
            Id = news.Id,
            Title = news.Title,
            Content = news.Content,
            ImageUrl = news.ImageUrl,
            PublishedAt = news.PublishedAt,
            IsPublished = news.IsPublished
        };
    }

    public async Task<NewsDto> UpdateNewsAsync(int id, CreateNewsDto dto)
    {
        var news = await _context.News.FindAsync(id);
        if (news == null) return null!;

        news.Title = dto.Title;
        news.Content = dto.Content;
        news.ImageUrl = dto.ImageUrl;
        news.IsPublished = dto.IsPublished;
        news.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new NewsDto
        {
            Id = news.Id,
            Title = news.Title,
            Content = news.Content,
            ImageUrl = news.ImageUrl,
            PublishedAt = news.PublishedAt,
            IsPublished = news.IsPublished
        };
    }

    public async Task DeleteNewsAsync(int id)
    {
        var news = await _context.News.FindAsync(id);
        if (news != null)
        {
            _context.News.Remove(news);
            await _context.SaveChangesAsync();
        }
    }
}
