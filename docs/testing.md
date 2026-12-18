---
layout: default  # ← Uses the THEME's default layout
title: Kurdish Calendar - Testing
---

# Testing

Guide to testing, validation and timing accuracy for the Kurdish Calendar library.

## Regression checks in 1.1.0

Run `dotnet test KurdishCalendar.sln -c Release` with the .NET 10 SDK. The xUnit suite covers 400 simplified year boundaries, parallel cache access and invalidation, astronomical leap-day parsing, Gregorian conversions, equality in sets, weekday names, token replacement, Arabic-Indic padding and extreme month offsets. Equinox tests cover the polynomial boundaries, leap seconds and a longitude where the time correction changes the day.

`GregorianCompatibilityTests` checks years 1–31, script validation and Sorani abbreviations. It round-trips standalone Sorani and Kurmanji short and long dates through both calendars with right-to-left Latin and left-to-right Arabic text. It measures managed allocations for 4,096 repeated quotes or backslashes, allowing space for both output strings and their builders. `MonthAndNumberTests` checks zero shifts, year 10699 crossings, month-end clamping, offset limits and integer overflow.

## Test Coverage

### Test Statistics

- **Total Tests**: 499 unit tests
- **Validated Range**: Years 2000-2030 (astronomical)
- **Tested Dialects**: All 10 combinations

### Test Categories

1. **Date Creation** — Constructor validation and edge cases
2. **Date Conversion** — Kurdish ↔ Gregorian round-trip
3. **Date Arithmetic** — Adding/subtracting days, months, years
4. **Leap Years** — Both simplified and astronomical methods
5. **Formatting** — All dialects and scripts
6. **Parsing** — All supported input formats
7. **Astronomical Calculations** — Equinox accuracy
8. **Edge Cases** — Boundary conditions and limits

## Validation Method

### Astronomical Calculations

**Algorithm Source:**
- Jean Meeus, "Astronomical Algorithms" (1991/1998), Chapter 27

**Validation Source:**
- Fred Espenak, "Solstice & Equinox Tables"
- www.Astropixels.com/ephemeris/soleq2001.html

**Validation Range:**
- Years 2000-2030 tested against published ephemeris data
- Accuracy: within one minute of the reference times for 2000–2030

**Example Validation:**
```
Year | Published Equinox (UTC)  | Calculated Equinox (UTC) | Difference
-----|--------------------------|--------------------------|------------
2020 | 2020-03-20 03:50:00      | 2020-03-20 03:50:00      |   0 seconds
2025 | 2025-03-20 09:02:00      | 2025-03-20 09:01:36      | -24 seconds
2030 | 2030-03-20 13:51:00      | 2030-03-20 13:51:46      | +46 seconds
```

### Round-Trip Conversion

All conversions validated for consistency:

Place these methods in a public xUnit test class with `using System;`, `using KurdishCalendar.Core;` and `using Xunit;`.

```csharp
[Fact]
public void RoundTripConversion_MaintainsDate()
{
  // Create Kurdish date
  KurdishDate original = new KurdishDate(2725, 6, 15);
  
  // Convert to Gregorian
  DateTime gregorian = original.ToDateTime();
  
  // Convert back to Kurdish
  KurdishDate roundTrip = KurdishDate.FromDateTime(gregorian);
  
  // Verify equality
  Assert.Equal(original, roundTrip);
}
```

### Leap Year Validation

```csharp
[Fact]
public void SimplifiedYearsIncludeTheFollowingFebruary()
{
  for (int year = 2700; year < 3100; year++)
  {
    var date = new KurdishDate(year, 1, 1);
    Assert.Equal(DateTime.IsLeapYear(year - 699), date.IsLeapYear);
  }
}
```

## Accuracy Guarantees

### Simplified Dates (KurdishDate)

✅ **Guaranteed Accurate For:**
- Date arithmetic (adding/subtracting days, months, years)
- Round-trip conversions (Kurdish ↔ Gregorian)
- Leap year pattern (21 March starts)
- Internal consistency

