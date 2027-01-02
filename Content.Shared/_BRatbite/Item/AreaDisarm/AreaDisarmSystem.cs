using Content.Shared.Hands.Components;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Interaction.Events;
using Content.Shared.Popups;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Network;
using Robust.Shared.Timing;

namespace Content.Shared._BRatbite.Item.AreaDisarm;

public sealed class AreaDisarmSystem : EntitySystem
{
    [Dependency] private readonly EntityLookupSystem _lookup = default!;
    [Dependency] private readonly SharedHandsSystem _hands = default!;
    [Dependency] private readonly SharedAudioSystem _audio = default!;
    [Dependency] private readonly SharedPopupSystem _popup = default!;
    [Dependency] private readonly SharedTransformSystem _xform = default!;
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly INetManager _net = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<AreaDisarmComponent, UseInHandEvent>(OnUseInHand);
    }

    private void OnUseInHand(EntityUid uid, AreaDisarmComponent comp, UseInHandEvent args)
    {
        if (args.Handled)
            return;

        args.Handled = true;

        if (!_timing.IsFirstTimePredicted)
            return;

        var coords = _xform.GetMapCoordinates(args.User);
        var targets = _lookup.GetEntitiesInRange<HandsComponent>(coords, comp.Range);

        foreach (var target in targets)
        {
            if (comp.IgnoreUser && target.Owner == args.User)
                continue;

            var nullableHands = new Entity<HandsComponent?>(target.Owner, target.Comp);

            foreach (var handId in _hands.EnumerateHands(nullableHands))
            {
                _hands.TryDrop(nullableHands, handId, checkActionBlocker: false);
            }
        }

        if (_net.IsServer)
        {
            if (comp.Sound != null)
                _audio.PlayPvs(comp.Sound, args.User);

            if (!string.IsNullOrEmpty(comp.PopupMessage))
                _popup.PopupEntity(comp.PopupMessage, args.User, PopupType.MediumCaution);

            if (comp.DeleteOnUse)
                QueueDel(uid);
        }
    }
}
