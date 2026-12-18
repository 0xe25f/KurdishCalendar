using System;
using System.Threading.Tasks;
using KurdishCalendar.Core;
using Xunit;

namespace KurdishCalendar.Tests;

public class CalendarIntegrityTests
{
  [Fact]
  public void ParallelCalculationsAndClearsMatchSerialResults()
  {
    var expected = new DateTime[400];
    for (int i = 0; i < expected.Length; i++)
    {
      expected[i] = KurdishAstronomicalDate.GetEquinoxMomentUtc(2500 + i);
    }

    KurdishAstronomicalDate.ClearEquinoxCache();
    Parallel.For(0, 10000, i =>
    {
      int index = i % expected.Length;
      if (i % 113 == 0) KurdishAstronomicalDate.ClearEquinoxCache();
      if (i % 3 == 0) KurdishAstronomicalDate.ClearEquinoxCache(1800 + index);
      Assert.Equal(expected[index], KurdishAstronomicalDate.GetEquinoxMomentUtc(2500 + index));
    });
  }

  [Fact]
  public void SimplifiedYearEndsRoundTripAcrossGregorianCycle()
  {
    for (int year = 2000; year < 2400; year++)
    {
      var end = new DateTime(year, 3, 20);
      var last = new KurdishDate(end);
      Assert.Equal(new KurdishDate(year + 699, 12, DateTime.IsLeapYear(year) ? 30 : 29), last);
      Assert.Equal(end, last.ToDateTime());
      Assert.Equal(new KurdishDate(year + 700, 1, 1), last.AddDays(1));
      Assert.Equal(last, last.AddDays(1).AddDays(-1));
      for (var day = end.AddYears(-1).AddDays(1); day <= end; day = day.AddDays(1))
      {
        Assert.Equal(day, new KurdishDate(day).ToDateTime());
      }
    }
  }

  [Theory]
  [InlineData("30/12/2722", "30/12/2723")]
  [InlineData("30 Reşeme 2722", "30 Reşeme 2723")]
  public void AstronomicalParsingUsesLocalLeapYear(string valid, string invalid)
  {
    const KurdishDialect dialect = KurdishDialect.SoraniLatin;
    Assert.True(KurdishAstronomicalDate.TryParse(valid, dialect, out var parsed));
    Assert.Equal(new KurdishAstronomicalDate(2722, 12, 30), parsed);
    Assert.False(KurdishAstronomicalDate.TryParse(invalid, dialect, out var rejected));
    Assert.Equal(default, rejected);
    Assert.Throws<ArgumentOutOfRangeException>(() => KurdishAstronomicalDate.Parse(invalid, dialect));
  }

  [Theory]
  [InlineData(44)]
  [InlineData(-150)]
  public void GregorianParsingPreservesCalendarDayAtLongitude(double longitude)
  {
    var date = KurdishAstronomicalDate.Parse("20 Adar 2025", KurdishDialect.SoraniGregorianLatin, longitude);
    Assert.Equal(longitude, date.Longitude);
    Assert.Equal(new DateTime(2025, 3, 20), date.ToDateTime());
  }
}
