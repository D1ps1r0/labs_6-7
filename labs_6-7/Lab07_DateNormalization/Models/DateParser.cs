using System.Globalization;
using System.Text.RegularExpressions;
namespace DateNormalization.Models;
public sealed record ParsedLine(string Original, string Day, string Month, string Normalized, string Status, string Transformed);
public static class DateParser
{
    private const string Months = "January|February|September|November|December|October|August|February|April|March|June|July|Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Sept|Oct|Nov|Dec";
    private const string Sep = @"[\s.,;_\-]+";
    private static readonly Regex DayMonth = new(@"(?<![A-Za-z0-9])(?<day>\d{1,2})" + Sep + @"(?<month>" + Months + @")(?![A-Za-z0-9])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
    private static readonly Regex MonthDay = new(@"(?<![A-Za-z0-9])(?<month>" + Months + @")" + Sep + @"(?<day>\d{1,2})(?![A-Za-z0-9])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
    private static readonly Dictionary<string, int> MonthNumbers = new(StringComparer.OrdinalIgnoreCase)
    {
        ["jan"] = 1, ["january"] = 1, ["feb"] = 2, ["february"] = 2,
        ["mar"] = 3, ["march"] = 3, ["apr"] = 4, ["april"] = 4,
        ["may"] = 5, ["jun"] = 6, ["june"] = 6, ["jul"] = 7, ["july"] = 7,
        ["aug"] = 8, ["august"] = 8, ["sep"] = 9, ["sept"] = 9, ["september"] = 9,
        ["oct"] = 10, ["october"] = 10, ["nov"] = 11, ["november"] = 11,
        ["dec"] = 12, ["december"] = 12
    };
    public static ParsedLine Parse(string text)
    {
        Match dm = DayMonth.Match(text);
        Match md = MonthDay.Match(text);
        Match match = !dm.Success ? md : !md.Success || dm.Index <= md.Index ? dm : md;
        if (!match.Success) return new(text, "—", "—", "—", "Не розпізнано", text);
        string dayText = match.Groups["day"].Value;
        string monthText = match.Groups["month"].Value;
        if (!int.TryParse(dayText, out int day) || !MonthNumbers.TryGetValue(monthText, out int month))
            return new(text, dayText, monthText, "—", "Помилкова дата", text);
        string candidate = $"{day:00}-{month:00}-2024";
        if (!DateOnly.TryParseExact(candidate, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date))
            return new(text, dayText, monthText, "—", "Помилкова дата", text);
        string normalized = date.ToString("dd-MMM", CultureInfo.InvariantCulture);
        string transformed = match.Index >= 0 ? text.Substring(0, match.Index) + normalized + text.Substring(match.Index + match.Length) : text;
        string evaluatorResult = (dm.Success && (!md.Success || dm.Index <= md.Index) ? DayMonth : MonthDay).Replace(text, new MatchEvaluator(m => m.Index == match.Index ? normalized : m.Value), 1);
        return new(text, dayText, monthText, normalized, "Коректна", evaluatorResult == transformed ? transformed : evaluatorResult);
    }
}
