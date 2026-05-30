# Developer Notes — Graphy Control

This file documents the non-obvious traps in the Graphy rendering pipeline. It is written for someone (possibly a future AI session) who already understands .NET WinForms and GDI+ but has not worked with this specific control before. Read this before touching anything in `Graphy.cs`.

---

## Relationship to NetworkMonitor

Graphy is consumed as a pre-built DLL by [NetworkMonitor](https://github.com/Carlosky5/NetworkMonitor). The workflow is:

1. Build Graphy in **Debug** configuration → `Graphy\bin\Debug\Graphy.dll`
2. Copy the DLL to `NetworkMonitor\lib\Graphy.dll`
3. Commit the updated DLL to the NetworkMonitor repo

NetworkMonitor references the DLL via a HintPath (`<HintPath>..\lib\Graphy.dll</HintPath>`) and does **not** use a ProjectReference. This is intentional — see section 1.

If you change the Graphy public API (add/rename/remove a property or method), you must update the Designer-generated code in `NetworkMonitor\NetworkMonitor\MainForm.Designer.vb` to match, then rebuild and re-copy the DLL.

---

## 1. Do not use ProjectReference across solutions

**Why:** A `<ProjectReference>` to a C# project from a VB.NET project in a different solution generates a machine-specific absolute path in the `.vbproj` file. The project will build on the original machine but fail immediately on any clone.

**Fix:** Build Graphy separately, copy `Graphy.dll` to `NetworkMonitor\lib\`, and reference it with a relative HintPath. This is the pattern already in place.

---

## 2. Only the Debug build is safe to distribute

The Release build of Graphy has historically had a different API surface (likely due to aggressive inlining or designer stripping). NetworkMonitor was built and tested against the Debug DLL. Using the Release DLL will cause build errors in NetworkMonitor.

Always build and copy from `bin\Debug\`, never from `bin\Release\`.

---

## 3. Graph must not draw into the overlay text area

**Symptom:** The graph line and gradient fill render on top of the overlay text in the top-left corner, making it unreadable.

**Cause:** If graph points are computed using `y = Height * (1 - ratio * PaddingHeight)`, the topmost point sits only `Height * (1 - PaddingHeight)` pixels from the top. With `PaddingHeight = 0.9` on a 100 px tall control, that is 10 px — the same height as 7pt Arial text. Anti-aliasing bleed and gradient colour make the overlap visible even when the line is technically "below" the text.

**Fix:** Compute `topMargin` from the actual font height, then clamp all graph drawing to `[topMargin, Height]`:

```csharp
float topMargin   = ShowTextOverlay ? _overlayFont.Height + 2f : 0f;
float graphHeight = Height - topMargin;
y = topMargin + graphHeight * (1f - ratio * PaddingHeight);
```

The gradient brush must also be anchored at `topMargin`, not `0`:

```csharp
_gradientBrush = new LinearGradientBrush(
    new PointF(0, topMargin), new PointF(0, Height), ...);
```

If you change the font, change the cached font object in `DisposeGdiResources` and force a cache invalidation.

---

## 4. `FillPolygon` replaces per-column `DrawLine` for gradient fill

The naive approach draws one vertical `DrawLine` per pixel column, allocating a fresh `LinearGradientBrush` and `Pen` for each — hundreds of unmanaged GDI handles per frame, none disposed. The replacement is:

- Build a `PointF[count + 2]` polygon: the data points, then `(lastX, Height)`, then `(firstX, Height)` to close the bottom
- Call `g.FillPolygon(_gradientBrush, polygon)` once with a cached brush

This reduces fill draw calls from `Width` (e.g., 300+) to **1 per frame**.

---

## 5. `DrawLines` must receive exactly `count` points — no extras

`Graphics.DrawLines` connects **every** point in the array it receives. The reusable `_pointsBuffer` is grown via `Array.Resize` and never shrunk. When the buffer is larger than the current point count (during warmup or after a width change), the extra slots contain default `PointF(0, 0)` values. Passing the full buffer causes phantom lines to the top-left corner.

**Fix:** Pass only the filled slice:

```csharp
PointF[] drawPoints = count == _pointsBuffer.Length
    ? _pointsBuffer
    : GetSlice(_pointsBuffer, count);
g.DrawLines(_linePen, drawPoints);
```

After warmup (once `count == Width`), the buffer equals `count` exactly and no copy is needed.

---

## 6. All GDI resources must be cached — never allocate inside Paint

Every `LinearGradientBrush`, `SolidBrush`, `Pen`, and `Font` created inside `Paint` (or inside a per-frame loop) is an unmanaged GDI handle that leaks if not explicitly disposed. On a 250 ms timer this is ~4 leaks/second; on a 16 ms UI repaint it is ~60/second.

**Pattern used here:**

- Each resource is a private field, initialised to `null`
- A shadow value (`_cachedLineColour`, `_cachedControlHeight`, etc.) stores the last value the resource was built from
- `UpdateCachedResources()` is called at the start of each `Paint`; it only rebuilds the resources whose inputs have changed
- All cached resources are disposed in `DisposeGdiResources()`, called from the Designer's `Dispose(bool disposing)` override

If you add a new resource, add it to both `UpdateCachedResources` and `DisposeGdiResources`.

---

## 7. `DisposeGdiResources` must be called from the Designer's `Dispose`

The Designer generates a `Dispose(bool disposing)` override in `Graphy.Designer.cs`. The custom resources must be disposed there:

```csharp
protected override void Dispose(bool disposing)
{
    if (disposing)
    {
        components?.Dispose();
        DisposeGdiResources();   // ← must be here
    }
    base.Dispose(disposing);
}
```

Do not add a second `Dispose` override in `Graphy.cs` — it will conflict with the Designer-generated one. Keep the `DisposeGdiResources()` private method in `Graphy.cs` and call it from the Designer file only.

---

## 8. `Queue<float>` for the data buffer — not `List<float>`

`List<float>.RemoveAt(0)` is O(n) because it shifts every remaining element. With a 300-wide control updating 4 times per second, this is 300 shifts × 4 times/sec = 1,200 array element moves per second just for trimming. `Queue<float>.Dequeue()` is O(1).

The trim loop at the top of `Paint` trims excess entries before computing points, keeping the queue bounded to the control width.
