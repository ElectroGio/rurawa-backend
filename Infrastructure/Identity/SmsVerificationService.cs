using Application.Abstractions.Providers;
using Application.Abstractions.Services;
using Application.Settings;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Infrastructure.Messaging.Sms;

public class SmsVerificationService : ISmsVerificationService
{
    private readonly ISmsProvider _smsProvider;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SmsSettings _smsSettings;

    public SmsVerificationService(
        ISmsProvider smsProvider,
        UserManager<ApplicationUser> userManager,
        IOptions<SmsSettings> smsSettings)
    {
        _smsProvider = smsProvider;
        _userManager = userManager;
        _smsSettings = smsSettings.Value;
    }

    public async Task<string> SendVerificationCodeAsync(string phoneNumber, CancellationToken cancellationToken = default)
    {
        // Generate 6-digit code
        var code = new Random().Next(100000, 999999).ToString();
        
        var message = $"Tu código de verificación es: {code}. Este código expira en 10 minutos.";

        // TODO: Check and enable SMS sending
        //await _smsProvider.SendSmsAsync(phoneNumber, message, cancellationToken);

        return code;
    }

    public async Task<bool> ValidateVerificationCodeAsync(Guid userId, string code, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        
        if (user == null)
            return false;

        if (user.PhoneVerificationCode != code)
            return false;

        if (user.PhoneVerificationCodeExpiry < DateTime.UtcNow)
            return false;

        // Mark phone as verified
        user.IsPhoneVerified = true;
        user.PhoneVerificationCode = null;
        user.PhoneVerificationCodeExpiry = null;

        await _userManager.UpdateAsync(user);
        
        return true;
    }
}
