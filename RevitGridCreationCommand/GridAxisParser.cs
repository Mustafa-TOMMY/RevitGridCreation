using System.Globalization;

namespace RevitGridCreationCommand
{
    /// <summary>
    /// Parses Tekla-style grid coordinate and label strings.
    /// Coordinates ("cumulative" mode, used for X/Y): first token is the absolute
    /// start position, every following token is an increment added to the running
    /// position; "N*value" repeats an increment N times, emitting one position per repeat.
    /// e.g. "0 6000 1000 8*6000" -> 0, 6000, 7000, 13000, 19000, 25000, 31000, 37000, 43000, 49000, 55000
    /// Coordinates ("absolute" mode, used for Z/levels): every token is an absolute value.
    /// Labels: plain whitespace-separated tokens, padded automatically if short.
    /// </summary>
    public static class GridAxisParser
    {
        public static List<double> ParseCumulativeCoordinates(string text)
        {
            var result = new List<double>();
            var tokens = Tokenize(text);
            if (tokens.Count == 0) return result;

            double current = ParseNumber(tokens[0]);
            result.Add(current);

            for (int i = 1; i < tokens.Count; i++)
            {
                var token = tokens[i];
                int starIndex = token.IndexOf('*');
                if (starIndex > 0)
                {
                    int count = int.Parse(token[..starIndex], CultureInfo.InvariantCulture);
                    double increment = ParseNumber(token[(starIndex + 1)..]);
                    for (int r = 0; r < count; r++)
                    {
                        current += increment;
                        result.Add(current);
                    }
                }
                else
                {
                    double increment = ParseNumber(token);
                    current += increment;
                    result.Add(current);
                }
            }

            return result;
        }

        public static List<double> ParseAbsoluteCoordinates(string text)
        {
            var result = new List<double>();
            foreach (var token in Tokenize(text))
                result.Add(ParseNumber(token));
            return result;
        }

        /// <summary>
        /// Returns exactly <paramref name="count"/> labels: given tokens first, then
        /// auto-continued (numeric or alphabetic) from the last given token.
        /// </summary>
        public static List<string> ParseLabels(string text, int count, bool numeric)
        {
            var given = Tokenize(text);
            var result = new List<string>(count);

            for (int i = 0; i < count && i < given.Count; i++)
                result.Add(given[i]);

            string? last = result.Count > 0 ? result[^1] : null;
            while (result.Count < count)
            {
                string next = NextLabel(last, result.Count, numeric);
                result.Add(next);
                last = next;
            }

            return result;
        }

        private static string NextLabel(string? previous, int indexIfNone, bool numeric)
        {
            if (numeric)
            {
                if (previous != null && int.TryParse(previous, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n))
                    return (n + 1).ToString(CultureInfo.InvariantCulture);
                return (indexIfNone + 1).ToString(CultureInfo.InvariantCulture);
            }

            if (previous != null && IsAlpha(previous))
                return IncrementAlpha(previous);

            return IndexToAlpha(indexIfNone);
        }

        private static bool IsAlpha(string s)
        {
            foreach (var c in s)
                if (!char.IsLetter(c)) return false;
            return s.Length > 0;
        }

        private static string IncrementAlpha(string s)
        {
            var chars = s.ToUpperInvariant().ToCharArray();
            int i = chars.Length - 1;
            while (i >= 0)
            {
                if (chars[i] != 'Z')
                {
                    chars[i]++;
                    return new string(chars);
                }
                chars[i] = 'A';
                i--;
            }
            return "A" + new string(chars);
        }

        private static string IndexToAlpha(int index)
        {
            // 0 -> A, 25 -> Z, 26 -> AA ...
            int n = index;
            var chars = new Stack<char>();
            do
            {
                chars.Push((char)('A' + (n % 26)));
                n = n / 26 - 1;
            } while (n >= 0);
            return new string(chars.ToArray());
        }

        private static List<string> Tokenize(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return new List<string>();
            return text.Replace(',', ' ')
                       .Split(new[] { ' ', '\t', '\r', '\n', ';' }, StringSplitOptions.RemoveEmptyEntries)
                       .ToList();
        }

        private static double ParseNumber(string token) =>
            double.Parse(token, NumberStyles.Float, CultureInfo.InvariantCulture);
    }
}
