namespace Dsw2026Ej8.Ejercicio01
{
    public partial class ProductHelper
    {
        public string ObtenerEtiquetaProducto(long code, string description, decimal price)
        {
            return $"[{code}] {description} {guion} {price:C}";
        }
    }
}
