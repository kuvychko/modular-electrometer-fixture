# Wiring and return paths

What is connected to what in the Rev A fixture, without and with a voltage source. Colours are the same in both diagrams.

**Status, 2026-12-30.** HI, INNER, and the red and black jacks are wired. Each jack's wire passes one post on the terminal block. The blue jack and the BNC are not wired. The background-current runs up to that date used the first diagram or an earlier stage of it.

**Placement.** The fixture stands on top of the 617, which keeps the triax cable free of strain. It stood there for the overnight runs. The 617 gives off heat, so its warmth may add to slow drift. That has not been measured.

## Without a source

![As built: triax centre to an open HI post, triax inner to the copper plane and a second post, triax outer to the lid and casting. Inside the 617, input LO goes to COM through 100 ohms, and COM is linked to chassis](return-path-as-built.svg)

- **HI** runs from the triax centre to a PTFE-insulated post on the PTFE plate, and ends there.
- **INNER** runs from the triax inner contact to the plane stud, where it is clamped under the nut and can be taken off. That ties it to the copper plane. A second wire goes from the plane to another post on the PTFE plate, so a DUT can be fitted between the two posts.
- **Chassis** is the triax outer contact, lid and casting. The casting is only connected while it is screwed on.
- **INNER and chassis meet at the 617**, through its internal 100 Ω resistor and the COM-chassis link. Inside the fixture they are separate.
- **The braid is parked**, with both ends on the plane stud, so it connects nothing new.

Both wires are 26 AWG solid with PTFE insulation, soldered at the triax and wrapped around the posts, which are the two turrets at the plate's left edge.

## With the 617's voltage source

![V-source HI through the red jack to the DUT and on to HI. V-source LO through the black jack to INNER](return-path-with-source.svg)

The 617's voltage source is isolated from its electrometer section. **V-source LO therefore needs a wire to INNER.** Without it there is no return path, almost no current flows, and a missing wire looks like excellent insulation. The manual's V/I diagram (figure 2-14) shows the same bond.

The fixture has that bond in one place: V-source LO goes to the black jack, and one wire runs from the jack, around a terminal block post, and is soldered to the end of the INNER wire on the PTFE plate.

**First check, 2026-12-30.** A 1 GΩ, 2 % resistor between the red jack's wire and the HI post read 0.9989 GΩ at ±10 V. The source values came from an earlier check of the source against the 617's own 20 V range, so this shows a complete circuit and consistent readings, not calibrated accuracy. Between HI and INNER in ohms mode, with no source, the same resistor read 0.9983 GΩ.

![Open fixture with a large blue 1 GΩ resistor on the PTFE plate, next to the 617](../../docs/images/fixture-1g-voltage-source.jpg)

*The 1 GΩ resistor wired for the voltage-source check, before closing the casting. Zero check is on, so the display is not a measurement.*

**The black screws and standoffs on the PTFE plate are nylon, not metal.** That covers the four corner fasteners and the two M3 screws standing in the plate's 3 × 3 grid. The only metal on the plate is the turrets, each in its own PTFE insulator, and the wiring.

**The two grid screws hold the device in place.** Rest its leads or wires against them, or wrap them lightly around. They screw into any of the nine tapped holes, so they can be moved to suit the size of the device, and nothing has to be soldered to the plate.

Nylon insulates less well than PTFE and takes up moisture from the air. For leakage or very high resistance measurements, keep HI off the screws, or hold the device by its other lead.

For a leakage test, the DUT is left out and the red jack's wire ends on a post of its own.

![The open fixture from above with no device: the HI wire and the red jack's wire end separately on the PTFE plate](../../docs/images/fixture-open-leakage-test.jpg)

*Wired for the leakage test. The posts holding the HI wire and the red jack's wire are about 77 mm apart, and the bare wire ends about 33 mm. Both are scaled from this photo, using the 102 mm plate.*

## Which bonds exist when

| Bond | No source | 617 voltage source | Earthed generator on the BNC (not planned yet) |
|---|---|---|---|
| Copper plane to INNER | Yes, permanent | Yes | Yes |
| Triax outer to lid to casting | Yes | Yes | Yes |
| INNER to COM, 100 Ω inside the 617 | Yes | Yes | Yes |
| COM to chassis, link on the 617 | Fitted | Fitted | Decide first, see below |
| V-source LO to INNER | No | **Yes, one wire** | No |
| BNC shell to INNER | No | No | Needed as the source's return |
| BNC shell to lid | Isolated | Isolated | Isolated at the panel, but joined through mains earth |
| Braid to the chassis stud | Parked | Parked | Parked |

**An earthed generator adds a second earth connection.** Many bench generators tie their output shell to mains earth. Joining that shell to INNER would earth INNER at the generator, while the COM-chassis link already earths it at the 617. That is a ground loop, even though the BNC is isolated from the lid. Measure from the generator's shell to its earth pin, and settle which connection stays, before using one.

## The guard switch changes what INNER is

| Rear V, Ω GUARD switch | INNER, the plane and its post | Return to use |
|---|---|---|
| **OFF** (everything on this page) | Input LO | INNER |
| **ON** | Driven guard at the HI voltage, up to 300 V | COM on the 617 |

Before switching GUARD ON:

- remove any wire between INNER and COM, including the V-source LO bond above
- park the braid on the plane stud
- treat the plane, the plane stud with its nuts and braid, and the INNER post as live

The 617 manual does not recommend guarded operation in amps or coulombs.

## Checks with a DMM

Turn sources off, turn on the 617's zero check, and **unplug the triax from the 617** first. Never put an ohmmeter on the 617's input. Probe the cable's instrument end.

| Between | Expect |
|---|---|
| Triax centre and HI post | Continuity |
| Triax inner and copper plane, and INNER post | Continuity |
| Triax outer and lid, and casting when closed | Continuity |
| Triax centre and inner, with no DUT | Open |
| Triax inner and outer, braid parked | Open |
| BNC shell and lid | Open. Confirmed on this build |

## Sources

- Keithley 617 instruction manual, 617-901-01: section 2.6 (rear panel, COM and its 100 Ω resistor, guard switch), section 2.7.2 (input contacts) and figure 2-14 (voltage source connections)
- The fixture side is the builder's report from 2026-12-29, after DMM contact checks
