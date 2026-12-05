using Microsoft.AspNetCore.Http;
using Rowad.ITAM.Application.Comman.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Infrastructure.Services
{
    public class CurrentUserService(IHttpContextAccessor _httpContextAccessor) : ICurrentUserService
    {
        public string? UserId => _httpContextAccessor.HttpContext?.User
                        .FindFirst(ClaimTypes.NameIdentifier)?.Value;

        public string? FullName => _httpContextAccessor.HttpContext?.User
                .FindFirst(ClaimTypes.Name)?.Value;

        public string? Email => _httpContextAccessor.HttpContext?.User
                .FindFirst(ClaimTypes.Email)?.Value;

        public string? Role => _httpContextAccessor.HttpContext?.User
            .FindFirst(ClaimTypes.Role)?.Value;
    }
}
