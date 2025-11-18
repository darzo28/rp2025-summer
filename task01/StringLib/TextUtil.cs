using System.Text.RegularExpressions;

namespace StringLib;

public static class TextUtil
{
    private static readonly Dictionary<string, string> VowelsByLanguage = new()
    {
        { "en", "aeiouy" },
        { "ru", "аеёиоуыэюя" },
    };

    public static List<string> SplitIntoWords(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return [];
        }

        // Регулярное выражение для поиска слов:
        // - Слово начинается и заканчивается на букву.
        // - Может содержать апострофы и дефисы внутри.
        // - Не содержит чисел или знаков препинания.
        const string pattern = @"\p{L}+(?:[\-\']\p{L}+)*";
        Regex regex = new(pattern, RegexOptions.Compiled);

        return regex.Matches(text)
            .Select(match => match.Value)
            .ToList();
    }

    public static int CountVowels(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return 0;
        }

        HashSet<char> allVowels = [.. string.Concat(VowelsByLanguage.Values)];

        return text.ToLowerInvariant().Count(x => allVowels.Contains(x));
    }
}