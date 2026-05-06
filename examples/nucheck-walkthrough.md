# Nucheck Walkthrough

This note is the quickest way to read the extra review model in `nucheck`.

| Case | Focus | Score | Lane |
| --- | --- | ---: | --- |
| baseline | change width | 102 | hold |
| stress | diagnostic quality | 129 | watch |
| edge | review cost | 231 | ship |
| recovery | safe rewrite | 133 | watch |
| stale | change width | 229 | ship |

Start with `edge` and `baseline`. They create the widest contrast in this repository's fixture set, which makes them better review anchors than the middle cases.

The useful comparison is `review cost` against `change width`, not the raw score alone.
