# Modular Electrometer Fixture

A shielded, modular test fixture for low-current, charge, high-resistance and high-impedance voltage measurements with a Keithley 617.

**Rev A built · electrical commissioning underway.** The fixture is assembled and connected to a 617, with HI, INNER, and the red and black jacks wired. The blue jack and BNC are not wired yet. No leakage floor or voltage rating has been established.

<table>
  <tr>
    <td width="42%"><img src="docs/images/fixture-in-use.jpg" alt="The closed fixture on its white printed rails, standing on a Keithley 617, with red and black leads plugged in underneath"></td>
    <td width="58%"><img src="docs/images/fixture-open-leakage-test.jpg" alt="The open fixture from above: triax at the left, white PTFE plate over the copper plane, terminal block, and the BNC, red, blue and black jacks at the right"></td>
  </tr>
  <tr>
    <td><b>Closed, on the bench.</b> The fixture stands on the 617, with the voltage-source leads plugged in underneath. Zero check is on, so the display is not a measurement.</td>
    <td><b>Open, wired for the PTFE leakage test.</b> The triax is at the left. The HI wire (upper left) and the red jack's wire (top) end separately on the PTFE plate, with no device fitted.</td>
  </tr>
</table>

- **Measured so far:** [Experiment 00, the instrument and cable baseline](experiments/00-triax-cable-comparison/README.md). It covers the 617 alone, two triax cables, and both cables in the empty, unwired enclosure. The better cable, a Belden 9222 with its faulty end cut off, adds no detectable offset and is as quiet as the 617.
- **How it is wired:** [wiring and return paths](hardware/electrical/README.md), as built, without and with a voltage source. A 1 GΩ, 2 % resistor read 0.998 to 0.999 GΩ in the closed fixture.
- **Next:** leakage across the PTFE at ±10 V.

## How much of the signal comes from the fixture?

Suppose a conductor sits at 10 V relative to a sensitive input. If the mutual capacitance changes by just 1 fF in a second, the average displacement current is 10 fA. Moving a cable to close a box could change the very signal we're trying to measure.

That's why this box is upside down. The flat lid of a Hammond 1550H becomes a stationary work surface on two permanent printed rails. The cables plug in underneath. The deep aluminum casting lifts straight off, leaving the sample, wiring and cables in place.

The first job is to measure the instrument, the cable and then the fixture itself. Once we know what it contributes, we can use the same platform to compare two ways of generating a picoamp, study dielectric relaxation or measure charge by induction.

