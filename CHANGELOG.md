# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.1.0] - 2026-12-18

### Fixed

- Simplified years now include a leap day exactly when 29 February falls between consecutive 21 March starts. The final day of the year survives conversion in both directions.
- Astronomical parsing validates leap days at the selected longitude. Gregorian input preserves the original day. Invalid dates make `TryParse` return `false`.
- Concurrent calculations and cache clearing now use a thread-safe equinox cache.
- Astronomical equality uses exact longitude. Both date types hash by Gregorian day for use in collections of `IKurdishDate`.
- Gregorian dialects use Gregorian dates, including numeric input, and share weekday names with the corresponding Kurdish dialect. Custom formatters preserve month names and quoted text.
- The standalone Sorani and Kurmanji `FormatShort` and `FormatLong` methods pad years to four digits in both scripts. This prevents years 0001–0031 from being mistaken for the day when text direction is overridden.
- Repeated quotes and escapes in custom formats now take linear time without allocating temporary strings for each remaining run.
- Sorani Arabic `MMM` output matches the standalone short formatter. Parsing recognises both sets of abbreviations. The Sorani and Kurmanji formatters reject unsupported scripts.
- Simplified month arithmetic preserves dates beyond the Gregorian conversion range, including zero shifts and transitions across year 10699.
- Arabic-Indic custom formats honour zero-padding. Month arithmetic handles large offsets in constant time and rejects out-of-range results.
- The equinox calculation uses the correct polynomial epoch, proleptic Gregorian dates and a terrestrial time correction before applying longitude.

### Compatibility

- A single `AddMonths` call accepts offsets from −120,000 to 120,000 inclusive. Simplified results may use any positive `int` year.
- Recheck stored simplified leap days. For example, 30/12/2727 is valid and 30/12/2728 is invalid. Gregorian dialect output now displays the Gregorian year, month and day.
- Astronomical dates support Kurdish years 701–3700. Unsupported years throw `ArgumentOutOfRangeException`. Near midnight the corrected equinox time can change the local Newroz date.
- Astronomical values with slightly different longitudes now compare unequal. Use `IEquatable<IKurdishDate>` to compare Gregorian days.

### Tests

- The 499-test suite covers the original 13 findings and the five follow-up checks, including calendar boundaries, parallel cache access and hash-based collections. Tightened the 2000–2030 equinox tolerance to one minute.

## [1.0.0] - 2025-12-31

### Added
- Initial release
- `KurdishDate` type for standard calendar calculations
- `KurdishAstronomicalDate` type for astronomical precision
- Support for Sorani, Kurmanji, and Hawrami dialects
- Latin and Arabic script support
- Date arithmetic (AddDays, AddMonths, AddYears)
- Date parsing from multiple formats
- Customisable date formatting
- Gregorian date formatting with Kurdish month names (Sorani and Kurmanji)
- Astronomical equinox calculation using Jean Meeus algorithms
- Comprehensive test suite (150+ tests)
- Validation against Fred Espenak's ephemeris data (2000-2030)

### Validated
- Astronomical calculations accurate to ±1 minute for years 1800-2200
- Gregorian month names (Sorani and Kurmanji) verified against Kurdistan Regional Government publications
- Hawrami day names from D.N. MacKenzie (1966), month names from Zaniary.com
- Round-trip conversions (Kurdish ↔ Gregorian) tested

### Known Limitations
- Standard dates use fixed 21 March for Nowruz (actual equinox varies 19-22 March)
- Historical dates before 1800 CE calculated but not validated
- All month/day names sourced from documented references (KRG, MacKenzie, Zaniary.com) but regional variations may exist
- No time-of-day support (astronomical calculator provides equinox moment for date determination only)

