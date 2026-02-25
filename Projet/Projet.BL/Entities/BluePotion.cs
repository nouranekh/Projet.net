using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet.BL.Entities
{
    public class BluePotion : Item
    {
        public int HealAmount { get; set; } = 15;
        public bool AffectsAll { get; set; } = true;

        
    }
}
