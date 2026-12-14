
using System.Text.Json.Serialization;

namespace BankAccountManagementSystem.Models
{
    public class ApiUser
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public ApiAddress? Address { get; set; }

        public string Phone { get; set; } = string.Empty;

        public string Website { get; set; } = string.Empty;

        public ApiCompany? Company { get; set; }
    }

    public class ApiAddress
    {
        public string Street { get; set; } = string.Empty;

        public string Suite { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string Zipcode { get; set; } = string.Empty;

        public ApiGeo? Geo { get; set; }
    }

    public class ApiGeo
    {
        public string Lat { get; set; } = string.Empty;

        public string Lng { get; set; } = string.Empty;
    }

    public class ApiCompany
    {
        public string Name { get; set; } = string.Empty;

        public string CatchPhrase { get; set; } = string.Empty;

        public string Bs { get; set; } = string.Empty;
    }
}
