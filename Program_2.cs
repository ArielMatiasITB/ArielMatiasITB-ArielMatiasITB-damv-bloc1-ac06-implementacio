using System;

namespace Exercicis
{
    class Program
    {
        public static void Main()
        {
            int num;
            string entrada;

            const string MsgEntrada = "Diu un nombre, per veure si esta dins del interval (5, 50): ";
            const string MsgCo = " Es troba dins del interval(5, 50) ";
            const string MsgNo = " No es troba dins del interval. (5, 50) ";



            do
            {
                Console.Write(MsgEntrada);
                entrada = Console.ReadLine();
            } while (!int.TryParse(entrada, out num));

            if (num > 5 && num < 50 )
            {
                Console.WriteLine(num + MsgCo);
            }
            else
            {
                Console.WriteLine(num + MsgNo);
            }
        }
    }
}