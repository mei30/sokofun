# Sokoban Level Set: Source and Rights Review

**Status:** Selected source recorded; MIT notice retained; puzzle authorship remains undocumented  
**Reviewed:** 2026-12-18  
**Scope:** T3.1 — verify the selected source, ordering, license evidence, and attribution

## Intended content

The previously approved plan called for the commonly distributed “Original” 50-level collection attributed to Thinking Rabbit. On 2026-12-18, the user selected the nMusacchio collection instead and changed the scope to its first 150 numbered entries. The old 50-level research below is retained as historical decision evidence only.

## Source evidence

### User-proposed candidate: nMusacchio/sokoban

- The [repository](https://github.com/nMusacchio/sokoban) contains `niveles.txt`, which GitHub reports as 1,678 lines / 1,524 nonblank lines. The file numbers levels consecutively and begins with “Level 1”; it appears to contain roughly 150 entries.
- The repository includes an [MIT license](https://github.com/nMusacchio/sokoban/blob/master/LICENSE) naming nMusacchio and 2020. MIT grants broad rights to the covered Software, subject to retaining its notice and permission terms.
- Neither the README/repository view nor the level file identifies who authored the level layouts or whether all entries are original to the repository owner. The MIT notice does not name `niveles.txt` specifically or state whether these levels were collected from other authors. Therefore the repository's MIT license is useful evidence for the repository owner's code, but the available provenance does not conclusively establish that the owner can license all included level data.
- The user's message explicitly proposes this file as a source for our levels. It confirms project intent to consider this collection, but it does not resolve third-party authorship or grant rights on behalf of the original puzzle authors.

**Finding:** The repository provides an MIT license and the project retains its notice and attribution. The repository does not identify the original authors of every puzzle or separately explain the provenance of `niveles.txt`. The user selected this source for project use. This provenance limitation remains documented for the release review; the levels are not described as public domain or as authored by nMusacchio.

### Historical original 50-level set

- The [Niels' Sokoban project page](https://www.lysator.liu.se/~nisse/sokoban/) identifies `Original.pdb` as “The original 50 levels by THINKING RABBIT” and says the game software is GPL. That GPL statement applies to the game software; the page does not state a license for the separately distributed level data.
- The [Sokoban.dk Thinking Rabbit reference](https://sokoban.dk/authors/thinking-rabbit-2/) explains that the original 50 levels are attributed to Thinking Rabbit, that they are commonly republished, and that copyright has not thereby been given up. It also notes that some levels were modified during republication, specifically levels 12, 20, 25, 37, 42, and 50.
- The [Thinking Rabbit official site](https://thinkingrabbit.jp/) says Sokoban is a copyrighted work and that all rights are reserved; it identifies Sokoban/Thinking Rabbit as trademarks. The reviewed page does not grant a license to redistribute the historical 50-level data.
- The University of Alberta [Sokoban history page](https://webdocs.cs.ualberta.ca/~games/Sokoban/history.html) describes the 50 as a quasi-standard set and discusses the history of copied/modified versions. It does not provide a redistribution license.

These sources support attribution and identification, but do not establish permission to redistribute the level layouts. A free-to-download copy, or a GPL license on a containing game's code, is not evidence that the levels themselves are public domain or GPL-licensed.

## Order and version finding

The selected repository contains 155 consecutive numbered entries. The approved implementation scope is the first 150 in that numbered order. Entries 151–155 remain preserved in the source file but are not playable catalog entries.

The numbered order is verified from the selected source file. The set is not represented as the historical Thinking Rabbit 50-level collection.

## Decision required before importing/shipping

The user has selected the nMusacchio repository and approved using its first 150 numbered entries. The repository MIT notice is retained in `Assets/_Project/Data/Levels/Source/LICENSE.txt`, alongside the untouched source file and import notes. The individual puzzle authors remain unidentified in the source material; carry this limitation into the T5.4 release review.

The current evidence does not establish that the historical levels are public domain. This is a rights/source ambiguity requiring a product-owner decision, as required by T3.1.
