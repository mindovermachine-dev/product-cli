# Node-kind records and the generator

> **Recorded contemporaneously**, by the session that did the work, under
> ADR-0007 D2, in the shape of Writ's `docs/traceability/` records (Writ ADR
> 0008). The maintainer's messages are verbatim. The transcript is held by the
> maintainer.

| | |
|---|---|
| **Issue** | [#182](https://github.com/mindovermachine-dev/product-cli/issues/182), step 4a of the order of work |
| **Plan** | [comment 7596374116](https://github.com/mindovermachine-dev/product-cli/issues/182#issuecomment-7596374116), posted by this session on 2026-12-10 |
| **Approval** | Emil, on 2026-12-11, in the product-cli project on claude.ai and on the issue, typed by hand (below) |
| **Date** | 2026-12-10 to 2026-12-14 |
| **Tool** | Claude Code, a thread of Emil's product-cli project on claude.ai, in a cloud container that holds the agent's signing key; not the routine of ADR-0014 |
| **Routine prompt** | none: the session did not start from the issue |
| **Model** | not recorded (ADR-0007 D1) |
| **Session identifier** | `session_01NbWSYPfxXbReCNTSb9R6mR` |
| **Branch** | `claude/project-thread-utv434`, cut from PR #194's head `f8cbb04424893ec3a3b8335f316f6ab4ba49f078`, rebased onto `main` at `a568e505233a22ed9d313c7bf9f49452f0430ea3` (Reconciliation, below) |
| **Identity** | `Claude (Emil) <claude+emil@okkels-klein.dk>`, SSH-signed with key `SHA256:xDu5EyJd05ROum1g+8Aj1Up3MjE6RbHnI70/xNHljDY` |
| **Definition** | decision-driven-design `main` at `4439825`, read; not changed |

## The prompts

The project's coordinator started this session from Emil's message in the
project's chat:

> Great can you get all the session's started for the total of the product framework and get it all implemented?

and gave it issue #182: one record per node kind, with a source generator,
Native AOT and trim safe, and no hand-maintained parallel enumeration. Post
the plan on the issue and wait for approval before writing code.

The plan, with seven questions each with a default, was posted as comment
7596374116. On 2026-12-11 Emil wrote in the project's thread:

> plan approved - all recommendations accepted

and on the issue, typed by hand as `Hafeok`: "plan approved".

## What was read

- Issue #182, #59, and the slice plan the project keeps.
- This repository at `f8cbb04`: `AGENTS.md`, ADR-0002 to ADR-0007, ADR-0013,
  ADR-0015, `Directory.Build.props`, `Directory.Build.targets`,
  `Directory.Packages.props`, `.globalconfig`, `eng/BannedSymbols.txt`, the
  Vocabulary project and its tests, the test harness, the probes under
  `tests/fixtures/`, `BuildPolicyTests`, and the #174 record and preview.4
  descriptor.
- decision-driven-design at `main` (`4439825`): the definition's chapter 3
  ("Node kinds for `domain new`", "Elements within an owner", "What has no
  kind, and why"), chapter 4 ("The vocabulary", "Shapes"), chapter 7 ("Node
  kinds", step 4), `DDD-dec-125` R-2 and R-8, `DDD-dec-63` §4, and the
  successor item S-9.
- decision-driven-design at `v0.6.0`: `applications/sdlc/what/ontology.ttl`
  and `shapes.ttl` (the embedded edition), and the `acme-shop` fixture and its
  vectors.
- `DecisionDriven.Analyzers` 0.1.0-preview.10: its rules and its decision-set
  format, by building probes.
- nuget.org, on 2026-12-11: `Microsoft.CodeAnalysis.CSharp`.

## The approved plan

Comment 7596374116, with its seven defaults:

1. Branch from PR #194's head, since the records need the embedded edition.
2. ADR-0018 supersedes, by name, the one sentence of ADR-0005 D3 that has the
   generator read the vocabulary file.
3. `Varve.Turtle`'s `Scope=` becomes a list, and ADR-0018 admits its
   build-time use by the term index.
4. A decision set and `[Contract]` for the public base record; the build stays
   red (CS0618) until Emil writes `accepted-by`.
5. Records for all 33 kinds of edition 1.
6. CLI names: the definition's 23, and none for the other ten kinds.
7. This session files the decision-driven-design issue for typing a field by a
   value object (#59, second half).

In short: ADR-0018 (proposed); the term index and the generator, both
build-time; the records, the value records, the graph writer and reader,
`WhatGraph` and `KindRegistry`; the decision set; the tests and the kinds
probe; `AGENTS.md`; the preview.7 descriptor and version; this record.

## Commits

On `main` at `a568e505` (after the rebase below), each signed as the agent identity, with
`Refs #182` and Emil's `Signed-off-by:`:

| SHA | Subject |
|---|---|
| `bcf59399dc92a2c0f343748da8ae989949a32efe` | docs(adr): ADR-0018, node-kind records and the generator |
| `1e1f9a55c853fb550e6b84429496cc797d387d83` | build: the term index and the generator projects, and the build-time project policy |
| `7e211de1b53b5e8c2cb4c34d409463621394083e` | feat(vocabulary): one record per kind of sdlc: edition 1, and the decision set they cite |
| `69064d9d5a9e660d38c931b449bcb47df335593b` | test(vocabulary): the kinds round-trip, refuse what they cannot carry, and fail the build on a mismatch |
| `34bf430afbd8337260d256c8933991c57d4c2b22` | docs: AGENTS.md names the node-kind records, the generator and the decision sets |
| `3e47d8f9dc9e47ec03d171c3278411f6367b8d3c` | releases: v0.8.0-preview.7, node-kind records and the generator |
| this record's commit | docs(traceability): the #182 session record |

## Checks

Run locally on `3e47d8f`, after the rebase, with SDK 10.0.405 (`global.json` pins 10.0.401
with `latestFeature`). The build and the tests were run with
`-p:DdLedgerDirectory=` pointing at a scratch copy of the decision set with a
local acceptance, outside the repository and never committed, since the
repository's copy is unaccepted by design (D6):

| Check | Result |
|---|---|
| `dotnet build ProductCli.slnx -c Release`, as committed | fails with CS0618 only, at the two citations of the unaccepted decisions, as ADR-0018 D6 states |
| the same, against the accepted scratch copy | succeeds, 0 warnings, 0 errors |
| `dotnet test -c Release --no-build` | 80 tests, 0 failed |
| `dotnet publish` of the host, `linux-x64` | succeeds; the output holds `product` and its `.dbg` only |
| `eng/gates/smoke.sh` | passes: `product 0.8.0-preview.7 (commit 3e47d8f…)`, exit 0; `domain` exits 2 |
| `eng/gates/selftest.sh` | passes: "every check passes its clean case and fails every plant" |
| `eng/gates/commits.sh origin/main HEAD` | passes: 7 commits |
| `eng/gates/adr-shape.sh` | passes: 16 ADRs have the shape |
| `eng/gates/adr-text.sh` | passes: 12 ADRs equal their sections of the collected file |
| `eng/gates/no-toolchain.sh` | passes |
| `eng/gates/claude-workflow.sh` | passes |
| `git verify-commit` on each commit | good signature, each |

On the pull request, `build-test` and `aot` are red on CS0618 until Emil
accepts the two decisions in `docs/decision-sets/node-kinds.md`; they are to
be re-run then. `signatures` runs on the pull request.

## Reconciliation

The branch was cut from PR #194's head, `f8cbb04`, and the pull request was
opened against #194's branch. #194 landed on 2026-12-14, and `main` then
held one more commit, `a568e505` ("Accept ADR-0015; accepted-by on
v0.8.0-preview.4"). Emil retargeted the pull request to `main`. This branch,
landing second, was rebased onto `a568e505` without conflict (ADR-0007 D5),
which gave each commit a new SHA, recorded above. Every check above was run
again on the rebased head, with the results shown.

## Deviations from the plan

- **`DomainEvent`.** The record for `sdlc:Event` is `DomainEvent`: CA1716
  refuses a type named after a keyword, and no rule is suppressed.
- **`ProductCli.Vocabulary` references `Varve.Rdf`**, for `RdfTerm`, the
  dataset builder and the canonicaliser the writer and the tests use.
  ADR-0002 D2 allows Varve in any layer.
- **RDF lists are walked here.** Varve offers no list reader, so the graph
  reader walks `rdf:first` and `rdf:rest` itself; ADR-0018 records it as
  generic RDF to move to Varve when it gains one.
- **Where the term table is written.** `obj/<Configuration>/sdlc-terms.txt`,
  through `BaseIntermediateOutputPath`, since `IntermediateOutputPath` is not
  yet set when the item is evaluated.
- **A build-policy plant beyond the plan's list**: a reference from outside
  every prefix of a listed `Scope=` fails with `PCLI0003`.
- **Records are permissive.** Every single-valued property is optional, and
  the shapes decide what is required (ADR-0018 D1), rather than the records
  restating them.
- **Init properties, not positional records**, so that a record states only
  the terms it is given, and the generator reads one property shape.
- **Where the decision set lives.** `docs/decision-sets/`, since `adr-shape`
  admits only ADRs in `docs/decisions/`; `DdLedgerDirectory` names it.
- **Fewer commits than planned.** The plan had nine. The value types, the
  attributes, the decision set and the records are one commit, since the
  generator fails the build (`PCLI0104`) on any edition kind with no record,
  and the generator's code went in with its project.
