using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Давайте сыграем в игру 'Угадай число'");
            Console.ReadKey();
            Console.WriteLine("Введите свою догадку:");
            int otvet = 1;
            int chislo;
            int globalOtvet = -1;
            while (globalOtvet != 0)
            {
                Random r = new Random();
                chislo = r.Next(1, 10);
                while (otvet != chislo)
                {
                    otvet = Convert.ToInt32(Console.ReadLine());
                    if (otvet < chislo)
                    {
                        if (chislo - otvet >= 4)
                        {
                            Console.WriteLine("Холодно");
                        }

                        if ((chislo - otvet >= 2) && (chislo - otvet < 4))
                        {
                            Console.WriteLine("Тепло");
                        }

                        if (chislo - otvet < 2)
                        {
                            Console.WriteLine("Горячо");
                        }
                    }
                    else if (otvet > chislo)
                    {
                        if (otvet - chislo >= 4)
                        {
                            Console.WriteLine("Холодно");
                        }

                        if ((otvet - chislo >= 2) && (otvet - chislo < 4))
                        {
                            Console.WriteLine("Тепло");
                        }

                        if (otvet - chislo < 2)
                        {
                            Console.WriteLine("Горячо");
                        }
                    }
                }
                Console.WriteLine("Ты угадал! Мое число " + chislo);
                Console.WriteLine("Сыграем ещё? 1 - Да 0 - Нет");
                globalOtvet = Convert.ToInt32(Console.ReadLine());
                if (globalOtvet != 0)
                {
                    Console.WriteLine("Я загадал новое число, отгадывай");
                }
               
            }
        }
    }
}
