using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Infrastructure.Database;
using Rowad.ITAM.Infrastructure.Email;
using Rowad.ITAM.Infrastructure.Security;
using Rowad.ITAM.Infrastructure.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {

          


            services.AddScoped<ITokenServices, TokenServices>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IApplicationDbContext>(
    provider => provider.GetRequiredService<AppDbContext>());

            services.AddScoped<ICurrentUserService, CurrentUserService>();  




            return services;
        }

    }
}
