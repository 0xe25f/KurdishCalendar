using System;
using System.Text;

namespace KurdishCalendar.Core
{
  /// <summary>
  /// Provides formatting services for Kurdish dates.
  /// </summary>
  public static class KurdishDateFormatter
  {
    /// <summary>
    /// Formats a Kurdish date using the specified format, dialect, and text direction.
    /// This method works with both KurdishDate and KurdishAstronomicalDate.
    /// </summary>
    /// <param name="date">The Kurdish date to format.</param>
    /// <param name="format">The format string (null for default short format).</param>
    /// <param name="dialect">The Kurdish dialect for localisation.</param>
    /// <param name="textDirection">The text direction (null for default based on script).</param>
    /// <returns>A formatted string representation of the date.</returns>
    public static string Format(IKurdishDate date, string? format, KurdishDialect dialect, KurdishTextDirection? textDirection)
    {
      if (string.IsNullOrEmpty(format))
      {
        format = "d";
      }

      // Determine default direction based on script if not specified
      KurdishTextDirection direction = textDirection ?? GetDefaultTextDirection(dialect);

      var parts = KurdishCultureInfo.IsGregorianDialect(dialect)
        ? new DateParts(date.ToDateTime())
        : new DateParts(date);

      return format switch
      {
        "d" => FormatShortDate(parts, dialect, direction),
        "D" => FormatLongDate(parts, dialect, direction),
        "M" or "m" => FormatMonthDay(parts, dialect, direction),
        "Y" or "y" => FormatYearMonth(parts, dialect, direction),
        "f" => FormatFullDateShortTime(parts, dialect, direction),
        "F" => FormatFullDateTime(parts, dialect, direction),
        _ => FormatCustom(parts, format, dialect)
      };
    }

    private readonly record struct DateParts(int Year, int Month, int Day, IKurdishDate? Source)
    {
      public DateParts(DateTime date) : this(date.Year, date.Month, date.Day, null) { }
      public DateParts(IKurdishDate date) : this(date.Year, date.Month, date.Day, date) { }

      public DayOfWeek DayOfWeek => Source?.DayOfWeek ?? new DateTime(Year, Month, Day).DayOfWeek;
    }

    internal static string FormatGregorian(DateTime date, string format, KurdishDialect dialect, string shortMonth) =>
      FormatCustom(new DateParts(date), format, dialect, shortMonth);

    private static KurdishTextDirection GetDefaultTextDirection(KurdishDialect dialect)
    {
      // Arabic script defaults to RTL, Latin to LTR
      return KurdishCultureInfo.IsArabicScript(dialect)
        ? KurdishTextDirection.RightToLeft
        : KurdishTextDirection.LeftToRight;
    }

    private static string FormatShortDate(DateParts date, KurdishDialect dialect, KurdishTextDirection direction)
    {
      string day = KurdishCultureInfo.FormatNumber(date.Day, dialect);
      string month = KurdishCultureInfo.FormatNumber(date.Month, dialect);
      string year = FormatNumber(date.Year, dialect, KurdishCultureInfo.IsGregorianDialect(dialect) ? 4 : 1);

      if (direction == KurdishTextDirection.RightToLeft)
      {
        // RTL: year/month/day
        return $"{year}/{month}/{day}";
      }

      // LTR: day/month/year
      if (KurdishCultureInfo.IsArabicScript(dialect))
      {
        return $"{day}/{month}/{year}";
      }

      return $"{date.Day:D2}/{date.Month:D2}/{year}";
    }

    private static string FormatLongDate(DateParts date, KurdishDialect dialect, KurdishTextDirection direction)
    {
      string day = KurdishCultureInfo.FormatNumber(date.Day, dialect);
      string monthName = KurdishCultureInfo.GetMonthName(date.Month, dialect);
      string year = FormatNumber(date.Year, dialect, KurdishCultureInfo.IsGregorianDialect(dialect) ? 4 : 1);

      return direction == KurdishTextDirection.RightToLeft
        ? $"{year} {monthName} {day}"
        : $"{day} {monthName} {year}";
    }

