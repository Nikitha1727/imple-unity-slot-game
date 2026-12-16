#!/bin/zsh
# Open this checkout with the installed Unity Editor.
project_root="$(cd "$(dirname "$0")/.." && pwd)"
unity_editor="/Applications/Unity/Hub/Editor/6000.0.62f1/Unity.app/Contents/MacOS/Unity"
if [[ ! -x "$unity_editor" ]]; then
  echo "Install Unity 6000.0.62f1 in Unity Hub, then add this project from disk."
  read "reply?Press Return to close."
  exit 1
fi
exec "$unity_editor" -projectPath "$project_root"
