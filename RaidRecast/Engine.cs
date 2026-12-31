namespace RaidRecast;

public record Rule(int Key, int Group, int[] Jobs, int Priority, int Order, uint Id, string Label, uint Icon, int Min, int Max, int Seconds);
public record Member(long Id, uint Entity, int Job, int Level, int Slot, string Name, bool Self);
public record Tile(Member M, Rule R, bool Duplicate);
public class Engine(Rule[] rules)
{
    readonly Dictionary<(long, int), (long Start, uint Sequence)> times = new();
    public Tile[] Tiles { get; private set; } = [];
    public void Sync(Member[] party)
    {
        var entries = (from r in rules
                       from m in party
                       where (party.Length > 1 || m.Self) && r.Jobs.Contains(m.Job) && m.Level >= r.Min && m.Level <= r.Max
                       orderby r.Group, r.Priority, r.Order, m.Slot
                       select (m, r)).ToArray();
        Tiles = entries.Select(x => new Tile(x.m, x.r, entries.Count(y => y.r.Key == x.r.Key) > 1)).ToArray();
        foreach (var k in times.Keys.ToArray())
            if (!Tiles.Any(t => t.M.Id == k.Item1 && t.R.Key == k.Item2)) times.Remove(k);
    }
    public void Cast(uint entity, uint id, uint seq, long now)
    {
        var t = Array.Find(Tiles, x => x.M.Entity == entity && x.R.Id == id);
        if (t == null) return;
        var k = (t.M.Id, t.R.Key);
        if (times.TryGetValue(k, out var prev) && (now - prev.Start < 1000 ||
          (seq != 0 && seq == prev.Sequence && now - prev.Start < 10000))) return;
        times[k] = (now, seq);
    }
    public void Reset(bool ready)
    {
        times.Clear();
        if (ready) foreach (var t in Tiles) times[(t.M.Id, t.R.Key)] = (-1000000, 0);
    }
    public double? Left(Tile t, long now) => times.TryGetValue((t.M.Id, t.R.Key), out var p)
      ? Math.Max(0, t.R.Seconds - (now - p.Start) / 1000.0) : null;
}

public static class Layout
{
    // The anchor is the first action. Reverse layouts grow toward negative coordinates.
    public static (int X, int Y) Position(int index, int wrap, int direction, int pitch, bool reverseWrap = false)
    {
        int along = (wrap == 0 ? index : index % wrap) * pitch;
        int across = wrap == 0 ? 0 : index / wrap * pitch * (reverseWrap ? -1 : 1);
        return direction switch { 1 => (-along, across), 2 => (across, along), 3 => (across, -along), _ => (along, across) };
    }
    public static (int direction, bool reverseWrap) Flow(bool rows, bool left, bool up)
        => rows ? (left ? 1 : 0, up) : (up ? 3 : 2, left);

    public static (System.Numerics.Vector2 Min, System.Numerics.Vector2 Max) Bounds(int count, int wrap, int direction, int pitch, bool reverseWrap)
    {
        if (count <= 0) return default;
        // Include the longest line even when the last line is only partly filled.
        var a = Position((wrap == 0 ? count : Math.Min(count, wrap)) - 1, wrap, direction, pitch, reverseWrap);
        var b = Position(count - 1, wrap, direction, pitch, reverseWrap);
        return (new(Math.Min(0, Math.Min(a.X, b.X)), Math.Min(0, Math.Min(a.Y, b.Y))),
                new(Math.Max(0, Math.Max(a.X, b.X)), Math.Max(0, Math.Max(a.Y, b.Y))));
    }
    public static System.Numerics.Vector2 Fit(System.Numerics.Vector2 anchor, System.Numerics.Vector2 screen, int count, int wrap, int direction, int pitch, int size, bool heading, bool reverseWrap = false)
    {
        if (count == 0) return anchor;
        var (min, max) = Bounds(count, wrap, direction, pitch, reverseWrap);
        float Clamp(float value, float low, float high) => Math.Clamp(value, low, Math.Max(low, high));
        return new(Clamp(anchor.X, 4 - min.X, screen.X - size - 4 - max.X),
                   Clamp(anchor.Y, (heading ? 23 : 4) - min.Y, screen.Y - size - 6 - max.Y));
    }
    public static bool CanDrag(bool pass, bool locked) => !pass && !locked;
    public static bool AcceptMouse(bool pass, bool preview, bool locked) => !pass && (preview || !locked);
    public static bool Hover(bool pass, bool tooltip) => !pass && tooltip;
    public static string? Timer(double? seconds) => seconds is > 0 ? Math.Ceiling(seconds.Value).ToString() : null;
    public static System.Numerics.Vector2 Edge(float fraction)
    {
        float a = fraction * MathF.Tau;
        var v = new System.Numerics.Vector2(MathF.Sin(a), -MathF.Cos(a));
        return v * (.5f / Math.Max(Math.Abs(v.X), Math.Abs(v.Y)));
    }
    public static string Hint(Tile t) => t.R.Id switch
    {
        34685 => "Tempera Coat estimate. Absorption can shorten the recast.",
        16014 => "Improvised Finish shares this use of Improvisation.",
        16536 when t.M.Level >= 100 => "Divine Caress depends on Temperance.",
        16559 when t.M.Level >= 100 => "Sun Sign depends on Neutral Sect.",
        3586 => "Seraphism can change this recast.",
        _ => ""
    };
}

public sealed class SampleParty
{
    public Engine Timers { get; }
    public SampleParty(Rule[] rules)
    {
        Timers = new(rules);
        int[] jobs = [21, 19, 28, 33, 22, 22, 23, 35];
        Timers.Sync(jobs.Select((job, i) => new Member(-1000 - i, (uint)i + 1, job, 100, i + 1, $"Example {i + 1}", false)).ToArray());
        Timers.Reset(true);
    }

    public void Simulate(long now)
    {
        Timers.Reset(true);
        int index = 0;
        foreach (var tile in Timers.Tiles)
        {
            int left = 1 + (index++ * 7 + 8) % Math.Min(30, tile.R.Seconds);
            Timers.Cast(tile.M.Entity, tile.R.Id, 0, now - 1000L * (tile.R.Seconds - left));
        }
    }
}

[Serializable]
public sealed class Appearance
{
    public bool Small, Tenths, Numbers = true, Sweep = true, Highlight = true;
    public int Scale = 100, LabelScale = 100, Outline = 1, Backdrop = 45, LabelBackdrop = 85, Shade = 62, FinalSeconds = 5;
    public string? Format(double? seconds, bool estimate)
    {
        if (!Numbers || seconds is not > 0) return null;
        var text = Tenths && seconds < 10
          ? (Math.Ceiling(seconds.Value * 10) / 10).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)
          : Layout.Timer(seconds);
        return estimate ? "~" + text : text;
    }
    public bool Emphasize(double? seconds) => Highlight && seconds is > 0 && seconds <= FinalSeconds;
    // Reserve separate bands for a duplicate owner and the remaining time.
    public (float x, float y, float size) Place(float side, float aspect, bool badge, float reserved)
    {
        float desired = side * (badge ? .32f * LabelScale : (Small ? .37f : .56f) * Scale) / 100;
        float top = badge ? 1 : Math.Max(1, reserved);
        float height = Math.Min(desired, Math.Min((side - 6) / aspect, side - top - 2));
        float x = badge || Small ? 3 : (side - height * aspect) / 2;
        float y = badge ? 1 : Small ? side - height - 2 : (side + top - 1 - height) / 2;
        return (x, y, height);
    }
}
