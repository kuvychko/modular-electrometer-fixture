# Mechanical: Rev A review model

A SOLIDWORKS generator (`SwBuild/`, C# over the COM API) builds the whole fixture from [`params.json`](params.json), whose values come from [`measurements.md`](measurements.md). It writes a review assembly with the casting lifted straight up off the base, and runs an interference check across every part, fastener and plug envelope. It also exports the printed parts: the two rails, drilling and tapping jigs for the PTFE plate, and a press tool for its turrets.

The model is for layout review, not for machining. Purchased parts (casting, connectors, terminal block) are simplified envelopes, and every feature is a prism: no draft or threads. The lid's connector cutouts are modelled as the datasheet D holes.

| File | Contents |
|---|---|
| `out/fixture.step` | Assembled model, for anyone without SOLIDWORKS |
| `out/fixture.png` | Closed, from the front right |
| `out/fixture-exploded.png` | Casting lifted 150 mm |
| `out/fixture-open.png` | Casting hidden |
| `out/fixture-plan.png` | Plan view, casting hidden, triax on the left, far wall at the top |
| `out/fixture-underside.png` | Rails, connector fronts and plug envelopes |
| `out/print/rail-far.*`, `rail-near.*` | The rails (3MF, STEP, PNG). Print each on its outer 190 × 80 face. The windows are then vertical holes and `rail-far`'s cross beams stand straight up, so no supports are needed |
| `out/print/ptfe-drill-jig.*` | The PTFE drilling jig. Print top-face down (pocket up), no supports. Not part of the assembly |
| `out/print/ptfe-tap-jig.*` | The tapping jig for the M3 grid. Print flat face down (towers up), no supports. Not part of the assembly |
| `out/print/turret-press-tool.*` | Turret press tool for the drill press. Print tip-down (the wide end on the bed), no supports. Not part of the assembly |
| `out/templates/fabrication-templates.pdf` | 1:1 paper templates: the lid from the experiment side, the lid from the underside, the FR-4 plane, a PTFE plate hole reference, and a hole table. See [Fabrication templates](#fabrication-templates) |

The PNGs show the colours below. The STEP and 3MF exports carry no colour.

## Colour key

| Colour | Parts |
|---|---|
| Light aluminum | Lid (the base), terminal block bushings |
| Translucent grey | Casting (the shield) |
| Orange | PLA side rails |
| Black | Black banana |
| Cream | Nylon standoffs and screw heads |
| Green | FR-4 laminate |
| Copper | FR-4 copper plane (single-sided, facing up) |
| White | PTFE module plate |
| Pale gold | Keystone PTFE turrets on the module (8, plus the test position) |
| Tan / brass | Terminal block plate / posts |
| Dark steel | Lid screws, terminal block screws, rail screws, link stud screw heads and hex nuts |
| Purple | Triax bulkhead (HI / INNER / CHASSIS) |
| Nickel | Isolated BNC (EXCITATION) |
| Red, blue | BIAS and AUX bananas |
| Bright green | Plane link ring terminals, parked on the plane stud (the braid is not modelled) |
| Purple (on the plane stud) | INNER lead ring terminal, under the hex nut |
| Brass | Knurled thumb nut on the plane stud |
| Translucent cyan | Clearance envelopes: mated plugs and the first 70 mm of cable, and Ø16 × 8.5 heads for the planned M4 thumb screws under the lid |

## Rails

Each rail is a four-panel Warren truss, 15 mm thick: an 11.4 mm top flange, a 13 mm bottom flange, solid 17 mm end posts, and 5 mm diagonals at about 56°. The bottom edge is recessed 1.5 mm between the end posts, so each rail stands on its two posts only and a slightly warped print cannot rock. The recess is part of the flat print profile, so it needs no support or draft. Rubber feet are optional: the rails reach the bench on their own, so the lid stays 80 mm up without them. Self-adhesive bumpers about 12 mm across fit the end posts if the fixture needs more grip. The window corners are rounded to 4 mm (`rails.windowRadius`). Three M4 × 10 screws per rail go down through Ø4.5 holes in the lid into M4 knurled inserts (8 long, 6 OD) set in Ø5.6 holes in the top flange. Pockets in the rail tops clear the FR-4 standoff screw heads. The screw heads end up under the FR-4, so fit the rails before the stack.

Two cross beams tie the rails together at the bottom, at X = ±60. That is inboard of the cable drops at X = ±88, so cables still leave freely through the open ends. The beams are part of `rail-far`: 12 × 13 mm, flush with its bottom flange, and 80 mm long to `rail-near`'s inner face. Print `rail-far` on its outer face so the beams stand straight up with no supports. Each beam end takes another M4 knurled insert. An M4 × 16 screw comes in from `rail-near`'s outer face, through a Ø4.5 hole from a Ø8.5 × 7 mm counterbore. That leaves 8 mm of rail clamped and 8 mm of the insert engaged. Join the rails first, then screw them to the lid. The Ø4.5 lid holes absorb the small tolerance in the beam length.

Suggested print settings: PLA, 4 perimeters, 30 % infill. Set the inserts square with a soldering iron or an insert press.

## Drilling the PTFE plate

The plate is 102 × 102 × 6.7 mm and gets 22 through holes. Nine take Keystone 11306 turrets: the 8 module positions and a test position at the middle of the right edge. Four take the M3 standoff screws. Nine are tapped M3 for accessories (DUT clamps, electrode holders, a guard cap): a sparse 3 × 3 grid at 20 mm pitch, centred on the plate, each at least 24 mm from any turret.

**The fit.** The 11306 datasheet asks for a 0.136 in (3.45 mm) hole with a 60° entry chamfer to 0.160 in (4.06 mm), for a Ø3.76 mm PTFE bushing. That is about 0.3 mm of interference. PTFE closes up slightly after it is drilled. A 3.5 mm drill is therefore the expected final size, and a #29 drill (0.136 in) is the alternative if 3.5 proves loose. A reamer is not worth buying for this. Individual 3.3, 3.4 and 3.5 mm HSS drills (or a #29) cost a few dollars each and cover every outcome.

**The jig.** The jig is a printed cap that drops over the plate with 0.25 mm clearance. Its guide holes are printed 0.2 mm undersize, so first run a 2.0 mm drill through each one by hand. That sizes the guides to the drill. The notch in the skirt marks the HI (−X) edge. The plate is square, so mark that edge on the plate as soon as the pilots are in. Four small sight windows, one in the middle of each grid cell, show that the plate is seated. The skirt is shorter than the plate, so a clamp on the jig presses the plate onto the backing board.

**Steps.**

1. Clamp the plate with the jig on top to a scrap wood or MDF backing board. The backing board stops the exit side from tearing.
2. Drill all 22 pilots at 2.0 mm through the jig. Use a sharp HSS drill at about 1500–2500 rpm with light feed. Peck every 2–3 mm to clear the ribbons, and don't let it heat up. Remove the jig and mark the HI edge.
3. Open the test hole (right edge, middle) in steps: 2.0 → 3.0 → 3.3. Each pilot centres the next drill. Wait a few minutes for the PTFE to recover. Then try drill shanks in the hole as plug gauges.
4. Chamfer the entry lightly, about 4 mm across. A countersink or a 6 mm drill turned by hand both work.
5. Press in a spare turret, straight, with the drill press and the turret press tool (below). A good fit takes a firm press, seats the flange flat, and won't turn or pull out under finger force.
   - Won't start, or shaves the bushing: open the hole to 3.4, then 3.5, and retest each time with a fresh spare turret. There are 7 spares.
   - Good: that drill is the final size.
   - Loose: the next smaller drill is the final size, and the test position stays as a spare.
6. Drill the 8 module turret holes in the same steps up to the final size, and chamfer each one.
7. Open the 4 standoff holes to 3.5 mm. That is generous clearance for M3 on purpose: it absorbs the hand-drilled FR-4 standoff positions, lets later modules fit the same standoffs, and leaves room for PTFE's much larger thermal expansion. Fit a washer about Ø7 (nylon or metal) under each screw head, so the head does not creep into the soft PTFE, and tighten by hand only.
8. Open the 9 grid holes to 2.5 mm and tap them M3 right through with the tapping jig (below). Back the tap out often to clear the soft swarf. Only the test turret is in the plate at this point, 24 mm from the nearest grid hole. Without the jig, hold the tap in the drill-press chuck with the power off for the first few turns, then finish with the wrench.
9. Deburr, clean with isopropanol, and handle the plate with gloves from here on.

**The tapping jig.** The tapping jig holds the tap square through the whole cut, not just at the start. It is a flat printed X that sits on the plate: a 52 mm square over the grid, with an arm along each diagonal out to a standoff hole. It keeps at least 2 mm from every turret position, so it also fits a finished plate if a thread needs chasing later. Drill shanks through two diagonal corner bosses, into the standoff holes, locate it. Use the 3.5 mm drill, or the 3.4 if the PTFE has closed up. Four pins are fine too. Each grid hole has a Ø11 tower, 21 mm above the plate. Its bore guides the tap's smooth Ø3.2 shank. The threads only pass through. The tap's own tip, in the 2.5 mm hole, centres the bottom.

The guide works only on a tap like the one it was sized for: shank Ø3.2, 44 mm long, 15.4 mm of thread, a 6.5 mm square, taper lead-in. When the tap starts, its threads fill the first 15.4 mm of the bore and the top 5.6 mm guides the shank. The tower top is set by the wrench: at the end of the stroke (the 6.7 mm plate plus about 5 mm of lead-in taper), the T-handle chuck's nose, about 3 mm below the square, stays 1.8 mm above the towers. For a different tap or wrench, put its numbers in `params.json` (`tapJig`) and run `check`.

1. Ream the 9 tower bores with a 3.3 mm drill and the 4 corner bores with a 3.5 mm drill, by hand. They are printed 0.2 mm small. If the tap's shank binds, go to 3.4. A shallow relief at the bottom of each bore keeps the first-layer squish from gripping the tap or a pin.
2. Lay the plate flange side up on a board with clearance under the grid: a hole about 50 mm across, or two strips either side. The tap comes out about 5 mm below the plate.
3. Put the jig on, push in the pins, and clamp the jig's centre square to the plate and board.
4. Tap each hole with the T-handle: a few turns, then back off half a turn, and every few millimetres back out fully to clear the swarf. Stop when the full thread is through, with the lead-in out below the plate.

**The press tool.** The press tool turns the drill press into a small arbor press. It is a Ø16 × 20 mm body with a Ø10 × 25 mm shank on top. A blind Ø3 × 9 mm bore in the tip swallows the turret's pin (Ø2.36 discs, 7.37 mm tall), so the flat tip pushes only on the PTFE flange, never on the brass pin. Grip the shank in the chuck with the body's shoulder hard against the chuck nose. The press force then goes through the shoulder into the chuck, not through the jaws' grip. The Ø16 body clears neighbouring turrets that are already pressed in.

1. Unplug the drill press, or at least lock the switch off. The quill is only a lever here.
2. Lay the plate on a flat board on the table, flange side up, and start the turret in its chamfered hole by hand.
3. Lower the quill until the pin enters the bore. Then slide the plate until the tool and turret line up, and the turret stands straight.
4. Press with a slow, steady pull until the flange sits flat on the plate. The flange is the stop: don't keep leaning on it afterwards.

If you only have half-millimetre drill steps (2.0, 3.0, 3.5), go straight from 3.0 to 3.5 at step 3. A 3.0 mm hole is far too tight for the 3.76 mm bushing.

**Using the M3 grid.** PTFE threads are soft and creep under load. Prefer nylon or PEEK screws, tightened by fingers only, for light accessories. Metal screws are fine for an accessory that is meant to be at a defined potential, but keep their tips from reaching more than about 3 mm below the plate: the copper plane is 10 mm under it. Keep accessory hardware away from the HI turrets unless it is part of the experiment.

## Fabrication templates

`out/templates/fabrication-templates.pdf` is drawn from the same layout as the CAD, so it cannot drift from the model. Regenerate it with the `templates` command after any change to `params.json`. It has five pages:

1. **Lid, experiment side (rib up).** Cut on the heavy line, the rib's inner face. The sheet then drops inside the rib, which locates it.
2. **Lid, underside (rail side).** This is the lid flipped over its long edge, so the far wall is at the bottom of the page. Cut on the heavy line and align it with the lid's edges. Use this page or page 1, not both.
3. **FR-4, copper side up.** The cut line, including the stud tab at the near-left corner, plus its 9 Ø3.2 holes (8 standoffs and the plane stud), with the PTFE footprint dashed.
4. **PTFE plate, flange side up.** A hole reference to keep beside the drill press: all 22 holes at their final sizes, a table of their positions from the centre lines and the plate's HI and far edges, and the drill steps for each kind (turret, standoff, M3 grid). The plate is used as received, so the outline is for laying the plate on, not a cut line. The jig does the locating. Without it, centre-punch through this page instead.
5. **Hole table.** Every hole, measured from the centre lines and from the part's own triax-end and far edges, for marking out with a rule and square instead of paper.

Every hole has a centre-punch cross and its final outline. D holes also have a dashed inner circle at the undersize drill (see the table below). On both lid pages, dashed circles mark the lid's existing screw holes: check that they line up before punching anything.

**Using them.**

1. Print at 100 % ("Actual size", never "fit to page"). Measure the 100 mm and 4 in bars on every page: printers often scale by 0.5–1 %. If the bars are off, fix the print settings rather than scaling by eye.
2. Cut the sheet on its heavy line. Fix it flat with a thin, even layer of spray adhesive or a glue stick, or with masking tape all round the edge.
3. Centre-punch through the paper at every cross, firmly enough to leave a clear dimple. Then peel the paper off before drilling, so the drill doesn't wind it up.
4. Drill a 2–3 mm pilot at each dimple, then open to size. D holes: open to the undersize drill, then file to the D as described below. The paper is gone by then, so scribe the flat line before you peel it, or measure from the table.
5. The two terminal-block holes are a check only: transfer-punch them from the block itself.
6. FR-4: cut it with a fine hacksaw or by scoring deeply on both faces and snapping it, keeping outside the line. File it to the line. Drill the 8 holes at 3.2 mm and deburr the copper side. Fibreglass dust is an irritant, so cut it wet or with extraction, and wear a mask.

## Connector cutouts in the lid

All three connector types specify a single-flat D cutout. The flat stops the body from turning when the nut is tightened or a plug is twisted on. Use the D for all of them:

| Connector | Round Ø | Across the flat | Centre to flat | Undersize drill, then file |
|---|---|---|---|---|
| BJ770 triax | 11.15–11.35 (.439–.447 in) | 10.33–10.51 | 4.75–4.83 (.187–.190 in) | 11 mm step, or 7/16 in (11.11) |
| 031-10-RFXG1 BNC | 9.7 | 8.85 | 4.0 | 9 mm step, or 9.5 mm |
| Pomona 5931 banana (× 3) | 11.94 | 10.67 | 4.7 | 11 mm step, or 11.5 mm |

The flats run across the lid (parallel to Y) and face the nearer end: −X at the triax, +X on the excitation row. Lay out and work from the experiment side (the lid's top face).

1. Mark each centre from the experiment-side datum, centre-punch it, and drill a 3 mm pilot.
2. Open the hole to the undersize step, still round. A step drill (unibit) cuts a clean round hole in 3 mm aluminium. A large twist drill in thin plate tends to grab and leave a lobed hole, so if you use one, clamp the lid flat on scrap wood and feed gently.
3. Scribe the flat line, square to X, at the centre-to-flat distance from the punch mark.
4. Bring the round part to size with a half-round or round file. Check it with calipers, and with the connector's thread as a go gauge.
5. File the flat down to the scribed line last. Check the across-flat dimension with calipers, from the far edge of the round to the flat. Stop as soon as the connector drops in; the flat should be a snug fit.
6. Deburr lightly. Do not countersink the triax hole: the BJ770 grips at most 3.18 mm of panel, and its nut and washer need full bearing on the bare aluminium for the chassis bond.

## Commands

Requires SOLIDWORKS running (developed on 2027), with CommandManager turned off.

- Validate the design rules (no SOLIDWORKS needed): `dotnet run --project hardware/mechanical/SwBuild -- check`
- Build everything and leave the review assembly open: `dotnet run --project hardware/mechanical/SwBuild -- assembly`
- Prove the interference check works: `dotnet run --project hardware/mechanical/SwBuild -- assembly --probe` (adds a deliberate overlap with the lid, which must be reported)
- Write the 1:1 fabrication templates (no SOLIDWORKS needed): `dotnet run --project hardware/mechanical/SwBuild -- templates` (add `--a4` for A4 paper; US Letter is the default)
- Close everything the generator opened, including the review assembly, to free memory: `dotnet run --project hardware/mechanical/SwBuild -- close`

Each run starts with a self-test that measures the extrude and cut direction flags on the Y and Z planes using scratch parts, and verifies them. Every document it creates is tagged with an `SwBuild` custom property. Each run first closes tagged documents a crashed or interrupted run left open, and on failure closes what it made. It never touches your own documents. It deletes native parts left over from earlier designs, and ends by writing `out/sldprt/fixture.SLDASM` and closing every generator window except that assembly. Native files are git-ignored and regenerable.

## Design rules enforced by `check`

- Lid plate ≤ 3.18 mm (BJ770 maximum panel)
- FR-4 inside the rib and clear of the mid-side bosses, so no notches are needed
- PTFE plate within the FR-4. Every PTFE hole at least 2 mm from the edge and from its neighbours. Turret hole smaller than the bushing
- Terminal block no longer than the rib's outer width, its bushings inside the rib, its tails above the rib
- Triax body clear of the FR-4; terminal block clear of the excitation row; all lid connectors inside the rib; every connector cutout has its D flat inside the circle
- Rails:
  - inboard of the lid screw heads, and at least as wide as the insert boss
  - bottom recess 0.5–3 mm between the end posts; end posts at least 14 mm wide, enough for a 12 mm bumper
  - no insert under a pocket, and no pocket through the top flange
  - the M4 screws engage at least 80 % of the insert
  - every truss window large enough for its corner radius; an even panel count, with diagonals at 45–70°
  - cross beams at least as large as the insert boss, at least 5 mm inboard of the cable drops; the counterbore sinks the screw head, leaves 2 mm of flange around it and at least 4 mm of rail clamped
- Jig skirt shorter than the plate; every jig sight window at least 2 mm from a guide hole
- Tapping jig: bore 0.05–0.3 over the tap shank and at least 0.2 over the thread; at least 4 mm of shank guided when the tap starts; tower top at least 1 mm under the wrench at the end of the stroke; walls and gaps at least 2 mm; inside the plate, and at least 2 mm from every turret flange
- M3 grid: tap drill 2.4–2.6, every hole at least `m3Grid.minToTurret` (15 mm) from a turret, and spaced like a Ø5.5 head from the other holes and the edge
- Press tool: bore clears the turret pin, leaves at least 0.5 mm of flange to push on, and is deeper than the pin; shank fits a 13 mm chuck with at least a 2 mm lip; body clears the nearest neighbouring turret
- At least 10 mm between the module turrets and the casting floor
