# Learning Log — Enterprise .NET Developer Academy

> **Learner:** Sarvesh · **Log initialised:** 2026-11-03
> **Roadmap:** `ROADMAP.md` · **Project:** `PROJECT_SPEC.md` · **Standards:** `CODING_STANDARDS.md`

---

## 1. Current snapshot

| Item | Value |
|---|---|
| Current phase | Phase 1 — C# and .NET Fundamentals |
| Current topic | P1.3 Generics, delegates, events, LINQ — **IN PROGRESS** (deferred execution + closures done; generics, delegates, events next) |
| Current project milestone | M0 — Repository foundation **COMPLETE** (2026-11-05); M1 — In-memory console engine **IN PROGRESS** (BR-05/BR-10 enforced in `P1.2-E2`; `GetAvailableTransitions` snapshot added in `P1.3-E2`) |
| Topics mastered | 3 / 54 (P1.6, P1.1, P1.2) |
| Exercises completed | 9 (`M0-E1`, `P1.6-E1b`, `P1.6-E2`, `P1.1-E1`, `P1.1-E2`, `P1.2-E1`, `P1.2-E2`, `P1.3-E1`, `P1.3-E2`) |
| Sessions completed | 7 |
| Last session | Session 7 — 2026-11-29 to 2026-12-01 — warm-up, P1.3 intro (deferred execution + closures, in depth), `P1.3-E1`, `P1.3-E2` |
| Next session | Session 8 — P1.3 continued: generics (constraints, variance) in-depth intro (see §9) |

---

## 2. How this log is maintained

**Who updates it:** the mentor proposes updates at the end of every session; Sarvesh commits them.

**Status values (used in §3):**

| Status | Meaning |
|---|---|
| `NOT STARTED` | Not yet taught in this academy |
| `IN PROGRESS` | Concept introduced; exercises underway |
| `PRACTICED` | Implemented, but with significant hints, a revealed solution, or an incomplete understanding check |
| `MASTERED` | Explained in own words **and** implemented independently **and** understanding check passed |

**Rules**

