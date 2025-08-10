namespace Application.Authentication.DTOs;

public sealed record SignInRequest(
    string Username,
    string Password
);