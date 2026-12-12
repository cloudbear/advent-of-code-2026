using System.Diagnostics;
using System.Text.RegularExpressions;

Debug.Assert(PressButton("[oct]", 8) == 10);
Debug.Assert(PressButton("[bksp]", 10) == 1);
Debug.Assert(PressButton("[*2]", 2) == 4);
Debug.Assert(PressButton("[/2]", 8) == 4);
Debug.Assert(PressButton("[/2]", 9) == 4);
Debug.Assert(PressButton("[4]", 4) == 44);
Debug.Assert(PressButton("[4->5]", 45) == 55);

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

var buttons = await File.ReadAllTextAsync("buttons.txt");
buttons = buttons.Trim();

var stopwatch = Stopwatch.StartNew();

int total = FindSumOfButtons(buttons);

stopwatch.Stop();

Console.WriteLine($"🟰 Found {total} sum of reachable numbers from {buttons}.");
Console.WriteLine($"⏱️ Took {stopwatch.ElapsedMilliseconds} ms.");

static int FindSumOfButtons(string buttons, int presses = 3)
{
    var permutations = Permutate(buttons, presses);
    List<int> results = [.. permutations.Select(p => EvaluateButtonPresses(p))];
    var sum = results.Distinct().Aggregate(0, (acc, val) => acc + val);
    return sum;
}

static List<List<string>> Permutate(string buttons, int depth)
{
    List<string> buttonsArray = [.. buttons.Split(' ')];
    HashSet<string> productiveStarters = [];
    foreach (var button in buttonsArray)
    {
        if (Classify(button) == ButtonType.ProductiveStarter)
        {
            productiveStarters.Add(button);
        }
    }

    // find all permutations
    List<List<string>> permutations = [];
    for (int i = 1; i <= depth; i++)
    {
        permutations.AddRange(CartesianProduct(Enumerable.Repeat(buttonsArray, i).ToList()));
    }

    // filter out any with non-productive starters
    permutations = [.. permutations.Where(p => productiveStarters.Contains(p.First()))];

    return permutations;
}

static ButtonType Classify(string button)
{
    
    var appendMatch = Append().Match(button);
    var replaceMatch = Replace().Match(button);
    if (appendMatch.Success || replaceMatch.Success)
    {
        return ButtonType.ProductiveStarter;
    }
    else
    {
        return ButtonType.NonProductiveStarter;
    }
}

static List<List<T>> CartesianProduct<T>(List<List<T>> buttonSets)
{
    List<List<T>> result = new() { new List<T> () };
    foreach (var buttonSet in buttonSets)
    {
        result = result.SelectMany(product => buttonSet, (product, item) => product.Append(item).ToList()).ToList();
    }
    return result;
}

static int EvaluateButtonPresses(List<string> buttonPresses)
{
    return buttonPresses.Aggregate(0, (acc, val) => PressButton(val, acc));
}

static int PressButton(string button, int currentValue)
{
    if (button == "[oct]")
    {
        return int.Parse(Convert.ToString(currentValue, 8));
    }
    else if (button == "[bksp]")
    {
        if (currentValue < 10) return 0;
        return int.Parse(Convert.ToString(currentValue, 10)[..^1]);
    }
    else
    {
        var multiplyMatch = Multiply().Match(button);
        if (multiplyMatch.Success)
        {
            var buttonValue = int.Parse(multiplyMatch.Groups[1].Value);
            return currentValue * buttonValue;
        }
        var divideMatch = Divide().Match(button);
        if (divideMatch.Success)
        {
            var buttonValue = int.Parse(divideMatch.Groups[1].Value);
            return (int)Math.Floor(decimal.Divide(currentValue, buttonValue));
        }
        var appendMatch = Append().Match(button);
        if (appendMatch.Success)
        {
            var buttonValue = int.Parse(appendMatch.Groups[1].Value);
            return int.Parse($"{currentValue}{buttonValue}");
        }
        var replaceMatch = Replace().Match(button);
        if (replaceMatch.Success)
        {
            var replace = replaceMatch.Groups[1].Value;
            var with = replaceMatch.Groups[2].Value;
            return int.Parse(Convert.ToString(currentValue, 10).Replace(replace, with));
        }
        throw new ArgumentException($"Invalid button: {button}");
    }
}

partial class Program
{
    [GeneratedRegex(@"\[\*([0-9])\]")]
    public static partial Regex Multiply();

    [GeneratedRegex(@"\[\/([0-9])\]")]
    public static partial Regex Divide();

    [GeneratedRegex(@"\[([0-9])\]")]
    public static partial Regex Append();

    [GeneratedRegex(@"\[([0-9])->([0-9])\]")]
    public static partial Regex Replace();
}

enum ButtonType
{
    ProductiveStarter,
    NonProductiveStarter,
}