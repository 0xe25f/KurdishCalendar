using System;
using System.Collections.Generic;
using KurdishCalendar.Core;
using Xunit;

namespace KurdishCalendar.Tests;

public class DateEqualityTests
{
  [Fact]
  public void AstronomicalValuesUseExactLongitude()
  {
    var first = KurdishAstronomicalDate.FromErbil(2725, 1, 1);
    var second = KurdishAstronomicalDate.FromLongitude(2725, 1, 1, 44.005);
    var third = KurdishAstronomicalDate.FromLongitude(2725, 1, 1, 44.011);
    Assert.False(first == second);
    Assert.False(second == third);
    Assert.False(first == third);
    var dates = new HashSet<KurdishAstronomicalDate> { first, second, third };
    Assert.Equal(3, dates.Count);
    Assert.Contains(new KurdishAstronomicalDate(2725, 1, 1), dates);
  }

  [Fact]
  public void InterfaceKeysShareGregorianDay()
  {
    var gregorian = new DateTime(2025, 3, 20);
    IKurdishDate simplified = new KurdishDate(gregorian);
    IKurdishDate astronomical = new KurdishAstronomicalDate(gregorian);
    IKurdishDate utc = KurdishAstronomicalDate.FromDateTime(gregorian, 0);
    Assert.True(simplified.Equals(astronomical));
    Assert.Equal(simplified.GetHashCode(), astronomical.GetHashCode());
    Assert.Contains(astronomical, new HashSet<IKurdishDate> { simplified });
    Assert.Contains(simplified, new HashSet<IKurdishDate> { astronomical });
    Assert.Single(new HashSet<IKurdishDate> { simplified, astronomical, utc });
  }
}
