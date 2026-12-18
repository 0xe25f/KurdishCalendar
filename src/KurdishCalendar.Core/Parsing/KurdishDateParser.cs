using System;

namespace KurdishCalendar.Core
{
  /// <summary>
  /// Provides parsing services for Kurdish date strings.
  /// Supports parsing dates in various Kurdish dialects and scripts.
  /// Now includes support for Gregorian month names (including multi-word) and Arabic numerals.
  /// </summary>
  public static class KurdishDateParser
  {
    /// <summary>
    /// Attempts to parse a Kurdish date string.
    /// </summary>
    /// <param name="input">The string to parse.</param>
    /// <param name="dialect">The Kurdish dialect used in the input string.</param>
    /// <param name="result">When successful, contains the parsed KurdishDate.</param>
    /// <returns>True if parsing succeeded; otherwise, false.</returns>
    public static bool TryParse(string input, KurdishDialect dialect, out KurdishDate result)
    {
      result = default;

      if (string.IsNullOrWhiteSpace(input))
      {
        return false;
      }

      try
      {
        result = Parse(input, dialect);
        return true;
      }
      catch
      {
        return false;
      }
    }

    /// <summary>
    /// Parses a Kurdish date string.
    /// </summary>
    /// <param name="input">The string to parse.</param>
    /// <param name="dialect">The Kurdish dialect used in the input string.</param>
    /// <returns>A KurdishDate representing the parsed date.</returns>
    /// <exception cref="FormatException">Thrown when the input string is not in a valid format.</exception>
    public static KurdishDate Parse(string input, KurdishDialect dialect)
    {
      var (year, month, day) = ParseComponents(input, dialect);
      return KurdishCultureInfo.IsGregorianDialect(dialect)
        ? KurdishDate.FromDateTime(CreateGregorianDate(year, month, day))
        : new KurdishDate(year, month, day);
    }

    private static (int Year, int Month, int Day) ParseComponents(string input, KurdishDialect dialect)
    {
      if (string.IsNullOrWhiteSpace(input) || !Enum.IsDefined(dialect))
      {
        throw new FormatException("A date and a supported dialect are required.");
      }

      input = input.Trim();
      if (TryParseNumericFormat(input, dialect, out int day, out int month, out int year))
      {
        return (year, month, day);
      }

      if (KurdishCultureInfo.IsGregorianDialect(dialect))
      {
        return ParseGregorianComponents(input, dialect);
      }

      if (TryParseLongFormat(input, dialect, out day, out month, out year))
      {
        return (year, month, day);
      }

      throw new FormatException($"Unable to parse '{input}' as a Kurdish date in {dialect} dialect.");
    }

    /// <summary>
    /// Attempts to parse a Kurdish astronomical date string.
    /// </summary>
    /// <param name="input">The string to parse.</param>
    /// <param name="dialect">The Kurdish dialect used in the input string.</param>
    /// <param name="longitude">The longitude for astronomical calculations (default: Erbil).</param>
    /// <param name="result">When successful, contains the parsed KurdishAstronomicalDate.</param>
    /// <returns>True if parsing succeeded; otherwise, false.</returns>
    public static bool TryParseAstronomical(string input, KurdishDialect dialect, double longitude, out KurdishAstronomicalDate result)
    {
      result = default;

      try
      {
        result = ParseAstronomical(input, dialect, longitude);
        return true;
      }
      catch (Exception ex) when (ex is FormatException or ArgumentException or OverflowException)
      {
        return false;
      }
    }

    /// <summary>
    /// Parses a Kurdish astronomical date string.
    /// </summary>
    /// <param name="input">The string to parse.</param>
    /// <param name="dialect">The Kurdish dialect used in the input string.</param>
    /// <param name="longitude">The longitude for astronomical calculations (default: Erbil).</param>
    /// <returns>A KurdishAstronomicalDate representing the parsed date.</returns>
    /// <exception cref="FormatException">Thrown when the input string is not in a valid format.</exception>
    public static KurdishAstronomicalDate ParseAstronomical(string input, KurdishDialect dialect, double longitude = 44.0)
    {
      var (year, month, day) = ParseComponents(input, dialect);
      return KurdishCultureInfo.IsGregorianDialect(dialect)
        ? KurdishAstronomicalDate.FromDateTime(CreateGregorianDate(year, month, day), longitude)
        : KurdishAstronomicalDate.FromLongitude(year, month, day, longitude);
    }

