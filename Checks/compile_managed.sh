#!/usr/bin/env bash
# Type-check the C# source against real installed Unity assemblies without claiming Play Mode, IL2CPP, or a package.
set -euo pipefail
root="$(cd "$(dirname "$0")/.." && pwd)"; cd "$root"
: "${UNITY_EDITOR_DIR:?Set UNITY_EDITOR_DIR to the Linux Unity Editor directory containing Data/}"
data="$UNITY_EDITOR_DIR/Data"; data="$(cd "$data" && pwd)"; mono="$data/MonoBleedingEdge/bin/mono"; compiler="$data/MonoBleedingEdge/lib/mono/4.5/csc.exe"; ui="$data/Managed/UnityEngine"; net="$data/MonoBleedingEdge/lib/mono/4.5/Facades/netstandard.dll"
out="$(mktemp -d)"; trap 'rm -rf -- "$out"' EXIT
flags=(/nologo /warn:4 /langversion:latest /target:library "/r:$net")
engineRefs=(); editorRefs=()
for f in "$ui"/UnityEngine.*Module.dll "$ui/UnityEngine.dll";do engineRefs+=("/r:$f");done
for f in "$ui"/UnityEditor.*Module.dll "$ui/UnityEditor.dll";do editorRefs+=("/r:$f");done
"$mono" "$compiler" "${flags[@]}" "${engineRefs[@]}" /define:UNITY_ANDROID "/out:$out/Player.dll" Assets/LastLight/*.cs
"$mono" "$compiler" "${flags[@]}" "${engineRefs[@]}" /define:UNITY_EDITOR,UNITY_ANDROID "/out:$out/RuntimeInEditor.dll" Assets/LastLight/*.cs
"$mono" "$compiler" "${flags[@]}" "${engineRefs[@]}" "${editorRefs[@]}" /define:UNITY_EDITOR,UNITY_ANDROID "/r:$out/RuntimeInEditor.dll" "/out:$out/BuildMenu.dll" Assets/LastLight/Editor/*.cs Assets/Editor/*.cs
"$mono" "$compiler" /nologo /define:LASTLIGHT_RULE_TESTS "/out:$out/Rules.exe" Assets/LastLight/{PassengerTrip,PassengerLane,PassengerRuleChecks,RideSchedule}.cs Checks/PassengerRules.cs
"$mono" "$out/Rules.exe"
printf '%s\n' "Player C# sources, Editor C# context, and build menu type-checked against actual Unity DLLs. No Unity scene was run, no player packaged."
