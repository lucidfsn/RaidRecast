using System.Numerics;
using System.Collections.Concurrent;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using Dalamud.Configuration;
using Dalamud.Game.Command;
using Dalamud.Hooking;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Textures;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using FFXIVClientStructs.FFXIV.Client.Game.Character;
using FFXIVClientStructs.FFXIV.Client.Game.Object;
using AE = FFXIVClientStructs.FFXIV.Client.Game.Character.ActionEffectHandler;
[assembly: System.Runtime.Versioning.SupportedOSPlatform("windows7.0")]
namespace RaidRecast;

[Serializable]
public class Grid
{
    public bool Enabled = true, Locked, Heading, Reverse, HideSelf;
    public int Direction = -1; public bool Wrap, ReverseWrap;
    public int Size = 40, Gap = 5, Columns = 4, Opacity = 100;
    public float X = 80, Y;
}
[Serializable]
public class Settings : IPluginConfiguration
{
    public int Version { get; set; } = 1;
    public Grid[] Grids = [new() { Y = 90 }, new() { Y = 260, Reverse = true, HideSelf = true }, new() { Y = 470 }];
    public HashSet<int> Hidden = [];
    public Appearance Look = new();
    public bool ClickThrough, Countdown, Tooltip = true;
}
public unsafe partial class Plugin : IDalamudPlugin
{
    readonly IDalamudPluginInterface pi;
    readonly IPartyList party; readonly IPlayerState player;
    readonly IObjectTable objects;
    readonly IClientState client;
    readonly IFramework framework;
    readonly IDutyState duty;
    readonly ICommandManager commands;
    readonly ITextureProvider textures;
    readonly Settings cfg;
    readonly Rule[] rules;
    readonly Dictionary<uint, string> iconPaths;
    readonly Engine engine;
    readonly string dir;
    readonly ConcurrentQueue<(uint Actor, uint Action, uint Seq, long Time)> queue = new();
    readonly Hook<AE.Delegates.Receive>? hook;
    Member[] roster = [];
    long next;
    bool show, preview; readonly bool hasAlias;
    readonly SampleParty samples;
    void Preview(bool examples)
    {

        preview = examples;
        if (preview) samples.Timers.Reset(true);
        next = 0;
    }
    void Command(string command, string args)
    {
        if (!string.IsNullOrWhiteSpace(args)) return;
        show = !show;
        if (!show && preview) Preview(false);
    }
    public Plugin(IDalamudPluginInterface p, IPartyList list, IPlayerState playerState, IObjectTable obj, IClientState state, IFramework f,
      IDutyState d, ICommandManager c, ITextureProvider t, IGameInteropProvider interop, IPluginLog log)
    {
        dir = p.AssemblyLocation.DirectoryName!; pi = p; party = list; player = playerState; objects = obj; client = state; framework = f; duty = d; commands = c; textures = t;
        digits = p.UiBuilder.FontAtlas.NewGameFontHandle(new(Dalamud.Interface.GameFonts.GameFontFamilyAndSize.Axis18));
        cfg = p.GetPluginConfig() as Settings ?? new();
        foreach (var g in cfg.Grids)
        {
            if (g.Direction < 0)
            {
                g.Direction = g.Reverse ? 1 : 0;
                if (g.Reverse) g.X += (g.Columns - 1) * (g.Size + g.Gap);
            }
        }
        rules = System.Text.Json.JsonSerializer.Deserialize<Rule[]>(File.ReadAllText(Path.Combine(dir, "Actions.json")))!;
        iconPaths = rules.Select(r => r.Icon).Distinct().ToDictionary(id => id, id => Path.Combine(dir, "icons", $"{id}.png"));
        engine = new(rules); samples = new(rules);
        try
        {
            hook = interop.HookFromAddress<AE.Delegates.Receive>((nint)AE.MemberFunctionPointers.Receive, Receive);
            hook.Enable();
        }
        catch (Exception ex) { log.Error(ex, "Action capture unavailable"); show = true; }
        commands.AddHandler("/raidrecast", new CommandInfo(Command) { HelpMessage = "Open RaidRecast settings" });
        hasAlias = commands.AddHandler("/rr", new CommandInfo(Command) { HelpMessage = "Open RaidRecast settings" });
        f.Update += Update; d.DutyRecommenced += Restart; state.TerritoryChanged += Zone;
        p.UiBuilder.Draw += Draw; p.UiBuilder.OpenConfigUi += Open;
    }
    void Open() => show = true;
    void Receive(uint casterId, Character* actor, Vector3* pos, AE.Header* h, AE.TargetEffects* effects, GameObjectId* targets)
    {
        try
        {
            if (h != null && h->ActionType == 1) queue.Enqueue((casterId, h->ActionId, h->GlobalSequence, Environment.TickCount64));
        }
        finally { hook!.Original(casterId, actor, pos, h, effects, targets); }
    }
    void Restart(Dalamud.Game.DutyState.IDutyStateEventArgs args) { queue.Clear(); engine.Reset(true); }
    void Zone(uint id) { queue.Clear(); engine.Reset(false); Preview(false); }
    void Update(IFramework f)
    {
        long now = Environment.TickCount64;
        if (preview && (client.IsPvP || objects.LocalPlayer == null)) Preview(false);
        if (now >= next)
        {
            next = now + 250;
            List<Member> members = [];
            if (!client.IsPvP && objects.LocalPlayer is { } local && party.Length > 1)
            {
                var hud = AgentHUD.Instance();
                foreach (var p in party)
                {
                    int slot = members.Count + 1;
                    if (hud != null) for (int i = 0; i < Math.Min(8, (int)hud->PartyMemberCount); i++)
                            if (hud->PartyMembers[i].EntityId == p.EntityId) { slot = i + 1; break; }
                    if (p.EntityId is 0 or 0xE0000000) continue;
                    members.Add(new(p.ContentId != 0 ? (long)p.ContentId : -(long)p.EntityId, p.EntityId, (int)p.ClassJob.RowId,
                      (p.GameObject as Dalamud.Game.ClientState.Objects.Types.ICharacter)?.Level ?? p.Level, slot, p.Name.TextValue, p.EntityId == local.EntityId));
                }
            }
            if (!client.IsPvP && objects.LocalPlayer is { } me && !members.Any(m => m.Self))
                members.Add(new(player.ContentId != 0 ? (long)player.ContentId : -(long)me.EntityId, me.EntityId, (int)me.ClassJob.RowId, me.Level, 1, me.Name.TextValue, true));
            if (!members.SequenceEqual(roster)) { roster = members.ToArray(); engine.Sync(roster); }
        }
        while (queue.TryDequeue(out var e)) engine.Cast(e.Actor, e.Action, e.Seq, e.Time);
    }
    public void Dispose()
    {
        framework.Update -= Update; duty.DutyRecommenced -= Restart; client.TerritoryChanged -= Zone;
        pi.UiBuilder.Draw -= Draw; pi.UiBuilder.OpenConfigUi -= Open; commands.RemoveHandler("/raidrecast"); if (hasAlias) commands.RemoveHandler("/rr");
        hook?.Dispose(); digits.Dispose(); pi.SavePluginConfig(cfg);
    }
}
