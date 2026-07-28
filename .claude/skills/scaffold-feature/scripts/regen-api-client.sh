#!/usr/bin/env bash
# Regenerate the typed API client from the backend OpenAPI spec.
#
# The frontend consumes a client GENERATED from the backend contract, so this
# must run after every backend endpoint/DTO change and before touching the UI.
#
# This is a template. Adjust the marked variables to match the repo's real
# generator and paths, then remove this notice.
set -euo pipefail

# --- Configure these for the repo -------------------------------------------
FRONTEND_ROOT="${FRONTEND_ROOT:-./frontend}"       # PLACEHOLDER: Vite/React app root
BACKEND_ROOT="${BACKEND_ROOT:-./backend}"          # PLACEHOLDER: ASP.NET Core API root
SPEC_PATH="${SPEC_PATH:-$FRONTEND_ROOT/openapi.json}"  # where the generator reads the spec
# Preferred: a package.json script that wraps the generator.
GEN_SCRIPT="${GEN_SCRIPT:-generate:api}"           # PLACEHOLDER: npm script name, or empty
# ---------------------------------------------------------------------------

echo "==> Regenerating OpenAPI spec into $SPEC_PATH"
# Option A (running API): curl the OpenAPI endpoint.
#   curl -sf http://localhost:5000/swagger/v1/swagger.json -o "$SPEC_PATH"
# Option B (offline export via NSwag/Swashbuckle CLI):
#   dotnet swagger tofile --output "$SPEC_PATH" "$BACKEND_ROOT/bin/Debug/net9.0/Api.dll" v1
echo "    TODO: wire up the real spec-export command (see options above)."

echo "==> Generating typed client in $FRONTEND_ROOT"
cd "$FRONTEND_ROOT"
if [[ -n "$GEN_SCRIPT" ]] && npm run | grep -q "  $GEN_SCRIPT"; then
  npm run "$GEN_SCRIPT"
else
  echo "    No '$GEN_SCRIPT' npm script found."
  echo "    TODO: run the generator directly, e.g.:"
  echo "      npx openapi-typescript \"$SPEC_PATH\" -o src/api/schema.d.ts"
  echo "    or the openapi-generator / NSwag command this repo uses."
  exit 1
fi

echo "==> Done. Do NOT hand-edit generated files; re-run this script instead."
