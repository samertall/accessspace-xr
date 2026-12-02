#!/usr/bin/env bash
# Some UBA Windows builders resolve user script paths against the Unity project subfolder.
set -euo pipefail
repo="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
exec bash "$repo/scripts/uba-prepare.sh" "$@"
