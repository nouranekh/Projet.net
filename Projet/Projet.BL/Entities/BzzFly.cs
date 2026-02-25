using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet.BL.Entities
{
    public class BzzFly : Bug
    {
        public int WingCount { get; set; } = 2;
        public int FlySpeed { get; set; } = 3;

       
    }
}
