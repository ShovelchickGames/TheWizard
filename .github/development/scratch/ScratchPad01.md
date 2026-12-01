# Scratch Pad 01

The Wizard is game 2 in a series building toward a complex card/RPG; it builds on The Knight. Work only in the local Wizard repo on Raider. D:\Repositories\SG\TheKnight is read-only reference; never edit it. Stay out of .github/. Follow AGENT.md "Series conventions": data-driven (everything in src/AppData as PascalCase JSON; C# is only the engine), keep docs/making-of up to date, single self-contained exe on publish. When reviewing my content, only flag things that break. Always spell it "Sir Roderick".


```
cls && echo "CLEANING..." && dotnet clean && cls && echo "BUILDING..." && dotnet build && cls && echo "TESTING..." && dotnet test && cls && echo "PUBLISHING..." && dotnet publish TheWizard.csproj -c Release -r win-x64 --self-contained
```