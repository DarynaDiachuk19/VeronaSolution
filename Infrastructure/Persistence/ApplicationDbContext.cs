using Domain.Bookings;
using Domain.Customers;
using Domain.Rooms;
using Domain.Options;
using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<Booking> Bookings { get; init; }
        public DbSet<Customer> Customers { get; init; }
        public DbSet<Option> Options { get; init; }
        public DbSet<Room> Rooms { get; init; }
        public DbSet<BookingOption> BookingOptions { get; init; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly()); ;
            base.OnModelCreating(modelBuilder);
        }
    }
}
