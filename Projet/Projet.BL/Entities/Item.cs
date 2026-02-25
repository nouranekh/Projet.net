using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet.BL.Entities
{
    public abstract class Item
    {
        [Key]
        public int Id { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public bool IsConsumed { get; set; } = false;

        public int ForestId { get; set; }
       

        
    }
}
