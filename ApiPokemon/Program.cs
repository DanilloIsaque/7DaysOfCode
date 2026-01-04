using ApiPokemon.Controller;
using ApiPokemon.View;
using System.Net.Http;
using System.Threading.Tasks;

namespace ApiPokemon
{
    internal static class Program
    {
        private static async Task Main()
        {
            using var client = new HttpClient();
            var view = new Menu();
            var controller = new TamagotchiController(client, view);
            await controller.RunAsync();
        }
    }
}