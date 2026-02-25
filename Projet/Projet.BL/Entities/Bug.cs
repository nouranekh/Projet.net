using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet.BL.Entities
{
    public abstract class Bug : Creature
    {
        public int AttackDamage { get; set; } = 10;
        public int Speed { get; set; } = 1;

       
    }
}
