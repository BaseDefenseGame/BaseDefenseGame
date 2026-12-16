using Content.Shared.Hands.EntitySystems;
using Robust.Shared.Containers;
using Robust.Shared.Serialization;
using Robust.Shared.Utility;

namespace Content.Shared.Hotbar;

public abstract partial class HotbarSystem : EntitySystem
{
    [Dependency] private SharedContainerSystem _container = default!;
    [Dependency] private SharedHandsSystem _hands = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeAllEvent<SwapHotbarMessage>(OnSwapHotbar);
    }

    private void OnSwapHotbar(SwapHotbarMessage msg, EntitySessionEventArgs args)
    {
        if (args.SenderSession.AttachedEntity is not { } user)
            return;
        if (!_container.TryGetContainer(user, msg.ContainerId, out var container))
            return;
        var maybeContained = container.ContainedEntities.FirstOrNull();
        var maybeHeld = _hands.GetActiveItem(user);

        if (maybeContained is { } contained)
            _container.Remove(contained, container);
        _hands.TryDrop(user);

        if (maybeHeld is { } held)
            _container.Insert(held, container);
        if (maybeContained is { } contained2)
            _hands.TryPickup(user, contained2);
    }
}

[Serializable, NetSerializable]
public sealed partial class SwapHotbarMessage(string containerId) : EntityEventArgs
{
    public string ContainerId = containerId;
}