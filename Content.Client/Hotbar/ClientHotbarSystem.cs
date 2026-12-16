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
            .Bind(ContentKeyFunctions.SwapHotbar1, InputCmdHandler.FromDelegate(_ => SwapHotbar("hotbar1")))
            .Bind(ContentKeyFunctions.SwapHotbar2, InputCmdHandler.FromDelegate(_ => SwapHotbar("hotbar2")))
            .Bind(ContentKeyFunctions.SwapHotbar3, InputCmdHandler.FromDelegate(_ => SwapHotbar("hotbar3")))
            .Bind(ContentKeyFunctions.SwapHotbar4, InputCmdHandler.FromDelegate(_ => SwapHotbar("hotbar4")))
            .Bind(ContentKeyFunctions.SwapHotbar5, InputCmdHandler.FromDelegate(_ => SwapHotbar("hotbar5")))
            .Bind(ContentKeyFunctions.SwapHotbar6, InputCmdHandler.FromDelegate(_ => SwapHotbar("hotbar6")))
            .Register<ClientHotbarSystem>();
    }

    private void SwapHotbar(string containerId)
    {
        RaisePredictiveEvent(new SwapHotbarMessage(containerId));
    }
}