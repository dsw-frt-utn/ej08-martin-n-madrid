namespace Dsw2026Ej8.Ejercicio06
{
    public static class Extensions
    {
        public static string ToProductCode(this string code)
        {
            if (code != null)
            {
                code = code.Trim().ToUpper().Replace(" ","-");
                return code;
            }
            else
            {
                return "SIN-CODIGO";
            }
        }
    }
}
