using System.Security.Claims;
using ApplicationCore.Entities;
using ApplicationCore.Exceptions;
using ApplicationCore.Services.Interfaces;
using Microsoft.AspNetCore.Http;

namespace ApplicationCore.Services
{
    public class TokenService : ITokenService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TokenService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public QSurveyUser GetUser()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null || !user.Identity.IsAuthenticated)
            {
                throw new NotFoundException("User not authenticated or not found.");
            }

            return new QSurveyUser
            {
                Id = user.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                Username = user.FindFirst(ClaimTypes.Name)?.Value,
                Email = user.FindFirst(ClaimTypes.Email)?.Value,
                Roles = user.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList()
            };
        }

        public string GetUserId()
        {
            var userId = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return userId ?? string.Empty;
        }
    }
}