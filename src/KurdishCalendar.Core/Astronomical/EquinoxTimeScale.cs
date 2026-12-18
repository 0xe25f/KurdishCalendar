using System;

namespace KurdishCalendar.Core;

internal static class EquinoxTimeScale
{
  // Terrestrial Time is 32.184 seconds ahead of International Atomic Time.
  // Each entry is the first March with a new TAI–UTC offset after March 1972.
  // https://maia.usno.navy.mil/ser7/tai-utc.dat
  internal static double OffsetSeconds(int year)
  {
    if (year is >= 1972 and <= 2026)
    {
      ReadOnlySpan<int> changes =
      [
        1973, 1973, 1974, 1975, 1976, 1977, 1978, 1979, 1980, 1982,
        1983, 1984, 1986, 1988, 1990, 1991, 1993, 1994, 1995, 1996,
        1998, 1999, 2006, 2009, 2013, 2016, 2017
      ];
      int atomicOffset = 10;
      foreach (int change in changes)
      {
        if (change > year) break;
        atomicOffset++;
      }

      return 32.184 + atomicOffset;
    }

    // Outside the leap-second table use UT1 as an approximation to UTC.
    // Espenak and Meeus, https://eclipse.gsfc.nasa.gov/SEhelp/deltatpoly2004.html
    double y = year + 2.5 / 12;
    double u = (y - 1820) / 100;
    return year switch
    {
      < 500 => Polynomial(y / 100, 10583.6, -1014.41, 33.78311, -5.952053, -0.1798452, 0.022174192, 0.0090316521),
      < 1600 => Polynomial((y - 1000) / 100, 1574.2, -556.01, 71.23472, 0.319781, -0.8503463, -0.005050998, 0.0083572073),
      < 1700 => Polynomial(y - 1600, 120, -0.9808, -0.01532, 1.0 / 7129),
      < 1800 => Polynomial(y - 1700, 8.83, 0.1603, -0.0059285, 0.00013336, -1.0 / 1174000),
      < 1860 => Polynomial(y - 1800, 13.72, -0.332447, 0.0068612, 0.0041116, -0.00037436,
        0.0000121272, -0.0000001699, 0.000000000875),
      < 1900 => Polynomial(y - 1860, 7.62, 0.5737, -0.251754, 0.01680668, -0.0004473624, 1.0 / 233174),
      < 1920 => Polynomial(y - 1900, -2.79, 1.494119, -0.0598939, 0.0061966, -0.000197),
      < 1941 => Polynomial(y - 1920, 21.20, 0.84493, -0.076100, 0.0020936),
      < 1961 => Polynomial(y - 1950, 29.07, 0.407, -1.0 / 233, 1.0 / 2547),
      < 1972 => Polynomial(y - 1975, 45.45, 1.067, -1.0 / 260, -1.0 / 718),
      < 2050 => Polynomial(y - 2000, 62.92, 0.32217, 0.005589),
      < 2150 => -20 + 32 * u * u - 0.5628 * (2150 - y),
      _ => -20 + 32 * u * u
    };
  }

  private static double Polynomial(double x, params ReadOnlySpan<double> coefficients)
  {
    double value = 0;
    for (int i = coefficients.Length - 1; i >= 0; i--)
    {
      value = value * x + coefficients[i];
    }

    return value;
  }
}
