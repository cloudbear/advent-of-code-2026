using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;

// check my curried functions work
Debug.Assert(Append(5)(12) == 125);
Debug.Assert(Backspace()(123) == 12);
Debug.Assert(Multiply(5)(9) == 45);
Debug.Assert(Divide(2)(5) == 2);
Debug.Assert(Divide(2)(4) == 2);
Debug.Assert(Octal()(12) == 14);
Debug.Assert(Replace("4", "5")(148) == 158);

// validate against the example from the task
Dictionary<string, int> validations = new(){
    { "[9] [*9] [/2] [1->9] [oct] [bksp]", 4268 },
};

foreach (var validation in validations)
{
    var validationButtons = validation.Key;
    var expected = validation.Value;
    Console.WriteLine($"❓ Validating: ( {validationButtons} ) looking for {expected} sum of reachable numbers.");
    var result = FindSumOfButtons(validationButtons);
    Debug.Assert(result == expected, $"❌ Button evaluation found {result} sum of reachable numbers instead of {expected}.");
    Console.WriteLine($"✅ Button evaluation found {result} sum of reachable numbers.");
}

Dictionary<string, int> validationsUnlimitedDepth = new()
{
    { "[9] [*9] [/2] [1->9] [oct] [bksp]", 35332647 },
};

foreach (var validation in validationsUnlimitedDepth)
{
    var validationButtons = validation.Key;
    var expected = validation.Value;
    Console.WriteLine($"❓ Validating: ( {validationButtons} ) looking for {expected} sum of reachable numbers with unlimited presses.");
    var result = FindSumOfButtons(validationButtons, int.MaxValue);
    Debug.Assert(result == expected, $"❌ Button evaluation found {result} sum of reachable numbers instead of {expected}.");
    Console.WriteLine($"✅ Button evaluation found {result} sum of reachable numbers.");
}

var buttons = await File.ReadAllTextAsync("buttons.txt");
buttons = buttons.Trim();

var stopwatch = Stopwatch.StartNew();

int total = FindSumOfButtons(buttons);

stopwatch.Stop();

Console.WriteLine($"🟰 Found {total} sum of reachable numbers from {buttons}.");
Console.WriteLine($"⏱️ Took {stopwatch.ElapsedMilliseconds} ms.");

stopwatch = Stopwatch.StartNew();

total = FindSumOfButtons(buttons, int.MaxValue);

stopwatch.Stop();

Console.WriteLine($"🟰 Found {total} sum of reachable numbers from {buttons} with unlimited presses.");
Console.WriteLine($"⏱️ Took {stopwatch.ElapsedMilliseconds} ms.");

static int FindSumOfButtons(string buttons, int depth = 3)
{
    var operations = buttons.Trim().Split(' ').Select(GetDelegate);
    HashSet<int> found = [0];
    HashSet<int> frontier = [0];
    for (int i = 0; i < depth && frontier.Count != 0; i++)
    {
        HashSet<int> next = [];
        foreach (var node in frontier)
        {
            foreach (var operation in operations)
            {
                var result = operation(node);
                // the microwave buttons don't do anything if the result is larger than the four-digit display
                if (result > 9999) continue;
                if (found.Add(result)) next.Add(result);
            }
        }
        frontier = next;
    }
    return found.Aggregate((acc, val) => acc + val);
}

// Turns a button instruction into a curried delegate ButtonOperation function
// preloaded with the value from the button (if applicable).
static ButtonOperation GetDelegate(string button)
{
    var operation = button.Trim('[', ']');
    int.TryParse(Digit().Match(operation).Value, out var buttonValue);
    return operation switch
    {
        "oct" => Octal(),
        "bksp" => Backspace(),
        _ when IsAppend().IsMatch(operation) => Append(buttonValue),
        _ when IsDivide().IsMatch(operation) => Divide(buttonValue),
        _ when IsMultiply().IsMatch(operation) => Multiply(buttonValue),
        _ when IsReplace().IsMatch(operation) && operation.Split("->") is [var a, var b] => Replace(a, b),
        _ => throw new ArgumentException($"Unknown button: {button}"),
    };
}

partial class Program
{
    [GeneratedRegex(@"^\d$")]
    public static partial Regex IsAppend();

    [GeneratedRegex(@"^\/\d$")]
    public static partial Regex IsDivide();

    [GeneratedRegex(@"^\*\d$")]
    public static partial Regex IsMultiply();

    [GeneratedRegex(@"^\d->\d$")]
    public static partial Regex IsReplace();

    [GeneratedRegex(@"\d+")]
    public static partial Regex Digit();

    delegate int ButtonOperation(int current);

    static ButtonOperation Append(int buttonValue) => current => current * 10 + buttonValue;
    static ButtonOperation Backspace() => current => (int)Math.Floor(Decimal.Divide(current, 10));
    static ButtonOperation Multiply(int buttonValue) => current => current * buttonValue;
    static ButtonOperation Divide(int buttonValue) => current => current / buttonValue;
    static ButtonOperation Octal() => current => int.Parse(Convert.ToString(current, 8));
    static ButtonOperation Replace(string replace, string with) => current => int.Parse(Convert.ToString(current).Replace(replace, with));
}

