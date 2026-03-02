namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Lion lion = new Lion("Леонид", "Светло-коричневый", 12, 190.5, "Золотистая", true);

            lion.SleepAnimal();
            lion.Eat();
            lion.MakeSound();
            lion.FoodSearch();
            lion.DisplayInfo();
            lion.Rest();

            Animal animalRef = lion;
            animalRef.MakeSound();
            animalRef.FoodSearch();
            animalRef.DisplayInfo();
            animalRef.Rest();
        }
    }
}
