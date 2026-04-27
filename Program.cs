using System;
using System.Xml.Linq;
var doc = new XDocument(
    new XElement("employees",
        new XElement("employee",
            new XAttribute("id", 1),
            new XAttribute("name", "Ali"),
            new XAttribute("position", "Developer")),
        new XElement("employee",
            new XAttribute("id", 2),
            new XAttribute("name", "Sara"),
            new XAttribute("position", "Manager"))
    )
);

doc.Save("employees.xml");

doc = XDocument.Load("employees.xml");

doc.Root!.Add(
    new XElement("employee",
        new XAttribute("id", 3),
        new XAttribute("name", "John"),
        new XAttribute("position", "Tester"))
);

var emp = doc.Root.Elements("employee")
    .FirstOrDefault(e => (int)e.Attribute("id") == 1);

if (emp != null)
{
    emp.SetAttributeValue("position", "Senior Developer");
}

doc.Save("employees.xml");


//Task1


var employees = new List<Employee>()
{
    new Employee
    {
        Id=1,
        Name= "Muhammadsoleh",
        Age = 19,
        Department= "Designer",
        Salary=1000

    },
    new Employee { Id = 2, Name = "Ali", Age = 25, Department = "IT", Salary = 1200 },
    new Employee { Id = 3, Name = "Sara", Age = 30, Department = "HR", Salary = 1500 },
    new Employee { Id = 4, Name = "John", Age = 28, Department = "IT", Salary = 2000 },
    new Employee { Id = 5, Name = "Anna", Age = 35, Department = "Finance", Salary = 2500 },
    new Employee { Id = 6, Name = "Mike", Age = 40, Department = "IT", Salary = 3000 }
};


//Task1
var q1 = employees
    .OrderBy(e => e.Department)
    .ThenByDescending(e => e.Salary);


var q2 = employees
    .GroupBy(e => e.Department)
    .SelectMany(g => g);


var q3 = employees
    .Select(e=>e.Department)
    .Distinct();


var q4 = employees
    .OrderBy(e=>e.Id)
    .Skip(1)
    .Take(3);

bool hasHighSalary = employees.Any(e=>e.Salary>2500);
bool allAdults = employees.All(e=>e.Age>18);

var richest = employees.MaxBy(e=>e.Salary);


var q7 = employees
    .GroupBy(e=>e.Department)
    .Select(g=>new
    {
        Dept = g.Key,
        AvgSalary=g.Average(e=>e.Salary)
    });

var q8 = employees
    .FirstOrDefault(e=>e.Department == "IT");

var q9 = employees
    .ToDictionary(e => e.Id, e => e.Name);

var q10 = employees
    .OrderBy(e => e.Age)
    .Reverse()
    .TakeWhile(e => e.Age > 30);

var names = employees.Select(e => e.Name);
var ages = employees.Select(e => e.Age);

var q11 = names.Zip(ages, (n, a) => $"{n} - {a}");



//Task2

class ProductService
{
    private List<Product> _products = new();

    // CREATE
    public void Add(Product product)
    {
        _products.Add(product);
    }

    // READ
    public List<Product> GetAll()
    {
        return _products;
    }

    public Product? GetById(int id)
    {
        return _products.FirstOrDefault(p => p.Id == id);
    }

    // UPDATE
    public void Update(Product product)
    {
        var existing = GetById(product.Id);
        if (existing != null)
        {
            existing.Name = product.Name;
            existing.Price = product.Price;
        }
    }

    // DELETE
    public void Delete(int id)
    {
        var product = GetById(id);
        if (product != null)
            _products.Remove(product);
    }

    // Extra Method 1 (Filter)
    public List<Product> GetExpensive(double minPrice)
    {
        return _products.Where(p => p.Price >= minPrice).ToList();
    }

    // Extra Method 2 (Aggregation)
    public double GetAveragePrice()
    {
        return _products.Any() ? _products.Average(p => p.Price) : 0;
    }
}

//Task3

