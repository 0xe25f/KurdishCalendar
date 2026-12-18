---
layout: default  # ← Uses the THEME's default layout
title: Kurdish Calendar - Astronomical Calculations
---

# Astronomical Calculations

Guide to astronomical precision in the Kurdish Calendar library.

## Overview

The Kurdish Calendar library provides two calendar types:

1. **KurdishDate** — Simplified calculation (fixed 21 March for Nowruz)
2. **KurdishAstronomicalDate** — Astronomical precision (actual spring equinox calculation)

## When to Use Astronomical Precision

### Use Astronomical Dates For:

✅ **Cultural Ceremonies** — Nowruz celebrations where exact timing matters
✅ **Religious Observations** — When astronomical accuracy is required
✅ **Official Documents** — Legal or governmental documents requiring precision
✅ **Academic Research** — Historical or astronomical studies
✅ **Iranian Calendar Synchronisation** — Matching official Iranian Solar Hijri calendar
✅ **Multi-Location Coordination** — When Nowruz dates vary by longitude

### Use Simplified Dates For:

✅ **General Applications** — Most everyday use cases (99.9% of applications)
✅ **Performance-Critical Code** — When speed is essential
✅ **Historical Records** — When exact equinox timing is unknown
✅ **User Interfaces** — Simple date pickers and displays
✅ **Data Storage** — Predictable date representations

## Astronomical Precision Details

### Accuracy

- **Algorithm**: Jean Meeus "Astronomical Algorithms" (1998), Chapter 27
- **Precision**: within one minute of the reference times for 2000–2030
- **Validation**: Tested against Fred Espenak's ephemeris data (2000-2030)

### How it works

