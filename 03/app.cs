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
    { @"#..#
.##.
.##.
#..#", 2 },
    { @"#...#
.....
..#.#
.....
#.#.#", 2 },
    { @"#...#..
.......
..#...#
.......
#...#..
.......
..#...#", 2 },
    { @".##..
.##.#
.....
#.##.
..##.", 2 },
    { @"#.#.#
.....
#.#.#
.....
#.#.#", 5 },
    { @"#####
#####
#####
#####
#####", 30 },
    // my additional validations
    { @"#...#
.#.#.
..##.
.###.
#...#", 3 },
    { @"#...#
.#.#.
..###
.####
#...#", 4 },
    { @"#...#
#.#..
..#.#
#.#..
#.#.#", 3 },
};

foreach (var validationMap in validations.Keys)
{
    var expected = validations[validationMap];
    Console.WriteLine($"❓ Validating:\n{validationMap}\nlooking for {expected}.");
    var result = Map(validationMap.Split("\n"));
    Debug.Assert(result == expected, $"❌ Mapper found {result} tree squares instead of {expected}.");
    Console.WriteLine($"✅ Mapper found found {result} tree squares.");
}

var stopwatch = Stopwatch.StartNew();

var squares = Map(map);

stopwatch.Stop();

Console.WriteLine($"🌲 Found {squares} squares in map.");
Console.WriteLine($"⏱️ Took {stopwatch.ElapsedMilliseconds} ms.");

static int Map(string[] map)
{
    // 1. Get the coordinates of all trees
    // 2. For each coordinate:
    //    a. find the trees to the right
    //    b. make a square for each as a Top Edge
    //    c. test the square

    int y = 0, x = 0;
    List<Point> trees = map.SelectMany(row =>
    {
        x = 0;
        List<Point> rowTrees = row.Select(cell =>
        {
           if (cell == '#') return new Point(x++, y);
           else x++;
           return null;
        }).Where(point => point is not null).ToList() as List<Point>;
        y++;
        return rowTrees;
    }).ToList();

    int squares = 0;
    foreach (var tree in trees)
    {
        var topEdges = trees.Where(otherTree => otherTree.Y == tree.Y && otherTree.X > tree.X)
            .Select(otherTree => new Edge(tree, otherTree));
        foreach (var topEdge in topEdges)
        {
            squares += Square.FromTopEdge(topEdge).Test(map) ? 1 : 0;
        }
    }
    return squares;
};

record Point(int X, int Y)
{
    public bool Test(string[] map)
    {
        string? mapY = map.ElementAtOrDefault(Y);
        if (mapY is null) return false;
        char? mapX = mapY.ElementAtOrDefault(X);
        return mapX == '#';
    }

    public override string ToString() => $"({X}, {Y})";
}

record Edge(Point Start, Point End)
{
    public Edge Rotate90()
    {
        var xLength = End.X - Start.X;
        var yLength = End.Y - Start.Y;
        var newStart = End;
        var newEndX = newStart.X - yLength;
        var newEndY = newStart.Y + xLength;
        var newEnd = new Point(newEndX, newEndY);
        return new Edge(newStart, newEnd);
    }

    public bool Test(string[] map) => Start.Test(map) && End.Test(map);

    public override string ToString()
    {
        return $"{Start} -> {End}";
    }
}

record Square(Edge Top, Edge Right, Edge Bottom, Edge Left)
{
    static public Square FromTopEdge(Edge top)
    {
        var right = top.Rotate90();
        var bottom = right.Rotate90();
        var left = bottom.Rotate90();
        return new Square(top, right, bottom, left);
    }

    public bool Test(string[] map) =>
        Top.Test(map) &&
        Right.Test(map) &&
        Bottom.Test(map) &&
        Left.Test(map);

    public override string ToString()
    {
        return $"{Top.Start}────{Right.Start}\n│              │\n│              │\n{Left.Start}────{Bottom.Start}";
    }
}