# Route Turn Collator

Convert compass bearings into an ordered report of left turns, right turns and reversals.

![Sample run from Route Turn Collator](docs/demo.webp)

## Run

Install .NET 8 SDK and runtime. Run these commands from the repository root.

```sh
dotnet build --nologo
dotnet bin/Debug/net8.0/App.dll sample.json
```

Replace `sample.json` with a JSON file following the same structure. The app prints a JSON report to standard output.

Supply two or more bearings in degrees, clockwise from north. The shortest signed turn is reported between each pair. Positive angles turn right, while a 180-degree tie is a reversal.

## Verify

Run `python check.py` with Python 3.11 or newer after the build step when applicable. The check verifies the bundled scenario and confirms that an invalid input returns an error.
