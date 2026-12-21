using System.Numerics;
using Content.Shared.NewGun.Hitscan;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared.NewGun;

public abstract partial class ProjectileVisualsSystem : EntitySystem;

[Serializable, NetSerializable]
public sealed partial class SummonProjectileVisualsMessage(MapCoordinates from, MapCoordinates to, NetEntity? victim, EntProtoId<NGProjectileVisualsComponent> proto) : EntityEventArgs
{
    public MapCoordinates From = from;
    public MapCoordinates To = to;
    public NetEntity? Victim = victim;
    public EntProtoId<NGProjectileVisualsComponent> Proto = proto;
}