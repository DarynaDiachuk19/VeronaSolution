using Domain.Customers;
using System;

namespace TestsData.CustomerData
{
    public static class CustomerData
    {
        public static Customer FirstTestCustomer()
            => Customer.New(CustomerId.New(), "Vasia", "vasia@gmail.com", "3802233", "Cool guy");

        public static Customer SecondTestCustomer()
            => Customer.New(CustomerId.New(), "Katerine", "k@gmail.com", "3804567", "Noname");

        public static Customer ThirdTestCustomer()
            => Customer.New(CustomerId.New(), "Oleksandr", "sania@gmail.com", "234567", "Vip Person:)");
    }
}
