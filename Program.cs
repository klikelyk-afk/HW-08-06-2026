using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 5, 2, 9, 1, 3 };

        Console.WriteLine("Початковий масив: " + string.Join(", ", numbers));
        Console.WriteLine("Як сортувати? (1 - за зростанням, 2 - за спаданням):");

        string choice = Console.ReadLine();

        for (int i = 0; i < numbers.Length - 1; i++)
        {
            for (int j = 0; j < numbers.Length - 1 - i; j++)
            {
                bool needSwap = false;

                if (choice == "1")
                {
                    if (numbers[j] > numbers[j + 1]) needSwap = true;
                }
                else
                {
                    if (numbers[j] < numbers[j + 1]) needSwap = true;
                }

                if (needSwap)
                {
                    int temp = numbers[j];
                    numbers[j] = numbers[j + 1];
                    numbers[j + 1] = temp;
                }
            }
        }

        Console.WriteLine("Вiдсортований масив: " + string.Join(", ", numbers));

        City myCity = new City();
        myCity.InputData();
        myCity.OutputData();

        Employee emp = new Employee();
        emp.InputData();
        emp.OutputData();

        Airplane plane1 = new Airplane();
        plane1.InputData();
        plane1.OutputData();

        Airplane plane2 = new Airplane("Boeing 737", "Boeing", 2018, "Пасажирський");
        plane2.OutputData("=== Виведення через перевантажений метод ===");
    }
}