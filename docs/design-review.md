# Rev A design review

The first review of the README design against the Hammond 1550H drawing (rev 09.04.2025) and the connector datasheets. These findings and decisions were settled before any CAD work. Dimensions are nominal until [`hardware/mechanical/measurements.md`](../hardware/mechanical/measurements.md) is filled in.

## Decisions

| Topic | Decision |
|---|---|
| Feet | Two printed side rails along the length, inboard of the lid screws. Both ends stay open for cable exits |
| Print material | PLA. Nothing in the fixture is heated |
| Standoffs | Nylon M3 throughout, chosen from the on-hand assortment |
| Copper plane | One FR-4 plane under the PTFE module and the terminal block |
| Input | HI and INNER land on turrets at the PTFE plate's left edge, wired flexibly from the triax. No separate input turret strip |
| Plane-to-chassis link | An M3 screw in the lid, inside the shield near the triax, takes a removable link to the plane. Remove it whenever the plane follows INNER with GUARD ON |
| Terminal block | The 32 × 134 mm fiberglass block with 2 × 12 posts replaces the auxiliary turret strip. It sits on the plane, across the full width |
| Datasheets | Linked from `hardware/bom.csv` and kept locally in a git-ignored `datasheets/` folder, not redistributed |
| Licenses | CERN-OHL-P-2.0 for hardware, MIT for software, CC-BY-4.0 for documentation and data |
| CAD | SolidWorks generator (C#, COM API), adapted from the altitude-alerter project, built after measurement |

## Findings

### Six lid screws, not four
The 1550H lid has six M3.5 × 12 screws: one at each corner, on a 206 × 130 mm pattern, and one at the middle of each long side. The rails and the driver access have to clear all six. The casting has internal bosses for the mid-side screws at X = 0. The FR-4 crosses the mid-line, so it gets shallow round notches to clear them (sheet E5–E6).

### Length budget
The lid's inner retainer rib has an outline of 209.76 × 133.76 mm with 1.51 mm walls, which leaves about 206.7 mm of clear length. Everything mounted on the lid, including connector bodies and nuts, has to fit inside the rib. A first paper budget of 28 / 20 / 100 / 32 / 30 mm came to 210 mm, which looked about 3 mm over. Two physical test fits settled this. On the casting floor ([photo](images/enclosure-fit.jpg)) and laid on the lid with calipers for scale ([photo](images/lid-layout.jpg)), the PTFE plate and terminal block fit with about 30 mm clear at each end inside the rib. The plate sits at about X = −75 … +30 and the block at about +36 … +68, with a gap of about 6 mm between them. That leaves the triax and the chassis link screw at the left end, and the four excitation connectors (three bananas and the isolated BNC) in one row at the right end, mounted on the lid. The FR-4 stops short of them, because the banana bodies rise about 23 mm above the lid, past the FR-4 level.

### Lid thickness and the triax bulkhead
The lid plate is 3.00 mm, and the BJ770's maximum panel thickness is 0.125 in (3.18 mm). It fits, but only on the bare natural finish. Don't paint, powder-coat or shim the area around the triax hole. The Pomona 5931 accepts panels up to about 7 mm, and the BNC thread is long enough.

### Terminal block width
The drawing gives an inside width of 136.84 mm at the rim. The 124.84 mm figure in section A-A is most likely the width between the two mid-side bosses, not the floor width. That would mean each boss stands about 6 mm proud of the wall. A 2° draft over 101 mm narrows each side by only about 3.5 mm. The floor test is the strongest evidence: the floor is the narrowest part of the cavity, and the block fitted there with about 4 mm per side, so it fits at its working height near the lid. The drawing, the block length and the test don't quite agree, so the CAD will use measured values (sheet T1, E2, E2a). The block's X range also clears the corner bosses (X ≈ ±103) and the mid-side bosses (X = 0). The FR-4 runs nearly full width to reach the block's end bushings, so it gets shallow round notches at the mid-side bosses (sheet D13).

### Terminal block mounting
The block has two aluminum bushings at diagonal corners and swaged turret tails on its underside. The proposed mount uses nylon M3 screws up through the FR-4 into the bushings. The bushing height has to exceed the tail protrusion so the tails stay clear of the copper plane. If they don't, add nylon standoffs underneath. The block is rated for vacuum-tube voltages, so the 617's 300 V guard limit is not a concern for it. It is kept off the HI node for leakage reasons only: anything that needs PTFE-grade insulation goes on the removable module.

### Screw access from below
With the fixture on rails 80–100 mm tall, the screws are driven from underneath. Inboard rails leave all six heads outside the rails, so they can be reached from the side with a stubby driver. The CAD will add a driver-access envelope under each screw and check it for interference.

### Turret allocation
The terminal block replaces the four aux turrets. The input turrets have moved onto the module's left edge, so the 16 Keystone 11306 turrets are allocated as 8 on the module and 8 spare. The 11306 bushing is 4.19 mm long, so it protrudes about 2.6 mm below 1.6 mm FR-4 and needs a blind hole in the 6 mm PTFE. Test the press fit in a PTFE coupon first, because PTFE creeps.

### Arithmetic in the README
All of the README's numbers check out:

- 1 fF/s at 10 V gives 10 fA.
- 10 fA at 10 V is 1 PΩ.
- The +V, −V, −V, +V weights cancel a constant offset and linear drift.
- 10 mV across 10 GΩ and 100 pF × 10 mV/s both give 1 pA.

One addition: at 10 mV, a 100 µV source or thermoelectric offset is a 1 % error, so measure the applied voltage at the resistor with the source connected.

## Open items
- Fix the final X positions of the plate, block and connectors, and the chassis link screw and plane connection point (sheet D1–D6, D11–D12).
- Size the FR-4 notches for the mid-side bosses (E5–E6).
- Set the rail height from the mated plug length and cable bend (K2–K3).
- Choose standoff lengths from the assortment (S4, D7–D8).
- Check whether the FR-4 is double-sided, and how the reverse face is connected (S2).
