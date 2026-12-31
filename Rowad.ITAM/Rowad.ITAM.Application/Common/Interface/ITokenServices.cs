using Rowad.ITAM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Comman.Interface
{
    public interface ITokenServices
    {
        public Task<string> GenerateAccessToken(ApplicationUser user);
        public string GenerateRefreshToken();
        public string HashToken(string token);
    }
}
