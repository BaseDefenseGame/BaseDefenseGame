using Content.Shared.Hands.EntitySystems;
using Robust.Shared.Containers;
using Robust.Shared.Serialization;
using Robust.Shared.Utility;

namespace Content.Shared.Hotbar;

public abstract partial class HotbarSystem : EntitySystem
{
    [Dependency] private SharedHandsSystem _hands = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeAllEvent<SelectHotbarMessage>(OnSelectHotbar);
    }

    private void OnSelectHotbar(SelectHotbarMessage msg, EntitySessionEventArgs args)
    {
        if (args.SenderSession.AttachedEntity is not { } user)
            return;
        _hands.SetActiveHand(user, msg.HandId);
    }
}

[Serializable, NetSerializable]
public sealed partial class SelectHotbarMessage(string handId) : EntityEventArgs
{
    public string HandId = HandId;
}