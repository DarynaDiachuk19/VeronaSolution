using Domain.Bookings;
using Domain.Customers;
using Domain.Rooms;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Configurations
{
    public class BookingsConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.ToTable("bookings");

            builder.HasKey(b => b.Id);

            builder.Property(b => b.Id)
                .HasConversion(
                    id => id.Value,
                    value => new BookingId(value)) 
                .ValueGeneratedNever();

            builder.Property(b => b.CustomerId)
                .HasConversion(
                    id => id.Value,
                    value => new CustomerId(value))
                .IsRequired();

            builder.HasOne(b => b.Customer)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.CustomerId);

            builder.Property(b => b.RoomId)
                .HasConversion(
                    id => id.Value,
                    value => new RoomId(value))
                .IsRequired();

            builder.HasOne(b => b.Room)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RoomId);

            builder.Property(b => b.CheckIn)
                .HasConversion(new DateTimeUtcConverter())
                .IsRequired();

            builder.Property(b => b.CheckOut)
                .HasConversion(new DateTimeUtcConverter())
                .IsRequired();

            builder.Property(b => b.TotalPrice)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(b => b.Status)
                .HasConversion<string>()
                .IsRequired();

            builder.Property(b => b.CreatedAt)
                .HasConversion(new DateTimeUtcConverter())
                .HasDefaultValueSql("timezone('utc', now())")
                .IsRequired();

            builder.Property(b => b.UpdatedAt)
                .HasConversion(new DateTimeUtcConverter())
                .HasDefaultValueSql("timezone('utc', now())");

            
        }
    }
}
