using System.Text;
using System.Text.RegularExpressions;

namespace AdimAkil.Services
{
    public static class SlugHelper
    {
        public static string Create(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            var map = new Dictionary<char, string>
            {
                ['ç'] = "c", ['Ç'] = "c", ['ğ'] = "g", ['Ğ'] = "g", ['ı'] = "i", ['I'] = "i", ['İ'] = "i",
                ['ö'] = "o", ['Ö'] = "o", ['ş'] = "s", ['Ş'] = "s", ['ü'] = "u", ['Ü'] = "u"
            };
            var sb = new StringBuilder();
            foreach (var ch in text)
            {
                if (map.TryGetValue(ch, out var rep)) sb.Append(rep);
                else sb.Append(char.ToLowerInvariant(ch));
            }
            var slug = Regex.Replace(sb.ToString(), "[^a-z0-9]+", "-").Trim('-');
            return slug.Length > 160 ? slug[..160] : slug;
        }
    }
}
