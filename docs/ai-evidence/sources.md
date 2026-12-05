# AI evidence: sources and limits

Five original Codex JSONL session logs were found in the student's private Codex session storage; their session metadata identifies this project. They are not committed or linked by private absolute path. Public aliases below omit session UUIDs; the exact filename mapping is retained privately in `local-notes/log-sources.json`.

| Alias | Source catalog entry | Material inspected |
| --- | --- | --- |
| S1 | Foundation session A | Session metadata and message inventory; foundation/repository workflow context |
| S2 | Foundation session B | Session metadata and message inventory; foundation context |
| S3 | Documentation/planning session | Session metadata and message inventory; documentation/planning review context |
| S4 | Short feature-002 session | Short session metadata/message inventory; no published excerpt |
| S5 | Main feature-002 session | Selected original user messages and relevant user-facing assistant messages covering feature 002 |

Source aliases map to exact original filenames in the private catalog. JSONL line numbers locate original messages in the inspected snapshot, not a frozen complete export. This is a targeted review of messages, not a claim that every tool payload, reasoning record or historical artifact was reviewed.

## Published evidence

- [Selected excerpts](selected-excerpts.md): E1-E8 contain verbatim S5 slices with aliases/line locators checked against original text; E9-E16 identify current-conversation excerpts. E17-E22 are labelled editorial summaries of available Week 10 requests and human reports, not verbatim exports or newly recovered private logs. Result summaries link existing implementation records and retain their validation limits.
- [AI assistance disclosure](../ai-usage.md): activities, responsibility split and design/debugging examples.
- [Validation record](../foundation-validation.md): existing Editor evidence, student device reports and explicit pending checks.
- Git commits available in the repository: `82f5b77` (initial flight plan), `26a3a66` (Quest-first planning), `c48c7a9` (static graybox), `b31efbc` (shared motor/Quest input checkpoint), `50cca6b` (weekly milestone/dashboard). Inspect with `git show <hash>`; commit history demonstrates changes, not independent device testing.

## Privacy and authenticity

Only the selected text is public. IDE context, workstation paths, session/account identifiers, tool transport IDs, device identifiers, raw console/build output, authentication data and unrelated conversation content are excluded. No hidden reasoning is published. Full raw logs and the local review catalog remain private; absence of a public raw transcript must not be described as absence of the original source.

The student can privately locate originals for a supervised demonstration if appropriate, after another privacy check. Do not upload entire session directories. The excerpts are not a complete conversation and must not be used to imply that an instruction was automatically satisfied. Result summaries are supported by code/history and reported tests, with remaining checks recorded separately.

No original log for any brainstorming before the available sessions was established. No such conversation is invented here. No new hardware video, screenshots or timed test report was created for this audit. Existing local screenshots and build artifacts are not being republished as physical-test evidence.


## Week 10 evidence scope

Commit `4f92810`, the Feature 006/007/008/009 records, current-conversation requests and [technical documentation](../architecture.md) support the linked Week 10 summaries. No new original-log aliases, line numbers or missing conversations were reconstructed. The student's [full Survival](https://youtu.be/oeDSuj1336I) and [critical hunger](https://youtu.be/ajJuo8wYfi0) Quest recordings are supplied human physical demonstrations, not AI-run test reports. Codex did not inspect the video contents in this update. Android recordings and complete remaining physical validation, particularly latest Pause-button/main-menu positioning, stay pending. Known trigger/lean limitations and preliminary haptic observations remain in the README.
