# nucheck

`nucheck` explores developer tools with a small C# codebase and local fixtures. The technical goal is to scan package metadata for license policy and transitive risk.

## Why I Keep It Small

I want this repository to be useful as a quick reading exercise: fixtures first, implementation second, verifier last.

## Nucheck Review Notes

For a quick review, compare `review cost` with `change width` before reading the middle cases.

## Included Behavior

- `fixtures/domain_review.csv` adds cases for change width and diagnostic quality.
- `metadata/domain-review.json` records the same cases in structured form.
- `config/review-profile.json` captures the read order and the two review questions.
- `examples/nucheck-walkthrough.md` walks through the case spread.
- The C# code includes a review path for `review cost` and `change width`.
- `docs/field-notes.md` explains the strongest and weakest cases.

## Internal Model

The core code exposes a scoring path and the added review layer uses `signal`, `slack`, `drag`, and `confidence`. The domain terms are `change width`, `diagnostic quality`, `review cost`, and `safe rewrite`.

The C# implementation avoids hidden state so fixture changes are easy to reason about.

## Try It Locally

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/verify.ps1
```

## Validation

The check exercises the source code and the review fixture. `edge` is the high score at 231; `baseline` is the low score at 102.

## Scope

No external service is required. A deeper version would add more negative cases and a clearer boundary around invalid input.
