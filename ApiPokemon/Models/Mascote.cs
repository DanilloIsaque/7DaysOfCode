using System;
using System.Collections.Generic;
using System.Text;

namespace ApiPokemon.Models
{
    public class Mascote
    {
        public string Name { get; set; }
        public int Height { get; set; }
        public int Weight { get; set; }
        public List<Habilidades> Abilities { get; set; }
    }
}
