using System.Diagnostics.Contracts;
using System.Threading;

namespace Cronometro
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.Clear();
            Console.WriteLine("Cronometro");
            Console.WriteLine("----------");
            Console.WriteLine("");
            Menu();
        }
        static void Menu()
        {
            Console.WriteLine("Escolha a medida do tempo");
            Console.WriteLine("------------------------");
            Console.WriteLine("S = Segundos => 10s = 10 segundos");
            Console.WriteLine("M = Minutos => 1m = 1 minuto");
            Console.WriteLine("0 = Sair");
            Console.WriteLine("");

            //poderia ter usado Substring para pegar a ultima letra
            //exemplo: 
            // string medida = Console.ReadLine()!.ToLower();
            // char type = medida.Substring(medida.Length - 1, 1);
            // int time = int.Parse(medida.Substring(0, medida.Length - 1


            //.ToLower() converte tudo para minusculo
            // O "!" é para dizer que nunca vai ser nulo
            string medida = Console.ReadLine()!.ToLower();

            if (medida != "s" && medida != "m" && medida != "0")
            {
                Console.WriteLine("Medida invalida");
                Console.WriteLine("Voltando ao menu...");
                Thread.Sleep(2000);
                Console.Clear();
                Menu();
            }

            if (medida == "0")
            {
                Console.WriteLine("Saindo...");
                Thread.Sleep(2000);
                System.Environment.Exit(0);
            }

            Console.Clear();
            Console.WriteLine("Quanto tempo deseja contar?");
            // O "!" é para dizer que nunca vai ser nulo
            string entrada = Console.ReadLine()!;
            
            //int.TryParse tenta converter a string em int, se conseguir retorna true, se não false
            //se o int for menor ou igual a 0, também é inválido
            if (!int.TryParse(entrada, out int time) || time <= 0)
            {
                Console.WriteLine("Tempo invalido, precisa ser maior que 0 e não ter pontos, virgulas ou letras");
                Console.WriteLine("Voltando ao menu...");
                Thread.Sleep(5000);
                Console.Clear();
                Menu();
            }

            if (medida == "s")
            {
                PreStart(time);
            }
            else if (medida == "m")
            {
                PreStart(time * 60);
            }

        }

        static void PreStart(int time)
        {
            Console.Clear();
            Console.WriteLine("Preparar...");
            Thread.Sleep(1000);
            Console.WriteLine("Apontar...");
            Thread.Sleep(1000);
            Console.WriteLine("Vai!!!");
            Thread.Sleep(2500);
            
            Start(time);
        }

        static void Start(int time)
        {

            int currentTime = 0;

            while (currentTime != time)
            {
                Console.Clear();

                currentTime++;
                Console.WriteLine(currentTime);

                // Delay de 1 segundo
                Thread.Sleep(1000);
            }

            Console.Clear();
            Console.WriteLine("Cronometro finalizado!");

            Thread.Sleep(2000);
            Menu();
        }



    }
}