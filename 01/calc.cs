// Take the top n by count, n as dotnet run parameter
var top = int.Parse(args[0]);
var bottom = int.Parse(args.Length > 1 ? args[1] : args[0]);

var content = await File.ReadAllLinesAsync("input.txt");

Dictionary<int, int> counts = content.GroupBy(x => int.Parse(x)).ToDictionary(g => g.Key, g => g.Count());

var sortedCounts = counts.OrderByDescending(x => x.Value);

var topNProduct = sortedCounts.Take(top).Aggregate(1, (acc, x) => acc * x.Key);

var bottomNProduct = sortedCounts.TakeLast(bottom).Aggregate(1, (acc, x) => acc * x.Key);

Console.WriteLine($"Top {top} product: {topNProduct}");
Console.WriteLine($"Bottom {bottom} product: {bottomNProduct}");