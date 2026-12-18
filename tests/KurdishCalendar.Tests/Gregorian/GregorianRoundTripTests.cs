using System;
using KurdishCalendar.Core;
using Xunit;

namespace KurdishCalendar.Tests.Gregorian;

public class GregorianRoundTripTests
{
  [Theory]
  [InlineData(KurdishDialect.SoraniGregorianLatin, KurdishDialect.SoraniLatin)]
  [InlineData(KurdishDialect.KurmanjiGregorianLatin, KurdishDialect.KurmanjiLatin)]
  [InlineData(KurdishDialect.SoraniGregorianArabic, KurdishDialect.SoraniArabic)]
  [InlineData(KurdishDialect.KurmanjiGregorianArabic, KurdishDialect.KurmanjiArabic)]
  public void GregorianWeekdaysMatchScript(KurdishDialect dialect, KurdishDialect local)
  {
    for (int day = 1; day <= 7; day++)
    {
      var date = new KurdishDate(new DateTime(2025, 4, day));
      Assert.Equal(date.ToString("ddd", local), date.ToString("ddd", dialect));
      foreach (string format in new[] { "dddd", "F", "f" })
      {
        Assert.Contains(date.ToString("dddd", local), date.ToString(format, dialect));
      }
    }
  }

  [Theory]
  [InlineData(KurdishDialect.SoraniGregorianLatin)]
  [InlineData(KurdishDialect.KurmanjiGregorianLatin)]
  [InlineData(KurdishDialect.SoraniGregorianArabic)]
  [InlineData(KurdishDialect.KurmanjiGregorianArabic)]
  public void BothCalendarsPreserveGregorianDay(KurdishDialect dialect)
  {
    for (int month = 1; month <= 12; month++)
    {
      var gregorian = new DateTime(2025, month, 15);
      var simple = new KurdishDate(gregorian);
      var astronomical = new KurdishAstronomicalDate(gregorian);
      foreach (string format in new[] { "d", "D", "dd MMM yyyy", "yyyy-MM-dd" })
      {
        string text = simple.ToString(format, dialect);
        Assert.Equal(text, astronomical.ToString(format, dialect));
        Assert.Equal(gregorian, KurdishDate.Parse(text, dialect).ToDateTime());
        Assert.Equal(gregorian, KurdishAstronomicalDate.Parse(text, dialect).ToDateTime());
      }
    }
  }

  [Fact]
  public void DayTokensDoNotReplaceLettersInMonthNamesOrLiterals()
  {
    var date = new DateTime(2025, 3, 20);
    const string format = "d MMMM yyyy 'd' MMM MM";
    const string expected = "20 Adar 2025 d Ada 03";
    Assert.Equal(expected, GregorianSoraniFormatter.Format(date, format: format));
    Assert.Equal(expected, GregorianKurmanjiFormatter.Format(date, format: format));
  }
}
