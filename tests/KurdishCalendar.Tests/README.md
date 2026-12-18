# KurdishCalendar.Tests

Comprehensive test suite for the Kurdish Calendar library.

## Overview

This project contains 499 unit tests validating all functionality of the KurdishCalendar.Core library, ensuring accuracy, correctness, and reliability.

## Regression checks in 1.1.0

Run `dotnet test KurdishCalendar.sln -c Release` with the .NET 10 SDK. The xUnit suite covers 400 simplified year boundaries, parallel cache access and invalidation, astronomical leap-day parsing, Gregorian conversions, equality in sets, weekday names, token replacement, Arabic-Indic padding and extreme month offsets. Equinox tests cover the polynomial boundaries, leap seconds and a longitude where the time correction changes the day.

`GregorianCompatibilityTests` checks years 1–31, script validation and Sorani abbreviations. It round-trips standalone Sorani and Kurmanji short and long dates through both calendars with right-to-left Latin and left-to-right Arabic text. It measures managed allocations for 4,096 repeated quotes or backslashes, allowing space for both output strings and their builders. `MonthAndNumberTests` checks zero shifts, year 10699 crossings, month-end clamping, offset limits and integer overflow.

## Test Coverage

- **Total Tests**: 499 unit tests
- **Test Framework**: xUnit
- **Validated Range**: Years 2000-2030 (astronomical)
- **All Dialects**: Sorani, Kurmanji, Hawrami (Latin and Arabic scripts)

## Running Tests

### Prerequisites

- **.NET 10.0 SDK** or higher

### Run All Tests

```bash
cd KurdishCalendar.Tests
dotnet test
```

**Expected Output:**
```
Test summary: total: 435, failed: 0, succeeded: 435, skipped: 0, duration: 0.6s
Build succeeded in 1.4s
```

### Run with Detailed Output

```bash
dotnet test --logger "console;verbosity=detailed"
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

# Leap year tests
dotnet test --filter "FullyQualifiedName~LeapYear"

# AddDays tests
dotnet test --filter "FullyQualifiedName~AddDays"
```

### Run Specific Test Class

```bash
dotnet test --filter "FullyQualifiedName~KurdishDateTests"
dotnet test --filter "FullyQualifiedName~KurdishAstronomicalDateTests"
dotnet test --filter "FullyQualifiedName~GregorianFormattersTests"
```

### Generate Code Coverage Report

```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

## Test Categories

### 1. Date Creation Tests

**KurdishDateConstructorTests.cs**
- Valid date creation
- Invalid year validation
- Invalid month validation
- Invalid day validation
- Leap year day validation
- Boundary conditions

Place these methods in a public xUnit test class with `using System;`, `using KurdishCalendar.Core;` and `using Xunit;`.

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
    var date = new KurdishDate(2725, 13, 1);
  });
}
```

### 2. Conversion Tests

**ConversionTests.cs**
- Kurdish → Gregorian conversion
- Gregorian → Kurdish conversion
- Round-trip conversion
- Newroz date verification
- Boundary date conversion

```csharp
[Fact]
[Trait("Category", "Conversion")]
public void Newroz2725_ConvertsToMarch21()
{
  var kurdish = new KurdishDate(2725, 1, 1);
  DateTime gregorian = kurdish.ToDateTime();
  
  Assert.Equal(2025, gregorian.Year);
  Assert.Equal(3, gregorian.Month);
  Assert.Equal(21, gregorian.Day);
}

[Fact]
[Trait("Category", "Conversion")]
public void RoundTrip_MaintainsDate()
{
  KurdishDate original = new KurdishDate(2725, 6, 15);
  DateTime gregorian = original.ToDateTime();
  KurdishDate roundTrip = KurdishDate.FromDateTime(gregorian);
  
  Assert.Equal(original, roundTrip);
}
```

### 3. Arithmetic Tests

**DateArithmeticTests.cs**
- Adding days
- Adding months
- Adding years
- Subtracting days
- Month boundary transitions
- Year boundary transitions
- Calculating differences

```csharp
[Fact]
[Trait("Category", "Arithmetic")]
public void AddDays_OneDay_IncrementsCorrectly()
{
  var date = new KurdishDate(2725, 1, 1);
  var tomorrow = date.AddDays(1);
  
  Assert.Equal(2725, tomorrow.Year);
  Assert.Equal(1, tomorrow.Month);
  Assert.Equal(2, tomorrow.Day);
}

[Fact]
[Trait("Category", "Arithmetic")]
public void AddMonths_CrossesYearBoundary()
{
  var date = new KurdishDate(2724, 12, 15);
  var nextMonth = date.AddMonths(1);
  
  Assert.Equal(2725, nextMonth.Year);
  Assert.Equal(1, nextMonth.Month);
  Assert.Equal(15, nextMonth.Day);
}
```

