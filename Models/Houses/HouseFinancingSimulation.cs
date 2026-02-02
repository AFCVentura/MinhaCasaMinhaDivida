namespace MinhaCasaMinhaDivida.Models.Houses
{
    public enum AmortizationSystem
    {
        SAC = 1, // Amortização Constante, Juros decrescentes, parcelas decrescentes. Melhor
        PRICE = 2 // Amortização Crescente, Juros decrescentes, parcelas fixas. Pior
    }

    public enum FinancingProgram
    {
        MinhaCasaMinhaVida = 1, // Melhor, mas renda até 12.000 e imóvel até 500.000
        SbpeRelacionamento = 2,
        SbpeImovelVinculado = 3 // Melhor que o anterior, apenas para imóveis vinculados à Caixa
    }

    public class HouseFinancingSimulation
    {
        public int Id { get; set; }
        public int HouseId { get; set; }
        public House House { get; set; }

        public FinancingProgram Program { get; set; }

        // Datas / rastreabilidade
        public DateTime SimulatedAt { get; set; }

        // Observação livre (ex: "Simulado no site da Caixa em jan/2026")
        public string? Notes { get; set; }

        // Valores por sistema
        public FinancingAmortizationSimulation SAC { get; set; }
        public FinancingAmortizationSimulation PRICE { get; set; }
    }
}
