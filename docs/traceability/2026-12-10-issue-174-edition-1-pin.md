# Pin sdlc: edition 1

> **Recorded contemporaneously**, by the session that did the work, under
> ADR-0007 D2, in the shape of Writ's `docs/traceability/` records (Writ ADR
> 0008). The maintainer's messages are verbatim. The transcript is held by the
> maintainer.

| | |
|---|---|
| **Issue** | [#174](https://github.com/mindovermachine-dev/product-cli/issues/174), opened by Emil (`Hafeok`) |
| **Plan** | [comment 6824410537](https://github.com/mindovermachine-dev/product-cli/issues/174#issuecomment-6824410537), posted by an issue session on 2026-11-12 |
| **Approval** | Emil, in the product-cli project on claude.ai, 2026-12-10 (below); not on the issue |
| **Date** | 2026-12-10 |
| **Tool** | Claude Code, a thread of Emil's product-cli project on claude.ai, in a cloud container that holds the agent's signing key; not the routine of ADR-0014 |
| **Routine prompt** | none: the session did not start from the issue |
| **Model** | not recorded (ADR-0007 D1) |
| **Session identifier** | `session_01NbWSYSjPytzynuB6kkpmmx` |
| **Branch** | `claude/project-thread-6s36ea`, from `main` at `528a1f8f` |
| **Identity** | `Claude (Emil) <claude+emil@okkels-klein.dk>`, SSH-signed with key `SHA256:xDu5EyJd05ROum1g+8Aj1Up3MjE6RbHnI70/xNHljDY` |
| **Definition** | decision-driven-design `main` at `bf563f6d959259dce0d77c9bf164f4f6a1b35c3f`, read; not changed |

## The prompts

The brief is issue #174, "Step 1a: pin sdlc: edition 1 (split from #169)".
An issue session posted its plan as comment 6824410537 on 2026-11-12, with
five questions, each with a default, and stopped. No `@claude approved`
followed on the issue.

On 2026-12-10 Emil wrote, in the project's chat, to a list of four items
whose first is this plan:

> 1. approved 2. give me your receommendations and then you land it. 3. do it 4. update it

The project's coordinator started this session with item 1: implement #174
to the plan of 2026-11-12, taking all five defaults, with the repository's
discipline. Items 2 to 4 concern other work, and this session did none of
it.

## What was read

- Issue #174 and its plan comment.
- This repository at `528a1f8`: `AGENTS.md`, `Directory.Build.props`,
  `Directory.Build.targets`, `.gitattributes`, `.editorconfig`,
  `.globalconfig`, `eng/BannedSymbols.txt`, the Vocabulary project and its
  tests, the test harness (`tests/Harness/`), the probes under
  `tests/fixtures/`, `BuildPolicyTests`, ADR-0013, ADR-0014,
  `docs/decisions/README.md`, the preview.2 and preview.3 descriptors, and
  the #172 record.
- decision-driven-design at `main` (`bf563f6`): the definition's chapter 4
  "Shapes", chapter 5 (W1, W3, W4, W5), chapter 7 step 1, the
  cross-repository table, and the rulings table (D1.1, D1.19, D1.20).
- decision-driven-design at `v0.6.0`: `releases/v0.6.0.yaml`,
  `applications/sdlc/what.md` §7.2, and the two edition files.

## Checked against the tag

On 2026-12-10, from a clone of decision-driven-design:

| Fact | Value |
|---|---|
| Tag object of `v0.6.0` | `bb47a720832c77f6a53c82b90388cd4a2c5c23bf` |
| Its commit | `1ab1de005eb60ce2ea019e9942cd52b790aab0e7` |
| `owl:versionIRI` | `https://decision-driven-design.dk/ns/sdlc/1` |
| `ontology.ttl` | 30473 bytes, blob `43dd6a6e`, sha256 `e640b80f…554aa02` |
| `shapes.ttl` | 27647 bytes, blob `6fdbc9dc`, sha256 `89084dc5…4ecdb2741` |
| Edition hash | `sha256:a2006d9da588586bbf7ac19b3eec4861ff5a1aec0006a61784e9e0d842672f29`, equal to the issue, the plan and `releases/v0.6.0.yaml` |

## The approved plan

Comment 6824410537, with its five defaults:

1. The issue's `what/ontology.ttl` and `what/shapes.ttl` are
   `applications/sdlc/what/` at the tag.
2. "The embedding (A5)" is read as D1.20, and the ADR cites D1.20.
3. `SdlcEdition` is added to the public API now.
4. The build check uses both `GetFileHash` per file and an inline task for
   the edition hash.
5. The published binary is not asserted on in this step; the ADR says so.

In short: ADR-0015 (proposed); the two files embedded in
`ProductCli.Vocabulary` from the tag, with `.gitattributes` marking them
`-text`; `edition.props` stating the pin once; the target
`ProductCliEditionPin` in `Directory.Build.targets` (`PCLI0006`,
`PCLI0007`), writing the pin as constants under `obj/`; `SdlcEdition`; the
edition probe, `Probe.Edition`, and `EditionTests`; `AGENTS.md`; the
preview.4 descriptor and version; this record.

## Commits

On `main` at `528a1f8`, each signed as the agent identity, with `Refs #174`
and Emil's `Signed-off-by:`:

| SHA | Subject |
|---|---|
| `35c8711b5a8dba1f1b06d892cd1cf9d86a1f28bc` | docs(adr): ADR-0015, pin sdlc: edition 1 |
| `99a4631ff861ccd87f3a5bdedfd939bc92672b99` | feat(vocabulary): embed the sdlc: edition 1 files, byte for byte |
| `f8afac29ea7fb847b430e8b570362fb03892a807` | build: fail the build when the edition's hash differs from the pin |
| `9d424c815fe8da0d4441f78afe401c5af7af10c3` | test(vocabulary): the embedded edition hashes to the pin, and a changed byte fails the build |
| `7857332476a5f9c2ff03ed002b0935093ef51824` | docs: AGENTS.md names the edition pin and its build errors |
| `e52bf964a4cbdedf66d25a71260168f9fbc090e8` | releases: v0.8.0-preview.4, the edition pin |
| this record's commit | docs(traceability): the #174 session record |

## Checks

Run locally on `e52bf96`, with SDK 10.0.405 (`global.json` pins 10.0.401
with `latestFeature`); all pass:

| Check | Result |
|---|---|
| `dotnet build ProductCli.slnx -c Release` | succeeds, 0 warnings, 0 errors |
| `dotnet test -c Release --no-build` | 53 tests, 0 failed; `ProductCli.Vocabulary.Tests` has 11, 10 of them new |
| `dotnet publish` of the host, `linux-x64` | succeeds |
| `eng/gates/smoke.sh` | passes: `product 0.8.0-preview.4 (commit e52bf96…)`, exit 0; `domain` exits 2 |
| `eng/gates/selftest.sh` | passes: "every check passes its clean case and fails every plant" |
| `eng/gates/commits.sh origin/main HEAD` | passes: 6 commits |
| `eng/gates/adr-shape.sh` | passes: 15 ADRs have the shape |
| `eng/gates/adr-text.sh` | passes: 12 ADRs equal their sections of the collected file |
| `eng/gates/no-toolchain.sh` | passes |
| `eng/gates/claude-workflow.sh` | passes |
| `sha256sum` of the two files in the tree | equal to the table above |
| `git verify-commit` on each commit | good signature, each |

`signatures`, and `aot` on the other three runtime identifiers, run on the
pull request.

## Deviations from the plan

- **Where the session ran, and where the approval is.** The plan was posted
  by an issue session, and approved in the project's chat on claude.ai, not
  by `@claude approved` on the issue. The session ran as a thread of that
  project, not as the routine. Emil chose that threads of the project
  implement directly.
- **Both errors before the build stops.** The per-file check (`PCLI0007`)
  reports with `ContinueOnError="ErrorAndContinue"`, so a changed byte shows
  both `PCLI0007`, naming the file, and `PCLI0006`, as the plan's tests
  expect. A missing file stops the target at `PCLI0007`, since the edition
  hash cannot be computed without it.
- **How the tests read the resources.** The plan said "read from the built
  assembly". The tests read them from the assembly's file bytes, through
  `System.Reflection.Metadata`'s `PEReader`, rather than through the loaded
  assembly, so that they observe the bytes on disk (ADR-0006). A separate
  test checks that `SdlcEdition` serves the same bytes.
- **Two tests beyond the plan's list:** a missing file fails with
  `PCLI0007`, and the embedded ontology states the pinned version IRI.
- **The probe's reversed order** is declared in its project file with
  `WithMetadataValue`, since an evaluation-time condition cannot read an
  item's file name.