    private static string FormatMonthDay(DateParts date, KurdishDialect dialect, KurdishTextDirection direction)
    {
      string day = KurdishCultureInfo.FormatNumber(date.Day, dialect);
      string monthName = KurdishCultureInfo.GetMonthName(date.Month, dialect);

      if (direction == KurdishTextDirection.RightToLeft)
      {
        // RTL: month day
        if (KurdishCultureInfo.IsArabicScript(dialect))
        {
          return $"{monthName} {day}";
        }
        return $"{monthName} {date.Day}";
      }

      // LTR: day month
      if (KurdishCultureInfo.IsArabicScript(dialect))
      {
        return $"{day} {monthName}";
      }

      return $"{date.Day} {monthName}";
    }

    private static string FormatYearMonth(DateParts date, KurdishDialect dialect, KurdishTextDirection direction)
    {
      string monthName = KurdishCultureInfo.GetMonthName(date.Month, dialect);
      string year = KurdishCultureInfo.FormatNumber(date.Year, dialect);

      // Year-month is same order in both directions
      if (KurdishCultureInfo.IsArabicScript(dialect))
      {
        return $"{monthName} {year}";
      }

      return $"{monthName} {date.Year}";
    }

    private static string FormatFullDateShortTime(DateParts date, KurdishDialect dialect, KurdishTextDirection direction)
    {
      string dayName = KurdishCultureInfo.GetDayName(date.DayOfWeek, dialect);
      string longDate = FormatLongDate(date, dialect, direction);

      if (direction == KurdishTextDirection.RightToLeft)
      {
        return $"{longDate}، {dayName}";  // Arabic comma
      }

      return $"{dayName}, {longDate}";
    }

    private static string FormatFullDateTime(DateParts date, KurdishDialect dialect, KurdishTextDirection direction)
    {
      return FormatFullDateShortTime(date, dialect, direction);
    }

    private static string FormatCustom(DateParts date, string format, KurdishDialect dialect, string? shortMonth = null)
    {
      StringBuilder result = new StringBuilder();
      int i = 0;

      while (i < format.Length)
      {
        char currentChar = format[i];
        int count = 1;

        // Quotes and escapes consume their own input. Only date tokens need a run length.
        if (currentChar is 'd' or 'M' or 'y')
        {
          while (i + count < format.Length && format[i + count] == currentChar)
          {
            count++;
          }
        }

        switch (currentChar)
        {
          case 'd':
            result.Append(FormatDayToken(date, count, dialect));
            break;
          case 'M':
            result.Append(count == 3 && shortMonth != null ? shortMonth : FormatMonthToken(date, count, dialect));
            break;
          case 'y':
            result.Append(FormatYearToken(date, count, dialect));
            break;
          case '\'':
          case '\"':
            // Handle quoted literals
            int endQuote = format.IndexOf(currentChar, i + 1);
            if (endQuote > i)
            {
              result.Append(format, i + 1, endQuote - i - 1);
              count = endQuote - i + 1;
            }
            else
            {
              result.Append(currentChar);
            }
            break;
          case '\\':
            // Escape character
            if (i + 1 < format.Length)
            {
              result.Append(format[i + 1]);
              count = 2;
            }
            else
            {
              result.Append(currentChar);
            }
            break;
          default:
            result.Append(currentChar);
            break;
        }

        i += count;
      }

      return result.ToString();
    }

    private static string FormatNumber(int value, KurdishDialect dialect, int width)
    {
      char zero = KurdishCultureInfo.IsArabicScript(dialect) ? '٠' : '0';
      return KurdishCultureInfo.FormatNumber(value, dialect).PadLeft(width, zero);
    }

    private static string FormatDayToken(DateParts date, int count, KurdishDialect dialect) =>
      count <= 2
        ? FormatNumber(date.Day, dialect, count)
        : KurdishCultureInfo.GetDayName(date.DayOfWeek, dialect, abbreviated: count == 3);

    private static string FormatMonthToken(DateParts date, int count, KurdishDialect dialect) =>
      count <= 2
        ? FormatNumber(date.Month, dialect, count)
        : KurdishCultureInfo.GetMonthName(date.Month, dialect, abbreviated: count == 3);

    private static string FormatYearToken(DateParts date, int count, KurdishDialect dialect) =>
      count <= 2
        ? FormatNumber(date.Year % 100, dialect, 2)
        : FormatNumber(date.Year, dialect, Math.Min(count, 4));
  }
}
