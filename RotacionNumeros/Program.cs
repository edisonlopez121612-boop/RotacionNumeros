namespace RotacionesNumero
{
    public static class ArrayHelper
    {
        /// <summary>
        /// Rota un arreglo hacia la derecha m posiciones.
        /// </summary>
        public static int[] RotacionDerecha(int[] PrmArrNumeros, int PrmRotaciones)
        {
            ArgumentNullException.ThrowIfNull(PrmArrNumeros);
            int IntLongitud = PrmArrNumeros.Length;
            if (IntLongitud == 0 || PrmRotaciones == 0)
                return PrmArrNumeros;

            PrmRotaciones %= IntLongitud;
            int[] ArrResultado = new int[IntLongitud];

            for (int IntIndice = 0; IntIndice < IntLongitud; IntIndice++)
                ArrResultado[(IntIndice + PrmRotaciones) % IntLongitud] = PrmArrNumeros[IntIndice];
            return ArrResultado;
        }
    }

    internal class Program
    {
        static void Main()
        {
            int[] ArrNumeros = { 1, 2, 3, 4 };
            int IntRotaciones = 2;
            int[] ArrResultado = ArrayHelper.RotacionDerecha(ArrNumeros, IntRotaciones);
            Console.WriteLine($"Resultado: {string.Join(", ", ArrResultado)}");
        }
    }
}