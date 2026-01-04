using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using ApiPokemon.Models;

namespace ApiPokemon.Service
{
    public class PokemonService
    {
        private readonly HttpClient _client;
        private readonly JsonSerializerOptions _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        private readonly Random _rnd = new Random();

        public PokemonService(HttpClient client)
        {
            _client = client ?? new HttpClient();
        }

        public async Task<Mascote> GetPokemonAsync(int id)
        {
            try
            {
                var url = $"https://pokeapi.co/api/v2/pokemon/{id}";
                var resp = await _client.GetAsync(url);
                if (!resp.IsSuccessStatusCode) return null;

                var content = await resp.Content.ReadAsStringAsync();
                var mascote = JsonSerializer.Deserialize<Mascote>(content, _options);

                if (mascote != null)
                {
                    mascote.Alimentacao = _rnd.Next(0, 11);
                    mascote.Humor = _rnd.Next(0, 11);
                    mascote.Sono = _rnd.Next(0, 11);
                    mascote.Idade = 0;
                }

                return mascote;
            }
            catch
            {
                return null;
            }
        }
    }
}