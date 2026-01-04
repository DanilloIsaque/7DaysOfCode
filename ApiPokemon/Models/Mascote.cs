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

        public int Alimentacao { get; set; }
        public int Humor { get; set; }       
        public int Sono { get; set; }       
        public int Idade { get; set; }      

        public void Play()
        {
            if (Alimentacao > 0) Alimentacao = Math.Max(0, Alimentacao - 1);
            Humor = Math.Min(10, Humor + 1);
        }

        public void Feed(int pontos = 3)
        {
            Alimentacao = Math.Min(10, Alimentacao + pontos);
            if (pontos > 0)
            {
                Humor = Math.Min(10, Humor + 1);
            }
        }

        public void Sleep(int pontosSono = 3)
        {
            Sono = Math.Min(10, Sono + pontosSono);
            if (Alimentacao > 0) Alimentacao = Math.Max(0, Alimentacao - 1);
        }

        public string GetStatus()
        {
            string alimentacaoMsg = Alimentacao >= 7 ? $"{Name.ToUpper()} está bem alimentado!"
                : Alimentacao <= 3 ? $"{Name.ToUpper()} está com fome!" : $"{Name.ToUpper()} está razoavelmente alimentado.";
            string humorMsg = Humor >= 7 ? $"{Name.ToUpper()} está feliz!"
                : Humor <= 3 ? $"{Name.ToUpper()} está triste!" : $"{Name.ToUpper()} está neutro.";
            string sonoMsg = Sono >= 7 ? $"{Name.ToUpper()} está descansado!"
                : Sono <= 3 ? $"{Name.ToUpper()} está com sono!" : $"{Name.ToUpper()} está acordado.";

            return $"{alimentacaoMsg}\n{humorMsg}\n{sonoMsg}";
        }
    }
}