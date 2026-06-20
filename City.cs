using System;

class City
{
    private string cityName;
    private string countryName;
    private int population;
    private string phoneCode;
    private string districts;

    public void InputData()
    {
        Console.WriteLine("--- Введення даних про мiсто ---");
        Console.Write("Введiть назву мiста: ");
        cityName = Console.ReadLine();

        Console.Write("Введiть назву країни: ");
        countryName = Console.ReadLine();

        Console.Write("Введiть кiлькiсть жителiв: ");
        population = int.Parse(Console.ReadLine());

        Console.Write("Введiть телефонний код мiста: ");
        phoneCode = Console.ReadLine();

        Console.Write("Введiть назви районiв (через кому): ");
        districts = Console.ReadLine();
    }

    public void OutputData()
    {
        Console.WriteLine("\n--- Iнформацiя про мiсто ---");
        Console.WriteLine("Мiсто: " + cityName);
        Console.WriteLine("Країна: " + countryName);
        Console.WriteLine("Жителiв: " + population + " чол.");
        Console.WriteLine("Телефонний код: " + phoneCode);
        Console.WriteLine("Райони: " + districts);
    }

    public string GetCityName()
    {
        return cityName;
    }

    public void SetCityName(string newName)
    {
        cityName = newName;
    }
}