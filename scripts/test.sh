#!/usr/bin/env bash
# Runs the tests. Starts the Azurite storage emulator if it is not running, and stops it afterwards.
#
#   ./scripts/test.sh                           every test
#   ./scripts/test.sh tests/Vifaa.Blobs.Tests   one project
#   ./scripts/test.sh --filter Category=Unit    any "dotnet test" option
set -euo pipefail
cd "$(dirname "$0")/.."

AZURITE_VERSION=3.35.0   # keep the same as .github/workflows/ci-cd.yml

listening() { (exec 3<>"/dev/tcp/127.0.0.1/$1") 2>/dev/null; }

if ! listening 10000; then
    echo "Starting Azurite..."
    npx --yes "azurite@$AZURITE_VERSION" --silent --inMemoryPersistence --skipApiVersionCheck --disableTelemetry &
    azurite=$!
    trap 'kill "$azurite" 2>/dev/null || true' EXIT
    for port in 10000 10001 10002; do
        for _ in $(seq 120); do listening "$port" && break; sleep 1; done
        listening "$port" || { echo "Azurite did not start on port $port." >&2; exit 1; }
    done
fi

dotnet test "$@"
