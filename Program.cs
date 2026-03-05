using Terninger;

List<Dice> terninger = [];

Console.WriteLine("Hvor mange terninger vil du have?");
var antal = int.Parse(Console.ReadLine() ?? string.Empty);

Console.WriteLine("Hvor mange sider skal terningerne have?");
var sides = int.Parse(Console.ReadLine() ?? string.Empty);

terninger.AddRange(
    Enumerable.Range(0, antal)
        .Select(_ => new Dice(sides)) 
);

Console.WriteLine("Hvor mange gange vil du rulle hver terning?");
var rolls = int.Parse(Console.ReadLine() ?? string.Empty);

var totalSum = 0;
foreach (var t in terninger.Select((d, idx) => new { Dice = d, Id = idx + 1 }))
{
    Console.WriteLine($"\nTerning {t.Id}:");
    var results = t.Dice.Roll(rolls);
    Console.WriteLine(string.Join(" ", results));
    var terningSum = results.Sum();
    Console.WriteLine($"Sum: {terningSum}");

    totalSum += terningSum;
}

var totalRolls = antal * rolls;
var gennemsnit = totalSum / (double)totalRolls;

Console.WriteLine($"\nSummen af alle terninger: {totalSum}");
Console.WriteLine($"Gennemsnittet af alle terninger: {gennemsnit:F2}");
Console.ReadLine();