# Rev A measurement sheet

Fill in the **Measured** column with calipers. The CAD generator (phase 2) reads these values into `params.json`, so the model follows the real parts rather than the datasheets. Leave a cell blank if you can't measure it, and the nominal is used. Add a note when a value is uncertain.

All values are in mm unless marked otherwise.

## Datum and orientation

Viewed from the **experiment side**, the fixture is upside down: lid on the bench, rib facing up, casting removed.

- **Origin:** on the length mid-line, at the far ("top" in plan view) long wall, where the inner face of the casting wall meets the lid plate surface. It's a physical corner you can measure from, not a floating center point.
- **+X** runs along the length toward the excitation end. The triax is at −X, on the left. X = 0 is the mid-line, halfway between the end walls.
- **+Y** runs across the width, away from you. Everything inside the cavity therefore has a negative Y. Record a Y position as its distance from the far wall, as a positive number.
- **+Z** points up, into the shield. Z = 0 is the lid plate surface, not the top of the rib.
- With the casting removed, the wall line is about 1.5 mm outside the rib's outer face (nominal: 136.84 mm inside the casting vs 133.76 mm across the outside of the rib). Measure that offset once (L15) and reference it from the rib after that.
- "Rim" means the casting's open edge, which sits on the lid. "Floor" means the casting's closed end, which becomes the top of the shield.

Mark the lid **TRIAX** at one end before measuring, so every position refers to the same end.

## 1. Casting (the shield)

| # | Item | Nominal | Source | Measured | Why it matters |
|---|---|---:|---|---:|---|
| C1 | Outside length × width | 222 × 146 | 1550H drawing | | Footprint |
| C2 | Height without lid | 101.0 | drawing | | Shield removal path |
| C3 | Inside length at rim | 212.84 | drawing | | Length budget |
| C4 | Inside width at rim | 136.84 | drawing | | Terminal block fit |
| C5 | Inside width 10 mm above rim | ≈135.6 | draft estimate | | FR-4 level |
| C6 | Inside width 20 mm above rim | ≈134.5 | draft estimate | | Terminal block top level |
| C7 | Inside width 30 mm above rim | ≈133.3 | draft estimate | | Tall parts |
| C8 | Inside length 20 mm above rim | ≈210.5 | draft estimate | | Connector bodies |
| C9 | Inside height (rim to floor) | 101.1 | drawing | | Tallest DUT |
| C10 | Wall thickness at rim | 2.0 | drawing | | |
| C11 | Lap step at rim: width × depth | 1.5 × 5.6 | drawing (approx.) | | Rib engagement |
| C12 | Corner boss: X, Y extent from the inside corner | | | | Clearance of FR-4 corners and connectors |
| C13 | Corner boss height above rim, if it doesn't run full height | | | | |
| C14 | Mid-side boss: width along X | | | | Width of FR-4 and PTFE plate at X = 0 |
| C15 | Mid-side boss: intrusion into cavity, from the inside wall | | | | Same |
| C16 | Mid-side boss: exact X position (should be 0) | 0 | drawing | | |
| C17 | Screw spacing, corners (X × Y) | 206 × 130 | drawing | | Rails, driver access |
| C18 | Mid-side screw: X position | 0 | drawing | | |

## 2. Lid (the base)

| # | Item | Nominal | Source | Measured | Why it matters |
|---|---|---:|---|---:|---|
| L1 | Plate thickness at the triax location | 3.00 | drawing | | **BJ770 max panel is 3.18 mm** |
| L2 | Plate thickness at the banana and BNC locations | 3.00 | drawing | | |
| L3 | Plate thickness at the center | 3.00 | drawing | | |
| L4 | Rib outer outline, X × Y | 209.76 × 133.76 | drawing | | Length budget |
| L5 | Rib wall width | 1.51 | drawing | | |
| L6 | Rib height above plate | ≈1.0 (4.0 total − 3.0 plate) | drawing | | Standoff and nut clearance near edges |
| L7 | Rib inside length, X (C3 check) | ≈206.7 | derived | | **Space available for lid-mounted parts** |
| L8 | Rib inside width, Y | ≈130.7 | derived | | |
| L9 | Rib corner inside radius | | | | |
| L10 | Screw-hole diameter | 4.10 | drawing | | |
| L11 | Screw-hole positions (same as C17, C18) | | | | |
| L12 | Any inner-face bosses, text or ejector marks to avoid | | | | Flat area for standoffs |
| L13 | Outer corner radius | | | | Rail and template outline |
| L14 | Flatness: rock on a flat surface? | | | | Rail design |
| L15 | Offset from the casting's inner wall to the rib's outer face, at the far wall | ≈1.5 | derived | | Datum transfer with the casting removed |

## 3. Terminal block

![Top of the terminal block](../../docs/images/terminal-block-top.jpg)
![Underside, showing the swaged tails and the two bushings](../../docs/images/terminal-block-bottom.jpg)

Measure with the **post rows parallel to the 134 mm edge**. Count posts 1–12 from the end nearest the bushing at the left of the top photo.

