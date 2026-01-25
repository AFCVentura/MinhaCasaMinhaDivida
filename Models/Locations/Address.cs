namespace MinhaCasaMinhaDivida.Models.Locations
{
    public class Address
    {
        public int Id { get; set; }

        public string Street { get; set; } = string.Empty;
        public string Number { get; set; } = string.Empty;
        public string? Complement { get; set; }
        public string? ZipCode { get; set; }
        public string? Description { get; set; }

        public int AdministrativeLocationId { get; set; }
        public AdministrativeLocation AdministrativeLocation { get; set; } = null!;
    }
}
