
namespace Content.Shared.Hediff.Visuals;

/// <summary>
/// System that manages the <see cref="HBBodyVisualizerComponent"/>.
/// </summary>
public abstract partial class BodyVisualizerSystem : EntitySystem
{
    /// <summary>
    /// Set shading for an entity, such as skin color.
    /// </summary>
    public void SetShading(EntityUid entity, string key, Color shade)
    {
        if (CompOrNull<HBBodyVisualizerComponent>(entity) is not { } comp)
            return;
        comp.Shadings[key] = shade;
        Dirty(entity, comp);
    }
}