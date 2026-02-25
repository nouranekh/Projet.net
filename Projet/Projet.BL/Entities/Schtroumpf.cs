using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet.BL.Entities
{
    public class Schtroumpf : Creature
    {
        public int BaiesCollected { get; set; } = 0;
        public bool IsAlive { get; set; } = true;

       
    }
}
