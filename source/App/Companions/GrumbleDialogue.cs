using System;
using System.Collections.Generic;

internal enum DialogueMoment
{
    WantPets, WantPlay, WantCompany, Called, CalledWhileSleeping, NeedsSpace, Swat,
    AcceptPet, EnjoyPet, SlowBlink, IgnoredPets, IgnoredPlay, IgnoredCompany,
    StartPlay, LandPlay, Nap, Wake, Company, Return, Crossing,
    MoodSleep, MoodNew, MoodFriendly, MoodTrusted, InFlight
}

internal sealed class GrumbleDialogue
{
    private static readonly Dictionary<DialogueMoment, string[]> Lines = new Dictionary<DialogueMoment, string[]>
    {
        { DialogueMoment.WantPets, new[] { "A chin scratch. Please.", "You have a hand. I have a chin.", "Pet me, human.", "I have an opening for pets." } },
        { DialogueMoment.WantPlay, new[] { "I've got a pounce to show you. Click me.", "Press Play. I need a witness.", "Click me. The floor and I have a score to settle." } },
        { DialogueMoment.WantCompany, new[] { "Park your cursor here for a minute.", "Stay nearby. We can do nothing together.", "Keep me company? Leave the cursor here." } },
        { DialogueMoment.Called, new[] { "You called? Chin scratches?", "I was in a meeting with the floor.", "Yes? This had better involve my chin.", "Oh. It's you. Hello." } },
        { DialogueMoment.CalledWhileSleeping, new[] { "Five more minutes.", "Take it up with me after my nap.", "I'm asleep. This is a recording." } },
        { DialogueMoment.NeedsSpace, new[] { "Personal space, please.", "Let the fur settle.", "Requests are closed for a moment." } },
        { DialogueMoment.Swat, new[] { "That's enough, human.", "One scratch too many.", "The appointment is over." } },
        { DialogueMoment.AcceptPet, new[] { "Acceptable.", "Your technique shows promise.", "I suppose you may do that again." } },
        { DialogueMoment.EnjoyPet, new[] { "Right there. Purrr.", "Oh. You remembered the spot.", "Keep that up and I might purr." } },
        { DialogueMoment.SlowBlink, new[] { "You may stay.", "That's a slow blink. It means I like you.", "You're good company, actually." } },
        { DialogueMoment.IgnoredPets, new[] { "Fine. I'll be over here.", "I'll reschedule myself.", "Consider the chin withdrawn." } },
        { DialogueMoment.IgnoredPlay, new[] { "The floor has won this round.", "I shall save my finest pounce.", "Very well. You missed a good one." } },
        { DialogueMoment.IgnoredCompany, new[] { "I'll keep my own company for now.", "Going back to my very important loaf.", "Catch you later, human." } },
        { DialogueMoment.StartPlay, new[] { "Watch the paws.", "Stand back. I'm doing science.", "This floor looks suspicious." } },
        { DialogueMoment.LandPlay, new[] { "I meant to land exactly there.", "That was art.", "The floor never stood a chance.", "You saw that, right?" } },
        { DialogueMoment.Nap, new[] { "Hold my calls.", "It's time for my other job.", "Wake me if the sunbeam moves." } },
        { DialogueMoment.Wake, new[] { "I was resting my eyes.", "A stretch first. Then business.", "How long was I gone?" } },
        { DialogueMoment.Company, new[] { "This is nice. Just stay.", "Ah. Professional loitering.", "We make a good loaf team." } },
        { DialogueMoment.Return, new[] { "Oh, good. My human is back.", "I saved you a spot by the floor.", "You're back. I had a whole stretch planned." } },
        { DialogueMoment.Crossing, new[] { "I own this screen too.", "That counts as travel.", "Excellent. A different floor." } },
        { DialogueMoment.MoodSleep, new[] { "Dreaming about the sunbeam.", "Currently off duty.", "Ask the tail. I'm asleep." } },
        { DialogueMoment.MoodNew, new[] { "Still deciding what to make of you.", "I'm getting used to you.", "I take my time with new humans." } },
        { DialogueMoment.MoodFriendly, new[] { "You're getting the hang of being my human.", "I like having you around.", "I think I'll keep you." } },
        { DialogueMoment.MoodTrusted, new[] { "You're my favorite human. That stays here.", "I trust you with the good chin spot.", "I'm very fond of you. There, I said it." } },
    };

