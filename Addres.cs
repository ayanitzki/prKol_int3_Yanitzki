using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prKol_ind3_Yanitzki
{
    public class Addres
    {
        static public List<Addres> AddresList = new List<Addres>();

        string City;
        string Street;
        int House;

        public string GetCity { get => City; set => City = value; }
        public string GetStreet { get => Street; set => Street= value; }
        public int GetHouse { get => House; set => House = value; }

        public void UpdateAddress(string newCity, string newStreet, int newHouse)
        {
            GetCity = newCity;
            GetStreet = newStreet;
            GetHouse = newHouse;
            Console.WriteLine("Данные адреса успешно обновлены.");
        }

        public void DeleteObject(int ind)
        {
            Addres.AddresList.RemoveAt(ind);
        }
        public override string ToString()
        {
            return $"г. {City}, ул. {Street}, д. {House}";
        }
    }
}
