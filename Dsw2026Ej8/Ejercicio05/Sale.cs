namespace Dsw2026Ej8.Ejercicio05
{
    public class Sale
    {
        protected int cantidad;
        protected decimal precio;

        public Sale(int cantidad, decimal precio)
        {
            this.cantidad = cantidad;
            this.precio = precio;
        }
        public virtual decimal CalculateTotal()
        {
            return cantidad * precio;
        }
    }
}
