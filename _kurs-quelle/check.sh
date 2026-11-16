#!/bin/bash
# Baut crashkurs.html und kompiliert alle Codeblöcke mit check=...   Aufruf: ./check.sh
set -e
cd "$(dirname "$0")"
export PATH="$HOME/.dotnet:$PATH" DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
OUT="${TMPDIR:-/tmp}/crashkurs-check"
node build.mjs --check "$OUT"
fail=0
for p in "$OUT"/*/; do
  name=$(basename "$p")
  # Gerüste (g1..g9) haben absichtlich unbenutzte Felder -> dort nur Fehler zählen, sonst auch Warnungen
  case "$name" in g*) pat="error [A-Z]+[0-9]+";; *) pat="(error|warning) [A-Z]+[0-9]+";; esac
  if dotnet build "$p" -v q 2>&1 | grep -E "$pat" | sed "s#$OUT/##" | sort -u | grep . ; then echo "^^^ $name"; fail=1; else echo "ok  $name"; fi
done
exit $fail
