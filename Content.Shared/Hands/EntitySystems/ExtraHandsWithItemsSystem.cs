using Content.Shared.Hands.Components;
using Robust.Shared.Containers;
using Robust.Shared.Utility;

namespace Content.Shared.Hands.EntitySystems;

public sealed partial class ExtraHandsWithItemsSystem : EntitySystem
{
    [Dependency] private SharedHandsSystem _hands = default!;
    [Dependency] private SharedContainerSystem _container = default!;


    [SubscribeLocalEvent]
    private void OnExtraHandAdded(Entity<ExtraHandsWithItemsComponent> ent, ref ExtraHandAddedEvent args)
    {
        if (!ent.Comp.Lookup.TryGetValue(args.OriginalHandId, out var containerId))
            return;

        var container = _container.GetContainer(ent, containerId);
        var item = container.ContainedEntities.FirstOrNull();
        if (item is { } item2)
            _hands.TryForcePickup(args.HandOwner, item2, args.HandId, checkActionBlocker: false, animate: false);
    }

    [SubscribeLocalEvent]
    private void OnExtraHandRemoved(Entity<ExtraHandsWithItemsComponent> ent, ref ExtraHandRemovedEvent args)
    {
        if (!ent.Comp.Lookup.TryGetValue(args.OriginalHandId, out var containerId))
            return;

        var container = _container.GetContainer(ent, containerId);
        var item = _hands.GetHeldItem(args.HandOwner, args.HandId);
        if (item is { } item2)
            _container.Insert(item2, container);
    }
}