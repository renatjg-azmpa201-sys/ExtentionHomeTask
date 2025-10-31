namespace ExtensionHomeTask
{
    internal static class Helper
    {
        public static bool IsOdd(this int number)
        {
            return number % 2 != 0;
        }

        public static bool IsEven(this int number)
        {
            return number % 2 == 0;
        }

        public static bool HasDigit(this string text)
        {
            foreach (char c in text)
            {
                if (char.IsDigit(c))
                    return true;
            }
            return false;
        }
        public static bool CheckPassword(this string password)
        {

            if (password.Length < 8)
                return false;
            bool hasUpper = false;
            bool hasLower = false;
            bool hasDigit = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c))
                    hasUpper = true;
                else if (char.IsLower(c))
                    hasLower = true;
                else if (char.IsDigit(c))
                    hasDigit = true;
            }

            return hasUpper && hasLower && hasDigit;

        }

        public static string Capitalize(this string text)
        {

            if (string.IsNullOrEmpty(text))
                return text;

            string first = text[0].ToString().ToUpper();
            string rest = "";

            foreach (char c in text.Substring(1))
            {

                rest += char.ToLower(c);

            }

            return first + rest;

        }

        public static string CustomSubstring(this string text)
        {
            string result = "";

            foreach (char c in text)
            {
                result += c;
            }

            return result;
        }


        public static string CustomSubstring(this string text, int startIndex)
        {
            string result = "";
            int counter = 0;

            foreach (char c in text)
            {
                if (counter >= startIndex)
                    result += c;

                counter++;
            }

            return result;
        }

        public static string CustomSubstring(this string text, int startIndex, int length)
        {
            string result = "";
            int counter = 0;
            int added = 0;

            foreach (char c in text)
            {
                if (counter >= startIndex && added < length)
                {
                    result += c;
                    added++;
                }

                counter++;
            }

            return result;
        }
    


public static bool CustomContains(this string text, string word)
        {

            return text.Contains(word);

        }



    }
}
