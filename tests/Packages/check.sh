#!/usr/bin/env bash
# Packs Umpire into artifacts/feed, then checks a small app that uses only these packages.
# Usage: tests/Packages/check.sh [version]
set -euo pipefail

# Git Bash gives a Windows path with -W. The dotnet command cannot read the /c/ form in a file.
root=$(cd "$(dirname "$0")/../.." && { pwd -W 2>/dev/null || pwd; })
version=${1:-0.0.0-check}
feed="$root/artifacts/feed"
app=$(mktemp -d)
trap 'rm -rf "$app"' EXIT

rm -rf "$feed"
dotnet pack "$root/src/ABox.Umpire.csproj" -c Release -o "$feed" -p:Version="$version"

# The pack of Umpire also writes and builds the app of the umpire command (ABox.AppHost.Wrapper).
# These properties make the tool package of that app.
dotnet pack "$root/artifacts/obj/ABox.Umpire/host/ABox.Umpire.Host.csproj" -c Release -o "$feed" -p:Version="$version" \
  -p:IsPackable=true -p:PackAsTool=true -p:ToolCommandName=umpire \
  -p:Authors=ABox-labs -p:PackageLicenseExpression=MIT -p:RepositoryUrl=https://github.com/ABox-labs/umpire \
  -p:Description="The umpire command: checks the architecture of a .NET app."

# The app runs outside the repository, so no build file of the repository applies to it.
# It has its own package folder, so a package from an earlier run is never used.
cp -r "$root"/tests/fixtures/denies/{Definition,Feature,Storage,.umpireconfig} "$app"
cp "$root/tests/Packages/Packages.csproj" "$app/Denies.csproj"
cd "$app"
cat > nuget.config <<XML
<configuration>
  <packageSources>
    <clear />
    <add key="umpire" value="$feed" />
    <add key="nuget" value="https://api.nuget.org/v3/index.json" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="umpire"><package pattern="ABox.Umpire*" /></packageSource>
    <packageSource key="nuget"><package pattern="*" /></packageSource>
  </packageSourceMapping>
</configuration>
XML
export NUGET_PACKAGES="$app/packages"
export UmpireVersion="$version"
dotnet tool install ABox.Umpire.Host --version "$version" --tool-path tools

# The app breaks its architecture, so the tool must report each finding of the test app.
expected=$(grep -c '^error Denies - ' "$root/tests/fixtures/denies/findings.txt")
code=0
output=$(tools/umpire validate) || code=$?
echo "$output"
actual=$(grep -c '"error Denies - ' <<< "$output") || true
[ "$actual" = "$expected" ] || { echo "Expected $expected findings, but the tool reported $actual." >&2; exit 1; }
[ "$code" = 1 ] || { echo "Expected exit code 1 for the findings, but the tool gave $code." >&2; exit 1; }

# A bad setting has its own exit code, so a script can tell it from a finding.
mkdir settings
printf '[*]\numpire.unknown = true\n' > settings/.umpireconfig
code=0
tools/umpire validate --folder settings || code=$?
[ "$code" = 2 ] || { echo "Expected exit code 2 for the bad setting, but the tool gave $code." >&2; exit 1; }

# The package has the generator, so an app gets steps and chains for its own selectors, evaluators and traits.
mkdir parts
cp -r "$root"/tests/fixtures/appdata/{Definition,Features,Kernel,.umpireconfig} parts
sed 's/<Nullable>/<NoWarn>$(NoWarn);RS2008<\/NoWarn><Nullable>/' "$root/tests/Packages/Packages.csproj" > parts/AppData.csproj
code=0
output=$(tools/umpire validate --folder parts) || code=$?
actual=$(grep -c '"error ' <<< "$output") || true
expected=$(grep -c '^error ' "$root/tests/fixtures/appdata/findings.txt")
[ "$code" = 1 ] && [ "$actual" = "$expected" ] || { echo "$output"; echo "Expected $expected findings for the own rule parts, but the tool reported $actual." >&2; exit 1; }

# The build file of Umpire stays inside the library, so the output of the app does not contain it.
leaked=$(find bin -name CompilerArguments.proj)
[ -z "$leaked" ] || { echo "The package put a build file in the output of the app: $leaked" >&2; exit 1; }
echo "The packages work."