The [Meeus equinox formula](https://auass.com/wp-content/uploads/2021/01/Astronomical-Algorithms.pdf#page=186) gives a Julian Ephemeris Day in Terrestrial Time. The calculation uses the early polynomial before Gregorian year 1000 and the modern polynomial thereafter. Dates use the proleptic Gregorian calendar throughout.

For March 1972–2026 the library subtracts 32.184 seconds plus the [US Naval Observatory TAI–UTC offset](https://maia.usno.navy.mil/ser7/tai-utc.dat). Outside that interval it estimates Universal Time using the [Espenak–Meeus ΔT polynomials](https://eclipse.gsfc.nasa.gov/SEhelp/deltatpoly2004.html). Future leap seconds are unknown. Historical and projected times are approximations.

The library adds four minutes per degree east to find the local mean solar time. The local calendar day containing the equinox becomes Newroz. Civil time zones and daylight saving rules do not enter this calculation.

For 20 March 2025 the calculation gives approximately 09:01:36 UTC, 11:57:36 at Erbil longitude and 12:31:36 at Tehran longitude.

## Creating Astronomical Dates

### Default Constructor (Erbil)

```csharp
// Uses Erbil longitude (44.0°E) by default
KurdishAstronomicalDate date = new KurdishAstronomicalDate(2725, 1, 1);

// From Gregorian DateTime
DateTime gregorian = new DateTime(2025, 3, 21);
KurdishAstronomicalDate dateFromGregorian = new KurdishAstronomicalDate(gregorian);
```

### Named Location Factories

```csharp
// Erbil, capital of Kurdistan Region (44.0°E)
var erbil = KurdishAstronomicalDate.FromErbil(2725, 1, 1);

// Sulaymaniyah (45.0°E)
var sulaymaniyah = KurdishAstronomicalDate.FromSulaymaniyah(2725, 1, 1);

// Tehran meridian - matches Iranian official calendar (52.5°E)
var tehran = KurdishAstronomicalDate.FromTehran(2725, 1, 1);

// UTC (0.0°E)
var utc = KurdishAstronomicalDate.FromUtc(2725, 1, 1);
```

### Custom Longitude

```csharp
// Baghdad (44.3661°E)
var baghdad = KurdishAstronomicalDate.FromLongitude(2725, 1, 1, 44.3661);

// Kirkuk (44.3922°E)
var kirkuk = KurdishAstronomicalDate.FromLongitude(2725, 1, 1, 44.3922);

// Duhok (42.9875°E)
var duhok = KurdishAstronomicalDate.FromLongitude(2725, 1, 1, 42.9875);

// London (-0.1276°E) - for diaspora
var london = KurdishAstronomicalDate.FromLongitude(2725, 1, 1, -0.1276);
```

### From Gregorian with Longitude

```csharp
DateTime gregorian = new DateTime(2025, 3, 20);

// Default Erbil
var date1 = KurdishAstronomicalDate.FromDateTime(gregorian);

// Custom longitude
var date2 = KurdishAstronomicalDate.FromDateTime(gregorian, 52.5); // Tehran
```

## Longitude Impact on Dates

### Why Longitude Matters

The same instant can fall on two different calendar days.

```csharp
var erbil = KurdishAstronomicalDate.FromErbil(2725, 1, 1);
var west = KurdishAstronomicalDate.FromLongitude(2725, 1, 1, -150);
Console.WriteLine(erbil.ToDateTime().ToString("yyyy-MM-dd")); // 2025-03-20
Console.WriteLine(west.ToDateTime().ToString("yyyy-MM-dd"));  // 2025-03-19
```

### Longitude Values for Major Cities

| Location | Longitude | Constant |
|----------|-----------|----------|
| Erbil | 44.0°E | `DefaultLongitude` |
| Sulaymaniyah | 45.0°E | `SulaymaniyahLongitude` |
| Tehran | 52.5°E | `TehranLongitude` |
| Baghdad | 44.3661°E | (custom) |
| Kirkuk | 44.3922°E | (custom) |
| Duhok | 42.9875°E | (custom) |

## Leap Year Determination

### Simplified Method (KurdishDate)

Each year begins on 21 March. Year 2727 contains 29 February 2028 and ends on 20 March 2028, so it has 366 days. The usual Gregorian century exceptions apply.

```csharp
bool isLeap = new KurdishDate(2727, 1, 1).IsLeapYear; // true
```

### Astronomical Method (KurdishAstronomicalDate)

Calculates actual days between consecutive Nowruz dates:
- If 366 days between Nowruz dates → leap year
- If 365 days between Nowruz dates → common year

```csharp
KurdishAstronomicalDate date = KurdishAstronomicalDate.FromErbil(2725, 1, 1);
bool isLeap = date.IsLeapYear;  // Astronomical calculation

// How it works internally:
// 1. Calculate Nowruz for year 2725
// 2. Calculate Nowruz for year 2726
// 3. Count days between them
// 4. If 366 days → leap year, if 365 days → common year
```

### Comparison

```csharp
int year = 2725;

// Simplified
KurdishDate simplified = new KurdishDate(year, 1, 1);
bool simplifiedLeap = simplified.IsLeapYear;

// Astronomical (Erbil)
KurdishAstronomicalDate astro = KurdishAstronomicalDate.FromErbil(year, 1, 1);
bool astronomicalLeap = astro.IsLeapYear;

Console.WriteLine($"Simplified:    {simplifiedLeap}");
Console.WriteLine($"Astronomical:  {astronomicalLeap}");

// Usually match, but can differ in edge cases
```

## Finding equinox moments

`ToDateTime()` returns midnight on the Gregorian date. To obtain the estimated time of the equinox, pass the Kurdish year to the static methods.

```csharp
DateTime utc = KurdishAstronomicalDate.GetEquinoxMomentUtc(2726);
DateTime erbil = KurdishAstronomicalDate.GetEquinoxMoment(2726, 44.0);
Console.WriteLine(utc.ToString("yyyy-MM-dd HH:mm:ss"));   // 2026-03-20 14:45:35
Console.WriteLine(erbil.ToString("yyyy-MM-dd HH:mm:ss")); // 2026-03-20 17:41:35
```

## Converting Between Types

### Simplified to Astronomical

```csharp
KurdishDate simplified = new KurdishDate(2725, 1, 1);

// Lossless conversion (keeps same Y/M/D values)
KurdishAstronomicalDate astro1 = simplified.ToAstronomical();
Console.WriteLine($"Lossless: {astro1.Year}/{astro1.Month}/{astro1.Day}");
// Output: "Lossless: 2725/1/1"

// Recalculated conversion (via Gregorian, may differ by 1-2 days)
KurdishAstronomicalDate astro2 = simplified.ToAstronomicalRecalculated();
Console.WriteLine($"Recalculated: {astro2.Year}/{astro2.Month}/{astro2.Day}");
// Output: May differ if equinox dates differ

// With custom longitude
KurdishAstronomicalDate astro3 = simplified.ToAstronomical(52.5); // Tehran
```

### Astronomical to Simplified

```csharp
KurdishAstronomicalDate astro = KurdishAstronomicalDate.FromErbil(2725, 1, 1);

// Lossless conversion (keeps same Y/M/D values)
KurdishDate simplified1 = astro.ToSimplifiedDate();
Console.WriteLine($"Lossless: {simplified1.Year}/{simplified1.Month}/{simplified1.Day}");
// Output: "Lossless: 2725/1/1"

// Recalculated conversion (via Gregorian)
KurdishDate simplified2 = astro.ToStandardDateRecalculated();
Console.WriteLine($"Recalculated: {simplified2.Year}/{simplified2.Month}/{simplified2.Day}");
```

### Why Recalculated Conversions May Differ

```csharp
// Simplified uses fixed 21 March
KurdishDate simplified = new KurdishDate(2725, 1, 1);
DateTime gregorianSimplified = simplified.ToDateTime();
Console.WriteLine($"Simplified Nowruz 2725: {gregorianSimplified:yyyy-MM-dd}");
// Output: "Simplified Nowruz 2725: 2025-03-21"

// Astronomical calculates actual equinox (might be 20 or 22 March)
KurdishAstronomicalDate astro = KurdishAstronomicalDate.FromErbil(2725, 1, 1);
DateTime gregorianAstro = astro.ToDateTime();
Console.WriteLine($"Astronomical Nowruz 2725: {gregorianAstro:yyyy-MM-dd}");
// Output: "Astronomical Nowruz 2725: 2025-03-20" (actual equinox)

// Difference: 1 day
```

## Performance Considerations

### Caching

The concurrent cache shares each Gregorian year's UTC estimate across all longitudes. Clearing the cache during a calculation is safe. A calculation in progress can repopulate it.

```csharp
KurdishAstronomicalDate.ClearEquinoxCache(2025); // Gregorian year for Kurdish 2725
KurdishAstronomicalDate.ClearEquinoxCache();
```

### Performance Comparison

| Operation | Simplified | Astronomical (uncached) | Astronomical (cached) |
|-----------|-----------|------------------------|----------------------|
| Date creation | ~5μs | ~50μs | ~0.1μs |
| Conversion to Gregorian | ~0.1μs | ~0.1μs | ~0.1μs |
| Leap year check | ~0.1μs | ~50μs (first time) | ~0.1μs |

## Validation and Accuracy

The regression suite compares 2000–2030 against [Fred Espenak’s tables](https://www.astropixels.com/ephemeris/soleq2001.html) with a one-minute tolerance. Those results do not establish a bound for other years. Close to midnight a small difference can affect the local day.

Astronomical dates support Kurdish years 701–3700, corresponding to equinox years 1–3000. The calculation extrapolates one additional start internally to determine the length of the last year. Unsupported years raise `ArgumentOutOfRangeException`.

## Practical Examples

### Cultural Event Planner

```csharp
public class NewrozPlanner
{
  public void PlanNewrozCelebration(int year, double longitude)
  {
    var newroz = KurdishAstronomicalDate.FromLongitude(year, 1, 1, longitude);
    DateTime equinoxUtc = KurdishAstronomicalDate.GetEquinoxMomentUtc(year);
    DateTime localEquinox = KurdishAstronomicalDate.GetEquinoxMoment(year, longitude);

    Console.WriteLine($"Newroz {year} Astronomical Details:");
    Console.WriteLine($"Spring Equinox (UTC): {equinoxUtc:yyyy-MM-dd HH:mm:ss}");
    Console.WriteLine($"Local Time: {localEquinox:yyyy-MM-dd HH:mm:ss}");
    Console.WriteLine($"Gregorian Date: {localEquinox:dddd, dd MMMM yyyy}");
    Console.WriteLine($"Kurdish Date: {newroz.ToString("D", KurdishDialect.SoraniLatin)}");
  }
}

// Usage
var planner = new NewrozPlanner();
planner.PlanNewrozCelebration(2726, 44.0); // Erbil
```

### Multi-Location Coordination

```csharp
public void CompareNewrozDates(int year)
{
  var locations = new Dictionary<string, double>
  {
    { "Erbil", 44.0 },
    { "Sulaymaniyah", 45.0 },
    { "Tehran", 52.5 },
    { "London", -0.1276 },
    { "New York", -74.0 }
  };

  Console.WriteLine($"Newroz {year} across locations:");
  
  foreach (var location in locations)
  {
    var newroz = KurdishAstronomicalDate.FromLongitude(year, 1, 1, location.Value);
    DateTime gregorian = newroz.ToDateTime();
    
    Console.WriteLine($"{location.Key,-15}: {gregorian:yyyy-MM-dd HH:mm:ss} UTC");
  }
}
```

### Leap Year Analysis

```csharp
public void AnalyseLeapYears(int startYear, int endYear)
{
  Console.WriteLine("Year | Simplified | Astronomical | Match?");
  Console.WriteLine("-----|------------|--------------|-------");
  
  for (int year = startYear; year <= endYear; year++)
  {
    var simplified = new KurdishDate(year, 1, 1);
    var astronomical = KurdishAstronomicalDate.FromErbil(year, 1, 1);
    
    bool simpLeap = simplified.IsLeapYear;
    bool astroLeap = astronomical.IsLeapYear;
    bool match = simpLeap == astroLeap;
    
    Console.WriteLine($"{year} | {simpLeap,-10} | {astroLeap,-12} | {(match ? "✓" : "✗")}");
  }
}

// Usage
AnalyseLeapYears(2720, 2730);
```

## Best Practices

### 1. Use Astronomical Only When Needed

```csharp
// Good - simplified for general use
KurdishDate birthdayReminder = new KurdishDate(2700, 5, 15);

// Good - astronomical for ceremony
KurdishAstronomicalDate newrozCeremony = KurdishAstronomicalDate.FromErbil(2726, 1, 1);
```

### 2. Specify Longitude Explicitly

```csharp
// Good - explicit longitude
var date = KurdishAstronomicalDate.FromLongitude(2725, 1, 1, 44.3661);

// Acceptable - named location
var date2 = KurdishAstronomicalDate.FromErbil(2725, 1, 1);

// Avoid - relies on default
var date3 = new KurdishAstronomicalDate(2725, 1, 1);
```

### 3. Document Which Type You're Using

```csharp
/// <summary>
/// Stores user's birthdate using simplified calculation.
/// Astronomical precision not required for birthday tracking.
/// </summary>
public KurdishDate BirthDate { get; set; }

/// <summary>
/// Stores official Nowruz date using astronomical calculation.
/// Required for ceremony scheduling and official documents.
/// </summary>
public KurdishAstronomicalDate OfficialNewroz { get; set; }
```

## See Also

- [API Reference](api-reference.md) — Complete API documentation
- [Examples](examples.md) — Practical code examples
- [Getting Started](getting-started.md) — Installation and basics
- [Testing](testing.md) — Validation and accuracy details

---

**بەختێکی باش! (Good luck!)**