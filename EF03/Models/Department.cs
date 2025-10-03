using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF03.Models
{
    internal class Department
    {
        [Key]
        public int id;
       public  string name;
         public ICollection<Employees> employees { set; get; }
    }
}
