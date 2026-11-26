namespace OSK.Petra.Engagements.Models;

public enum FriendlyFireMode
{
    Disallowed = 0,   // same team and same owner are both blocked
    OwnerAllowed,     // hitting your own owner's entities is allowed
    TeamAllowed,      // hitting any ally is allowed
    Unrestricted
}
