using System;
using System.Collections.Generic;
using System.Text;

namespace ExampleInheritance
{
    public class Manager : Employee
    {
        public Manager(string name, decimal salary):base(name, salary) { }

        public override decimal CalculateBonus()
        {
            return Salary * 0.30m;
        }



    }
}
