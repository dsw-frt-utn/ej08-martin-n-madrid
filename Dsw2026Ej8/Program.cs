using Dsw2026Ej8.Ejercicio01;
using Dsw2026Ej8.Ejercicio02;
using Dsw2026Ej8.Ejercicio04;
using Dsw2026Ej8.Ejercicio05;
using Dsw2026Ej8.Ejercicio06;

namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*var prueba = new ProductHelper();

            long codigo = 123456789;
            string descripcion = "Teclado Mecánico";
            decimal precio = 55000.75m;

            string etiqueta = prueba.ObtenerEtiquetaProducto(codigo, descripcion, precio);

            Console.WriteLine("--- Problema 1 ---");
            Console.WriteLine(etiqueta);*/

            /*var prueba2 = new Problema2();
            Console.WriteLine("--- Problema 2 ---");
            Console.WriteLine(prueba2.CrearResumenVenta(101, "Monitor Gamer", 2, 1500));
            Console.WriteLine(prueba2.CrearResumenVenta(102, "Mouse", 0, 500));*/


            /*var prueba3 = new Problema3();
            var producto = new Product();
            producto.setDescription("Original");

            int numero = 10;

            string resultado = prueba3.CompararCopias(numero, producto);

            Console.WriteLine("--- Problema 3 ---");
            Console.WriteLine($"Resultado método: {resultado}");
            Console.WriteLine($"Numero: {numero}");
            Console.WriteLine($"Descripcion de proucto: {producto.getDescription()}");*/

            /*var prueba4 = new Problema4();
            Console.WriteLine(prueba4.CalcularPromedio(10, 5, null));
            Console.WriteLine(prueba4.CalcularPromedio(null, 5, null));
            Console.WriteLine(prueba4.CalcularPromedio(null, null, null));*/

            /*var prueba5 = new Problema5();

            Sale calculo1 = new RetailSale(10, 100);
            Sale calculo2 = new WholesaleSale(10, 100);

            Console.WriteLine(prueba5.ObtenerImporteFinal(calculo1));
            Console.WriteLine(prueba5.ObtenerImporteFinal(calculo2));*/

            var prueba6 = new Problema6();
            Console.WriteLine(prueba6.NormalizarCodigoProducto(" ab 123 x "));
        }
    }
}
