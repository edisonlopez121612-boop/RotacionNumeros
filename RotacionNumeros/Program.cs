using System;

namespace RotacionNumero
{
    /// <summary>
    /// Clase principal de ejecución.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Punto de entrada principal.
        /// </summary>
        static void Main()
        {
            bool BoolContinuar = true;

            while (BoolContinuar)
            {
                int[] ArrNumbers = { 1, 2, 3, 4 };
                int IntRotaciones = ObtenerRotaciones();
                int[] ArrResultado = RotacionDerecha(ArrNumbers, IntRotaciones);
                EntregaResultados(ArrNumbers, IntRotaciones, ArrResultado);
                BoolContinuar = DeseaContinuar();
            }
        }

        /// <summary>
        /// Solicita cantidad de rotaciones.
        /// </summary>
        /// <returns>Valor válido mayor o igual a cero.</returns>
        private static int ObtenerRotaciones()
        {
            while (true)
            {
                Console.WriteLine("Ingrese cantidad de rotaciones:");
                bool BoolEsValido = int.TryParse(Console.ReadLine(), out int IntRotaciones);
                if (BoolEsValido && IntRotaciones >= 0)
                {
                    return IntRotaciones;
                }
                Console.WriteLine("Debe ingresar un valor válido.");
            }
        }

        /// <summary>
        /// Rota un arreglo hacia la derecha.
        /// </summary>
        /// <param name="PrmArrNumeros"> Arreglo a rotar. </param>
        /// <param name="PrmRotaciones"> Cantidad de rotaciones.</param>
        /// <returns>
        /// Nuevo arreglo rotado.
        /// </returns>
        private static int[] RotacionDerecha(int[] PrmArrNumeros, int PrmRotaciones)
        {
            ArgumentNullException.ThrowIfNull(PrmArrNumeros);
            int IntLongitud = PrmArrNumeros.Length;
            if (IntLongitud == 0)
            {
                return [];
            }

            int IntRotacionesReales = PrmRotaciones % IntLongitud;
            int[] ArrResultado = new int[IntLongitud];
            for (int IntIndex = 0; IntIndex < IntLongitud; IntIndex++)
            {
                int IntNuevoIndice = (IntIndex + IntRotacionesReales) % IntLongitud;
                ArrResultado[IntNuevoIndice] = PrmArrNumeros[IntIndex];
            }
            return ArrResultado;
        }

        /// <summary>
        /// Muestra resultado.
        /// </summary>
        private static void EntregaResultados(int[] PrmOriginal, int PrmRotaciones, int[] PrmResultado)
        {
            Console.WriteLine();
            Console.WriteLine($"Arreglo original: {string.Join(", ", PrmOriginal)}");
            Console.WriteLine($"Rotaciones: {PrmRotaciones}");
            Console.WriteLine($"Resultado: {string.Join(", ", PrmResultado)}");
            Console.WriteLine();
        }

        /// <summary>
        /// Pregunta si desea continuar.
        /// </summary>
        /// <returns>
        /// True si continúa.
        /// </returns>
        private static bool DeseaContinuar()
        {
            Console.WriteLine("¿Desea continuar? (S/N)");
            string? StrRespuesta = Console.ReadLine();
            return StrRespuesta != null && StrRespuesta.Trim().Equals("S", StringComparison.OrdinalIgnoreCase);
        }
    }
}