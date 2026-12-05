---
applyTo: "src/**/*.cs"
---
# zoo-dotnet-app specifics (repo-owned)

- `Feeding` rules are pure functions; flag any I/O or logging added to that class.
- Food quantities are kilograms as `double`; flag mixed units.
