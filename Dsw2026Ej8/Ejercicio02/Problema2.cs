namespace Dsw2026Ej8.Ejercicio02
{
    public class Problema2
    {
        public string CrearResumenVenta(long productCode, string productDescription, int quantity, decimal unitPrice)
        {
            decimal precioTotal = quantity > 0 ? quantity * unitPrice : 0;
            var producto = new { Code = productCode, Description = productDescription, Quantity = quantity, Total = precioTotal };

            return $"{producto.Code}-{producto.Description}-{producto.Total}";
        }
    }
}