| # | Item | Nominal | Measured | Why it matters |
|---|---|---:|---:|---|
| T1 | Plate length | 134 | | Cavity fit (C5, C6) |
| T2 | Plate width | 32 | | Length budget |
| T3 | Plate thickness | | | Stack height |
| T4 | Material, if known (G-10, FR-4, other) | | | Leakage notes |
| T5 | Post pitch within a row | | | Proxy model |
| T6 | Row spacing, center to center | | | |
| T7 | Stagger: offset of row B relative to row A | ≈ pitch / 2 | | |
| T8 | Row A post 1: distance from the short edge | | | |
| T9 | Row A and row B: distance from the near long edge | | | |
| T10 | Post height above the plate | | | Casting clearance, wiring room |
| T11 | Post flange diameter | | | |
| T12 | Post shank diameter | | | |
| T13 | Groove heights above the plate | | | |
| T14 | Swaged tail protrusion below the plate | | | **Bushing height must exceed this** |
| T15 | Swaged tail diameter | | | |
| T16 | Bushing 1 and 2 centers (X, Y from a corner) | | | FR-4 hole positions |
| T17 | Bushing OD × height | | | Clearance under the tails |
| T18 | Bushing thread (M3? 4-40? 6-32?) or through hole | | | Screw choice |
| T19 | Test fit: clearance per side inside the casting | ≈4 (your test) | | Confirms C4 to C6 |
| T20 | Height above the rim where that clearance was measured | | | |

## 4. Connectors

For each connector, measure with it fitted in a 3 mm scrap panel if possible, or in the lid itself.

| # | Item | BJ770 triax | BNC 031-10-RFXG1 | Banana 5931 | Why it matters |
|---|---|---:|---:|---:|---|
| K1 | Nominal cutout (dia / flat) | 0.443 in / 0.188 in from center (11.25 / 4.78) | 9.7 / 8.85 across | 11.94 / 10.67 across | Drilling template |
| K2 | Flange diameter (outside face) | 0.600 in (15.24) | | 14.5 | Spacing on the underside |
| K3 | Length outside the panel (below the lid) | ≈0.55 in (14) | 12 | ≈2.8 | Clearance under the lid |
| K4 | Length inside the panel, incl. solder pot (above the lid) | ≈0.58 in (14.7) | ≈16.8 | ≈23 | **Height vs FR-4 level** |
| K5 | Hex nut across flats × thickness | 0.500 in (12.7) × | | (ring) 14.5 OD × | Tool room, spacing |
| K6 | Hex nut across corners | ≈14.7 | | | Clearance to the rib |
| K7 | Lock washer OD × thickness | | | | |
| K8 | Solder pot or tab direction, and length | | | | Wiring path |
| K9 | Mated plug length below the lid, including strain relief | | | | **Rail height** |
| K10 | Cable minimum bend radius after the plug | | | | **Rail height** |
| K11 | Wrench or finger room needed to turn the coupling | | | | Spacing |

## 5. Keystone 11306 PTFE turret

| # | Item | Nominal | Source | Measured | Why it matters |
|---|---|---:|---|---:|---|
| P1 | Pin height above flange | 7.37 (0.290 in) | Keystone dwg | | Casting clearance |
| P2 | Flange thickness | 1.02 (0.040 in) | dwg | | |
| P3 | Bushing length below flange | 4.19 (0.165 in) | dwg | | Protrudes ≈2.6 below 1.6 mm FR-4; blind in 6 mm PTFE |
| P4 | Bushing / flange diameter | 3.76 / 4.37 | dwg | | |
| P5 | Mounting hole + countersink | 3.45 + 4.06 × 60° | dwg | | Drill choice |
| P6 | Press-fit test in FR-4 coupon: hole used, result | | | | |
| P7 | Press-fit test in PTFE coupon: hole used, result | | | | PTFE creeps; may need a smaller hole |

## 6. Stock and hardware

| # | Item | Nominal | Measured | Why it matters |
|---|---|---:|---:|---|
| S1 | PTFE plate actual L × W × T | 100 × 100 × 6 | | |
| S2 | FR-4 thickness | 1.6 | | Turret fit |
| S3 | FR-4 copper: single- or double-sided | | | Guard capacitance |
| S4 | FR-4 sheet size available | | | Plane outline |
| S5 | Nylon M3 standoffs on hand: lengths, M-F | | | Stack heights |
| S6 | Nylon M3 standoffs on hand: lengths, F-F | | | |
| S7 | Nylon standoff hex size across flats | | | Clearance near parts |
| S8 | M3.5 lid screw: head diameter × height | | | Rails, driver access |
| S9 | Shortest driver for M3.5 heads you have: overall length | | | Rail height, screw access |
| S10 | Heat-set insert OD × length (for rails) | | | Rail bosses |
| S11 | Rubber pad diameter × thickness | | | |

## 7. Design choices to record

| # | Choice | Proposed | Yours |
|---|---|---:|---:|
| D1 | Rail height, bench to lid underside | 80–100 | |
| D2 | Rail positions, as distance from the far wall (outer edge … inner edge) | ≈13 … 28 and ≈108 … 123 (±40 … ±55 from the width center line, ≈68.4 from the far wall) | |
| D3 | Lid to FR-4 gap (standoff length) | ≈11 | |
| D4 | FR-4 to PTFE gap (standoff length) | ≈8 | |
| D5 | Tallest DUT above the PTFE | | |
| D6 | Terminal block X center | +45 … +75 range | |
| D7 | Regions along X: triax / input / module / block / excitation | 28 / 20 / 100 / 32 / 30 (210, over budget by ≈3) | |
| D8 | Excitation connector order along Y | BNC, red, black, blue | |
| D9 | Banana spacing (standard is 19.05 = 0.75 in) | 19.05 | |
