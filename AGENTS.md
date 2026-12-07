# Semi.Avalonia agent guide

Semi.Avalonia is an Avalonia **theme** library: it themes the controls Avalonia already ships (Button, TextBox, Calendar, …) in the style of Semi Design. It adds no controls of its own — new controls belong to [Ursa](https://github.com/irihitech/Ursa.Avalonia). Keep that boundary in mind: every change here is about resources, selectors and templates for existing controls.

## Layout

- `src/Semi.Avalonia`: the main theme.
  - Global resource keys are string literals (`x:Key="SemiColorPrimary"`, referenced via `DynamicResource`/`StaticResource`). Each has a constant in a key class — `Tokens/VariableKeys.cs`, `Tokens/PaletteKeys.cs`, `Tokens/HighContrast/HighContrastKeys.cs`, all in namespace `Semi.Avalonia.Tokens` — used as `{x:Static semi:PaletteKeys.ColorPrimary}` so a mistyped key fails at build time. Icon geometry keys have the same in `Icons/IconKeys.cs` (namespace `Semi.Avalonia.Icons`, member = key without `SemiIcon`), used as `{StaticResource {x:Static semi:IconKeys.Close}}`; `Icons/_index.axaml` is the `Semi.Avalonia.Icons.IconDictionary` class.
  - `Tokens/Variables.axaml`: sizing, spacing, radius, font and motion tokens (values with zh comments).
  - `Tokens/Palette/{Light,Dark}.axaml`: colors — raw scales, per-hue brushes, semantic `SemiColor*` brushes, gradients and `BoxShadows`. `Tokens/HighContrast/*.axaml`: the Aquatic/Desert/Dusk/NightSky preset palettes; their keys have their own constants in `Tokens/HighContrast/HighContrastKeys.cs`.
  - `Controls/<Name>.axaml`: the actual ControlThemes and class selectors for a control (style classes = `^.Class` selectors; theme variants = keyed ControlThemes).
  - `Themes/{Light,Dark}/<Name>.axaml`: per-control resource keys (Light and Dark define the same set). `Themes/HighContrast/` overrides a subset — only primary and neutral entries; hue variants and shadows fall back to the default variant.
  - `Themes/Shared/`: theme-independent entries, each key defined once. `Locale/`: built-in control text per culture (`SemiTheme.Locale`).
- `src/Semi.Avalonia.{DataGrid,TreeDataGrid,ColorPicker}`: satellite themes, each needs the main package. DataGrid and ColorPicker mirror the `Themes/{Shared,Light,Dark,HighContrast}` layout.
- `demo/Semi.Avalonia.Demo/Pages/<Name>Demo.axaml`: the live example of a themed control; the docs for AI assistants embed this source.
- `tools/Semi.Avalonia.Llms`: generates the site's files for AI assistants (below) and doubles as the consistency gate for the theme sources.

## Non-negotiable rules

- **New global keys** are defined as string literals in `Variables.axaml` (sizing, spacing, …) or in both palette files (colors). `Light` and `Dark` must define the same key set.
- **No new hard-coded colors** in theme files; reference `Semi*` tokens (or compose from them), and never an L1 key by string — icons included (`{StaticResource {x:Static semi:IconKeys.Close}}`, not `{StaticResource SemiIconClose}`). New style classes or ControlTheme variants are public API: add the selector/theme in `Controls/<Name>.axaml`, the resources in all due `Themes/*` files, and a matching demo page.
- Class selectors are written `^.ClassName` inside the ControlTheme; pseudo-classes come from the control, never new ones invented.
- **Light == Dark** per-control key sets; `HighContrast` stays a subset (of Light). No key in both `Shared` and a variant. `Controls`/`Styles` never reference an L1 key; L2 aliases L1 only through `{x:Static semi:VariableKeys.*}` / `{x:Static semi:PaletteKeys.*}` / `{x:Static semi:HighContrastKeys.*}`. `tools/Semi.Avalonia.Llms` fails on any drift — treat its exit code as a test result.
- **Each key class mirrors the files that define its keys.** `VariableKeys` holds the keys of `Variables.axaml`, `PaletteKeys` the keys of the Light/Dark palettes, `HighContrastKeys` the keys the preset palettes define, `IconKeys` the keys of `Icons/*.axaml` — all of them and nothing else. A key the palettes and the presets both define (`SemiColorHighlight`) is a constant of both classes, and the high-contrast themes read it as `HighContrastKeys.ColorHighlight`. `tools/Semi.Avalonia.Llms` fails on any drift; it names the classes in `Library`, so a rename has to update that too.
- No reflection; keep AOT/trimming safe. C# control-flow bodies always use braces.
- The generated AI files (`llms.txt`, `*.md` pages, `skills/`) are written into the published web root by the deploy workflow — never hand-edit or commit them. One exception: `.claude/skills/semi-avalonia/` keeps a committed, regenerable copy of the skill for this repository's own development; treat it like a lock file (regenerate with the tool, never edit by hand).

## Files for AI assistants

`dotnet run --project tools/Semi.Avalonia.Llms -- <repo-root> <out-dir>` extracts everything from the sources and refuses to write when palettes or theme variants disagree; with the key classes present it additionally gates constant/definition parity per class and which class a key belongs to. The deploy workflow runs it into the demo's `wwwroot`, so https://irihitech.github.io/Semi.Avalonia/llms.txt indexes the theme for coding agents (rules, every control's classes/variants/override keys, token tables, the `semi-avalonia` agent skill).

## Verify

```bash
dotnet build src/Semi.Avalonia
dotnet run --project tools/Semi.Avalonia.Llms -- . %TEMP%/semi-llms-check   # must exit 0
```

`.claude/skills/semi-avalonia` is a committed snapshot of that run's `skills/semi-avalonia` output. When the theme sources change, regenerate, copy the five files over, and commit the diff — a non-empty diff against a fresh run means the copy is stale.

The same run also writes `ai/semi-avalonia.contract.json` (a versioned, deterministic JSON of every token and control fact) and `ai/provenance.json` (its SHA-256 plus the skill files' hashes). That pair is the machine-readable source of truth for marketplaces and MCP servers — never hand-edit it, and downstream consumers must sync it via the generator's output rather than copying facts by hand.
