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
    var result = Walk(validationProgram);
    Debug.Assert(result == expected, $"❌ '{validationProgram}' walked {result} steps.");
    Console.WriteLine($"✅ '{validationProgram}', walked {result} steps.");
}

var walked = Walk(program);

Console.WriteLine($"🚂 Walked {walked} steps with program '{program}'");

int Walk(string program)
{
    char previousInstruction = 'r';
    int walked = 0;
    foreach (char instruction in program)
    {
        walked += WalkOne(previousInstruction, instruction);
        previousInstruction = instruction;
    }
    return walked;
}

int WalkOne(char start, char end)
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
