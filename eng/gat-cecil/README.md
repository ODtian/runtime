# Cecil support for associated type signatures

ILLink uses a locally built Cecil package that supports the runtime's `TypeRule` table and the `SELF` and `PROJ` signature elements. The patch and pinned source revision are kept here so a clean checkout can reproduce the linker dependency.

From the runtime repository root, build the package and linker with these commands.

```powershell
./eng/gat-cecil/build.ps1
dotnet build src/tools/illink/src/linker/Mono.Linker.csproj -c Release
```

The script writes the package to `artifacts/packages/gat-feed`. An existing checkout of the pinned Cecil revision can be supplied through `-CecilSource`.
