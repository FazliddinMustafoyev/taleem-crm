using Taleem.Application.DTOs.Payment;
using Taleem.Application.Interfaces.Repositories;
using Taleem.Application.Interfaces.Services;
using Taleem.Application.Repositories;
using Taleem.Domain.Entities;
using Taleem.Domain.Entities.Common;

namespace Taleem.Application.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly INotificationService _notificationService;

    public PaymentService(
        IPaymentRepository paymentRepository,
        IStudentRepository studentRepository,
        INotificationService notificationService)
    {
        _paymentRepository = paymentRepository;
        _studentRepository = studentRepository;
        _notificationService = notificationService;
    }

    public async Task<List<PaymentDto>> GetAllAsync()
    {
        var payments = await _paymentRepository.GetAllAsync();

        return payments.Select(MapToDto).ToList();
    }

    public async Task<PaymentDto?> GetByIdAsync(int id)
    {
        var payment = await _paymentRepository.GetByIdAsync(id);
        if (payment == null) return null;

        return MapToDto(payment);
    }

    public async Task<PaymentDto> CreateAsync(CreatePaymentDto dto)
    {
        var student = await _studentRepository.GetByIdAsync(dto.StudentId);
        if (student == null) throw new Exception("Student not found");

        var payment = new Payment
        {
            StudentId = dto.StudentId,
            PaymentDate = DateTime.UtcNow,
            WarningDate = DateTime.UtcNow.AddDays(30),
            Amount = dto.Amount,
            Status = dto.Status,
            Bonus = dto.Bonus,
            LeftAmount = dto.Status == PaymentStatus.PartiallyPaid ? dto.Amount : 0,
            ForMonth = dto.ForMonth,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _paymentRepository.AddAsync(payment);
        await _paymentRepository.SaveChangesAsync();

        return new PaymentDto
        {
            Id = payment.Id,
            StudentId = student.Id,
            StudentName = $"{student.FirstName} {student.LastName}",
            PaymentDate = payment.PaymentDate,
            WarningDate = payment.WarningDate,
            Amount = payment.Amount,
            Status = payment.Status,
            LeftAmount = payment.LeftAmount,
            Bonus = payment.Bonus,
            ForMonth = payment.ForMonth,
            GroupName = student.Group?.GroupName
        };
    }

    public async Task UpdateAsync(int id, UpdatePaymentDto dto)
    {
        var payment = await _paymentRepository.GetByIdAsync(id);
        if (payment == null) throw new Exception("Payment not found");

        payment.StudentId = dto.StudentId;
        payment.Amount = dto.Amount;
        payment.Status = dto.Status;
        payment.LeftAmount = dto.LeftAmount;
        payment.Bonus = dto.Bonus;
        payment.ForMonth = dto.ForMonth;
        payment.UpdatedAt = DateTime.UtcNow;

        _paymentRepository.Update(payment);
        await _paymentRepository.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var payment = await _paymentRepository.GetByIdAsync(id);
        if (payment == null) throw new Exception("Payment not found");

        _paymentRepository.Delete(payment);
        await _paymentRepository.SaveChangesAsync();
    }

    public async Task<List<PaymentDto>> GetUnpaidAsync()
    {
        var payments = await _paymentRepository.GetUnpaidAsync();
        return payments.Select(MapToDto).ToList();
    }

    public async Task SendRemindersAsync()
    {
        var unpaidPayments = await _paymentRepository.GetUnpaidAsync();

        foreach (var payment in unpaidPayments)
        {
            if (payment.Student != null && !string.IsNullOrEmpty(payment.Student.ParentPhoneNumber))
            {
                await _notificationService.SendPaymentReminderAsync(
                    payment.Student.ParentPhoneNumber,
                    $"{payment.Student.FirstName} {payment.Student.LastName}",
                    payment.Amount,
                    payment.ForMonth?.ToString("MMMM yyyy") ?? DateTime.Now.ToString("MMMM yyyy"));
            }
        }
    }

    private static PaymentDto MapToDto(Payment p)
    {
        return new PaymentDto
        {
            Id = p.Id,
            StudentId = p.StudentId,
            StudentName = p.Student != null ? $"{p.Student.FirstName} {p.Student.LastName}" : "",
            PaymentDate = p.PaymentDate,
            WarningDate = p.WarningDate,
            Amount = p.Amount,
            Status = p.Status,
            LeftAmount = p.LeftAmount,
            Bonus = p.Bonus,
            ForMonth = p.ForMonth,
            GroupName = p.Student?.Group?.GroupName
        };
    }
}
