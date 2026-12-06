#!/usr/bin/env bash
# Usage: tools/set_version.sh v0.72     (or 0.72)
# Writes the version into project.godot (what the in-game update check compares with) and, when export_presets.cfg exists,
# into the Android preset (version/name and version/code). Run it in the build workflow before exporting.
set -euo pipefail
TAG="${1:?usage: set_version.sh <tag, e.g. v0.72>}"
VER="${TAG#v}"; VER="${VER#V}"
[[ "$VER" =~ ^[0-9]+(\.[0-9]+){0,2}$ ]] || { echo "not a version: $TAG" >&2; exit 1; }
IFS=. read -r MA MI PA _ <<< "$VER.0.0"
CODE=$(( 10#${MA:-0} * 10000 + 10#${MI:-0} * 100 + 10#${PA:-0} ))
cd "$(dirname "$0")/.."
sed -i -E "s|^config/version=.*|config/version=\"$VER\"|" project.godot
if [ -f export_presets.cfg ]; then
  sed -i -E "s|^version/name=.*|version/name=\"$VER\"|; s|^version/code=.*|version/code=$CODE|" export_presets.cfg
fi
echo "version set to $VER (code $CODE)"
