"""Turn the published 5-second trace into its Allan and Hadamard deviations.

    python allan.py                       reproduce the budget-cable rows of allan.csv and hourly.csv
    python allan.py --start 0.5 --stop 7  the same analysis over a window you choose, in hours

The first form also shows how the result depends on the window, and exits with an error if a
published row is not reproduced. Needs numpy.
"""

import argparse
import csv
import sys
from pathlib import Path

import numpy as np

HERE = Path(__file__).parent
INTERVAL_S = 5  # one reading every 5 s
SIZES = (1, 2, 4, 6, 12, 24, 60, 120, 240, 360, 720, 1440)  # readings per average
WINDOWS = {  # published name: hours since the run started
    "budget_cable_capped": (1, 99),
    "budget_cable_capped_quiet": (1, 6.5),
    "budget_cable_capped_bursts": (6.5, 99),
}


def averages(y, m):
    """Mean of every m consecutive readings (overlapping)."""
    total = np.r_[0, np.cumsum(y)]
    return (total[m:] - total[:-m]) / m


def allan(y, m):
    a = averages(y, m)
    d = a[m:] - a[:-m]
    return np.sqrt(np.mean(d**2) / 2)


def hadamard(y, m):
    """Like the Allan deviation, but a steady drift cancels."""
    a = averages(y, m)
    d = a[2 * m :] - 2 * a[m:-m] + a[: -2 * m]
    return np.sqrt(np.mean(d**2) / 6)


def chi2_quantile(z, n):
    """Wilson-Hilferty approximation. z is the matching normal quantile."""
    return n * (1 - 2 / (9 * n) + z * np.sqrt(2 / (9 * n))) ** 3


def analyse(t, y, start, stop):
    """Rows of averaging time, Allan deviation, its 95 % range, and Hadamard deviation."""
    y = y[(t >= start) & (t < stop)]
    rows = []
    for m in SIZES:
        if y.size < 4 * m:
            continue
        # Overlapping differences are correlated, so the range counts only the separate pairs.
        n = y.size // m - 1
        s = allan(y, m)
        low, high = (s * np.sqrt(n / chi2_quantile(z, n)) for z in (1.959964, -1.959964))
        h = hadamard(y, m) if y.size >= 6 * m else None
        rows.append((m * INTERVAL_S, s, low, high, h))
    return rows


def text(row):
    return [str(row[0])] + ["" if v is None else f"{v:.3f}" for v in row[1:]]


def published(name):
    with open(HERE / name, newline="") as f:
        return list(csv.reader(f))


def check(t, y):
    """Compare with the published rows. Returns the number that differ."""
    bad = 0
    for run, window in WINDOWS.items():
        want = [r[1:] for r in published("allan.csv") if r[0] == run]
        got = [text(r) for r in analyse(t, y, *window)]
        same = got == want
        bad += not same
        print(f"allan.csv   {run:28} {len(want):2} rows  {'reproduced' if same else 'DIFFERENT'}")
    want = [r[1:] for r in published("hourly.csv") if r[0] == "budget_cable_capped"]
    got = []
    for r in want:
        x = y[(t >= int(r[0])) & (t < int(r[0]) + 1)]
        got.append([r[0], f"{x.mean():.2f}", f"{allan(x, 120):.2f}"])
    same = got == want
    print(
        f"hourly.csv  {'budget_cable_capped':28} {len(want):2} rows  {'reproduced' if same else 'DIFFERENT'}"
    )
    return bad + (not same)


def sensitivity(t, y):
    print("\nAllan deviation in fA for other windows. The published ones are marked *")
    print(f"{'hours':>12} {'10 min':>8} {'30 min':>8}")
    for a, b in (
        (0, 12),
        (0.5, 12),
        (1, 12),
        (2, 12),
        (0, 6.5),
        (0.5, 6.5),
        (1, 6.5),
        (2, 6.5),
        (1, 6),
        (1, 7),
    ):
        rows = {r[0]: r[1] for r in analyse(t, y, a, b if b < 12 else 99)}
        mark = "*" if (a, b) in ((1, 12), (1, 6.5)) else " "
        print(f"{a:>5} to {b:<4}{mark}{rows[600]:>8.2f} {rows[1800]:>8.2f}")


def main():
    p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    p.add_argument("--start", type=float, help="hours since the run started")
    p.add_argument("--stop", type=float, help="hours since the run started")
    args = p.parse_args()
    seconds, y = np.loadtxt(HERE / "budget-cable-5s.csv", delimiter=",", skiprows=1, unpack=True)
    t = seconds / 3600
    if args.start is None and args.stop is None:
        bad = check(t, y)
        sensitivity(t, y)
        sys.exit(1 if bad else 0)
    start = 0 if args.start is None else args.start
    stop = 99 if args.stop is None else args.stop
    print("averaging_s,allan_deviation_fA,low95_fA,high95_fA,hadamard_deviation_fA")
    for r in analyse(t, y, start, stop):
        print(",".join(text(r)))


if __name__ == "__main__":
    main()
