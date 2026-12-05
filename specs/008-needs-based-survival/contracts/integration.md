# Integration contracts

- Session starts/resets condition and food once only after placement succeeds; pause uses scaled time; exit clears modifiers and subscriptions.
- Condition reads observed activity and collection notifications; it owns no camera, input, mission or food placement.
- Motor accepts only bounded smooth neutral-by-default modifiers; it remains the sole movement authority.
- Respawn changes only consumed portions and retries on failed safe selection; original mission remains respawn-free.
- Feature 009 may consume observations and state snapshots; Feature 010 accepts recorded results or a sample without requiring 009 runtime.
