using System.Diagnostics;

string track = await File.ReadAllTextAsync("track.txt");
track = track.Trim();

string program = await File.ReadAllTextAsync("input.txt");
program = program.Trim();

Dictionary<string, (int, string?)> validations = new()
{
    { "vrvbvg", (33, "rvvvbg") },
    { "groovyyoyo", (55, null) },
    { "roygbvroygbvroygbv", (103, null) },
};

foreach (var validationProgram in validations.Keys)
{
    var expected = validations[validationProgram];
    Console.WriteLine($"❓ Validating '{validationProgram}', looking for {expected.Item1}" + (expected.Item2 is null ? "" : $" and program {expected.Item2}"));
    var optimiseResult = Optimiser.Optimise(validationProgram, track);
    if (expected.Item2 is not null)
    {
        Debug.Assert(optimiseResult == expected.Item2, $"❌ '{validationProgram}' optimised to '{optimiseResult}'. Expected '{expected.Item2}'");
    }
    var walkResult = Walker.Walk(optimiseResult, track);
    Debug.Assert(walkResult == expected.Item1, $"❌ '{validationProgram}' optimised to '{optimiseResult}' and walked {walkResult} steps.");
    Console.WriteLine($"✅ '{validationProgram}' optimised to '{optimiseResult}' and walked {walkResult} steps on track {track}.");
}

var optimised = Optimiser.Optimise(program, track);
var walked = Walker.Walk(optimised, track);

Console.WriteLine($"🚂 Optimised program walked {walked} steps on track '{track}'.");
Console.WriteLine($"▶️ Initial program was '{program}'.");
Console.WriteLine($"⏩️ It was optimised to '{optimised}'.");

static class Optimiser
{
    public static string Optimise(string program, string track, char initial = 'r')
    {
        int index = track.IndexOf(initial);
        char longestNext = initial;
        List<char> longestTrackOrder = [initial];
        do
        {
            index--;
            if (index < 0) index = track.Length - 1;
            longestNext = track[index];
            if (longestNext != initial) longestTrackOrder.Add(longestNext);
        } while (longestNext != initial);

        Dictionary<char, string> optimisedInstructions = longestTrackOrder
            .Select(waypoint => new KeyValuePair<char, string>(waypoint, ""))
            .ToDictionary();
        
        foreach (char instruction in program)
        {
            optimisedInstructions[instruction] += instruction;
        }

        return optimisedInstructions.Aggregate("", (acc, val) => acc + val.Value);
    }
}

static class Walker
{
    public static int Walk(string program, string track)
    {
        char previousInstruction = 'r';
        int walked = 0;
        foreach (char instruction in program)
        {
            walked += WalkOne(previousInstruction, instruction, track);
            previousInstruction = instruction;
        }
        return walked;
    }

    private static int WalkOne(char start, char end, string track)
    {
        int startIndex = track.IndexOf(start);
        int endIndex = track.IndexOf(end);
        if (endIndex <= startIndex)
        {
            return track.Length - (startIndex - endIndex);
        }
        else
        {
            return endIndex - startIndex;
        }
    }
}