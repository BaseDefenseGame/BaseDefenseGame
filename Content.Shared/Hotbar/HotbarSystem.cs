using Robust.Shared.Containers;
using Robust.Shared.Utility;

namespace Content.Shared.Hotbar;

public sealed partial class HotbarSystem : EntitySystem
{
    [Dependency] private SharedContainerSystem _container = default!;

    private BaseContainer? GetContainer(EntityUid owner, int index)
    {
        if (CompOrNull<HotbarComponent>(owner) is not { } hotbarComp)
            return null;

        if (!hotbarComp.Slots.TryGetValue(index, out var containerId))
            return null;

        if (!_container.TryGetContainer(owner, containerId, out var container))
            return null;

        return container;
    }

    /// <summary>
    /// Get the item at a certain index in a hotbar.
    /// </summary>
    public EntityUid? GetItem(EntityUid owner, int index)
    {
        return GetContainer(owner, index)?.ContainedEntities?.FirstOrNull();
    }

    /// <summary>
    /// Dump an item out of a hotbar.
    /// </summary>
    public bool DumpItem(EntityUid owner, int index, EntityUid item)
    {
        if (GetContainer(owner, index) is not { } container)
            return false;

        return _container.Remove(item, container);
    }

    /// <summary>
    /// Check if a specific item can be inserted into the hotbar at a specific index.
    /// </summary>
    public bool CanInsert(EntityUid owner, int index, EntityUid item)
    {
        if (GetContainer(owner, index) is not { } container)
            return false;
        return _container.CanInsert(item, container);
    }

    public bool Insert(EntityUid owner, int index, EntityUid item)
    {
        if (GetContainer(owner, index) is not { } container)
            return false;

        return _container.Insert(item, container);
    }
}