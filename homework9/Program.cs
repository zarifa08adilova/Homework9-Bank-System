class Program
{
    interface IOrganizer
    {
        void Organize();
    }

    interface IPayable
    {
        void Payment(double money);
    }

    abstract class Person
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }

        public Person(string name, string surname, int age)
        {
            Id = Guid.NewGuid();
            Name = name;
            Surname = surname;
            Age = age;
        }

        public abstract string GetRole();
    }

    abstract class Employee : Person
    {
        public string Position { get; set; }
        public double Salary { get; set; }

        public Employee(string name, string surname, int age, string position, double salary) : base(name, surname, age)
        {
            Position = position;
            Salary = salary;
        }
    }

    class CEO : Employee, IOrganizer
    {
        public CEO(string name, string surname, int age, double salary) : base(name, surname, age, "CEO", salary)
        {
        }

        public void Control()
        {
            Console.WriteLine("CEO " + Name + " " + Surname + " is controlling the bank.");
        }

        public void Organize()
        {
            Console.WriteLine("CEO " + Name + " is organizing the whole bank.");
        }

        public void MakeMeeting()
        {
            Console.WriteLine("CEO " + Name + " started a meeting with managers.");
        }

        public void DecreasePercentage(Credit credit, double percent)
        {
            credit.Percent -= percent;
            if (credit.Percent < 0)
            {
                credit.Percent = 0;
            }
            Console.WriteLine("Credit percent decreased. New percent: " + credit.Percent + "%");
        }

        public override string GetRole()
        {
            return "CEO";
        }

        public override string ToString()
        {
            return $"[{GetRole()}] {Name} {Surname}\nId: {Id}\nAge: {Age}\nPosition: {Position}\nSalary: {Salary} USD\n";
        }
    }

    class Operation
    {
        public Guid Id { get; set; }
        public string ProcessName { get; set; }
        public DateTime DateTime { get; set; }

        public Operation(string processName)
        {
            Id = Guid.NewGuid();
            ProcessName = processName;
            DateTime = DateTime.Now;
        }

        public override string ToString() => $@"
Operation: {ProcessName}
Id: {Id}
Date: {DateTime}";
    }

    class Worker : Employee
    {
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public List<Operation> Operations { get; set; }

        public Worker(string name, string surname, int age, string position, double salary, string startTime, string endTime) : base(name, surname, age, position, salary)
        {
            StartTime = startTime;
            EndTime = endTime;
            Operations = new List<Operation>();
        }

        public void AddOperation(Operation operation)
        {
            Operations.Add(operation);
            Console.WriteLine("Worker " + Name + " added operation: " + operation.ProcessName);
        }

        public override string GetRole()
        {
            return "Worker";
        }

        public override string ToString() => $@"
[{GetRole()}] {Name} {Surname}
Id: {Id}
Age: {Age}
Position: {Position}
Salary: {Salary} USD
Work time: {StartTime} - {EndTime}
Operation count: {Operations.Count}";
    }

    class Manager : Employee, IOrganizer
    {
        public Manager(string name, string surname, int age, double salary) : base(name, surname, age, "Manager", salary)
        {
        }

        public void Organize()
        {
            Console.WriteLine("Manager " + Name + " is organizing the workers.");
        }

        public double CalculateSalaries(List<Worker> workers)
        {
            double total = 0;
            foreach (Worker worker in workers)
            {
                total += worker.Salary;
            }
            Console.WriteLine("Total workers salary: " + total + " USD");
            return total;
        }

        public override string GetRole()
        {
            return "Manager";
        }

        public override string ToString()
        {
            return $"[{GetRole()}] {Name} {Surname}\nId: {Id}\nAge: {Age}\nPosition: {Position}\nSalary: {Salary}\n";
        }
    }

    class Client : Person
    {
        public string LiveAddress { get; set; }
        public string WorkAddress { get; set; }
        public double Salary { get; set; }

        public Client(string name, string surname, int age, string liveAddress, string workAddress, double salary) : base(name, surname, age)
        {
            LiveAddress = liveAddress;
            WorkAddress = workAddress;
            Salary = salary;
        }

        public override string GetRole()
        {
            return "Client";
        }

        public override string ToString() => $@"
[{GetRole()}] {Name} {Surname}
Id: {Id}
Age: {Age}
Live address: {LiveAddress}
Work address: {WorkAddress}
Salary: {Salary} USD";
    }

    class Credit : IPayable
    {
        public Guid Id { get; set; }
        public Client Client { get; set; }
        public double Amount { get; set; }
        public double Percent { get; set; }
        public int Months { get; set; }
        public double Paid { get; set; }

        public Credit(Client client, double amount, double percent, int months)
        {
            Id = Guid.NewGuid();
            Client = client;
            Amount = amount;
            Percent = percent;
            Months = months;
            Paid = 0;
        }

        public double CalculatePercent()
        {
            return Amount * Percent / 100;
        }

        public double GetRemaining()
        {
            return Amount + CalculatePercent() - Paid;
        }

        public void Payment(double money)
        {
            if (money > GetRemaining())
            {
                money = GetRemaining();
            }
            Paid += money;
            Console.WriteLine(money + " USD paid. Remaining debt: " + GetRemaining() + " USD");
        }

        public override string ToString() => $@"
Credit Id: {Id}
Client: {Client.Name} {Client.Surname}
Amount: {Amount} USD
Percent: {Percent}%
Months: {Months}
Interest: {CalculatePercent()} USD
Remaining: {GetRemaining()} USD";
    }

    class Bank
    {
        public string Name { get; set; }
        public double Budget { get; set; }
        public double Profit { get; set; }
        public CEO Ceo { get; set; }
        public List<Worker> Workers { get; set; }
        public List<Manager> Managers { get; set; }
        public List<Client> Clients { get; set; }
        public List<Credit> Credits { get; set; }

        public Bank(string name, double budget, CEO ceo)
        {
            Name = name;
            Budget = budget;
            Profit = 0;
            Ceo = ceo;
            Workers = new List<Worker>();
            Managers = new List<Manager>();
            Clients = new List<Client>();
            Credits = new List<Credit>();
        }

        public void CalculateProfit()
        {
            double interest = 0;
            foreach (Credit credit in Credits)
            {
                interest += credit.CalculatePercent();
            }

            double salaries = Ceo.Salary;
            foreach (Manager manager in Managers)
            {
                salaries += manager.Salary;
            }
            foreach (Worker worker in Workers)
            {
                salaries += worker.Salary;
            }

            Profit = interest - salaries;
            Console.WriteLine("Bank profit: " + Profit + " USD");
        }

        public void GiveCredit(Credit credit)
        {
            if (credit.Amount > Budget)
            {
                Console.WriteLine("Not enough budget for this credit!");
                return;
            }
            Budget -= credit.Amount;
            Credits.Add(credit);
            Console.WriteLine("Credit given to " + credit.Client.Name + " " + credit.Client.Surname);
        }

        public void ShowClientCredit(string fullname)
        {
            bool found = false;
            foreach (Credit credit in Credits)
            {
                string clientFullname = credit.Client.Name + " " + credit.Client.Surname;
                if (clientFullname.ToLower() == fullname.ToLower())
                {
                    Console.WriteLine(credit);
                    found = true;
                }
            }
            if (!found)
            {
                Console.WriteLine("No credit found for " + fullname);
            }
        }

        public void PayCredit(Client client, double money)
        {
            foreach (Credit credit in Credits)
            {
                if (credit.Client.Id == client.Id)
                {
                    credit.Payment(money);
                    Budget += money;
                    return;
                }
            }
            Console.WriteLine("This client has no credit.");
        }

        public void ShowAllCredit()
        {
            foreach (Credit credit in Credits)
            {
                Console.WriteLine(credit);
            }
        }
    }

    static void Main()
    {
        CEO ceo = new CEO("Taylor", "Swift", 37, 15000);
        Bank bank = new Bank("Taylor Bank", 2000000000, ceo);

        Manager manager = new Manager("Sabrina", "Carpenter", 27, 10000);
        Worker worker1 = new Worker("Gracie", "Abrams", 27, "Teller", 5000, "09:00", "18:00");
        Worker worker2 = new Worker("Olivia", "Rodrigo", 23, "Operator", 2500, "10:00", "19:00");

        bank.Managers.Add(manager);
        bank.Workers.Add(worker1);
        bank.Workers.Add(worker2);

        Client client1 = new Client("Zara", "Larsson", 28, "NYC, Queens", "NYC, 5th Ave", 1500);
        Client client2 = new Client("Ariana", "Grande", 33, "NYC, Brooklyn", "NYC, Cornelia st", 2500);
        bank.Clients.Add(client1);
        bank.Clients.Add(client2);

        List<Employee> employees = new List<Employee>();
        employees.Add(ceo);
        employees.Add(manager);
        employees.Add(worker1);
        employees.Add(worker2);

        foreach (Employee employee in employees)
        {
            Console.WriteLine(employee);
        }

        Console.WriteLine();

        List<IOrganizer> organizers = new List<IOrganizer>();
        organizers.Add(ceo);
        organizers.Add(manager);

        foreach (IOrganizer organizer in organizers)
        {
            organizer.Organize();
        }

        ceo.Control();
        ceo.MakeMeeting();

        worker1.AddOperation(new Operation("Credit operation"));
        worker2.AddOperation(new Operation("Deposit operation"));

        Console.WriteLine();

        manager.CalculateSalaries(bank.Workers);

        Console.WriteLine();

        Credit credit1 = new Credit(client1, 10000, 10, 12);
        Credit credit2 = new Credit(client2, 20000, 12, 24);
        bank.GiveCredit(credit1);
        bank.GiveCredit(credit2);

        Console.WriteLine();

        ceo.DecreasePercentage(credit1, 2);

        bank.ShowAllCredit();

        Console.WriteLine();

        bank.ShowClientCredit("Zara Larsson");

        Console.WriteLine();

        bank.PayCredit(client1, 3000);
        bank.PayCredit(client2, 5000);

        Console.WriteLine();

        bank.CalculateProfit();

        Console.WriteLine();
        Console.WriteLine();

        Console.WriteLine("Bank budget: " + bank.Budget + " USD");
    }
}