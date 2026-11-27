# Third-party sources and licenses

The 2026-10-25 entries below document the foundation checkpoint. The current woodland
includes the externally supplied Skog package described in the later entry below; the preliminary bird is a project-authored Blender asset.

| Material | Author / source | Version and license evidence | Use |
| --- | --- | --- | --- |
| XRI Starter Assets | Unity Technologies, XR Interaction Toolkit package samples | 3.3.2; installed package `LICENSE.md`: Unity Companion License for Unity-dependent projects | Source XR Origin prefab, input actions and referenced visuals/UI |
| Legacy XR Device Simulator | Same package/author | 3.3.2, same package license | Instantiated Editor-only simulator |
| XR Interaction Simulator | Same package/author | 3.3.2, same package license | Imported during setup, retained; not the active legacy simulator |
| URP/template materials and scene primitives | Unity Technologies / existing project template | URP 17.3.0 and template package notices; preserve original notices/metadata | Existing rendering and minimal geometry |

Sources: [XRI documentation](https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@3.3/manual/index.html),
[Unity Companion License](https://unity.com/legal/licenses/unity-companion-license).
The installed XRI package `LICENSE.md` identifies Unity Technologies copyright 2026 and
the Companion License; preserve that notice and any package-specific third-party notices.
Package dependencies/versions remain recorded in manifest and lock files; this table does
not relicense those dependencies or replace their licenses.

Keep sample files with their `.meta` GUIDs and original attribution. Do not ignore or manually
remove sample subtrees to reduce the Git count: references can cross sample folders. The
modern simulator and demo art can be assessed for removal in a separately authorized Editor
cleanup, with dependency checks. No such removal occurred here. Human attribution review
remains pending; no legal clearance or exhaustive license review is asserted.

## Official Unity CLI guidance

The tracked `.agents/skills/unity-cli/` directory contains 15 documentation files, about
0.56 MiB, installed from Unity CLI 1.0.0-beta.14 (build provenance in validation). Retaining
this snapshot makes the guidance used during foundation work reproducible; it is not a
runtime package, credential store or build requirement. Do not install another copy merely
to resolve a scanner finding.

Upstream: [Unity-Technologies/skills](https://github.com/Unity-Technologies/skills).
Upstream attribution: **Unity Skills © 2026 Unity Technologies**, licensed under the
[Unity Companion License for Unity-dependent projects](https://github.com/Unity-Technologies/skills/blob/main/LICENSE.md).
Preserve this attribution and upstream license reference; the project does not relicense
the guidance. Human source/license review remains distinct from AI-record review.

Recommendation: keep the current snapshot for this checkpoint. A separately approved future
switch to installation-only should record the exact CLI/skill source version, preserve these
provenance notes and verify installation on a clean checkout before untracking it. No skill
files were removed, ignored or untracked by this audit.

Confirmed scanner false positive: `references/collaboration.md`, line 496 at foundation
commit `7ddb8edf92a5c6e05db97c212907f085fe6a194c`, is `jiraProjectConfigId` in a JSON example,
not an authentication field. Prior read-only comparison matched the complete official
[upstream file](https://github.com/Unity-Technologies/skills/blob/main/skills/unity-cli/references/collaboration.md),
ignoring line endings. The detected value is intentionally omitted here. Do not suppress the
entire skill directory or Atlassian rule; any future scanner exception must be specific to
this documented finding. No exception/configuration change was made during this audit.

## Feature 002 procedural placeholders — 2026-10-30

Woodland graybox and MockBlackbird are project-authored Unity primitive/ProBuilder 6.1.4 geometry and plain project materials, authored with Codex/Editor assistance. No external bird, vegetation, texture, sound or font was imported for this milestone. Existing Unity/XRI/Input System/ProBuilder package and sample provenance continues to apply. The dashboard uses system fonts and inline CSS/JavaScript with no external assets/dependencies. This provenance note does not assert independent license clearance.

## Skog woodland assets — current prototype

The user supplied the Skog v1.0 vegetation package, including trees, shrubs, plants and
rocks, under `BirdLifeSimulator/Assets/Skog/`. Its local guides
`Documentation/SkogGettingStarted.pdf` and `Documentation/SkogShaderGuide.pdf` credit
Emily Cornell (2025). The habitat composition, terrain integration and gameplay landmarks
are project work; the Skog source meshes, materials and prefabs are third-party assets.
The local guides do not establish a separate license text or acquisition URL. Retain and
verify the acquisition and license record before external distribution; no license or
permission is inferred from the package being described as free. See the
[integration record](../specs/005-woodland-terrain/skog-integration.md).

## Blackbird (isolated) - woodland ambience

**Blackbird (isolated)**, by **richwise**, [Freesound sound 811988](https://freesound.org/people/richwise/sounds/811988/). The original source page was checked on 2026-11-27 and identifies the sound as **Creative Commons 0 (CC0)**. The file supplied for this project is `BirdLifeSimulator/Assets/Bird/Audio/811988__richwise__blackbird-isolated.wav`; the original is 58.875 seconds, stereo, 48 kHz, 24-bit. Unity imports it as mono Vorbis compressed in memory for spatial playback on Android and Quest. The original recording remains unchanged. Credit is retained as project attribution although the listed CC0 dedication does not require attribution. This is a source-record check, not an independent audit of the uploader's rights.

The preliminary blackbird model `BirdLifeSimulator/Assets/Bird/Models/blackbird_static_v1_CLEAN.fbx` is the student's original Blender-created work, not a third-party asset. It is a static preliminary model with no added rig or animation.

The animated earthworm `BirdLifeSimulator/Assets/Gameplay/Food/Models/earthworm_animated.fbx`, including its Blender modelling and animation, is also the student's original work. Unity integration was AI-assisted.
