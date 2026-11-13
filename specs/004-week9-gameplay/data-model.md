# State and transitions

## Food portion

Existing FoodCollectible reference, separate visual, bird/controller and interactionRadius > 0 (retain 0.3 m scene value). IsCollected changes false→true once per mission and true→false only on explicit mission restart. Notify only after latching state; reject duplicate notification. Do not disable the component host to hide its visual.

## Food mission

Distinct serialized portion references, configurable requiredFoodCount in [1, available portions], count in [0, requiredFoodCount]; scene values remain three/three. Shared bird and existing refuge reference, positive finite arrival radius. No save data or singleton. Automatic Collecting→ReturnToRefuge (target reached)→Completed (physical grounded refuge arrival). Restart from any state restores all portions, count 0 and Collecting, clears stale input and returns via existing motor reset. Initialization and restart must not count overlapping food or immediately complete. Return to Nest preserves progress but cannot complete through teleportation; recovery inside the arrival area requires leaving and physical re-entry. MissionFeedback owns configurable title/objective/completion text; food detection and platform inputs remain independent of these state rules.

## VR posture calibration

Valid flag, neutral raw HMD position, calibrated horizontal right axis, dead zone ≥ 0 and positive finite sensitivity. Position projection produces steer in [-1,1]; rotation-only updates cannot change this value. Two valid extended controllers produce Glide in [0,1] using configurable span/reach/height/speed limits, entry/exit hysteresis and a settling interval; arm support does not require lean calibration. On loss/focus/recenter/reference/device change invalidate both intents: lean requires fresh explicit calibration, glide requires fresh stable samples. Propulsion suppresses/rearms arm support. Never infer torso orientation or write tracked poses.

## Viewpoint policy

Immediate, gradual comfort and disabled follow policies; default intended immersive policy is immediate. Keep explicit calibration offset separate from current yaw error and temporary recovery state. Target is bird yaw plus deliberate calibration offset, independent of local head rotation. Recovery must not silently store accumulated error as intended offset. Retain first/third person and no artificial roll.