⚠️ **Known Limitations:**
- Uses fixed 21 March for Nowruz (actual equinox varies 19-22 March)
- May differ from astronomical dates by 1-2 days
- Historical dates before 1800 calculated but not validated

### Astronomical Dates (KurdishAstronomicalDate)

✅ **Guaranteed Accurate For:**
- Equinox timing: one-minute tolerance for 2000–2030
- Validated years: 2000-2030 (tested against published data)
- Longitude-based date determination
- Astronomical leap year calculation

⚠️ **Known Limitations:**
- Historical dates before 1800: calculated but not validated
- Future dates after 2200: slight accuracy degradation
- Requires 4+ decimal places for city-level longitude precision

### Month and Day Names

✅ **Verified Sources:**
- **Sorani/Kurmanji Gregorian**: Kurdistan Regional Government (gov.krd)
- **Hawrami Days**: D.N. MacKenzie (1966)
- **Hawrami Months**: Zaniary.com

⚠️ **Note:**
- Regional variations may exist
- Community verification recommended for specific localities

## Running Tests

### Prerequisites

```bash
# Install .NET 10.0 SDK
dotnet --version  # Should be 10.0 or higher
```

### Clone Repository

```bash
git clone https://github.com/0xe25f/KurdishCalendar
cd KurdishCalendar
```

### Run All Tests

```bash
cd tests/KurdishCalendar.Tests
dotnet test
```

**Expected Output:**
```
Starting test execution, please wait...
Total tests: 499
Passed: 499
Failed: 0
Skipped: 0
```

### Run Specific Test Category

Filter the existing suite by class or method name. Use `Category=Conversion` only for tests marked with `[Trait("Category", "Conversion")]`.

```bash
# Date conversion tests
dotnet test --filter "FullyQualifiedName~ToDateTime"

# Astronomical tests
dotnet test --filter "FullyQualifiedName~Astronomical"

# Formatting tests
dotnet test --filter "FullyQualifiedName~Formatter"

# Parsing tests
dotnet test --filter "FullyQualifiedName~Parsing"
```

### Run with Detailed Output

```bash
dotnet test --logger "console;verbosity=detailed"
```

## Test Examples

### Date Creation Tests

```csharp
[Fact]
public void Constructor_ValidDate_CreatesDate()
{
  var date = new KurdishDate(2725, 6, 15);
  
  Assert.Equal(2725, date.Year);
  Assert.Equal(6, date.Month);
  Assert.Equal(15, date.Day);
}

[Fact]
public void Constructor_InvalidMonth_ThrowsException()
{
  Assert.Throws<ArgumentOutOfRangeException>(() =>
  {
    var date = new KurdishDate(2725, 13, 1); // Month 13 doesn't exist
  });
}

[Fact]
public void Constructor_InvalidDay_ThrowsException()
{
  Assert.Throws<ArgumentOutOfRangeException>(() =>
  {
    var date = new KurdishDate(2725, 7, 31); // Month 7 has only 30 days
  });
}
```

### Conversion Tests

```csharp
[Fact]
public void Newroz2725_ConvertsToMarch21()
{
  var kurdish = new KurdishDate(2725, 1, 1);
  DateTime gregorian = kurdish.ToDateTime();
  
  Assert.Equal(2025, gregorian.Year);
  Assert.Equal(3, gregorian.Month);
  Assert.Equal(21, gregorian.Day);
}

[Fact]
public void March21_2025_ConvertsToNewroz2725()
{
  DateTime gregorian = new DateTime(2025, 3, 21);
  var kurdish = KurdishDate.FromDateTime(gregorian);
  
  Assert.Equal(2725, kurdish.Year);
  Assert.Equal(1, kurdish.Month);
  Assert.Equal(1, kurdish.Day);
}
```

### Arithmetic Tests

