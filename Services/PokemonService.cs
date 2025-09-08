using Taller1.Models;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace Taller1.Services
{
    public class PokemonService
    {
        private readonly HttpClient _httpClient;
        private const string API_URL = "https://pokeapi.co/api/v2/pokemon";

        public PokemonService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

    public async Task<Pokemon?> GetPokemonAsync(int id)
        {
            var response = await _httpClient.GetStringAsync($"{API_URL}/{id}");
            var pokemon =JsonConvert.DeserializeObject<Pokemon>(response);
            return pokemon;
        }
        public async Task<Pokemon?> GetPokemonAsync(string name)
        {
            var response = await _httpClient.GetStringAsync($"{API_URL}/{name}");
            var pokemon = JsonConvert.DeserializeObject<Pokemon>(response);
            return pokemon;
        }



        public async Task<List<Pokemon>> GetPokemonsAsync()
        {
            var response = await _httpClient.GetStringAsync(API_URL);
            var pokemonResponse = JsonConvert.DeserializeObject<PokemonAPIResponse>(response);
            var pokemons = pokemonResponse?.Results;
            foreach (var pokemon in pokemons!)
            {
                var infoPokemon = await GetPokemonAsync(pokemon.Name);
                pokemon.Weight = infoPokemon!.Weight ;
                pokemon.Height = infoPokemon!.Height ;
                pokemon.Id = infoPokemon!.Id ;
                pokemon.Sprites = infoPokemon!.Sprites ;

            }
            return pokemons;

        }
    }
}
