using System;

class Airplane
{
    private string planeName;
    private string manufacturer;
    private int year;
    private string planeType;

    public Airplane()
    {
        planeName = "Невiдомо";
        manufacturer = "Нeviдомо";
        year = 0;
        planeType = "Невiдомо";
    }

    public Airplane(string name, string make, int prodYear, string type)
    {
        planeName = name;
        manufacturer = make;
        year = prodYear;
        planeType = type;
    }

    public void InputData()
    {
        Console.WriteLine("\n--- Введення даних про лiтак ---");
        Console.Write("Назва: "); planeName = Console.ReadLine();
        Console.Write("Виробник: "); manufacturer = Console.ReadLine();
        Console.Write("Рiк випуску: "); year = int.Parse(Console.ReadLine());
        Console.Write("Тип: "); planeType = Console.ReadLine();
    }

    public void OutputData()
    {
        Console.WriteLine("\n--- Данi лiтака ---");
        Console.WriteLine($"Лiтак: {planeName} | Виробник: {manufacturer} | Рiк: {year} | Тип: {planeType}");
    }

    public void OutputData(string customMessage)
    {
        Console.WriteLine("\n" + customMessage);
        Console.WriteLine($"Лiтак: {planeName} (Рiк: {year})");
    }

    public string GetPlaneName() { return planeName; }
    public void SetPlaneName(string name) { planeName = name; }
}