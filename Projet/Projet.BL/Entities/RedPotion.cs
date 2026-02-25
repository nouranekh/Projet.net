using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet.BL.Entities
{
    public class RedPotion : Item
    {
        public int HealthBoost { get; set; } = 30;
        public bool SchtroumpfOnly { get; set; } = true;

        
    }
}
