using System;
using System.Collections.Generic;
using ApiPokemon.Models;

namespace ApiPokemon.View
{
    public class Menu
    {
        public void RenderWelcome()
        {
            Console.Clear();
            Console.WriteLine(new string('=', 40));
            Console.WriteLine("   Bem-vindo ao Mini Tamagotchi Pokémon!");
            Console.WriteLine("   Aqui você pode adotar e cuidar do seu mascote virtual.");
            Console.WriteLine(new string('=', 40));
        }

        public string? PromptPlayerName()
        {
            Console.Write("Qual o seu nome, treinador? ");
            var name = Console.ReadLine();
            Console.WriteLine();
            if (!string.IsNullOrWhiteSpace(name)) return name.Trim();
            return null;
        }

        public int GetMainMenuChoice()
        {
            Console.WriteLine();
            Console.WriteLine("=== Menu Principal ===");
            Console.WriteLine("1) Adoção de mascotes");
            Console.WriteLine("2) Ver mascotes adotados");
            Console.WriteLine("3) Sair do Jogo");
            Console.Write("Escolha uma opção: ");

            var input = Console.ReadLine();
            return int.TryParse(input, out var opt) ? opt : -1;
        }

        public int GetSpeciesChoice((int Id, string Display)[] species)
        {
            Console.WriteLine();
            Console.WriteLine("=== Adoção de Mascotes ===");
            for (int i = 0; i < species.Length; i++)
            {
                Console.WriteLine($"{i + 1}) {species[i].Display}");
            }

            Console.WriteLine($"{species.Length + 1}) Voltar");
            Console.Write("Escolha uma espécie para ver detalhes ou adotar: ");

            var input = Console.ReadLine();
            return int.TryParse(input, out var choice) ? choice : -1;
        }

        public void ShowMascoteCard(Mascote m)
        {
            Console.WriteLine();
            Console.WriteLine(new string('-', 40));
            Console.WriteLine($"Nome: {m.Name}");
            Console.WriteLine($"Altura: {m.Height}");
            Console.WriteLine($"Peso: {m.Weight}");
            Console.WriteLine("Habilidades:");
            if (m.Abilities != null)
            {
                foreach (var hab in m.Abilities)
                {
                    Console.WriteLine(" - " + (hab.Ability?.Name?.ToUpper() ?? "(nenhuma)"));
                }
            }
            Console.WriteLine(new string('-', 40));
        }

        public bool ConfirmAdoption()
        {
            Console.Write("Deseja adotar este mascote? (S/N): ");
            var adopt = Console.ReadLine();
            return !string.IsNullOrWhiteSpace(adopt) && adopt.Trim().ToUpper().StartsWith("S");
        }

        public void ShowAdoptionSuccess(string playerName, string mascoteName)
        {
            Console.WriteLine($"Parabéns, {playerName}! Você adotou {mascoteName.ToUpper()}");
        }

        public void ShowAdopted(IEnumerable<Mascote> adopted, string playerName)
        {
            Console.WriteLine();
            Console.WriteLine("=== Mascotes Adotados ===");
            var list = adopted as IList<Mascote> ?? new List<Mascote>(adopted);
            if (list.Count == 0)
            {
                Console.WriteLine("Você ainda não adotou nenhum mascote. Volte ao menu de adoção!");
                return;
            }

            for (int i = 0; i < list.Count; i++)
            {
                var m = list[i];
                Console.WriteLine(new string('-', 30));
                Console.WriteLine($"{i + 1}) {m.Name} - Altura: {m.Height} - Peso: {m.Weight}");
                if (m.Abilities != null)
                {
                    Console.WriteLine("Habilidades: ");
                    foreach (var a in m.Abilities)
                    {
                        Console.WriteLine(" - " + (a.Ability?.Name ?? "(desconhecida)"));
                    }
                }
            }
        }
    }
}