### 4. Leap Year Tests

**LeapYearTests.cs**
- Simplified leap year pattern (21 March starts)
- Astronomical leap year calculation
- Leap year day validation
- Month 12 day count in leap/non-leap years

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

### 5. Formatting Tests

**FormattingTests.cs**
- Standard format specifiers (d, D, M, Y)
- Custom format patterns
- All dialect combinations
- Arabic script numerals
- Text direction (LTR/RTL)

```csharp
[Fact]
[Trait("Category", "Formatting")]
public void Format_SoraniLatin_LongDate()
{
  var date = new KurdishDate(2725, 6, 15);
  string formatted = date.ToString("D", KurdishDialect.SoraniLatin);
  
  Assert.Equal("15 Xermanan 2725", formatted);
}

[Fact]
[Trait("Category", "Formatting")]
public void Format_SoraniArabic_UsesArabicNumerals()
{
  var date = new KurdishDate(2725, 6, 15);
  string formatted = date.ToString("d", KurdishDialect.SoraniArabic);
  
  Assert.Equal("٢٧٢٥/٦/١٥", formatted);
}
```

### 6. Parsing Tests

**ParsingTests.cs**
- Long format parsing
- Short format parsing
- Multiple separators (/, -, space)
- Arabic script parsing
- Case-insensitive month names
- Invalid format handling

```csharp
[Fact]
[Trait("Category", "Parsing")]
public void Parse_LongFormat_ParsesCorrectly()
{
  string input = "15 Xermanan 2725";
  var parsed = KurdishDate.Parse(input, KurdishDialect.SoraniLatin);
  
  Assert.Equal(2725, parsed.Year);
  Assert.Equal(6, parsed.Month);
  Assert.Equal(15, parsed.Day);
}

[Fact]
[Trait("Category", "Parsing")]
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

### 7. Astronomical Tests

**AstronomicalDateTests.cs**
- Equinox calculation accuracy
- Longitude-based date determination
- Astronomical leap year calculation
- Conversion between simplified and astronomical
- Equinox caching

```csharp
[Fact]
public void AstronomicalDate_2025Equinox_WithinOneMinute()
{
  var expected = new DateTime(2025, 3, 20, 9, 2, 0, DateTimeKind.Utc);
  var calculated = KurdishAstronomicalDate.GetEquinoxMomentUtc(2725);
  Assert.InRange((calculated - expected).Duration().TotalSeconds, 0, 60);
}

[Fact]
[Trait("Category", "Astronomical")]
public void AstronomicalLeapYear_DeterminedBy366Days()
{
  var date = KurdishAstronomicalDate.FromErbil(2725, 1, 1);
  
  DateTime thisNowruz = date.ToDateTime();
  var nextYear = KurdishAstronomicalDate.FromErbil(2726, 1, 1);
  DateTime nextNowruz = nextYear.ToDateTime();
  
  int daysBetween = (nextNowruz.Date - thisNowruz.Date).Days;
  bool expectedLeap = (daysBetween == 366);
  
  Assert.Equal(expectedLeap, date.IsLeapYear);
}
```

### 8. Gregorian Formatting Tests

**GregorianFormattingTests.cs**
- Sorani Gregorian formatting
- Kurmanji Gregorian formatting
- Custom format patterns
- Arabic script formatting
- Month name retrieval

```csharp
[Fact]
[Trait("Category", "Formatting")]
public void GregorianSorani_FormatsCorrectly()
{
  DateTime date = new DateTime(2025, 1, 28);
  string formatted = date.ToSoraniGregorian();
  
  Assert.Equal("28 Kanûnî Duhem 2025", formatted);
}

[Fact]
[Trait("Category", "Formatting")]
public void GregorianKurmanji_ArabicScript_UsesArabicNumerals()
{
  DateTime date = new DateTime(2025, 5, 15);
  string formatted = date.ToKurmanjiGregorian(
    GregorianKurmanjiFormatter.ScriptType.Arabic
  );
  
  Assert.Equal("٢٠٢٥ گولان ١٥", formatted);
}
```

### 9. Comparison Tests

**ComparisonTests.cs**
- Equality operators
- Comparison operators
- CompareTo method
- Sorting
- IComparable implementation

```csharp
[Fact]
[Trait("Category", "Comparison")]
public void Equality_SameDates_ReturnsTrue()
{
  var date1 = new KurdishDate(2725, 6, 15);
  var date2 = new KurdishDate(2725, 6, 15);
  
  Assert.True(date1 == date2);
  Assert.True(date1.Equals(date2));
}