    /// <summary>
    /// Parses a Gregorian date with Kurdish month names, including multi-word names.
    /// </summary>
    private static (int Year, int Month, int Day) ParseGregorianComponents(string input, KurdishDialect dialect)
    {
      // Convert Arabic numerals if needed
      bool isArabicScript = KurdishCultureInfo.IsArabicScript(dialect);

      // Try to match month names (including multi-word ones) in the string
      int gregorianMonth = 0;
      int monthStartIndex = -1;
      int monthEndIndex = -1;

      // Try each Gregorian month (1-12)
      for (int i = 1; i <= 12; i++)
      {
        string fullMonthName = KurdishCultureInfo.GetMonthName(i, dialect);
        string abbreviatedMonthName = KurdishCultureInfo.GetMonthName(i, dialect, abbreviated: true);

        // Check if the full month name appears in the input
        int index = input.IndexOf(fullMonthName, StringComparison.OrdinalIgnoreCase);
        if (index >= 0)
        {
          gregorianMonth = i;
          monthStartIndex = index;
          monthEndIndex = index + fullMonthName.Length;
          break;
        }

        // Check abbreviated name
        index = input.IndexOf(abbreviatedMonthName, StringComparison.OrdinalIgnoreCase);
        if (index >= 0)
        {
          gregorianMonth = i;
          monthStartIndex = index;
          monthEndIndex = index + abbreviatedMonthName.Length;
          break;
        }
      }

      // Match the standalone Sorani abbreviations last. January's short name
      // also prefixes both the full and abbreviated names for December.
      if (gregorianMonth == 0 && dialect == KurdishDialect.SoraniGregorianArabic)
      {
        for (int i = 1; i <= 3; i++)
        {
          string name = GregorianSoraniFormatter.GetMonthName(i, GregorianSoraniFormatter.ScriptType.Arabic, true);
          int index = input.IndexOf(name, StringComparison.OrdinalIgnoreCase);
          if (index < 0) continue;
          gregorianMonth = i;
          monthStartIndex = index;
          monthEndIndex = index + name.Length;
          break;
        }
      }

      if (gregorianMonth == 0)
      {
        throw new FormatException($"Could not find Gregorian month name in: '{input}'");
      }

      // Extract the parts before and after the month name
      string beforeMonth = input.Substring(0, monthStartIndex).Trim();
      string afterMonth = input.Substring(monthEndIndex).Trim();

      // One should be the day, the other the year
      if (string.IsNullOrWhiteSpace(beforeMonth) || string.IsNullOrWhiteSpace(afterMonth))
      {
        throw new FormatException($"Missing day or year in: '{input}'");
      }

      // Convert Arabic numerals if needed
      string num1Str = isArabicScript ? ConvertArabicNumerals(beforeMonth) : beforeMonth;
      string num2Str = isArabicScript ? ConvertArabicNumerals(afterMonth) : afterMonth;

      if (!int.TryParse(num1Str, out int num1) || !int.TryParse(num2Str, out int num2))
      {
        throw new FormatException($"Could not parse day/year numbers in: '{input}'");
      }

      return GregorianYearFirst(num1Str, num2Str, num1, num2, isArabicScript)
        ? (num1, gregorianMonth, num2)
        : (num2, gregorianMonth, num1);
    }

    private static bool GregorianYearFirst(string first, string last, int firstValue, int lastValue, bool isArabicScript)
    {
      // Preserve the evidence in leading zeroes when both values could be days.
      if (first.Length == 4 && last.Length != 4) return true;
      if (last.Length == 4 && first.Length != 4) return false;
      if (firstValue > 31) return true;
      if (lastValue > 31) return false;
      return isArabicScript;
    }

    private static DateTime CreateGregorianDate(int year, int month, int day)
    {
      try
      {
        return new DateTime(year, month, day);
      }
      catch (ArgumentOutOfRangeException ex)
      {
        throw new FormatException($"Invalid Gregorian date: {year}-{month:D2}-{day:D2}", ex);
      }
    }

