# StringFormatter.App

Formats string arrays to comma-separated lists with quotes.

## Prerequisites

- [.NET SDK 8.0+](https://dotnet.microsoft.com/download)

## Run Demo

```bash
cd StringFormatter.App
dotnet run
```

## Output 

```
AFL Teams:
'Collingwood', 'Carlton', 'Essendon', 'Geelong', 'St Kilda', 'Richmond'
```

## Changes Made

- Fixed typo in method name (`ToCommaSepatatedList` -> `ToCommaSeparatedList`)
- Added null/empty input handling
- Extracted build logic into a private helper method for single responsibility
- Removed redundant `if (items.Length > 1)` check
- Replaced `string.Format` with C# string interpolation `($"...")`
- Renamed `qry` to `stringBuilder` for clarity