# Experiment 00: how much current does the triax cable add?

This is the instrument and cable baseline for the fixture. It includes runs with each cable in the empty, unwired enclosure.

**Short answer.** As it arrived, a Belden 9222 triax cable was about ten times quieter than a budget one, but added a 130 to 250 fA offset that never settled to zero. Cutting off its last 50 mm, where the triax split into three separate leads, removed that offset and kept the low noise. It now reads 9.3 to 9.6 fA, about the same as the 617 with no cable at all, and is the better of the two. The budget cable is noisier, but its steady offset was always too small to detect, and in a quiet room its noise averages down to 0.1 to 0.2 fA in 30 minutes.

> **Update, 2027-01-01.** The first version of this page recommended the budget cable, because the Belden cable's offset hadn't been solved. The runs with the trimmed cable changed that. The earlier measurements are unchanged.

| Setup, far end capped | Current after settling | Reading-to-reading scatter | Behaviour |
|---|---:|---:|---|
| 617 alone, no cable | 11.5 fA | 0.3 fA | 30-minute means stayed within 10.7 to 12.0 fA for 23 h |
| Budget triax cable, 6 ft | 10.3 fA | 3.3 fA | Bursts when the room warms, up to 19 fA in 1-minute means |
| Belden cable, original banana plugs | 131 fA, still falling | 0.4 fA | Peaked at 471 fA, then fell for the whole 12 h |
| Belden cable, plugs cut off, cleaned with IPA | 248 fA | 0.3 fA | Levelled out within an hour and stayed there |
| Belden cable, split end cut off, day | **9.6 fA** | 0.3 fA | Steady, except for one disturbance of a few minutes |
| Belden cable, split end cut off, night | **9.3 fA** | 0.3 fA | 30-minute means stayed within 9.1 to 9.7 fA |

The currents of the 617 alone, the budget cable and the trimmed Belden cable are means after the first hour. The other two Belden currents are means over the last hour of a 12 h run. Scatter is the standard deviation of single readings around their 1-minute running mean. For the trimmed cable's day run, it leaves out the disturbance.

These are results for one sample of each cable, one of them used and of unknown history. They are not a verdict on either type, and they do not establish a leakage floor for the fixture.

## Why this came first

The aim is to measure the empty fixture. Everything between the electrometer's input and the experiment adds its own current, so the instrument and the cable have to be known before anything can be blamed on the fixture.

Cables do this in three main ways:

- **Movement.** Flexing rubs the insulation against the shield and separates charge (the triboelectric effect). Low-noise cable has a conductive graphite layer there to reduce it. The 617 manual (section 2.7.5) warns that movement can still generate several tens of femtoamps, even with low-noise cable.
- **Stored charge.** Insulation that has been handled, flexed or biased releases charge slowly, for minutes to days.
- **Moisture and residue.** A damp or dirty film between two different conductors can act as a very weak battery.

Low-noise construction addresses the first one. It does nothing for the other two.

## Method

**Instrument.** Keithley 617 in amps on the fixed 2 pA range, warmed up for more than 8 hours, zero-corrected on that range. V,Ω GUARD off, COM linked to chassis, voltage source off.

**Cables.**

