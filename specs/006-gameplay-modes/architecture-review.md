# Architecture and UI review

## Findings

- `BirdMotor` owns shared movement, contacts, limits and reset; platform adapters submit commands. Keep wind and environmental rules outside platform adapters and avoid changing established flight or tracked-camera behavior without focused verification.
- `FoodCollectible` detects and reports collection; `FoodMission` owns progress and refuge completion; `MissionFeedback` presents it. The first food location currently parents `CollectionFeedback`. The session disables the collectible component rather than that GameObject, so this hierarchy can be retained without breaking the HUD or serialized references. Reparent only in a separate verified scene change if a concrete need arises.
- `GameplaySession` coordinates concrete scene components, input lifecycle, reset and presentation. This is straightforward for the current single scene but couples orchestration to adapters and the HUD. Extract an input gate or session-state object only when a second caller or meaningful tests justify it; don't add speculative interfaces.
- `GameplayMenu` handles navigation and constructs its existing uGUI view; `Assets/Gameplay/UI/MenuInstructions.cs` isolates platform-specific instruction text. The view depends on the session, not the motor. Inspector fields expose title, subtitle, theme, font and VR placement. Layout and buttons are still constructed by code; a future authored prefab may improve designer control, but changing the installed UI now would require scene migration and cross-platform regression testing.
- `ScenarioCatalog` stores independent modes, habitat and weather labels. Only modes are selected in the current flow; habitat and weather are not yet runtime scenario implementations. A future change should introduce validated independent selections and effects when real implementations exist rather than inventing placeholder systems now.
- Existing input adapters have some similar lifecycle code, but held-input arming and device-specific behavior are safety-sensitive. Leave this duplication until behavior is covered by regression tests.
- Installer avoids creating another session; it retains references and does not save scenes. `GameplayMenu` is runtime-generated, so existing installed components automatically pick up code defaults; a second installation is unnecessary.

## Future direction (design only)

- Keep habitat and weather independent in scenario data. A scene-local environment application component can later consume those selections and control lighting, fog, pond, habitat objects and audio, without duplicating scenes.
- Wind can later feed a bounded, tested external influence into shared flight rules, independent from weather presentation and platform adapters; preserve flight limits and validate comfort before adoption.
- Haptics belong in Quest feedback adapters driven by gameplay/environment events with user-adjustable limits, not in the shared motor. Other platforms can provide their own feedback.
- A separate energy model can consume movement and food/rest events; Free Exploration can configure unlimited energy. Its values are gameplay simplifications, not measurements of physiology.
- Audio preferences and appearance selection can be local data applied by presentation components. Wildlife and educational content should consume scenario state and events independently, with local data and separately validated scientific references.

## Verification boundary

Editor compilation and functional checks should cover menu state changes, HUD visibility and food reset without claiming headset comfort. Quest rays, simulator operation, stereoscopic readability, touch, frame timing and physical-device comfort require targeted testing.

## Current boundaries and future extensions

- UI: menu navigation and presentation observe or request `GameplaySession` transitions; `MenuInstructions` contains platform-specific copy. `MissionFeedback` presents mission state; `TouchFlightInput` owns touch canvas and its input actions. The session explicitly gates touch input for menu/pause, including when the adapter started disabled. No UI class owns flight or mission rules.
- Environment: a future environment component may apply independent habitat and weather selections from scenario data to the shared scene; no platform adapter owns habitat rules.
- Audio: future audio presentation consumes environment/session data and local user settings without owning simulation state.
- Feedback and haptics: future platform-specific feedback adapters subscribe to gameplay events; user settings and comfort limits remain separate from shared rules.
- Survival: a future energy model can observe shared flight and food/rest events and be configured by scenario, with unlimited exploration; numbers are simplified gameplay values.
- Bird appearance: future presentation applies local appearance data to the visual hierarchy, separate from motor and collision.
- Wildlife: future agents own their own behaviors and observe habitat state, without coupling mission or motor to NPC control.
- Education: future locally stored, separately validated content can respond to mission and environment events without entering the flight motor.

These are proposed boundaries, not implemented modules. `CollectionFeedback` remains in place to preserve its references; no prefab migration or namespace change is required.
