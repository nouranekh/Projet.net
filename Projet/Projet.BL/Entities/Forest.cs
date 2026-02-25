using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet.BL.Entities
{
    public class Forest
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = "Forêt Magique";

        public int GridSizeMin { get; set; } = -10;
        public int GridSizeMax { get; set; } = 10;

        public ICollection<Creature> Creatures { get; set; } = new List<Creature>();
        public ICollection<Item> Items { get; set; } = new List<Item>();
    }
}
