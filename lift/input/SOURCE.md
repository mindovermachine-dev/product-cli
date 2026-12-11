# The lift input (ADR-0016 D1)

`product-cli.ttl` is the Rust tool's self-hosted What, copied byte for byte from
the tag. It is never edited here. `.gitattributes` marks it `-text`, so no
checkout changes its bytes.

- **Repository:** `mindovermachine-dev/product-cli`
- **Tag:** `rust-final`, commit `70395dfe317cb9a00665433813766ca763f3c58a`
- **Path there:** `.product/products/product-cli/product-cli.ttl`, git blob
  `d14a8ef663715ec7ce825f8808b776bbb15fe5e7`
- **Written with:** `git show rust-final:.product/products/product-cli/product-cli.ttl`
- **Command that produced it:** `product domain export --product product-cli`
- **sha256 of these bytes:** `4119d681ee53dadae358383b7d80a56e1265f90d3c105bf4862a6f185316849a`

**The pin is the graph, not the bytes.** Its RDFC-1.0 graph hash is
`sha256:ad855b900abd76bdc8a26d91ce995e267856dad8c47d15e1ee509f41c5d07e06`,
with 1,412 triples and 289 subjects, of which 32 are blank nodes.
`LiftInputTests` recomputes it, and every lift test reads the input through
that check.
