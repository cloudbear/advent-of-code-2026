using System.Diagnostics;

var map = await File.ReadAllLinesAsync("map.txt");

Dictionary<string, int> validations = new()
{
    { @"#...#
.....
.....
.....
#...#", 1 },
    { @".#..#
.....
.....
.#..#
.....", 1 },
    { @".....
.....
.##..
.##..
.....", 1 },
    { @"#.###
.##.#
##.##
.#.#.
.##.#", 1 },
};

foreach (var validationMap in validations.Keys)
{
    var expected = validations[validationMap];
    Console.WriteLine($"❓ Validating:\n{validationMap}\nlooking for {expected}.");
    var result = Map(validationMap.Split("\n"));
    Debug.Assert(result == expected, $"❌ Mapper found {result} tree squares instead of {expected}.");
    Console.WriteLine($"✅ Mapper found found {result} tree squares.");
}

// strategy:
// 1. get all potential top-left and top-right coordinate pairs
// 2. for each pair:
//    a. see if a left-edge exists:
//      i.   length = right - left
//      ii.  row for bottom-left is row + length
//      iii. if top-left x is a hit in row, that's a left edge
//    b. if left edge found:
//      i.   check for bottom-right x on that row
//      ii.  if hit, that's a square

// actually fuck that:
// 1. get all horizontal edges and canonicalise their profile:
//    - x start, length
//    - store the rows of those edges
// 2. find all pairs of horizontal edges with the same profile
// 3. filter that set for pairs whose length and y-diff is the same

static int Map(string[] map) {
    Dictionary<string, List<(int, int)>> hEdges = [];
    int y, x;
    for (y = 0; y < map.Length; y++)
    {
        string line = map[y];
        Console.WriteLine(line);
        List<int> lefts = [], rights = [];
        for (x = 0; x < line.Length; x++)
        {
            Console.WriteLine(x);
            if (line[x] == '#')
            {
                Console.WriteLine($"Found tree at {x}");
                lefts.Add(x);
                rights.Add(x);
            }
            // lefts.RemoveAt(-1);
            // rights.RemoveAt(0);
        }
        Console.WriteLine($"Ls {string.Join(", ", lefts)}");
        Console.WriteLine($"Rs {string.Join(", ", rights)}");
        foreach ((int l, int r) in lefts.SelectMany(a => rights, (a, b) => (a, b)).Where(pair => pair.b > pair.a))
        {
            Console.WriteLine($"{l}, {r}");
            string profile = $"x{l}l{r-l}";
            if (!hEdges.ContainsKey(profile))
            {
                hEdges.Add(profile, [(y, l)]);
            }
            else
            {
                hEdges[profile].Add((y, l));
            }
        }
    }

    int matches = 0;
    foreach (var profile in hEdges.Keys)
    {
        Console.WriteLine($"Checking profile {profile}");
        Console.WriteLine($"Found {hEdges[profile].Count} horizontal edges with {profile}");
        var ys = hEdges[profile];
        var candidates = ys.SelectMany(a => ys, (a, b) => (a, b)).Where(pair => pair.b.Item1 - pair.a.Item1 == pair.a.Item2).ToList();
        Console.WriteLine($"Checking candidates {candidates.Count} edges at {profile}");
        foreach (var (First, Second) in candidates)
        {
            Console.WriteLine($"Found candidate ({First.Item1}, {First.Item2}), ({Second.Item1}, {Second.Item2})");
        }
        matches += candidates.Count;
    }
    return matches;
}