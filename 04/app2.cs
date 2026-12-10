using System.Diagnostics;

Dictionary<string, int> validations = new()
{
    { @"rro??
?g
?g???
??r?????
??g?
??
yy?v?o
???v
b?g??
?y??v?or
????r?o
??
?????
?r??v?r", 16 },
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
    var barcode = string.Join(string.Empty, barcodes);
    int chars = 0;
    while (!FoldsBy(barcode, ++chars));
    return chars;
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
