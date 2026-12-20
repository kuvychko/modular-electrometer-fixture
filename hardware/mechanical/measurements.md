# Rev A measurement sheet

Fill in the **Measured** column with calipers. Blank cells fall back to the nominal value (from the Hammond drawing or a datasheet). The CAD reads these numbers through `params.json`. Values are in mm.

## Datum

The fixture is viewed from the experiment side: lid on the bench, rib facing up, casting removed. Mark the lid **TRIAX** at one end first.

- **Origin:** on the length mid-line, at the far long wall, where the casting's inner wall face meets the lid plate surface.
- **X** runs along the length, positive toward the excitation end (triax at −X).
- **Y**: record it as a positive distance from the far wall.
- **Z** points up from the lid plate surface, not from the top of the rib.

## Proposed layout

![Proposed layout, test-fitted on the casting floor](../../docs/images/enclosure-fit.jpg)

This test fit was done on the casting floor, the narrowest section of the cavity. Once the box is inverted, the parts sit near the lid, where the cavity is about 12 mm longer and 12 mm wider. The X ranges below are estimates scaled from the photo. Replace them with your chosen positions.

| # | Item | Estimate | Yours |
|---|---|---:|---:|
| D1 | PTFE plate X range | ≈ −69 … +31 | |
| D2 | Terminal block X range (block runs across the full width) | ≈ +37 … +69 | |
| D3 | Triax center X (Y on the center line) | | |
| D4 | HI and INNER turrets on the PTFE plate's left edge: positions along Y | decided: left-edge module turrets | |
| D5 | Excitation connectors (3 bananas + isolated BNC, all at the right end, on the lid): center X, and order along Y | BNC, red, black, blue | |
| D6 | FR-4 outline X range: left edge near the plate's left edge, notched around both mid-side bosses, right edge stops short of the excitation connectors | ≈ −72 … +72 | |
| D7 | Standoff length, lid to FR-4 | ≈11 | |
| D8 | Standoff length, FR-4 to PTFE | ≈8 | |
| D9 | Rail height, bench to lid underside | 80–100 | |
| D10 | Tallest DUT above the PTFE | | |
| D11 | Chassis link screw in the lid: X, Y (inside the shield, next to the FR-4's left edge, near the triax) | | |
| D12 | Plane connection point for the link: turret or pad on the FR-4, X, Y | | |

## 1. Enclosure

| # | Item | Nominal | Measured | Why |
|---|---|---:|---:|---|
| E1 | Lid plate thickness at the triax hole | 3.00 | | BJ770 accepts at most 3.18 |
| E2 | Casting inside length × width at the rim | 212.84 × 136.84 | | Cavity outline |
| E3 | Lid rib outer outline, length × width | 209.76 × 133.76 | | Lid-mounted parts sit inside it |
| E4 | Rib height above the plate | ≈1.0 | | |
| E5 | Mid-side boss diameter, near the lid | | | FR-4 notch |
| E6 | Mid-side boss intrusion from the wall, near the lid | | | FR-4 notch |
| E7 | Corner boss extent along X and Y from the inside corner, near the lid | | | FR-4 corners, connector spacing |
| E8 | Lid screw spacing: corners X × Y (mid-side screws at X = 0) | 206 × 130 | | Rails |

## 2. Terminal block

![Top](../../docs/images/terminal-block-top.jpg)
![Underside](../../docs/images/terminal-block-bottom.jpg)

| # | Item | Measured |
|---|---|---:|
| T1 | Length × width × thickness | |
| T2 | Post pitch along a row, and row spacing | |
| T3 | Stagger between rows; first post's distance from the short edge | |
| T4 | Post height above the plate | |
| T5 | Swaged tail protrusion below the plate | |
| T6 | Bushing centers (from one corner), outside diameter × height, and thread | |

The bushing height (T6) must be greater than the tail protrusion (T5), so the tails stay clear of the copper plane. If it isn't, add nylon standoffs under the bushings.

## 3. Connectors and cables

| # | Item | Triax | BNC | Banana |
|---|---|---:|---:|---:|
| K1 | Height above the lid plate, including the solder pot or tab | ≈15 | ≈17 | ≈23 |
| K2 | Mated plug length below the lid, including strain relief | | | |
| K3 | Cable bend radius below the plug | | | |

K1 sets how far the FR-4 has to stay from each connector. K2 and K3 set the rail height.

## 4. Stock

| # | Item | Nominal | Measured |
|---|---|---:|---:|
| S1 | PTFE plate thickness | 6 | |
| S2 | FR-4 thickness; single- or double-sided | 1.6 | |
| S3 | FR-4 sheet size available | | |
| S4 | Nylon M3 standoff lengths on hand (M-F and F-F) | | |
