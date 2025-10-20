using System;
using System.Collections.Generic;

namespace Observer_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Subject RedMI = new Subject("Red MI Mobile", 10000, "Отсутствует на складе");
            Observer user1 = new Observer("Иван", RedMI);
            Observer user2 = new Observer("Петр", RedMI);
            Observer user3 = new Observer("Сергей", RedMI);

            Console.WriteLine("Red MI Mobile текущий статус : " + RedMI.getAvailability());
            Console.WriteLine();

            RedMI.setAvailability("Доступен");
            Console.Read();
        }
    }

    public interface ISubject
    {
        void RegisterObserver(IObserver observer);
        void RemoveObserver(IObserver observer);
        void NotifyObservers();
    }

    public class Subject : ISubject
    {
        private List<IObserver> observers = new List<IObserver>();
        private string ProductName { get; set; }
        private int ProductPrice { get; set; }
        private string Availability { get; set; }

        public Subject(string productName, int productPrice, string availability)
        {
            ProductName = productName;
            ProductPrice = productPrice;
            Availability = availability;
        }

        public string getAvailability()
        {
            return Availability;
        }

        public void setAvailability(string availability)
        {
            this.Availability = availability;
            Console.WriteLine("Изменение состояния с Нет на складе на Доступно");
            NotifyObservers();
        }

        public void RegisterObserver(IObserver observer)
        {
            Console.WriteLine("Наблюдатель доб.: " + ((Observer)observer).UserName);
            observers.Add(observer);
        }

        public void RemoveObserver(IObserver observer)
        {
            observers.Remove(observer);
        }

        public void NotifyObservers()
        {
            Console.WriteLine("Продукт:" + ProductName + ", Стоимость: " + ProductPrice + " теперь Доступен.");
            Console.WriteLine("Информирование:");
            foreach (IObserver observer in observers)
            {
                observer.update(Availability);
            }
        }
    }

    public interface IObserver
    {
        void update(string availability);
    }

    public class Observer : IObserver
    {
        public string UserName { get; set; }

        public Observer(string userName, ISubject subject)
        {
            UserName = userName;
            subject.RegisterObserver(this);
        }

        public void update(string availability)
        {
            Console.WriteLine("Здравствуйте " + UserName + ", продукт сейчас " + availability + " на Amazon");
        }
    }
}
