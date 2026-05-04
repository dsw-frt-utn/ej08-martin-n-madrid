namespace Dsw2026Ej8.Ejercicio03
{
    public class Problema3
    {
        public string CompararCopias(int originalValue, Product product)
        {
            var valueCopia = originalValue;
            valueCopia++;

            var productoLocal = product;

            productoLocal.setDescription("Nueva descripcion");



            return $"{originalValue}-{valueCopia}-{productoLocal.getDescription()}";
        }
    }
}
