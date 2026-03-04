using System.Collections.Generic;
using System.Threading.Tasks;
using Taleem.Application.DTOs.News;

namespace Taleem.Application.Interfaces.Services;

public interface INewsService
{
    Task<IEnumerable<NewsDto>> GetAllNewsAsync(bool onlyPublished = true);
    Task<NewsDto> GetNewsByIdAsync(int id);
    Task<NewsDto> CreateNewsAsync(CreateNewsDto dto);
    Task<NewsDto> UpdateNewsAsync(int id, CreateNewsDto dto);
    Task DeleteNewsAsync(int id);
}
