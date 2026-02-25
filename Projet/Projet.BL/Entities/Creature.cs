using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Projet.BL.Entities
{
    public abstract class Creature
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public int Health { get; set; } = 100;
        public int X { get; set; }
        public int Y { get; set; }

        public int ForestId { get; set; }
        public Forest Forest { get; set; } = null!;


    }
}
