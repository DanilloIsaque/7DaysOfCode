using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace ApiPokemon
{
    internal static class Program
    {
        // Program entry – create HttpClient and start the console UI
        private static async Task Main()
        {
            using var client = new HttpClient();
            var menu = new Menu(client);
            await menu.RunAsync();
        }
    }
}