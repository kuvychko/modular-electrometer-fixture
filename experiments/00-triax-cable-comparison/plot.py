"""Draw the figures in this folder from its CSV files. Needs matplotlib only.

Run from anywhere: python plot.py
"""

import csv
from collections import defaultdict
from pathlib import Path

import matplotlib

matplotlib.use("Agg")
import matplotlib.pyplot as plt

HERE = Path(__file__).parent
INK, MUTED, GRID, AXIS = "#191919", "#666666", "#e7e7e7", "#c2c2c2"
SERIES = {
    "617_capped": ("617 alone", "#257de0"),
    "budget_cable_capped": ("Budget cable", "#f47230"),
    "belden_cable_plugs": ("Belden cable, original plugs", "#00b894"),
    "belden_cable_cut": ("Belden cable, plugs cut off, cleaned", "#f2a600"),
    "belden_cable_trimmed_repeat": ("Belden cable, split end cut off", "#8a4fd3"),
}
plt.rcParams.update(
    {
        "font.family": "sans-serif",
        "font.size": 10,
        "text.color": INK,
        "axes.edgecolor": AXIS,
        "axes.labelcolor": MUTED,
        "xtick.color": MUTED,
        "ytick.color": MUTED,
        "axes.spines.top": False,
        "axes.spines.right": False,
        "axes.grid": True,
        "axes.axisbelow": True,
        "grid.color": GRID,
        "grid.linewidth": 0.8,
        "lines.linewidth": 2,
        "lines.solid_capstyle": "round",
    }
)


def load(name, x, y):
    out = defaultdict(lambda: ([], []))
    with open(HERE / name, newline="") as f:
        for row in csv.DictReader(f):
            out[row["run"]][0].append(float(row[x]))
            out[row["run"]][1].append(float(row[y]))
    return out


def title(ax, text):
    ax.set_title(text, loc="left", fontsize=11, fontweight="bold", color=INK)


def label(ax, x, y, text, **kw):
    ax.annotate(text, (x, y), color=INK, fontsize=9, **kw)


def save(fig, name):
    fig.savefig(HERE / name, dpi=160, facecolor="white", metadata={"Software": None})
    plt.close(fig)


def current():
    data = load("current.csv", "elapsed_h", "current_fA")
    fig, (top, low) = plt.subplots(2, 1, figsize=(8, 7.2), sharex=True, layout="constrained")
    for run, (_, colour) in SERIES.items():
        pts = [(h, i) for h, i in zip(*data[run], strict=True) if h <= 12]
        top.plot(*zip(*pts, strict=True), color=colour)
        if run not in ("belden_cable_plugs", "belden_cable_cut"):
            low.plot(*zip(*pts, strict=True), color=colour)
    top.set(ylim=(0, 500), ylabel="Current, fA")
    low.set(ylim=(0, 20), xlim=(0, 12), ylabel="Current, fA", xlabel="Hours since the run started")
    low.set_yticks([0, 5, 10, 15, 20])
    title(top, "The Belden cable's offset went away with its split end")
    title(low, "Zoomed in: both cables stay near the 617's own reading")
    label(top, 7.0, 275, "Belden cable, plugs cut off, cleaned")
    label(top, 7.0, 175, "Belden cable, original plugs")
    label(top, 4.6, 26, "Belden cable with split end cut off, budget cable, 617 alone")
    label(low, 4.3, 13.2, "617 alone")
    label(low, 9.9, 15.2, "Budget cable", ha="right")
    label(low, 2.2, 7.3, "Belden cable, split end cut off")
    save(fig, "current.png")


def allan():
    data = load("allan.csv", "averaging_s", "allan_deviation_fA")
    low = load("allan.csv", "averaging_s", "low95_fA")
    high = load("allan.csv", "averaging_s", "high95_fA")
    fig, ax = plt.subplots(figsize=(8, 5.6), layout="constrained")
    for run, (_, colour) in SERIES.items():
        ax.plot(*data[run], color=colour, marker="o", markersize=5)
    quiet, orange = "budget_cable_capped_quiet", SERIES["budget_cable_capped"][1]
    ax.plot(
        *data[quiet], color=orange, marker="o", markersize=5, markerfacecolor="white", linestyle=(0, (4, 2))
    )
    for run, colour in ((quiet, orange), ("617_capped", SERIES["617_capped"][1])):
        ax.fill_between(low[run][0], low[run][1], high[run][1], color=colour, alpha=0.1, linewidth=0)
    ax.set(xscale="log", yscale="log", xlabel="Averaging time", ylabel="Allan deviation, fA")
    ticks = {5: "5 s", 60: "1 min", 600: "10 min", 3600: "1 h"}
    ax.set_xticks(list(ticks), list(ticks.values()))
    ax.set_yticks([0.05, 0.1, 0.5, 1, 5, 10], ["0.05", "0.1", "0.5", "1", "5", "10"])
    ax.minorticks_off()
    ax.set(xlim=(4, 11000), ylim=(0.025, 15))
    title(ax, "Without its split end, the Belden cable is nearly as quiet as the 617")
    label(ax, 1300, 0.031, "617 alone", ha="center")
    label(ax, 6.5, 0.085, "Belden cable,\nsplit end cut off", va="center")
    label(ax, 14, 3.1, "Budget cable")
    label(ax, 4100, 0.63, "whole run, with bursts", va="center", ha="center")
    label(ax, 660, 0.36, "quiet hours only", va="center")
    label(ax, 1000, 6.3, "Belden cable,\noriginal plugs", ha="right", va="center")
    label(ax, 1500, 2.95, "Belden cable,\nplugs cut off, cleaned", va="center")
    save(fig, "allan.png")


def voltage():
    data = load("voltage.csv", "elapsed_s", "voltage_mV")
    fig, ax = plt.subplots(figsize=(8, 4.2), layout="constrained")
    for run in ("budget_cable_capped", "belden_cable_cut", "belden_cable_trimmed"):
        t, v = data[run]
        colour = SERIES.get(run, SERIES["belden_cable_trimmed_repeat"])[1]
        ax.plot([s / 60 for s in t], v, color=colour)
    ax.set(xlim=(0, 30), ylim=(0, 800), xlabel="Minutes since zero check was released", ylabel="Voltage, mV")
    title(ax, "Left open, the Belden cable charged itself towards 0.76 V, until its end was cut off")
    label(ax, 13.5, 560, "Belden cable, plugs cut off, cleaned")
    label(ax, 10.4, 92, "Belden cable, split end cut off (10 min run)")
    label(ax, 10.4, 44, "Budget cable (10 min run)")
    save(fig, "voltage.png")


current()
allan()
voltage()
