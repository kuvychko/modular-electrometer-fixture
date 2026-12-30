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
| Plane connection | The plane is tied permanently to INNER: the INNER lead's ring terminal is clamped under the hex nut of an M3 stud on an FR-4 tab. A wrench removes it, for the cable-only commissioning test |
| Plane-to-chassis link | A braided copper strap (solder wick) with M3 ring terminals, between the plane stud and an M3 stud in the lid. One end is bolted permanently to the plane stud. The free end parks on the same stud or moves, with a knurled brass thumb nut, to the chassis stud. On the chassis stud it ties INNER to chassis, so GUARD OFF only |
| Terminal block | The 32 × 134 mm fiberglass block with 2 × 12 posts replaces the auxiliary turret strip. It mounts directly on the lid (chassis), across the full width, with 4-40 screws into its own bushings |
| Connector cutouts | D holes per each datasheet (BJ770, BNC, bananas), flats facing the nearer lid end. Drill undersize and hand-file to size; see `hardware/mechanical/README.md` |
| PTFE accessory holes | A sparse 3 × 3 grid of tapped M3 through holes at 20 mm pitch, centred on the plate, at least 24 mm from any turret. Drilled through the same jig, which trades its central window for four small sight windows. Tapped by hand with the tap in a pin vise; a printed tapping jig was tried and dropped as no help. Nylon or PEEK screws by default |
| Datasheets | Linked from `hardware/bom.csv` and kept locally in a git-ignored `datasheets/` folder, not redistributed |
| Licenses | CERN-OHL-P-2.0 for hardware, MIT for software, CC-BY-4.0 for documentation and data |
| CAD | SolidWorks generator (C#, COM API), adapted from the altitude-alerter project, built after measurement |

## Findings

### Six lid screws, not four
The 1550H lid has six M3.5 × 12 screws: one at each corner, on a 206 × 130 mm pattern, and one at the middle of each long side. The rails and the driver access have to clear all six. The casting has internal bosses for the mid-side screws at X = 0. The drawing puts 124.84 mm between them. The 110 mm wide FR-4 clears them with about 7 mm per side, so it needs no notches.

### Length budget
The lid's inner retainer rib has an outline of 209.76 × 133.76 mm with 1.51 mm walls, which leaves about 206.7 mm of clear length. Everything mounted on the lid, including connector bodies and nuts, has to fit inside the rib. A first paper budget of 28 / 20 / 100 / 32 / 30 mm came to 210 mm, which looked about 3 mm over. Two physical test fits settled this. On the casting floor ([photo](images/enclosure-fit.jpg)) and laid on the lid with calipers for scale ([photo](images/lid-layout.jpg)), the PTFE plate and terminal block fit with about 30 mm clear at each end inside the rib. The chosen positions are:
- PTFE plate (102 × 102 as received) at X = −71 … +31, on an FR-4 plane at −77 … +33
- terminal block at +40 … +72
- triax at −88, with the chassis stud at (−95, −95) and the FR-4's stud tab at the near-left corner
- the four excitation connectors (three bananas and the isolated BNC) in one row at +88, mounted on the lid. From the far wall: BNC, red (BIAS), blue (AUX), black (COM). The first layout had black in the middle. Rev A was built with blue there, and the design now follows it. The three jacks are the same part, so the holes don't change

The FR-4 stays well clear of the bananas, whose bodies rise about 23 mm above the lid.

### Lid thickness and the triax bulkhead
The lid plate measures 3.0 mm, and the BJ770's maximum panel thickness is 0.125 in (3.18 mm). It fits, but only on the bare natural finish. Don't paint, powder-coat or shim the area around the triax hole. The Pomona 5931 accepts panels up to about 7 mm, and the BNC thread is long enough.

### Terminal block width
The drawing gives an inside width of 136.84 mm at the rim. The 124.84 mm figure in section A-A is most likely the width between the two mid-side bosses, not the floor width. That would mean each boss stands about 6 mm proud of the wall. A 2° draft over 101 mm narrows each side by only about 3.5 mm. The fit is settled by a simpler comparison. The block measures 133.6 mm, slightly shorter than the rib's outer width (133.76 mm), and its bushings lift it above the rib. Whatever clears the rib therefore clears the block, and a trial fit on the lid confirmed it. The block's X range clears the corner bosses (X ≈ ±103) and the mid-side bosses (X = 0).

### Terminal block mounting
The block has two aluminum bushings (Ø4.5 × 6.4 mm, 4-40 thread), on its width center line and 4.8 mm from each short edge. Its posts form two aligned rows of 12, at a 10.0 mm pitch with the rows 22.5 mm apart, symmetric on the plate. Its swaged turret tails protrude only 0.35 mm underneath. It mounts **directly on the lid** with two 4-40 screws from below. The plate sits 6.4–9.8 mm above the lid, with about 6 mm of air under the tails, clearing the 3.6 mm rib it overhangs at each end. Mounting it on the lid rather than on the FR-4 was chosen for three reasons:
- The FR-4 shrinks to the module footprint with no boss notches.
- A smaller plane means less capacitance on the guard drive.
- Leakage from the bias posts goes to chassis instead of into the plane. With GUARD ON, the plane is the driven guard, and leakage into it would load the 617's guard output.

The bushing centers land about 62 mm either side of the width center line, about 1 mm inside the rib's inner face. Transfer-punch the lid holes from the block itself, not from a drawing. The block is rated for vacuum-tube voltages, so the 617's 300 V guard limit is not a concern for it. It is kept off the HI node for leakage reasons only: anything that needs PTFE-grade insulation goes on the removable module.

### Screw access from below
With the fixture on 80 mm rails, the screws are driven from underneath. Inboard rails leave all six heads outside the rails, so they can be reached from the side with a stubby driver.

### M4 thumb screws (planned upgrade)
M3.5 thumb screws are hard to find, so the lid screws stay as the supplied M3.5 × 12 for now. The design keeps room for M4 knurled thumb screws instead. The model carries a Ø16 × 8.5 head envelope under each lid screw (DIN 464 size class, the largest common M4 knurled head), and the interference check keeps the rails and beams out of it. The corner screws are beyond the rail ends and have plenty of room. The mid-side screws are the limit: their heads come 2 mm from the rails' outer faces. That is enough, because the head is pinched from the ±X sides and the outboard side, along the rail. A larger head would need the rails moved inboard. The upgrade:
- Drill the six lid holes from Ø4.1 to Ø4.5.
- Drill the casting bosses Ø3.3 and tap M4. The Ø9 bosses keep 2.5 mm of wall.
- Use a 10–12 mm thread: 7–9 mm into the boss, the same reach as the supplied screws. Measure the boss hole depth (E9) before going longer.
- Choose steel or stainless. A black-anodized aluminum head insulates, and the screws are part of the casting-to-lid bond.

`SwBuild check` asserts the head clearance, the boss wall and the thread reach.

### Rail height and cable bend
The rails are set at 80 mm. The mated triax plug is about 25 mm long, which leaves about 55 mm for the cable to turn from vertical to horizontal and leave along ±X. That is comfortable. The mated BNC and banana plugs are about 20 mm, leaving about 60 mm for their more flexible leads.

### Rail construction
Each rail is a four-panel Warren truss, 15 mm thick: an 11.4 mm top flange against the lid, a 13 mm bottom flange, solid 17 mm end posts, and 5 mm diagonals at about 56°. The bottom edge is recessed 1.5 mm between the end posts, so each rail stands on its two posts only and a slightly warped print cannot rock. The recess is part of the flat print profile, so it needs no support or draft. Rubber feet are optional: the rails reach the bench on their own, so the lid stays 80 mm up without them. Self-adhesive bumpers about 12 mm across fit the end posts if the fixture needs more grip. The triangular windows go through the thickness, with their corners rounded to 4 mm so the joints carry no sharp stress raisers. That leaves the rail about half open. It prints on its side (one 190 × 80 face on the bed), so every window is a vertical hole and nothing needs support. The first design hollowed the rail from below with open cells. It worked, but it looked solid from every side but the bottom and saved less material.

Three M4 × 10 screws per rail go down through Ø4.5 holes in the lid into M4 knurled inserts (8 long × 6 OD, in Ø5.6 holes) in the top flange, at X = −55, 0 and +55. They engage 7 mm of the 8 mm insert. M4 replaced the first choice of M3 heat-set inserts as the sturdier joint for something that carries the whole fixture. The screw heads sit on the lid under the FR-4, so fit the rails before the stack. Pockets in the rail tops clear the FR-4 standoff screw heads. The chassis stud's screw head lies between the rails, so it needs none.

Two cross beams tie the rails together at the bottom, so the pair stands as one frame and does not rack. They sit at X = ±60. The solid end posts were the obvious place, but the cable drops at X = ±88 come straight down there, so the beams moved inboard, where cables never go. To carry their screws away from the posts, the bottom flange grew from 5 to 13 mm, the same depth as the beams. The truss became a fixed four-panel layout (`rails.panels`) instead of a fixed 60° angle, which would have gone to five asymmetric panels with the deeper flange. The beams are printed as part of `rail-far`, standing straight up when it lies on its outer face. `rail-near` is screwed to their ends: M4 × 16 screws go through counterbores into M4 × 8 × 6 knurled inserts, the same inserts as the lid joint.

### Turret allocation and PTFE drilling
The terminal block replaces the four aux turrets. The input turrets are on the module's left edge. The 16 Keystone 11306 turrets are allocated as 8 on the module, 1 in a test position on the plate's right edge, and 7 spare.

The plate as received is 102 × 102 × 6.7 mm, and it is used at that size. The 11306 datasheet asks for a 0.136 in (3.45 mm) hole with a 60° entry chamfer to 0.160 in, for a Ø3.76 × 4.19 mm PTFE bushing: about 0.3 mm of interference. The holes go through the plate. The bushing fills the top 4.19 mm, and a through hole clears chips while drilling and lets a turret be pushed out from below.

There was no PTFE coupon to test on, so the layout includes a ninth turret position on the right edge that can be spared for a fit test.

**Outcome on Rev A.** The simple sequence worked. A printed jig located 1.5 mm pilot holes at all 22 positions (9 turrets, 4 standoffs, 9 M3 grid holes). The turret holes were then opened straight to 3.5 mm and the M3 grid holes to 2.5 mm, and every hole got a light chamfer. The turrets pressed in with light pressure, using the printed press tool with the drill press as an arbor press, and the fit is excellent and firm. The intermediate 3.0, 3.3 and 3.4 mm steps planned earlier are not needed, and neither is a #29 drill or a reamer. The 3.5 mm drill also gives clearance for the M3 standoff screws. The procedure is in `hardware/mechanical/README.md`.

### Plane link studs and the FR-4 tab
The plane link uses knurled brass thumb nuts (M3, Ø11 × 6.5 mm, through hole) on two M3 studs, with a braided copper strap between them. Each stud has its own hex nut, so the screw stays put when the thumb nut comes off. The chassis side fitted easily: the strip between the rib and the FR-4 edge (X −103 … −77) is open full height. The plane side did not fit. The FR-4 extends only 6 mm past the PTFE plate at the left edge and 4 mm along the sides, and an Ø11 nut needs 6.5 mm from its stud to the plate edge. Under the plate, the 10 mm gap above the FR-4 cannot take the 11.3 mm stack (two terminals, hex nut, terminal, thumb nut), and the nut could not be reached there anyway.

The FR-4 therefore gained a 12 × 22 mm tab at its near-left corner (X −89 … −77, from the near edge up to Y −101). The plane stud sits on it at (−83, −112), 6.5 mm clear of the PTFE plate and 4.5 mm clear of the nearest standoff. The chassis stud moved from (−88, −110) to (−95, −95). That spot is 2.5 mm clear of the FR-4 in plan, 14.6 mm clear of the triax nut and 2.9 mm inside the rib. It is also between the rails, so the rail pocket it used to need is gone. The studs are 21 mm apart. The tab stays well away from the triax-to-turret wiring, which runs along Y ≈ −58 … −78. Both studs are M3 × 12 pan head. The plane stud's stack is the braid's fixed terminal, the INNER lead's terminal, the hex nut, the parked terminal and the thumb nut, which leaves 5.6 mm of thread in the thumb nut. The chassis stud leaves 5.3 mm. `SwBuild check` asserts these clearances and engagements. The model shows the free terminal parked on the plane stud.

### Plane tied to INNER
A selectable plane link (LO, INNER or chassis) was considered and dropped. On the 617 the inner shield carries input LO with GUARD OFF and the driven guard with GUARD ON. A plane tied to INNER therefore follows the right node in every configuration by itself, and a separate LO / INNER selector would only add a way to get it wrong: LO selected with GUARD ON ties the guarded plane to LO. The plane is also never left floating. Two states are given up. One is the plane on chassis with INNER driven as guard, which is niche and which the braid could not do safely anyway. The other is the plane disconnected from the guard, which the commissioning test needs to compare the cable alone with the plane attached. The INNER lead is therefore clamped under the plane stud's hex nut rather than soldered: permanent in use, removable with a wrench for that test. The remaining hazard is the braid on the chassis stud with GUARD ON, which shorts the guard drive to chassis. The chassis stud is labelled GUARD OFF ONLY.

### Arithmetic in the README
All of the README's numbers check out:

- 1 fF/s at 10 V gives 10 fA.
- 10 fA at 10 V is 1 PΩ.
- The +V, −V, −V, +V weights cancel a constant offset and linear drift.
- 10 mV across 10 GΩ and 100 pF × 10 mV/s both give 1 pA.

One addition: at 10 mV, a 100 µV source or thermoelectric offset is a 1 % error, so measure the applied voltage at the resistor with the source connected.

### As-built wiring
The HI and INNER wires (26 AWG solid, PTFE insulated) are wrapped around the two PTFE-insulated turrets at the plate's left edge, as designed, but not soldered to them. INNER goes to the plane stud first, detachable as designed, and a second wire takes it on to its post. The plane still follows INNER and the braid is parked, so the circuit is the one designed. The red jack's wire goes to the module and the black jack's to the INNER wire, each around one terminal block post on the way. The blue jack and BNC are not wired yet.

The 617's voltage source is isolated from input LO. The excitation wiring therefore needs one bond from V-source LO to INNER, which the original wiring table did not mention. It is the wire from the black jack to the INNER wire on the PTFE plate, with V-source LO on that jack. Remove it before switching GUARD ON. See [`hardware/electrical/README.md`](../hardware/electrical/README.md).

## Open items
- None for the base geometry. The FR-4 is single-sided (copper up, facing the PTFE), so there is no reverse face to connect.

The measurements are complete enough to start the CAD (phase 2).
