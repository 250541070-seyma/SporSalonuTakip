using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace SporSalonuTakip.Model
{
    public class Customer(int id, string? firstName, string? lastName, string country, string city, string address, string phone, string postalCode)
    {
        public Customer() : this(-1, null, null, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty)
        {
        }
        public int Id { get; set; } = id;
        public string? FirstName { get; set; } = firstName;
        public string? LastName { get; set; } = lastName;
        public string Country { get; set; } = country;
        public string City { get; set; } = city;
        public string Address { get; set; } = address;
        public string Phone { get; set; } = phone;
        public string PostalCode { get; set; } = postalCode;
        public virtual ObservableCollection<Order> Orders { get; set; } = new ObservableCollection<Order>();

        [NotMapped]
        public string FullName
        {
            get => $"{FirstName} {LastName}";
        }
        public override string ToString() => FullName;
    }
}