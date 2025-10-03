using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF03.Models
{
    internal class Employees
    {
        public string name { set; get; } = string.Empty;
        public int Id { set; get; }
        public string Email { get; set; } = string.Empty;
        public string Address { set; get; } = string.Empty;
        public Department department { set; get; } = default!;
        public int? DepatmentId { set; get; }
    }
}
