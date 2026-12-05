# Research and decisions

- Existing `GameplaySession` and `FoodMission` couple mode selection, reset and placement; inspect real serialized references before changing lifecycle.
- `BirdMotor` exposes resolved speed, flying state and accepted wingbeat count. Controller grounding supplies ground contact; use a time window for discrete beats, not raw input, and account for reset counter discontinuities.
- `FoodDistribution` validates terrain, bounds and clearance. Respawn additionally needs occupancy, separation and a configurable near-forward exclusion, with retry rather than unsafe fallback.
- External Main Modules and State of the Art documents were inaccessible; alignment is provisional based on README and specifications. Biological content and primary-source verification belong to Feature 010.
- Condition rates and performance penalties are design parameters, not scientific measurements; resting recovery is a simplified activity-capacity mechanic.
