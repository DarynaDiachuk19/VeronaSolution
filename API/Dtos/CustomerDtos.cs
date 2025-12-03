using Domain.Customers;

namespace API.Dtos
{
    public record CustomerDto(
        Guid Id,
        string Name,
        string? Email,
        string? Phone,
        string? Notes,
        List<Guid> BookingIds
    )
    {
        public static CustomerDto FromDomainModel(Customer customer)
        {
            return new CustomerDto(
                customer.Id.Value,
                customer.Name,
                customer.Email,
                customer.Phone,
                customer.Notes,
                customer.Bookings.Select(b => b.Id.Value).ToList()
            );
        }
    }

    public record CreateCustomerDto(
        string Name,
        string? Email = null,
        string? Phone = null,
        string? Notes = null
    );

    public record UpdateCustomerDto(
        Guid CustomerId,
        string Name,
        string Email,
        string Phone,
        string Notes
        );
}
