# Reviewing Audio Limits

[Home](../README.md) | [Engineering guidance](../AGENTS.md) | [Release history](../CHANGELOG.md)

## Which build are you testing?

The [1.0.0 release](https://github.com/MicaLovesKPOP/AudioLimits/releases/tag/v1.0.0) provides Setup and the x64 ZIP. The [appearance pilot](appearance.md) needs a development build. Record the version or commit, operating system and installation route before reporting a difference.

For example, the ZIP stores settings in the Windows user profile. Testing a second extracted copy on the same account may reuse the first copy's settings. Record the original configuration before changing it. Keep device identifiers and personal paths out of public reports.

## What counts as evidence?

Use the [source build instructions](../README.md#building-from-source) and the [1.0.0 verification notes](VERIFICATION.md). Report compilation, tests and hands-on observations separately. A successful prerequisite installation in a sandbox cannot establish playback-device behavior on a real PC.

## Shared setting compatibility

The [reader](../src/AudioLimits.App/Services/OpenAppearancePreferences.cs) and [writer](../src/AudioLimits.App/Services/DarkAppearance.cs) have different responsibilities. A readable preference does not establish that the app can safely change it. The [existing tests](../tests/AudioLimits.Core.Tests/OpenAppearanceTests.cs) at [the reviewed revision](https://github.com/MicaLovesKPOP/AudioLimits/tree/cfe8cb169e061fa04b303191df6d351add7b87d5) cover reading and palette selection. This candidate adds rejection checks for unsupported schemas. Keep the tests separate from the stable release record.

Test the writer with a disposable registry key supplied directly to the helper. Keep the real account preference untouched. Check these outcomes against the [draft Windows binding](https://github.com/MicaLovesKPOP/open-appearance-preferences/blob/6bb2a21363de252e4fde5f78bd22eb6a01bea570/SPEC.md#windows-desktop).

| Initial SchemaVersion | Expected result of a deliberate change |
| --- | --- |
| Missing | Read an existing preference without changing it. On write, set version 1 as a DWORD. |
| DWORD 1 | Write DWORD 1 for on or 0 for off. Preserve unrelated values. |
| Unknown version or wrong type | Reject both directions. Preserve the version, its type, every other value and any absence of a preference. |

Check that a rejected save refreshes the switch and shows an error. Verify a separate reader sees supported changes in isolation. Record startup, activation, high contrast and recovery checks separately. Keep the warning in the [user guide](appearance.md) until the reviewed build includes the guard and the checks pass.

MicaLovesKPOP controls release decisions and distribution terms. [Report an issue](https://github.com/MicaLovesKPOP/AudioLimits/issues) with a minimal reproduction, expected behavior and observed result. Mekalori assisted with documentation.

## Review a change to appearance

Compare the same device panel using the current theme and the proposed preference. Include a missing preference and an explicit user override. Check whether the active limiter state stays legible without extra setup. Record the build and trade-off with the continuation notes. Preserve the stable release boundary.

Use the General Project Rulebook v1.9 and Mica Labs Repository Design Standard 2.0 (Software profile) at `cc0187264760` for material changes. Explain the recommendation and its limits in the existing record. Keep operating details private.
