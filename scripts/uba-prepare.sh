#!/usr/bin/env bash
# Unity Build Automation pre-build hook. Only modifies the ephemeral build checkout.
set -euo pipefail
root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
project="$root/unity"
test -f "$project/Assets/AccessSpace/AccessSpaceLab.cs"
test -f "$project/Assets/AccessSpace/Editor/CloudSceneIntegration.cs"
revision=efae9a630179730a8b3bd52aaa3e569f7b19a23d
tmp="$(mktemp -d)"
trap 'rm -rf -- "$tmp"' EXIT
mkdir -p "$tmp/template"
(
  cd "$tmp/template"
  git init -q
  git config core.autocrlf false
  git remote add origin https://github.com/Pico-Developer/PICO-Unity-Project-Templates.git
  git fetch --depth=1 origin "$revision"
  git checkout -q --detach FETCH_HEAD
  test "$(git rev-parse HEAD)" = "$revision"
)
template="$tmp/template/PICOXR"
test -f "$template/Assets/Scenes/SampleScene.unity"
test -f "$template/ProjectSettings/EditorBuildSettings.asset"
test -f "$template/Packages/manifest.json"
test ! -e "$template/Assets/AccessSpace"
for directory in Assets Packages ProjectSettings; do
  mkdir -p "$project/$directory"
  cp -a "$template/$directory/." "$project/$directory/"
done
manifest="$project/Packages/manifest.json"
# Pin the upstream Git dependencies observed in the template manifest.
sed -i \
  -e 's|TRAE-Editor-Unity.git#main|TRAE-Editor-Unity.git#4377224e658afd86c43823af8930c97ba872eda0|' \
  -e 's|Unity-MCP-Extensions.git#main|Unity-MCP-Extensions.git#7c473b1f66052d17d3c0aaf11553de6189e953dd|' \
  -e 's|PICO-Unity-SDK.git?path=/SpatialAdapter#main|PICO-Unity-SDK.git?path=/SpatialAdapter#a4010e79840d27b66e1dc564784217f7a1ea6654|' \
  -e 's|PICO-Unity-SDK.git?path=/XR#main|PICO-Unity-SDK.git?path=/XR#a4010e79840d27b66e1dc564784217f7a1ea6654|' \
  -e 's|gltf-exporter.git?path=package/com.plattar.unitygltf#master|gltf-exporter.git?path=package/com.plattar.unitygltf#513adabe051d098b5d25b99e840fe9684e135e5e|' \
  -e 's|usd-unity-sdk.git?path=package/com.unity.formats.usd#dev|usd-unity-sdk.git?path=package/com.unity.formats.usd#28bd4725f6f31ab8b1407c3f8ad504682c9b0045|' "$manifest"
# Immersive XR player build: SpatialAdapter's editor exporters are incompatible
# with Unity 6000.6 (Build #2 CS0619). The XR runtime has no dependency on them.
# Remove only the unused spatial export toolchain from this temporary checkout.
sed -i \
  -e '/^[[:space:]]*"com.bytedance.pico.spatialadapter":/d' \
  -e '/^[[:space:]]*"com.plattar.unitygltf":/d' \
  -e '/^[[:space:]]*"com.unity.formats.usd":/d' "$manifest"
rm -f "$project/Assets/Settings/SpatialAdapterRuntimeSettings.asset" \
      "$project/Assets/Settings/SpatialAdapterRuntimeSettings.asset.meta"
# Force resolution against the reduced manifest, not the upstream export lockfile.
rm -f "$project/Packages/packages-lock.json"
if grep -Eq '"(com.bytedance.pico.spatialadapter|com.plattar.unitygltf|com.unity.formats.usd)"' "$manifest"; then
  echo "Unused spatial export dependencies still present" >&2
  exit 1
fi
printf 'AccessSpace: immersive XR build; unused SpatialAdapter, glTF and USD exporters excluded.\n'
grep -Fq '"com.bytedance.pico.xr"' "$manifest"
grep -Fq '"com.unity.modules.androidjni"' "$manifest"
grep -Fq 'PICO-Unity-SDK.git?path=/XR#a4010e79840d27b66e1dc564784217f7a1ea6654' "$manifest"
if grep -Fq '"com.unity.xr.picoxr"' "$manifest"; then echo "Legacy SDK detected" >&2; exit 1; fi
if grep -Eq 'https://github\.com/[^"]+#(main|master|dev)"' "$manifest"; then echo "Unpinned direct Git dependency" >&2; exit 1; fi
grep -Fq 'path: Assets/Scenes/SampleScene.unity' "$project/ProjectSettings/EditorBuildSettings.asset"
grep -Fq 'm_TagString: MainCamera' "$project/Assets/Scenes/SampleScene.unity"
# Original template targets ARM64 and defines the Android XR provider.
grep -Fq 'AndroidTargetArchitectures: 2' "$project/ProjectSettings/ProjectSettings.asset"
grep -Fq 'ENABLE_PICO_XR_SDK' "$project/ProjectSettings/ProjectSettings.asset"
printf '%s\n' "$revision" > "$project/ProjectSettings/AccessSpaceTemplateRevision.txt"
printf 'AccessSpace: assembled official PICOXR template at %s\n' "$revision"
printf 'AccessSpace: native compilation and emulator verification are still required.\n'
