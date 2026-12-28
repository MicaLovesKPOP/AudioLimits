# Dark appearance (development build)

The [1.0.0 downloads](../README.md#download) do not include these controls. In a development build, open **Settings → Appearance**.

## Preview a different background

With dark mode already active and high contrast off, note the current **Dark appearance** choice. Select **True black** to see a black window background, then **Standard** to see Mica. Restore your original choice when finished. **Follow shared preference** uses the default for this Windows account. The other two choices override it in Audio Limits alone.

High contrast takes priority. The main window watches for shared changes and refreshes on activation and theme changes. The tray menu keeps its native styling. Changing the local choice leaves Windows light or dark mode, audio limits and other apps alone.

## Shared preference

**Prefer true black in compatible apps** is a separate switch for the whole Windows account. In this pilot, both turning it on and turning it off write a value. Turning it off writes zero and does not restore a previously missing value.

Leave this switch unchanged on your everyday account while testing this revision. The [earlier pilot writer](https://github.com/MicaLovesKPOP/AudioLimits/blob/cfe8cb169e061fa04b303191df6d351add7b87d5/src/AudioLimits.App/Services/DarkAppearance.cs) can overwrite a preference saved by a newer version of the shared format. This candidate adds a guard for unsupported versions. Its error display and recovery still need an interactive check. If the setting cannot be saved, keep the existing shared data and use a local choice.

[Shared setting compatibility](rulebook.md#shared-setting-compatibility) · [Draft specification](https://github.com/MicaLovesKPOP/open-appearance-preferences/blob/6bb2a21363de252e4fde5f78bd22eb6a01bea570/SPEC.md) · [Integration checks](https://github.com/MicaLovesKPOP/open-appearance-preferences/blob/6bb2a21363de252e4fde5f78bd22eb6a01bea570/ADOPTION.md#verify)
