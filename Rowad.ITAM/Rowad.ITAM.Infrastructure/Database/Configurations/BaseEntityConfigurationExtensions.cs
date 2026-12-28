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
    public static class BaseEntityConfigurationExtensions
    {
        public static void ConfigureBaseEntity<TEntity, TKey>(this EntityTypeBuilder<TEntity> builder)
            where TEntity : BaseEntity<TKey>
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.CreatedBy).HasMaxLength(450);
            builder.Property(e => e.UpdatedBy).HasMaxLength(450);
            builder.Property(e => e.DeletedBy).HasMaxLength(450);

            builder.Property(e => e.IsDeleted).HasDefaultValue(false);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }
}
