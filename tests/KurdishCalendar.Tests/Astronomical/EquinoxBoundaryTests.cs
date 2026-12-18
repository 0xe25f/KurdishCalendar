using System;
using KurdishCalendar.Core;
using Xunit;

namespace KurdishCalendar.Tests.Astronomical;

public class EquinoxBoundaryTests
{
  [Theory]
  [InlineData(1972, 42.184)]
  [InlineData(1973, 44.184)]
  [InlineData(2000, 64.184)]
  [InlineData(2015, 67.184)]
  [InlineData(2016, 68.184)]
  [InlineData(2026, 69.184)]
  public void MarchOffsetIncludesOnlyElapsedLeapSeconds(int year, double seconds)
  {
    Assert.Equal(seconds, EquinoxTimeScale.OffsetSeconds(year), 6);
  }

  [Fact]
  public void TimeCorrectionPrecedesLocalDaySelection()
  {
    var reference = new DateTime(2021, 3, 20, 9, 37, 0, DateTimeKind.Utc);
    var actual = KurdishAstronomicalDate.GetEquinoxMomentUtc(2721);
    Assert.InRange(Math.Abs((actual - reference).TotalSeconds), 0, 60);
    // At 144.5° west local midnight falls at 09.38 UTC.
    Assert.Equal(new DateTime(2021, 3, 19), KurdishAstronomicalDate.FromLongitude(2721, 1, 1, -144.5).ToDateTime());
  }

  [Theory]
  [InlineData(1)]
  [InlineData(999)]
  [InlineData(1000)]
  [InlineData(1500)]
  [InlineData(1582)]
  [InlineData(1583)]
  [InlineData(2999)]
  [InlineData(3000)]
  public void EquinoxUsesProlepticGregorianYear(int year)
  {
    var moment = KurdishAstronomicalDate.GetEquinoxMomentUtc(year + 700);
    Assert.Equal(DateTimeKind.Utc, moment.Kind);
    Assert.Equal(year, moment.Year);
    Assert.Equal(3, moment.Month);
    Assert.InRange(moment.Day, 18, 23);
    var first = KurdishAstronomicalDate.FromDateTime(moment, 0);
    Assert.Equal(1, first.DayOfYear);
    Assert.Equal(moment.Date, first.ToDateTime());
  }

  [Theory]
  [InlineData(700)]
  [InlineData(3701)]
  public void UnsupportedYearsAreRejected(int year)
  {
    Assert.Throws<ArgumentOutOfRangeException>(() => KurdishAstronomicalDate.GetEquinoxMomentUtc(year));
    Assert.Throws<ArgumentOutOfRangeException>(() => KurdishAstronomicalDate.GetEquinoxMoment(year));
    Assert.Throws<ArgumentOutOfRangeException>(() => new KurdishAstronomicalDate(year, 1, 1));
  }
}
