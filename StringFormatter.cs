using System.Text;

namespace StringFormatter.App
{
    public class StringFormatter
    {
        public static string ToCommaSeparatedList(string[] items, string quote)
        {
            if (items == null || items.Length == 0) 
            {
                return string.Empty;
            }

            return BuildCommaSeparatedList(items, quote);
        }
        private static string BuildCommaSeparatedList(string[] items, string quote)
        {
            var stringBuilder = new StringBuilder();

            for (int i = 0; i < items.Length; i++)
            {
                if (i > 0)
                {
                    stringBuilder.Append(", ");
                }

                stringBuilder.Append($"{quote}{items[i]}{quote}");
            }

            return stringBuilder.ToString();
        }
    }
}
