using Content.Shared.Hotbar;
using Content.Shared.Input;
using Robust.Shared.Input.Binding;

namespace Content.Client.Hotbar;

public sealed partial class ClientHotbarSystem : HotbarSystem
{
    public override void Initialize()
    {
        base.Initialize();

        var builder = CommandBinds.Builder;
        for (var i = 0; i < ContentKeyFunctions.SelectHotbarKeys.Length; i++)
        {
            builder = builder.Bind(ContentKeyFunctions.SelectHotbarKeys[i], InputCmdHandler.FromDelegate(_ => SelectHotbar(i)));
        }
        builder.Register<ClientHotbarSystem>();
    }

    private void SelectHotbar(int index)
    {
        RaisePredictiveEvent(new SelectHotbarMessage(index));
    }
}