```csharp
[Fact]
public void AddDays_OneDay_IncrementsCorrectly()
{
  var date = new KurdishDate(2725, 1, 1);
  var tomorrow = date.AddDays(1);
  
  Assert.Equal(2725, tomorrow.Year);
  Assert.Equal(1, tomorrow.Month);
  Assert.Equal(2, tomorrow.Day);
}

[Fact]
public void AddMonths_CrossesYearBoundary()
{
  var date = new KurdishDate(2724, 12, 15);
  var nextMonth = date.AddMonths(1);
  
  Assert.Equal(2725, nextMonth.Year);
  Assert.Equal(1, nextMonth.Month);
  Assert.Equal(15, nextMonth.Day);
}
```

### Formatting Tests

```csharp
[Fact]
public void Format_SoraniLatin_LongDate()
{
  var date = new KurdishDate(2725, 6, 15);
  string formatted = date.ToString("D", KurdishDialect.SoraniLatin);
  
  Assert.Equal("15 Xermanan 2725", formatted);
}

[Fact]
public void Format_SoraniArabic_UsesArabicNumerals()
{
  var date = new KurdishDate(2725, 6, 15);
  string formatted = date.ToString("d", KurdishDialect.SoraniArabic);
  
  // Arabic-Indic numerals
  Assert.Equal("٢٧٢٥/٦/١٥", formatted);
}
```

### Parsing Tests

```csharp
[Fact]
public void Parse_LongFormat_ParsesCorrectly()
{
  string input = "15 Xermanan 2725";
  var parsed = KurdishDate.Parse(input, KurdishDialect.SoraniLatin);
  
  Assert.Equal(2725, parsed.Year);
  Assert.Equal(6, parsed.Month);
  Assert.Equal(15, parsed.Day);
}

[Fact]
public void Parse_InvalidFormat_ThrowsException()
{
  Assert.Throws<FormatException>(() =>
  {
    KurdishDate.Parse("invalid", KurdishDialect.SoraniLatin);
  });
}

[Fact]
public void TryParse_InvalidFormat_ReturnsFalse()
{
  bool success = KurdishDate.TryParse(
    "invalid",
    KurdishDialect.SoraniLatin,
    out KurdishDate result
  );
  
  Assert.False(success);
}
```

### Astronomical Tests

```csharp
[Fact]
public void AstronomicalDate_2025Equinox_WithinOneMinute()
{
  var expected = new DateTime(2025, 3, 20, 9, 2, 0, DateTimeKind.Utc);
  var calculated = KurdishAstronomicalDate.GetEquinoxMomentUtc(2725);
  Assert.InRange((calculated - expected).Duration().TotalSeconds, 0, 60);
}

[Fact]
public void AstronomicalLeapYear_Calculated_From366DayYear()
{
  var date = KurdishAstronomicalDate.FromErbil(2725, 1, 1);
  
  // Determine leap year by counting days between consecutive Nowruz dates
  DateTime thisNowruz = date.ToDateTime();
  var nextYear = KurdishAstronomicalDate.FromErbil(2726, 1, 1);
  DateTime nextNowruz = nextYear.ToDateTime();
  
  int daysBetween = (nextNowruz.Date - thisNowruz.Date).Days;
  bool expectedLeap = (daysBetween == 366);
  
  Assert.Equal(expectedLeap, date.IsLeapYear);
}
```

## Continuous Integration

### GitHub Actions Workflow

```yaml
name: Tests

on: [push, pull_request]

jobs:
  test:
    runs-on: ubuntu-latest
    
    steps:
    - uses: actions/checkout@v3
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: '10.0.x'
    
    - name: Restore dependencies
      run: dotnet restore
    
    - name: Build
      run: dotnet build --no-restore
    
    - name: Test
      run: dotnet test --no-build --verbosity normal
```

## Performance Testing

### Timing equinox lookups

Run this example in isolation. Clearing the cache affects the whole process. The cache key is the Gregorian year 2025, which corresponds to Kurdish year 2725. Timings vary with the machine and runtime warm-up.