    private readonly Random random;
    private readonly Dictionary<DialogueMoment, string[]> characterLines;
    private readonly Dictionary<DialogueMoment, int> previous = new Dictionary<DialogueMoment, int>();

    private static readonly Dictionary<DialogueMoment, string[]> DogLines = new Dictionary<DialogueMoment, string[]>
    {
        { DialogueMoment.WantPets, new[] { "Could I have an ear scratch?", "My tail says it's cuddle time.", "One little head pat? Please?" } },
        { DialogueMoment.WantPlay, new[] { "Play with me! I practiced my best hop.", "Ready? Click me and I'll show you!", "My paws are ready when you are." } },
        { DialogueMoment.WantCompany, new[] { "Can I sit with you? Leave your cursor here.", "Keep your cursor nearby? I like being with you.", "We can just sit. Park your cursor with me." } },
        { DialogueMoment.Called, new[] { "You called me! Hi!", "I'm here! What are we doing?", "That's my favorite sound. My name!" } },
        { DialogueMoment.CalledWhileSleeping, new[] { "Mmm... still your dog.", "I heard you. Just one more snooze.", "I was dreaming we went for a walk." } },
        { DialogueMoment.AcceptPet, new[] { "I like you already!", "That's my favorite spot!", "Oh wow. More of that, please." } },
        { DialogueMoment.EnjoyPet, new[] { "You found the good spot again!", "Can you see how fast my tail is going?", "Best part of my day. Easily." } },
        { DialogueMoment.SlowBlink, new[] { "Belly rubs? I can get in position.", "Look, I rolled over just for you.", "My belly trusts you completely." } },
        { DialogueMoment.IgnoredPets, new[] { "That's okay. I'll be right here.", "We can cuddle later!", "I'll save that wag for you." } },
        { DialogueMoment.IgnoredPlay, new[] { "Whenever you're ready, I'll be here.", "I'll practice another hop for later.", "I'll keep the floor warm until you're free." } },
        { DialogueMoment.IgnoredCompany, new[] { "I'll lie down nearby anyway.", "I'll keep you company from here.", "No rush. I'm happy to wait." } },
        { DialogueMoment.StartPlay, new[] { "Ready? I learned this one for you!", "Watch my little paws!", "Okay, here I go!" } },
        { DialogueMoment.LandPlay, new[] { "Did you see me? I did it!", "That was fun. Can we do it again?", "Was that a good jump? My tail says yes!" } },
        { DialogueMoment.Nap, new[] { "I'll be right here when I wake up.", "Time to dream about walks.", "A little nap, then more playing!" } },
        { DialogueMoment.Wake, new[] { "You're still here! Good morning!", "Big stretch! What's next?", "Hi again. I missed your face." } },
        { DialogueMoment.Company, new[] { "I like doing nothing with you.", "Just being here with you is nice.", "This is my favorite kind of quiet." } },
        { DialogueMoment.Return, new[] { "YOU'RE BACK! I missed you!", "My human! My whole tail missed you!", "Hi again! I was hoping you'd come back." } },
        { DialogueMoment.Crossing, new[] { "I found another place to play!", "I made it! Did you see?", "A new floor to sniff!" } },
        { DialogueMoment.MoodSleep, new[] { "Sleepy paws. Happy heart.", "Snoozing near my person.", "Dreaming of a very big stick." } },
        { DialogueMoment.MoodNew, new[] { "Happy to meet you!", "Are we friends yet? I think yes.", "A little shy. A lot excited." } },
        { DialogueMoment.MoodFriendly, new[] { "Things are better when you're here.", "I'm having a very good dog day.", "Being your friend is my favorite job." } },
        { DialogueMoment.MoodTrusted, new[] { "You're my person. I'm your dog.", "Right next to you is my favorite place.", "Ten out of ten. Would wag again." } },
    };

