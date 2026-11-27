# Data model

- Spawn point: inspector-editable scene transform, active flag and normal woodland eligibility. Future habitat eligibility must remain data rather than weather coupling.
- Candidate: unique stable identity and validated world-space position. An author-approved position still requires scene-specific boundary, ground, obstruction and connectivity checks before use.
- Selection: exactly three unique candidate IDs separated by the configured minimum. Previous is an unordered set and may only be reused when no other valid combination exists.
- Session: owns seed, previous combination and current assignment. Only a successful full placement commits; recovery, pause and viewpoint changes do not request reselection.
