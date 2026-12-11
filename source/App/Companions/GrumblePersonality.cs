using System;

internal enum Affection
{
    Pleased,
    SlowBlink,
    BellyRub,
    Swat,
    NeedsSpace
}

internal enum GrumbleRequest
{
    None,
    Pets,
    Play,
    Company
}

internal sealed class GrumblePersonality
{
    private readonly GrumbleMemory memory;
    private readonly bool dog;
    private readonly bool dragon;
    private DateTime nextRequest;
    private DateTime requestEnds;
    private DateTime lastPet = DateTime.MinValue;
    private DateTime needsSpaceUntil = DateTime.MinValue;
    private DateTime cursorNearbySince = DateTime.MinValue;
    private int petStreak;
    private int acceptedPets;
    private int nextInvitation;

    internal GrumblePersonality(DateTime now, GrumbleMemory memory, PetKind pet)
    {
        this.memory = memory;
        dog = pet == PetKind.Dog;
        dragon = pet == PetKind.Dragon;
        nextRequest = now.AddSeconds(dog ? 12 : 18);
        ReturningFriend = (dog || Familiar) && memory.LastVisit != DateTime.MinValue &&
            now - memory.LastVisit >= TimeSpan.FromMinutes(10);
    }

    internal GrumbleRequest Request { get; private set; }
    internal bool IsAsking { get { return Request != GrumbleRequest.None; } }
    internal bool Familiar { get { return memory.Familiarity >= 4; } }
    internal bool Trusting { get { return memory.Familiarity >= 8; } }
    internal bool ReturningFriend { get; private set; }

    internal bool WantsSpace(DateTime now) { return now < needsSpaceUntil; }

    internal bool ShouldAsk(DateTime now)
    {
        return !IsAsking && now >= nextRequest && !WantsSpace(now);
    }

    internal bool Ask(DateTime now, bool called)
    {
        if (WantsSpace(now)) return false;
        var invitations = dog || dragon
            ? new[] { GrumbleRequest.Play, GrumbleRequest.Pets, GrumbleRequest.Company }
            : Familiar
            ? new[] { GrumbleRequest.Pets, GrumbleRequest.Play, GrumbleRequest.Company }
            : new[] { GrumbleRequest.Pets, GrumbleRequest.Play };
        Request = called ? GrumbleRequest.Pets : invitations[nextInvitation++ % invitations.Length];
        cursorNearbySince = DateTime.MinValue;
        requestEnds = now.AddSeconds(Request == GrumbleRequest.Company ? 10 : 7);
        return true;
    }

    internal GrumbleRequest ExpireRequest(DateTime now)
    {
        if (!IsAsking || now < requestEnds) return GrumbleRequest.None;
        var expired = Request;
        Quiet(now);
        return expired;
    }

    internal bool KeepCompany(DateTime now, bool nearby, bool moving)
    {
        if (Request != GrumbleRequest.Company || now >= requestEnds) return false;
        if (!nearby || moving)
        {
            cursorNearbySince = DateTime.MinValue;
            return false;
        }
        if (cursorNearbySince == DateTime.MinValue) cursorNearbySince = now;
        if ((now - cursorNearbySince).TotalMilliseconds < 1600) return false;
        WarmUp();
        Quiet(now);
        return true;
    }

    internal void Quiet(DateTime now)
    {
        Request = GrumbleRequest.None;
        nextRequest = now.AddSeconds(dog ? 52 : Trusting ? 58 : 70);
    }

    internal void Play(DateTime now)
    {
        if (Request == GrumbleRequest.Play) WarmUp();
        Quiet(now);
    }

    private void WarmUp()
    {
        memory.Familiarity = Math.Min(12, memory.Familiarity + 1);
    }

    internal Affection Pet(DateTime now)
    {
        Quiet(now);
        petStreak = (now - lastPet).TotalMilliseconds < 1400 ? petStreak + 1 : 1;
        lastPet = now;
        if (dog)
        {
            if (petStreak <= 2) WarmUp();
            acceptedPets++;
            return petStreak >= 2 || acceptedPets % 3 == 0 ? Affection.BellyRub : Affection.Pleased;
        }
        if (WantsSpace(now)) return Affection.NeedsSpace;
        if (petStreak >= 3)
        {
            needsSpaceUntil = now.AddSeconds(5);
            memory.Familiarity = Math.Max(0, memory.Familiarity - 1);
            return Affection.Swat;
        }
        WarmUp();
        acceptedPets++;
        return acceptedPets % 3 == 0 ? Affection.SlowBlink : Affection.Pleased;
    }
}
