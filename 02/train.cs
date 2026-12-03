using System.Diagnostics;

string track = await File.ReadAllTextAsync("track.txt");
track = track.Trim();

string program = await File.ReadAllTextAsync("input.txt");
program = program.Trim();

Dictionary<string, int> validations = new()
{
    { "roygbv", 11 },
    { "vbgyor", 30 },
    { "vvvvvv", 35 },
};

foreach (var validationProgram in validations.Keys)
{
    var expected = validations[validationProgram];
    Console.WriteLine($"❓ Validating '{validationProgram}', looking for {expected}.");
    var result = Walker.Walk(validationProgram, track);
    Debug.Assert(result == expected, $"❌ '{validationProgram}' walked {result} steps on track '{track}'.");
    Console.WriteLine($"✅ '{validationProgram}' walked {result} steps on track '{track}'.");
}

var walked = Walker.Walk(program, track);

Console.WriteLine($"🚂 Walked {walked} steps on track '{track}' with program '{program}'");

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