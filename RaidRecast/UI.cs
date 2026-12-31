using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Textures;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
namespace RaidRecast;

public unsafe partial class Plugin
{
    readonly Dalamud.Interface.ManagedFontAtlas.IFontHandle digits;
    static readonly string[] Names = ["Raid Buff", "Party Mitigation", "Healing & Shields"];
    const string Jobs = "PLD MNK WAR DRG BRD WHM BLM ACN SMN SCH ROG NIN MCH DRK AST SAM RDM BLU GNB DNC RPR SGE VPR PCT";
    static readonly string[] Directions = ["Left to right", "Right to left", "Top to bottom", "Bottom to top"];
    float duration;
    void Draw()
    {
        if (show) SettingsPanel();
        if (!show && preview) Preview(false);
        if (client.IsPvP || objects.LocalPlayer == null || (!preview && roster.Length == 0)) return;
        if (preview) ImGui.GetForegroundDrawList().AddText(ImGui.GetMainViewport().Pos + new Vector2(16, 16), 0xff85dfff, "RaidRecast  |  PREVIEW");
        for (int i = 0; i < 3; i++) if (cfg.Grids[i].Enabled) Panel(i);
        if (cfg.Countdown && !preview)
        {
            var c = AgentCountDownSettingDialog.Instance();
            if (c != null && c->Active && c->TimeRemaining > 0)
            {
                float left = c->TimeRemaining; duration = Math.Max(duration, left);
                var d = ImGui.GetForegroundDrawList(); var p = ImGui.GetIO().DisplaySize * new Vector2(.5f, .68f) - new Vector2(77, 0);
                d.AddRectFilled(p, p + new Vector2(154, 15), 0xcc171717);
                d.AddRectFilled(p, p + new Vector2(154 * left / duration, 15), 0xff4144cd);
                d.AddText(p + new Vector2(158, 0), 0xffdceff5, Math.Ceiling(left).ToString());
            }
            else duration = 0;
        }
    }
    void SettingsPanel()
    {
        bool save = false;
        if (ImGui.Begin("RaidRecast", ref show, ImGuiWindowFlags.AlwaysAutoResize))
        {
            if (hook?.IsEnabled != true) ImGui.TextUnformatted("Action capture unavailable. Check the Dalamud log.");
            bool examples = preview;
            if (ImGui.Checkbox("Layout preview", ref examples)) Preview(examples);
            if (preview)
            {
                if (!cfg.ClickThrough) ImGui.TextUnformatted("Drag unlocked icons. Right-click to simulate a cast.");
                if (ImGui.Button("Simulate cooldowns")) samples.Simulate(Environment.TickCount64);
                ImGui.SameLine();
                if (ImGui.Button("Reset examples")) samples.Timers.Reset(true);
                ImGui.SameLine();
                if (ImGui.Button("Done")) Preview(false);
            }

            ImGui.Separator();
            if (!hasAlias) ImGui.TextUnformatted("/rr unavailable. Use /raidrecast.");
            save |= ImGui.Checkbox("Click through all icons", ref cfg.ClickThrough);
            if (cfg.ClickThrough) ImGui.TextUnformatted("Turn off click-through to drag or hover icons.");
            save |= ImGui.Checkbox("Pull countdown", ref cfg.Countdown);
            ImGui.BeginDisabled(cfg.ClickThrough); save |= ImGui.Checkbox("Player tooltips", ref cfg.Tooltip); ImGui.EndDisabled();
            if (ImGui.CollapsingHeader("Cooldown appearance"))
            {
                var look = cfg.Look;
                save |= ImGui.Checkbox("Show countdown", ref look.Numbers);
                if (look.Numbers)
                {
                    if (ImGui.RadioButton("Large centered", !look.Small)) { look.Small = false; save = true; }
                    ImGui.SameLine();
                    if (ImGui.RadioButton("Small bottom left", look.Small)) { look.Small = true; save = true; }
                    save |= ImGui.SliderInt("Timer size", ref look.Scale, 75, 135, "%d%%");
                    save |= ImGui.SliderInt("Timer background", ref look.Backdrop, 0, 100, "%d%%");
                    save |= ImGui.Checkbox("Tenths below 10 seconds", ref look.Tenths);
                    save |= ImGui.Checkbox("Highlight final seconds", ref look.Highlight);
                    if (look.Highlight) save |= ImGui.SliderInt("Highlight at", ref look.FinalSeconds, 1, 15, "%d s");
                }
                save |= ImGui.Checkbox("Clockwise sweep", ref look.Sweep);
                if (look.Sweep) save |= ImGui.SliderInt("Sweep darkness", ref look.Shade, 10, 95, "%d%%");
                save |= ImGui.SliderInt("Text outline", ref look.Outline, 0, 2, "%d px");
                ImGui.Separator();
                ImGui.TextUnformatted("Duplicate actions");
                save |= ImGui.SliderInt("Job and slot size", ref look.LabelScale, 85, 130, "%d%%");
                save |= ImGui.SliderInt("Label background", ref look.LabelBackdrop, 0, 100, "%d%%");
                if (ImGui.Button("Reset appearance")) { cfg.Look = new(); save = true; }
            }
            for (int i = 0; i < 3; i++) if (ImGui.CollapsingHeader(Names[i]))
                {
                    ImGui.PushID(i); var g = cfg.Grids[i];
                    save |= ImGui.Checkbox("Show", ref g.Enabled); ImGui.SameLine();
                    save |= ImGui.Checkbox("Lock", ref g.Locked); if (ImGui.IsItemHovered()) ImGui.SetTooltip("Prevent dragging this segment, including in preview."); ImGui.SameLine();
                    save |= ImGui.Checkbox("Hide self in party", ref g.HideSelf);
                    save |= ImGui.Checkbox("Heading", ref g.Heading);
                    bool rows = g.Direction < 2;
                    bool left = rows ? g.Direction == 1 : g.ReverseWrap;
                    bool up = rows ? g.ReverseWrap : g.Direction == 3;
                    bool Choice(string label, string first, string second, ref bool value)
                    {
                        if (!ImGui.BeginCombo(label, value ? second : first)) return false;
                        bool old = value;
                        if (ImGui.Selectable(first, !value)) value = false;
                        if (ImGui.Selectable(second, value)) value = true;
                        ImGui.EndCombo();
                        return old != value;
                    }
                    save |= Choice("Fill first", "Columns", "Rows", ref rows);
                    save |= Choice("Horizontal", Directions[0], Directions[1], ref left);
                    save |= Choice("Vertical", Directions[2], Directions[3], ref up);
                    (g.Direction, g.ReverseWrap) = Layout.Flow(rows, left, up);
                    save |= ImGui.Checkbox(g.Direction < 2 ? "Wrap into rows" : "Wrap into columns", ref g.Wrap);
                    if (g.Wrap)
                    {
                        save |= ImGui.SliderInt(g.Direction < 2 ? "Per row" : "Per column", ref g.Columns, 1, 64);
                        g.Columns = Math.Clamp(g.Columns, 1, 64);
                    }
                    save |= ImGui.SliderInt("Size", ref g.Size, 32, 80);
                    save |= ImGui.SliderInt("Spacing", ref g.Gap, 0, 16);
                    save |= ImGui.SliderInt("Opacity", ref g.Opacity, 20, 100);
                    if (ImGui.Button("Reset position")) { g.X = 80; g.Y = 90 + i * 170; save = true; }
                    if (ImGui.TreeNode("Actions"))
                    {
                        ImGui.BeginChild("list", new Vector2(330, 185));
                        foreach (var set in rules.Where(r => r.Group == i).GroupBy(r => r.Key))
                        {
                            bool on = !cfg.Hidden.Contains(set.Key);
                            if (ImGui.Checkbox(string.Join(" / ", set.Select(x => x.Label).Distinct()), ref on))
                            {
                                if (on) cfg.Hidden.Remove(set.Key); else cfg.Hidden.Add(set.Key); save = true;
                            }
                        }
                        ImGui.EndChild(); ImGui.TreePop();
                    }
                    ImGui.PopID();
                }
        }
        ImGui.End(); if (save) pi.SavePluginConfig(cfg);
    }
    void Panel(int i)
    {
        var g = cfg.Grids[i]; int pitch = g.Size + g.Gap;
        var tiles = (preview ? samples.Timers : engine).Tiles;
        bool Visible(Tile t) => t.R.Group == i && !cfg.Hidden.Contains(t.R.Key) && (party.Length < 2 || !g.HideSelf || !t.M.Self);
        int count = 0; foreach (var tile in tiles) if (Visible(tile)) count++;
        int wrap = g.Wrap ? g.Columns : 0;
        var view = ImGui.GetMainViewport();
        var origin = Layout.Fit(new(g.X, g.Y), view.Pos + view.Size, count, wrap, g.Direction, pitch, g.Size, g.Heading, g.ReverseWrap);
        var d = ImGui.GetBackgroundDrawList();
        int n = 0;
        foreach (var t in tiles)
        {
            if (!Visible(t)) continue;
            if (n == 0 && g.Heading) d.AddText(origin + Layout.Bounds(count, wrap, g.Direction, pitch, g.ReverseWrap).Min - new Vector2(0, 21), 0xffdceff5, Names[i]);
            var offset = Layout.Position(n, wrap, g.Direction, pitch, g.ReverseWrap);
            var p = origin + new Vector2(offset.X, offset.Y); n++;
            Icon(t, g, p);
            if (Layout.AcceptMouse(cfg.ClickThrough, preview, g.Locked))
            {
                ImGui.SetNextWindowPos(p); ImGui.SetNextWindowSize(new Vector2(g.Size));
                ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, Vector2.Zero);
                ImGui.Begin($"##rr{t.M.Id}-{t.R.Key}", ImGuiWindowFlags.NoDecoration | ImGuiWindowFlags.NoBackground | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.NoMove);
                ImGui.InvisibleButton("drag", new Vector2(g.Size));
                if (preview && ImGui.IsItemClicked(ImGuiMouseButton.Right))
                    samples.Timers.Cast(t.M.Entity, t.R.Id, 0, Environment.TickCount64);
                if (Layout.CanDrag(cfg.ClickThrough, g.Locked) && ImGui.IsItemActive()) { var delta = ImGui.GetIO().MouseDelta; g.X = origin.X + delta.X; g.Y = origin.Y + delta.Y; }
                if (ImGui.IsItemDeactivated()) pi.SavePluginConfig(cfg);
                ImGui.End(); ImGui.PopStyleVar();
            }
        }
    }
    void Icon(Tile t, Grid g, Vector2 p)
    {
        var d = ImGui.GetBackgroundDrawList(); float s = g.Size;
        var q = p + new Vector2(s); var center = (p + q) / 2;
        uint Tint(uint rgb) => (rgb & 0xffffff) | ((rgb >> 24) * (uint)g.Opacity / 100 << 24);
        var icon = textures.GetFromFile(iconPaths[t.R.Icon]).GetWrapOrDefault()
            ?? textures.GetFromGameIcon(new GameIconLookup(t.R.Icon, hiRes: true)).GetWrapOrDefault();
        if (icon != null) d.AddImage(icon.Handle, p, q, Vector2.Zero, Vector2.One, Tint(0xffffffff));
        var left = (preview ? samples.Timers : engine).Left(t, Environment.TickCount64);
        if (left > 0 && cfg.Look.Sweep)
        {
            float start = 1 - (float)left / t.R.Seconds;
            Vector2 Edge(float f) => center + s * Layout.Edge(f);
            var last = Edge(start);
            foreach (float f in (ReadOnlySpan<float>)[.125f, .375f, .625f, .875f, 1f])
            {
                if (f <= start) continue; var next = Edge(f);
                d.AddTriangleFilled(center, last, next, Tint((uint)(cfg.Look.Shade * 255 / 100) << 24)); last = next;
            }
        }
        var frame = textures.GetFromFile(Path.Combine(dir, "ActionOverlay.png")).GetWrapOrDefault();
        if (frame != null) d.AddImage(frame.Handle, p - new Vector2(.1f, .05f) * s, q + new Vector2(.1f, .15f) * s, Vector2.Zero, Vector2.One, Tint(0xffffffff));
        if (g.Opacity == 0) return;
        var look = cfg.Look;
        var number = look.Format(left, t.R.Id == 34685);
        if (t.Duplicate || number != null || (left > 0 && t.R.Id == 34685))
        {
            using var font = digits.Push();
            float reserved = 0;
            void Print(string msg, bool badge, uint color)
            {
                var aspect = ImGui.CalcTextSize(msg).X / ImGui.GetFontSize();
                var (x, y, size) = look.Place(s, Math.Max(aspect, .1f), badge, reserved);
                var pos = p + new Vector2(MathF.Round(x), MathF.Round(y));
                var extent = new Vector2(size * aspect, size);
                int alpha = badge ? look.LabelBackdrop : look.Backdrop;
                if (alpha > 0) d.AddRectFilled(pos - new Vector2(2, 1), pos + extent + new Vector2(2, 1), ((uint)(alpha * 255 / 100) << 24) | 0x0014100d, 3f);
                var face = ImGui.GetFont();
                if (look.Outline > 0)
                {
                    float stroke = badge ? 1 : look.Outline;
                    for (int dx = -1; dx <= 1; dx++) for (int dy = -1; dy <= 1; dy++)
                            if (dx != 0 || dy != 0) d.AddText(face, size, pos + new Vector2(dx, dy) * stroke, 0xe01a1311, msg);
                }
                d.AddText(face, size, pos, color, msg);
                if (badge) reserved = y + size + 2;
            }
            if (t.Duplicate) Print($"{Jobs.Substring((t.M.Job - 19) * 4, 3)} {t.M.Slot}", true, 0xffffffff);
            if (number != null) Print(number, false, look.Emphasize(left) ? 0xff62dfff : 0xffe4f6ff);
            else if (t.R.Id == 34685 && left > 0) Print("~", false, 0xffe4f6ff);
        }
        if (Layout.Hover(cfg.ClickThrough, cfg.Tooltip) && ImGui.IsMouseHoveringRect(p, q, false))
            ImGui.SetTooltip($"{t.M.Name} · {t.R.Label}\n{(left == null ? "Unknown" : left > 0 ? $"Estimated {Math.Ceiling(left.Value)}s" : "Recast elapsed")}\n{Layout.Hint(t)}");
    }
}
