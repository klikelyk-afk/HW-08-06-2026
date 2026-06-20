using System;

class Employee
{
    private string fullName;
    private string birthDate;
    private string phoneNumber;
    private string workEmail;
    private string position;
    private string jobDescription;

    public void InputData()
    {
        Console.WriteLine("\n--- Введення даних спiвробiтника ---");
        Console.Write("Введiть ПIБ: ");
        fullName = Console.ReadLine();

        Console.Write("Введiть дату народження: ");
        birthDate = Console.ReadLine();

        Console.Write("Введiть телефон: ");
        phoneNumber = Console.ReadLine();

        Console.Write("Введiть робочий email: ");
        workEmail = Console.ReadLine();

        Console.Write("Введiть посаду: ");
        position = Console.ReadLine();

        Console.Write("Введiть обов'язки: ");
        jobDescription = Console.ReadLine();
    }

    public void OutputData()
    {
        Console.WriteLine("\n--- Картка спiвробiтника ---");
        Console.WriteLine("ПIБ: " + fullName);
        Console.WriteLine("Дата народження: " + birthDate);
        Console.WriteLine("Телефон: " + phoneNumber);
        Console.WriteLine("Email: " + workEmail);
        Console.WriteLine("Посада: " + position);
        Console.WriteLine("Обов'язки: " + jobDescription);
    }

    public string GetPosition()
    {
        return position;
    }

    public void SetPosition(string newPosition)
    {
        position = newPosition;
    }
}