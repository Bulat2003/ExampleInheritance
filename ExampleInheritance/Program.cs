using ExampleInheritance;

Employee employee = new Employee("Булат", 100000);

Console.WriteLine(employee.CalculateBonus());


Employee employee1 = new Manager("Булат", 100000);

Console.WriteLine(employee1.CalculateBonus());


Employee employee2 = new Developer("Булат", 100000);

Console.WriteLine(employee2.CalculateBonus());
