namespace MinhaCasaMinhaDivida.Models.Houses
{
    /// <summary>
    /// Agência Imobiliária
    /// </summary>
    public class RealEstateAgency
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? WebsiteUrl { get; set; } = null;
        public string? InstagramUrl { get; set; } = null;
        public string? Description { get; set; } = null;
    }
}
