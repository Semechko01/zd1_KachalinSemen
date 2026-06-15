using System;
namespace zd1_KachalinSemen
{
    class Cat
    {
        
        private string name;
        private double ves;
        public double Ves { 
            get { return ves; } 
            set { 
                if(value <= 0 || value > 20) //Проверяем вес кота на адекватность
                {
                    Console.WriteLine("Такого веса быть не может");
                }
                else
                {
                    ves = value;
                }
            } 
        }
        public string Name { 
            get { return name; } 
            set 
            {
                bool OnlyLetter = true;
                foreach (var chars in value) //Проверяем что имя кота имеет только буквы
                {
                    if (!Char.IsLetter(chars))
                    {
                        OnlyLetter = false;
                        break;
                    }
                }
                if (OnlyLetter)
                    name = value;
                else
                    Console.WriteLine($"{value} - неправильное имя");
            }
        }
        public Cat(string catName,double catVes)
        {
            Name = catName;
            Ves = catVes;
        }
        public void Meow()
        {
            Console.WriteLine($"{name}: МЯУ!!!!");
        }
    }
}
