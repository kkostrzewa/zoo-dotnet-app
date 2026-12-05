# zoo-dotnet-app

Part of the demo for **[Feeding the Zoo: Keeping AI Instructions and Shared Standards Fresh Across GitHub Repos](https://dot-star.blogspot.com/)** on dot-star.
<!-- TODO: point the link at the post itself once it's published -->

A tiny .NET app that works out how much the zoo animals eat. The code doesn't
matter. What matters is how the repo consumes the shared Zoo standards and
overrides them locally:

- `build/zoo.globalconfig` (managed, `global_level` 0) is outranked by this repo's
  `.globalconfig` (level 100 by default), which turns off CA1062.
- `Directory.Build.props` imports the managed `build/zoo.props` first, so any
  property set after the import wins.
- `.editorconfig` keeps this repo's settings below the END marker.
- `.github/instructions/zoo-dotnet-app.instructions.md` adds repo-specific
  Copilot review guidance.

```bash
dotnet run --project src/Zoo.Feeder
dotnet test
```

## Standards

This repo receives shared standards from [zoo-standards](https://github.com/kkostrzewa/zoo-standards). A scheduled
workflow (`.github/workflows/zoo-sync.yml`) opens a PR when they change.

| You may edit | Managed (don't edit; override instead) |
| --- | --- |
| `.editorconfig` **below** the END marker | `.editorconfig` above the END marker |
| `.globalconfig`, `Directory.Build.props` | `build/zoo.globalconfig`, `build/zoo.props` |
| `.github/instructions/<repo>.instructions.md` | `.github/instructions/zoo-*.instructions.md` |

To opt out of a managed file entirely, list it under `exclude:` in `.standards/zoo.yml`.
