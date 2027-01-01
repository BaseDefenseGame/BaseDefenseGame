using Robust.Shared.Audio;
using Robust.Shared.GameStates;

namespace Content.Shared.NewGun.Hitscan;

/// <summary>
/// Overrides the sound projectiles make when impacting this entity.
/// Used on mobs to make a meaty sound impact sound.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class NGProjectileImpactSoundComponent : Component
{
    [DataField(required: true), AutoNetworkedField]
    public SoundSpecifier ImpactSound = default!;
}