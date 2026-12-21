using Robust.Shared.GameStates;

namespace Content.Shared.Hands.Components;

/// <summary>
/// If this item has extra hands, like from <see cref="ExtraHandsEquipmentComponent"/>, then it fill them with items from containers on this entity.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class ExtraHandsWithItemsComponent : Component
{
    /// <summary>
    /// A lookup from the extra hand's original name to the container id on the entity.
    /// The hand's actual name is the NetEntity of the equipment with prepended to the hand's original name.
    /// </summary>
    [DataField, AutoNetworkedField]
    public Dictionary<string, string> Lookup = new();
}