    private static bool TryParseNumericFormat(string input, KurdishDialect dialect, out int day, out int month, out int year)
    {
      day = 0;
      month = 0;
      year = 0;

      // Normalise separators (handle /, -, and spaces)
      string normalized = input.Replace('-', '/').Replace(' ', '/');

      string[] parts = normalized.Split('/');

      if (parts.Length != 3)
      {
        return false;
      }

      // Convert Kurdish Arabic numerals to Western if needed
      bool isArabicScript = KurdishCultureInfo.IsArabicScript(dialect);

      string part0 = isArabicScript ? ConvertArabicNumerals(parts[0]) : parts[0];
      string part1 = isArabicScript ? ConvertArabicNumerals(parts[1]) : parts[1];
      string part2 = isArabicScript ? ConvertArabicNumerals(parts[2]) : parts[2];

      if (!int.TryParse(part0, out int num0) ||
          !int.TryParse(part1, out int num1) ||
          !int.TryParse(part2, out int num2))
      {
        return false;
      }

      bool yearFirst = KurdishCultureInfo.IsGregorianDialect(dialect)
        ? GregorianYearFirst(part0, part2, num0, num2, isArabicScript)
        : num0 > 31 || (num2 <= 31 && isArabicScript);

      year = yearFirst ? num0 : num2;
      month = num1;
      day = yearFirst ? num2 : num0;

      // Retain the alternative month/day order when only one value can be a month.
      if (month > 12 && day is >= 1 and <= 12)
      {
        (day, month) = (month, day);
      }

      // Validate ranges
      return year >= 1 && year <= 9999 &&
             month >= 1 && month <= 12 &&
             day >= 1 && day <= 31;
    }

    private static bool TryParseLongFormat(string input, KurdishDialect dialect, out int day, out int month, out int year)
    {
      day = 0;
      month = 0;
      year = 0;

      // Split by whitespace
      string[] parts = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

      if (parts.Length != 3)
      {
        return false;
      }

      // Convert Kurdish Arabic numerals if needed
      bool isArabicScript = KurdishCultureInfo.IsArabicScript(dialect);

      // Try to find which part is the month name
      int monthIndex = -1;
      for (int i = 0; i < parts.Length; i++)
      {
        if (TryParseMonthName(parts[i], dialect, out int parsedMonth))
        {
          month = parsedMonth;
          monthIndex = i;
          break;
        }
      }

      if (monthIndex == -1)
      {
        return false;
      }

      // Parse the remaining two parts as day and year
      string[] numbers = new string[2];
      int numberIndex = 0;

      for (int i = 0; i < parts.Length; i++)
      {
        if (i != monthIndex)
        {
          numbers[numberIndex++] = isArabicScript ? ConvertArabicNumerals(parts[i]) : parts[i];
        }
      }

      if (!int.TryParse(numbers[0], out int num0) || !int.TryParse(numbers[1], out int num1))
      {
        return false;
      }

      // Determine which number is day and which is year
      // Year is typically 4 digits (2700+), day is 1-2 digits (1-31)
      if (num0 > 31)
      {
        year = num0;
        day = num1;
      }
      else if (num1 > 31)
      {
        day = num0;
        year = num1;
      }
      else
      {
        // Ambiguous - use text direction to determine order
        KurdishTextDirection defaultDirection = KurdishCultureInfo.IsArabicScript(dialect)
          ? KurdishTextDirection.RightToLeft
          : KurdishTextDirection.LeftToRight;

        if (defaultDirection == KurdishTextDirection.RightToLeft)
        {
          // RTL: first number is year
          year = num0;
          day = num1;
        }
        else
        {
          // LTR: first number is day
          day = num0;
          year = num1;
        }
      }

      // Validate ranges
      return year >= 1 && year <= 9999 &&
             month >= 1 && month <= 12 &&
             day >= 1 && day <= 31;
    }

    private static bool TryParseMonthName(string monthName, KurdishDialect dialect, out int month)
    {
      month = 0;

      if (string.IsNullOrWhiteSpace(monthName))
      {
        return false;
      }

      // Try each month
      for (int i = 1; i <= 12; i++)
      {
        string expectedName = KurdishCultureInfo.GetMonthName(i, dialect);

        // Case-insensitive comparison
        if (string.Equals(monthName, expectedName, StringComparison.OrdinalIgnoreCase))
        {
          month = i;
          return true;
        }
      }

      return false;
    }

    private static string ConvertArabicNumerals(string arabicNumber)
    {
      if (string.IsNullOrWhiteSpace(arabicNumber))
      {
        return arabicNumber;
      }

      // Eastern Arabic numerals: ٠١٢٣٤٥٦٧٨٩ (U+0660 to U+0669)
      string result = arabicNumber;

      result = result.Replace('٠', '0');
      result = result.Replace('١', '1');
      result = result.Replace('٢', '2');
      result = result.Replace('٣', '3');
      result = result.Replace('٤', '4');
      result = result.Replace('٥', '5');
      result = result.Replace('٦', '6');
      result = result.Replace('٧', '7');
      result = result.Replace('٨', '8');
      result = result.Replace('٩', '9');

      return result;
    }
  }
}