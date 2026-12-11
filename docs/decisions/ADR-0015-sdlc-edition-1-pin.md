# ADR-0015: Pin sdlc: edition 1

**Status:** Accepted (2026-12-11)
**Date:** 2026-12-10
**Definition:** chapter 4, "Shapes" ("How the edition is carried"; "The validation regime and the severities"); chapter 5, W1, W3, W4 and W5; chapter 7, step 1; D1.1, D1.19, D1.20
**Refs:** #174

## Context

The definition rules that the tool implements `sdlc:` edition 1, shipped in decision-driven-design `v0.6.0`, and that step 1 of its order of work pins that edition and its shapes (chapter 7). It rules how the edition is carried (chapter 4, "Shapes", D1.20): by `(versionIRI, hash)`, where the hash is the sha256 over `ontology.ttl` then `shapes.ttl`, the bytes as tagged; the binary embeds both files byte for byte, because the version IRI does not dereference to them and the binary runs offline; the build fails if the embedded bytes do not hash to the pin; and there is no edited copy, no second source and no runtime fetch.

decision-driven-design rules the pin's form in `DDD-dec-72`, which `DDD-dec-91` carries unchanged over the move of the What, and the edition's validation regime and severities in `DDD-dec-113` (E-1, E-2), stated in `applications/sdlc/what.md` §7.2. Its release descriptor `releases/v0.6.0.yaml` states the edition hash.

The vocabulary is decision-driven-design's (D1.1). This repository extends nothing in it, and holds no edited copy of its files (hard constraints 8 and 9 of the project rules).

The facts below were read at the tag on 2026-12-10, and agree with the descriptor at the tag and with the definition's cross-repository table.

## Decision

- **D1. The pin.** product-cli implements `sdlc:` edition 1:
  - **Version IRI:** `owl:versionIRI <https://decision-driven-design.dk/ns/sdlc/1>`, as `ontology.ttl` states it.
  - **Source:** mindovermachine-dev/decision-driven-design, tag `v0.6.0`, tag object `bb47a720832c77f6a53c82b90388cd4a2c5c23bf`, commit `1ab1de005eb60ce2ea019e9942cd52b790aab0e7`.
  - **Edition hash:** `sha256:a2006d9da588586bbf7ac19b3eec4861ff5a1aec0006a61784e9e0d842672f29`, the sha256 over `ontology.ttl` then `shapes.ttl`, the bytes as tagged, with nothing between them (`DDD-dec-72`, as carried by `DDD-dec-91`). It equals the edition hash in `releases/v0.6.0.yaml` at the tag.
  - **The files**, in hash order:

    | # | Path at the tag | Bytes | Git blob | sha256 |
    |---|---|---|---|---|
    | 1 | `applications/sdlc/what/ontology.ttl` | 30473 | `43dd6a6ec43f71d7ba1364b6405dc1c9737b0cd3` | `e640b80f6312eee9063921756fd727700b65886201d769e9f16639736554aa02` |
    | 2 | `applications/sdlc/what/shapes.ttl` | 27647 | `6fdbc9dce57200de294ff9ca14b9cf8fbf49ce53` | `89084dc5dad52abaa29c8fe6e859005b367cf78aac233105996c11e4ecdb2741` |

    Both are UTF-8 with line feeds only.
- **D2. The validation regime** is the edition's, as `DDD-dec-113` E-1 rules it and `what.md` §7.2 states it:
  - the data graph is the What graph merged with the edition's `ontology.ttl`, in the default graph (`what ∪ ontology`);
  - the semantics are SHACL Core's class semantics (`rdf:type/rdfs:subClassOf*` over that merged graph), with SHACL-SPARQL, and no RDFS or OWL entailment;
  - the ontology is never part of a What graph's hash or of an export.
