namespace _8SP
{
    class Expense
    {
        public int Id;
        public string Name;
        public decimal Amount;
    }

    class Model
    {
        public List<Expense> data = new List<Expense>();
        private int id = 1;

        public void Add(string name, decimal amount)
        {
            data.Add(new Expense { Id = id++, Name = name, Amount = amount });
        }

        public void Delete(int id)
        {
            data.RemoveAll(e => e.Id == id);
        }

        public List<Expense> GetAll() => data;

        public decimal Total() => data.Sum(e => e.Amount);
    }

    class View
    {
        public void Show(List<Expense> list)
        {
            foreach (var e in list)
                Console.WriteLine($"{e.Id}: {e.Name} - {e.Amount}");
        }

        public void Total(decimal sum)
        {
            Console.WriteLine($"Total: {sum}");
        }

        public void Msg(string m)
        {
            Console.WriteLine(m);
        }
    }

    class Controller
    {
        Model m;
        View v;

        public Controller(Model m, View v)
        {
            this.m = m;
            this.v = v;
        }

        public void Add(string name, decimal amount)
        {
            m.Add(name, amount);
            v.Msg("Added");
        }

        public void Delete(int id)
        {
            m.Delete(id);
            v.Msg("Deleted");
        }

        public void Show()
        {
            v.Show(m.GetAll());
        }

        public void Total()
        {
            v.Total(m.Total());
        }
    }

    class Program
    {
        static void Main()
        {
            var c = new Controller(new Model(), new View());

            while (true)
            {
                Console.WriteLine("1. Add\n2. Delete\n3. List\n4. Total\n5. Exit");
                var option = int.Parse(Console.ReadLine());

                if (option == 1)
                {
                    Console.Write("Name: ");
                    var n = Console.ReadLine();

                    Console.Write("Amount: ");
                    var a = decimal.Parse(Console.ReadLine());

                    c.Add(n, a);
                }
                else if (option == 2)
                {
                    Console.Write("ID: ");
                    c.Delete(int.Parse(Console.ReadLine()));
                }
                else if (option == 3)
                {
                    c.Show();
                }
                else if (option == 4)
                {
                    c.Total();
                }
                else if (option == 5)
                {
                    Console.WriteLine("Ty for using!");
                    break;
                }
            }
        }
    }
}
