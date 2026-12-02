// Take the top n by count, n as dotnet run parameter
var n = int.Parse(args[0]);

var content = await File.ReadAllLinesAsync("input.txt");

Dictionary<int, int> counts = content.GroupBy(x => int.Parse(x)).ToDictionary(g => g.Key, g => g.Count());

var sortedCounts = counts.OrderByDescending(x => x.Value).Take(n).ToList();

var topNProduct = sortedCounts.Aggregate(1, (acc, x) => acc * x.Key);

Console.WriteLine($"Top {n} product: {topNProduct}");