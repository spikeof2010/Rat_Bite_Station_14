using Robust.Shared.Audio;

namespace Content.Shared._BRatbite.Item.AreaDisarm;

[RegisterComponent]
public sealed partial class AreaDisarmComponent : Component
{
    [DataField]
    public float Range = 3f;
    [DataField]
    public bool IgnoreUser = true;
    [DataField]
    public bool DeleteOnUse = true;
    [DataField]
    public SoundSpecifier? Sound;
    [DataField]
    public string? PopupMessage;
}
