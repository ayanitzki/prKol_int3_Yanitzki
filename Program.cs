using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace prKol_ind3_Yanitzki
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n1. Добавить адрес| 2. Показать адресы | 3. Изменить адрес | 4. Удалить адрес | 0. Выход");
                var choice = Console.ReadLine();

                if (choice == "1")
                {
                    Addres addres = new Addres();
                    Console.WriteLine("Введите город");
                    addres.GetCity = Console.ReadLine();
                    Console.WriteLine("Введите улицу");
                    addres.GetStreet = Console.ReadLine();
                    Console.WriteLine("Введите номер дома");
                    addres.GetHouse = Convert.ToInt32(Console.ReadLine());
                    Addres.AddresList.Add(addres);
                }
                else if (choice == "2")
                {
                    Addres.AddresList.Select((a, i) => $"{i}: {a}").ToList().ForEach(Console.WriteLine);
                }
                else if (choice == "3" && Addres.AddresList.Any())
                {
                    Console.WriteLine("Введите новые данные адреса");
                    Console.WriteLine("Введите город");
                    string c = Console.ReadLine();
                    Console.WriteLine("Введите улицу");
                    string s = Console.ReadLine();
                    Console.WriteLine("Введите номер дома");
                    int h = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Введите индекс адреса который хотите изменить");
                    int ind = Convert.ToInt32(Console.ReadLine());
                    Addres.AddresList[ind].UpdateAddress(c, s, h);
                }
                else if (choice == "4" && Addres.AddresList.Any())
                {
                    Console.WriteLine("Введите индекс адреса который хотите удалить");
                    int ind = Convert.ToInt32(Console.ReadLine());
                    Addres.AddresList[ind].DeleteObject(ind);
                }
                else if (choice == "0") break;
            }
        }
    }
}
