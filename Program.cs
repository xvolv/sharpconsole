var service = new PokemonService();
service.RegisterPokemon("Pikachu");
service.RegisterPokemon("Charmander");

service.Train("Pikachu", 150);
service.Train("Charmander", 80);

var Pokemons = service.GetPokemons();
foreach (var pokemon in Pokemons)
{
    Console.WriteLine($"{pokemon.Name} - Level: {pokemon.Level}");
}