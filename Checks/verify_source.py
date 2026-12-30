"""Offline source and route-model checks. This is not a Unity import/build."""
from pathlib import Path
import json
import re
import xml.etree.ElementTree as ET

if not __debug__:
    raise SystemExit("Source verification requires assertions. Run without -O or PYTHONOPTIMIZE.")

root = Path(__file__).resolve().parent.parent
def read(p): return (root / p).read_text(encoding="utf-8")
contract = json.loads(read("Checks/route-contract.json"))
manifest = json.loads(read("Packages/manifest.json"))
assert contract["comparisonDurationSeconds"] == 60
# Exact set of required built-in dependencies for Unity 6000.3.30f1.
# Unity 6.3 built-in list: https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/packages-all/pack-build
required_builtin = {
    "com.unity.modules.audio",
    "com.unity.modules.imgui",
    "com.unity.modules.particlesystem",
    "com.unity.modules.physics",
    "com.unity.modules.ui",
}
declared = set(manifest["dependencies"])
missing = sorted(required_builtin - declared)
unexpected = sorted(declared - required_builtin)
assert not missing, ("missing required prototype package IDs", missing)
assert not unexpected, ("unsupported prototype package IDs", unexpected)
assert all(v == "1.0.0" for v in manifest["dependencies"].values())
expected_editor = "6000.3.30f1"
project_version = read("ProjectSettings/ProjectVersion.txt")
editor_versions = re.findall(r"^m_EditorVersion: ([^\r\n]+)$", project_version, re.M)
assert editor_versions == [expected_editor], ("unexpected Unity Editor version", editor_versions, expected_editor)
scene = "Assets/LastLight/Scenes/LastLightPatnaPrototype.unity"
metadata = read(scene + ".meta")
guid = re.search(r"^guid: ([a-f0-9]{32})$", metadata, re.M).group(1)
build_settings = read("ProjectSettings/EditorBuildSettings.asset")
scene_entry = rf"^[ ]+- enabled: 1\n[ ]+path: {re.escape(scene)}\n[ ]+guid: {guid}$"
assert re.search(scene_entry, build_settings, re.M), ("missing enabled build scene", scene, guid)
assert scene in read("Assets/LastLight/Editor/PrototypeBuild.cs")
assert "SceneRoots:" in read(scene) and "{fileID: 1001}" in read(scene)
assert "activeInputHandler: 0" in read("ProjectSettings/ProjectSettings.asset")
assert "forceInternetPermission: 0" in read("ProjectSettings/ProjectSettings.asset")
assert "fileID: 46" in read("Assets/LastLight/Resources/LastLightStandardAnchor.mat")
assert ET.fromstring(read("Assets/LastLight/link.xml")).tag == "linker"

def delimiters(text):
    # Ignore ordinary C# comments, double-quoted strings and char literals.
    text = re.sub(r'/\*.*?\*/|//[^\n]*|"(?:\\.|[^"\\])*"|\'(?:\\.|[^\'\\])*\'', '', text, flags=re.S)
    opens = {"(":")","[":"]","{":"}"}
    stack = []
    for ch in text:
        if ch in opens: stack.append(opens[ch])
        if ch in opens.values():
            assert stack and stack.pop() == ch, ("unmatched", ch)
    assert not stack, stack
for p in (root / "Assets").rglob("*.cs"):
    text = p.read_text()
    delimiters(text)
    assert not re.search(r'UnityWebRequest|HttpClient|Application\.OpenURL|Debug\.Log\(.*playerName', text), p

source = read("Assets/LastLight/RideSchedule.cs")
runtime = read("Assets/LastLight/StationPrototype.cs") + read("Assets/LastLight/PassengerRide.cs") + read("Assets/LastLight/PassengerTrip.cs")
build = read("Assets/LastLight/Editor/PrototypeBuild.cs")
for token in ["RuntimeInitializeOnLoadMethod", "RideSchedule.CanBoard", "RideSchedule.CanBoardAuto", "duration"]:
    if token != "duration":
        assert token in runtime, token
for token in ["IL2CPP", "ARM64", "OpenGLES3", "AndroidApiLevel26", "BuildOptions.Development", "BuildResult.Succeeded"]:
    assert token in build, token
actual = {k: float(v) for k, v in re.findall(r"(\w+)\s*=\s*(\d+)f", source)}
train = contract["train"]
auto = contract["autoOptional"]
for k,v in {"Arrival":train["carArrivalAt"],"DoorOpen":train["doorOpenAt"],"DoorClose":train["doorCloseAt"],
            "Departure":train["departAt"],"Finish":contract["comparisonDurationSeconds"],
            "AutoArrival":auto["arrivalAt"],"AutoDeparture":auto["departAt"],"AutoDropoff":auto["dropoffAt"]}.items():
    assert actual[k] == v, (k, actual.get(k), v)

# The runtime predicates must agree with the shared boarding distances.
for method, route in [("CanBoard", train), ("CanBoardAuto", auto)]:
    predicate = re.search(rf"public static bool {method}\([^)]*\)\s*=>\s*([^;]+);", source)
    assert predicate, ("missing boarding predicate", method)
    radius = re.search(r"distance\s*<=\s*(\d+(?:\.\d+)?)f\b", predicate.group(1))
    assert radius, ("missing boarding radius", method)
    assert float(radius.group(1)) == route["radius"], (
        "boarding radius differs from route contract", method, radius.group(1), route["radius"]
    )

# Walking route can reach both vehicles without sprint in the stated windows.
from math import isclose
walk = contract["walkMps"]
spawnz = contract["spawn"][2]
assert (train["boardingMark"][2] - spawnz) / walk < train["doorOpenAt"]
assert (auto["boardingMark"][2] - spawnz) / walk < auto["arrivalAt"]
assert contract["wetCrossings"][0] < contract["wetCrossings"][1] < contract["thresholdZ"] < train["boardingMark"][2]
def ease(x):
    x = max(0, min(1, x))
    return x*x*(3-2*x)
def car(t):
    if t < actual["Arrival"]:
        return train["carStartX"] * (1-ease(t/actual["Arrival"]))
    if t < actual["Departure"]: return 0
    return train["carDestinationX"] * ease((t-actual["Departure"])/(actual["Finish"]-actual["Departure"]))
def doors(t):
    o, c = actual["DoorOpen"], actual["DoorClose"]
    return 0 if t < o or t >= c else min(ease((t-o)/.6), ease((c-t)/.65))
def can_board(t, d):
    return actual["DoorOpen"] <= t < actual["DoorClose"] and doors(t) >= .92 and 0 <= d <= train["radius"]
assert not can_board(0, 0) and not can_board(19.1, 0) and not can_board(41.95, 0)
assert can_board(22, 2) and not can_board(22, 2.01)
assert not can_board(43, 0) and not can_board(59, 0)
assert car(18) == car(42) == 0 and isclose(car(60), train["carDestinationX"])
assert set((p.suffix for d in ["Assets","Packages","Checks","ProjectSettings"] for p in (root/d).rglob("*") if p.is_file())).isdisjoint({".apk",".aab",".exe",".dll"})
print("PASS: project metadata, scene GUID, source delimiter checks, local-only policy, build wiring and deterministic comparison route model")
print("This Python check alone does not compile C#, import in Unity, build an APK, or test handset performance.")
