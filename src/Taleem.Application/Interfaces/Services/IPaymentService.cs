using Taleem.Application.DTOs.Payment;

namespace Taleem.Application.Interfaces.Services;

public interface IPaymentService
{
    Task<List<PaymentDto>> GetAllAsync();
    Task<PaymentDto?> GetByIdAsync(int id);
    Task<PaymentDto> CreateAsync(CreatePaymentDto dto);
    Task UpdateAsync(int id, UpdatePaymentDto dto);
    Task DeleteAsync(int id);
    Task<List<PaymentDto>> GetUnpaidAsync();
    Task SendRemindersAsync();
}
