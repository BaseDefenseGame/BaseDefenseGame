using Content.Shared.NewGun;
using Content.Shared.NewGun.Hitscan;
using Robust.Shared.Player;

namespace Content.Server.NewGun;

public sealed partial class ServerProjectileVisualsSystem : ProjectileVisualsSystem
{
    [SubscribeLocalEvent]
    private void OnHitscan(Entity<NGHitscanProjectileVisualsComponent> ent, ref HitscanEvent args)
    {
        RaiseNetworkEvent(new SummonProjectileVisualsMessage(args.From, args.To, GetNetEntity(args.Victim), ent.Comp.Proto), Filter.PvsExcept(args.User));
    }
}