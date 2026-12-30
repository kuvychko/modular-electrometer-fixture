# CLAUDE.md

Guidance for Claude Code in this repository.

## Project

A shielded, modular test fixture for a Keithley 617 electrometer, built on an inverted Hammond 1550H die-cast box. The lid is the base, standing on printed rails. The casting is a shield that lifts straight off. `README.md` is the design overview. `docs/design-review.md` records the decisions and open items. Update both in the same change when a design decision changes.

Rev A is built and being commissioned, with no established leakage floor or voltage rating. Never word anything as if it is a qualified instrument or safe for hazardous voltages.

## Public repo rules

This repository is public.

- Never commit personal names, addresses, email addresses, order, invoice, customer or tracking numbers, or receipts. The owner's name in `LICENSES/MIT.txt` and git authorship is the only exception.
- Never commit vendor datasheets or drawings. They live in the git-ignored `datasheets/` folder, and `hardware/bom.csv` links to them.
- Strip EXIF metadata from photos before committing them (camera model, timestamps, unique ID, GPS).
- Never commit proprietary binaries such as SolidWorks interop DLLs.
- Before any commit, grep the staged files for personal identifiers and secrets.

## Layout

| Path | Contents |
| --- | --- |
| `docs/` | Design review, photos (`docs/images/`) |
| `hardware/bom.csv` | Parts list with status and datasheet links |
| `hardware/mechanical/measurements.md` | Caliper measurements. The source of CAD dimensions |
| `hardware/mechanical/` | SolidWorks generator `SwBuild/`, `params.json`, exports in `out/` (see its README for the colour key) |
| `LICENSES/` | CERN-OHL-P-2.0 for hardware, MIT for software, CC-BY-4.0 for docs and data |

## Design invariants

- The frame is viewed from the experiment side. The origin is on the length mid-line, at the far long wall, where the casting's inner wall face meets the lid plate surface. +X runs toward the excitation end (triax at −X), +Y points away from the viewer (so the cavity is at negative Y), and +Z points up into the shield. The frame is right-handed.
- Along X: triax and the chassis link stud, then the removable PTFE module (102 × 102 × 6.7 as received, HI and INNER on left-edge turrets), the terminal block (32 × 134, across the width, mounted directly on the lid), and the excitation connectors (3 bananas + isolated BNC) on the lid at the right end. The FR-4 stops short of them.
- Everything mounted on the lid fits inside its retainer rib (about 206.7 mm nominal clear length). The FR-4 (about 110 × 110) sits under the PTFE plate only and clears the mid-side bosses without notches. Its one tab, at the near-left corner, carries the plane stud outside the plate's footprint. The lid has six M3.5 screws, all reachable from below. Keep a Ø16 × 8.5 head envelope clear under each, for a later upgrade to M4 thumb screws.
- The BJ770 accepts at most 3.18 mm of panel, and the lid plate is 3.0 mm. Never add coating, shims or spacers at the triax hole.
- Nylon M3 standoffs throughout. One FR-4 plane under the module only, tied permanently to INNER by a ring terminal under the plane stud's hex nut (removable with a wrench for the cable-only test). A braided strap bolted to the plane stud parks its free end on that stud or moves it, with the thumb nut, to the chassis stud. On the chassis stud it ties INNER to chassis: GUARD OFF only. Never leave it there with GUARD ON.
- Rails are PLA, run along X inboard of the screw rows, and leave both ends open for cables.
- HI never lands on the terminal block. Leakage-critical parts go on PTFE.
- Keep chassis, LO/COM and the inner shield (guard) separately identifiable. Never route the driven guard to an exposed jack or the enclosure.

## CAD

The generator was adapted from the altitude-alerter project's `cad/SwBuild`: .NET 9 over the SolidWorks COM API, interop DLLs referenced from the local install and never committed. Carry over its API lessons:

- Run SolidWorks with CommandManager off.
- Find planes by their normal, not by name.
- Select topology by geometry, never by screen coordinates.
- Build inside `Sw.Quiet` with `AddToDB` sketching, and assert volumes or bounding boxes.
- Clear the selection before `CreateExplodedView`.
- Colour the bodies of each part document, not components. The part template adds a grey `color.p2m` appearance that overrides any colour, and `ModelDoc2.MaterialPropertyValues` is ignored (2027): delete the appearance, then set `Body2.MaterialPropertyValues2` (`Sw.Colour`).
- `Orientation3` takes the view axes as matrix columns.

All geometry is prisms along the fixture axes, each sketched on the default plane normal to its axis (`Solid.cs`). The fixture frame (X, Y, Z) maps to model (X, −Y, −Z), a 180° rotation, so nothing is mirrored. The extrude and cut direction flags are measured at the start of every run (`Sw.CalibratePrisms`), never assumed. Run the interference check after every geometry change. Dimensions come from `measurements.md` through `params.json`. The generator is the source of truth: port any GUI edits back into it.

## Commands

<!-- Fill in as each piece lands. -->
- Check the BOM parses: `Import-Csv hardware/bom.csv | Format-Table item,qty,mpn,status`
- Validate the design rules (no SOLIDWORKS): `dotnet run --project hardware/mechanical/SwBuild -- check`
- Build all parts, run the interference check, export STEP/PNG, and leave the review assembly (casting lifted) open: `dotnet run --project hardware/mechanical/SwBuild -- assembly`. Add `--probe` to prove the check reports a deliberate overlap.
- Write the 1:1 fabrication templates PDF (no SOLIDWORKS): `dotnet run --project hardware/mechanical/SwBuild -- templates` (`--a4` for A4). Regenerate it with any change to `params.json`.
- Close every generator document, including the review assembly: `dotnet run --project hardware/mechanical/SwBuild -- close`. Generator documents carry an `SwBuild` custom property; close only those, never the user's own.
