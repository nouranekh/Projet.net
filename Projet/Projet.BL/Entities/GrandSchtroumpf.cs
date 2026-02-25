using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet.BL.Entities
{
    public class GrandSchtroumpf : Schtroumpf
    {
        public int LeadershipLevel { get; set; } = 5;
        public bool HasRedPotion { get; set; } = true;

        
    }
}
