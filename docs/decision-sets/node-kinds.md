---
set: node-kinds
namespace: product-cli
decisions:
  - key: KindRecords
    statement: "Every node kind of the pinned sdlc: edition is one sealed record deriving from WhatElement, written and read only by generated code (ADR-0005, ADR-0018 D6)"
  - key: KindModel
    statement: "ProductCli.Vocabulary.Kinds is the domain model: the kind records, their value records and the values they carry (ADR-0018 D6)"
---

# Decision set: node kinds

The decisions that `ProductCli.Vocabulary` cites with `[Contract]` and
`[DomainModel]`, in `DecisionDriven.Analyzers`' interim format (ADR-0013,
Consequences; ADR-0018 D6). Each is stated, and argued, in ADR-0018.

A decision with no `accepted-by` is generated as obsolete, and a citation of
it fails the build (CS0618, with warnings as errors). **A session never writes
`accepted-by`** (AGENTS.md): the maintainer accepts each decision by adding
`accepted-by` and `accepted-at` to it here, and that edit is what makes the
build green.

This directory is outside `docs/decisions/`, because `adr-shape` admits only
ADRs there. `Directory.Build.props` names it as `DdLedgerDirectory`.
