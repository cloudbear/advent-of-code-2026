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
    // 1. Get the coordinates of all Trees.
    // 2. Inspect each coordinate A as the top-left of a potential square:
    //    - find another coordinate B where x = A.x and y > A.y
    //      i.e. on the same row, to the right
    //    - find another coordinate C where y = A.y and x > A.x
    //      i.e. on the same column, below
    //    - filter the combinations of Bs and Cs for pairs equidistant from A
    //      i.e. B's y-distance from A is the same as C's x-distance from A
    //    - find a final coordinate D where x = C.x and y = B.y
    //      i.e. on the same row as C and the same column as B
    // Essentially we're walking a tree for each top-left Tree, with left branches
    // pointing down the y-axis and right branches pointing right along the x-axis,
    // stopping when we find a left-branch node from a B that's the same as a
    // right-branch node from a C.

    int y = 0, x = 0;
    List<Coord> treeCoordinates = map.SelectMany(row =>
    {
        x = 0;
        List<Coord> rowCoords = row.Select(cell =>
        {
            if (cell == '#')
            {
                return new Coord(x++, y);
            }
            else
            {
                x++;
                return null;
            }
        }).Where(coord => coord != null).ToList() as List<Coord>;
        y++;
        return rowCoords;
    }).ToList();

    int squares = 0;
    foreach (var A in treeCoordinates)
    {
        // Console.WriteLine($"Checking A {A.X}, {A.Y}");

        // Bs are trees that could be the top-right of a square where A is the top-left
        List<Coord> Bs = [.. treeCoordinates.Where(b => b.X == A.X && b.Y > A.Y)];
        // Console.WriteLine($"  Found {Bs.Count} Bs where X == {A.X} and Y > {A.Y}");

        // Cs are trees that could be the bottom-left of a square where A is the top-left
        List<Coord> Cs = [.. treeCoordinates.Where(c => c.Y == A.Y && c.X > A.X)];
        // Console.WriteLine($"  Found {Cs.Count} Cs where Y == {A.Y} and X > {A.X}");

        // Bs and Cs that could be part of the same square must be the same distance from A
        // A BC is a qualifying pair
        // List<(Coord, Coord)> candidateBCs = [.. Bs.SelectMany(b => Cs, (B, C) => (B, C))];
        // Console.WriteLine($"  Candidate BCs: {candidateBCs.Count}");
        List<(Coord, Coord)> BCs = [.. Bs.SelectMany(b => Cs, (B, C) => (B, C)).Where(BC => BC.B.Y - A.Y == BC.C.X - A.X)];
        // Console.WriteLine($"  BCs: {goodBCs.Count}");

        // Ds are trees that sit on the intersection of a C's row and a B's column for a BC
        foreach (var BC in BCs)
        {
            // Console.WriteLine($"  Checking BC {BC.Item1.X}, {BC.Item1.Y} and {BC.Item2.X}, {BC.Item2.Y} for Ds");
            List<Coord> Ds = [.. treeCoordinates.Where(d => d.Y == BC.Item1.Y && d.X == BC.Item2.X)];
            // Console.WriteLine($"    DS: {goodDs.Count}");
            squares += Ds.Count;
        }
    }
    return squares;
}

record Coord(int X, int Y) {}