```csharp
const int year = 2725;
KurdishAstronomicalDate.ClearEquinoxCache(2025);

var timer = System.Diagnostics.Stopwatch.StartNew();
DateTime first = KurdishAstronomicalDate.GetEquinoxMomentUtc(year);
timer.Stop();
Console.WriteLine($"First lookup: {timer.ElapsedTicks} ticks");

timer.Restart();
DateTime cached = KurdishAstronomicalDate.GetEquinoxMomentUtc(year);
timer.Stop();
Console.WriteLine($"Cached lookup: {timer.ElapsedTicks} ticks");
Console.WriteLine(first == cached); // True
```

## Edge Cases Tested

### Boundary Dates

```csharp
[Fact]
public void LastDayOfYear_NonLeap()
{
  var date = new KurdishDate(2724, 12, 29); // Non-leap year
  var nextDay = date.AddDays(1);
  
  Assert.Equal(2725, nextDay.Year);
  Assert.Equal(1, nextDay.Month);
  Assert.Equal(1, nextDay.Day);
}

[Fact]
public void LastDayOfYear_Leap()
{
  var date = new KurdishDate(2727, 12, 30); // Leap year
  var nextDay = date.AddDays(1);
  
  Assert.Equal(2728, nextDay.Year);
  Assert.Equal(1, nextDay.Month);
  Assert.Equal(1, nextDay.Day);
}
```

### Month Transitions

```csharp
[Fact]
public void AddMonths_From31DayMonth_To30DayMonth()
{
  var date = new KurdishDate(2725, 6, 31); // Xermanan (31 days)
  var nextMonth = date.AddMonths(1); // Rezber (30 days)
  
  // Should adjust to last day of month
  Assert.Equal(30, nextMonth.Day);
}
```

### Year Boundaries

```csharp
[Fact]
public void SubtractDays_CrossesYearBoundary()
{
  var date = new KurdishDate(2725, 1, 1);
  var previousDay = date.AddDays(-1);
  
  Assert.Equal(2724, previousDay.Year);
  Assert.Equal(12, previousDay.Month);
  Assert.Equal(29, previousDay.Day);
}
```

## Reporting Issues

### Bug Reports

When reporting bugs, please include:

1. **Library version**: Check package version
2. **Code snippet**: Minimal reproducible example
3. **Expected behaviour**: What should happen
4. **Actual behaviour**: What actually happens
5. **Environment**: OS, .NET version, etc.

**Example:**

* **Version**: 1.1.0
* **Environment**: .NET 10.0, Windows 11

**Code**:
```csharp
try
{
  var date = new KurdishDate(2725, 13, 1);
}
catch (ArgumentOutOfRangeException)
{
  Console.WriteLine("ArgumentOutOfRangeException");
}
```

* **Expected**: ArgumentOutOfRangeException
* **Actual**: Record the observed result here. Version 1.1.0 throws the expected exception.
* **Additional Context**: ...

### Feature Requests

For feature requests, please describe:

1. **Use case**: Why is this feature needed?
2. **Proposed API**: How should it work?
3. **Alternatives considered**: Other approaches tried

## Contributing Tests

When adding new features, please include:

1. **Unit tests** for all new functionality
2. **Edge case tests** for boundary conditions
3. **Documentation** in code comments
4. **Examples** in documentation files

See [Contributing Guide](contributing.md) for more details.

## Test Data Sources

### Astronomical Reference Data
- Fred Espenak, "Solstice & Equinox Tables" (www.Astropixels.com)
- NASA JPL Horizons System
- Jean Meeus, "Astronomical Algorithms" (1991/1998)

### Linguistic Reference Data
- Kurdistan Regional Government (gov.krd) publications
- D.N. MacKenzie, "The Dialect of Awroman" (1966)
- Zaniary.com Kurdish language resources

## See Also

- [API Reference](api-reference.md) — Complete API documentation
- [Contributing](contributing.md) — Contribution guidelines
- [Examples](examples.md) — Practical code examples

---

**بەختێکی باش! (Good luck!)**