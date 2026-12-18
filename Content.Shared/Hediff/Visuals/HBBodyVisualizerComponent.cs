using Robust.Shared.GameStates;
using Robust.Shared.Serialization;
using Robust.Shared.Utility;

namespace Content.Shared.Hediff.Visuals;

/// <summary>
/// A visualizer for entities with complex bodies like humans.
/// Defines a list of body parts.
/// When the apperance is computed it raises an event for each body part.
/// If nothing is set it fallsback to the defaults.
/// If the defaults aren't set then the layer is invisible.
/// Event handlers can also choose to make a layer invisible (hediff where you lose a leg).
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class HBBodyVisualizerComponent : Component
{
    /// <summary>
    /// The titular list of body parts.
    /// </summary>
    [DataField, AutoNetworkedField]
    public List<Bodypart> Bodyparts = new();

    /// <summary>
    /// The a dictionary of shading names and their shades.
    /// For example, 'skin_color' is a shade.
    /// </summary>
    [DataField, AutoNetworkedField]
    public Dictionary<string, Color> Shadings = new();
}

/// <summary>
/// A body part in the body plan.
/// </summary>
[DataDefinition, Serializable, NetSerializable]
public sealed partial class Bodypart
{
    /// <summary>
    /// The name of the body part.
    /// This should be lowercase.
    /// This should match the name of the entity's sprite layer.
    /// </summary>
    [DataField(required: true)]
    public string Name;

    /// <summary>
    /// If the body part is visible by default.
    /// If no event handler sets the body part to look like something, and this is false, then the body part will be invisible.
    /// </summary>
    [DataField]
    public bool VisibleByDefault = true;

    /// <summary>
    /// The default layer state for this body part.
    /// If the event finds no state then this is picked.
    /// If this is empty as well then the layer is made invisible.
    /// </summary>
    [DataField(required: true)]
    public string? DefaultState;

    /// <summary>
    /// A resource path to the sprite for this body part.
    /// If the event finds no sprite then this is picked.
    /// If this is empty as well then the layer is made invisible.
    /// </summary>
    [DataField(required: true)]
    public ResPath? DefaultSprite;

    /// <summary>
    /// The default shading if one isn't set.
    /// </summary>
    [DataField]
    public string? DefaultShadingKey;
}