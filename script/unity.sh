#!/bin/bash
# Run one editor method headlessly:  script/unity.sh Setup.Run [extra args]      WS=dir uses another copy of the project
set -uo pipefail; ROOT="$(cd "$(dirname "$0")/.." && pwd)"; P="${WS:-$ROOT/game}"; M="$1"; shift
VER=$(awk '/m_EditorVersion:/{print $2}' "$ROOT/game/ProjectSettings/ProjectVersion.txt"); LOG="$ROOT/.work/unity-$(basename "$P")-$M.log"; mkdir -p "$ROOT/.work"
SAM_ROOT="$ROOT" "${UNITY:-/Applications/Unity/Hub/Editor/$VER/Unity.app/Contents/MacOS/Unity}" -batchmode -quit -projectPath "$P" -executeMethod "$M" "$@" -logFile "$LOG"; RC=$?
grep -E "error CS|^SAM |Shader error|^[A-Za-z.]*Exception|compiler errors|LogError" "$LOG" | sort -u | head -${LINES_MAX:-40}; echo "exit=$RC $LOG"; exit $RC
