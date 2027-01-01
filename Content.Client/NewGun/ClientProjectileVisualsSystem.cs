using Content.Shared.NewGun.Hitscan;
using Content.Shared.NewGun;
using Robust.Client.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;
using Robust.Shared.Analyzers;

namespace Content.Client.NewGun;

/// <summary>
/// Spawns projectile visuals and updates them every frame.
/// </summary>
public sealed partial class ClientProjectileVisualsSystem : ProjectileVisualsSystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private TransformSystem _transform = default!;

    public void SpawnProjectileVisual(EntProtoId<NGProjectileVisualsComponent> proto, MapCoordinates from, MapCoordinates to)
    {
        if (!_timing.IsFirstTimePredicted)
            return;

        var visuals = Spawn(proto, from);
        if (!TryComp<NGProjectileVisualsComponent>(visuals, out var visualsComp))
        {
            Log.Warning("Spawned projectile visual does not have NGProjectileVisualsComponent.");
            return;
        }

        _transform.SetWorldRotationNoLerp(visuals, (to.Position - from.Position).ToWorldAngle());
        visualsComp.Direction = (to.Position - from.Position).Normalized();
        visualsComp.DistanceRemaining = (to.Position - from.Position).Length();
    }

    public override void FrameUpdate(float frameTime)
    {
        base.Update(frameTime);
        var query = EntityQueryEnumerator<NGProjectileVisualsComponent>();
        while (query.MoveNext(out var uid, out var visualsComp))
        {
            var distance = visualsComp.Speed * frameTime;
            if (distance > visualsComp.DistanceRemaining)
                distance = visualsComp.DistanceRemaining;
            _transform.SetWorldPosition(uid, _transform.GetWorldPosition(uid) + visualsComp.Direction * distance);
            visualsComp.DistanceRemaining -= distance;

            if (visualsComp.DistanceRemaining <= 0)
            {
                if (visualsComp.EffectProto is { } effect)
                    SpawnAtPosition(effect, Transform(uid).Coordinates);
                QueueDel(uid);
            }
        }
    }

    [SubscribeLocalEvent]
    private void OnHitscan(Entity<NGHitscanProjectileVisualsComponent> entity, ref HitscanEvent args)
    {
        SpawnProjectileVisual(entity.Comp.Proto, args.From, args.To);
    }

    [SubscribeNetworkEvent]
    private void OnSummonProjectileVisuals(SummonProjectileVisualsMessage msg, EntitySessionEventArgs args)
    {
        var destination = msg.To;
        if (GetEntity(msg.Victim) is { } victim)
            destination = _transform.ToMapCoordinates(Transform(victim).Coordinates);
        SpawnProjectileVisual(msg.Proto, msg.From, destination);
    }
}