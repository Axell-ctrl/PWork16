//****************************************************************************************************************************************************************************************
//*Практическая работа №16                                                                                                                                                               *
//*Сделал Егоров Н.Н, группа 2-ИСП                                                                                                                                                       *
//*Задание: Написать программу, в которой описан класс "Летающее транспортное средство". Реализовать методы ввода с клавиатуры, вывода на экран и один расчётный для работы с классом.   *
//****************************************************************************************************************************************************************************************
using System;

namespace Практическая_работа__16
{
    class FlyingVehicle
    {
        string model;
        uint releaseYear;
        double emptyWeight;
        double speed;
        double fuelCapacity;
        double fuelConsumption;

        public FlyingVehicle()
        {
            model = "";
            releaseYear = 0;
            emptyWeight = 0;
            speed = 0;
            fuelCapacity = 0;
            fuelConsumption = 0;
            InputInfo();

            Console.WriteLine("\nДемонстрация изменения данных через UpdateInfo:");
            UpdateInfo("Ан-2", 1947, 3400, 180, 1200, 120);
        }

        void UpdateInfo(string model, uint releaseYear, double emptyWeight, double speed, double fuelCapacity, double fuelConsumption)
        {
            this.model = model;
            this.releaseYear = releaseYear;
            this.emptyWeight = emptyWeight;
            this.speed = speed;
            this.fuelCapacity = fuelCapacity;
            this.fuelConsumption = fuelConsumption;
            PrintInfo();
        }

        void PrintInfo()
        {
            Console.WriteLine("\n--- Информация о летающем транспортном средстве ---" +
                $"\nМодель транспорта: {model}" +
                $"\nГод выпуска: {releaseYear}" +
                $"\nМасса пустого аппарата (в кг): {emptyWeight}" +
                $"\nСкорость (в км/ч): {speed}" +
                $"\nЗапас топлива (в кг): {fuelCapacity}" +
                $"\nРасход топлива (в кг/ч): {fuelConsumption}");
            CalculateMaxRange();
        }

        void InputInfo()
        {
            while (true)
            {
                Console.Write("Введите модель летающего т/с: ");
                model = Console.ReadLine();
                if (!String.IsNullOrWhiteSpace(model))
                {
                    model = model.Trim();
                    break;
                }
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Модель летающего т/с не может быть пустой! Попробуйте ещё раз.");
                Console.ForegroundColor = ConsoleColor.White;
            }

            while (true)
            {
                try
                {
                    Console.Write("Введите год выпуска: ");
                    releaseYear = UInt32.Parse(Console.ReadLine());
                    if (releaseYear >= 1903)
                        break;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Год выпуска не может быть раньше 1903 года. Попробуйте ещё раз!");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                catch (FormatException fex) { Program.HandleError(fex); }
                catch (OverflowException ofex) { Program.HandleError(ofex); }
                catch (Exception ex) { Program.HandleError(ex); }
            }

            while (true)
            {
                try
                {
                    Console.Write("Введите массу пустого аппарата (в кг): ");
                    emptyWeight = Double.Parse(Console.ReadLine());
                    if (emptyWeight > 0)
                        break;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Масса пустого аппарата должна быть больше нуля! Попробуйте ещё раз.");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                catch (FormatException fex) { Program.HandleError(fex); }
                catch (OverflowException ofex) { Program.HandleError(ofex); }
                catch (Exception ex) { Program.HandleError(ex); }
            }

            while (true)
            {
                try
                {
                    Console.Write("Введите скорость летающего т/с (в км/ч): ");
                    speed = Double.Parse(Console.ReadLine());
                    if (speed > 0)
                        break;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Скорость должна быть числом больше нуля! Попробуйте ещё раз.");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                catch (FormatException fex) { Program.HandleError(fex); }
                catch (OverflowException ofex) { Program.HandleError(ofex); }
                catch (Exception ex) { Program.HandleError(ex); }
            }

            while (true)
            {
                try
                {
                    Console.Write("Введите запас топлива (в кг): ");
                    fuelCapacity = Double.Parse(Console.ReadLine());
                    if (fuelCapacity > 0)
                        break;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Запас топлива должен быть больше нуля! Попробуйте ещё раз.");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                catch (FormatException fex) { Program.HandleError(fex); }
                catch (OverflowException ofex) { Program.HandleError(ofex); }
                catch (Exception ex) { Program.HandleError(ex); }
            }

            while (true)
            {
                try
                {
                    Console.Write("Введите расход топлива (в кг/ч): ");
                    fuelConsumption = Double.Parse(Console.ReadLine());
                    if (fuelConsumption > 0)
                        break;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Расход топлива должен быть больше нуля! Попробуйте ещё раз.");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                catch (FormatException fex) { Program.HandleError(fex); }
                catch (OverflowException ofex) { Program.HandleError(ofex); }
                catch (Exception ex) { Program.HandleError(ex); }
            }
            PrintInfo();
        }

        void CalculateMaxRange()
        {
            double flightHours = fuelCapacity / fuelConsumption;
            double maxRange = flightHours * speed;

            Console.WriteLine($"\nМаксимальное время в полёте: {Math.Round(flightHours, 2)} ч.");
            Console.WriteLine($"Максимальная дальность полёта: {Math.Round(maxRange, 2)} км.");
        }
    }

    internal class Program
    {
        public static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Что-то пошло не так! Ошибка: {ex.Message} Попробуйте ещё раз.");
            Console.ForegroundColor = ConsoleColor.White;
        }

        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();
            Console.Title = "Практическая работа №16";
            Console.WriteLine("Здравствуйте!");
            bool exitProgram = false;

            while (true)
            {
                FlyingVehicle vehicle = new FlyingVehicle();

                while (true)
                {
                    try
                    {
                        Console.Write("\nХотите продолжить выполнение? (1-Да/0-Нет): ");
                        int answer = Int32.Parse(Console.ReadLine());
                        if (answer < 0 || answer > 1)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Вы ввели некорректное число. Попробуйте ещё раз.");
                            Console.ForegroundColor = ConsoleColor.White;
                            continue;
                        }
                        else
                        {
                            if (answer == 0)
                            {
                                exitProgram = true;
                                Console.WriteLine("Завершение программы. Нажмите для продолжения...");
                            }
                            break;
                        }
                    }
                    catch (FormatException fex) { HandleError(fex); }
                    catch (OverflowException ofex) { HandleError(ofex); }
                    catch (Exception ex) { HandleError(ex); }
                }
                if (exitProgram == true)
                    break;
            }
            Console.ReadKey();
        }
    }
}
