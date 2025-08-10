using System.Net;
using System.Security.Cryptography;
using System.Text;
using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using Application.Abstractions.Services;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Identity;

public class CognitoService : ICognitoService
{
    private readonly IAmazonCognitoIdentityProvider _cognitoService;
    private readonly string _userPoolId;
    private readonly string _clientId;
    private readonly string _clientSecret;

    public CognitoService(IAmazonCognitoIdentityProvider cognitoService, IConfiguration configuration)
    {
        _cognitoService = cognitoService;
        _userPoolId = configuration["Cognito:UserPoolId"]!;
        _clientId = configuration["Cognito:ClientId"]!;
        _clientSecret = configuration["Cognito:ClientSecret"]!;
    }

    private string CalculateSecretHash(string username)
    {
        var message = Encoding.UTF8.GetBytes($"{username}{_clientId}");
        var key = Encoding.UTF8.GetBytes(_clientSecret);
        using var hmac = new HMACSHA256(key);
        var hash = hmac.ComputeHash(message);
        return Convert.ToBase64String(hash);
    }
    
    public async Task<bool> SignUpAsync(string username, string password)
    {
        var createUserRequest = new AdminCreateUserRequest
        {
            UserPoolId = _userPoolId,
            Username = username,
            MessageAction = MessageActionType.SUPPRESS
        };
        var response = await _cognitoService.AdminCreateUserAsync(createUserRequest);

        var setPasswordRequest = new AdminSetUserPasswordRequest
        {
            UserPoolId = _userPoolId,
            Username = username,
            Password = password,
            Permanent = true
        };
        await _cognitoService.AdminSetUserPasswordAsync(setPasswordRequest);
        
        return response.HttpStatusCode == HttpStatusCode.OK;
    }

    public async Task<Application.Authentication.DTOs.TokenResponse> SignInAsync(string username, string password)
    {
        var secretHash = CalculateSecretHash(username);
        var request = new InitiateAuthRequest
        {
            ClientId = _clientId,
            AuthFlow = AuthFlowType.USER_PASSWORD_AUTH,
            AuthParameters = new Dictionary<string, string>
            {
                { "USERNAME", username },
                { "PASSWORD", password },
                { "SECRET_HASH", secretHash }
            }
        };

        var response = await _cognitoService.InitiateAuthAsync(request);
        
        return new Application.Authentication.DTOs.TokenResponse
        (
            AccessToken: response.AuthenticationResult.AccessToken,
            RefreshToken: response.AuthenticationResult.RefreshToken
        );
    }

    public async Task<bool> ForgotPasswordAsync(string username)
    {
        var secretHash = CalculateSecretHash(username);
        var request = new ForgotPasswordRequest
        {
            ClientId = _clientId,
            SecretHash = secretHash,
            Username = username
        };
        var response = await _cognitoService.ForgotPasswordAsync(request);
        
        return response.HttpStatusCode == HttpStatusCode.OK;
    }
    
    public async Task<bool> ConfirmForgotPasswordAsync(string username, string password, string confirmationCode)
    {
        var secretHash = CalculateSecretHash(username);
        var request = new ConfirmForgotPasswordRequest
        {
            ClientId = _clientId,
            SecretHash = secretHash,
            Username = username,
            Password = password,
            ConfirmationCode = confirmationCode
        }; 
        var response = await _cognitoService.ConfirmForgotPasswordAsync(request);
        
        return response.HttpStatusCode == HttpStatusCode.OK;
    }
}