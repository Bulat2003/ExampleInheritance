using System;
using System.Collections.Generic;
using System.Text;

namespace ExampleInheritance
{
    public class Employee
    {
        public string Name { get; set; }
        public decimal Salary { get; set; }


        public virtual decimal CalculateBonus()
        {
            return 0;
        }


        public Employee(string name, decimal salary) 
        {
            Name = name;
            Salary = salary;
        }

    }
}
