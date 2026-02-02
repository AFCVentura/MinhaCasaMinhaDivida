using MinhaCasaMinhaDivida.Models.Locations;
using System.ComponentModel;

namespace MinhaCasaMinhaDivida.Models.Houses
{
    public enum ListingType
    {
        [Description("Venda")] Sale = 0,
        [Description("Aluguel")] Rent = 1,
        [Description("Coliving")] Coliving = 2 // É rent também essencialmente
    }

    public enum TaxType
    {
        [Description("Não incluso")] NotIncluded = 0,
        [Description("Incluso")] Included = 1,
        [Description("Desconhecido")] Unknown = 2,
        [Description("Não se aplica")] NotApplicable = 3
    }

    public enum HousingType
    {
        [Description("Apartamento")] Apartment = 0,
        [Description("Studio/Kitnet")] StudioOrKitnet = 1, // Studio é uma kitnet mais bem feita, não muda muito
        [Description("Loft")] Loft = 2, // Pé direito alto/mesanino, cuidado para não cair no fake loft
        [Description("Casa")] House = 3,
        [Description("Casa Geminada")] Townhouse = 4, // Casa geminada
        [Description("Duplex")] Duplex = 5,
        [Description("Cobertura")] Penthouse = 6 // Cobertura
    }

    public class House
    {
        public int Id { get; set; }
        public int AddressId { get; set; }
        public Address Address { get; set; }
        public HousingType HousingType { get; set; }
        public ListingType ListingType { get; set; }
        public HouseFinancingSimulation FinancingSimulation { get; set; }
        public int? Bedrooms { get; set; } = null;
        public int? Bathrooms { get; set; } = null;
        public decimal? Area { get; set; } = null; //m²
        public int? Garages { get; set; } = null;
        public bool HasAirConditioner { get; set; }
        public bool HasElevator { get; set; }
        public bool HasConcierge { get; set; }

        #region Preview
        /// <summary>
        /// URL do anúncio específico
        /// </summary>
        public string? SourceUrl { get; set; } = null;

        /// <summary>
        /// Título do anúncio
        /// </summary>
        public string? PreviewTitle { get; set; } = null;

        /// <summary>
        /// Imagem principal do anúncio
        /// </summary>
        public string? PreviewImageUrl { get; set; } = null;

        /// <summary>
        /// Nome de quem está vendendo (dono ou corretor)
        /// </summary>
        public string? ContactName { get; set; } = null;
        /// <summary>
        /// Contato de quem está vendendo (dono ou corretor)
        /// </summary>
        public string? ContactPhone { get; set; } = null;

        /// <summary>
        /// De onde veio esse anúncio (OLX, QuintoAndar, Imobiliária X, etc.)
        /// </summary>
        public int HouseSourceId { get; set; }
        public HouseSource HouseSource { get; set; }

        /// <summary>
        /// Imobiliária (se tiver) que está anunciando
        /// </summary>
        public int? RealEstateAgencyId { get; set; } = null;
        public RealEstateAgency? RealEstateAgency { get; set; } = null;
        #endregion

        #region Sale attributes
        public decimal? SalePrice { get; set; } = null;

        /// <summary>
        /// Entrada, geralmente 20 a 40% do valor do imóvel. Considerando 20% aqui.
        /// </summary>
        public decimal? EstimatedSaleIncoming => SalePrice * 0.2M;
        /// <summary>
        /// Valor do Financiamento, geralmente 60 a 80% do valor do imóvel. Condirando 80% aqui.
        /// </summary>
        public decimal? EstimatedMortgagePrice => SalePrice * 0.8M;
        /// <summary>
        /// Quantidade de parcelas, geralmente entre 120 e 420 meses. (10 a 35 anos).
        /// </summary>
        public int EstimatedMortgagePaymentsNumber { get; set; }

        /// <summary>
        /// Imposto sobre Transmissão de Bens Imóveis, 2 a 3% do valor do imóvel
        /// </summary>
        public decimal? EstimatedITBI => SalePrice != 0 ? SalePrice * 0.025M : 0;
        /// <summary>
        /// Imposto sobre Transmissão de Bens Imóveis, 2 a 3% do valor do imóvel
        /// </summary>
        public TaxType ITBITaxType { get; set; } = TaxType.Unknown;
        #endregion

        #region Rent attributes
        /// <summary>
        /// Valor mensal do aluguel
        /// </summary>
        public decimal RentPrice { get; set; } = 0;
        /// <summary>
        /// Seguro-fiança, taxa entre 1 e 2 aluguéis. Garantia contra aluguel não pago e danos ao imóvel. Não é reembolsável.
        /// </summary>
        public decimal EstimatedRentalInsurance => RentPrice * 1.5M;
        /// <summary>
        /// Seguro-fiança, taxa entre 1 e 2 aluguéis. Garantia contra aluguel não pago e danos ao imóvel. Não é reembolsável.
        /// </summary>
        public TaxType RentalInsuranceTaxType { get; set; } = TaxType.Unknown;

        /// <summary>
        /// Caução. Pago no começo do contrato e devolvido no final, se não houver danos ao imóvel.
        /// </summary>
        public decimal EstimatedSecurityDeposit => RentPrice * 1.5M;
        /// <summary>
        /// Caução. Pago no começo do contrato e devolvido no final, se não houver danos ao imóvel.
        /// </summary>
        public TaxType SecurityDepositTaxType { get; set; } = TaxType.Unknown;
        #endregion

        #region Both Rent and Sale attributes
        /// <summary>
        /// Imposto Predial e Territorial Urbano (mensal nesse caso) 
        /// </summary>
        public decimal IPTUMonthly { get; set; } = 0;
        /// <summary>
        /// Imposto Predial e Territorial Urbano (mensal nesse caso) 
        /// </summary>
        public TaxType IPTUTaxType { get; set; } = TaxType.Unknown;
        /// <summary>
        /// Taxa de condomínio (mensal).
        /// </summary>
        public decimal CondominiumFee { get; set; } = 0;
        /// <summary>
        /// Taxa de condomínio (mensal).
        /// </summary>
        public TaxType CondominiumFeeTaxType { get; set; } = TaxType.Unknown;
        #endregion

        public string? Notes { get; set; }
    }
}
