//****************************************************************************************************************************************************************************************
//*Практическая работа №16                                                                                                                                                               *
//*Сделал Егоров Н.Н, группа 2-ИСП                                                                                                                                                       *
//*Задание: Написать программу, в которой описан класс "Летающее транспортное средство". Реализовать методы ввода с клавиатуры, вывода на экран и один расчётный для работы с классом.   *
//****************************************************************************************************************************************************************************************
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Практическая_работа__16
{
    class FlyingVehicle
    {
        string type;
        string model;
        int capacityPassengers;
        double speed;
        double flightAltitude;
        public FlyingVehicle()
        {
            type = "";
            model = "";
            capacityPassengers = 0;
            speed = 0;
            flightAltitude = 0;
        }
        public void PrintInfo()
        {
            Console.WriteLine("---Информация о летающем транспортном средстве---" +
                $"\nТип транспорта: {type}" +
                $"\nМодель транспорта: {model}" +
                $"\nВместимость пассажиров: {capacityPassengers}" +
                $"\nСкорость (в км/ч): {speed}" +
                $"\nВысота полёта: {flightAltitude}");
        }
        public void InputInfo()
        {
            while (true)
            {
                Console.Write("Введите тип летающего т/с: ");
                type = Console.ReadLine();
                if (String.IsNullOrWhiteSpace(type))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Тип летающего т/с не может быть пустым! Попробуйте ещё раз.");
                    Console.ForegroundColor = ConsoleColor.White;
                    continue;
                }
                break;
            }

            while (true)
            {
                Console.Write("Введите модель летающего т/с: ");
                model = Console.ReadLine();
                if (String.IsNullOrWhiteSpace(model))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Модель летающего т/с не может быть пустой! Попробуйте ещё раз.");
                    Console.ForegroundColor = ConsoleColor.White;
                    continue;
                }
                break;
            }

            while (true)
            {
                Console.Write("Введите пассажировместимость: ");
                capacityPassengers = Int32.Parse(Console.ReadLine());
                if (capacityPassengers <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Пассажировместимость не может быть меньше нуля! Попробуйте ещё раз.");
                    Console.ForegroundColor = ConsoleColor.White;
                    continue;
                }
                break;
            }

            while (true)
            {
                Console.Write("Введите скорость летающего т/с (в км/ч): ");
                speed = Double.Parse(Console.ReadLine());
                if (speed <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Скорость должна быть числом больше нуля! Попробуйте ещё раз.");
                    Console.ForegroundColor = ConsoleColor.White;
                    continue;
                }
                break;
            }
            while (true)
            {
                Console.Write("Введите высоту полёта летающего т/с (в км): ");
                flightAltitude = Double.Parse(Console.ReadLine());
                if (flightAltitude < 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Высота полёта не может быть отрицательной! Попробуйте ещё раз.");
                    Console.ForegroundColor = ConsoleColor.White;
                    continue;
                }
                break;
            }
        }
        public void CalculateClimbTime()
        {
            double climbRate;
            while (true)
            {
                Console.Write("Введите набор высоты полёта (в м/с): ");
                climbRate = Double.Parse(Console.ReadLine());
                if (climbRate <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Значение набора высоты полёта должно быть больше нуля! Попробуйте ещё раз.");
                    Console.ForegroundColor = ConsoleColor.White;
                    continue;
                }
                break;
            }
                double timeSeconds = (flightAltitude * 1000.0) / climbRate;
                double timeMinutes = timeSeconds / 60.0;

                Console.WriteLine($"Точное время набора высоты ({flightAltitude} км): {timeMinutes} мин.");
        }
    }
    internal class Program
    {
        static void HandleError(Exception ex)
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
                try
                {
                    FlyingVehicle vehicle1 = new FlyingVehicle();
                    vehicle1.InputInfo();
                    vehicle1.PrintInfo();
                    vehicle1.CalculateClimbTime();
                }
                catch (FormatException fex)
                {
                    HandleError(fex);
                }
                catch (OverflowException ofex)
                {
                    HandleError(ofex);
                    continue;
                }
                catch (Exception ex)
                {
                    HandleError(ex);
                }

                while (true)
                {
                    try
                    {
                        Console.Write("Хотите продолжить выполнение? (1-Да/0-Нет): ");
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
