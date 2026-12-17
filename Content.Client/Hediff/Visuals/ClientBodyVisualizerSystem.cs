using Robust.Client.GameObjects;
using Robust.Shared.Utility;
using Content.Shared.Hediff.Visuals;

namespace Content.Client.Hediff.Visuals;

public sealed partial class ClientBodyVisualizerSystem : BodyVisualizerSystem
{
    [Dependency] private SpriteSystem _sprite = default!;

    [SubscribeLocalEvent]
    private void OnAppearanceChanged(Entity<HBBodyVisualizerComponent> ent, ref AppearanceChangeEvent args)
    {
        foreach (var bodypart in ent.Comp.Bodyparts)
        {
            var ev = new GetBodypartVisualsEvent(bodypart.Name);
            RaiseLocalEvent(ent, ref ev);

            if (!_sprite.LayerMapTryGet(ent.Owner, bodypart.Name, out var index, true))
            {
                Log.Warning($"Entity {ent.Owner} with HBBodyVisualizerComponent is missing sprite layer {bodypart.Name}.");
                return;
            }

            ResPath? maybeSprite = null;
            string? maybeState = null;
            string? maybeShadingKey = null;
            var visible = true;

            if (ev.Mode == BodypartVisualsMode.Default)
            {
                maybeSprite = bodypart.DefaultSprite;
                maybeState = bodypart.DefaultState;
                visible = bodypart.VisibleByDefault;
                maybeShadingKey = bodypart.DefaultShadingKey;
            }
            else if (ev.Mode == BodypartVisualsMode.Set)
            {
                maybeSprite = ev.Sprite;
                maybeState = ev.State;
                maybeShadingKey = ev.ShadingKey;
            }
            else if (ev.Mode == BodypartVisualsMode.Hidden)
            {
                visible = false;
            }

            if (visible)
            {
                var shade = Color.White;

                if (maybeSprite is not { } sprite || maybeState is not { } state)
                {
                    Log.Warning($"Entity {ent.Owner} with HBBodyVisualizerComponent had GetBodyPartVisualsEvent with invalid configuration.");
                    return;
                }

                if (maybeShadingKey is { } shadingKey)
                {
                    if (!ent.Comp.Shadings.TryGetValue(shadingKey, out var shading))
                    {
                        Log.Warning($"Entity {ent.Owner} with HBBodyVisualizerComponent had invalid shading key {shadingKey}.");
                        return;
                    }
                    shade = shading;
                }

                _sprite.LayerSetRsi(ent.Owner, bodypart.Name, sprite);
                _sprite.LayerSetRsiState(ent.Owner, bodypart.Name, state);
                _sprite.LayerSetColor(ent.Owner, bodypart.Name, shade);
            }
            else
            {
                _sprite.LayerSetVisible(ent.Owner, index, false);
            }
        }
    }
}

[ByRefEvent]
public record struct GetBodypartVisualsEvent(string Name, BodypartVisualsMode Mode = BodypartVisualsMode.Default, string? State = null, ResPath? Sprite = null, string? ShadingKey = null)
{
    public void Set(ResPath sprite, string state, string? shadingKey = null)
    {
        Mode = BodypartVisualsMode.Set;
        Sprite = sprite;
        State = state;
        ShadingKey = shadingKey;
    }

    public void Hide()
    {
        Mode = BodypartVisualsMode.Hidden;
    }
}

public enum BodypartVisualsMode
{
    Default,
    Hidden,
    Set
}