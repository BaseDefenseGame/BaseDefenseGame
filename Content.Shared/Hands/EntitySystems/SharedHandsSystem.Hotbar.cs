using Content.Shared.Chasm;
using Content.Shared.Ghost;
using Content.Shared.Hands.Components;
using Content.Shared.Hotbar;
using Content.Shared.Input;
using Robust.Shared.Input.Binding;
using Robust.Shared.Player;

namespace Content.Shared.Hands.EntitySystems;

public abstract partial class SharedHandsSystem
{
    [Dependency] protected HotbarSystem Hotbar = default!;

    private void InitializeHotbar()
    {
        CommandBinds.Builder
            .Bind(ContentKeyFunctions.InventoryHotbar1, InputCmdHandler.FromDelegate(x => SetHotbarIndex(x, 0)))
            .Bind(ContentKeyFunctions.InventoryHotbar2, InputCmdHandler.FromDelegate(x => SetHotbarIndex(x, 1)))
            .Bind(ContentKeyFunctions.InventoryHotbar3, InputCmdHandler.FromDelegate(x => SetHotbarIndex(x, 2)))
            .Bind(ContentKeyFunctions.InventoryHotbar4, InputCmdHandler.FromDelegate(x => SetHotbarIndex(x, 3)))
            .Bind(ContentKeyFunctions.InventoryHotbar5, InputCmdHandler.FromDelegate(x => SetHotbarIndex(x, 4)))
            .Bind(ContentKeyFunctions.InventoryHotbar6, InputCmdHandler.FromDelegate(x => SetHotbarIndex(x, 5)))
            .Register<SharedHandsSystem>();
    }

    /// <summary>
    /// Set the current hotbar index of the specified hand.
    /// </summary>
    public void SetHotbarIndex(Entity<HandsComponent> ent, string handId, int index)
    {
        if (CompOrNull<HotbarComponent>(ent) is not { } hotbarComp)
            return;
        if (index >= hotbarComp.Slots.Count)
            return;

        if (ent.Comp.HotbarIndices.TryGetValue(handId, out var oldIndex) && oldIndex == index)
        {
            ent.Comp.HotbarIndices.Remove(handId);
            Hotbar.IndexSelected(ent, null);
        }
        else
        {
            ent.Comp.HotbarIndices[handId] = index;
            Hotbar.IndexSelected(ent, index);
        }

        Hotbar.IndexSelected(ent, index);
        Dirty(ent);
    }

    /// <summary>
    /// Set the current hotbar index of the active hand.
    /// </summary>
    public void SetHotbarIndex(Entity<HandsComponent> ent, int index)
    {
        if (GetActiveHand(ent.AsNullable()) is { } handId)
            SetHotbarIndex(ent, handId, index);
    }

    /// <summary>
    /// Set the current hotbar index of the player's active hand.
    /// </summary>
    public void SetHotbarIndex(ICommonSession? player, int index)
    {
        if (player?.AttachedEntity is { } entity && CompOrNull<HandsComponent>(entity) is { } handsComp)
            SetHotbarIndex((entity, handsComp), index);
    }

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
            Hotbar.IndexSelected(ent, i);
            Dirty(ent);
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