using System.Numerics;
using Robust.Shared.Audio;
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
    /// The hypothetical victim of the projectile. They will play the hitsound.
    /// </summary>
    [DataField]
    public EntityUid? Victim;

    /// <summary>
    /// An effect to be spawned when the visual despawns upon simulating hitting a victim.
    /// </summary>
    [DataField]
    public EntProtoId? ImpactEffectProto;

    /// <summary>
    /// The sound when the visual despawns upon simulating hitting a victim.
    /// It can be overridden by the target entity with <see cref="NGProjectileImpactSoundComponent"/>.
    /// </summary>
    [DataField]
    public SoundSpecifier? DefaultImpactSound;
}