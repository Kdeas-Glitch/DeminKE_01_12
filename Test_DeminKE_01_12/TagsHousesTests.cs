using DeminKE_01_12;
namespace Test_DeminKE_01_12
{
    public class TagsHousesTests
    {
        [Fact]
        public void TestCreateTagsRihgt()//создание правильного объекта
        {
            string addres = "адрес";
            double price = 100;
            double S = 100;
            TagsHouses tags = new TagsHouses(addres, price, S);
            Assert.True(tags.isValid());
        }
        [Fact]
        public void TestCreateTagsRihgtGranPrice()//создание правильного объекта граничкная цена
        {
            string addres = "адрес";
            double price = 1;
            double S = 100;
            TagsHouses tags = new TagsHouses(addres, price, S);
            Assert.True(tags.isValid());
        }
        [Fact]
        public void TestCreateTagsRihgtGranS()//создание правильного объекта граничкная S
        {
            string addres = "адрес";
            double price = 100;
            double S = 1;
            TagsHouses tags = new TagsHouses(addres, price, S);
            Assert.True(tags.isValid());
        }
        [Fact]
        public void TestCreateTagsNotRihgtName()//создание не правильного объекта пустое имя
        {
            string addres = "";
            double price = 100;
            double S = 100;
            TagsHouses tags = new TagsHouses(addres, price, S);
            Assert.False(tags.isValid());
        }
        [Fact]
        public void TestCreateTagsNotRihgtPrice()//создание не правильного объекта отрицательная цена
        {
            string addres = "адрес";
            double price = -100;
            double S = 100;
            TagsHouses tags = new TagsHouses(addres, price, S);
            Assert.False(tags.isValid());
        }
        [Fact]
        public void TestCreateTagsNotRihgtPriceisZero()//создание ен правильного объекта цена нулевая
        {
            string addres = "адрес";
            double price = 0;
            double S = 100;
            TagsHouses tags = new TagsHouses(addres, price, S);
            Assert.False(tags.isValid());
        }
        [Fact]
        public void TestCreateTagsNotRihgtS()//создание не правильного объекта не отрицательная площадь
        {
            string addres = "адрес";
            double price = 100;
            double S = -100;
            TagsHouses tags = new TagsHouses(addres, price, S);
            Assert.False(tags.isValid());
        }
        [Fact]
        public void TestCreateTagsNotRihgtSisZero()//создание не правильного объекта нулевая площадь
        {
            string addres = "адрес";
            double price = 100;
            double S = 0;
            TagsHouses tags = new TagsHouses(addres, price, S);
            Assert.False(tags.isValid());
        }


        [Fact]
        public void TestCreateTagsAddingRihgtObject()//создание правильного объекта и добавление его в список
        {
            string addres = "адрес";
            double price = 100;
            double S = 100;
            TagsHouses tags = new TagsHouses(addres, price, S);
            Assert.True(tags.add());
        }
        [Fact]
        public void TestCreateTagsAddingNotRihgtObject()//создание не правильного объекта и попытка добавить его в список
        {
            string addres = "";
            double price = 100;
            double S = 100;
            TagsHouses tags = new TagsHouses(addres, price, S);
            Assert.False(tags.add());
        }

        [Fact]
        public void TestCountQRihgtObject()//Проверка правильности счёта пременной Q
        {
            string addres = "адрес";
            double price = 100;
            double S = 100;
            double Q = S * price * 0.1;
            TagsHouses tags = new TagsHouses(addres, price, S);
            Assert.Equal(Q, tags.Q);
        }
        [Fact]
        public void TestCountQNotRihgtObject()//Проверка правильности счёта пременной Q когда объект не правильный
        {
            string addres = "адрес";
            double price = 100;
            double S = -100;
            double Q = 0;
            TagsHouses tags = new TagsHouses(addres, price, S);
            Assert.Equal(Q, tags.Q);
        }

        [Fact]
        public void TestCountMiddeQ()//Проверка правильности счёта среднего значения пременных Q в списке
        {
            Thread.Sleep(20);
            TagsHouses.ClearList();
            string addres = "адрес";
            double price = 100;
            double S = 100;
            double S1 = 101;
            double S2 = 102;
            TagsHouses tags = new TagsHouses(addres, price, S);
            TagsHouses tags1 = new TagsHouses(addres, price, S1);
            TagsHouses tags2 = new TagsHouses(addres, price, S2);
            tags.add();
            tags1.add();
            tags2.add();
            double middleq = (tags.GetQ() + tags1.GetQ() + tags2.GetQ())/3; 
            Assert.Equal(middleq, TagsHouses.CountMiddleQ());
        }
    }
}