using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Models.Intetface
{
    public class Person
    {
       int personId { get; set; }
       string name { get; set; }
       DateOnly dob { get; set; }
       string email { get; set; }
       int phone { get; set; }
       string comment { get; set; }
    }
}
