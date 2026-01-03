using System;
using System.Collections.Generic;
using System.Text;

namespace ApiPokemon.Models
{
    public class Habilidades
    {
        public AbilityDetail Ability { get; set; }
        public bool Is_Hidden { get; set; }
        public int Slot { get; set; }
    }

    public class AbilityDetail
    {
        public string Name { get; set; }
        public string Url { get; set; }
    }
}
