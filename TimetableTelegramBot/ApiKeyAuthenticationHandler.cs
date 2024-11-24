using System;
using System.Linq;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace TimetableTelegramBot;

public class ApiKeyAuthenticationHandler(
    IOptionsMonitor<ApiKeyAuthenticationOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder)
    : AuthenticationHandler<ApiKeyAuthenticationOptions>(options, logger, encoder)
{
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("ApiKey", out var apiKeyValues))
        {
            return AuthenticateResult.Fail("Missing API Key");
        }

        var providedApiKey = apiKeyValues.FirstOrDefault();
        var expectedApiKey = Options.ApiKey;

        if (string.IsNullOrEmpty(providedApiKey) || providedApiKey != expectedApiKey)
        {
            return AuthenticateResult.Fail("Invalid API Key");
        }
        
        var claims = new[] { new Claim(ClaimTypes.Name, "APIKeyUser") };

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);
        
        return AuthenticateResult.Success(ticket);
    }
}

public class ApiKeyAuthenticationOptions : AuthenticationSchemeOptions
{
    private string _apiKey;
    
    public string ApiKey
    {
        get => _apiKey;
        set => _apiKey = value ?? throw new ArgumentException("Api token cannot be null", nameof(value));
    }
}