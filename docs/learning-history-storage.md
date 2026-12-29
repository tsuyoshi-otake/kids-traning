# Learning-history storage contract

Tracking: [Issue #55](https://github.com/tsuyoshi-otake/kids-traning/issues/55) (snapshot),
[Issue #164](https://github.com/tsuyoshi-otake/kids-traning/issues/164) (long-term answer log).

`JsonLearningHistoryStore` owns validation and publication of the host-side learning-history
snapshot. The WebView training adapter supplies snapshots; the tray adapter reads them for
the existing PIN-protected parent export. This change does not alter that authentication flow,
the generated question content, learner progression, or the schema version.

## Accepted data

- A JSON object with integer `schemaVersion: 1`; existing minimal snapshots remain valid.
- At most 500 entries when `history` is present; it must be an array.
- At most 4 MiB of UTF-8 payload bytes, including the exact boundary.
- No `parentPin`, `parentPassword`, or `password` property anywhere in objects or arrays.
  Property-name matching ignores case and handles JSON escapes. Ordinary lesson text may
  contain these words; its contents are not scanned or rewritten.
- No duplicate property name within an object, including names equivalent after JSON escape
  decoding. The same name in separate objects is valid. Duplicate detection is case-sensitive,
  matching JSON property lookup semantics.

Invalid writes throw `InvalidDataException` before touching the committed file. Reads of
missing, invalid, oversized, or inaccessible data return a schema-v1 empty snapshot without
modifying the file. A read checks the opened file's length before allocating its contents and
does not permit concurrent in-place modification while that handle is open.

## Long-term answer log

The snapshot holds the recent 500 answers and is rewritten on every answer, so it cannot simply
grow. `LearningAnswerLog` keeps the older ones beside it, in `learning-history-log/yyyy-MM.jsonl`
(one answer per line, UTC month of the save). `JsonLearningHistoryStore` calls it under the same
lock and is its only user.

- **Append**: after a snapshot is committed, the answers after the last logged `eventId` are
  appended. The first save after an update therefore logs the answers that were already there.
  Entries without an `eventId` stay in the snapshot only.
- **Repeats**: if the last logged answer is not in the snapshot, the whole snapshot is appended.
  Readers drop repeated identifiers, unreadable lines, and entries with credential properties.
- **Retention**: the current month and the twelve before it. Older files are deleted when a new
  month starts. Measured size: 0.65 to 0.89 KB per answer, or about 35 MB for a year of 120 a day.
- **Export**: `ReadExport` returns the snapshot with the logged answers in front of `history`, so
  an exported `history` can exceed 500 entries. `/api/export` returns this by default and the
  plain snapshot for `recentOnly: true`, which the on-screen report uses.
- **Reset**: `Clear` deletes the snapshot, then every log file.

A failed append does not fail the save. It is written to the update log, and the next save appends
what is missing as long as the answers are still in the recent 500. An unreadable log fails the
export instead of returning a shorter one. A failed deletion makes `Clear` throw; the remaining
files stay until the next reset.

Android keeps only the recent 500 answers in the page; it has no parent export.

## First choice timing (答えを選ぶペース)

Normal learning can include an optional `firstChoiceMs` in each history entry. It uses
the same foreground clock as `answerMs` and survives a pause after an incorrect choice.
Retries leave it unchanged. Older records without this value remain valid.

Both parent reports and the quiz use `ChoicePace` to check this week's latest five
distinct measured questions with at least three choices. The report shows a note
when at least three initial choices were wrong and took less than two seconds each.
It skips answer reveals and questions with an AI hint before the first choice.
The next regular question with three or more choices shows a reminder before
the first selection, at most once per set. A new set checks this week's history
again. The checkpoint keeps the reminder deadline and whether the question has
been completed. After an incorrect choice, the retry hint takes priority.
No reminder appears in unit practice or when multiple profiles share the history.
The reminder has no effect on scoring or progression.
See `ParentAnalysisAudit.mjs` for timing, restart and reporting cases.

## Publication and failure ownership

Each write stages a unique file beside the destination, closes it, and replaces the destination.
An exception is observable by the caller; a failed replacement preserves the previous snapshot.
The writer deletes its own staging file on failure. If deletion also fails, it logs that cleanup
failure without replacing the original exception.

Store instances in the same process share exclusion for the normalized, case-insensitive path.
Sixteen fixed lock buckets bound synchronization memory; unrelated paths may share a bucket.
Reads, writes, and clears participate in the same exclusion. Concurrent writes publish whole
snapshots with last-completed-write semantics, without merging records. Readers allow deletion
sharing so an opened snapshot can finish reading when replaced.

This is not a power-loss durability or cross-process transaction guarantee. An abrupt process
termination can leave a staging file. Independent processes, hard links, or filesystem aliases
do not participate in the in-process path lock. The app's existing single-instance lifecycle
remains the process boundary.

## Executable acceptance criteria

Run all nine storage checks together with the architecture and generated-runtime regressions:

```powershell
dotnet run --project tests\KidsTraining.ArchitectureTests\KidsTraining.ArchitectureTests.csproj -c Release -- .
```

The checks live in `tests/KidsTraining.ArchitectureTests/LearningHistoryStoreTests.cs`.

| Criterion | Verify | Expect |
| --- | --- | --- |
| Compatibility and clear | `RoundTripAndClear` | Fresh instances recover exact text; clear is idempotent; ordinary lesson text is preserved. |
| Credential and ambiguity rejection | `RejectUnsafeSnapshots` | Root/nested/array credentials, escaped names, duplicate keys, malformed input, and invalid versions are rejected without replacing prior data. |
| Data bounds | `EnforceLimits` | 500 records and exactly 4 MiB UTF-8 succeed; 501 records and one excess byte fail. |
| Read failure recovery | `ReadInvalidDiskData` | Invalid and locked files yield empty snapshots; reads preserve disk data and recover after unlocking; oversized input does not allocate its full contents. |
| Write failure recovery | `WriteFailurePreservesSnapshot` | A locked destination remains intact; failure leaves no staging file; the next write succeeds after unlocking. |
| Older answers | `ExportKeepsOlderAnswers` | 620 answers saved through a 500-answer window export once each and in order, with Japanese text unescaped; the snapshot still holds 500. |
| Log recovery | `LogCatchesUp` | Skipped saves, a torn line, foreign lines and a locked log lose nothing; a locked log fails the export; a damaged snapshot still exports the log. |
| Expiry and reset | `LogExpiresAndClears` | Only months older than twelve are deleted; a reset removes every log file, reports a locked one, and leaves other files alone. |
| Concurrent access | `ConcurrentStores` | 32 publications with four workers and a ten-second cancellation bound leave only complete snapshots and no staging files. |

Release build validation:

```powershell
dotnet build src\KidsTraining.App\KidsTraining.App.csproj -c Release --no-restore -warnaserror
git diff --check
```

Run the build and architecture harness sequentially because they share app build outputs.
