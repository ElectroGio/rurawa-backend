namespace Application.Authentication.DTOs;

public sealed record ConfirmForgotPasswordRequest(
    string Username,
    string Password,
    string ConfirmationCode
);