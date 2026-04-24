using DeminKE_01_12;

using System.Runtime.ConstrainedExecution;
using System.Security.Claims;

TagsHouses tags1 = new TagsHouses("Адрес 1", 100, 120);
TagsHouses tags2 = new TagsHouses("Адрес 2", 50, 100);
TagsHouses tags3 = new TagsHouses("Адрес 3", 400, 153);
tags1.add();
tags2.add();
tags3.add();

while (true)
{
    int id = 0;
    foreach(var item in TagsHouses.GetList())
    { 
        Console.WriteLine(id+": "+item.GetInfo());
        id++;
    }
    Console.WriteLine("S-Добавить элемент Базового класса");
    Console.WriteLine("D-Добавить элемент класса наследника");
    Console.WriteLine("DEL-Удалить элемент(ы)");
    Console.WriteLine("Q-Посчитать среднее Q базовых элементов классов");
    
    string command = Console.ReadLine();
    if (command == "S")
    {
        try
        {
            Console.WriteLine("Введите адрес:");
            string addres = Console.ReadLine();
            Console.WriteLine("Введите цену за метр:");
            double price = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите площаь:");
            double S = Convert.ToDouble(Console.ReadLine());
            TagsHouses tags = new TagsHouses(addres, price, S);
            if (tags.add())
            {
                Console.WriteLine("Успешно добавлено в список");
            }
            else
            {
                Console.WriteLine("Имеются не валидыные данные не добавлено в список");
            }
        }
        catch
        {
            Console.WriteLine("Введены неверные данные");
        }
    }
    if (command == "D")
    {
        try
        {
            Console.WriteLine("Введите адрес:");
            string addres = Console.ReadLine();
            Console.WriteLine("Введите цену за метр:");
            double price = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите площаь:");
            double S = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите налог на роскошь(с запятой):");
            double P = Convert.ToDouble(Console.ReadLine());
            TagsHouseU tags = new TagsHouseU(addres, price, S,P);
            if (tags.add())
            {
                Console.WriteLine("Успешно добавлено в список");
            }
            else
            {
                Console.WriteLine("Имеются не валидыные данные не добавлено в список");
            }
        }
        catch
        {
            Console.WriteLine("Введены неверные данные");
        }
    }
    if (command == "DEL")
    {
        try
        {
            bool right=true;
            Console.WriteLine("Введите кол-во:");
            int count = Convert.ToInt32(Console.ReadLine());
            int[] ids = new int[count];
            for (int i = 0; i < count; i++)
                ids[i] = -1;
            for(int i = 0; i < count; i++)
            {
                
                Console.WriteLine("Введите id:");
                string idstr = Console.ReadLine();
                if (ids.Contains(Convert.ToInt32(idstr)))
                {
                    Console.WriteLine("Уже Ввели этот id");
                    right = false;
                    break;
                }
                else
                ids[i] = Convert.ToInt32(idstr);
                if (ids[i] < 0 || ids[i]>TagsHouses.GetList().Count)
                {
                    right = false;
                }
            }
            if (right)
            {
                if (ids.Length == 1)
                {
                    TagsHouses.RemoveAt(ids[0]);
                    Console.WriteLine("Удалено");
                }
                else
                {
                    if (ids.Length > 1)
                    {
                        TagsHouses.RemoveAt(ids);
                        Console.WriteLine("Удалены");
                    }
                }
            }
            else
            {
                Console.WriteLine("Введены  неверные данные");
            }
        }
        catch
        {
            Console.WriteLine("Введены неверные данные");
        }
    }
    if (command == "Q")
    {
        if (TagsHouses.GetList().Count > 0)
        {
            Console.WriteLine(TagsHouses.CountMiddleQ().ToString());
        }
        else
        {
            Console.WriteLine("Список пуст");
        }
    }
}