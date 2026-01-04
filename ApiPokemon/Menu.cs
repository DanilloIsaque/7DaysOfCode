using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using ApiPokemon.Models;

namespace ApiPokemon
{
    public class Menu
    {
        private readonly HttpClient _client;
        private readonly List<Mascote> _adopted = new();
        private string _playerName = "Jogador";

        private readonly (int Id, string Display)[] _species = new[]
        {
            (1, "Bulbasaur"),
            (4, "Charmander"),
            (7, "Squirtle"),
            (25, "Pikachu"),
            (133, "Eevee")
        };

        public Menu(HttpClient client)
        {
            _client = client ?? new HttpClient();
        }

        public async Task RunAsync()
        {
            BemVindo();
            JogadorInformacao();

            bool running = true;
            while (running)
            {
                MenuPrincipal();
                var key = Console.ReadLine();
                switch (key)
                {
                    case "1":
                        await AdocaoMenu();
                        break;
                    case "2":
                        MostrarAdotados();
                        break;
                    case "3":
                        running = false;
                        Console.WriteLine("Até a próxima aventura!");
                        break;
                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.");
                        break;
                }
            }
        }

        private void BemVindo()
        {
            Console.Clear();
            Console.WriteLine(new string('=', 40));
            Console.WriteLine("   Bem-vindo ao Mini Tamagotchi Pokémon!");
            Console.WriteLine("   Aqui você pode adotar e cuidar do seu mascote virtual.");
            Console.WriteLine(new string('=', 40));
        }

        private void JogadorInformacao()
        {
            Console.Write("Qual o seu nome, treinador? ");
            var name = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name)) _playerName = name.Trim();

            Console.WriteLine($"Olá, {_playerName}! Prepare-se para escolher seu primeiro mascote.");
            Console.WriteLine();
        }

        private void MenuPrincipal()
        {
            Console.WriteLine();
            Console.WriteLine("=== Menu Principal ===");
            Console.WriteLine("1) Adoção de mascotes");
            Console.WriteLine("2) Ver mascotes adotados");
            Console.WriteLine("3) Sair do Jogo");
            Console.Write("Escolha uma opção: ");
        }

        private async Task AdocaoMenu()
        {
            bool inAdoption = true;
            while (inAdoption)
            {
                Console.WriteLine();
                Console.WriteLine("=== Adoção de Mascotes ===");
                for (int i = 0; i < _species.Length; i++)
                {
                    Console.WriteLine($"{i + 1}) {_species[i].Display}");
                }
                Console.WriteLine($"{_species.Length + 1}) Voltar");
                Console.Write("Escolha uma espécie para ver detalhes ou adotar: ");

                var input = Console.ReadLine();
                if (!int.TryParse(input, out var choice) || choice < 1 || choice > _species.Length + 1)
                {
                    Console.WriteLine("Opção inválida.");
                    continue;
                }

                if (choice == _species.Length + 1)
                {
                    inAdoption = false;
                    break;
                }

                var species = _species[choice - 1];
                var mascote = await FetchMascoteAsync(species.Id);
                if (mascote == null)
                {
                    Console.WriteLine("Não consegui obter informações sobre essa espécie. Tente outra.");
                    continue;
                }

                MostrarCard(mascote);

                Console.Write("Deseja adotar este mascote? (S/N): ");
                var adopt = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(adopt) && adopt.Trim().ToUpper().StartsWith("S"))
                {
                    _adopted.Add(mascote);
                    Console.WriteLine($"Parabéns, {_playerName}! Você adotou {mascote.Name.ToUpper()}");
                }
                else
                {
                    Console.WriteLine("Que pena! Você pode escolher outro mascote.");
                }
            }
        }

        private void MostrarAdotados()
        {
            Console.WriteLine();
            Console.WriteLine("=== Mascotes Adotados ===");
            if (_adopted.Count == 0)
            {
                Console.WriteLine("Você ainda não adotou nenhum mascote. Volte ao menu de adoção!");
                return;
            }

            for (int i = 0; i < _adopted.Count; i++)
            {
                var m = _adopted[i];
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

        private void MostrarCard(Mascote m)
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

        private async Task<Mascote> FetchMascoteAsync(int id)
        {
            try
            {
                var url = $"https://pokeapi.co/api/v2/pokemon/{id}";
                var resp = await _client.GetAsync(url);
                if (!resp.IsSuccessStatusCode) return null;

                var content = await resp.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var mascote = JsonSerializer.Deserialize<Mascote>(content, options);
                return mascote;
            }
            catch
            {
                return null;
            }
        }
    }
}
