using System.Numerics;
using Robust.Shared.Prototypes;

namespace Content.Shared.NewGun.Hitscan;

/// <summary>
/// This component is for an entity which is used to visually show the result of a hitscan.
/// For example, it could be a bullet.
/// It has to be in shared but it is only spawned on the client and it is moved every frame.
/// </summary>
[RegisterComponent]
public sealed partial class NGProjectileVisualsComponent : Component
{
    /// <summary>
    /// How fast the projectile visual moves (distance per second).
    /// </summary>
    [DataField(required: true)]
    public float Speed;

    /// <summary>
    /// A normalized vector representing the direction it is moving in.
    /// </summary>
    [DataField]
    public Vector2 Direction;

    /// <summary>
    /// The distance left before this projectile despawns.
    /// </summary>
    [DataField]
    public float DistanceRemaining;

    /// <summary>
    /// An effect to be spawned when the visual impact despawns.
    /// </summary>

    [DataField(required: true)]
    public EntProtoId? EffectProto;
}