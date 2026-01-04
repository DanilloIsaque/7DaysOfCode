using ApiPokemon.Controller;
using ApiPokemon.Mapping;
using ApiPokemon.Service;
using ApiPokemon.View;
using AutoMapper;
using System.Net.Http;
using System.Threading.Tasks;

namespace ApiPokemon
{
    internal static class Program
    {
        private static async Task Main()
        {
            using var client = new HttpClient();
            var service = new PokemonService(client);
            var view = new Menu();
            var controller = new TamagotchiController(service, view);
            await controller.RunAsync();
        }
    }
}