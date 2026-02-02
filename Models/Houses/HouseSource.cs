namespace MinhaCasaMinhaDivida.Models.Houses
{
    /// <summary>
    /// Onde encontrei determinada casa
    /// </summary>
    public class HouseSource
    {
        public int Id { get; set; }

        /// <summary>
        /// Nome exibido: "OLX", "QuintoAndar", "Imobiliária X", "Instagram @fulano"
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Link principal da fonte (site, perfil, página)
        /// </summary>
        public string? BaseUrl { get; set; } = null;

        /// <summary>
        /// Descrição extra da fonte
        /// </summary>
        public string? Description { get; set; } = null;
    }
}
