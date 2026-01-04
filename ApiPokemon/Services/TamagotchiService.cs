using ApiPokemon.Models;
using AutoMapper;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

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

        private readonly IMapper _mapper;

        public PokemonService(IMapper mapper)
        {
            _mapper = mapper;
        }

        public MascoteDto CriarMascote(Mascote mascote)
        {
            return _mapper.Map<MascoteDto>(mascote);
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
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
    }
}