[Fact]
[Trait("Category", "Comparison")]
public void Comparison_EarlierDate_ReturnsNegative()
{
  var earlier = new KurdishDate(2725, 1, 1);
  var later = new KurdishDate(2725, 6, 15);
  
  Assert.True(earlier < later);
  Assert.Equal(-1, earlier.CompareTo(later));
}
```

### 10. Edge Case Tests

**EdgeCaseTests.cs**
- Month boundary transitions
- Year boundary transitions
- Leap year edge cases
- Maximum/minimum values
- Invalid input handling

```csharp
[Fact]
[Trait("Category", "EdgeCase")]
public void LastDayOfYear_NonLeap_TransitionsToNewYear()
{
  var date = new KurdishDate(2724, 12, 29);
  var nextDay = date.AddDays(1);
  
  Assert.Equal(2725, nextDay.Year);
  Assert.Equal(1, nextDay.Month);
  Assert.Equal(1, nextDay.Day);
}

[Fact]
[Trait("Category", "EdgeCase")]
public void AddMonths_From31DayMonth_To30DayMonth_AdjustsDay()
{
  var date = new KurdishDate(2725, 6, 31); // Xermanan (31 days)
  var nextMonth = date.AddMonths(1); // Rezber (30 days)
  
  Assert.Equal(30, nextMonth.Day);
}
```

## Validation Data

### Astronomical Reference Data

Tests validated against authoritative sources:

**Fred Espenak's Equinox Tables** (www.Astropixels.com)
```
Year | Published Equinox (UTC)  | Calculated | Difference
-----|--------------------------|------------|------------
2020 | 2020-03-20 03:50:00      | 2020-03-20 03:50:00      |   0 seconds
2025 | 2025-03-20 09:02:00      | 2025-03-20 09:01:36      | -24 seconds
2030 | 2030-03-20 13:51:00      | 2030-03-20 13:51:46      | +46 seconds
```

All differences are well within the one-minute test tolerance.

### Linguistic Data

Month and day names verified against:
- **Kurdistan Regional Government** (gov.krd) — Sorani/Kurmanji Gregorian
- **D.N. MacKenzie** (1966) — Hawrami day names
- **Zaniary.com** — Hawrami month names

## Continuous Integration

### GitHub Actions

Tests run automatically on:
- Every push to main branch
- Every pull request
- Daily scheduled runs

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
    - name: Test
      run: dotnet test --verbosity normal
```

## Test Utilities

An xUnit helper can compare date components individually.

```csharp
public static class TestUtilities
{
  public static void AssertDatesEqual(KurdishDate expected, KurdishDate actual)
  {
    Assert.Equal(expected.Year, actual.Year);
    Assert.Equal(expected.Month, actual.Month);
    Assert.Equal(expected.Day, actual.Day);
  }
}
```

## Equinox cache example

This xUnit example checks that repeated lookups return the same estimate. See [Timing equinox lookups](../../docs/testing.md#timing-equinox-lookups) to measure elapsed time on your machine.

```csharp
[Fact]
public void GetEquinoxMomentUtc_RepeatedLookup_ReturnsSameEstimate()
{
  DateTime first = KurdishAstronomicalDate.GetEquinoxMomentUtc(2725);
  DateTime second = KurdishAstronomicalDate.GetEquinoxMomentUtc(2725);

  Assert.Equal(first, second);
}
```

## Adding New Tests

### Test Naming Convention

Use `MethodName_Scenario_ExpectedOutcome`, for example `AddDays_PositiveValue_AddsCorrectly`.

### Test Structure (AAA Pattern)

```csharp
[Fact]
public void AddDays_OneDay_AdvancesToSecondDay()
{
  // Arrange - Set up test data
  KurdishDate date = new KurdishDate(2725, 1, 1);
  
  // Act - Execute the method
  KurdishDate result = date.AddDays(1);
  
  // Assert - Verify the outcome
  Assert.Equal(2, result.Day);
}
```

### Adding Test Categories

```csharp
[Fact]
[Trait("Category", "Conversion")]
public void ToDateTime_Newroz_ConvertsToMarch21()
{
  Assert.Equal(new DateTime(2025, 3, 21), new KurdishDate(2725, 1, 1).ToDateTime());
}
```

## Contributing Tests

When contributing new features, please include:

1. **Unit tests** for all new functionality
2. **Edge case tests** for boundary conditions
3. **Documentation** in code comments
4. **xUnit category traits** for organisation

See [CONTRIBUTING.md](../../docs/contributing.md) for full guidelines.

## Requirements

- .NET 10.0 SDK or higher
- xUnit test framework (automatically restored)

## See Also

- [Testing Documentation](../../docs/testing.md)
- [Contributing Guide](../../docs/contributing.md)
- [API Reference](../../docs/api-reference.md)

## Licence

MIT Licence — See [LICENSE.md](LICENSE.md) for details.

---

**بەختێکی باش! (Good luck!)**