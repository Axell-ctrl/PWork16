//************************************************************************************************************************************
//*Практическая работа №17                                                                                                           *
//*Сделал Егоров Н.Н, группа 2-ИСП                                                                                                   *
//*Задание: Сделать родительский класс абстрактным, добавить наследника с новым полем и переопределить абстрактный расчётный метод.  *
//************************************************************************************************************************************
using System;

namespace Практическая_работа__17
{
    abstract class FlyingVehicle
    {
        string model;
        uint releaseYear;
        double emptyWeight;
        double speed;

        protected double Speed { get { return speed; } }
        public FlyingVehicle()
        {
            Console.WriteLine("--- Сработал конструктор класса летающего транспортного средства ---");
        }

        ~FlyingVehicle()
        {
            Console.WriteLine("Объект класса FlyingVehicle удалён из памяти.");
            Console.ReadKey();
        }

        protected virtual void PrintInfo()
        {
            Console.WriteLine("\n--- Информация о летающем транспортном средстве ---" +
                $"\nМодель транспорта: {model}" +
                $"\nГод выпуска: {releaseYear}" +
                $"\nМасса пустого аппарата (в кг): {emptyWeight}" +
                $"\nСкорость (в км/ч): {speed}");
        }

        protected virtual void InputInfo()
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
                    if (releaseYear >= 1903 && releaseYear <= 2026)
                        break;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Год выпуска не может быть раньше 1903 года и не позже 2026 года. Попробуйте ещё раз!");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                catch (FormatException fex)
                {
                    Program.HandleError(fex);
                }
                catch (OverflowException ofex)
                {
                    Program.HandleError(ofex);
                }
                catch (Exception ex)
                {
                    Program.HandleError(ex);
                }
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
                catch (FormatException fex)
                {
                    Program.HandleError(fex);
                }
                catch (OverflowException ofex)
                {
                    Program.HandleError(ofex);
                }
                catch (Exception ex)
                {
                    Program.HandleError(ex);
                }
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
                catch (FormatException fex)
                {
                    Program.HandleError(fex);
                }
                catch (OverflowException ofex)
                {
                    Program.HandleError(ofex);
                }
                catch (Exception ex)
                {
                    Program.HandleError(ex);
                }
            }
        }

        protected void CalculateSpeedInMetersPerSecond()
        {
            double speedMs = speed / 3.6;
            Console.WriteLine($"\nСкорость в метрах в секунду: {Math.Round(speedMs, 2)} м/с.");
        }

        protected abstract void CalculateMaxRange();
    }

    class Airplane : FlyingVehicle
    {
        double fuelCapacity;
        double fuelConsumption;

        public Airplane() : base()
        {
            Console.WriteLine("Создание объекта 'Самолёт'");
        }

        ~Airplane()
        {
            Console.WriteLine("Объект класса Airplane удалён из памяти.");
        }

        protected override void InputInfo()
        {
            base.InputInfo();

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
                catch (FormatException fex)
                {
                    Program.HandleError(fex);
                }
                catch (OverflowException ofex)
                {
                    Program.HandleError(ofex);
                }
                catch (Exception ex)
                {
                    Program.HandleError(ex);
                }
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
                catch (FormatException fex)
                {
                    Program.HandleError(fex);
                }
                catch (OverflowException ofex)
                {
                    Program.HandleError(ofex);
                }
                catch (Exception ex)
                {
                    Program.HandleError(ex);
                }
            }
        }

        protected override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"Запас топлива (в кг): {fuelCapacity}" +
                $"\nРасход топлива (в кг/ч): {fuelConsumption}");
        }

        protected override void CalculateMaxRange()
        {
            double flightHours = fuelCapacity / fuelConsumption;
            double maxRange = flightHours * Speed;
            Console.WriteLine($"Максимальное время в полёте: {Math.Round(flightHours, 2)} ч.");
            Console.WriteLine($"Максимальная дальность полёта: {Math.Round(maxRange, 2)} км.");
        }
        void DetermineFlightCategory()
        {
            double maxRange = (fuelCapacity / fuelConsumption) * Speed;
            string category;
            if (maxRange >= 6000)
                category = "Дальнемагистральный";
            else if (maxRange >= 2500)
                category = "Среднемагистральный";
            else
                category = "Ближнемагистральный";
            Console.WriteLine($"Категория самолёта по дальности: {category}.");
        }
        public static void ProcessAirplane()
        {
            Airplane airplane = new Airplane();
            airplane.InputInfo();
            airplane.PrintInfo();
            airplane.CalculateSpeedInMetersPerSecond();
            airplane.CalculateMaxRange();
            airplane.DetermineFlightCategory();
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
            Console.Title = "Практическая работа №17";
            Console.WriteLine("Здравствуйте!");
            bool exitProgram = false;
            while (true)
            {
                try
                {
                    Airplane.ProcessAirplane();
                }
                catch (FormatException fex)
                {
                    HandleError(fex);
                    continue;
                }
                catch (OverflowException ofex)
                {
                    HandleError(ofex);
                    continue;
                }
                catch (Exception ex)
                {
                    HandleError(ex);
                    continue;
                }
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
                    catch (FormatException fex)
                    {
                        HandleError(fex);
                    }
                    catch (OverflowException ofex)
                    {
                        HandleError(ofex);
                    }
                    catch (Exception ex)
                    {
                        HandleError(ex);
                    }
                }
                if (exitProgram == true)
                    break;
            }
            Console.ReadKey();
        }
    }
}
