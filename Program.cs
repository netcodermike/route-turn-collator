using System.Text.Json;

try
{
    if (args.Length != 1) throw new ArgumentException("Pass one JSON input file");
    using var data = JsonDocument.Parse(File.ReadAllText(args[0]));
    Console.WriteLine(JsonSerializer.Serialize(Analyze(data.RootElement)));
    return 0;
}
catch (Exception error) when (error is IOException or JsonException or FormatException
                               or ArgumentException or InvalidOperationException
                               or KeyNotFoundException or OverflowException)
{
    Console.Error.WriteLine(error.Message);
    return 2;
}

static object Analyze(JsonElement input)
{
    double[] bearings = input.GetProperty("bearings").EnumerateArray().Select(value => value.GetDouble()).ToArray();
    if (bearings.Length is < 2 or > 10000 || bearings.Any(value => !double.IsFinite(value) || value < 0 || value >= 360))
        throw new ArgumentException("Provide 2 to 10,000 bearings in the range [0, 360)");
    double[] turns = bearings.Zip(bearings.Skip(1), (from, to) => Math.Round((to - from + 540) % 360 - 180, 6)).ToArray();
    return new { turns, rightTurns = turns.Count(turn => turn > 0), leftTurns = turns.Count(turn => turn is > -180 and < 0),
                 reversals = turns.Count(turn => turn == -180), straightSegments = turns.Count(turn => turn == 0) };
}
