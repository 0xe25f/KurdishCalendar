using System;
using KurdishCalendar.Core;
using Xunit;
using Kurmanji = KurdishCalendar.Core.GregorianKurmanjiFormatter;
using Sorani = KurdishCalendar.Core.GregorianSoraniFormatter;

namespace KurdishCalendar.Tests.Gregorian;

public class GregorianCompatibilityTests
{
  [Theory]
  [InlineData(KurdishDialect.SoraniGregorianLatin)]
  [InlineData(KurdishDialect.SoraniGregorianArabic)]
  [InlineData(KurdishDialect.KurmanjiGregorianLatin)]
  [InlineData(KurdishDialect.KurmanjiGregorianArabic)]
  public void EarlyYearsRoundTripInEitherOrder(KurdishDialect dialect)
  {
    string[] formats = ["yyyy-MM-dd", "dd/MM/yyyy", "yyyy MMMM dd", "dd MMM yyyy", "d", "D"];
    for (int year = 1; year <= 31; year++)
    {
      // April is inside the first representable year of both calendars.
      var day = new DateTime(year, 4, 15);
      var simplified = new KurdishDate(day);
      var astronomical = new KurdishAstronomicalDate(day);
      foreach (var direction in Enum.GetValues<KurdishTextDirection>())
      {
        foreach (string format in new[] { "d", "D" })
        {
          string text = simplified.ToString(format, dialect, direction);
          Assert.Equal(day, KurdishDate.Parse(text, dialect).ToDateTime());
        }
      }

      foreach (string format in formats)
      {
        string text = simplified.ToString(format, dialect);
        Assert.Equal(text, astronomical.ToString(format, dialect));
        Assert.Equal(day, KurdishDate.Parse(text, dialect).ToDateTime());
        Assert.Equal(day, KurdishAstronomicalDate.Parse(text, dialect).ToDateTime());
      }
    }
  }

  [Theory]
  [InlineData(KurdishDialect.SoraniGregorianLatin, KurdishTextDirection.RightToLeft)]
  [InlineData(KurdishDialect.SoraniGregorianArabic, KurdishTextDirection.LeftToRight)]
  [InlineData(KurdishDialect.KurmanjiGregorianLatin, KurdishTextDirection.RightToLeft)]
  [InlineData(KurdishDialect.KurmanjiGregorianArabic, KurdishTextDirection.LeftToRight)]
  public void StandaloneFormatsPreserveEarlyYearsWithReversedDirection(
    KurdishDialect dialect, KurdishTextDirection direction)
  {
    bool arabic = KurdishCultureInfo.IsArabicScript(dialect);
    for (int year = 1; year <= 31; year++)
    {
      var date = new DateTime(year, year == 1 ? 4 : 3, 15);
      string shortDate;
      string longDate;
      if (dialect is KurdishDialect.SoraniGregorianLatin or KurdishDialect.SoraniGregorianArabic)
      {
        var script = arabic ? Sorani.ScriptType.Arabic : Sorani.ScriptType.Latin;
        shortDate = Sorani.FormatShort(date, script, direction);
        longDate = Sorani.FormatLong(date, script, direction);
      }
      else
      {
        var script = arabic ? Kurmanji.ScriptType.Arabic : Kurmanji.ScriptType.Latin;
        shortDate = Kurmanji.FormatShort(date, script, direction);
        longDate = Kurmanji.FormatLong(date, script, direction);
      }

      foreach (string text in new[] { shortDate, longDate })
      {
        if (year == 10)
        {
          if (arabic) Assert.EndsWith(" ٠٠١٠", text);
          else Assert.StartsWith("0010 ", text);
        }

        Assert.Equal(date, KurdishDate.Parse(text, dialect).ToDateTime());
        Assert.Equal(date, KurdishAstronomicalDate.Parse(text, dialect).ToDateTime());
      }
    }
  }

  [Fact]
  public void PaddedYearTakesPrecedenceOverDirection()
  {
    var expected = new DateTime(10, 3, 15);
    Assert.Equal(expected, KurdishDate.Parse("0010-03-15", KurdishDialect.SoraniGregorianLatin).ToDateTime());
    Assert.Equal(expected, KurdishDate.Parse("١٥/٠٣/٠٠١٠", KurdishDialect.SoraniGregorianArabic).ToDateTime());
    Assert.False(KurdishDate.TryParse("0000-03-15", KurdishDialect.SoraniGregorianLatin, out _));
  }

  [Theory]
  [InlineData('\'')]
  [InlineData('"')]
  [InlineData('\\')]
  public void RepeatedLiteralsHaveBoundedAllocations(char marker)
  {
    var date = new DateTime(2025, 3, 20);
    string format = new string(marker, 4096) + "'day' \\d dd";
    string expected = (marker == '\\' ? new string('\\', 2048) : "") + "day d 20";
    _ = Sorani.Format(date, format: "dd");
    _ = Kurmanji.Format(date, format: "dd");
    long before = GC.GetAllocatedBytesForCurrentThread();
    string sorani = Sorani.Format(date, format: format);
    string kurmanji = Kurmanji.Format(date, format: format);
    long bytes = GC.GetAllocatedBytesForCurrentThread() - before;

    Assert.Equal(expected, sorani);
    Assert.Equal(expected, kurmanji);
    // Allow for builder growth and both results, well below the old quadratic cost.
    Assert.InRange(bytes, 0, 64L * format.Length);
  }

  [Fact]
  public void SoraniShortNamesAreConsistentAndParseable()
  {
    const Sorani.ScriptType script = Sorani.ScriptType.Arabic;
    const KurdishDialect dialect = KurdishDialect.SoraniGregorianArabic;
    string[] original = ["كان", "شو", "ئاد"];
    for (int month = 1; month <= 12; month++)
    {
      var day = new DateTime(2025, month, 21);
      string shortName = Sorani.GetMonthName(month, script, abbreviated: true);
      if (month <= 3) Assert.Equal(original[month - 1], shortName);
      string formatted = Sorani.Format(day, script, "yyyy MMM d");
      Assert.Equal(Sorani.FormatShort(day, script), formatted);
      Assert.Equal(day, KurdishDate.Parse(formatted, dialect).ToDateTime());
      string alternate = new KurdishDate(day).ToString("yyyy MMM d", dialect);
      Assert.Equal(day, KurdishDate.Parse(alternate, dialect).ToDateTime());
    }
  }

  [Theory]
  [InlineData("MMMM")]
  [InlineData("dd MMM yyyy")]
  [InlineData("yyyy-MM-dd")]
  public void UnknownScriptsAreRejected(string format)
  {
    var date = new DateTime(2025, 3, 20);
    Assert.Throws<ArgumentException>(() => Sorani.Format(date, (Sorani.ScriptType)9, format));
    Assert.Throws<ArgumentException>(() => Kurmanji.Format(date, (Kurmanji.ScriptType)9, format));
  }
}
