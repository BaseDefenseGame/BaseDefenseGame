using Content.Shared.Hotbar;
using Content.Shared.Input;
using Robust.Shared.Input.Binding;
using Robust.Shared.Player;

namespace Content.Client.Hotbar;

public sealed partial class ClientHotbarSystem : HotbarSystem
{
    public override void Initialize()
    {
        base.Initialize();

        CommandBinds.Builder
            .Bind(ContentKeyFunctions.SelectHotbar1, InputCmdHandler.FromDelegate(_ => SelectHotbar("hotbar1")))
            .Bind(ContentKeyFunctions.SelectHotbar2, InputCmdHandler.FromDelegate(_ => SelectHotbar("hotbar2")))
            .Bind(ContentKeyFunctions.SelectHotbar3, InputCmdHandler.FromDelegate(_ => SelectHotbar("hotbar3")))
            .Bind(ContentKeyFunctions.SelectHotbar4, InputCmdHandler.FromDelegate(_ => SelectHotbar("hotbar4")))
            .Bind(ContentKeyFunctions.SelectHotbar5, InputCmdHandler.FromDelegate(_ => SelectHotbar("hotbar5")))
            .Bind(ContentKeyFunctions.SelectHotbar6, InputCmdHandler.FromDelegate(_ => SelectHotbar("hotbar6")))
            .Register<ClientHotbarSystem>();
    }

    private void SelectHotbar(string handId)
    {
        RaisePredictiveEvent(new SelectHotbarMessage(handId));
    }
}