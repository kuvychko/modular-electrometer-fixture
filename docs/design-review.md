# Rev A design review

The first review of the README design against the Hammond 1550H drawing (rev 09.04.2025) and the connector datasheets. These findings and decisions were settled before any CAD work. Dimensions are nominal until [`hardware/mechanical/measurements.md`](../hardware/mechanical/measurements.md) is filled in.

## Decisions

| Topic | Decision |
|---|---|
| Feet | Two printed side rails along the length, inboard of the lid screws. Both ends stay open for cable exits |
| Print material | PLA. Nothing in the fixture is heated |
| Standoffs | Nylon M3 throughout, chosen from the on-hand assortment |
| Copper plane | One FR-4 plane, about 110 × 110 mm, under the PTFE module only. No notches needed |
| Input | HI and INNER land on turrets at the PTFE plate's left edge, wired flexibly from the triax. No separate input turret strip |
| Plane-to-chassis link | An M3 screw in the lid, inside the shield near the triax, takes a removable link to the plane. Remove it whenever the plane follows INNER with GUARD ON |
| Terminal block | The 32 × 134 mm fiberglass block with 2 × 12 posts replaces the auxiliary turret strip. It mounts directly on the lid (chassis), across the full width, with 4-40 screws into its own bushings |
| Datasheets | Linked from `hardware/bom.csv` and kept locally in a git-ignored `datasheets/` folder, not redistributed |
| Licenses | CERN-OHL-P-2.0 for hardware, MIT for software, CC-BY-4.0 for documentation and data |
| CAD | SolidWorks generator (C#, COM API), adapted from the altitude-alerter project, built after measurement |

## Findings

### Six lid screws, not four
The 1550H lid has six M3.5 × 12 screws: one at each corner, on a 206 × 130 mm pattern, and one at the middle of each long side. The rails and the driver access have to clear all six. The casting has internal bosses for the mid-side screws at X = 0. The drawing puts 124.84 mm between them. The 110 mm wide FR-4 clears them with about 7 mm per side, so it needs no notches.

### Length budget
The lid's inner retainer rib has an outline of 209.76 × 133.76 mm with 1.51 mm walls, which leaves about 206.7 mm of clear length. Everything mounted on the lid, including connector bodies and nuts, has to fit inside the rib. A first paper budget of 28 / 20 / 100 / 32 / 30 mm came to 210 mm, which looked about 3 mm over. Two physical test fits settled this. On the casting floor ([photo](images/enclosure-fit.jpg)) and laid on the lid with calipers for scale ([photo](images/lid-layout.jpg)), the PTFE plate and terminal block fit with about 30 mm clear at each end inside the rib. The chosen positions are:
- PTFE plate at X = −70 … +30, on an FR-4 plane at −77 … +33
- terminal block at +40 … +72
- triax at −88, with the chassis link screw beside it at −88
- the four excitation connectors (three bananas and the isolated BNC) in one row at +88, mounted on the lid

The FR-4 stays well clear of the bananas, whose bodies rise about 23 mm above the lid.

### Lid thickness and the triax bulkhead
The lid plate measures 3.0 mm, and the BJ770's maximum panel thickness is 0.125 in (3.18 mm). It fits, but only on the bare natural finish. Don't paint, powder-coat or shim the area around the triax hole. The Pomona 5931 accepts panels up to about 7 mm, and the BNC thread is long enough.

### Terminal block width
The drawing gives an inside width of 136.84 mm at the rim. The 124.84 mm figure in section A-A is most likely the width between the two mid-side bosses, not the floor width. That would mean each boss stands about 6 mm proud of the wall. A 2° draft over 101 mm narrows each side by only about 3.5 mm. The floor test is the strongest evidence: the floor is the narrowest part of the cavity, and the block (measured 133.6 mm) fitted there with about 4 mm per side. It therefore fits at its working height, 6.4–9.8 mm above the lid. The drawing's 136.84 mm rim width would leave only about 1.6 mm per side, which doesn't match the floor test, so measure the rim width (E2) for the CAD. The block's X range clears the corner bosses (X ≈ ±103) and the mid-side bosses (X = 0).

### Terminal block mounting
The block has two aluminum bushings near its ends (Ø4.5 × 6.4 mm, 4-40 thread). Its swaged turret tails protrude only 0.35 mm underneath. It mounts **directly on the lid** with two 4-40 screws from below. The plate sits 6.4–9.8 mm above the lid, with about 6 mm of air under the tails, clearing the 3.6 mm rib it overhangs at each end. Mounting it on the lid rather than on the FR-4 was chosen for three reasons:
- The FR-4 shrinks to the module footprint with no boss notches.
- A smaller plane means less capacitance on the guard drive.
- Leakage from the bias posts goes to chassis instead of into the plane. With GUARD ON, the plane is the driven guard, and leakage into it would load the 617's guard output.

The bushings sit close to the rib's inner face, so check the screw-hole positions against the rib before drilling. The block is rated for vacuum-tube voltages, so the 617's 300 V guard limit is not a concern for it. It is kept off the HI node for leakage reasons only: anything that needs PTFE-grade insulation goes on the removable module.

### Screw access from below
With the fixture on 80 mm rails, the screws are driven from underneath. Inboard rails leave all six heads outside the rails, so they can be reached from the side with a stubby driver. The CAD will add a driver-access envelope under each screw and check it for interference.

### Rail height and cable bend
The rails are set at 80 mm, and a generous 50 mm allowance covers each mated plug and its strain relief. That leaves about 30 mm for the cable to turn from vertical to horizontal and leave along ±X. That's marginal for a triax cable, whose minimum bend radius is typically several times its diameter. Mock it up with the real cable. If it's tight, raise the rails to about 90 mm or use a right-angle plug.

### Turret allocation
The terminal block replaces the four aux turrets. The input turrets have moved onto the module's left edge, so the 16 Keystone 11306 turrets are allocated as 8 on the module and 8 spare. The 11306 bushing is 4.19 mm long, so it needs a blind hole in the 6.7 mm PTFE plate. Test the press fit in a PTFE coupon first, because PTFE creeps.

### Arithmetic in the README
All of the README's numbers check out:

- 1 fF/s at 10 V gives 10 fA.
- 10 fA at 10 V is 1 PΩ.
- The +V, −V, −V, +V weights cancel a constant offset and linear drift.
- 10 mV across 10 GΩ and 100 pF × 10 mV/s both give 1 pA.

One addition: at 10 mV, a 100 µV source or thermoelectric offset is a 1 % error, so measure the applied voltage at the resistor with the source connected.

## Open items
- Measure the casting's inside width at the rim, because the drawing and the floor test disagree (E2).
- Locate the terminal block bushings from the block's short edge, and check that their lid holes clear the rib (T6).
- Confirm the post layout: 14.5 mm end offsets on a 133.6 mm block imply a 9.5 mm pitch for 12 posts, not 10 (T2–T3).
- Mock up the triax cable bend under the 80 mm rails (K2–K3).
- Check whether the FR-4 is double-sided, and how the reverse face is connected (S2).
