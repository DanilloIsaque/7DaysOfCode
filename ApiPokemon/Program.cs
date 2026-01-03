using System;
using System.Net.Http;
using System.Text.Json;
using ApiPokemon.Models;

HttpClient client = new HttpClient();
var url = "https://pokeapi.co/api/v2/pokemon/1";
var response = await client.GetAsync(url);
if (response.IsSuccessStatusCode)
{
    var content = await response.Content.ReadAsStringAsync();
    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    try
    {
        var mascote = JsonSerializer.Deserialize<Mascote>(content, options);
        if (mascote != null)
        {
            Console.WriteLine(new string('-', 40));
            Console.WriteLine($"Nome Pokemon: {mascote.Name}");
            Console.WriteLine($"Altura: {mascote.Height}");
            Console.WriteLine($"Peso: {mascote.Weight}");
            Console.WriteLine("Habilidades:");
            if (mascote.Abilities != null)
            {
                foreach (var hab in mascote.Abilities)
                {
                    Console.WriteLine(hab.Ability?.Name?.ToUpper());
                }
            }
        }
        else
        {
            Console.WriteLine("Não foi possível desserializar o JSON.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro ao desserializar: {ex.Message}");
        Console.WriteLine(content);
    }
}
else
{
    Console.WriteLine($"Error: {response.StatusCode}");
}