using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Taleem.Application.DTOs.News;
using Taleem.Application.Interfaces.Services;

namespace Taleem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NewsController : ControllerBase
{
    private readonly INewsService _newsService;

    public NewsController(INewsService newsService)
    {
        _newsService = newsService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<NewsDto>>> GetAll([FromQuery] bool onlyPublished = true)
    {
        var news = await _newsService.GetAllNewsAsync(onlyPublished);
        return Ok(news);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<NewsDto>> GetById(int id)
    {
        var news = await _newsService.GetNewsByIdAsync(id);
        if (news == null) return NotFound();
        return Ok(news);
    }

    [HttpPost]
    public async Task<ActionResult<NewsDto>> Create(CreateNewsDto dto)
    {
        var news = await _newsService.CreateNewsAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = news.Id }, news);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<NewsDto>> Update(int id, CreateNewsDto dto)
    {
        var news = await _newsService.UpdateNewsAsync(id, dto);
        if (news == null) return NotFound();
        return Ok(news);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _newsService.DeleteNewsAsync(id);
        return NoContent();
    }
}
