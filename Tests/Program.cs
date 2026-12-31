using RaidRecast;
var a = System.Text.Json.JsonSerializer.Deserialize<Rule[]>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Actions.json")));
int n = 0;
void Check(bool ok) { if (!ok) throw new Exception($"Check {n + 1}"); n++; }
Check(a.Select(r => r.Key).Distinct().Count() == 65);
for (int level = 1; level <= 100; level++)
{
    var rows = a.Where(r => r.Min <= level && r.Max >= level).ToArray();
    Check(rows.DistinctBy(r => r.Key).Count() == rows.Length && rows.DistinctBy(r => r.Id).Count() == rows.Length);
}
var e = new Engine(a);
Member m = new(1, 11, 22, 100, 5, "One", false), b = new(2, 12, 22, 100, 6, "Two", false);
e.Sync([b, m]);
Tile T(int k, long id = 1) => e.Tiles.Single(t => t.M.Id == id && t.R.Key == k);
Check(e.Tiles[0].M == m && T(3557).Duplicate && e.Left(T(3557), 0) == null);
e.Cast(11, 3557, 1, 0); e.Cast(12, 3557, 1, 2000); e.Cast(11, 3557, 1, 2500);
e.Sync([b with { Slot = 5 }, m with { Slot = 6 }]);
Check(e.Left(T(3557), 3000) == 117 && e.Left(T(3557, 2), 3000) == 119);
Check(e.Left(T(3557), 120000) == 0);
e.Sync([m, b with { Job = 30 }]); Check(!T(3557).Duplicate && T(7549).Duplicate);
e.Sync([m with { Job = 38 }, b]); e.Cast(11, 15998, 4, 0); e.Cast(11, 16196, 5, 7000);
Check(e.Left(T(15998), 7000) == 113);
e.Reset(true); Check(e.Left(T(15998), 7000) == 0);
e.Reset(false); Check(e.Left(T(15998), 7000) == null);
foreach (var r in a)
{
    e.Sync([m with { Job = r.Jobs[0], Level = r.Min }, b]);
    e.Cast(11, r.Id, 1, 0); Check(e.Left(T(r.Key), 1000) == r.Seconds - 1);
    e.Sync([]); Check(e.Tiles.Length == 0);
}
Check(Layout.Edge(0).Y < 0 && Layout.Edge(.25f).X > 0 && Layout.Edge(.5f).Y > 0 && Layout.Edge(.75f).X < 0);
foreach (bool rtl in new[] { false, true }) for (int c = 1; c <= 12; c++)
    {
        Check(Enumerable.Range(0, 80).Select(i => Layout.Position(i, c, rtl ? 1 : 0, 45)).Distinct().Count() == 80);
        Check(Layout.Position(c, c, rtl ? 1 : 0, 45) == (0, 45));
    }
foreach (int id in new[] { 3585, 24300, 7405, 16012, 16889 })
{
    Check(a.Single(r => r.Id == id && r.Min == 88).Seconds == 90);
    Check(a.Single(r => r.Id == id && r.Max == 87).Seconds == 120);
}
e.Sync([m with { Job = 21 }, b with { Job = 19 }]);
e.Cast(11, 7535, 10, 10); e.Cast(12, 7535, 10, 2000);
Check(T(7535).Duplicate && e.Left(T(7535), 2010) == 58 && e.Left(T(7535, 2), 2010) > 59);
e.Sync([m with { Job = 21 }, b with { Id = 3, Job = 19 }]); Check(e.Left(T(7535, 3), 3000) == null);
Check(a.Where(r => r.Id is 7436 or 16552).All(r => r.Group == 0));
Check(a.Where(r => r.Id is 3540 or 7388).All(r => r.Group == 1));
Check(a.Where(r => r.Jobs.Any(j => j is 24 or 28 or 33 or 40)).All(r => r.Group != 1));
var self = m with { Self = true };
e.Sync([self]); Check(e.Tiles.Length == 2);
e.Sync([m]); Check(e.Tiles.Length == 0);
e.Sync([self]); Check(e.Tiles.Length == 2);
e.Cast(11, 3557, 1, 500000);
var samples = new SampleParty(a);
var demo = samples.Timers;
Check(demo.Tiles.Select(t => t.R.Group).Distinct().Count() == 3);
Check(demo.Tiles.All(t => demo.Left(t, 500000) == 0));
var pair = demo.Tiles.Where(t => t.R.Key == 3557).ToArray();
Check(pair.Length == 2 && pair.All(t => t.Duplicate));
demo.Cast(pair[0].M.Entity, 3557, 0, 500000);
Check(demo.Left(pair[0], 501000) == 119 && demo.Left(pair[1], 501000) == 0);
samples.Simulate(500000);
Check(demo.Tiles.All(t => demo.Left(t, 500000) > 0 && demo.Left(t, 530000) == 0));
demo.Reset(true);
Check(e.Left(T(3557), 501000) == 119);
e.Sync([]); Check(e.Tiles.Length == 0);
foreach (int dir in Enumerable.Range(0, 4))
{
    var end = Layout.Position(16, 0, dir, 45);
    Check(end == (dir switch { 0 => (720, 0), 1 => (-720, 0), 2 => (0, 720), _ => (0, -720) }));
    foreach (int wrap in new[] { 0, 1, 4, 12, 64 })
    {
        var origin = Layout.Fit(new(10, 1030), new(1920, 1080), 17, wrap, dir, 45, 40, true);
        var points = Enumerable.Range(0, 17).Select(i => Layout.Position(i, wrap, dir, 45)).ToArray();
        Check(points.Distinct().Count() == 17);
        Check(points.All(p => origin.X + p.X >= 4 && origin.X + p.X <= 1876 && origin.Y + p.Y >= 23 && origin.Y + p.Y <= 1034));
    }
}
Check(Layout.Timer(null) == null && Layout.Timer(0) == null && Layout.Timer(.01) == "1");
foreach (bool preview in new[] { true, false }) foreach (bool locked in new[] { true, false })
    {
        Check(!Layout.AcceptMouse(true, preview, locked));
        Check(Layout.AcceptMouse(false, preview, locked) == (preview || !locked));
    }
