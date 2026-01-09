public class PokemonRepository
{
    private readonly List<Pokemon> _pokemons = new List<Pokemon>();

    public void Add(Pokemon pokemon)
    {
        _pokemons.Add(pokemon);
    }
    public bool matchname(Pokemon p, string name)
    {
        return name.Equals(name, StringComparison.OrdinalIgnoreCase);
    }
    public Pokemon? GetByName(string name)
    {
        return _pokemons.FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }
    public List<Pokemon> GetAll() => _pokemons;
}




