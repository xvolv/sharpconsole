public class PokemonService
{
    private readonly PokemonRepository _repository = new PokemonRepository();
    public void RegisterPokemon(string name)
    {
        var pokemon = new Pokemon(name);
        _repository.Add(pokemon);

    }
    public void Train(string name, int amount)
    {
        var pokemon = _repository.GetByName(name);
        pokemon?.GainExperience(amount);

    }

    public List<Pokemon> GetPokemons() => _repository.GetAll();


}