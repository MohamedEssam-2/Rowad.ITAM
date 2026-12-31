using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.RefreshToken
{
    public class RefreshTokenHandler( IApplicationDbContext _context, ITokenServices _token) : IRequestHandler<RefreshTokenCommand,ResultT<RefreshTokenResponse>>
    {
        public async Task<ResultT<RefreshTokenResponse>> Handle( RefreshTokenCommand request,CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;

            var tokenHash =_token.HashToken(request.RefreshToken);

            var existingToken = await _context.RefreshTokens
                .Include(x => x.User)
                .FirstOrDefaultAsync( x => x.TokenHash == tokenHash,cancellationToken);

            // 1. Check if token exists
            if (existingToken == null)
            {
                return ResultT<RefreshTokenResponse>.Failure( "Invalid refresh token.",  ErrorType.Unauthorized);
            }

            // 2. Reuse Detection
            if (existingToken.IsRevoked)
            {
                if (existingToken.ReplacedByTokenHash != null)
                {
                    await _context.RefreshTokens
                        .Where(x =>
                            x.UserId == existingToken.UserId &&
                            x.RevokedAt == null &&
                            x.ExpiresAt > now)
                        .ExecuteUpdateAsync(setters => setters.SetProperty( x => x.RevokedAt, (DateTime?)now),cancellationToken);
                }

                return ResultT<RefreshTokenResponse>.Failure("Refresh token revoked. Please login again.", ErrorType.Unauthorized);
            }

            // 3. Check expiration
            if (existingToken.IsExpired)
            {
                return ResultT<RefreshTokenResponse>.Failure( "Refresh token expired. Please login again.",ErrorType.Unauthorized);
            }

            // 4. Check user status
            var user = existingToken.User;

            if (!user.IsActive || !user.EmailConfirmed)
            {
                return ResultT<RefreshTokenResponse>.Failure( "User account is not active or confirmed.", ErrorType.Unauthorized);
            }

            // 5. Generate new tokens
            var newAccessToken = await _token.GenerateAccessToken(user);

            var newRefreshToken =  _token.GenerateRefreshToken();

            var newRefreshTokenEntity = new Rowad.ITAM.Domain.Entities.RefreshToken
            {
                Id = Guid.NewGuid(),
                TokenHash = _token.HashToken(newRefreshToken),
                UserId = user.Id,
                ExpiresAt = now.AddDays(7)
            };

            // 6. Revoke old token
            existingToken.RevokedAt = now;

            existingToken.ReplacedByTokenHash =  newRefreshTokenEntity.TokenHash;

            // 7. Save new token
            _context.RefreshTokens.Add(newRefreshTokenEntity);

            await _context.SaveChangesAsync(cancellationToken);

            // 8. Return new tokens
            return ResultT<RefreshTokenResponse>.Success(new RefreshTokenResponse( newAccessToken, newRefreshToken));
        }
    }
}
