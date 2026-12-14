using Content.Shared.Hands.Components;
using Content.Shared.Hotbar;

namespace Content.Shared.Hands.EntitySystems;

public abstract partial class SharedHandsSystem
{
    /// <summary>
    /// Get the current hotbar index of the specified hand, or null if it doesn't have one.
    /// </summary>
    public int? GetHotbarIndex(Entity<HandsComponent> ent, string handId)
    {
        if (!ent.Comp.HotbarIndices.TryGetValue(handId, out var index))
            return null;
        return index;
    }

    /// <summary>
    /// Get the current hotbar index of the specified hand.
    /// If it is null, then find the left most hotbar index that is not currently being used by a hand and is empty.
    /// Otherwise if this can't be found either, return null.
    /// </summary>
    public int? GetHotbarIndexOrNext(Entity<HandsComponent> ent, string handId)
    {
        if (GetHotbarIndex(ent, handId) is { } index)
            return index;

        if (CompOrNull<HotbarComponent>(ent) is not { } hotbarComp)
            return null;

        for (var i = 0; i < hotbarComp.Slots.Count; i++)
        {
            if (ent.Comp.HotbarIndices.ContainsValue(i))
                continue;
            if (Hotbar.GetItem(ent, i) is not null)
                continue;
            ent.Comp.HotbarIndices[handId] = i;
            return i;
        }

        return null;
    }

    public string? GetHandIdFromHotbar(Entity<HandsComponent> ent, string containerId)
    {
        if (Hotbar.GetIndexOfContainer(ent, containerId) is not { } index)
            return null;

        foreach (var pair in ent.Comp.HotbarIndices)
        {
            if (pair.Value == index)
                return pair.Key;
        }

        return null;
    }
}