Check(!Layout.Hover(true, true) && Layout.Hover(false, true) && !Layout.Hover(false, false));
e.Sync([m with { Job = 39 }, b with { Job = 39 }]);
Check(e.Tiles.Length == 4 && e.Tiles.All(t => t.Duplicate && t.R.Key is 24405 or 7549));
Check(e.Tiles.Count(t => t.R.Key == 24405 && t.R.Group == 0) == 2);
Check(e.Tiles.Count(t => t.R.Key == 7549 && t.R.Group == 1) == 2);
foreach (bool rows in new[] { true, false })
    foreach (bool left in new[] { true, false })
        foreach (bool up in new[] { true, false })
        {
            var (dir, rev) = Layout.Flow(rows, left, up);
            int dx = left ? -45 : 45, dy = up ? -45 : 45;
            foreach (int limit in new[] { 0, 1, 3, 4, 12 })
            {
                var origin = Layout.Fit(new(15, 1029), new(1920, 1080), 17, limit, dir, 45, 40, true, rev);
                var bounds = Layout.Bounds(17, limit, dir, 45, rev);
                var points = Enumerable.Range(0, 17).Select(i => Layout.Position(i, limit, dir, 45, rev)).ToArray();
                Check(bounds.Min.X == points.Min(p => p.X) && bounds.Min.Y == points.Min(p => p.Y));
                Check(points.All(p => origin.X + p.X >= 4 && origin.X + p.X <= 1876 && origin.Y + p.Y >= 23 && origin.Y + p.Y <= 1034));
                for (int i = 0; i < 17; i++)
                {
                    int line = i / (limit == 0 ? 17 : limit), slot = i % (limit == 0 ? 17 : limit);
                    Check(points[i] == (rows ? (slot * dx, line * dy) : (line * dx, slot * dy)));
                }
            }
        }
Check(!Layout.CanDrag(false, true) && !Layout.CanDrag(true, false) && Layout.CanDrag(false, false));
e.Sync([self]); e.Cast(11, 3557, 9, 1000000);
e.Sync([self, b]); Check(e.Left(T(3557), 1001000) == 119 && T(3557).Duplicate);
e.Sync([self]); Check(e.Left(T(3557), 1002000) == 118 && !T(3557).Duplicate);
var look = new Appearance();
Check(look.Format(119.2, false) == "120" && look.Format(null, false) == null && look.Format(0, false) == null);
look.Tenths = true;
Check(look.Format(.01, false) == "0.1" && look.Format(5.19, true) == "~5.2" && look.Format(10, false) == "10");
Check(look.Emphasize(5) && !look.Emphasize(5.1) && !look.Emphasize(0));
look.Numbers = false; Check(look.Format(5, false) == null);
foreach (bool small in new[] { false, true }) foreach (int size in new[] { 32, 40, 64, 80 }) foreach (int scale in new[] { 75, 100, 135 })
        {
            look.Small = small; look.Scale = scale; look.LabelScale = 130;
            var tag = look.Place(size, 2.6f, true, 0);
            foreach (float ratio in new[] { .6f, 1.7f, 2.4f })
            {
                var time = look.Place(size, ratio, false, tag.y + tag.size + 2);
                Check(time.y >= tag.y + tag.size + 1 && time.x + time.size * ratio <= size - 2 && time.size > 0 && time.y + time.size <= size);
            }
        }
Check(a.Single(r=>r.Id==16014).Group==2);
e.Sync([self with{Job=38},b with{Job=38}]);
Check(e.Tiles.Count(t=>t.R.Id==16014 && t.R.Group==2 && t.Duplicate)==2);
Check(e.Tiles.Count(t=>t.R.Id==16012 && t.R.Group==1)==2);
Check(e.Tiles.Count(t=>t.R.Id==16015 && t.R.Group==2)==2);
Console.WriteLine($"{n} checks passed");
