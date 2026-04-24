using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeminKE_01_12
{
    public class TagsHouseU:TagsHouses
    {
        public double P;
        public double Qp=0;

        public TagsHouseU(string adres,double price,double s,double P):base(adres,price,s)        {//конструктор класса
            this.P = P;
            Q = S * price * 0.1;
        }

        public bool isValid()//проверка на праильно объектов
        {
            if (!string.IsNullOrEmpty(addres) && price > 0 && S > 0&&P>=0.2&&P<=0.5)
            {
                return true;
            }
            return false;
        }

        public new double GetQ()//функция счёта переменной Qp
        {
            if (isValid())
            {
                Q = S * price * 0.1;
                if (S > 200)
                {
                    Qp = Q * P * 2;
                }
                if (S > 500)
                {
                    Qp = Q * P * 4;
                }
            }
            return Qp;
        }

        public string GetInfo()//Получение информации об объекте
        {
            return addres + ": цена за метр=" + price + " площадь"+ " налог на роскошь="+P + S + " Qp=" + GetQ();
        }
    }
}
