using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Models.DTO
{
    public class HouseDocumentsFlatsDTO
    {
        public DocumentS document { get; set; }
        public List<House> houses { get; set; }    
        public List<Flat> flat { get; set; }
    }
}
