using Domain.Bookings;
using Domain.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Configurations
{
    public class OptionsConfiguration : IEntityTypeConfiguration<Option>
    {
        public void Configure(EntityTypeBuilder<Option> builder)
        {
            builder.ToTable("options");

            builder.HasKey(o => o.Id);

            builder.Property(o => o.Id)
                .HasConversion(
                    id => id.Value,                
                    value => new OptionId(value))   
                .ValueGeneratedNever();

            builder.Property(o => o.Name)
                .HasMaxLength(150);

            builder.Property(o => o.Description)
                .HasMaxLength(500);

            builder.Property(o => o.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            
        }
    }
}