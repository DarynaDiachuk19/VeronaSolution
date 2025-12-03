using Domain.Bookings;
using Domain.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class BookingOptionsConfiguration : IEntityTypeConfiguration<BookingOption>
    {
        public void Configure(EntityTypeBuilder<BookingOption> builder)
        {
            builder.ToTable("booking_options");

            builder.HasKey(bo => new { bo.BookingId, bo.OptionId });

            builder
                .Property(bo => bo.BookingId)
                .HasConversion(
                    x => x.Value,                 
                    x => new BookingId(x)         
                );

            
            builder.HasOne(bo => bo.Booking)
                   .WithMany(b => b.Options)
                   .HasForeignKey(bo => bo.BookingId)
                   .HasConstraintName("fk_booking_options_bookings_id")
                   .OnDelete(DeleteBehavior.Restrict);

            
            builder
                .Property(bo => bo.OptionId)
                .HasConversion(
                    x => x.Value,
                    x => new OptionId(x)
                );

            
            builder.HasOne(bo => bo.Option)
                   .WithMany(o => o.Bookings)
                   .HasForeignKey(bo => bo.OptionId)
                   .HasConstraintName("fk_booking_options_options_id")
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
