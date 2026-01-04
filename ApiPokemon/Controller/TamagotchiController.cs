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
                        _view.ShowAdopted(_adopted, _playerName);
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
    }
}