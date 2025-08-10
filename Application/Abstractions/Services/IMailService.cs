using Application.Common.DTOs;

namespace Application.Abstractions.Services;

public interface IMailService
{
    Task SendMailAsync(string from, string to, string subject, string body);
}