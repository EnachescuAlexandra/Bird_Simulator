# Quest 2 clarity configuration — 2026-11-18

Unity 6000.3.25f1, URP 17.3.0, OpenXR 1.16.1; no packages changed. Configuration verified in Editor and serialized files; physical results are pending. No APK was built.

## Effective configuration

`QuestStandalone.asset` contains a Quality Settings subasset selecting `Meta Quest (Build Profile)` as its build default. The default GraphicsSettings PC pipeline is overridden by quality-level pipeline assignments. Before this increment both Mobile and Quest quality levels referenced `Mobile_RPAsset`; both were scale 0.8, MSAA 1 (off). The active profile was Quest but the live Editor quality was Mobile index 0. Each level was explicitly selected for verification and the original Editor selection restored; Editor preview and profile build defaults are distinct.

| Configuration | Before | After |
| --- | --- | --- |
| Quest quality pipeline | Mobile_RPAsset | Quest_RPAsset |
| Quest render scale | 0.8 | 1.0 |
| Quest MSAA | 1/off | 2x |
| Mobile/AndroidTouch pipeline | Mobile_RPAsset, 0.8/off | unchanged |
| Renderer | Mobile_Renderer, Forward | same existing renderer |

The new asset GUID is `2603d03074615ec4692970ae6a763b1f`; it is a copy of the current working-tree Mobile asset, with only name, render scale and MSAA changed. Existing GUIDs, build profiles and scenes are unchanged. AndroidTouch has no quality override and retains Mobile as the current/default project level; no runtime quality switching was found. The Quest level remains listed globally as before; manually selecting that level in an Android build would select its Quest pipeline, so do not choose it as the touch default.

Main Camera allows MSAA, uses the pipeline default renderer and disables dynamic resolution; URP post-processing/post-AA are off. OpenXR Android's foveated rendering and automatic viewport dynamic resolution features are disabled and unchanged. XR startup/controller differences already present against HEAD remain intact. FoundationBuildGuard adjusts XR startup/features on profile transitions; no profile transition or change to that code was required here.

## Preservation and verification

HEAD comparison found existing profile input preloads (both profiles), Android static batching, Mobile shader-prefilter edits, and XR startup/controller feature edits. These were retained, including the local HMD alignment scripts. Unity APIs confirmed the effective quality pipelines: Mobile 0.8/1 and Quest 1.0/2, both with the same valid Forward renderer. The scene remained clean and compilation-failure flag was false. This is configuration/reference validation, not a fresh compile or an XR rendering/performance test.

SHA-256 verification against the increment's 750-file Assets/Packages/ProjectSettings snapshot found 749 existing files byte-for-byte unchanged. The sole changed existing file is QualitySettings.asset, with one Quest pipeline GUID replacement. The two new asset/meta files were verified, and normalized clone comparison confirmed only name/scale/MSAA differ. Scoped Git whitespace checks passed.

## Tradeoffs and physical test

Scale 1.0 requests 25% more pixels along each axis than 0.8, approximately 56.25% more pixel area, before runtime scaling/rounding. MSAA adds coverage/depth/color storage, bandwidth and resolve costs; total GPU cost is not inferred by multiplying those factors. Expect improved geometric edges, with increased GPU/memory/thermal risk. It does not guarantee removal of texture/specular aliasing or headset optical limitations. Actual eye dimensions, MSAA surface support, refresh and sustained performance must be observed on Quest 2.

For a later authorized build session, create matched A/B builds from the same source/profile: A uses Quest_RPAsset at 0.8/1; B uses 1.0/2. Keep gameplay, HMD fix, graphics API, refresh, lighting, camera route and measurement tooling identical; an older APK with other differences is not a controlled baseline. Retain hashes and record settings. Optional scale-only 1.0/1 isolates the resolution contribution if the combined result is too costly.

1. Confirm actual refresh and effective quality/eye texture dimensions in a development profiling session; do not assume 72 Hz. At 72 Hz the nominal frame interval is 13.89 ms (1000/refresh for other rates).
2. Warm up each run for five minutes under matched conditions. With OVR Metrics Tool or equivalent device tooling, capture app CPU/GPU frame times, FPS, dropped/stale frames and thermal behavior during the same 2–3 minute route. Compare typical values and spikes/headroom, not FPS alone. Keep profiling overhead equal.
3. Inspect the same tree silhouettes against sky, terrain edges and distant geometry while still, slowly turning the head and flying. Compare shimmer, stair-stepping and readability directly in the headset; compressed recordings alone are insufficient.
4. Repeat turns and leaning with the same HMD alignment configuration. Record judder/comfort and whether either build misses the refresh budget. Test for longer if initial timing is close to budget; physical acceptance is pending until measured.

## Exact revert

For an immediate A/B or full rendering-value rollback, select `Assets/Settings/Quest_RPAsset.asset` in Inspector and set Render Scale to **0.8**, MSAA to **Disabled (1)**; save that asset. Android remains unchanged.

To remove the split entirely, in Project Settings → Quality select **Meta Quest (Build Profile)** and set Render Pipeline Asset back to **Mobile_RPAsset** (GUID `5e6cbd92db86f4b18aec3ed561671858`). Save and verify the Quest pipeline resolves to Mobile 0.8/1. Only after that, delete the newly created Quest_RPAsset and its .meta through Unity. Preserve the existing quality level, profile quality default, every old .meta and all unrelated local edits. Do not use git reset/checkout to revert shared files.
