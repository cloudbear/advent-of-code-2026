var filename = args[0];

if (!File.Exists(filename))
{
    Console.WriteLine($"File not found: {filename}");
    return;
}

// Take the top and bottom n, p items. If only one number is provided, use it for both.
int top = 0;
int bottom = 0;
if (!int.TryParse(args[1], out top) || top < 1)
{
    Console.WriteLine($"Invalid top value: {args[1]}");
    return;
}
else if (args.Length > 2)
{
    if (!int.TryParse(args[2], out bottom) || bottom < 1)
    {
        Console.WriteLine($"Invalid bottom value: {args[2]}");
        return;
    }
}
else
{
    bottom = top;
}

var content = await File.ReadAllLinesAsync(filename);

Dictionary<ulong, int> counts = content
    .GroupBy(x => ulong.Parse(x))
    .Where(x => x.Key > 0)
    .ToDictionary(g => g.Key, g => g.Count());

if (top > counts.Count)
{
    Console.WriteLine($"Not enough unique numbers to find the top {top} product.");
    return;
}
else if (bottom > counts.Count)
{
    Console.WriteLine($"Not enough unique numbers to find the bottom {bottom} product.");
    return;
}

var sortedCounts = counts.OrderByDescending(x => x.Value);
var topNProduct = sortedCounts
    .Take(top)
    .Aggregate(1UL, (acc, x) => acc * x.Key);
var bottomNProduct = sortedCounts
    .TakeLast(bottom)
    .Aggregate(1UL, (acc, x) => acc * x.Key);

if (topNProduct == 0)
{
    Console.WriteLine("Overflow on Top N");
}
if (bottomNProduct == 0)
{
    Console.WriteLine("Overflow on Bottom N");
}

Console.WriteLine($"Top {top} product: {topNProduct}");
Console.WriteLine($"Bottom {bottom} product: {bottomNProduct}");