- *Budget cable:* 6 ft, 3-lug to 2-lug triax, sold as TRX316, no datasheet. Low-noise construction not confirmed.
- *Belden cable:* about 1 m, yellow, 2-lug triax plug on one end. At the other end the triax split into three separate leads with banana plugs. It came with the 617. The jacket reads "Belden 9222 50 Ohm triax 082815 1155 ROHS". The [9222](https://catalog.belden.com/techdata/EN/9222_techdata.pdf) is a general-purpose 50 Ω video triax: tinned copper conductor, polyethylene insulation, two tinned copper braids and a PVC jacket. Its datasheet lists no conductive low-noise layer. The RoHS mark means it is much newer than the 617, and 082815 may be a date code for 28 August 2015, which is a guess.

  The cable was changed twice. First the plugs were cut off and the cable was cleaned with IPA. Later its last 50 mm or so, including the split into three leads, was cut off too. At the new end the outer braid is cut back about 40 mm and joined to the foil. The inner braid is cut back about 15 mm and covered with heat-shrink tubing. No solvent was used on the new end.

> **Correction, 2026-12-29.** This note first called it an old, original Keithley low-noise cable. The jacket marking shows that it is neither. The measurements are unchanged.

**Procedure for each setup:**

1. Turn zero check on before touching any connector.
2. Connect the cable. Cover the far end with aluminum foil that touches only the outer shield. Keep the centre and inner conductors isolated from it and from each other.
3. Record 60 readings with zero check on.
4. Release zero check and log one reading every 5 s for 12 h (24 h for the 617 alone), with the room closed.
5. Record another 60 readings with zero check on. The zero moved by 0.3 fA or less in every run listed above.
6. Compare runs at the same **time since start**, not at the same time of day, and log the room temperature alongside.

The runs were done in December 2026 with the Rev A fixture, in this order: budget cable in the empty, unwired fixture; 617 alone; Belden cable in the fixture; Belden cable alone; budget cable alone; Belden cable again with its plugs cut off; then voltage tests on the last two. After other work on the fixture, the Belden cable was tested with its split end cut off: a voltage test, a 12 h day run and a 12.5 h night run.

**Analysis.** Drift shows up in the 5-minute means. The Allan deviation shows how far averaging helps. It leaves out the first hour of each run. The 95 % ranges count only non-overlapping pairs of averages, so they are slightly cautious.

**Check it yourself.** `budget-cable-5s.csv` holds every reading of the 12 h budget-cable run. `python allan.py` turns it into the budget cable's rows in `allan.csv` and `hourly.csv`, and stops with an error if one doesn't match. It also repeats the analysis with other settling cuts and quiet windows. For a window of your own, in hours, use `python allan.py --start 0.5 --stop 7`.

**Open-circuit voltage test.** The 617 is switched to volts, zero check is released, and the cable's centre conductor is left to charge itself. It takes 10 to 30 minutes, needs no rewiring and applies no voltage. The outcome separates explanations that look the same in a current reading:

| What the voltage does | What it suggests |
|---|---|
| Stays near zero | A leak driven by the instrument's own small input voltage |
| Rises and levels off at tenths of a volt | An internal source behind a high resistance |
| Keeps rising at a steady rate | A current into very good insulation |

## Results

### Offset and settling

![Current against time for the 617 alone and four cable setups](current.png)

For the Belden cable with its split end cut off, the figure shows the night run. Both runs are in `current.csv`.

The budget cable reads about 1 fA below the 617 alone. That is within what this comparison can resolve, so its steady offset is not detectable.

The Belden cable's offset stayed with the cable when the fixture was removed (98 fA at the end of 24 h in the fixture, 131 fA after 12 h alone). Cutting off the plugs and cleaning did not remove it. The current stopped decaying and settled higher.

Cutting off the last 50 mm, where the cable split into three leads, did remove it. The day run averaged 9.6 fA and the night run 9.3 fA. That is about 2 fA below the 617 alone, measured a week earlier, which is within what this comparison can resolve. So most of the remaining 10 fA probably comes from the 617 itself.

### Noise and averaging

The Allan deviation is the typical difference between two neighbouring averages. If it falls as the averaging time grows, averaging is helping. Where it flattens or rises, drift has taken over.

![Allan deviation against averaging time, with 95 % ranges for two of the curves](allan.png)

| Averaging time | 617 alone | Belden, split end cut off, night | Budget cable, quiet hours | Budget cable, whole run | Belden, original plugs | Belden, plugs cut off |
|---|---:|---:|---:|---:|---:|---:|
| 5 s (one reading) | 0.32 fA | 0.27 fA | 2.7 fA | 2.8 fA | 0.39 fA | 0.33 fA |
| 1 min | 0.11 fA | 0.10 fA | 1.5 fA | 1.5 fA | 0.37 fA | 0.35 fA |
| 10 min | 0.04 fA | 0.05 fA | 0.28 fA | 0.9 fA | 2.4 fA | 1.4 fA |
| 30 min | 0.04 fA | 0.06 fA | 0.13 fA | 0.8 fA | 5.3 fA | 2.0 fA |
| 1 h | 0.06 fA | 0.09 fA | 0.09 fA | 1.0 fA | 8.5 fA | 1.7 fA |

**617 alone.** It improves almost as fast as purely random noise would (one over the square root of time), down to about 0.04 fA at 10 to 30 minutes. Longer averages get worse as it drifts slowly.

**Budget cable.** The answer depends on the room.

- *In quiet hours* it keeps improving to about 0.13 fA at 30 minutes (95 % range 0.09 to 0.22 fA). Between 1 and 30 minutes it improves faster than random noise would. That is what you'd expect if small movements shift charge back and forth without a net flow, so the errors largely cancel over time. The shifted charge would be around 0.2 fC, or about 1,000 electrons. This is an interpretation, not a separate measurement.
- *With bursts included* it stops improving at just under 1 fA. The bursts come in groups, mostly while the heating cycles.

The quiet stretch (hours 1 to 6.5) was picked after looking at the data. Its exact edges matter little: starting at 0.5 or 2 h, or stopping at 6 or 7 h, still gives 0.28 fA at 10 minutes. Including the first half hour gives 0.37 fA. As a check on the choice of quiet hours itself, `hourly.csv` treats every hour of three budget-cable runs the same way, two of them in the empty fixture. With 10-minute averages, 14 of the 28 hours came out at 0.31 fA or less, and 8 at 0.8 fA or more. So quiet hours are common, but they can't be taken for granted.

**Belden cable, split end cut off.** At night it is as quiet as the 617 alone for averages up to a minute, and best at 10 to 20 minutes (0.05 fA). Longer averages get worse as it drifts slowly with the room temperature.

The day run had one disturbance, 7 to 8 hours in: readings swung between −178 and +164 fA for about four minutes, then recovered. Nobody logged the cause. Someone walking close to the setup or knocking it is likely. That event alone raises the day run's Allan deviation to 2.9 fA at 5 s, so the table uses the night run. In the two-hour windows on either side of it, the day run gives 0.26 to 0.27 fA at 5 s and 0.03 fA at 10 minutes. Both runs are in `allan.csv`, with nothing removed.

**Belden cable before that cut.** It is best at about 20 s of averaging (0.21 to 0.27 fA) and gets steadily worse after that. Its curves cross the budget cable's between 2 and 5 minutes.

- With the original plugs, most of that was smooth drift. The Hadamard deviation, which ignores steady drift, is 0.5 fA at 10 minutes instead of 2.4 fA. A bias-reversal sequence would remove much of it.
- With the plugs cut off, it wandered irregularly. The Hadamard deviation is 1.1 fA instead of 1.4 fA, so reversal would help much less.

### Temperature

The cables respond differently. The budget cable follows how *fast* the room temperature changes (correlation 0.93 with the rate, 0.14 with the temperature itself), by about 6 fA for a change of 1 °C per half hour. The Belden cable's offset, while it had one, followed the temperature itself more closely, by roughly 10 to 20 fA/°C. That estimate is loose, because the offset was drifting at the same time.

With its split end cut off, the Belden cable barely responds: about 0.3 fA/°C in the night run (correlation 0.93). When the heating warmed the room by about 1.7 °C that morning, the current rose by 0.6 fA. A similar rise moved the budget cable by about 4 fA. The 617 itself may account for part of this.

### People and movement

With the trimmed Belden cable, the person running the test walked into the room several times and saw no change, as long as the bench wasn't shaken. The data agree: outside the one disturbance, no reading after the first hour of either run was more than about 3 fA from the median. The times of the visits weren't logged, so this is an observation, not a controlled test.

The budget cable is different. Even in a mostly empty room, more than half of its readings were over 2 fA from the median. The reason isn't known. A loose contact or braid at a connector, or a thinner shield, would both fit.

### Where the Belden offset comes from

![Open-circuit voltage against time](voltage.png)

The centre conductor charged itself to 0.74 V in 30 minutes and was levelling off at about 0.76 V. The budget cable reached 0.06 V in 10 minutes, at a rate that matches its roughly 10 fA. With its split end cut off, the Belden cable reached 0.086 V in 10 minutes, instead of 0.56 V.

- Dividing 0.76 V by 248 fA gives a source resistance of about 3 TΩ.
- **Ordinary leakage is not the cause.** Even 1 mV across 3 TΩ drives less than 1 fA.
- **The source was in the last 50 mm,** where the triax split into three leads. It can't have been the banana plugs alone, because the offset was still there after they were cut off. It wasn't in the remaining cable or the triax plug.
- **A battery effect is the leading explanation:** moisture or residue between different conductors at the split. It is not proven: the cut piece wasn't examined, and the new end was also freshly prepared. A steady current source in parallel with 3 TΩ would look identical from the connector.

## Pitfalls

1. **A quiet cable is not necessarily an accurate one.** The Belden cable's readings were smooth and repeatable from second to second, and wrong by about 250 fA until its split end was cut off. It isn't sold as low-noise cable either: a low-noise layer reduces the charge released by movement, and these cables were lying still. Noise and offset need separate checks.
2. **An offset can't simply be subtracted.** This one drifted for a day, moved with temperature and changed after the cable was handled. Touching the cable shifted it by 100 to 150 fA.
3. **"Settled" is easy to call too early.** One run looked level at 122 fA, then fell to 80 fA overnight. Compare runs hour by hour, and run overnight before quoting a value.
4. **A low reading doesn't prove a good connection.** A broken centre conductor also reads close to zero. Check every contact with a DMM with the 617 disconnected, then confirm that the input responds, for example to a hand near the open fixture.
5. **Measure the instrument alone first.** It read 11.5 fA, above the manual's figure of less than 5 fA after 8 hours. Without that run, those 11.5 fA would have been blamed on the cable or fixture. The foil cap's own contribution isn't excluded.
6. **One Allan curve can hide two behaviours.** The budget cable's whole-run curve levels off near 1 fA, which looks like a hard limit. Split by hour, it is a cable that averages well most of the time and has bad spells. Plot the curve, then check whether it holds for each part of the run.
7. **Heating matters more than footsteps.** Someone near the bench gave spikes of up to about ±45 fA that were gone within minutes. Warming of the room moved the budget cable's average for hours. Shaking the bench is another matter. It is the likely cause of a swing of more than 150 fA in the trimmed Belden cable.
8. **Cleaning is not automatically an improvement.** IPA can spread residue across insulation as well as remove it, and it needs time to dry.
9. **Change one thing at a time.** The plugs were cut off and the cable cleaned in the same step, so this experiment can't say which of the two changed the settling.
10. **Suspect the cable's ends first.** The fault was in the last 50 mm of this cable, and the rest was fine. If a cable has an offset, cut back and remake the end before giving up on it.
11. **Ohms mode is the wrong tool for checking good insulation.** On its top ranges the 617 forces 1 nA, and an open input can reach 300 V. Into teraohms it would only over-range, and it would leave charge behind in the insulation. The open-circuit voltage test avoids both.

## What to use

- **First choice:** the trimmed Belden cable, with 5 to 20 minutes per point and the bench left alone. It still needs a triax plug on its cut end before it can go on the fixture, and has to be tested again with that plug.
- **Until then, for slow measurements:** the budget cable, taped down, with 10 to 30 minutes per point. Expect about 0.1 to 0.3 fA per point in quiet hours and around 1 fA or worse during bursts. Log the room temperature and set the rule for rejecting bursts before looking at the result. A sequence that reverses the bias (+V, −V, −V, +V) also cancels a steady offset.
- **A triax cable split into separate leads:** avoid it for low currents. The split was the source of the 130 to 250 fA offset here.
- **Any new cable:** run the 10-minute open-circuit voltage test first, then a 12 h run with its far end capped.

## Limits

- One sample of each cable, in one room, over a few days.
- The foil caps were improvised.
- Cable capacitance was not measured directly. The Belden cable's current and initial charging rate imply about 130 pF, including the 617's input. The Belden datasheet gives 101 pF/m, so about 100 pF of that is the cable, which was about 1 m long then. The rest is a plausible share for the 617's input and the plug.
- No cable known to have a low-noise layer has been tested yet, so these results say nothing about how well that construction works.
- Only the trimmed Belden cable's run was repeated, and its two means differed by 0.3 fA. The others were not, so differences of 1 to 2 fA between setups are not significant. The Allan deviation describes steadiness within a run, not how well one run agrees with the next.
- The scatter figures include the 617's own digital filtering.

## Files

| File | Contents |
|---|---|
| `current.csv` | 5-minute means of every run, with the standard deviation, number of readings and room temperature. Includes the two runs with a cable in the empty fixture |
| `allan.csv` | Allan deviation with 95 % range, and Hadamard deviation, against averaging time. The trimmed Belden cable has a day run (`belden_cable_trimmed`) and a night run (`belden_cable_trimmed_repeat`). The budget cable is also split into quiet hours (1 to 6.5) and the rest |
| `budget-cable-5s.csv` | All 8,640 readings of the capped budget-cable run, one every 5 s, as time since the first reading |
| `allan.py` | Turns that trace into the Allan and Hadamard deviations, with the 95 % range and other windows. Needs Python with NumPy |
| `hourly.csv` | Mean and 10-minute Allan deviation for each hour of three budget-cable runs |
| `voltage.csv` | Open-circuit voltage, 10 s means |
| `plot.py` | Draws the three figures from the CSV files. Needs Python with matplotlib |

The first few readings of the run with the original plugs were over range (below −2 pA) and are missing from its first 5-minute mean.
