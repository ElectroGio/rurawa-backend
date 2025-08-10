using Application.Authentication.DTOs;

namespace Application.Abstractions.Services;

public interface ICognitoService
{
    Task<bool> SignUpAsync(string username, string password);
    Task<TokenResponse> SignInAsync(string username, string password);
    Task<bool> ForgotPasswordAsync(string username);
    Task<bool> ConfirmForgotPasswordAsync(string username, string password, string confirmationCode);
}