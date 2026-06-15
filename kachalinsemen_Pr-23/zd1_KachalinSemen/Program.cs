using System;
using System.Collections.Generic;
namespace zd1_KachalinSemen
{
    class Program
    {
       
        static void Main(string[] args)
        {
            List<Cat> Cats = new List<Cat>();
            while (true)
            {
                try
                {


                    Console.Clear();
                    Console.WriteLine("1.Создать новых котов\n2. Вывезти информацию о всех котах\n3. Изменить данные для определеного кота");
                    int numTrue = Convert.ToInt32(Console.ReadLine());
                    if (numTrue == 1)
                    {
                        Console.WriteLine("Сколько хотите создать котов: ");
                        int NumsCats = Convert.ToInt32(Console.ReadLine()); //Запрашиваем количество котов у пользователя
                        for (int i = 0; i < NumsCats; i++)
                        {
                            try
                            {
                                Console.WriteLine($"---{i + 1} Кот---");
                                string name = "";
                                while (true)
                                {
                                    Console.WriteLine("Введите имя коту: ");
                                    name = Console.ReadLine();
                                    bool OnlyGit = true;
                                    foreach (var chars in name) //Проверяем что имя кота имеет только буквы
                                    {
                                        if (!Char.IsLetter(chars))
                                        {
                                            OnlyGit = false;
                                            break;
                                        }
                                    }
                                    if (OnlyGit)
                                        break;
                                    else
                                        Console.WriteLine("Нельзя такое имя");
                                }
                                double ves = 0;
                                while (true)
                                {
                                    try
                                    {
                                        Console.WriteLine("Введите вес кота (кг): ");
                                        ves = Convert.ToDouble(Console.ReadLine()); //Собираем информацию у коте
                                        if (ves <= 0 || ves > 20) //Проверяем вес кота на адекватность
                                        {
                                            Console.WriteLine("Такого веса быть не может");
                                            continue;
                                        }
                                        break;
                                    }
                                    catch
                                    {
                                        Console.WriteLine("Не тот тип данных");
                                    }
                                }
                                Cat cat = new Cat(name, ves);  //Создаем кота
                                Cats.Add(cat); //Добавляем кота в List к другим котам
                            }
                            catch
                            {
                                Console.WriteLine("Не тот тип данных");
                                i--;
                            }
                        }
                    }
                    else if (numTrue == 2)
                    {
                        foreach (var cat in Cats) //Выводим информацию о котах
                        {
                            Console.WriteLine($"Имя: {cat.Name} | Вес: {cat.Ves}");
                            cat.Meow();
                        }
                        Console.ReadKey();
                    }
                    else if (numTrue == 3)
                    {
                        Console.WriteLine("-----Начало------");
                        for (int i = 0; i < Cats.Count; i++)//Выводим информацию о котах
                        {
                            Console.WriteLine($"{i+1}. Имя: {Cats[i].Name} | Вес: {Cats[i].Ves}");
                        }
                        Console.WriteLine("-----Конец------");
                        int NumCat = 0;
                        while (true)
                        {
                            Console.WriteLine("Введите номер кота данные которого хотите поменять: ");
                            NumCat = Convert.ToInt32(Console.ReadLine());
                            if (NumCat < 1 || NumCat > Cats.Count)
                            {
                                Console.WriteLine("Такого кота нету");
                                continue;
                            }
                            break;
                        }
                        Cat catChange = Cats[NumCat - 1];
                        while (true)
                        {
                            Console.WriteLine("Что изменить: \n1. Имя\n2. Вес");
                            int nums = Convert.ToInt32(Console.ReadLine());
                            if (nums == 1)
                            {
                                while (true)
                                {
                                    Console.WriteLine("Введите новое имя: ");
                                    string name = Console.ReadLine();
                                    bool OnlyGit = true;
                                    foreach (var chars in name) //Проверяем что имя кота имеет только буквы
                                    {
                                        if (!Char.IsLetter(chars))
                                        {
                                            OnlyGit = false;
                                            break;
                                        }
                                    }
                                    if (OnlyGit)
                                    {
                                        catChange.Name = name;
                                        break;
                                    }
                                    else
                                        Console.WriteLine("Нельзя такое имя");
                                }
                            }
                            else if (nums == 2)
                            {
                                while (true)
                                {
                                    try
                                    {
                                        Console.WriteLine("Введите новый вес (кг): ");
                                        double ves = Convert.ToDouble(Console.ReadLine()); //Собираем информацию у коте
                                        if (ves <= 0 || ves > 20) //Проверяем вес кота на адекватность
                                        {
                                            Console.WriteLine("Такого веса быть не может");
                                            continue;
                                        }
                                        catChange.Ves = ves;
                                        break;
                                    }
                                    catch
                                    {
                                        Console.WriteLine("Не тот тип данных");
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("Такого выбора нету");
                                continue;
                            }
                            break;
                        }
                    }
                }
                catch
                {
                    Console.WriteLine("Не тот тип данных");
                    Console.ReadKey();
                }
            }
        }
    }
}
