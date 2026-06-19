using System;


namespace prakt_zadanie1_1_Gaitov
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите количество котов");

                int count = Convert.ToInt32(Console.ReadLine());

                if (count <= 0) { Console.WriteLine("Колличество не может быть меньше 1", "Ошибка"); return; }

                for (int i = 0; i <= count; i++)
                {
                    Console.WriteLine("Введите имя кота");

                    string cat_name = Console.ReadLine();

                    if (string.IsNullOrEmpty(cat_name)) { Console.WriteLine("Имя не может быть пустым", "Ошибка"); }
                    else
                    {
                        Console.WriteLine(" ");

                        Cat cat = new Cat(cat_name);

                        Console.WriteLine("Введите вес кота");

                        double cat_ves = Convert.ToDouble(Console.ReadLine());

                        Console.WriteLine(" ");

                        if (cat_ves <= 0) { Console.WriteLine("Вес не может быть меньше 1кг", "Ошибка"); }
                        else
                        {
                            cat.Ves = cat_ves;
                            cat.Meow();
                        }

                        Console.WriteLine(" ");
                        Console.WriteLine(" ");
                    }
                }

                Console.WriteLine(" ");

                Console.WriteLine("Информация по котам собрана");

                Console.ReadKey();
            }
            catch
            {
                Console.WriteLine("Некорректный ввод данных", "Ошибка");

                Console.ReadKey();
            }
        }
    }
}
