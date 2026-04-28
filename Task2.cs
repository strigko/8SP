using System.Text.Json;
namespace _8._1SP
{

    class Recipe
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<string> Ingredients { get; set; }
        public string Instructions { get; set; }
    }

    class Model
    {
        private string file = "recipes.json";
        public List<Recipe> data = new List<Recipe>();
        private int nextId = 1;

        public void Load()
        {
            if (File.Exists(file))
            {
                var json = File.ReadAllText(file);
                data = JsonSerializer.Deserialize<List<Recipe>>(json) ?? new List<Recipe>();
                if (data.Count > 0)
                    nextId = data.Max(r => r.Id) + 1;
            }
        }

        public void Save()
        {
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(file, json);
        }

        public void Add(string name, string desc, List<string> ing, string inst)
        {
            data.Add(new Recipe { Id = nextId++, Name = name, Description = desc, Ingredients = ing, Instructions = inst });
            Save();
        }

        public void Delete(int id)
        {
            data.RemoveAll(r => r.Id == id);
            Save();
        }

        public void Edit(int id, string name, string desc, List<string> ing, string inst)
        {
            var r = data.FirstOrDefault(x => x.Id == id);
            if (r == null) return;

            r.Name = name;
            r.Description = desc;
            r.Ingredients = ing;
            r.Instructions = inst;

            Save();
        }

        public List<Recipe> GetAll() => data;
        public Recipe Get(int id) => data.FirstOrDefault(x => x.Id == id);
    }

    class Template
    {
        public string ListTemplate(List<Recipe> list)
        {
            if (list.Count == 0) return "No recipes";

            return string.Join("\n", list.Select(r => $"{r.Id}: {r.Name}"));
        }

        public string FullRecipe(Recipe r)
        {
            if (r == null) return "Not found";

            return $@"
ID: {r.Id}
Name: {r.Name}
Description: {r.Description}

Ingredients:
- {string.Join("\n- ", r.Ingredients)}

Instructions:
{r.Instructions}
";
        }
    }

    class View
    {
        Template t = new Template();

        public void ShowList(List<Recipe> list)
        {
            Console.WriteLine(t.ListTemplate(list));
        }

        public void ShowRecipe(Recipe r)
        {
            Console.WriteLine(t.FullRecipe(r));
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

        public void List()
        {
            v.ShowList(m.GetAll());
        }

        public void Show(int id)
        {
            v.ShowRecipe(m.Get(id));
        }

        public void Add()
        {
            Console.Write("Name: ");
            var name = Console.ReadLine();

            Console.Write("Description: ");
            var desc = Console.ReadLine();

            Console.Write("Ingredients [comma separated]: ");
            var ing = Console.ReadLine().Split(',').Select(x => x.Trim()).ToList();

            Console.Write("Instructions: ");
            var inst = Console.ReadLine();

            m.Add(name, desc, ing, inst);
            v.Msg("Added");
        }

        public void Delete(int id)
        {
            m.Delete(id);
            v.Msg("Deleted");
        }

        public void Edit(int id)
        {
            Console.Write("New name: ");
            var name = Console.ReadLine();

            Console.Write("New description: ");
            var desc = Console.ReadLine();

            Console.Write("Ingredients [comma separated]: ");
            var ing = Console.ReadLine().Split(',').Select(x => x.Trim()).ToList();

            Console.Write("Instructions: ");
            var inst = Console.ReadLine();

            m.Edit(id, name, desc, ing, inst);
            v.Msg("Updated");
        }
    }

    class Program
    {
        static void Main()
        {
            var model = new Model();
            model.Load();

            var controller = new Controller(model, new View());

            while (true)
            {
                Console.WriteLine("1. Add\n2. Delete\n3. Edit\n4. List\n5. Show\n6. Exit");
                var x = Console.ReadLine();

                if (x == "1") controller.Add();
                else if (x == "2")
                {
                    Console.Write("ID: ");
                    controller.Delete(int.Parse(Console.ReadLine()));
                }
                else if (x == "3")
                {
                    Console.Write("ID: ");
                    controller.Edit(int.Parse(Console.ReadLine()));
                }
                else if (x == "4") 
                    controller.List();
                else if (x == "5")
                {
                    Console.Write("ID: ");
                    controller.Show(int.Parse(Console.ReadLine()));
                }
                else if (x == "6") break;
            }
        }
    }
}
