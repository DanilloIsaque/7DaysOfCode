namespace ApiPokemon.Models
{
    public class MascoteDto
    {
        public string Name { get; set; }
        public int Height { get; set; }
        public int Weight { get; set; }
        public List<string> Abilities { get; set; }

        public int Alimentacao { get; set; }
        public int Humor { get; set; }
        public int Sono { get; set; }
        public int Idade { get; set; }
    }
}