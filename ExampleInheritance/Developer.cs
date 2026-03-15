using System;
using System.Collections.Generic;
using System.Text;

namespace ExampleInheritance
{
    public class Developer : Employee
    {
        public Developer(string name, decimal salary):base(name, salary) { }

        public override decimal CalculateBonus()
        {
            return Salary * 0.10m;
        }

    }
}
