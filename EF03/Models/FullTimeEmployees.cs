using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF03.Models
{
    internal class FullTimeEmployees:Employees 
    {
        public decimal MonthlaySalary { set; get; }
        public override string ToString()
        {
            return $"name={name},id={Id},Email]={Email},Addrees={Address},MonthlaySalary={MonthlaySalary}";
        }
    }
}
