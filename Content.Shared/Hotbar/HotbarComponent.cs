using Robust.Shared.GameStates;

namespace Content.Shared.Hotbar;

/// <summary>
/// Represent's an entity's hotbar.
/// The actual container slots are defined with <see cref="InventoryTemplatePrototype"/>.
/// This component just maps a numerical index to the container id.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class HotbarComponent : Component
{
    /// <summary>
    /// The mapping of index to container id.
    /// </summary>
    [DataField, AutoNetworkedField]
    public List<string> Slots = new();
}