    private static readonly Dictionary<DialogueMoment, string[]> DragonLines = new Dictionary<DialogueMoment, string[]>
    {
        { DialogueMoment.WantPets, new[] { "Polish my scales? You may use one finger.", "A scratch behind the horns. If you dare.", "The royal head requires a pat." } },
        { DialogueMoment.WantPlay, new[] { "Click me. I'll show you a proper takeoff.", "My wings are getting impatient.", "Care to witness an aerial inspection?" } },
        { DialogueMoment.WantCompany, new[] { "Leave your cursor here. Help me guard the floor.", "Stay a moment. Our watch has just begun.", "Park your cursor nearby. We can guard the hoard together." } },
        { DialogueMoment.Called, new[] { "Who summons Ember? Oh. Hi.", "Present. Please admire the wings.", "You rang? I was counting my treasures." } },
        { DialogueMoment.CalledWhileSleeping, new[] { "Dragons recharge between legends.", "I'm guarding the hoard with my eyes shut.", "Wake me if something shiny happens." } },
        { DialogueMoment.NeedsSpace, new[] { "Careful. I'm a little smoky right now.", "Mind the horns. And my patience.", "My scales need a moment to cool." } },
        { DialogueMoment.Swat, new[] { "Pfft! That was your warning puff.", "Too many pats. Stand clear of the smoke.", "The royal scratch appointment is over." } },
        { DialogueMoment.AcceptPet, new[] { "A very respectable scale scratch.", "Your tribute has been accepted.", "Fine. That felt nice." } },
        { DialogueMoment.EnjoyPet, new[] { "Right behind the horn. Yes, there.", "I do have a soft spot for you.", "That sound was thunder. Probably." } },
        { DialogueMoment.SlowBlink, new[] { "You're allowed near the hoard.", "I suppose I trust you with my shiny things.", "You can stay. It's warmer with you here." } },
        { DialogueMoment.IgnoredPets, new[] { "I'll polish my own scales, then.", "The royal head has withdrawn its offer.", "Pfft. I'll just sit majestically." } },
        { DialogueMoment.IgnoredPlay, new[] { "I'll save my best loop for later.", "Fine. Ground patrol it is.", "The wings can wait. Barely." } },
        { DialogueMoment.IgnoredCompany, new[] { "The hoard and I will keep watch.", "I'll hold this spot for you.", "Very well. A solo watch." } },
        { DialogueMoment.StartPlay, new[] { "Make way. Wings coming through!", "Time for an aerial inspection.", "Stand back. I practiced this." } },
        { DialogueMoment.LandPlay, new[] { "Four paws. Perfect landing.", "Majestic. Did you see?", "The floor has welcomed me back." } },
        { DialogueMoment.Nap, new[] { "Wake me if the hoard needs guarding.", "Wings folded. Treasure secure.", "A dragon-sized nap. A very tiny one." } },
        { DialogueMoment.Wake, new[] { "Big stretch. Where were we?", "Up again. Are my treasures still here?", "One wing, then the other. Ready." } },
        { DialogueMoment.Company, new[] { "Good. We can keep watch together.", "My favorite guard has arrived.", "The hoard feels safer with you nearby." } },
        { DialogueMoment.Return, new[] { "My favorite human returns.", "Welcome back. I saved you the warm spot.", "The hoard missed you. So did I." } },
        { DialogueMoment.Crossing, new[] { "Another screen for the kingdom.", "New territory. Excellent.", "This floor is also under my protection." } },
        { DialogueMoment.MoodSleep, new[] { "Asleep atop an imaginary hoard.", "Warm wings. No appointments.", "Dreaming of something shiny." } },
        { DialogueMoment.MoodNew, new[] { "Small dragon. Large opinions.", "I'm sizing up my new kingdom.", "I am very fearsome. Please write that down." } },
        { DialogueMoment.MoodFriendly, new[] { "You're growing on me, human.", "The kingdom is nicer with you in it.", "I'd share a shiny pebble with you." } },
        { DialogueMoment.MoodTrusted, new[] { "You're part of my hoard. The best part.", "You're my favorite person to fly back to.", "I trust you with my warm spot." } },
        { DialogueMoment.InFlight, new[] { "Hold that thought. I'm airborne!", "One moment. Wings full.", "Ask me when I land!" } },
    };

    internal GrumbleDialogue(Random random, PetKind pet)
    {
        this.random = random;
        characterLines = pet == PetKind.Dragon ? DragonLines : pet == PetKind.Dog ? DogLines : Lines;
    }

    internal string Pick(DialogueMoment moment)
    {
        var choices = characterLines[moment];
        int last;
        int index;
        if (previous.TryGetValue(moment, out last))
        {
            index = random.Next(choices.Length - 1);
            if (index >= last) index++;
        }
        else index = random.Next(choices.Length);
        previous[moment] = index;
        return choices[index];
    }
}
