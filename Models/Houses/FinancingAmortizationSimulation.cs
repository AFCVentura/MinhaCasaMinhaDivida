namespace MinhaCasaMinhaDivida.Models.Houses
{
    public class FinancingAmortizationSimulation
    {
        public int Id { get; set; }
        public AmortizationSystem System { get; set; }

        public decimal FirstInstallment { get; set; }
        public decimal LastInstallment { get; set; }
        public int InstallmentCount { get; set; }
        public decimal DownPayment { get; set; }
        public decimal InterestRate { get; set; } // % a.a.
        public HouseFinancingSimulation HouseFinancingSimulation { get; set; }
        public int HouseFinancingSimulationId { get; set; }
    }
}