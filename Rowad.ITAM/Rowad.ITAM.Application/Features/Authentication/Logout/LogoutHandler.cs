using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.Logout
{
    public class LogoutHandler(IApplicationDbContext _context, ITokenServices _token): IRequestHandler<LogoutCommand, ResultT<string>>
    {
        public async Task<ResultT<string>> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            var tokenHash = _token.HashToken(request.RefreshToken);

            var refreshToken = await _context.RefreshTokens
                .FirstOrDefaultAsync( x => x.TokenHash == tokenHash, cancellationToken);

            if (refreshToken == null)
            {
                return ResultT<string>.Failure( "Invalid refresh token.",ErrorType.Unauthorized);
            }

            if (refreshToken.IsRevoked)
            {
                return ResultT<string>.Failure("Refresh token has already been revoked.", ErrorType.Unauthorized);
            }

            refreshToken.RevokedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            return ResultT<string>.Success("You have been logged out successfully.");
        }
    }
}
