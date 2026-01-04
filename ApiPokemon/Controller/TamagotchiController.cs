using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using ApiPokemon.Models;
using ApiPokemon.Service;
using ApiPokemon.View;

namespace ApiPokemon.Controller
{
    public class TamagotchiController
    {
        private readonly PokemonService _service;
        private readonly Menu _view;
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

        public TamagotchiController(HttpClient client, Menu view)
        {
            var http = client ?? new HttpClient();
            _service = new PokemonService(http);
            _view = view ?? throw new ArgumentNullException(nameof(view));
        }

        public async Task RunAsync()
        {
            _view.RenderWelcome();
            _playerName = _view.PromptPlayerName() ?? _playerName;

            bool running = true;
            while (running)
            {
                var option = _view.GetMainMenuChoice();
                switch (option)
                {
                    case 1:
                        await AdoptionFlowAsync();
                        break;
                    case 2:
                        await ManageAdoptedMenuAsync();
                        break;
                    case 3:
                        running = false;
                        Console.WriteLine("Até a próxima aventura!");
                        break;
                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.");
                        break;
                }
            }
        }

        private async Task AdoptionFlowAsync()
        {
            bool inAdoption = true;
            while (inAdoption)
            {
                var choice = _view.GetSpeciesChoice(_species);
                if (choice == _species.Length + 1)
                {
                    inAdoption = false;
                    break;
                }

                if (choice < 1 || choice > _species.Length)
                {
                    Console.WriteLine("Opção inválida.");
                    continue;
                }

                var species = _species[choice - 1];
                var mascote = await _service.GetPokemonAsync(species.Id);
                if (mascote == null)
                {
                    Console.WriteLine("Não consegui obter informações sobre essa espécie. Tente outra.");
                    continue;
                }

                _view.ShowMascoteCard(mascote);

                if (_view.ConfirmAdoption())
                {
                    _adopted.Add(mascote);
                    _view.ShowAdoptionSuccess(_playerName, mascote.Name);
                }
                else
                {
                    Console.WriteLine("Que pena! Você pode escolher outro mascote.");
                }
            }
        }

        private async Task ManageAdoptedMenuAsync()
        {
            if (_adopted.Count == 0)
            {
                _view.ShowAdopted(_adopted, _playerName);
                return;
            }

            while (true)
            {
                _view.ShowAdopted(_adopted, _playerName);
                Console.WriteLine();
                Console.Write("Escolha o número do mascote para interagir (0 para voltar): ");
                var input = Console.ReadLine();
                if (!int.TryParse(input, out var idx))
                {
                    Console.WriteLine("Entrada inválida.");
                    continue;
                }

                if (idx == 0) break;
                if (idx < 1 || idx > _adopted.Count)
                {
                    Console.WriteLine("Número inválido.");
                    continue;
                }

                var m = _adopted[idx - 1];
                bool back = false;
                while (!back)
                {
                    Console.WriteLine();
                    Console.WriteLine($"O QUE VOCÊ DESEJA FAZER COM {m.Name.ToUpper()}?");
                    Console.WriteLine("1 - Saber como está");
                    Console.WriteLine("2 - Alimentar");
                    Console.WriteLine("3 - Brincar");
                    Console.WriteLine("4 - Dormir");
                    Console.WriteLine("5 - Voltar");
                    Console.Write("Escolha: ");
                    var opt = Console.ReadLine();
                    switch (opt)
                    {
                        case "1":
                            Console.WriteLine();
                            Console.WriteLine(m.GetStatus());
                            break;
                        case "2":
                            m.Feed();
                            Console.WriteLine();
                            Console.WriteLine($"(=^w^=) Mascote Alimentado. Alimentação: {m.Alimentacao}/10");
                            break;
                        case "3":
                            m.Play();
                            Console.WriteLine();
                            Console.WriteLine($"(>^_^)> Você brincou com {m.Name.ToUpper()}! Humor: {m.Humor}/10, Alimentação: {m.Alimentacao}/10");
                            break;
                        case "4":
                            m.Sleep();
                            Console.WriteLine();
                            Console.WriteLine($"(-_-) Zzz... {m.Name.ToUpper()} descansou. Sono: {m.Sono}/10");
                            break;
                        case "5":
                            back = true;
                            break;
                        default:
                            Console.WriteLine("Opção inválida.");
                            break;
                    }
                }
            }
        }
    }
}