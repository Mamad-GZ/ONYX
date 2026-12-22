# UNI FAN TL LCD preview asset

`tl-lcd-cutout.png` is the exact owner-reviewed prototype asset copied from
`Design/lianli-tl-lcd-mockup/public/assets/tl-lcd-cutout.png`.

Original manufacturer photograph:
https://lian-li.com/wp-content/uploads/2023/12/12TLLCD1B-00_c.jpg

The prototype removed the photograph's background with an image tool. This is a
product preview, not a CAD model or a hardware measurement. On its 1254×1254
canvas, the LCD opening is centered near (627.5,620.25), diameter approximately
320px. The reviewed overlay uses left50.04%, top49.46%, diameter25.4%.

The layout was adapted from the owner's approved comparison using Unslop by
Damir Sokolovsky (@heydamir), https://heydamir.design/unslop, CC BY4.0:
https://creativecommons.org/licenses/by/4.0/

## Exact-reference transfer — 2026-11-02

`tl-controls.svg` is the unchanged prototype `public/assets/icons.svg` sprite.
Its Phosphor Icons MIT notice is retained in `PHOSPHOR-LICENSE.txt` beside it.

`onyx-mark-display.png` is derived from the existing owner-supplied
`web/app/assets/onyx-mark.png` (also identical to the prototype PNG).
The original remains the library thumbnail. The display variant places the
bilinearly scaled 240×240 mark at (80,80) on a transparent 400×400 canvas,
matching the reference LCD's 20% inset. Both native encoding and the editor
use that same variant. No replacement artwork was generated.

The reference CSS was transferred in its actual imported order and scoped to
the TL editor; see `docs/rgb-knowledge-20261008/tl-lcd-20261102/pixel-parity/`
and `design-qa.md` for source hashes, screenshots and comparison limits.
