using Application.Abstractions.Messaging;
using Application.Abstractions.Services;
using Application.Authentication.DTOs;
using Domain.Abstractions;

namespace Application.Authentication.Commands.SignIn;

internal sealed class SignInCommandHandler : ICommandHandler<SignInCommand, TokenResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly ICognitoService _cognitoService;

    public SignInCommandHandler(IUserRepository userRepository, ICognitoService cognitoService)
    {
        _userRepository = userRepository;
        _cognitoService = cognitoService;
    }

    public async Task<TokenResponse> Handle(SignInCommand request, CancellationToken cancellationToken)
    {
        var response = await _cognitoService.SignInAsync(request.Username, request.Password);
        return response;
    }
}