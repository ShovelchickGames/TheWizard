# 007: Zap and Lightning Bolt

- **Date:** 2026-11-30
- **Status:** Done
- **Area:** Rendering

## The goal

Give Mordenhalden's two electrical spells distinct animations that make the caster and target easy to follow.

## What we did

Zap sends a short blue charge across the board and ends in a small crackle. Lightning Bolt draws a wider, branching strike from the hand to the target and keeps the full path visible as the light fades. Both reuse Fireball's spell timing so the board shows damage when the effect arrives.

## Verification

The Windows test run passed all 31 tests, including checks that both cards load their effect settings. The animations were not playtested in the live game.
