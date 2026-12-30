# Rev A measurement sheet

Fill in the **Measured** column with calipers. Blank cells fall back to the nominal value (from the Hammond drawing or a datasheet). The CAD reads these numbers through `params.json`. Values are in mm.

## Datum

The fixture is viewed from the experiment side: lid on the bench, rib facing up, casting removed. Mark the lid **TRIAX** at one end first.

- **Origin:** on the length mid-line, at the far long wall, where the casting's inner wall face meets the lid plate surface.
- **X** runs along the length, positive toward the excitation end (triax at −X).
- **Y**: record it as a positive distance from the far wall.
- **Z** points up from the lid plate surface, not from the top of the rib.

## Proposed layout

![PTFE plate and terminal block laid on the lid, calipers for scale](../../docs/images/lid-layout.jpg)

This is the intended arrangement: the PTFE plate and terminal block laid on the lid, with the FR-4 to go between them and the lid. The photo is oriented with the triax end at the top, so −X runs up the page. The estimates below are scaled from the caliper scale in the photo and are good to about ±3 mm. Replace them with your chosen positions.

On the lid, the plate and block leave about 30 mm clear at each end inside the rib: at the top of the photo for the triax, and at the bottom for the four excitation connectors.

| # | Item | Estimate | Yours |
|---|---|---:|---:|
| D1 | PTFE plate X range (centered across the width) | ≈ −75 … +30 | -70 ... +30 |
| D2 | Terminal block X range (runs across the full width, mounted directly on the lid) | ≈ +36 … +68 | +40 ... +72|
| D3 | Triax center X (Y on the center line) | ≈ −88 | -88 |
| D4 | HI and INNER turrets on the PTFE plate's left edge: positions along Y | decided: left-edge module turrets | |
| D5 | Excitation connectors (3 bananas + isolated BNC, one row across Y at the right end, on the lid): center X, and order along Y | ≈ +88; BNC, red, black, blue | +88; built as BNC, red, blue, black from the far wall |
| D6 | FR-4 outline X range: under the PTFE plate only (the block is on the lid) | ≈ −77 … +33 | -77 ... +33 (was +65 before the block moved to the lid) |
| D7 | Standoff length, lid to FR-4 | ≈11 | 10 |
| D8 | Standoff length, FR-4 to PTFE | ≈8 | 10 |
| D9 | Rail height, bench to lid underside | 80–100 | 80 |
| D10 | Tallest DUT above the PTFE | | tbd - there is plenty of space |
| D11 | Chassis stud in the lid: X, Y (inside the shield, between the triax and the FR-4 tab) | | X=-95, Y=95 (was -88, 110 before the FR-4 tab) |
| D12 | Plane stud for the link: on an FR-4 tab at the near-left corner (X −89 … −77, near edge to Y 101), X, Y | | X=-83, Y=112 (M3 stud with a thumb nut; the INNER lead and the braid's fixed end clamp under its hex nut; was soldered at the left edge) |
| D13 | FR-4 width (centered). At 110 it clears the mid-side bosses (≈124.8 apart) without notches | ≈110 | 110 (was 130 notched before the block moved to the lid) |

The earlier test fit on the casting floor is in [`docs/images/enclosure-fit.jpg`](../../docs/images/enclosure-fit.jpg).

## 1. Enclosure

| # | Item | Nominal | Measured | Why |
|---|---|---:|---:|---|
| E1 | Lid plate thickness at the triax hole | 3.00 | 3.0 | BJ770 accepts at most 3.18 |
| E2 | Casting inside length × width at the rim | 212.84 × 136.84 | | Cavity outline. Block fit resolved: the 133.6 block is shorter than the rib's outer width (133.76) and sits above it on its bushings, so the casting clears it whenever it clears the rib |
| E3 | Lid rib outer outline, length × width | 209.76 × 133.76 | | Lid-mounted parts sit inside it |
| E4 | Rib height above the plate | ≈1.0 | 3.6 | The terminal block overhangs it at 6.4 (clear) |
| E5 | Mid-side boss diameter, near the lid | | | FR-4 width at X = 0 |
| E6 | Mid-side boss intrusion from the wall, near the lid | 6 (drawing: 124.84 between bosses) | | FR-4 width at X = 0 |
| E7 | Corner boss extent along X and Y from the inside corner, near the lid | | | FR-4 corners, connector spacing |
| E8 | Lid screw spacing: corners X × Y (mid-side screws at X = 0) | 206 × 130 | | Rails |
| E9 | Casting boss holes: tapped M3.5 or plain, and depth from the rim | M3.5, ≈12 | | M4 thumb-screw upgrade: tap drill 3.3 and thread reach |

## 2. Terminal block

![Top](../../docs/images/terminal-block-top.jpg)
![Underside](../../docs/images/terminal-block-bottom.jpg)

| # | Item | Measured |
|---|---|---:|
| T1 | Length × width × thickness | 32.0 x 133.6 x 3.4 |
| T2 | Post pitch along a row, and row spacing | 10.0 pitch, 22.5 row spacing |
| T3 | Rows aligned (no stagger), symmetric both ways; first post center from the short edge | 11.8 (derived: (133.6 − 11 × 10.0) / 2) |
| T4 | Post height above the plate | 8.5 |
| T5 | Swaged tail protrusion below the plate | 0.35 |
| T6 | Bushings: on the width center line (16.0 from the long edge), 4.8 from each short edge, Ø4.5 × 6.4 tall, 4-40 thread | 4.8 from the short edge |

The block mounts directly on the lid with 4-40 screws from below. The 6.4 mm bushings leave about 6 mm of air under the 0.35 mm tails and lift the block clear of the 3.6 mm rib. The bushing centers land about 62 mm either side of the width center line, about 1 mm inside the rib's inner face. Transfer-punch the lid holes from the block itself.

## 3. Connectors and cables

| # | Item | Triax | BNC | Banana |
|---|---|---:|---:|---:|
| K1 | Height above the lid plate, including the solder pot or tab | ≈15 | ≈17 | ≈23 |
| K2 | Mated plug length below the lid, including strain relief | 25 | 20 | 20 |
| K3 | Cable bend radius below the plug | | | |

K1 sets how far the FR-4 and the terminal block have to stay from each connector. K2 and K3 set the rail height: 80 mm rails minus the 25 mm triax plug leaves about 55 mm for the cable to turn, which is comfortable.

## 4. Stock

| # | Item | Nominal | Measured |
|---|---|---:|---:|
| S1 | PTFE plate size | 100 × 100 × 6 | 102 × 102 × 6.7 |
| S2 | FR-4 thickness; single- or double-sided | 1.6 | 1.6, single-sided (copper up, facing the PTFE) |
| S3 | FR-4 sheet size available | | large - exceeds lid footprint |
| S4 | Nylon M3 standoff lengths on hand (M-F and F-F) | | 6, 10, 15, plus others |
