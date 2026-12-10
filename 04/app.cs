using System.Diagnostics;

Dictionary<string, int> validations = new()
{
    // my validations
    { @"aaaaaaaa", 1 },
    { @"abababab", 2 },
    { @"??ab??ab", 2 },
    { @"???ba??b", 2 },
    { @"??cda??d", 4 },
    { @"abcdefgh", 8 },
    // validations from the task
    { @"rgbrgbrgbr", 3 },
    { @"?rv", 2 },
    { @"o??v???y", 5 },
    { @"??bg?v??", 4 },
    { @"??b?????", 1 },
    { @"???", 1 },
    { @"rgbrgbrgbr
?rv
o??v???y
??bg?v??
??b?????
???", 16 },
};

foreach (var validationBarcodes in validations.Keys)
{
    var expected = validations[validationBarcodes];
    Console.WriteLine($"❓ Validating:\n{validationBarcodes}\nlooking for {expected} instructions.");
    var result = GetInstructions(validationBarcodes.Split('\n'));
    Debug.Assert(result == expected, $"❌ Barcode reconstructor determined {result} instructions required instead of {expected}.");
    Console.WriteLine($"✅ Barcode reconstructor determined {result} instructions required.");
}

var barcodes = await File.ReadAllLinesAsync("barcodes.txt");

var stopwatch = Stopwatch.StartNew();

int instructions = GetInstructions(barcodes);

stopwatch.Stop();

Console.WriteLine($"🔍 Determined a total of {instructions} required to produce valid barcodes.");
Console.WriteLine($"⏱️ Took {stopwatch.ElapsedMilliseconds} ms.");

static int GetInstructions(string[] barcodes)
{
    int total = 0;
    foreach (var barcode in barcodes)
    {
        int chars = 0;
        while (!FoldsBy(barcode, ++chars));
        total += chars;
    }
    return total;
}

static bool FoldsBy(string barcode, int chars)
{
    for (var start = 0; start < chars; start++)
    {
        char foldChar = default;
        for (var check = start; check < barcode.Length; check += chars)
        {
            if (barcode[check] == '?') continue;
            else if (foldChar == default) foldChar = barcode[check];
            else if (foldChar != barcode[check]) return false;
        }
    }
    return true;
}
