using DeminKE_01_12;
namespace Test_DeminKE_01_12
{
    public class TagsHousesUTests
    {
        [Fact]
        public void TestCreateTagsURihgt()//Создание правильного объекта наследника
        {
            string addres = "адрес";
            double price = 100;
            double S = 100;
            double P = 0.2;
            TagsHouseU tags = new TagsHouseU(addres, price, S,P);
            Assert.True(tags.isValid());
        }
        [Fact]
        public void TestCreateTagsURihgtGranP()//Создание правильного объекта наследника Р граничная
        {
            string addres = "адрес";
            double price = 100;
            double S = 100;
            double P = 0.5;
            TagsHouseU tags = new TagsHouseU(addres, price, S, P);
            Assert.True(tags.isValid());
        }
        [Fact]
        public void TestCreateTagsUNotRihgtName()//Создание не правильного объекта наследника пустое имя
        {
            string addres = "";
            double price = 100;
            double S = 100;
            double P = 0.2;
            TagsHouseU tags = new TagsHouseU(addres, price, S, P);
            Assert.False(tags.isValid());
        }
        [Fact]
        public void TestCreateTagsNotRihgtPrice()//Создание не правильного объекта наследника отрицательная цена
        {
            string addres = "адрес";
            double price = -100;
            double S = 100;
            double P = 0.2;
            TagsHouseU tags = new TagsHouseU(addres, price, S, P);
            Assert.False(tags.isValid());
        }
        [Fact]
        public void TestCreateTagsNotRihgtPriceisZero()//Создание не правильного объекта наследника нулевая цена
        {
            string addres = "адрес";
            double price = 0;
            double S = 100;
            double P = 0.2;
            TagsHouseU tags = new TagsHouseU(addres, price, S, P);
            Assert.False(tags.isValid());
        }
        [Fact]
        public void TestCreateTagsNotRihgtS()//Создание не правильного объекта наследника отрицательная площадь
        {
            string addres = "адрес";
            double price = 100;
            double S = -100;
            double P = 0.2;
            TagsHouseU tags = new TagsHouseU(addres, price, S, P);
            Assert.False(tags.isValid());
        }
        [Fact]
        public void TestCreateTagsNotRihgtSisZero()//Создание не правильного объекта наследника нулевая площадь
        {
            string addres = "адрес";
            double price = 100;
            double S = 0;
            double P = 0.2;
            TagsHouseU tags = new TagsHouseU(addres, price, S, P);
            Assert.False(tags.isValid());
        }
        [Fact]
        public void TestCreateTagsNotRihgtP()//Создание не правильного объекта наследника неправльно маленький налог на роскошь
        {
            string addres = "адрес";
            double price = 100;
            double S = 0;
            double P = 0.1;
            TagsHouseU tags = new TagsHouseU(addres, price, S, P);
            Assert.False(tags.isValid());
        }
        [Fact]
        public void TestCreateTagsNotRihgtPisHigher()//Создание не правильного объекта наследника неправильно высокий налог на роскошь
        {
            string addres = "адрес";
            double price = 100;
            double S = 0;
            double P = 0.6;
            TagsHouseU tags = new TagsHouseU(addres, price, S, P);
            Assert.False(tags.isValid());
        }

        [Fact]
        public void TestCountQpRihgtObjectNotHigher200()//Проверка счёта функции Qp когда площадь не больше 200
        {
            string addres = "адрес";
            double price = 100;
            double S = 200;
            double P = 0.2;
            double qp = 0;
            TagsHouseU tags = new TagsHouseU(addres, price, S, P);
            Assert.Equal(qp,tags.GetQ());
        }
        [Fact]
        public void TestCountQpRihgtObjectHigher200()//Проверка счёта функции Qp когда площадь больше 200
        {
            string addres = "адрес";
            double price = 100;
            double S = 201;
            double P = 0.2;
            TagsHouseU tags = new TagsHouseU(addres, price, S, P);
            double qp = tags.Q*P*2;
            Assert.Equal(qp, tags.GetQ());
        }
        [Fact]
        public void TestCountQpRihgtObjectHigher500()//Проверка счёта функции Qp когда площадь больше 500
        {
            string addres = "адрес";
            double price = 100;
            double S = 501;
            double P = 0.4;
            TagsHouseU tags = new TagsHouseU(addres, price, S, P);
            double qp = tags.Q * P * 4;
            Assert.Equal(qp, tags.GetQ());
        }
        [Fact]
        public void TestCountQpRihgtObjectNotHigher500()//Проверка счёта функции Qp когда площадь не больше 500
        {
            string addres = "адрес";
            double price = 100;
            double S = 500;
            double P = 0.2;
            TagsHouseU tags = new TagsHouseU(addres, price, S, P);
            double qp = tags.Q * P * 2;
            Assert.Equal(qp, tags.GetQ());
        }
        
    }
}