using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    public class Animal
    {
        public string Name { get; set; }
        public string Color { get; set; }
        public int Age { get; set; }
        public double Weight { get; set; }

        public Animal(string name, string color, int age, double weight)
        {
            Name = name;
            Color = color;
            Age = age;
            Weight = weight;
        }

        // Виртуальные методы
        public virtual void MakeSound()
        {
            Console.WriteLine("Животное издаёт звук");
        }
        public virtual void FoodSearch()
        {
            Console.WriteLine("Животное начинает искать еду");
        }

        // Собственные методы
        public void SleepAnimal()
        {
            Console.WriteLine($"{Name} спит");
        }
        public void Eat()
        {
            Console.WriteLine($"{Name} ест пищу");
        }

        // Методы, что можно скрыть
        public void DisplayInfo()
        {
            Console.WriteLine($"Имя животного: {Name}, Возраст: {Age}, Цвет шкуры: {Color}, Вес: {Weight}");
        }
        public void Rest()
        {
            Console.WriteLine($"{Name} отдыхает.");
        }
    }

    public class Lion : Animal
    {
        public string ManeColor { get; set; }
        public bool IsKing { get; set; }

        public Lion(string name, string color, int age, double weight, string maneColor, bool isKing)
            : base(name, color, age, weight)
        {
            ManeColor = maneColor;
            IsKing = isKing;
        }

        public override void MakeSound()
        {
            Console.WriteLine("Р-Р-Р-А-А-А-Р!");
        }
        public override void FoodSearch()
        {
            Console.WriteLine("Лев начинает охотиться");
        }

        public new void DisplayInfo()
        {
            Console.WriteLine($"Лев: {Name}, Возраст: {Age}, Окрас: {Color}, Вес: {Weight}, Цвет гривы: {ManeColor}, Король ли?: {IsKing}");
        }
        public new void Rest()
        {
            Console.WriteLine($"Лев {Name} отдыхает под деревом");
        }
}
}
