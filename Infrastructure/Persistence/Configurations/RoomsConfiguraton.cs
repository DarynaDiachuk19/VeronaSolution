using Domain.Bookings;
using Domain.Rooms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Configurations
{
    public class RoomsConfiguraton : IEntityTypeConfiguration<Room>
    {
        public void Configure(EntityTypeBuilder<Room> builder)
        {
            builder.ToTable("rooms");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Id)
                .HasConversion(
                    id => id.Value,            
                    value => new RoomId(value))  
                .ValueGeneratedNever();

            builder.Property(r => r.Number)
                .IsRequired();

            builder.HasIndex(r => r.Number)
                .IsUnique();

            builder.Property(r => r.RoomType)
                .HasConversion<string>()   
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(r => r.Capacity)
                .IsRequired();

            builder.Property(r => r.PricePerNight)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(r => r.Description)
                .HasMaxLength(500);

            builder.Property(r => r.IsAvailable)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(r => r.ImgUrl)
                .HasMaxLength(300);

            builder.HasMany(r => r.Bookings)
                .WithOne(b => b.Room)
                .HasForeignKey(b => b.RoomId);
        }
    }
}
