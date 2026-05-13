using System;
using System.Text;

namespace MediatorTeamProject
{
    abstract class ProjectMediator
    {
        public abstract void SendMessage(string message, Employee employee);
    }

    class TeamLead : ProjectMediator
    {
        public Customer customer;
        public Programmer programmer;
        public Tester tester;

        public override void SendMessage(string message, Employee employee)
        {
            if (employee == customer)
            {
                Console.WriteLine("\nМенеджер отримав задачу від замовника.");
                programmer.Receive(message);
            }
            else if (employee == programmer)
            {
                Console.WriteLine("\nМенеджер передав задачу тестувальнику.");
                tester.Receive(message);
            }
            else if (employee == tester)
            {
                Console.WriteLine("\nМенеджер повідомив замовника про завершення.");
                customer.Receive(message);
            }
        }
    }

    abstract class Employee
    {
        protected ProjectMediator mediator;

        public Employee(ProjectMediator mediator)
        {
            this.mediator = mediator;
        }
    }

    class Customer : Employee
    {
        public Customer(ProjectMediator mediator) : base(mediator)
        {
        }

        public void Send(string message)
        {
            Console.WriteLine($"\nЗамовник: {message}");
            mediator.SendMessage(message, this);
        }

        public void Receive(string message)
        {
            Console.WriteLine($"Замовник отримав повідомлення: {message}");
        }
    }

    class Programmer : Employee
    {
        public Programmer(ProjectMediator mediator) : base(mediator)
        {
        }

        public void Receive(string message)
        {
            Console.WriteLine($"Програміст отримав задачу: {message}");

            Console.WriteLine("Програміст виконує роботу...");
            mediator.SendMessage("Функціонал готовий до тестування", this);
        }
    }

    class Tester : Employee
    {
        public Tester(ProjectMediator mediator) : base(mediator)
        {
        }

        public void Receive(string message)
        {
            Console.WriteLine($"Тестувальник отримав повідомлення: {message}");

            Console.WriteLine("Тестувальник перевіряє програму...");
            mediator.SendMessage("Проєкт протестований та готовий", this);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            TeamLead manager = new TeamLead();

            Customer customer = new Customer(manager);
            Programmer programmer = new Programmer(manager);
            Tester tester = new Tester(manager);

            manager.customer = customer;
            manager.programmer = programmer;
            manager.tester = tester;

            customer.Send("Створити мобільний додаток");

            Console.ReadKey();
        }
    }
}