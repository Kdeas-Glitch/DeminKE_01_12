using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.Loader;
using System.Text;
using System.Threading.Tasks;

namespace DeminKE_01_12
{
    public class TagsHouses
    {
        public string addres;
        public double price;
        public double S;
        public double Q=0;

        private static List<TagsHouses> list = new List<TagsHouses>();//статичный список объектов
        public static List<TagsHouses> GetList()//получение списка
        {
            return list;
        }
        public static void RemoveAt(int id)//метод удаления элемента списка
        {
            try
            {
                list.RemoveAt(id);
            }
            catch
            {
                return;
            }
        }
        public static void ClearList()//очищение списка
        {
            list.Clear();
        }

        public static void RemoveAt(int[] ids)//метод удаления множества объектов
        {
            Array.Sort(ids);
            for (int i = ids.Length - 1; i >= 0; i--)
            {
                try
                {

                    list.RemoveAt(ids[i]);
                }
                catch
                {
                }
            }
        }


        public bool add()//метод добавление объектов в список
        {
            if (isValid())
            {
                list.Add(this);
                return true;
            }
            return false;
        }
        public TagsHouses(string _adres, double price, double S)//конструктор класса
        {
            addres = _adres;
            this.price = price;
            this.S = S;
            GetQ();
        }
        public double GetQ()//счёт переменной Q если объет правильный
        {
            if (isValid())
            {
                Q = S * price * 0.1;
            }
            return Q;
        }
        public bool isValid()//проверка объекта на корректность данных
        {
            if (!string.IsNullOrEmpty(addres) && price > 0 && S > 0)
            {
                return true;
            }
            return false;
        }
        public string GetInfo()//получение информации об объекте
        {
            return addres + ": цена за метр=" + price + " площадь" + S + " Q=" + GetQ();
        }

        public static double CountMiddleQ()//счёт среднего значения переменной Q в  списке
        {
            double sum = 0;
            foreach (var tag in list)
            {
                if(!(tag is TagsHouseU))
                {
                    sum += tag.GetQ();
                }
            }
            return sum/list.Count;
        }
    }
}
