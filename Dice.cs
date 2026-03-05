namespace Terninger;

internal class Dice()
{
    private Random _random;
    private readonly int _eyes;

    public Dice(int eyes) : this()
    {
        _eyes = eyes;
        _random = new Random();
    }

    private int Roll() => _random.Next(1, _eyes + 1);
    public List<int> Roll(int amount) => Enumerable.Repeat(0, amount).Select(_ => Roll()).ToList();
}