- **D3. The severity mapping.** Each shape of the edition has one severity, and the tool acts on it so:
  - an `sh:Violation` is refused at write, and the write leaves the draft log unchanged (W1, W5);
  - an `sh:Warning` is a finding (W3, W4): reported, and never refused;
  - a requirement added in a later edition enters as `sh:Warning` (`DDD-dec-113` E-2). The tool takes each severity from the edition's shapes, and assigns none itself.
- **D4. The embedding.** The two files are embedded resources of `ProductCli.Vocabulary`, layer 0, which ADR-0002 D1 gives "the edition":
  - they are in the tree at `src/ProductCli.Vocabulary/Edition/1/ontology.ttl` and `shapes.ttl`, written from the tag with `git show v0.6.0:<path>`, byte for byte, and `.gitattributes` marks them `-text`, so that no checkout changes a byte;
  - their logical names are `ProductCli.Vocabulary.Edition.1.ontology.ttl` and `ProductCli.Vocabulary.Edition.1.shapes.ttl`;
  - `ProductCli.Vocabulary.SdlcEdition` is the one way the code reaches them: the version IRI, the edition hash, and each file's bytes as a stream. Nothing parses them in this step;
  - there is no runtime fetch, and no second copy anywhere in the tree.
- **D5. The build check.** The pin is stated once for the build, in `src/ProductCli.Vocabulary/Edition/1/edition.props`: the version IRI, the edition hash, and the two files in hash order, each with its sha256. Every build of a project that declares edition files runs the target `ProductCliEditionPin` (`Directory.Build.targets`), before it compiles, with no inputs or outputs, so an incremental build never skips it:
  - `PCLI0006`: the sha256 over the files, in their declared order, differs from the edition hash;
  - `PCLI0007`: a file is missing, or its sha256 differs from the one the pin records for it, so that the message names the file.

  The per-file hash is MSBuild's own `GetFileHash`. The hash over the files as one stream is a short inline task (`RoslynCodeTaskFactory`, which ships with MSBuild), since no built-in task hashes two files as one stream. No package is added. The target also writes the pin as constants into a source file under `obj/`, which `SdlcEdition` reads, so the code and the check read one statement of the pin.

## Alternatives considered

- **Fetch the edition at run time**, from the version IRI or the tag. Refused: D1.20 forbids it. The version IRI does not dereference to the files, the binary runs offline, and a fetched file is a second source whose bytes the build never checked.
- **Vendor an edited copy**: reformatted, trimmed to the shapes the tool runs today, or with local additions. Refused: the shapes are one artefact with two roles, the author's feedback here and Writ's enumerated decisions at the same edition (chapter 4, "Shapes"). An edited copy is a second artefact that can disagree with the gate, and an edit to `sdlc:` made here is the extension D1.1 forbids.
- **Pin by commit without a tag.** Refused: decision-driven-design names an edition by its tag and release descriptor (`DDD-dec-113`), and from the tag on the edition is read-forever. A bare commit names bytes no release vouches for, and states no edition.
- **A check in CI only.** Refused: D1.20 says the build fails. A local build that passes with bytes CI would refuse lets a changed edition reach a commit.
- **A hash check at run time** in place of the build's. Refused: it finds a wrong edition in the user's hands, not before the commit, and adds work to every start for bytes that cannot change after the build.

## Consequences

- **A new edition is a new ADR.** It pins the new files beside these, which stay in the tree under `Edition/1/`, and shows that this edition's exports still import, validate and diff (hard constraint 8 of the project rules; D1.20).
- **The pin is a gate in the build**, not a convention. Its failing cases (a changed byte in either file, and the files in the other order) are built by `EditionTests` on every test run, against copies in a temporary directory.
- **Running SHACL is out of scope.** The shape engine, Varve's `Varve.Shacl` with `Varve.Shacl.Sparql`, is a new package, and arrives with step 3's ADR. D2 and D3 bind that step.
- **The published binary is not yet asserted on.** No code in the host reads the edition in this step, so Native AOT trimming may leave the two resources out of `product`. The tests assert on the built `ProductCli.Vocabulary` assembly. The step that first reads the edition asserts that the binary carries it.
