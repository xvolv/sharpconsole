public class Pokemon
{
    //add events level-up notification
    public event Action<int> LeveledUp;
    public string Name { get; set; }
    private int _level = 1;
    public int Level
    {
        get { return _level; }
        private set { _level = value; }
    }
    public Pokemon(string name)
    {
        Name = name;
    }
    public void GainExperience(int amount)
    {
        Level += amount;
        // Trigger level-up event
        LeveledUp?.Invoke(amount);
    }
}