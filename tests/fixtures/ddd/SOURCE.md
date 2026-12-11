# Vendored from decision-driven-design

These files are copied byte for byte, for the Varve admission test
(`tests/ProductCli.Canonical.Tests/VarveAdmissionTests.cs`, ADR-0004 D2, #167).
They are never edited here. `.gitattributes` marks them `-text`, so no checkout
changes their bytes. The test checks each one's sha256 against this file.

- **Repository:** `mindovermachine-dev/decision-driven-design`
- **Commit:** `799cbe84f2a010fb5b65a687eb253666948c73c8` (its `main` on
  2026-11-03, which carries D1.25). Both files were last changed in `0c94c32`.

| File here | Path there | sha256 |
|---|---|---|
| `acme-shop.ttl` | `applications/sdlc/what/examples/acme-shop.ttl` | `4018cb9ad45c13fceafd7e585649777e7c8b9e7231fab46a42eb3286df91b777` |
| `vectors.json` | `applications/sdlc/what/vectors.json` | `953666f42051e50632290f73200298c9b5d518d2a153c20a31f9589f94374a1d` |

`vectors.json`'s `graphHash`, the RDFC-1.0 hash of `acme-shop.ttl`, is
`sha256:10cd90893f7fadb1bdf80064a43795be95e2175684c6d3a93a7736abc7c2156b`.

## The behaviour fixture at edition 1 (ADR-0018, #182)

Copied byte for byte from the tag that ships `sdlc:` edition 1, for the
node-kind round trip (`tests/ProductCli.Vocabulary.Tests/AcmeShopRoundTripTests.cs`).
The test checks each one's sha256 against this table.

- **Repository:** `mindovermachine-dev/decision-driven-design`
- **Tag:** `v0.6.0`, commit `1ab1de005eb60ce2ea019e9942cd52b790aab0e7` (ADR-0015 D1).
  Both files were last changed in `8a5b4e9`.

| File here | Path there | sha256 |
|---|---|---|
| `acme-shop-5.ttl` | `applications/sdlc/what/examples/acme-shop-5.ttl` | `45be24ef646100e088a34e20577f59bad50a28d90ed5d49a4f2eba9b0eb1ea00` |
| `vectors-5.json` | `applications/sdlc/what/vectors-5.json` | `1d223a33e16881f3f60a1b76e136dea3ec3477a213971ac8cf09bd9cd305c20d` |

`vectors-5.json`'s `graphHash`, the RDFC-1.0 hash of `acme-shop-5.ttl`, is
`sha256:d5c54779062d2a8c6a7f60e38df496c415b19c3c0d09c177df3c4d41c49d1a97`.
