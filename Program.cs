using System;
using System.Threading;

namespace Lab11.dot
{
    // Клас, що містить дані події (без змін, наслідує EventArgs)
    public class TemperatureEventArgs : EventArgs
    {
        public int CurrentTemperature { get; }
        public TemperatureEventArgs(int temp)
        {
            CurrentTemperature = temp;
        }
    }

    // Клас-видавець події (Термостат)
    public class Thermostat
    {
        private int _currentTemperature;
        private const int CriticalTemperature = 50;

        // Використовуємо вбудований делегат EventHandler<TEventArgs>
        // TEventArgs тут замінено на наш TemperatureEventArgs
        public event EventHandler<TemperatureEventArgs> OnCriticalTemperature;

        public void SetTemperature(int newTemp)
        {
            Console.WriteLine($"\n[Thermostat] Встановлюється температура: {newTemp}°C");

            // Якщо нова температура критична, і ми її раніше не досягали
            bool isCritical = newTemp >= CriticalTemperature;

            _currentTemperature = newTemp; // Оновлюємо внутрішній стан

            if (isCritical)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[Thermostat] УВАГА: Температура досягла критичного рівня ({_currentTemperature}°C)!");
                Console.ResetColor();

                // Безпечний виклик події
                OnCriticalTemperature?.Invoke(this, new TemperatureEventArgs(_currentTemperature));
            }
        }
    }

    // Клас-підписник 1: Логування
    public class Logger
    {
        // Метод відповідає сигнатурі EventHandler<TemperatureEventArgs>
        public void LogCriticalTemperature(object sender, TemperatureEventArgs e)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[Logger] ЛОГ: Критична температура {e.CurrentTemperature}°C зафіксована о {DateTime.Now:HH:mm:ss}");
            Console.ResetColor();
        }
    }

    // Клас-підписник 2: Сигналізація
    public class Alarm
    {
        // Метод відповідає сигнатурі EventHandler<TemperatureEventArgs>
        public void ActivateAlarm(object sender, TemperatureEventArgs e)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[Alarm] СИРЕНА: Негайно перевірте систему! Температура = {e.CurrentTemperature}°C");
            Console.ResetColor();
        }
    }

    // Основний клас для запуску
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("--- Система моніторингу температури ---");

            Thermostat livingRoom = new Thermostat();
            Logger logger = new Logger();
            Alarm alarm = new Alarm();

            // Підписка на подію
            livingRoom.OnCriticalTemperature += logger.LogCriticalTemperature;
            livingRoom.OnCriticalTemperature += alarm.ActivateAlarm;
            Console.WriteLine("Логер та Сигналізація підписані на критичні події.");

            // Симуляція 1: Нормальна
            livingRoom.SetTemperature(35);

            // Симуляція 2: Критична (викличе обидва обробники)
            livingRoom.SetTemperature(55);

            // Симуляція 3: Відписка та Критична (викличе лише Alarm)
            livingRoom.OnCriticalTemperature -= logger.LogCriticalTemperature;
            Console.WriteLine("\n[Система] Логер відписано.");
            livingRoom.SetTemperature(60);
        }
    }
}