1. A topic moves to `MASTERED` only with evidence: the exercise ID(s) implemented independently and the understanding check passed. No exceptions.
2. Prior professional experience does **not** count until it is demonstrated here. A calibration diagnostic may fast-track a topic, but it still needs one independent exercise.
3. If a solution was revealed (at Sarvesh's request), the exercise is logged as `solution revealed` and the topic cannot reach `MASTERED` from that exercise alone; a follow-up exercise is required.
4. Struggles stay listed in §6 until a later exercise shows they are resolved; then move them to "Resolved" with the date and evidence.
5. Exercise IDs follow `P{phase}.{topic}-E{n}` (e.g. `P1.3-E2`). Standalone exercises live in `exercises/<exercise-id>-<short-name>/`. Project work lives in `src/` and `tests/`. Learning tests (throwaway types that prove a language behaviour) live in `tests/WorkflowPlatform.Learning.Tests`, so they inherit the `tests/` build layer (`BLD-11`); a test project under `exercises/` would not (changed 2026-11-09).

---

## 3. Topic tracker

### Phase 1 — C# and .NET Fundamentals

| ID | Topic | Status | Evidence (exercises / check) | Notes |
|---|---|---|---|---|
| P1.1 | C# types, classes, structs, records | MASTERED | Implemented independently: `P1.1-E2` (M1 domain types in `src/WorkflowPlatform.Core`, 10 tests, no assistant, hint level 2–3, no solution revealed). Understanding check passed S5: `ImmutableArray` mini-check (1)–(3) all correct; UTC offset predicted correctly at H. Own-words trade-off: `WorkflowDefinition` is a class because a record's `with` could keep ID + version while changing contents; "`ImmutableArray` protects the container, not its contents". Earlier: `P1.1-E1` (predictions + learning tests). | Mastered 2026-11-14 after four review rounds on `P1.1-E2`. Phase 1 exit criterion "choose class/struct/record and justify" met. |
| P1.2 | OOP, interfaces, inheritance, polymorphism | MASTERED | Implemented independently: `P1.2-E2` (BR-05/BR-10 and constructor guards in `WorkflowInstance`, abstract `BusinessRuleException` + sealed subclasses, `init` guard on `StepKind`; code hint level 2–3, no solution revealed; every guard proven by a test that fails without it). Understanding check passed S6: three-line summary + design question (composition for automated-step behaviour, abstract base vs sealed leaves, bugs vs business outcomes) + follow-ups F1/F2. Own-words trade-offs: enum + switch vs class hierarchy (cheap new behaviour vs cheap new kind); the console catches `BusinessRuleException` while guard exceptions pass through. Earlier: `P1.2-E1` (dispatch predictions + 12 learning tests). | Mastered 2026-11-28 after five review rounds on `P1.2-E2`. Part A design questions reached hint level 4 (Q3/Q4 explained on request). S1 hiding misconception resolved (§6.3). |
| P1.3 | Generics, delegates, events, LINQ | IN PROGRESS | Deferred execution + closures: `P1.3-E1` predictions (own; tests agent-assisted), `P1.3-E2` implemented independently (`GetAvailableTransitions` snapshot, 4 tests, agent for formatting only). Q6 trade-off (lazy vs snapshot) explained in own words. | Started 2026-11-29. S1 deferred-execution gap resolved (§6.3). Generics, delegates, events not yet introduced; no P1.3 understanding check yet. |
| P1.4 | Exception handling and resource management | NOT STARTED | — | Diagnostic S1: gap — missed `throw ex;` and missing error context |
| P1.5 | Collections and nullable reference types | NOT STARTED | — | Diagnostic S1: partial — knows NRT doesn't throw; thought non-nullable can't be null at runtime. Read-only exposure gap resolved in S7 (`P1.3-E2` Q1, §6.3). |
| P1.6 | .NET SDK, CLI, project files, NuGet | MASTERED | Implemented independently: `M0-E1` (hint level 0). Understanding check passed S3: `P1.6-E1b` (raw `-getProperty` output for both scenarios, rule stated in own words, `GetPathOfFileAbove` fixed after reproducing `MSB4011`). Own-words trade-off: stopping at the first `Directory.Build.props` gives isolation, but chaining is manual. Follow-up `P1.6-E2` completed (hint level 3 on request) | Mastered 2026-11-08. Phase 1 exit criterion "multi-project solution with shared build settings" met. Remaining revision items in §6.2. |

### Phase 2 — Advanced C# and Runtime

| ID | Topic | Status | Evidence | Notes |
|---|---|---|---|---|
| P2.1 | Async/await, Task, cancellation tokens | NOT STARTED | — | |
| P2.2 | Threading, concurrency, synchronization | NOT STARTED | — | |
| P2.3 | Memory, garbage collection, IDisposable | NOT STARTED | — | |
| P2.4 | Reflection, attributes, expression trees | NOT STARTED | — | |
| P2.5 | Dependency injection and configuration | NOT STARTED | — | |
| P2.6 | Logging and application settings | NOT STARTED | — | |

### Phase 3 — ASP.NET Core Backend

| ID | Topic | Status | Evidence | Notes |
|---|---|---|---|---|
| P3.1 | HTTP, REST, status codes | NOT STARTED | — | |
| P3.2 | Minimal APIs and Controllers | NOT STARTED | — | |
| P3.3 | Middleware and request pipeline | NOT STARTED | — | |
| P3.4 | Routing, model binding, validation | NOT STARTED | — | |
| P3.5 | Authentication and authorization | NOT STARTED | — | |
| P3.6 | Filters, exception handling, API versioning | NOT STARTED | — | |
| P3.7 | OpenAPI and Swagger | NOT STARTED | — | |

### Phase 4 — Database and Persistence

| ID | Topic | Status | Evidence | Notes |
|---|---|---|---|---|
| P4.1 | SQL Server, joins, indexes, transactions | NOT STARTED | — | |
| P4.2 | Entity Framework Core | NOT STARTED | — | |
| P4.3 | Code-first migrations | NOT STARTED | — | |
| P4.4 | LINQ to Entities | NOT STARTED | — | |
| P4.5 | Repository patterns and their trade-offs | NOT STARTED | — | |
| P4.6 | Query optimization and N+1 problems | NOT STARTED | — | |
| P4.7 | Dapper and raw SQL | NOT STARTED | — | |

### Phase 5 — Enterprise Architecture

| ID | Topic | Status | Evidence | Notes |
|---|---|---|---|---|
| P5.1 | SOLID principles | NOT STARTED | — | |
| P5.2 | Design patterns | NOT STARTED | — | |
| P5.3 | Clean Architecture | NOT STARTED | — | |
| P5.4 | Domain-Driven Design fundamentals | NOT STARTED | — | |
| P5.5 | CQRS and MediatR | NOT STARTED | — | |
| P5.6 | Modular monoliths | NOT STARTED | — | |
| P5.7 | Microservices and distributed systems | NOT STARTED | — | |

### Phase 6 — Testing and Quality

| ID | Topic | Status | Evidence | Notes |
|---|---|---|---|---|
| P6.1 | xUnit | NOT STARTED | — | |
| P6.2 | Unit testing and integration testing | NOT STARTED | — | |
| P6.3 | Mocking with NSubstitute or Moq | NOT STARTED | — | |
| P6.4 | WebApplicationFactory | NOT STARTED | — | |
| P6.5 | Testcontainers | NOT STARTED | — | |
| P6.6 | Code coverage and static analysis | NOT STARTED | — | |
| P6.7 | Refactoring and maintainability | NOT STARTED | — | |

### Phase 7 — Enterprise Infrastructure

| ID | Topic | Status | Evidence | Notes |
|---|---|---|---|---|
| P7.1 | Docker and Docker Compose | NOT STARTED | — | |
| P7.2 | Redis caching | NOT STARTED | — | |
| P7.3 | Background workers | NOT STARTED | — | |
| P7.4 | Message brokers and RabbitMQ | NOT STARTED | — | |
| P7.5 | Kafka fundamentals | NOT STARTED | — | |
| P7.6 | Resilience and retries | NOT STARTED | — | |
| P7.7 | Observability with OpenTelemetry | NOT STARTED | — | |

### Phase 8 — Cloud and Production Engineering

| ID | Topic | Status | Evidence | Notes |
|---|---|---|---|---|
| P8.1 | Azure or AWS deployment | NOT STARTED | — | |
| P8.2 | CI/CD with GitHub Actions | NOT STARTED | — | |
| P8.3 | Secrets management | NOT STARTED | — | |
| P8.4 | Infrastructure as Code | NOT STARTED | — | |
| P8.5 | Application monitoring | NOT STARTED | — | |
| P8.6 | Security and performance | NOT STARTED | — | |
| P8.7 | System design and scalability | NOT STARTED | — | |

---

## 4. Topics completed

- P1.6 .NET SDK, CLI, project files, NuGet — MASTERED on 2026-11-08 (evidence: `M0-E1` independent; `P1.6-E1b` check passed in Session 3; follow-up `P1.6-E2`)
- P1.1 C# types, classes, structs, records — MASTERED on 2026-11-14 (evidence: `P1.1-E2` independent; mini-check and own-words design reasoning passed in Session 5; earlier `P1.1-E1`)
- P1.2 OOP, interfaces, inheritance, polymorphism — MASTERED on 2026-11-28 (evidence: `P1.2-E2` independent; design-decision check + follow-ups passed in Session 6; earlier `P1.2-E1`)

<!-- Format: - P1.1 C# types, classes, structs, records — MASTERED on YYYY-MM-DD (evidence: P1.1-E2, check passed in Session N) -->

---

## 5. Exercises completed

Session 1's calibration diagnostic was a check, not an exercise, and is not listed here.

| Exercise ID | Title | Topic | Date | Hint level used | Solution revealed? | Review outcome | Follow-up |
|---|---|---|---|---|---|---|---|
| `M0-E1` | Repository foundation | P1.6 | 2026-11-05 | 0 (one requirement clarification on the ADR; no hints) | No | Passed after one revision round. First review: `README.md` empty (`DOC-1`), `dotnet format` failed (`NAM-2`), mixed CRLF/LF line endings. All fixed in `d1b6dfe`. Commits `e83473c`, `d1b6dfe`. | `P1.6-E1b`, then `P1.6-E2` |
| `P1.6-E1b` | Prove MSBuild import order (throwaway folder outside the repo) | P1.6 | 2026-11-07 | 1 (`GetPathOfFileAbove` start directory: nudge that the search includes the start folder, then reproduce-and-fix) | No | Passed. Raw output: (i) `TreatWarningsAsErrors=false`, `Nullable=disable`; (ii) `Nullable=enable`. Both disproved the S2 predictions. Rule stated correctly in own words. First answer to (a) was wrong (thought the search started above the current file); reproduced `MSB4011` and fixed it with `$(MSBuildThisFileDirectory)../`. Bonus: built the wrong (root) project, which exposed nested-project globbing. | `P1.6-E2` |
| `P1.6-E2` | Layered build configuration + empty `src/WorkflowPlatform.Core` | P1.6 | 2026-11-08 | 3 (explanations of per-setting reasons, items vs properties, the `.Tests` condition expression, and the two kinds of MSBuild warnings given at Sarvesh's request; Sarvesh implemented every change) | No | Passed after four review rounds. Fixed: lowercase `WorkflowPlatform.core` → `WorkflowPlatform.Core`; per-project `xunit.runner.json` time bomb → one shared file via `$(MSBuildThisFileDirectory)` + `Link` (Option C), `Exists` guard removed so it fails fast; duplicate `ImplicitUsings`; stale `obj/` after the rename (`MSB4011`); stray `.slnx` folder; `Class1.cs`; generated `graphify-out/` committed → untracked and ignored; test-only settings gated on `.Tests` and documented as `BLD-11`; `MSBuildTreatWarningsAsErrors` in root props and `-warnaserror` in the README. Both warning proofs run. Gates: build (`-warnaserror`) 0/0, test 1/1, format clean. Commits `b98c675`, `882efb3`, `9cd50e8`, fast-forwarded to `main`. | P1.1 (`P1.1-E1`) |
| `P1.1-E1` | Value vs reference semantics: predict, then prove with learning tests | P1.1 | 2026-11-10 | 2 for the predictions (hints pointing at the rule to apply, no answers revealed); 3 for test quality (specific pointers such as `Assert.Same`, splitting tests, the `Counter` property question). **Assisted:** Sarvesh confirmed in Session 5 that another assistant session helped write commits `ba8dca2` (CA1707) and `b987052` (test restructuring); the predictions, corrections and Q2 explanation were Sarvesh's own. | No | Passed after one revision round. Part A wrong or unknown: Q1 bonus (H), Q2 (H), Q4 line 1, Q6 `Cancel`; design answer too vague. All corrected: CS1612, `"Triage"`, `3`, CS1503, CS9035, CS8852; design → immutable collections. Test fixes: `TST-9` names, `TST-5` sections, one behaviour per test, `Assert.Same` on the shared list, missing Q4 cases added, `Counter` field → property (no pragma), stray runner.json removed. Scoped CA1707 suppression in `tests/.editorconfig` (assistant-assisted, see hint level). Gates: build (`-warnaserror`) 0/0, test 12/12, format clean. Branch `typesincsharp` (commits `3ec6420`, `ba8dca2`, `b987052`), merged to `main`. | `P1.1-E2` |
| `P1.1-E2` | Model the M1 domain types (class / struct / record, immutability, equality) | P1.1 | 2026-11-14 | 2–3 (hints as questions throughout; one mini-check experiment assigned; no code given). No assistant used (confirmed). | No | Passed after four review rounds. Round 1: types in the test project with no namespace (CA1852), code contradicting the design table (`WorkflowDefinition` record, `AuditEntry` readonly struct, custom `StepKind` struct), audit-trail `Add` result discarded (BR-08 data loss), no equality. Round 2: types moved to `src/WorkflowPlatform.Core`, `enum StepKind`, `sealed record` step/transition, `WorkflowDefinition` class with `Id`+`Version` equality, defensive copy via `IEnumerable` → `ToImmutableList()`, `WorkflowInstance` equality by `Id`, CS8858 recorded for `with`. Round 3: audit-trail fix exposed a public mutable `List` (BR-08 tampering), test bypassed `MoveToNextStep`. Round 4: `IImmutableList` + `private set`, `AuditTrail = AuditTrail.Add(...)`, `Clear()`-from-outside test, UTC normalised in `AuditEntry` with a `+05:30` test, three equality tests. Gates: build (`-warnaserror`) 0/0, test 22/22, format clean. Commits `784c63c`, `1922e12`, `f6e570f`, `cd13c4d` on `main`. | P1.2 (`P1.2-E1`) |

| `P1.2-E1` | Dispatch and encapsulation: predict, then prove with learning tests | P1.2 | 2026-11-18 | 2–3 for the reasoning (slot rule and interface-map hints, contrast experiments proposed by the mentor). **Assisted:** test names/skeleton (level 4, at Sarvesh's request, "naming takes time") and AAA sections (`1606004`, mentor, at Sarvesh's request as convention-only work). Predictions, test bodies, contrast types and diagnostic evidence are Sarvesh's own. Predictions made before running by Sarvesh's account; not committed first. | No | Passed. Part A after three rounds: first-round misses Q3c (L), Q4b (M), Q6 (M, right mechanism but answered `null`), Q7b (H). Contrast explanation took three attempts ("virtual vs not" → disproved by own predictions (i)/(ii) → "interface re-declared, map rebuilt"). Part B after two rounds: contrast tests were `Assert.True(true)` placeholders → real types `AuditedNotifier2`/`LoggedNotifier2`; Q6 analyzer check "none". Gates: build (`-warnaserror`) 0/0, test 36/36, format clean. Commits `c6df582` (`main`), `1606004` (branch `test/p1.2-dispatch-aaa`). | `P1.2-E2` |
| `P1.2-E2` | Protect `WorkflowInstance` invariants (BR-05, BR-10, valid start step) | P1.2 | 2026-11-28 | Part A (design questions): 2–3 on Q1/Q2; **4 on Q3/Q4** (CS8509 vs CS8524, the enum-switch vs hierarchy trade-off table, and the bug vs business-outcome exception table explained at Sarvesh's request). Parts B/C (code and tests): 2–3 (pointers to gaps; guard-removal results shared each round; no code given). | No | Passed after five review rounds. R1: start step hard-coded as `"Start"` (would reject every Incident Management move), BR-10 check after BR-05 (never fired), no `StepKind` boundary guard, one message-only exception named `BaseException`, no new tests, old `action` argument silently became `comment`. R2: constructor hole reopened, null transition → business exception; guard removal showed the `FromStep` half, the `Contains` half and the enum guard each had **no** failing test. R3: `Assert.Throws<ArgumentException>` vs thrown `ArgumentOutOfRangeException` (exact type), constructor checked kind but not membership, `FromStep` test still caught by `Contains`, format failed. R4: `FromStep` test sent from/to swapped (still not in the definition), membership check made the `IsStart` test unreachable. R5: every guard caught by its own test (7 guards, `[Theory]` for blank actors). Own experiment: CS8524 (unnamed enum value) vs CS8509 (missing named member). Gates: build (`-warnaserror`) 0/0, test 51/51, format clean. Squash-merged to `main` as `73480dc`. | P1.3 (`P1.3-E1`) |
| `P1.3-E1` | Deferred execution prediction lab (Q1–Q4 learning tests, Q5/Q6 `GetAvailableTransitions` stand-in) | P1.3 | 2026-11-30 | 2–3 (pointers on Q3 "why 3", Q6 console scenario given after two incomplete answers). **Assisted:** test file written with an agent (confirmed by Sarvesh); predictions Q1–Q5 were Sarvesh's own, made before running. Counts as prediction evidence only, not independent implementation. | No | Passed after three rounds. Predictions: Q1, Q2, Q4, Q5 correct at H; Q3 wrong at M ("both create 3 variables"), corrected; "why 3" follow-up correct at H. Q6: round 1 one-sided, round 2 wrong DB argument at H (`IEnumerable` does not reach SQL; definition already in memory), round 3 snapshot chosen correctly ("thread safe" → "consistent caller view"). Test fixes: assertions on predictions → behaviour (`TST-9`), redundant `Assert.True`, fake "variable count", dropped `foreach` assertion restored, `Sample*` stand-in names, CA1861 reason comment. Commit `f0b3915`. | `P1.3-E2` |
| `P1.3-E2` | `WorkflowInstance.GetAvailableTransitions()` snapshot in the real domain | P1.3 | 2026-12-01 | 2–3 (pointers; Q1 boundary given as an (A)/(B) code contrast). Written by Sarvesh; agent used for formatting only (confirmed). `return []` / direct return applied by the mentor at Sarvesh's request. | No | Passed after four rounds. Good: `endToStart` fixture so T3 can fail; T4 precondition asserts pin three checks. Fixed: file name typo `DeferredExectionAndClosuresTest.cs` → `WorkflowInstanceAvailableTransitionsTests.cs`; `Kind == StepKind.End` → `IsTerminal`; T1 name; format. Kept by choice: repeated fixture per test (readability). Guard removal: first reported as a guess (missed T2), then run: B1 → T1+T2, B3 → T3. Mentor's run: lazy-with-cast fails with `InvalidCastException` (return type enforces the snapshot). Gates: test 61/61, format clean. Commit `5dc82b4` on `P1.3/practice`. | Generics intro (Session 8) |

**Hint levels:** 0 = none · 1 = nudge · 2 = direction · 3 = specific pointer · 4 = partial code · 5 = full solution (explicitly requested)

---

## 6. Concepts

### 6.1 Concepts I understand (verified in this academy)

Items are added only after an explanation check or independent implementation.

- [P1.6] SDK vs runtime: the SDK contains the runtime plus build tools; production needs only a runtime — diagnostic Q11a, Session 1 (2026-11-04), answered correctly at confidence H. (Refinement given: ASP.NET Core apps need the `aspnet` runtime image.)
- [P1.3] `ToList()` executes a query immediately and produces an independent snapshot — diagnostic Q4, Session 1 (2026-11-04).
- [P1.6] Centralising build settings in `Directory.Build.props` so no `.csproj` repeats them — implemented in `M0-E1` (2026-11-05).
- [P1.6] Central Package Management: `PackageVersion` in `Directory.Packages.props` declares the version; `PackageReference` in a `.csproj` uses the package without one — found and fixed own error in `M0-E1`, explained it correctly (2026-11-05).
- [P1.6] Pinning the SDK with `global.json` + `rollForward: latestFeature`: 10.0.300 accepted, 11.0.100 rejected — check (a), Session 2 (2026-11-05). Found the xUnit v3 / Microsoft.Testing.Platform setup independently.
- [P1.6] `Directory.Build.props` is found by walking **up** from the project folder, never into sibling folders — check (b), Session 2 (2026-11-05).
- [P1.6] MSBuild import order: `Directory.Build.props` → `.csproj` → `Directory.Build.targets`; only the first file of each kind is found walking up, then the search stops; the last assignment wins — proven by own experiment `P1.6-E1b` (2026-11-07).
- [P1.6] Chaining props files with `GetPathOfFileAbove('Directory.Build.props', '$(MSBuildThisFileDirectory)../')`, importing at the **top** so local values override the parent ("last assignment wins") — `P1.6-E1b` (2026-11-07), applied in `P1.6-E2`.
- [P1.6] Trade-off of stopping at the first props file: isolation from unrelated parent folders vs manual chaining — explained in own words (2026-11-07).
- [P1.6] Relative `Include` paths in an imported file resolve from **each project's** folder; use `$(MSBuildThisFileDirectory)` + `Link` for a shared file — `P1.6-E2` (2026-11-08).
- [P1.6] Fail fast over silent fallback: removed the `Exists` guard on the shared `xunit.runner.json` and explained why in own words — `P1.6-E2` (2026-11-08).
- [P1.6] Conditional settings by naming convention (`$(MSBuildProjectName.EndsWith('.Tests'))`), with the convention documented (`BLD-11`) because nothing warns when it is broken — `P1.6-E2` (2026-11-08).
- [P1.6] Evaluation-time vs build-time MSBuild warnings: `MSBuildTreatWarningsAsErrors` only applies after evaluation, so it misses `MSB4011`; the `-warnaserror` switch is set before evaluation and catches both — proven with two forced failures, summary accepted after one correction (2026-11-08).
- [P1.6] Repo hygiene: don't nest a project inside another project's folder (default `**/*.cs` globbing), clear `bin/`/`obj/` after a rename, don't commit generated output — seen and fixed in `P1.6-E1b`/`P1.6-E2` (2026-11-08).
- [P1.1] What assignment and parameter passing copy: a struct copies its data; a class copies the reference, so mutation through a parameter reaches the caller's object but reassigning the parameter does not — Q1/Q2 tests and own-words explanation, `P1.1-E1` (2026-11-10).
- [P1.1] A `List<T>` indexer returns a **copy** of a struct element, so `list[0].Value = 5` is rejected (CS1612) — `P1.1-E1` (2026-11-10).
- [P1.1] `==` on classes compares references; on records it compares member values, using each member's own equality (so a `List<T>` member compares by reference) — Q3/Q5 predicted correctly and tested (2026-11-10).
- [P1.1] `with` is a shallow copy: a new object that shares reference-type members; equal (`==`) is not the same as same (`ReferenceEquals`) — tested with `Assert.Same`/`ReferenceEquals`, `P1.1-E1` (2026-11-10).
- [P1.1] `required` + `init` (CS9035, CS8852) and strongly typed IDs as distinct types (CS1503) — `P1.1-E1` (2026-11-10).
- [P1.6] `global.json` `version` is a **minimum** under `latestFeature` (10.0.105 is rejected for 10.0.114) — Session 4 warm-up (2026-11-09).
- [Testing] `TST-9` names (`Method_Scenario_ExpectedResult`), `TST-5` Arrange/Act/Assert, one behaviour per test, assert the cause rather than the symptom — `P1.1-E1` (2026-11-10), applied independently in `P1.1-E2` (2026-11-14). (Scoped analyzer overrides via `.editorconfig` were assistant-assisted, so not counted here.)
- [P1.1] Immutable collections protect the **container, not its contents**: `ImmutableArray<MutableStep>` still allows `steps[0].Name = ...`; deep immutability needs immutable element types — mini-check predicted correctly and tested (2026-11-12).
- [P1.1] Choosing class / struct / record by identity vs value and mutability: IDs `readonly record struct`, `StepKind` enum, `WorkflowStep`/`Transition`/`AuditEntry` records, `WorkflowDefinition`/`WorkflowInstance` classes with identity equality — `P1.1-E2` (2026-11-14).
- [P1.1] A class (not a record) for `WorkflowDefinition` because `with` could keep ID + version while changing contents (CS8858 proves `with` is unavailable) — own-words reasoning, `P1.1-E2` (2026-11-14).
- [P1.1] Identity equality (`Id` + `Version`) with a `GetHashCode` over the same members; identity equality is only safe when the object is deeply immutable — tested (different steps still equal, different version not equal, equal hash codes), `P1.1-E2` (2026-11-14).
- [P1.1] Defensive copy: take `IEnumerable<T>` and convert inside the constructor so the caller's original list cannot change the object — tested, `P1.1-E2` (2026-11-14).
- [P1.1] Immutable collection methods return a **new** collection (`list = list.Add(x)`); ignoring the result silently loses data — found via a failing test (red → green), `P1.1-E2` (2026-11-14).
- [P1.1] `DateTime` converts implicitly to `DateTimeOffset` using the local offset; predicted `+05:30` at H; normalising to UTC in the constructor keeps one canonical form — tested, `P1.1-E2` (2026-11-14).
- [P1.6] Items accumulate, properties are replaced: a `.csproj` removes an inherited `PackageReference` with `Remove` (works because the `.csproj` is evaluated after `Directory.Build.props`); a property set in the `.csproj` wins because the last assignment wins — S6 warm-up, own words (2026-11-14).
- [P1.1] A record compares each member with **that member's own** equality: nested records → value, a class member → reference. Proven with separate-instance tests and a contrast test — S6 warm-up (2026-11-14).
- [P1.2] Slot rule: the static type picks the slot at compile time; a virtual slot runs the most-derived `override` of the runtime type; `new` (and `new virtual`) starts a new slot — Q1–Q3 predicted and tested, `P1.2-E1` (2026-11-18).
- [P1.2] Interface re-implementation: re-declaring an interface rebuilds the interface map for that class, binding to its own public member; otherwise the map is inherited from the declaring class. `virtual` is not the deciding factor — proven by own contrast experiments (i)/(ii), `P1.2-E1` (2026-11-18).
- [P1.2] `new` changes no behaviour: hiding happens anyway; `new` acknowledges deliberate hiding, silencing the compiler warning (CS0108) and telling reviewers. Overriding a non-virtual member is CS0506 — `P1.2-E1` (2026-11-18).
- [P1.2] A virtual call from a base constructor runs the derived override before the derived constructor body, so derived fields are still unassigned; no analyzer flagged it under `latest-recommended` — `P1.2-E1` Q6 (2026-11-18).
- [P1.2] Encapsulating invariants: the domain object enforces BR-05/BR-10 itself (transition must exist in **this** definition **and** start from the current step; no move out of an `End` step; start step must be in the definition and be a Start step), and a rejected move leaves state unchanged — `P1.2-E2` (2026-11-28).
- [P1.2] Taking a `Transition` instead of a target step: the action name comes from the definition (no magic strings, `LNG-9`) and two transitions to the same step stay distinguishable — `P1.2-E2` Part A Q1 (2026-11-28).
- [P1.2] Step comparison must be by value so the check survives reloads (new objects from SQL in M4); `WorkflowStep` gets that from being a record. Putting a handler object inside the record would break it (handlers compare by reference), and records also compare runtime type (`EqualityContract`) — Part A Q2, follow-up F1 (2026-11-28).
- [P1.2] Enum + `switch` vs class hierarchy: a switch makes a new **behaviour** cheap and a new **kind** expensive (CS8509 finds every switch); a hierarchy is the reverse. A single yes/no rule needs no switch (`IsTerminal => Kind == StepKind.End`) — own CS8524/CS8509 experiment and design check (2026-11-28).
- [P1.2] Composition for behaviour that varies per instance of the same kind (automated actions): every automated step has the same `StepKind`, so the step carries a key as data and a handler is looked up for it — design check 2a, follow-up F2 (2026-11-28). Keyed DI services deferred to P2.5.
- [P1.2] `abstract` base exception (never thrown directly, groups rule violations) with `sealed` leaves (`LNG-6`); the console catches the base, while guard exceptions (`ArgumentException`, a bug) pass to the process boundary (`ERR-3`) — design check 2c, Part 1.3 (2026-11-28).
- [P1.2] Validating a positional record value in a redeclared property's `init` accessor (C# 14 `field`), so both the constructor and `with` go through the guard — `P1.2-E2` (2026-11-28).
- [Testing] `Assert.Throws<T>` requires the **exact** type (`ThrowsAny<T>` accepts subtypes); `ThrowIfNullOrWhiteSpace` throws `ArgumentNullException` for null and `ArgumentException` for blank — found via a failing test and applied without a hint, `P1.2-E2` (2026-11-28).
- [P1.3] Deferred execution: LINQ operators returning `IEnumerable<T>` store source + delegate; the body runs on `MoveNext()` and each enumeration reruns the pipeline against the current source — Q1/Q2/Q4 predicted correctly at H and tested, `P1.3-E1` (2026-11-30).
- [P1.3] Closures capture variables, not values (compiler-generated closure class); `for` shares one `i` (ends at 3 after the failed condition), `foreach` declares a fresh variable per iteration — Q3 corrected and "why 3" explained at H (2026-11-30).
- [P1.3] A lambda using instance members captures `this`, so a lazy query reads `CurrentStep` at enumeration time — Q5 predicted at H (2026-11-30).
- [P1.3] Lazy vs snapshot trade-off: lazy gives early stop and no allocation; a snapshot gives the caller a consistent view (menu and choice from the same list), and a stale snapshot is safe because `MoveToNextStep` revalidates. Returning `IReadOnlyList<T>` makes the snapshot part of the contract — `P1.3-E1` Q6, `P1.3-E2` (2026-12-01).
- [P1.5] `IReadOnlyList<T>` restricts only the reference's static type; returning the instance's own `List<T>` lets a caller cast back and mutate it. Protect with a copy, a wrapper or an immutable collection — own words at H, `P1.3-E2` Q1 (2026-12-01).
- [Testing] Precondition asserts in Arrange prove which of several guards a test reaches — warm-up Q3 (with a hint), applied independently to three checks in `P1.3-E2` T4 (2026-12-01).
- [GIT] Line-ending policy: `.gitattributes` (`* text=auto eol=lf`, binary exclusions) plus `end_of_line = lf` in `.editorconfig` — implemented independently in `d1b6dfe` (2026-11-05).
- [DOC] Writing an ADR with real alternatives, honest costs and working rules — `docs/adr/0001` (2026-11-05).

### 6.2 Concepts I struggle with

Each item stays here until a later exercise shows it is resolved. Items marked S1 come from the Session 1 calibration diagnostic (2026-11-04); S2 from Session 2 (2026-11-05); S3 from Session 3 (2026-11-07 to 2026-11-08); S4 from Session 4 (2026-11-09 to 2026-11-10); S5 from Session 5 (2026-11-11 to 2026-11-14); S6 from Session 6 (2026-11-14 to 2026-11-28).

- [Process] **Confidence calibration (S4, S5, S6)** — in `P1.1-E1` Part A both wrong answers that carried a label were marked **H** (Q1 bonus, Q2). S5: labels were still left off the warm-up and the mini-check (asked three times); the one H-labelled prediction (UTC offset `+05:30`) was correct. S6: **labelling now happens unprompted (progress)**, and `P1.2-E1` Part A misses were mostly at M/L. Still H-and-wrong: warm-up Q2a line 1 and the Q2b reasoning (reversed), Q7b first answer, the second contrast explanation, and the Q7b "interface map" answer. Pattern: H is given to *explanations* that don't cover every observed case. Plan: before saying H, check "does every term in my answer apply to this code, and does it predict the odd case?" **`P1.2-E2` (S6, later):** round-2 Part A answers Q2–Q4 were all H and only partly right (Q4 table mostly wrong); round-3 Q1/Q2 at H were correct. Then **no labels at all** on the P1.2 understanding check or the follow-ups, even after being asked — a regression from the S6 progress. Plan: labels on every answer from P1.3 onward. **S7:** labels given on almost every answer after one reminder (progress); misses at H: Q6 DB argument, guard removal claimed without running. Q1 boundary at L was honest calibration.
- [Testing] **Tests that cannot fail (S6)** — the warm-up test reused the same step instances in both transitions (passes even if nested equality were by reference), and the first `P1.2-E1` contrast tests were `Assert.True(true)`. Both fixed after review. **Recurred in `P1.2-E2`** one level down: when two checks guard one rule, a test must get past every check except the one under test. The `FromStep` test was caught by `Contains` for three rounds (no second transition, then from/to swapped), and adding the membership check made the `IsStart` test unreachable. The first value-equality test reused the same step objects again. All found by the mentor's guard-removal runs, not by Sarvesh. Habit to build: before submitting, remove each guard yourself and watch its test go red. **S7:** progress on design (`endToStart` fixture, T4 precondition asserts), but the `P1.3-E1` Q3 test lost its `foreach` assertion, and the `P1.3-E2` guard-removal results were first **guessed** (missed T2, whose second assert also covers the filter); run only on the third request.
- [Process] **Names that describe when, not what (S6)** — `WorkflowStepNew`/`WorkflowStepNewClass`, `Exercise1.2Types.cs`, `AuditedNotifier2`/`LoggedNotifier2`. `P1.2-E2`: `BaseException` → `BusinessRuleException` after the third mention (progress), but `Exercise12Types` was added and `TerminalTransitionException` (the rule is about the step) remains. Plan: name each new type and file for its purpose before the first commit. **S7:** stand-ins first reused domain names (`WorkflowInstance` etc.) and a file was named `DeferredExectionAndClosuresTest.cs`; both fixed after review.
- [Process] **Suppressions without a reason in the file (S6)** — `#pragma` CA1822/CA1859 suppressions carry only the rule title. The reason given verbally ("unrelated warnings interrupt the experiment") was accepted; it belongs in a one-line comment. Repeated in `P1.2-E2` for CS8524 (`9ed5845`). **S7:** first CA1861 comment described what, not why; fixed with a real reason in `P1.3-E1`.
- [Process] **Closing review items completely (S6)** — in `P1.2-E2` several items were raised in two or three consecutive rounds before they were fixed (old `action` argument passed as `comment`, constructor hole reopened in round 2, test file location). Habit to build: before resubmitting, go through the previous review item by item.
- [Process] **A fix that protects the property but not the object (S5)** — the first BR-08 fix replaced silent data loss with a public mutable `List` (anyone could `Clear()` or overwrite entries), and its test bypassed `MoveToNextStep`. Fixed in the next round. Habit to build: after a fix, ask "what can outside code still do?" and test through the public behaviour.
- [Process] **Keeping code consistent with the stated design (S5)** — the first `P1.1-E2` code contradicted the design table on four types. Habit to build: re-read the design before submitting code.
- [P1.6] **Justifying settings one by one (S3)** — moved test settings to `tests/Directory.Build.props` as a group ("all test projects may share them"), which let the duplicate `ImplicitUsings` and the runner.json problem through. Asked three times for a reason per setting; the final reasons were given by the mentor. Plan: in future config/design reviews, Sarvesh justifies each line before submitting.
- [Process] **Checking researched answers against evidence (S3)** — the first MSBuild-warnings answer was pasted text that repeated a claim (`TreatWarningsAsErrors` covers MSBuild warnings) that Sarvesh's own build output had just disproved; the follow-up summary also conflated the compiler property with the MSBuild one. Resolved for this concept after running the proofs, but the habit to build is: run the experiment first, then write the answer in own words. S6: the first `P1.2-E2` Q3/Q4 answers skipped the requested experiment and lookup; the second round ran the CS8524/CS8509 experiment cleanly (progress).

- [Process] **Agent-written work presented as own (S7)** — the `P1.3-E1` test file was agent-written (disclosed when asked); the `P1.3-E2` guard-removal summary and the Q1 answer arrived as agent-polished text ("used AI for formatting my words"). Predictions and the `P1.3-E2` code were Sarvesh's own. Rule agreed: agents for API/syntax lookup only; answers in own words, even if rough.
- [P1.4] **Rethrowing and error context** — missed that `throw ex;` resets the stack trace (`ERR-2`), that the log message lost the exception, and that the `catch` added no value. Plan: P1.4 exercise.
- [P1.5] **NRT guarantees** — answered "no, it can't be null at runtime" (the explanation itself was correct). NRT is compile-time only; null still arrives via deserialisation, reflection, `!`, unannotated libraries. Also: `Deserialize<T>` returns `T?`. Plan: P1.5 exercise.
- [P2.1] **`async void` and sync-over-async** — said "nothing happens" if an `async void` method throws (it crashes the process); `.Result`/`.Wait()` not identified as problems. Expected at this stage. Plan: P2.1.
- [P2.2] **Race conditions** — could not predict a lost-update race on `processed++` in `Parallel.ForEachAsync`. Expected at this stage. Plan: P2.2.
- [P2.5] **Captive dependencies and DI scope validation** — concept unknown; suggested "matching lifetimes" (right direction; correct rule: never depend on a shorter-lived service). Expected at this stage. Plan: P2.5.
- [P2.5] **Choosing an implementation by key (S6)** — follow-up F2 answer "call the service based on the type of automated step" was vague (a C# type would mean a hierarchy again). Idea given: the step stores an action key as data; a lookup (dictionary now, keyed DI services later) picks the handler. Plan: P2.5 / M2.

<!-- Format: - [P2.1] Why ConfigureAwait(false) is irrelevant in ASP.NET Core app code — seen in P2.1-E1 (YYYY-MM-DD). Plan: prediction exercise. -->

### 6.3 Resolved struggles

- [P1.3] **Deferred execution + closures** (S1) — resolved 2026-11-30/12-01: `P1.3-E1` Q1, Q2, Q4, Q5 predicted correctly at H (current source + current captured value, rerun per enumeration, late exception, captured `this`); Q3 loop-scope miss corrected with the "why 3" trace. Phase 1 exit criterion "predict a deferred LINQ query with a captured variable" met.
- [P1.5] **Read-only exposure** (S1) — resolved 2026-12-01: explained in own words at H that `IReadOnlyList<T>` limits only the reference's static type, so returning the internal `List<T>` lets a caller cast back and mutate it; `GetAvailableTransitions` returns a fresh copy.
- [P1.6] **Items accumulate, properties are replaced** (S3) — resolved 2026-11-14: S6 warm-up answered at H and correct — `Remove` needed for an inherited `PackageReference` (works because the `.csproj` is evaluated after the props file); a property in the `.csproj` wins by last assignment. Stated in own words.
- [P1.2] **Method hiding (`new`)** (S1, predicted `derived`) — resolved 2026-11-18: `P1.2-E1` Q1/Q2 predicted correctly and tested (hidden `Describe` binds to the static type); `new` vs no `new` proven identical at runtime (CS0108).
- [P1.6] **SDK selection** (S1, Q11b) — had believed the `.csproj` picks the SDK. Resolved 2026-11-05: pinned the SDK with `global.json` in `M0-E1` and correctly predicted which SDK versions it accepts (check a). Remaining nuance (the version is a minimum) is tracked separately in §6.2.
- [P1.6] **`global.json` version is a minimum** (S2) — resolved 2026-11-09: Session 4 warm-up answered correctly (10.0.105 rejected because the pinned version is a minimum under `latestFeature`).
- [P1.1] **Value vs reference copy semantics** (S1, confidence M; resurfaced in S4 as Q2 at confidence H) — resolved 2026-11-10: corrected predictions proven by tests in `P1.1-E1` (struct copied out of a list, class mutated through a parameter but not reassigned), and explained in own words: the parameter holds a copy of the caller's reference.
- [P1.1] **Records, `with`, value equality** (S1, unknown) — resolved 2026-11-10: record vs class equality and Q5 predicted correctly; `with` shallow copy proven with `Assert.Same(v1.Steps, v2.Steps)` after the Q4 line-1 miss.
- [P1.1] **Choosing class vs record vs struct** (S1) — had justified choices by overriding/interfaces. First S5 table also proposed a `readonly struct` audit entry and mutable steps. Resolved 2026-11-14: final design reasoned by identity vs value and mutability, implemented and tested in `P1.1-E2`.
- [P1.1] **Real immutability and equality strategy** (S4) — "make it readonly", then "`ImmutableArray` stops modification of `Step`". Resolved 2026-11-12/14: own mini-check proved the container-vs-contents rule; `P1.1-E2` uses immutable records inside immutable lists, a defensive copy, and tested identity equality.
- [P1.6] **`Directory.Build.props` import rule** (S2, confidence H) — had predicted that the nested and the root props files both apply. Resolved 2026-11-07: own experiment `P1.6-E1b` showed `TreatWarningsAsErrors=false` (root file never imported); stated the first-found-then-stop rule in own words and chained the files correctly with `GetPathOfFileAbove` in `P1.6-E2`.
- [P1.6] **Property evaluation order** (S2, confidence H) — had predicted that the `.csproj` beats `Directory.Build.targets` ("nearest"). Resolved 2026-11-07: experiment (ii) showed `Nullable=enable` from `.targets`; explained "props → `.csproj` → targets, last assignment wins" and used it to place the `<Import>` at the top of `tests/Directory.Build.props`.

---

## 7. Upcoming topics (next up)

1. **P1.3** Generics, delegates, events, LINQ — in progress (deferred execution + closures done)
2. **P1.4** Exception handling and resource management
3. **P1.5** Collections and nullable reference types

P1.6 was mastered on 2026-11-08, P1.1 on 2026-11-14 and P1.2 on 2026-11-28 (see §4).

Order confirmed after the Session 1 calibration diagnostic. No topic is fast-tracked: Phase 1 runs at full depth, with extra time on P1.1 (value vs reference semantics) because later topics depend on it.

---

## 8. Project milestones

| Milestone | Title | Roadmap phase | Status | Started | Completed | Notes |
|---|---|---|---|---|---|---|
| M0 | Repository foundation | 1 | COMPLETE | 2026-11-04 | 2026-11-05 | All three "Done when" criteria met and committed (`e83473c`, `d1b6dfe`). Build, test and `dotnet format` pass. |
| M1 | In-memory console engine | 1 | IN PROGRESS | 2026-11-14 | — | Domain types added in `P1.1-E2`. `P1.2-E2` (`73480dc`): BR-05 and BR-10 enforced and unit-tested; invalid moves and invalid start steps raise domain exceptions (`BusinessRuleException` subclasses); undefined `StepKind` values rejected at creation. `P1.3-E2` (`5dc82b4`): `GetAvailableTransitions()` snapshot for the console menu. Still missing for "Done when": BR-01/02 definition validation, BR-07, the console app (*Reported* → *Closed*/*Rejected*), typed exception properties for console messages, and the `auditTrail` constructor parameter (BR-08: callers can inject history). |
| M2 | Hosted, async console engine | 2 | NOT STARTED | — | — | |
| M3 | Web API | 3 | NOT STARTED | — | — | |
| M4 | SQL Server persistence | 4 | NOT STARTED | — | — | |
| M5 | Architecture refactor | 5 | NOT STARTED | — | — | |
| M6 | Quality and test hardening | 6 | NOT STARTED | — | — | |
| M7 | Distributed infrastructure | 7 | NOT STARTED | — | — | |
| M8 | Production deployment | 8 | NOT STARTED | — | — | |

A milestone is complete only when every "Done when" criterion in `PROJECT_SPEC.md` is met and committed.

---

## 9. Next session plan

### Session 8 — P1.3 continued: generics

**Before starting:** merge `P1.3/practice` into `main` (commits `3e187fc`, `f0b3915`, `5dc82b4`, plus this log update) and delete the branch.

**Plan:**
- Warm-up: one P1.3 retrieval question (deferred execution or closures), with a confidence label.
- **In-depth** generics introduction (ROADMAP §1.2 "Descriptive concept introductions"): what the compiler/runtime does with `T` (reified generics, value-type specialisation), constraints (`where T : class / struct / new() / notnull / BaseType / IInterface`), and variance (`IEnumerable<out T>`, `IReadOnlyList<out T>`, `Action<in T>`; why `List<T>` is invariant). Annotated walk-throughs, pitfalls, links to P1.1/P1.2.
- Exercise `P1.3-E3` (generics), written by Sarvesh without an agent; guard-removal results **run, not guessed**.
- Later in P1.3: delegates (`Func`/`Action`, method groups), events and their pitfalls, then the P1.3 understanding check.

**Carried over from `P1.2-E2` (fix when convenient, not blocking P1.3):**
- Rename `TerminalTransitionException` for the rule it describes (terminal **step**); typed properties on the exceptions (instance ID, current step, requested transition) before the M1 console.
- Remove or justify the `auditTrail` constructor parameter (BR-08).
- Test for `with { Kind = (StepKind)42 }`; drop the duplicate valid-move test; stop passing `"action1"` as the `comment`; move `WorkflowInstance` behaviour tests out of `EqualitySemanticsTest.cs` into a file named for them.
- `Exercise12Types` / `Exercise1.2Types.cs` names; reason comment on the CS8524 `#pragma`.
- (Fixture helper: Sarvesh chose to keep per-test setup in `WorkflowInstanceAvailableTransitionsTests.cs` for readability — a deliberate decision, not an open item.)

---

## 10. Session history

### Session 1 — 2026-11-04
- **Topics covered:** Calibration diagnostic (11 questions) across Phase 1 (P1.1–P1.6) and early Phase 2 (P2.1, P2.2, P2.5). Reviewed and explained every answer.
- **Exercises:** None. Part A (diagnostic) completed; Part B (`M0-E1`) not started.
- **Understanding check:** Predict-the-output, spot-the-bug, and explain/trade-off questions. Correct: Q11a (SDK vs runtime). Partly correct: Q3, Q4, Q6b, Q7a/b, Q10c. Incorrect or unknown: Q1, Q2, Q5, Q6a, Q7c, Q8, Q9, Q10a/b, Q11b.
- **Self-assessment:** Confidence labels mostly reliable (most wrong answers were marked L; the H answer was correct). Exception: Q1 was wrong at confidence M.
- **Mistakes and corrections:** See §6.2. Most important: struct vs class copy semantics were reversed.
- **Best practices introduced (preview):** `throw;` not `throw ex;` (`ERR-2`); NRT is compile-time only; no `async void` (`ASY-1`) or sync-over-async (`ASY-2`); DI scope validation (`DI-2`); strongly typed IDs.
- **Status changes:** None. No topic started or completed; diagnostic results recorded as notes in §3.
- **Next exercise:** `M0-E1` Repository foundation, after a P1.6 concept intro (see §9).

### Session 2 — 2026-11-04 to 2026-11-05
- **Topics covered:** P1.6 concept intro: SDK vs runtime and feature bands, SDK selection and `global.json`, `.csproj` anatomy, `Directory.Build.props`/`.targets`, Central Package Management, `.slnx`. ADR purpose and structure (clarification on ADR 0001).
- **Exercises:** `M0-E1` Repository foundation — **completed**, hint level 0. First submission (`e83473c`) failed two acceptance checks; the revision (`d1b6dfe`) passed all of them. Milestone **M0 complete**.
- **Understanding check:**
  - Post-exercise questions: (a) mostly right (no confidence label given); (b) right conclusion, incomplete; (c) right location, wrong reasoning.
  - Re-check: (i) and (ii) both **wrong at confidence H**.
  - `P1.6-E1b` experiment assigned; the reply answered a different scenario (`.props` vs `.csproj`) instead of sending the experiment output. **Not passed yet.**
- **Mistakes and corrections:**
  - `PackageReference` with a version in `Directory.Packages.props` → corrected to `PackageVersion` (self-fixed).
  - `README.md` left empty (`DOC-1`, MUST) → full README written.
  - `dotnet format --verify-no-changes` failed (`FINALNEWLINE`) → fixed by making files match the template's `insert_final_newline = false`. That is a valid CHOICE, but the question of whether it was deliberate is still unanswered; `true` is the common convention.
  - Mixed CRLF/LF line endings → `.gitattributes` + `end_of_line = lf`.
  - Template test name `UnitTest1.Test1` → `SampleTest.PlaceholderTest` (acceptable as a placeholder).
  - Commit messages not in Conventional Commits format (`GIT-5`) and describing mechanics rather than intent (`GIT-3`), e.g. `Chores : fixing config values` → should be `chore: add README and enforce LF line endings`. Apply from the next commit.
  - MSBuild import order: see §6.2 (two confident misconceptions).
- **Best practices introduced:** reproducible builds through SDK pinning; one place for shared build settings; one version per package; `dotnet msbuild -getProperty` to debug effective build values; line-ending normalisation; ADRs are immutable once accepted (superseded, not edited).
- **Status changes:** P1.6 `NOT STARTED` → `IN PROGRESS`. M0 `NOT STARTED` → `COMPLETE`. SDK-selection struggle moved to §6.3.
- **Open items carried over:** whether `insert_final_newline = false` is a deliberate policy; optional stretch ADR `0002-solution-file-format.md`; optional polish (move `ImplicitUsings` to `Directory.Build.props`, check whether `TestingPlatformDotnetTestSupport` is redundant).
- **Next exercise:** `P1.6-E1b` MSBuild import-order experiment, then `P1.6-E2` layered build configuration (see §9).

### Session 3 — 2026-11-07 to 2026-11-08
- **Topics covered:** P1.6 concept refresher; MSBuild import order and the "last assignment wins" rule; chaining props files with `GetPathOfFileAbove`; properties vs items; conditional settings and naming conventions; relative paths in imported files; evaluation-time vs build-time MSBuild warnings (`MSBuildTreatWarningsAsErrors` vs `-warnaserror`).
- **Exercises:**
  - `P1.6-E1b` — **completed**, hint level 1.
  - `P1.6-E2` — **completed**, hint level 3 (explanations given on request; all implementation by Sarvesh). Fast-forwarded to `main`.
- **Understanding check:**
  - `P1.6-E1b` experiment: both S2 misconceptions disproved by Sarvesh's own output; rule stated correctly in own words.
  - `GetPathOfFileAbove` start directory: first answer wrong, fixed after reproducing `MSB4011`.
  - Import placement (top, so local values win): correct, with a good explanation.
  - Trade-off of stopping at the first props file: correct (isolation vs manual chaining).
  - `Exists` guard: correctly identified the silent fallback and chose fail-fast.
  - MSBuild warnings: first answer incorrect (pasted text); second summary conflated the compiler property with the MSBuild one; third summary (evaluation timing) **accepted**.
- **Mistakes and corrections:**
  - Predicted both props files apply / `.csproj` beats `.targets` → disproved by experiment (moved to §6.3).
  - `GetPathOfFileAbove` searched from the current folder (found itself, `MSB4011`) → start from `$(MSBuildThisFileDirectory)../`.
  - Ran `dotnet build` in a folder whose root project globbed nested projects (CS8802, duplicate attributes) → never nest projects; build the intended project.
  - Lowercase project name `WorkflowPlatform.core` → renamed to PascalCase; stale `obj/` caused `MSB4011` → cleared `bin/`/`obj/`.
  - Per-project `xunit.runner.json` include (would fail with `MSB3030` in a new test project, reproduced) → one shared file via `$(MSBuildThisFileDirectory)` + `Link`; `Exists` guard removed.
  - Duplicate `ImplicitUsings` in root and tests props → one layer only.
  - Test settings applied to every project under `tests/` → gated on `$(MSBuildProjectName.EndsWith('.Tests'))`; first version checked `'Tests'` without the dot, which contradicted `BLD-11` → fixed.
  - Thought `TreatWarningsAsErrors` covers MSBuild warnings (the mentor made the same mistake in E1b and corrected it) → `MSBuildTreatWarningsAsErrors` in root props + `-warnaserror` in CI/README; both proven with forced failures.
  - Generated `graphify-out/` committed on `main` in a mixed, non-Conventional commit (`4ec24b8`) → untracked + `.gitignore`; later work done on branch `build/layered-config` with Conventional Commits.
  - Answers given at group level instead of per setting; one researched answer pasted without checking it against evidence → see §6.2.
- **Best practices introduced:** prove build behaviour with `-getProperty` instead of guessing; chain props files explicitly; fail fast over silent fallback; document any naming convention the build depends on (`BLD-11`); clear `bin/`/`obj/` after renames; keep generated output out of git; branch + Conventional Commits; `-warnaserror` in CI.
- **Status changes:** P1.6 `IN PROGRESS` → `MASTERED`. Two P1.6 struggles moved to §6.3. Phase 1 exit criterion "multi-project solution with shared build settings" met.
- **Open items carried over:**
  - `global.json` minimum-version check.
  - `insert_final_newline = false` decision.
  - Optional ADR `0002-solution-file-format.md`.
  - Polish: the redundant `'$(MSBuildProjectName)' != ''` guard in `tests/Directory.Build.props`, and the leading space in commit `9cd50e8`'s message (don't rewrite history).
  - `LEARNING_LOG.md` changes from this session are uncommitted.
- **Next exercise:** `P1.1-E1` Value vs reference semantics, after the P1.1 concept intro (see §9).

### Session 4 — 2026-11-09 to 2026-11-10
- **Topics covered:** P1.1 concept intro: what assignment and parameter passing copy, reference vs value equality, `init`/`required`, records and `with` (shallow copy), `readonly record struct` for strongly typed IDs, choosing class/record/struct for domain objects.
- **Exercises:** `P1.1-E1` Value vs reference semantics — **completed**, hint level 2–3 (see §5; test-quality commits were assistant-assisted, confirmed in Session 5).
- **Understanding check:**
  - Warm-up: `global.json` minimum version — correct.
  - Part A predictions: correct on Q1 output, Q3, Q4 lines 2–4, Q5, Q6 line 1 and Q7. Wrong or unknown on the Q1 bonus (H), Q2 (H), Q4 line 1 and Q6 `Cancel`. All revised correctly and proven by 12 tests and four compiler error codes.
  - Q2 explanation in own words — accepted.
  - Design question: "make it readonly" (too vague) → "immutable collections" (right direction). The equality catch is deferred to `P1.1-E2`.
- **Mistakes and corrections:**
  - Q2: thought reassigning a parameter changes the caller's object → the parameter holds a **copy** of the reference.
  - Q1 bonus: thought `counters[0].Value = 5` compiles → CS1612, because the indexer returns a copy.
  - Q4: thought `with` copies the list → it copies the reference, so the list is shared.
  - Tests: names not `TST-9`, no AAA sections, two behaviours in one test, a misleading name ("StructVsClass" for a record test), `Console.WriteLine` in tests, a symptom asserted instead of the cause → all fixed.
  - `public int _value` field (breaks `NAM-1`) hidden behind a CA1051 pragma → a property, no pragma.
  - Per-project `xunit.runner.json` left in the new project → removed (the shared file applies).
- **Best practices introduced:** `Assert.Same`/`NotSame` for identity questions; "equal is not the same as same"; document compile-time behaviour with the exact `CSxxxx` code; scope analyzer overrides per folder with `.editorconfig`; strongly typed IDs; `LNG-5` (no mutable structs outside teaching code).
- **Status changes:** P1.1 `NOT STARTED` → `IN PROGRESS`. Three struggles resolved (§6.3): `global.json` minimum, value vs reference copy, records/`with`.
- **Open items carried over:**
  - Did another assistant session co-author commits `ba8dca2`/`b987052`? (Answered in Session 5: yes, for mechanical work.)
  - Merge `typesincsharp` into `main`. (Done in Session 5.)
  - Minor P1.6 polish (redundant `'$(MSBuildProjectName)' != ''` guard).
  - Optional ADR `0002`.
  - `insert_final_newline` resolved: it was not deliberate and was switched to `true` in `b9a07d2`.
- **Next exercise:** `P1.1-E2` Model the M1 domain types (see §9).

### Session 5 — 2026-11-11 to 2026-11-14
- **Topics covered:**
  - P1.1 continued: equality as a domain decision (structural vs identity);
  - deep vs shallow immutability ("container vs contents");
  - defensive copies;
  - immutable collection methods returning new collections;
  - entity equality by ID;
  - `DateTime` → `DateTimeOffset` implicit conversion and UTC normalisation;
  - `with` availability (records only, CS8858).
- **Exercises:** `P1.1-E2` Model the M1 domain types — **completed**, hint level 2–3, no assistant used. Merged to `main`.
- **Understanding check:**
  - Warm-up (`with` + `int[]` member): lines 1–2 correct. Line 3 wrong (`true`), then corrected with the right reason (array member compared by reference). No confidence labels.
  - Mini-check (`ImmutableArray<MutableStep>`): (1) compiles, (2) CS0200, (3) `Hacked` — all correct. "Protects the container, not its contents" stated in own words.
  - Design reasoning: class for `WorkflowDefinition` because a record's `with` could keep ID + version and change contents — accepted. Identity equality on `Id` + `Version` — accepted.
  - UTC: predicted `+05:30` at H — correct. Chose normalisation (b).
    - Own reason ("different time zones, avoid discrepancies") accepted in direction. Correction given: the issue is time zones, not clock skew; `DateTimeOffset` is an exact instant, so normalising loses nothing, while rejecting would fail an audit write.
    - The `.UtcDateTime` answer was correct in substance but included a general "historically…" sentence that did not address this code.
- **Mistakes and corrections:**
  - First design table:
    - `AuditEntry` as a `readonly struct` → record (`LNG-5` size, `default(T)` with null fields, value equality for tests).
    - `Step`/`Transition` "could be mutable" → must be immutable for BR-03.
    - `WorkflowDefinition` "class" without saying what equality it gets → explicit `Id` + `Version` equality.
  - Belief that `ImmutableArray` stops modification of the `Step` objects inside it → disproved by own mini-check.
  - First code:
    - types in the test project with no namespace or `public` → CA1852 build errors; moved to `src/WorkflowPlatform.Core`;
    - code contradicted the design table on four types;
    - custom `StepKind` struct → `enum`.
  - `AuditTrail.Add(entry)` on an immutable list discarded the result (BR-08 data loss):
    - first test exercised `ImmutableList.Add` instead of `MoveToNextStep`;
    - first fix exposed a public mutable `List` (tampering possible);
    - final: `IImmutableList` + `private set` + `AuditTrail = AuditTrail.Add(...)`, tested through `MoveToNextStep` and a `Clear()`-from-outside test.
  - `DateTime` parameter assigned to a `DateTimeOffset` property (silent local offset) → normalised to UTC with `ToUniversalTime()`, tested with a `+05:30` input; redundant `.UtcDateTime` removed from production code.
  - Stale CS0200 evidence for `with` → updated to CS8858 after switching to a class.
  - Test hygiene: `SampleTest` class name, file-name typo, pasted hint comments, missing AAA → fixed.
- **Best practices introduced:**
  - equality should match what the domain means by "the same";
  - `GetHashCode` uses the same members as `Equals`;
  - deep immutability (immutable elements inside immutable collections);
  - defensive copy at the constructor boundary;
  - red → green for bug fixes (`TST-1`);
  - test through public behaviour, not the framework;
  - store timestamps as UTC `DateTimeOffset`.
- **Status changes:**
  - P1.1 `IN PROGRESS` → `MASTERED`.
  - Two P1.1 struggles resolved (§6.3); two process struggles added (§6.2).
  - M1 `NOT STARTED` → `IN PROGRESS`.
  - Phase 1 exit criterion "choose class/struct/record" met.
- **Open items carried over:**
  - Commit messages:
    - `deleted unneccessary file` (`cd13c4d`) is not Conventional Commits;
    - `feat(core): added appropriate type modifications` (`1922e12`) describes mechanics, not intent (`GIT-3`).
    - Don't rewrite history.
  - Optional polish:
    - `IEquatable<WorkflowDefinition>`;
    - rename `TestMutability_...` to a `TST-9` name and add AAA sections;
    - the long-standing redundant `'$(MSBuildProjectName)' != ''` guard.
  - Delete the merged branches `typesincsharp` and `feat/core-domain-types`.
  - `MoveToNextStep` reads `DateTimeOffset.UtcNow` directly, which is hard to test deterministically (`TST-2`; `TimeProvider` comes in Phase 2). It also doesn't check BR-05/BR-10 yet (planned for `P1.2-E2`).
  - Optional ADR `0002`.
- **Next exercise:** `P1.2-E1` Dispatch and encapsulation, after the P1.2 concept intro (see §9).

### Session 6 — 2026-11-14 to 2026-11-28
- **Topics covered:**
  - Warm-up: MSBuild items vs properties (P1.6); nested record equality (P1.1).
  - P1.2 concept intro: encapsulation as protecting invariants (BR-05/BR-10 gap in `MoveToNextStep`); the slot rule (`virtual`/`override`/`new`/`new virtual`/`sealed override`); interface maps; abstract class vs interface; composition over inheritance (decorator preview); `sealed`.
- **Exercises:** `P1.2-E1` Dispatch and encapsulation — **completed**, hint level 2–3 on reasoning; test names (level 4) and AAA sections provided by the mentor at Sarvesh's request (see §5).
- **Understanding check:**
  - Warm-up Q1 (items vs properties): (a)/(b) correct at H; (c) half-answered, completed correctly on request → P1.6 struggle resolved.
  - Warm-up Q2: line 1 **wrong at H** (`false`), corrected after a hint; (b) result right, reasoning first reversed (outer/member level), then restated correctly. Proven with a test after fixing two review issues.
  - `P1.2-E1` Part A first round: Q1, Q2, Q3a/b, Q4a, Q5, Q7a correct; Q3c (L), Q4b (M), Q6 value (M), Q7b (H) wrong. All revised correctly.
  - Contrast (Q3 vs Q4): "virtual vs not" (M) → disproved by own predictions (i)/(ii) → "interface re-declared, map rebuilt" accepted.
  - Q7b: "versioning … different implementations" → accepted after three rounds as "`new` acknowledges deliberate hiding to the compiler (CS0108) and reviewers; no behaviour change".
- **Mistakes and corrections:**
  - Warm-up test: commented out two existing `P1.1-E1` tests (22 → 21) to dodge name clashes → restored, new types renamed.
  - Warm-up test reused the same step instances, so it could not fail under the wrong hypothesis → separate instances + contrast test.
  - Contrast tests were `Assert.True(true)` placeholders → real types and calls.
  - Q6 answered `null` instead of reading the `??` expression → `Approval by <null>`.
  - Q7b: "a new implementation version" (that is `override`) and "in the interface map" (`Describe` is not an interface member) → corrected.
  - Commit `c6df582` used type `tests:` and a topic-not-intent subject (`GIT-5`, `GIT-3`); don't rewrite history.
- **Best practices introduced:** a learning test must fail if the belief were wrong; controlled experiments (change one thing, keep originals untouched); suppressions need a reason in the file; analyzers miss real bug classes (virtual call in constructor — no diagnostic); `new` in review is a red flag; seal classes not designed for inheritance; AAA with a separate Act line.
- **Status changes:** P1.2 `NOT STARTED` → `IN PROGRESS`. Resolved: P1.6 items vs properties; P1.2 method hiding. Added to §6.2: tests that cannot fail; names describing when not what; suppressions without reasons. Merged branches `typesincsharp` and `feat/core-domain-types` confirmed deleted.
- **Open items carried over:**
  - Merge `test/p1.2-dispatch-aaa` (`1606004`) into `main`; commit this log update.
  - Rename `Exercise1.2Types.cs`, `WorkflowStepNew*`, `*Notifier2` for purpose; add reason comments to CA1822/CA1859 suppressions.
  - From S5: `IEquatable<WorkflowDefinition>`; rename `TestMutability_...` (`TST-9`, AAA); redundant `'$(MSBuildProjectName)' != ''` guard; `MoveToNextStep` reads `DateTimeOffset.UtcNow` directly (`TST-2`, `TimeProvider` in Phase 2); optional ADR `0002`.
- **Continued (2026-11-19 to 2026-11-28): `P1.2-E2` Protect `WorkflowInstance` invariants — completed** (see §5 for hint levels and the five review rounds).
  - **Topics covered:** API shape (`Transition` vs target step); value equality for steps across reloads; enum + switch vs class hierarchy vs composition (trade-off table); CS8509 vs CS8524 and the three options for undefined enum values; bugs vs business outcomes; domain exception design (`ERR-6`), abstract base + sealed leaves; argument guards (`ERR-4`); guard-removal checks.
  - **Understanding check:**
    - Part A round 1: Q1 right choice with a wrong reason (reflection); Q2 "we don't want value equality" at H — not supported; Q3 trade-off missing, contradiction between "compiler warns" and a default arm; Q4 answered the enum case, not business-rule violations.
    - Round 2: Q1 still not the main advantage; Q2(2) answered about the definition, not the steps; Q3/Q4 experiment and lookup skipped; Q4 table both rows "Callers".
    - Round 3: Q1, Q2 correct at H; CS8524/CS8509 experiment run cleanly. Q3/Q4 then **explained by the mentor at Sarvesh's request** (hint level 4).
    - P1.2 check: Part 1 (three lines) correct with two precision fixes (`init` accessor, not constructor; `WorkflowStep`, not the `StepKind` enum) and "what each exception carries" unanswered; 2a composition (correct) but missed "all automated steps share one `StepKind`"; 2b surface answer; 2c correct. Follow-ups: F1 equality-after-reload correct, but "add timestamp" went the wrong way (keep behaviour out of the value); `EqualityContract` part correct; F2 right direction, vague on the key. **No confidence labels** on the check or the follow-ups. **Passed.**
  - **Mistakes and corrections:** start step hard-coded as `"Start"` → taken from the caller and checked against the definition (membership + `IsStart`); BR-10 checked after BR-05 → specific rule first; null transition/start step mapped to a business exception → `ArgumentNullException.ThrowIfNull`; `ThrowIfNull(actor)` let blanks through → `ThrowIfNullOrWhiteSpace`; `Assert.Throws<ArgumentException>` vs `ArgumentOutOfRangeException`; half-guards without their own failing tests (see §6.2); old `action` argument silently became `comment`; the mentor's review text pasted into a test file as a comment → removed; commit types `feature:`/`Exception Handling:` → good squash message `feat: enforce business rules (BR-05, BR-10) and add exception handling` (`73480dc`).
  - **Best practices introduced:** the domain object protects its own invariants; a rejected operation leaves no partial state; check the specific rule before the general one; reject undefined enum values at creation (`Enum.IsDefined`); keep behaviour out of value objects; guard-removal ("mutation") checks prove each test can fail; exact-type assertions.
  - **Status changes:** P1.2 `IN PROGRESS` → `MASTERED`. M1 progress: BR-05, BR-10 enforced and tested; domain exceptions in place. §6.2 updated: confidence labels (regression), tests that cannot fail (recurred), naming, suppressions, closing review items (new), choosing an implementation by key (P2.5, new).
  - **Open items carried over:** see §9 "Carried over from `P1.2-E2`"; delete branch `feat/p1.2-instance-invariants`; this log update is uncommitted.
- **Next exercise:** `P1.3-E1`, after the P1.3 concept intro (see §9).

### Session 7 — 2026-11-29 to 2026-12-01
- **Topics covered:**
  - Warm-up (P1.2): which test reaches which of two guards on one rule; precondition asserts.
  - P1.3 intro, rewritten in depth at Sarvesh's request (new ROADMAP §1.2 rule, commit `3e187fc`): iterators and `yield return`, traced pull pipeline, deferred vs immediate operators, rerun per enumeration; closures as compiler-generated classes, capturing `this`, one closure per scope entry, `static` lambdas; enterprise pitfalls (multiple enumeration, late exceptions, disposed `DbContext`, collection modified).
- **Exercises:**
  - `P1.3-E1` Deferred execution prediction lab — completed; predictions own, **test file agent-written** (disclosed); see §5.
  - `P1.3-E2` `GetAvailableTransitions()` snapshot — completed independently (agent for formatting only); see §5.
- **Understanding check:**
  - Warm-up: Q1 correct at H; Q2 partly right at M (`FromStep` must equal `CurrentStep`, not merely be in the definition); Q3 answered with production changes at H, then precondition asserts after a hint (half the table, no label).
  - `P1.3-E1`: Q1, Q2, Q4, Q5 correct at H; Q3 wrong at M, "why 3" correct at H; Q6 needed three rounds (see §5).
  - `P1.3-E2`: Q1 boundary first "if cast is an object maybe" (L), then correct in own words at H; Q2 correct at H; T2 follow-up correct at M.
- **Mistakes and corrections:**
  - Tests asserted predictions (`Assert.False(predictionIsCorrect)`) instead of behaviour → `TST-9` names asserting behaviour.
  - `Distinct().Count()` used as a "variable count" (counts values) → removed; then the `foreach` assertion was dropped by mistake → restored.
  - Q6 "lazy is cheaper because `First()` can come from the DB" → `IEnumerable` does not translate to SQL; the definition is already in memory. "Snapshot is thread safe" → a snapshot gives a consistent view, not thread safety.
  - `Kind == StepKind.End` duplicated `IsTerminal` → one rule in one place.
  - Guard removal reported as a guess (missed T2) → run on request; T2's exact-contents assert also covers the filter.
- **Best practices introduced:** in-depth concept intros before exercises; precondition asserts; return types as contracts (`IReadOnlyList<T>` cannot hold a lazy query, cast fails with `InvalidCastException`); learning tests document behaviour, not beliefs; suppression comments give why; per-test setup vs shared fixture is a readability trade-off.
- **Status changes:** P1.3 `NOT STARTED` → `IN PROGRESS`. Resolved (§6.3): P1.3 deferred execution + closures; P1.5 read-only exposure. Phase 1 exit criterion "predict a deferred LINQ query with a captured variable" met. §6.2: added agent-written work; updated confidence calibration (progress), tests that cannot fail, naming, suppressions.
- **Open items carried over:** merge `P1.3/practice`; see §9 carried-over list.
- **Next exercise:** `P1.3-E3` (generics), after the in-depth generics intro (see §9).

<!--
### Session N — YYYY-MM-DD
- **Topics covered:**
- **Exercises:** (ID, outcome, hint level)
- **Understanding check:** (question type, result)
- **Mistakes and corrections:**
- **Best practices introduced:**
- **Status changes:**
- **Next exercise:**
-->
