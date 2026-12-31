using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rowad.ITAM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Infrastructure.Database.Configurations
{
    public class RefreshTokenConfiguration: IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.TokenHash)
                .IsRequired()
                .HasMaxLength(44)
                .IsUnicode(false);

            builder.HasIndex(x => x.TokenHash)
                .IsUnique();

            builder.Property(x => x.ReplacedByTokenHash)
                .HasMaxLength(44)
                .IsUnicode(false);

            builder.Ignore(x => x.IsActive);
            builder.Ignore(x => x.IsExpired);
            builder.Ignore(x => x.IsRevoked);

            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
