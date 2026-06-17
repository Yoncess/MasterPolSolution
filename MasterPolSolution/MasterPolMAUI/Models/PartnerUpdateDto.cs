namespace MasterPolMAUI.Models
{
    public class PartnerUpdateDto
    {
        public int Id { get; set; }

        public int PartnerTypeId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string DirectorLastName { get; set; } = string.Empty;

        public string DirectorFirstName { get; set; } = string.Empty;

        public string? DirectorMiddleName { get; set; }

        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string PostalCode { get; set; } = string.Empty;

        public string Region { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string Street { get; set; } = string.Empty;

        public string House { get; set; } = string.Empty;

        public string Inn { get; set; } = string.Empty;

        public int Rating { get; set; }
    }
}