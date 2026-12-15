# ADR-0016: The lift of the self-hosted What

**Status:** Proposed
**Date:** 2026-12-11
**Definition:** chapter 7, "Acceptance" and "The lift"; D1.4, D1.21 as amended 2026-11-12 (decision-driven-design `4439825aac7a4a90e07556bcdbf8601faf5bd865`); D1.24; `DDD-dec-125` R-5
**Supersedes in part:** ADR-0009 D1, D2 and D4 (below)
**Refs:** #169

## Context

The Rust tool's self-hosted What is in `pf:`. The new tool exports `sdlc:` with flat ULID IRIs, so the two can never be byte-identical. Acceptance therefore goes through a one-time lift (D1.4, chapter 7). D1.21 rules the lift. It was amended on 2026-11-12, after Emil's rulings Q1 to Q4 on #169, and the amendment landed in decision-driven-design at `4439825`. The amended D1.21 rules five things:
- a frozen input pinned by graph hash;
- one frozen map;
- derived facts, stated as rules;
- authored rows, adopted in review;
- wire names proposed by a rule and adopted in review.

This ADR states the rules D1.21 asks the lift ADR to state, and fixes the shape of the map, `lift/map-1.json`. The lift tool itself, and the two fixtures it produces, are step 3 (chapter 7; #181).

Two more rulings bear on it:
- **`DDD-dec-125` R-5** fixes the wire-name case: kebab-case for commands, events, invariants and subject kinds; snake_case for fields and claims; a collision is refused and resolved by Emil, never suffixed.
- **The plan on #169** (comment 7596381626) was approved on 2026-12-11 with its recommendations. That ruled Q-A (two domains) and Q-B (drop `rel-session-inphase-phase`).

ADR-0009 put the migration's outputs at `tools/migrate-pf` and `fixtures/self-hosted/`, as a separate term map and IRI map (D1, D2). It also failed the migration on any `pf:` What term without a mapping, "never by dropping triples" (D4). D1.21 and the Q4 ruling drop some What terms by name, with a reason. This ADR supersedes those three points, by name (ADR-0001 D3).

## Decision

- **D1. The frozen input.**
  - **Source:** repository `mindovermachine-dev/product-cli`, at the tag `rust-final` (commit `70395dfe317cb9a00665433813766ca763f3c58a`).
  - **File:** `.product/products/product-cli/product-cli.ttl`, git blob `d14a8ef663715ec7ce825f8808b776bbb15fe5e7`. It is the committed form of the output of `product domain export --product product-cli`.
  - **The pin is the graph, not the bytes:**
    - RDFC-1.0 graph hash `sha256:ad855b900abd76bdc8a26d91ce995e267856dad8c47d15e1ee509f41c5d07e06`;
    - 1,412 triples and 289 subjects, of which 32 are blank nodes.

    Rust's Turtle is not byte-stable across builds, so an isomorphic re-export is the same input.
  - **The copy:** the blob is held at `lift/input/product-cli.ttl`, byte for byte and marked `-text`, with `lift/input/SOURCE.md`. It is read by its graph hash: a test fails on any other graph.
- **D2. Old sections to `what.md`.** The Product Framework's sections map to `what.md`'s once, as `what.md`'s appendix "where the source went" states them at `v0.6.0`:

  | Product Framework | `what.md` at `v0.6.0` |
  |---|---|
  | §1, §2, §2.1, §2.2 | not carried |
  | §3 introduction, §3.0, §3.0.1 | §3, §3.0, §3.0.1 |
  | §3.1 | §3.1 |
  | §3.2, §3.2.0 | §3.2, §3.2.0 |
  | §3.2.1 to §3.2.4 | §3.2.1 to §3.2.4; reification rules become the obligation and How bindings |
  | §3.2.5 | §3.2.5, plus declared targets (§4.1) |
  | §3.3, §3.4 | §3.3, §3.4 |
  | §3.5 | §3.5 |
  | §3.6 | §3.6 |
  | §3.7 (v1.11.0) | §3.7 |
  | §4 to §5, §6 except §6.3.1, §7 | retired (`DDD-dec-42`) |
  | §6.3.1 | §6, with wire names |
  | §8 | dropped (`DDD-dec-42`) |
  | §9, §10 | §7.1, §7.2 |
  | §11, §12 | §4 |
  | §13 | not carried |
  | §14 | §5 |

  So the input's §3 content lifts, and every `pf:` term the input uses is placed by D3.
- **D3. The term rules.** Every `pf:` class and predicate in the input, 88 terms, is in exactly one of the map's `terms` (65) and `drops` (23), each with its reason.
  - **Classes:**
    - 17 are renamed, `Product` among them. `ReadModel` becomes `sdlc:View`, `WireframeStep` becomes `sdlc:UIStep`, and `ApplicationRoot` becomes `sdlc:SystemRoot`.
    - `QualityDemand` becomes `sdlc:RuntimeBound` or `sdlc:ArchitecturalConstraint`, as its `demandKind` says.
    - `Aio` and `WcagCriterion` are vocabulary (D4).
    - `Cio`, `ReificationRule` and `DesignSystem` are dropped as How or catalogue (`DDD-dec-57`).
  - **Containment** is `sdlc:within`, the single containment edge (`DDD-dec-64` P-2):
    - `inContext`, `systemOf` and `journeyOf` are read forward;
    - `ownsSystem`, `boundedBy` and `rootsAt` are read from the owned side;
    - `hasAttribute`, `offers` and `surfaces` make blank-node elements within their owner (D4);
    - `ownsDomain` places a bounded context in the product. The input has no domain, so the context is within the authored domain that is within the product (D6).
  - **Value maps:**
    - `source` becomes `sdlc:sourceUser`, `sdlc:sourceExternal` or `sdlc:sourceAutomated`;
    - `isAggregateRoot` becomes an `xsd:boolean`;
    - `attrType` becomes `xsd:string`, `xsd:boolean` or `xsd:date`;
    - `targetsClass` becomes `sdlc:GUI` or `sdlc:TUI`;
    - `from` and `to` are both `sdlc:relates`;
    - `purpose` is `sdlc:definition` on a bounded context, as `BoundedContextDefinitionShape` asks, and `sdlc:purpose` on the product and on a system.
  - **Renamed terms:** `targetsPlatform` becomes `sdlc:targetsContext` to a derived context of use (D5, D-9). `contains` becomes `sdlc:inFlow`, read from a UI step. `mustSatisfy` keeps its name; on an AIO it moves to the interactions typed by that AIO. Every other predicate in `terms` is renamed to the `sdlc:` term of the same name.
  - **Dropped by name (Q4):**
    - `projects`: its meaning changed, so its events are authored (D6);
    - `displays` and `triggers`: the step's interactions carry them;
    - `appliesTo`: D-2 reads it first;
    - `identity`, `means`, `contextValue`, `level`, `verification` and `satisfied`;
    - `constrains`: it names IRIs that are not subjects;
    - `mappingKind`: How (`DDD-dec-113` E-8);
    - `demandKind`: the class rule reads it first;
    - `scopes`: it agrees with `boundedBy` on every quality demand;
    - the How terms `versionedAs`, `style`, `hasToken`, `hasCio`, `toCio` and `reifies`.
- **D4. The element rules.**
  - **The product.** The product IRI P is `https://decision-driven-design.dk/products/product-cli`. The subject `pf-product` becomes P and is not minted.
  - **Vocabulary, not minted (Q3):**
    - The 12 `pf:Aio` subjects map to base-set individuals, as reviewed rows.
    - The 6 `pf:WcagCriterion` subjects map to their WCAG 2.2 IRIs. `wcag-contrast` and `wcag-view-contrast` both map to `#contrast-minimum`.
  - **Dropped subjects:**
    - 25 How or catalogue subjects: 11 `Cio`, 12 `ReificationRule` and 2 `DesignSystem`;
    - `rel-session-inphase-phase`, because a relation connects two entities and its `to` is a value object (Q-B).

    A triple whose subject or object is dropped is not lifted.
  - **Minted elements:** every other IRI subject gets one `P/what/<ULID>`, keyed by its old IRI. There are 212.
  - **Blank nodes:** the 32 become elements. Each is keyed by (owning subject IRI, predicate, its own description sorted, as N-Triples terms). That key was checked unique over all 32 at the frozen graph hash, so the map needs no blank-node labels.
    - The 15 `hasAttribute` nodes become `sdlc:Field`. `attrName` becomes `rdfs:label`, and `attrType` becomes `sdlc:fieldType`.
    - The 7 `offers` and 10 `surfaces` nodes become `sdlc:Interaction` within their UI step. They keep `command` or `projection`, and `typedAs`.
  - **Derived elements:** the one platform context of use (D-9), keyed by (rule, system, value).
  - **Authored elements:** the two domains (Q-A), keyed by an authored slug.
  - **Stored, not minted.** Each element's ULID is minted once, by decision-driven-design's `what/mint.py` at `v0.6.0`, and stored in the map. The lift reads it and never mints.
- **D5. The derivation rules.** Where the input determines a fact that edition 1 requires, the lift derives it:

  | Rule | Fact | Count |
  |---|---|---|
  | D-1 | a field is within the element whose attribute it is; an interaction is within the UI step that offers or surfaces it | 15, 17 |
  | D-2 | an invariant with no `inContext` is within the bounded context of the entity it `appliesTo` | 3 |
  | D-3 | a relation is within the bounded context of its `from` entity | 47 |
  | D-4 | a UI step is within the one system of the flows that contain it and of the root that navigates to it; a system root is within the system that roots at it | 7, 2 |
  | D-5 | a view is within the one system of the flows that contain it and of the UI steps that display or surface it | 5 |
  | D-6 | a trigger is within the one system of the flows and UI steps of the command it issues | 13 of 15 |
  | D-7 | a flow's entry page is its only UI step; otherwise, the one UI step of the flow that its system's root navigates to | 3 of 6 |
  | D-8 | a context mapping is within the one domain that holds the bounded contexts of the entities it maps | 3 |
  | D-9 | each `targetsPlatform` literal is an `sdlc:ContextOfUse`, with `sdlc:dimension "platform"`, the literal as its label and `within` its system, which `sdlc:targetsContext` it (D1.21) | 1 |
  | D-10 | an interaction's label is its old AIO's `rdfs:label` | 17 |

  A rule that finds no single answer does not guess: the lift fails, naming the element, unless an authored row gives the fact.
- **D6. The authored rows.** Where the input does not determine a fact, the map's `authored` section gives it. Each row is a triple with a reason, adopted in review with a reference to that review, as wire names are (D1.21, Q1).

  | Group | Rows |
  |---|---|
  | The domains (Q-A): "Product modelling" holds the tool's 8 bounded contexts; "Bookstore" holds `ctx-shop`. Each has a label, a purpose and `within` P. Each system references its domain | 6 + 9 + 3 |
  | `within` for the triggers `t-open-view` and `t-render`, whose commands appear in flows of two systems | 2 |
  | `within` for the contexts of use `cou-desktop` and `cou-mobile` | 2 |
  | labels for the 33 invariants and the 3 context mappings | 36 |
  | entry pages for the 3 flows D-7 cannot decide | 3 |
  | `sdlc:projects` for the 5 views: the events that change an entity `pf:projects` named | 13 |
  | statements for the 4 quality demands | 4 |

  That is 78 rows. With D3 to D6 applied to the input, edition 1's shapes find no violation under `DDD-dec-113` E-1. This was checked with pyshacl in the session's scratchpad. Twelve warnings remain, as findings, never refusals:
  - state justification on 9 fields, since the self-hosted What has no Decider;
  - mapping direction on 3 context mappings.
- **D7. The wire-name rule** (`what.md` §6, `DDD-dec-64` R-1 and R-2, `DDD-dec-125` R-5).
  - **Which elements:** every command, event, invariant and subject kind (`WireNameShape`), and every field within a command, event, subject kind or view (`FieldWireNameShape`). `WireNameShape` targets every invariant, not only those in rejections, so all 33 invariants carry one.
  - **The rule:**
    1. Take the element's label: as lifted, or the authored label.
    2. Split it into words at every run of characters outside `[A-Za-z0-9]`, and at camelCase boundaries.
    3. Lowercase each word.
    4. Join the words with `-` for commands, events, invariants and subject kinds, and with `_` for fields and claims.
  - **Refusals:** a name that is empty, does not match the token pattern of `WireNameShape`, or collides within its kind (or, for a field, within its owner) is refused. Emil resolves it, and a name is never suffixed.
  - **What the input needs:** 64 names, 15 for commands, 16 for events and 33 for invariants. It has no field that needs one: its 15 fields are within entities. It has no subject kind or claim.
  - **Adoption:** each proposed name is stored in the map with the reference to the review that adopted it, so lifting again reproduces the golden bytes, wire names included.
- **D8. The map.** `lift/map-1.json`, format `product-cli/lift-map/1`, is committed once and never regenerated. It holds:
  - the input and edition pins;
  - the product;
  - `terms` and `drops`;
  - `vocabulary`, each row with its `adoptedBy`;
  - `droppedSubjects`, each with its reason. A subject dropped by a ruling rather than as How or catalogue (Q-B) also carries its `adoptedBy`, the input's rationale, and `see`, the issue that carries it on (#59);
  - `elements`: key, kind, IRI, label where one is lifted or derived, and a wire name with its `adoptedBy`;
  - `authored`: subject key, predicate, object (an element key, an IRI or a literal), reason and `adoptedBy`.

  It is written as UTF-8 with LF and a final newline, indented two spaces, with every array sorted by key. It is input to the lift (step 3) and is not used by the product. A later correction is a new map, `map-2.json`, under a new ADR. `map-1.json` is never edited after its adoption commit.
- **D9. The two fixtures** (D1.21, point 3), produced in step 3:
  - **The golden fixture:** the lift's canonical export of the self-hosted What. It imports through W1 and carries no violation under its edition. Lifting again with this map reproduces its bytes.
  - **The behaviour fixture:** decision-driven-design's `what/examples/acme-shop-5.ttl`, its logic artefacts and `vectors-5.json`, at `v0.6.0`, imported through W1. Its test asserts zero violations and zero warnings, and the published element and graph hashes.

  Neither fixture is vendored in this step. The shape engine they need is step 3's package and ADR (Q5).
- **D10. Supersession.** This ADR supersedes three points of ADR-0009, by name:
  - **D1:** the repository tool's outputs are now one map under `lift/`, and its home is step 3's;
  - **D2:** the IRI map and term map are the one `map-1.json`, and the migrated document is the golden fixture of D9;
  - **D4:** a `pf:` What term without an `sdlc:` counterpart may be dropped by name with a reason, where a ruling on #169 or in D1.21 drops it. Any other unmapped term still fails the lift.

  ADR-0009's D3 and D5 stand, as its Draft 4 note reads them.

## Alternatives considered

- **Mint IRIs on every run, from a seed.** Refused: D1.21 rules ULIDs stored, not minted. A seeded run ties the golden bytes to a generator that nothing else pins.
- **Author every missing fact**, with no derivation rules. Refused: the input determines 133 of the facts edition 1 needs, and an authored row for each would ask review to confirm what the input already says (Q1, "refined").
- **Derive every missing fact**, for example the domain from the product's `ownsDomain`, or a view's events from the entities it projected. Refused: these are choices, and D1.21 makes a choice an adopted act. D-10 is the one label derived; an interaction is named by its AIO.
- **One domain, or one per bounded context.** Refused on #169 (Q-A). One domain would make Bookstore Demo reference the whole tool's model. One per context would make every context a domain of one.
- **Keep `rel-session-inphase-phase` by making `vo-session-phase` an entity.** Refused on #169 (Q-B): it changes what the input says.
- **Wire names from the old IRI's local name**, for example `cmd-add-entity`. Refused: keys are opaque (`DDD-dec-63`), and the old IRIs are keys. R-5 names the rule's case, and the label is the human name.
- **Suffix a colliding wire name.** Refused by R-5.

## Consequences

- **Step 3 depends on this map** (#181): the lift reads it, applies D3 to D7, and fails on any fact a rule cannot decide that no authored row gives.
- **The map is red until review.** `AdoptionTests` fails while any wire name, vocabulary row or authored row lacks an `adoptedBy`. Review adopts them, and the adoption commit records each reference. That is the one red check on this ADR's pull request until then.
- **The self-hosted What still carries the old framework's How concepts** as its own entities: work units, releases, features and the contract contexts. The lift is structural, and carries them as the input states them. Whether product-cli's What should describe them is a modelling question after acceptance (step 9).
- **The wire-name rule's snake_case case is stated, not exercised.** The first field that needs one comes with the first payload, claim or view field authored in the new tool.
