namespace Dsw2026Ej8.Ejercicio05
{
    public class WholesaleSale : Sale
    {
        public WholesaleSale(int cantidad, decimal precio) : base(cantidad, precio) { }
        public override decimal CalculateTotal()
        {
            return base.CalculateTotal() * (decimal)0.90;
        }
    }
}
