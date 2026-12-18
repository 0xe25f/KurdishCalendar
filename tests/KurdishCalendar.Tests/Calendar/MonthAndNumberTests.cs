using System;
using KurdishCalendar.Core;
using Xunit;

namespace KurdishCalendar.Tests.Calendar;

public class MonthAndNumberTests
{
  [Theory]
  [InlineData(KurdishDialect.SoraniArabic)]
  [InlineData(KurdishDialect.KurmanjiArabic)]
  [InlineData(KurdishDialect.HawramiArabic)]
  public void CustomTokensPadWithArabicIndicZero(KurdishDialect dialect)
  {
    var date = new KurdishDate(2705, 1, 2);
    Assert.Equal("٠٢/٠١/٠٥", date.ToString("dd/MM/yy", dialect));
    Assert.Equal("٢/١/٢٧٠٥", date.ToString("d/M/yyyy", dialect));
  }

  [Theory]
  [InlineData(int.MinValue)]
  [InlineData(int.MaxValue)]
  [InlineData(int.MaxValue - 1)]
  public void ExtremeMonthOffsetsAreRejected(int months)
  {
    Assert.Throws<ArgumentOutOfRangeException>(() => new KurdishDate(2725, 1, 1).AddMonths(months));
    Assert.Throws<ArgumentOutOfRangeException>(() => new KurdishAstronomicalDate(2725, 1, 1).AddMonths(months));
  }

  [Theory]
  [InlineData(1)]
  [InlineData(10699)]
  [InlineData(10700)]
  [InlineData(int.MaxValue)]
  public void ZeroMonthsPreservesEveryConstructibleYear(int year)
  {
    var date = new KurdishDate(year, 12, 29);
    Assert.Equal(date, date.AddMonths(0));
  }

  [Fact]
  public void MonthArithmeticIsIndependentOfGregorianConversion()
  {
    var start = new KurdishDate(10699, 12, 29);
    var next = new KurdishDate(10700, 1, 29);
    Assert.Equal(next, start.AddMonths(1));
    Assert.Equal(start, next.AddMonths(-1));
    Assert.Equal(new KurdishDate(10700, 7, 30), new KurdishDate(10700, 6, 31).AddMonths(1));
    Assert.Throws<ArgumentOutOfRangeException>(() => new KurdishDate(int.MaxValue, 12, 1).AddMonths(1));
    Assert.Throws<ArgumentOutOfRangeException>(() => new KurdishDate(1, 1, 1).AddMonths(-1));
    Assert.Throws<ArgumentOutOfRangeException>(() => new KurdishAstronomicalDate(3700, 12, 1).AddMonths(1));
  }

  [Fact]
  public void MonthOffsetLimitIsInclusiveInBothDirections()
  {
    var start = new KurdishDate(11000, 1, 1);
    Assert.Equal(21000, start.AddMonths(120000).Year);
    Assert.Equal(1000, start.AddMonths(-120000).Year);
    Assert.Throws<ArgumentOutOfRangeException>(() => start.AddMonths(120001));
    Assert.Throws<ArgumentOutOfRangeException>(() => start.AddMonths(-120001));
  }

  [Fact]
  public void NegativeMonthShiftClampsAndPreservesLongitude()
  {
    var date = KurdishAstronomicalDate.FromUtc(2726, 1, 31);
    Assert.Equal(KurdishAstronomicalDate.FromUtc(2725, 12, 29), date.AddMonths(-1));
    Assert.Equal(new KurdishDate(2725, 12, 29), new KurdishDate(2727, 1, 31).AddMonths(-13));
  }
}
