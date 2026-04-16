using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Net.Sockets;
using System.Security.Claims;

namespace Identity.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string Id =>
            _httpContextAccessor?.HttpContext?.User?.Identities?.FirstOrDefault()?
            .FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? "Unknown Id";

        public string GetIpAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            var ip = host.AddressList.FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork);
            if (ip != null)
            {
                return ip.ToString();
            }
            else
            {
                return string.Empty;
            }
        }
    }
}
