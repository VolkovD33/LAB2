using System;

namespace AnimalsApp
{
    // Базовый класс: Животное
    public class Animal
    {
        // Свойства
        public string Name { get; set; }
        public int Age { get; set; }

        // Конструктор
        public Animal(string name, int age)
        {
            Name = name;
            Age = age;
        }

        // Метод Показать() - выводит данные объекта на экран
        public virtual void Show()
        {
            Console.WriteLine($"Животное: {Name}, Возраст: {Age} лет");
        }

        // Метод Голос() - выводит слово «мычание»
        public virtual void Voice()
        {
            Console.WriteLine("мычание");
        }
    }

    // Производный класс: Собака
    public class Dog : Animal
    {
        // Свойство: кличка
        public string Nickname { get; set; }

        // Конструктор
        public Dog(string name, int age, string nickname) : base(name, age)
        {
            Nickname = nickname;
        }

        // Переопределенный метод Показать()
        public override void Show()
        {
            Console.WriteLine($"Собака: {Name}, Возраст: {Age} лет, Кличка: {Nickname}");
        }

        // Переопределенный метод Голос()
        public override void Voice()
        {
            Console.WriteLine("Гав-Гав");
        }
    }

    // Производный класс: Кошка
    public class Cat : Animal
    {
        // Свойство: окраска
        public string Color { get; set; }

        // Конструктор
        public Cat(string name, int age, string color) : base(name, age)
        {
            Color = color;
        }

        // Переопределенный метод Показать()
        public override void Show()
        {
            Console.WriteLine($"Кошка: {Name}, Возраст: {Age} лет, Окраска: {Color}");
        }

        // Переопределенный метод Голос()
        public override void Voice()
        {
            Console.WriteLine("Мяу-Мяу");
        }
    }

    // Класс для демонстрации работы
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Демонстрация работы классов животных ===\n");

            // Создаем объекты разных классов
            Animal animal = new Animal("Буренка", 5);
            Dog dog = new Dog("Собака", 3, "Барсик");
            Cat cat = new Cat("Кошка", 2, "Рыжая");

            // Вызываем методы базового класса
            Console.WriteLine("Базовый класс Животное:");
            animal.Show();
            animal.Voice();

            Console.WriteLine("\n---\n");

            // Вызываем методы класса Собака
            Console.WriteLine("Производный класс Собака:");
            dog.Show();
            dog.Voice();

            Console.WriteLine("\n---\n");

            // Вызываем методы класса Кошка
            Console.WriteLine("Производный класс Кошка:");
            cat.Show();
            cat.Voice();

            Console.WriteLine("\n=== Работа с полиморфизмом ===\n");

            // Демонстрация полиморфизма
            Animal[] animals = new Animal[]
            {
                new Animal("Корова", 4),
                new Dog("Овчарка", 5, "Рекс"),
                new Cat("Сиамская", 3, "Бело-коричневая")
            };

            foreach (var anim in animals)
            {
                anim.Show();
                anim.Voice();
                Console.WriteLine();
            }

            // Ожидание нажатия клавиши
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}