> [!WARNING]
> Rev A is intended for low-energy bench experiments with controlled low voltages. The Keithley 617 can put up to 300 V on the inner triax shield in guarded operation. Keep hazardous sources and guarded resistance measurements out of the initial build. Disable sources, discharge stored energy and verify safe potentials before opening the shield or changing links. This design has no interlock. See the [617 guarding instructions](https://www.manualslib.com/manual/1313241/Keithley-617.html?page=30).

## Mechanical design

The device under test (DUT) sits on a removable 102 × 102 × 6.7 mm PTFE plate. A copper-clad FR-4 plane underneath carries the plate. The triax HI lead lands on a PTFE-insulated turret at the plate's left edge, so the input connection is part of the module. At the excitation end, a 32 × 134 mm fiberglass terminal block with two rows of 12 posts mounts directly on the lid, for bias, excitation and reference networks. This lets the input wiring and excitation wiring stay with the base when the experiment changes.

<table>
  <tr>
    <td width="50%"><img src="hardware/mechanical/out/fixture-exploded.png" alt="Review assembly with the casting lifted 150 mm straight up off the base"></td>
    <td width="50%"><img src="hardware/mechanical/out/fixture-open.png" alt="The base with the casting removed: PTFE plate on its FR-4 plane, terminal block and excitation connectors on the lid, truss rails below"></td>
  </tr>
  <tr>
    <td><b>The shield lifts off.</b> The casting rises straight up. The lid, rails, PTFE module, terminal block and every cable stay put.</td>
    <td><b>The open base.</b> The PTFE plate on its FR-4 plane at the left, the terminal block and excitation connectors at the right, and the truss rails with their cross beams below.</td>
  </tr>
  <tr>
    <td colspan="2"><img src="hardware/mechanical/out/fixture-plan.png" alt="Plan view of the base, triax on the left, far wall at the top"></td>
  </tr>
  <tr>
    <td colspan="2"><b>Plan view, from the experiment side.</b> The triax is at the left, the far wall at the top. Across the PTFE plate are the eight module turrets, the right-edge test turret, the 3 × 3 M3 accessory grid and the four corner standoffs. Then come the terminal block's 2 × 12 posts and the excitation row: BNC, red, blue, black. The render still shows the earlier order, with black in the middle.</td>
  </tr>
</table>

The renders come from the SOLIDWORKS review model that [`hardware/mechanical`](hardware/mechanical/README.md) generates from `params.json`. Colours follow the [colour key](hardware/mechanical/README.md#colour-key): orange PLA rails, aluminium lid, copper plane on green FR-4, white PTFE, a translucent casting.

### Assembly from the bench upward

| Part | Function | Design detail |
|---|---|---|
| Two permanent printed side rails (PLA) | Carry the base and give cables room to turn | Run lengthwise, inboard of the six lid screws. Both ends stay open for cable exits. Truss with rounded triangular windows, printed on its side without supports; M4 × 10 screws down through the lid into M4 × 8 × 6 knurled inserts. Two cross beams, printed standing up on one rail, are screwed to the other at the bottom. Each rail stands on its two end posts (bottom edge recessed 1.5 mm between them); stick-on rubber bumpers optional. Independent fasteners |
| Original aluminum lid | Supports the entire assembly | 3.0 mm plate, 3.6 mm retainer rib facing up. All five connectors mate from below. One M3 chassis stud inside the shield for the plane link |
| Fiberglass terminal block | Bias, excitation and reference wiring | Mounts on the lid on its two 6.4 mm aluminum bushings with 4-40 screws, across the full width. 2 × 12 turret posts |
| Nylon M3 standoffs (10 mm) | Separate copper from chassis | Check both faces, screw heads and exposed edges |
| Copper-clad FR-4 (about 110 × 110) | Carries the module and provides a plane tied to INNER | A tab at the near-left corner carries the M3 plane stud for the INNER lead and the braided link |
| Nylon M3 standoffs (10 mm) | Carry the PTFE plate above the plane | |
| Removable PTFE plate | Carries the experiment | Four corner fasteners and a 3 × 3 grid of tapped M3 holes. All screws and standoffs here are nylon, not metal. Nylon screws in the grid [lightly hold the device](hardware/electrical/README.md#with-the-617s-voltage-source) |
| Deep aluminum casting | Shields the experiment | Lifts vertically with no signal connections attached |

### Layout

Looking down on the open fixture, put the triax at the left end and the excitation connectors at the right. Keep the HI connection short. The terminal block on the right takes bias networks and reference components.

<img src="docs/images/lid-layout.jpg" alt="PTFE plate and terminal block laid on the lid, calipers for scale" width="420">

The photo shows the PTFE plate and terminal block laid on the lid, with the triax end at the top. The FR-4 plane goes under the PTFE plate only. The terminal block mounts directly on the lid. An [earlier test fit](docs/images/enclosure-fit.jpg) on the casting floor, the narrowest part of the cavity, confirmed the terminal block fits across the width. X is measured from the length mid-line. The positions come from the [measurement sheet](hardware/mechanical/measurements.md).

| Region from left to right | X range | Mounting surface |
|---|---:|---|
| Triax bulkhead (center −88), the chassis stud, and the FR-4's stud tab | rib … −77 mm (tab to −89) | Aluminum |
| Removable experiment, with HI on a left-edge turret | −71 … +31 mm | PTFE over FR-4 |
| Terminal block, across the full width | +40 … +72 mm | Fiberglass on the lid |
| Three banana jacks and isolated BNC in one row (center +88) | +72 mm … rib | Aluminum |

The FR-4 plane, about −77 … +33 mm and 110 mm wide, sits under the PTFE plate only. A 12 × 22 mm tab at its near-left corner, outside the plate's footprint, carries the plane stud. At 110 mm wide it clears the mid-side screw bosses, which stand about 6 mm proud of the walls, so it needs no notches. The plane is also kept small, which limits its capacitance when it is driven as a guard. Lid-mounted parts must stay inside the lid's retainer rib, which is about 206.7 mm long. The [measurement sheet](hardware/mechanical/measurements.md) fixes the final positions.

Keep the PTFE plate centered across the width. Start the CAD model with an 85 × 85 mm square mounting pattern, giving 7.5 mm edge offsets. Check fastener access and terminal clearance before adopting that pattern for future modules. A sparse 20 mm grid for M3 accessories leaves space for axial components and custom electrode holders.

### Design details

Most of these notes were written before the build, so some still read as plans.

- **Rails.** Mock up the actual mated triax plug, strain relief and relaxed cable bend. Try 80–100 mm of clearance first. Allow room to turn the coupling by hand and to route the cable without side load. Test stability with the casting removed.
- **Shield closure.** The lid has six M3.5 screws: four at the corners and one at the middle of each long side. Preserve access to every one of them from below. Rev A uses the M3.5 × 12 screws supplied with the box. The design keeps room for an upgrade to M4 knurled thumb screws (heads up to about Ø16 × 8.5, DIN 464 size class): the model carries a head envelope under each screw, and the rails clear it by 2 mm. The upgrade drills the lid holes out to Ø4.5, drills the casting bosses Ø3.3 and taps them M4. Use a thread of 10–12 mm, which reaches 7–9 mm into the boss. Use steel or stainless screws, not anodized aluminum, so they don't insulate the casting from the lid. Check that a driver can actually reach the screws with the fixture on the bench. If access is awkward, test a short right-angle driver or change the foot geometry. Verify electrical continuity between casting and base after each closure.
- **Stack height.** Use 10 mm nylon standoffs from the lid to the FR-4 and from the FR-4 to the PTFE. Then the FR-4 sits at 10–11.6 mm above the lid plate and the 6.7 mm PTFE plate at 21.6–28.3 mm, with turret tops at about 36.7 mm. Check terminal tails, fasteners, the tallest DUT and the path of the descending shield.
- **Terminal fit.** The Keystone 11306 uses a 0.136 in (3.45 mm) mounting hole with a 60° entry chamfer. Its Ø3.76 × 4.19 mm PTFE bushing fills the top of a through hole in the 6.7 mm plate. On the Rev A plate, 1.5 mm pilots through the printed jig, opened to 3.5 mm and lightly chamfered, gave a firm press fit. See the [drilling procedure](hardware/mechanical/README.md#drilling-the-ptfe-plate). A ninth turret position on the plate's right edge is there for a fit test. Keep these holes separate from tapped M3 holes.
- **Terminal block.** Mount it directly on the lid, with two 4-40 screws from below into its 6.4 mm aluminum bushings. The swaged tails protrude only 0.35 mm, so the block plate sits at 6.4–9.8 mm with about 6 mm of air below it. It clears the 3.6 mm rib it overhangs at each end. Its posts reach about 18.3 mm. The bushings sit 4.8 mm from the block's ends, about 1 mm inside the rib's inner face, so transfer-punch the lid holes from the block itself. Bias leakage from the block goes to chassis, not into the plane, so it never loads the guard drive.
- **Plane link.** A short braided copper strap (solder wick) with an M3 ring terminal at each end joins two M3 studs. Each stud is a pan-head screw from below, locked by a hex nut on top, and takes a knurled brass thumb nut (M3, Ø11 × 6.5 mm, through hole). The plane stud is an M3 × 12 up through the FR-4 tab at (−83, −112). Under its hex nut, it clamps the braid's fixed terminal on the copper and, on top of that, the ring terminal of the INNER lead from the module's left-edge INNER turret. That ties the plane to INNER permanently. Only a wrench removes it, for the cable-only commissioning test. The chassis stud is an M3 × 12 up through the lid at (−95, −95), with a star washer on the bare aluminum under its hex nut. The free terminal either parks on the plane stud under the thumb nut, so the plane follows INNER alone, or moves with the thumb nut to the chassis stud, which ties INNER to chassis (GUARD OFF only). Label the chassis stud GUARD OFF ONLY. The studs are 21 mm apart, which leaves finger room between the nuts. The thumb nut on the plane stud clears the PTFE plate by 6.5 mm. Cut the braid to about 35 mm between hole centres, so it reaches the chassis stud and folds back on itself when parked. Keep the chassis stud separate from the triax shell bond, so the link can be moved without disturbing the chassis bond.
- **Triax panel thickness.** The lid plate is 3.0 mm, and the BJ770 accepts at most 3.18 mm. Keep the natural finish, and never coat or shim around the triax hole.
- **Drawing orientation.** Dimension from one datum on the experiment side. Every template in `hardware/mechanical/out/templates/` names its viewing side and the triax end. Test a paper print against the inverted lid to catch mirrored holes.

## Electrical design

The aluminum shell shields the experiment. The copper plane follows INNER, which is input LO with GUARD OFF and the driven guard with GUARD ON, to control leakage paths and capacitive coupling. Keep chassis, measurement return and the inner shield individually identifiable throughout the build.

The table is the full plan. So far HI, INNER, the plane, the chassis, and the red and black jacks are connected. Each jack's wire passes one post on the terminal block on its way to the module. [Wiring and return paths](hardware/electrical/README.md) shows the as-built circuit and which bonds appear when a source is added.

| Interface | Label | Connection |
|---|---|---|
| Triax center | HI | Short supported lead to a PTFE turret on the module's left edge. *As built:* 26 AWG PTFE-insulated wire wrapped around a PTFE-insulated post on the plate |
| Triax inner shield | INNER | Dedicated point, a turret on the module's left edge, whose function depends on the 617 setup |
| Triax outer shield | CHASSIS | Bond to the aluminum base and verify continuity to the casting |
| Black banana | COM | Measurement return with provision for a separate lead to 617 COM |
| Red banana | BIAS | External excitation, routed to the terminal block |
| Blue banana | AUX | Independent connection for the experiment |
| Isolated BNC | EXCITATION | Center and shell routed separately to the terminal block |
| Copper plane | PLANE | Tied permanently to INNER through the INNER lead under the plane stud's hex nut, on the FR-4 tab. It follows LO with GUARD OFF and the guard with GUARD ON |
| Chassis stud | CHASSIS LINK | M3 stud in the lid inside the shield. The braided link's free end lands here, under the thumb nut, to tie the plane, and so INNER, to chassis. GUARD OFF only |

Check the complete two-lug to three-lug cable and bulkhead contact mapping with the instrument disconnected. Confirm that the installed BNC shell is isolated from the base. Repeat the return-path check with the intended source connected, since an earth-referenced generator can tie the BNC shell to chassis.

### Keithley 617 configurations

The plane is tied to INNER, so it follows the GUARD switch without a separate selector. Only the braid's free end changes.

| Measurement | Rear V, Ω GUARD switch | Inner shield, and so the plane | Braid free end |
|---|---|---|---|
| Current or charge | OFF | Input LO | Parked |
| Unguarded voltage | OFF | Input LO | Parked, then compare with it on the chassis stud |
| Guarded low-voltage measurement | ON | Driven guard following HI, after verifying guard loading | Parked. Never on the chassis stud |

With GUARD ON, run a separate return to the instrument COM terminal. A permanent jumper between INNER and COM would short the guard drive to the return. Check the link position and switch setting together before every run. The free end of the braid is always visible, either parked on the plane stud or on the chassis stud. Never route the driven guard to an exposed banana jack or the enclosure. In particular, park the braid on the plane stud before switching GUARD ON. With the plane tied to INNER, the braid on the chassis stud shorts the guard drive to chassis. With GUARD ON, the plane, its stud and the thumb nut sit at the guard potential, which follows HI.

Start with a passive plane. Before driving the full plane, compare settling and stability with the cable alone and with the plane attached. For the cable-only run, take the INNER lead's terminal off the plane stud and insulate it, then refit it under the hex nut. If the FR-4 is double-sided, document the connection of both faces. A grounded reverse face can add substantial capacitance to the guard drive.

## Rev A parts

The parts list with quantities, part numbers, datasheet links and status is in [`hardware/bom.csv`](hardware/bom.csv). The main parts:

| Qty | Item | Manufacturer or specification |
|---:|---|---|
| 1 | Die-cast enclosure | [Hammond 1550H drawing](https://www.hammfg.com/files/parts/pdf/1550H.pdf) |
| 1 | Three-lug triax bulkhead | Trompeter BJ770 |
| 1 | Isolated BNC bulkhead | [Amphenol 031-10-RFXG1](https://www.amphenolrf.com/en-us/part/031-10-rfxg1/1690/) |
| 3 | Sheathed banana jacks | Pomona 5931-2 red, 5931-0 black, 5931-6 blue |
| 16 | PTFE-insulated solder terminals | [Keystone 11306](https://www.keyelco.com/product.cfm/Top-Mount-Double-Turret/11306/p/509/id/515/c_id/935/product_id/3261), including spares |
| 1 | Terminal block | 32 × 134 mm fiberglass, 2 × 12 turret posts (on hand, maker unknown) |
| 1 | PTFE plate | 102 × 102 × 6.7 mm (as received) |
| 1 | Copper-clad FR-4 | About 110 × 110 × 1.6 mm |
| 1 | Triax cable | Two-lug instrument end to three-lug fixture end |
| 2 | Printed side rails | PLA, with threaded inserts; optional stick-on rubber bumpers |
| As fitted | Mounting and wiring hardware | Nylon M3 standoffs and screws, two M3 link studs with hex nuts and knurled brass thumb nuts, a braided copper link with M3 ring terminals, wire and chassis bonding hardware |

The 16 terminals are allocated as eight on the removable module and eight spares. Turrets on the module's left edge take HI and INNER, wired flexibly from the triax. Install only the terminals that serve a defined purpose.

## Build and commissioning

1. Fill in the [measurement sheet](hardware/mechanical/measurements.md) for the casting, lid, terminal block and connector hardware. Mock up the complete underside with cables plugged in. Check access, stability and the shield removal path.
2. Fit the rails and bulkheads to the base. Verify the contact map, chassis bond and isolation before installing the experimental hardware.
3. Fit the terminal block, the chassis stud and the isolated backplate. Record an empty-fixture baseline, with the HI lead unterminated and supported in air, before adding the PTFE module.
4. Install the clean PTFE module, record a second baseline and photograph the wiring and plane link. Keep flux residue and fingerprints away from high-impedance surfaces.
5. Run the tests below. Publish the measured geometry, wiring revision and results together so another builder can reproduce the setup.

### What does the fixture add?

| Test | Controlled comparison | Observable |
|---|---|---|
| Background | Manufacturer-recommended instrument baseline, shielded cable end, empty fixture, then blank module | Offset, drift and scatter at each stage |
| Shielding | Same wiring with casting off and secured, sources disabled | Noise and settling after each change |
| Cable sensitivity | Fixed cable versus repeatable gentle movement | Peak transient and recovery time |
| Leakage | Blank module with a defined bias electrode, HI separated by the intended gap | Settled current versus voltage and polarity |
| Dielectric memory | Return the bias to zero after a fixed dwell | Residual current versus time |
| Repeatability | Remove and reinstall the same module | Run-to-run variation |

For the leakage test, use current mode with GUARD OFF. Hold the bias geometry fixed and apply equal-duration **+V, −V, −V, +V** blocks. Record the full transient and average the same settled window in each block. With equally spaced block means, the polarity-dependent current estimate is

$$
I_{\mathrm{odd}} = \frac{I_1-I_2-I_3+I_4}{4}.
$$

This cancels a constant offset and linear drift. Polarity-dependent settling can still mimic leakage. Repeat with longer dwell times and reversed starting polarity. Compare against a control with the same source and cable arrangement.

The initial design goal is **less than 10 fA of incremental leakage at 10 V** for a documented blank geometry, equivalent to more than 1 PΩ for an ohmic path. Report an uncertainty interval or upper bound when the background limits resolution. A near-zero mean alone cannot establish that the fixture meets the goal.

Record instrument settings, integration time, range, zero procedure, cable placement, plane connection, temperature, relative humidity, bias history and time since handling. Keep raw timestamps and readings alongside the analysis.

## First experiments

**Make 1 pA two ways.** Apply 10 mV across two nominal 5 GΩ resistors in series. Then drive a 100 pF capacitor with a 10 mV/s ramp. Compare the currents predicted by $I=V/R$ and $I=C\,dV/dt$. At 10 mV, a 100 µV offset is a 1 % error, so measure the applied voltage at the resistor with the source connected. Reverse both stimuli. Measure the actual ramp slope and component values, and exclude ramp reversals from the steady-current estimate.

**Watch a dielectric relax.** Give two capacitors the same charging and discharge history. Compare their residual current curves and repeat with a different charging time. Run the blank fixture through the same sequence.

**Measure charge by induction.** Replace the plate with an insulated Faraday cup. Record insertion, grounding, isolation and withdrawal of a charged object without touching the cup. This module will need a separate shielding and access arrangement.

## Repository layout

Directories are added as the corresponding work becomes available. Entries marked *planned* don't exist yet.

| Path | Contents |
|---|---|
| `README.md` | Design overview, build status and entry points |
| `docs/design-review.md` | Rev A review findings, decisions and open items |
| `docs/images/` | Photographs of parts and assemblies |
| `hardware/bom.csv` | Parts list, quantities, part numbers, datasheet links and status |
| `hardware/mechanical/measurements.md` | Caliper measurements that drive the CAD |
| `hardware/mechanical/` | SolidWorks generator, `params.json`, review assembly exports (STEP, PNG), colour key, printable parts (3MF) and 1:1 fabrication templates (PDF) |
| [`hardware/electrical/`](hardware/electrical/README.md) | Wiring and return paths, without and with a voltage source, and the DMM checks |
| `modules/` | *Planned:* one directory per interchangeable assembly, beginning with `general-purpose/` |
| [`experiments/00-triax-cable-comparison/`](experiments/00-triax-cable-comparison/README.md) | Instrument and cable baseline: offset, noise and settling of the 617 and two triax cables, including runs in the empty, unwired enclosure. Has a 5-second trace and the code that analyses it |
| `experiments/01-fixture-baseline/` | *Planned:* protocol, run metadata, representative data, analysis and figures |
| `experiments/02-picoamp-comparison/` | *Planned:* resistive and capacitive current comparison |
| `software/` | *Planned:* shared acquisition and analysis utilities, once multiple experiments use them |
| `LICENSES/` | License texts |

Keep each experiment readable on its own. Give it a short README with the question, wiring photograph, procedure, result and limitations. Tag the hardware revision used for each run. Keep large raw captures in versioned release assets or a data archive with checksums. Publish a small example dataset in the repository so readers can rerun the analysis.

**First release milestone.** A second builder can make the base and general-purpose module from the released drawings, verify the wiring, and reproduce the blank-fixture experiment with a documented uncertainty estimate.

## License

- Hardware design files (`hardware/`, `modules/`): [CERN-OHL-P-2.0](LICENSES/CERN-OHL-P-2.0.txt)
- Software, including the CAD generator: [MIT](LICENSES/MIT.txt)
- Documentation, photographs and data: [CC-BY-4.0](LICENSES/CC-BY-4.0.txt)
