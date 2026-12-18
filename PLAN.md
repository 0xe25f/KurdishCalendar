# KurdishCalendar 1.1.0 implementation plan

Work in severity order with the existing .NET 10 SDK and cached packages. Keep public method signatures and use two spaces per indentation level. Run the focused tests after each stage. Investigate failures before proceeding and change existing expectations only where they encode a corrected behaviour.

## 1. HIGH – calendar integrity and concurrency

- **R01** Synchronise equinox reads, inserts and both cache invalidation paths. Compare parallel results with a serial baseline during repeated clears.
- **B01** Keep 21 March as the simplified year boundary. Check both sides of every boundary over 400 years, including 2028 and century exceptions.
- **B02, B03** Separate input recognition from calendar validation. Exercise valid and invalid astronomical leap days and preserve Gregorian dates at different longitudes.

## 2. MEDIUM – equality, formatting and astronomical range

- **B04, B05** Define exact astronomical value equality and use a common date hash for interface equality. Verify set lookups in both directions.
- **B06, B07, B08** Reuse weekday translations, process each format token once and use Gregorian components consistently. Exercise both scripts, both calendars, all twelve months and named and numeric round trips.
- **B09** Check both equinox polynomial epochs, the Gregorian calendar conversion and the upper limit. Test years on either side of each transition.

## 3. LOW – precision and arithmetic

- **B10** Test zero-padded Arabic-Indic day, month and year tokens.
- **B11** Replace iterative month shifts with checked range validation and constant-time arithmetic. Cover extreme offsets, reverse shifts and month-end clamping.
- **B12** Convert ephemeris time to universal time. Compare with independent published equinox times, including a local midnight boundary.

## 4. Release checks

Update examples, API guidance, compatibility notes, changelog and package version. Build the solution in Release, run all tests, check the package metadata and inspect the diff. Leave the changes uncommitted and unpublished.

## Verification record

| Stage | Release tests passed | Regression tests |
|---|---:|---|
| Baseline | 435 | Existing suite |
| HIGH | 442 | CalendarIntegrityTests, SolarHijriCalculatorTests, KurdishDateTests |
| MEDIUM | 463 | DateEqualityTests, GregorianRoundTripTests, EquinoxBoundaryTests |
| LOW | 477 | MonthAndNumberTests, EquinoxBoundaryTests, AstronomicalEquinoxCalculatorTests |

The full suite checks every simplified day across 400 years and both ends of each supported astronomical year at six longitudes. These are consistency checks. Independent timing checks use the published equinox data for 2000–2030.

## Follow-up review for 1.1.0

1. **B08** Preserve the width of Gregorian year fields before choosing the date order. Exercise years 1–31 in both scripts, both orders and both calendar types, including named months. Use script direction only when no year field can be identified.
2. **B13** Scan runs only for date tokens. Consume quotes and escapes directly, appending literal slices without intermediate strings. Test output and managed allocations for long sequences.
3. **B14 and B15** Preserve the standalone Sorani formatter’s short names and recognise both sets of abbreviations when parsing. Check all twelve months, including December, and require both formatters to reject unknown scripts.
4. **B16** Separate the size of a single month shift from the range of the resulting year. Keep positive Int32 years for simplified dates and the astronomical bounds for astronomical dates. Test zero, crossings of year 10699, clamping and overflow.
5. Reproduce the failures before applying fixes. Run the focused regressions, Release build and full suite afterwards. Verify the package and update the guides and changelog.

The implementation follows the [custom date format rules](https://learn.microsoft.com/en-us/dotnet/standard/base-types/custom-date-and-time-format-strings) for padded years and uses the [DateTime.AddMonths offset limit](https://learn.microsoft.com/en-us/dotnet/api/system.datetime.addmonths?view=net-10.0). The allocation checks use [per-thread managed allocation counts](https://learn.microsoft.com/en-us/dotnet/api/system.gc.getallocatedbytesforcurrentthread?view=net-10.0).

### Follow-up verification

Before the fixes, 16 of the 25 focused cases failed. All 25 passed afterwards. The Release suite passed all 495 cases, including 18 new cases. The standalone Sorani formatter allocated 104 bytes for 4,096 consecutive single quotes in the local .NET 10 check, down from 8,446,592 bytes. The regression test uses a generous allocation bound to accommodate runtime differences.

### B08 standalone formatter verification

All four overridden-direction cases failed before year padding and passed afterwards. Each case checks short and long formats for years 1–31 through both calendars. The final Release build had no warnings or errors and all 499 tests passed.
