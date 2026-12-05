# Data model

- Condition: hunger and energy in [0,100], initial values and rates; runtime-only, reset on new Survival session.
- Activity observation: grounded, actual speed, accepted-wingbeat delta/window, refuge distance. Classify stationary ground, moving ground, active wingbeat, airborne glide.
- Performance: three bounded positive multipliers, smoothed over time and neutral outside Survival.
- Food: existing instance, candidate index/position, available/collected and remaining scaled respawn delay; preserve other instances during respawn.
- Lifecycle: session mode, running/paused; switching viewpoint or recovery does not reset Survival. Feature 009 may consume activity observations independently.
