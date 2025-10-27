using System;

namespace Exercicis
{
    class Program
    {
        public static void Main()
        {
            int num;
            string entrada;

            const string MsgEntrada = "Diu un nombre, et dire si es natural: ";
            const string MsgCo = " es un nom natural, efectivament.";
            const string MsgNo = " no es un nom natural, muy mal.";



            do
            {
                Console.Write(MsgEntrada);
                entrada = Console.ReadLine();
            } while (!int.TryParse(entrada, out num));

            if (num >= 0)
            {
                Console.WriteLine(num + MsgCo);
            }else
            {
                Console.WriteLine(num + MsgNo);
            }
        }
    }
}
