namespace Dsw2026Ej8.Ejercicio04
{
    public class Problema4
    {
        public double CalcularPromedio(int? nota1, int? nota2, int? nota3)
        {
            int acumulador = 0;
            int contador = 0;
            double promedio = 0.0;

            if (nota1.HasValue && nota1.Value >= 0 && nota1.Value <= 10)
            {
                acumulador += nota1.Value;
                contador++;
            }
            if (nota2.HasValue && nota2.Value >= 0 && nota2.Value <= 10)
            {
                acumulador += nota2.Value;
                contador++;
            }
            if (nota3.HasValue && nota3.Value >= 0 && nota3.Value <= 10)
            {
                acumulador += nota3.Value;
                contador++;
            }

            if(contador != 0)
            {
                promedio = (double)acumulador / contador;
            }
            return promedio;
        }
    }
}
