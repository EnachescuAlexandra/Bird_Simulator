# BirdLife Simulator

BirdLife Simulator is a university project exploring bird habitats through the perspective of a common blackbird (*Turdus merula*). The current Week 9 prototype places the player in a woodland-edge habitat to fly, find food and return to a refuge. Educational content is planned.

**Author:** Alexandra-Maria Enăchescu · Group 3E1, Faculty of Computer Science, Alexandru Ioan Cuza University of Iași

## Week 9 — gameplay demonstrations and progress

**[Watch the Week 9 gameplay recordings on Google Drive](https://drive.google.com/drive/folders/1Cb0nNx7krHu70sFa-SWQNlP1ESsbcQLz)**

The folder was supplied by the author for the Week 9 evaluation. Its contents and sharing permissions have not been independently verified; check access before the presentation.

The Week 9 milestone builds on the earlier flight prototype with:

- A feeding mission: collect three portions, return on the ground to the refuge, complete the objective and restart.
- An objective and progress HUD, including completion feedback.
- An integrated woodland habitat with editable terrain, Skog vegetation, rocks and gameplay collision surfaces.
- Quest flight interaction with controller wingbeats, lean and joystick steering, perspective switching and recentering.
- A subsequent Quest viewpoint alignment correction, supported by isolated Editor checks; physical retesting remains pending.

The reported Quest mission test predates that last alignment correction. Current Android mission testing and full Quest comfort and performance validation remain pending.

## Prototype

The current implementation includes:

- **Flight and movement:** takeoff, landing, steering, wingbeats, gliding and ground movement.
- **Mission:** collect three distinct food portions on the ground, physically return to the refuge, complete the objective and restart. Returning to the nest through recovery preserves progress but does not complete the objective.
- **Environment:** editable woodland terrain with vegetation, rocks, landmarks, refuge and food locations; terrain, trees and selected rocks provide collision surfaces.
- **UI:** mission introduction, objective, collection progress and completion feedback.
- **Quest:** controller wingbeats and trigger, lean and joystick steering, first- and third-person views, and recentering. The latest viewpoint alignment changes still need physical headset acceptance.
- **Android and Editor:** separate Android touch and keyboard input adapters, with a non-VR follow camera. A standalone Windows build is a future possibility, not a current validated target.

The bird is a project-authored primitive placeholder, not the final blackbird model. Planned improvements include integrating a Blender model and animations, adding educational elements and refining visuals.

## Testing and limitations

Recorded Editor checks cover mission logic, scene references, collision samples and flight boundaries. The author reported completing the three-food, refuge and restart loop on Quest 2 in November 2026. Subsequent Quest viewpoint changes passed isolated simulated-pose checks, but have not received physical headset acceptance. Older Android testing confirmed basic controls; the current mission, multitouch and interruption behavior need device testing. Stereo UI readability, sustained performance, thermal behavior and VR comfort are not fully validated.

A local Editor log records OpenXR `MetaQuestFeature Android` policy mismatch failures followed by a successful build on 20 November 2026. This does not prove that the current working tree or either platform profile builds successfully. Earlier APKs and historical videos are not evidence of a fresh build. See the [validation report](docs/foundation-validation.md) and [woodland integration evidence](specs/005-woodland-terrain/final-integration.md) for details and pending checks.

## Demo

- [Week 3 — Meta Quest](demos/video_Meta_week3.mp4)
- [Week 3 — Android](demos/video_android_week3.mp4)

These videos show an earlier prototype, before the current mission and woodland integration. The Week 9 recordings are linked above and hosted externally; they have not been added to this repository.

## Architecture and technology

One platform-independent `BirdMotor` owns shared movement; separate Quest, touch and keyboard adapters supply input. Mission and collectible logic are separate from the motor, and the bird visual is separate from gameplay physics.

The project uses **Unity 6000.3.25f1**, C#, Universal Render Pipeline, Input System, OpenXR and XR Interaction Toolkit. Package versions are recorded in the Unity project's manifest and lock file. The primary target is standalone Meta Quest; Android touch is the secondary target.

## Getting started

Open `BirdLifeSimulator/` with Unity **6000.3.25f1** and Android Build Support. The prototype scene is `Assets/Scenes/FlightPrototype.unity`; `FoundationSmoke` is the technical reference scene. The AndroidTouch and QuestStandalone build profiles have their own scene overrides and XR requirements. Follow the [setup guide](docs/manual-setup.md) for Editor controls, simulator use and profile selection; do not infer current build success from an older APK.

## Assets and documentation

The placeholder bird, original graybox and gameplay layout are project-authored. The woodland incorporates the user-supplied Skog vegetation package; its local documentation credits Emily Cornell. The package's acquisition and license record still needs confirmation. Unity packages and sample assets retain their own notices. See [asset attribution](docs/third-party-assets.md) and [Skog integration notes](specs/005-woodland-terrain/skog-integration.md).

- [Main Modules](https://docs.google.com/document/d/1s0xvUugMEB8GFLSb5C0Golx6jKGv3lgCni7PzFzqHis/edit?tab=t.0) and [State of the Art](https://docs.google.com/document/d/18zvAq05GNr29XjrC6TAuxqI5UiN1kP1nkBq7VYK1ikQ/edit?tab=t.0#heading=h.bcldxwdefncd)
- [Week 9 specification](specs/004-week9-gameplay/spec.md), [plan](specs/004-week9-gameplay/plan.md) and [task evidence](specs/004-week9-gameplay/tasks.md)
- [Technical foundation and validation](docs/foundation-validation.md)
- [AI assistance disclosure](docs/ai-usage.md) and [selected interaction excerpts](docs/ai-evidence/selected-excerpts.md)
- Historical records: [foundation specification](specs/001-technical-foundation/spec.md), [plan](specs/001-technical-foundation/plan.md), [tasks](specs/001-technical-foundation/tasks.md) and the older [dashboard](docs/dashboard.html).

Codex assisted with design review, planning, implementation, debugging and documentation; the student directed decisions and performed the reported device tests. Functional testing does not imply independent code or license review.
