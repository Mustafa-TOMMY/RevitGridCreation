# Coordinate and label syntax (`GridAxisParser.cs`)

The dialog takes plain whitespace/comma/semicolon-separated strings for each
axis. There are two coordinate modes and one label format; which mode an
axis uses is fixed by what it's for, not chosen by the user.

## Cumulative coordinates (X and Y grids)

`ParseCumulativeCoordinates(text)`:

- The **first** token is an absolute starting position.
- Every token after that is an **increment** added to the running position -
  not a new absolute value.
- A token of the form `N*value` repeats that increment `N` times, emitting
  one position per repeat (so one token can produce many grid lines).

```
"0 6000 1000 8*6000"
  -> 0                              (start)
  -> 0 + 6000        = 6000
  -> 6000 + 1000      = 7000
  -> 7000 + 6000      = 13000   (1st of the 8 repeats)
  -> 13000 + 6000     = 19000   (2nd)
  -> ... (6 more) ...
  -> final position   = 55000   (8th)
= [0, 6000, 7000, 13000, 19000, 25000, 31000, 37000, 43000, 49000, 55000]
```

Why cumulative: this is the Tekla-style input convention the add-in exists to
replicate - a structural grid is naturally described as "bay spacings", not
as absolute positions typed out one by one.

## Absolute coordinates (Z / Levels)

`ParseAbsoluteCoordinates(text)`: every token is used as-is, no running
total, no `N*value` repeat syntax. `"0 3000 6000"` is exactly three levels at
0mm, 3000mm, 6000mm - not a cumulative chain.

Why absolute, not cumulative, for Z: level elevations are naturally thought
of and specified as absolute heights ("ground, +3000, +6000"), not as
storey-height deltas chained from a start - and unlike X/Y there's no
Tekla-style bay-spacing convention to mirror here.

## Labels

`ParseLabels(text, count, numeric)`:

1. Take whatever tokens were actually typed, in order, up to `count` of them.
2. If fewer than `count` were typed, **auto-continue** from the last given
   token: numeric mode increments the trailing integer (or starts from
   `index+1` if nothing was typed at all); alphabetic mode increments the
   trailing letter sequence like a spreadsheet column (`...Y, Z, AA, AB...`),
   or starts from `A, B, C...` if nothing was typed.
3. The result always has **exactly** `count` entries - callers never need to
   pad or truncate it themselves.

Convention used everywhere in this project (the real dialog's defaults, the
service code, and every promo-video scene): **X labels are numeric, Y labels
are alphabetic**. This isn't enforced by the parser itself (`numeric` is just
a caller-supplied bool) - it's enforced by `GridManagerService.Apply` passing
`numeric: true` for X and `numeric: false` for Y. If you ever add a new UI
surface (a promo scene, a test fixture, a different dialog) that shows grid
labels, keep this convention or it will visibly contradict every other
X/Y-labeled grid in the project - this exact inconsistency was caught and
fixed once already in the promo videos (a scene editing an "X" field was
drawing its grid lines with alphabetic labels).

Z labels use `numeric: true` too, but are optional: if the Z Labels field is
blank, `GridManagerService` leaves existing level names alone (or lets Revit
auto-name new ones "Level 1", "Level 2"...) rather than forcing a label.

## Worked example matching the dialog's own placeholder defaults

```
X coordinates: "0.00 6000.00 1000.00 8*6000.00"   -> 11 positions
X labels:      "1 2 3 4 5 6 7 8 9 10 11"          -> used as typed, no auto-continue needed
Y coordinates: "0.00 4*6000.00"                    -> 5 positions
Y labels:      "A B C D E"                          -> used as typed
```
