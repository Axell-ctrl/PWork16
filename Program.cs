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
        uint capacityPassengers;
        uint speed;
        uint flightAltitude;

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
                $"\nВысота полёта: {flightAltitude}\n");
        }
        public void InputInfo()
        {
            Console.Write("Введите тип летающего т/с: ");
            type = Console.ReadLine();
            Console.Write("Введите модель летающего т/с: ");
            model = Console.ReadLine();
            Console.Write("Введите пассажировместимость: ");
            capacityPassengers = UInt32.Parse(Console.ReadLine());
            Console.Write("Введите скорость летающего т/с (в км): ");
            speed = UInt32.Parse(Console.ReadLine());
            Console.Write("Введите высоту полёта летающего т/с (в км): ");
            flightAltitude = UInt32.Parse(Console.ReadLine());
        }

        public void TimeInTrip(uint speed)
        {
            Console.WriteLine("Введите скорость ветра (+ в вашу сторону, - противостоящий): ");
            int speedWind = Int32.Parse(Console.ReadLine());
            Console.WriteLine("Введите расстояние маршрута: ");
            uint distance = UInt32.Parse(Console.ReadLine());
            Console.WriteLine($"Затраченное время в пути: {(speed + speedWind) / distance}");
        }
        ~FlyingVehicle()
        {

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
                    vehicle1.TimeInTrip(50);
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
