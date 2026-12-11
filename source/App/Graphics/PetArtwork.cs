using System;
using System.Drawing;
using System.Drawing.Drawing2D;

internal enum PetKind { Cat, Dog, Dragon, Assistant }

internal static class PetArtwork
{
    private static readonly Rectangle[] CatFrames = {
        new Rectangle(13, 66, 293, 228), new Rectangle(327, 68, 291, 226),
        new Rectangle(632, 72, 291, 225), new Rectangle(942, 76, 300, 218),
        new Rectangle(7, 375, 306, 201), new Rectangle(344, 321, 271, 261),
        new Rectangle(341, 707, 265, 193), new Rectangle(322, 948, 297, 277),
        new Rectangle(631, 968, 297, 258), new Rectangle(28, 698, 272, 203),
        new Rectangle(637, 638, 299, 265), new Rectangle(957, 646, 271, 253),
        new Rectangle(16, 968, 260, 261), new Rectangle(950, 389, 295, 218),
        new Rectangle(650, 332, 273, 237)
    };
    private static readonly Rectangle[] DogFrames = {
        new Rectangle(18, 63, 320, 252), new Rectangle(383, 63, 320, 252),
        new Rectangle(767, 68, 285, 245), new Rectangle(1131, 68, 284, 246),
        new Rectangle(27, 425, 310, 233), new Rectangle(403, 387, 292, 287),
        new Rectangle(759, 508, 297, 171), new Rectangle(1122, 399, 276, 279),
        new Rectangle(1088, 833, 349, 204), new Rectangle(380, 866, 321, 165),
        new Rectangle(745, 784, 312, 251), new Rectangle(759, 508, 297, 171),
        new Rectangle(380, 866, 321, 165), new Rectangle(27, 794, 305, 244),
        new Rectangle(1122, 399, 276, 279), new Rectangle(1122, 399, 276, 279),
        new Rectangle(1122, 399, 276, 279), new Rectangle(380, 866, 321, 165),
        new Rectangle(1088, 833, 349, 204)
    };
    private static readonly Rectangle DragonIdle = new Rectangle(35, 43, 272, 270);
    private static readonly Rectangle DragonStep = new Rectangle(397, 47, 284, 263);
    private static readonly Rectangle DragonStride = new Rectangle(762, 50, 290, 261);
    private static readonly Rectangle DragonHappy = new Rectangle(1152, 36, 223, 277);
    private static readonly Rectangle DragonSleep = new Rectangle(46, 489, 270, 181);
    private static readonly Rectangle DragonPuff = new Rectangle(394, 408, 302, 262);
    private static readonly Rectangle DragonCrouch = new Rectangle(757, 456, 300, 214);
    private static readonly Rectangle DragonUp = new Rectangle(1117, 414, 304, 223);
    private static readonly Rectangle DragonDown = new Rectangle(25, 808, 303, 224);
    private static readonly Rectangle DragonGlide = new Rectangle(370, 807, 344, 179);
    private static readonly Rectangle DragonLanding = new Rectangle(736, 814, 298, 218);
    private static readonly Rectangle DragonStretch = new Rectangle(1117, 817, 312, 209);
    private static readonly Rectangle[] DragonFrames = {
        DragonIdle, DragonHappy, DragonStep, DragonStride, DragonStride, DragonUp,
        DragonSleep, DragonHappy, DragonPuff, DragonCrouch, DragonStretch, DragonSleep,
        DragonPuff, DragonCrouch, DragonLanding, DragonIdle, DragonHappy, DragonPuff,
        DragonHappy, DragonIdle, DragonUp, DragonDown, DragonGlide
    };
    private static readonly Rectangle[] MiraFrames = {
        new Rectangle(46, 3, 85, 175), new Rectangle(223, 3, 102, 175),
        new Rectangle(400, 3, 103, 175), new Rectangle(574, 3, 110, 175),
        new Rectangle(46, 185, 94, 174), new Rectangle(221, 185, 101, 174),
        new Rectangle(401, 185, 99, 174), new Rectangle(579, 186, 90, 173),
        new Rectangle(41, 366, 111, 174), new Rectangle(223, 366, 88, 174),
        new Rectangle(402, 367, 85, 173), new Rectangle(574, 368, 112, 172)
    };

    internal static string Name(PetKind pet)
    {
        return pet == PetKind.Assistant ? "Mira" : pet == PetKind.Dragon ? "Ember" : pet == PetKind.Dog ? "Pippin" : "Grumble";
    }

    internal static Bitmap Load(PetKind pet)
    {
        var resource = pet == PetKind.Assistant ? "Grumble.MiraSprite" : pet == PetKind.Dragon ? "Grumble.DragonSprite" :
            pet == PetKind.Dog ? "Grumble.DogSprite" : "Grumble.Sprite";
        using (var stream = typeof(PetArtwork).Assembly.GetManifestResourceStream(resource))
        using (var sprite = new Bitmap(stream))
            return new Bitmap(sprite);
    }

    internal static void Draw(Graphics graphics, Bitmap sheet, PetKind pet, int pose, Rectangle area, int lift, int seatDrop = 0)
    {
        if (pet == PetKind.Assistant)
        {
            DrawMira(graphics, sheet, pose, area, seatDrop);
            return;
        }
        var catEyes = pet == PetKind.Cat && (pose == DesktopPet.Curious || pose == DesktopPet.Begging || pose == DesktopPet.SideEye);
        var crop = pet == PetKind.Dragon ? DragonFrames[pose] :
            pet == PetKind.Dog ? DogFrames[pose] : CatFrames[catEyes ? DesktopPet.Idle : pose];
        var scale = Math.Min(area.Width, area.Height) / (pet == PetKind.Cat ? 316.0 : 360.0);
        var width = (int)Math.Round(crop.Width * scale);
        var height = (int)Math.Round(crop.Height * scale);
        var baseline = area.Bottom - lift;
        if (pet == PetKind.Dragon && pose >= DesktopPet.FlapUp)
        {
            // Anchor on the torso so the downstroke moves the wings, not the body.
            var bodyBottom = pose == DesktopPet.FlapUp ? 628 : 979;
            baseline += (int)Math.Round((crop.Bottom - bodyBottom - 56) * scale);
        }
        var destination = new Rectangle(area.Left + (area.Width - width) / 2, baseline - height, width, height);
        graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        graphics.PixelOffsetMode = PixelOffsetMode.Half;
        graphics.DrawImage(sheet, destination, crop, GraphicsUnit.Pixel);
        if (catEyes)
            PetEyes.Draw(graphics, crop, destination, pose == DesktopPet.Begging ? EyeExpression.Begging :
                pose == DesktopPet.SideEye ? EyeExpression.SideEye : EyeExpression.Curious);
    }

    private static void DrawMira(Graphics graphics, Bitmap sheet, int pose, Rectangle area, int seatDrop)
    {
        var index = pose == DesktopPet.Walk ? 1 : pose == DesktopPet.Walk + 1 ? 2 :
            pose == DesktopPet.Wave ? 3 : pose == DesktopPet.Sitting ? 4 : pose == DesktopPet.Sipping ? 5 :
            pose == DesktopPet.Snacking ? 6 : pose == DesktopPet.Texting ? 7 : pose == DesktopPet.Sleep ? 8 :
            pose == DesktopPet.Thinking ? 9 : pose == DesktopPet.Happy ? 11 : 0;
        var crop = MiraFrames[index];
        var scale = Math.Min(area.Width, area.Height) / 178.0;
        var width = (int)Math.Round(crop.Width * scale);
        var height = (int)Math.Round(crop.Height * scale);
        var left = area.Left + (area.Width - width) / 2;
        graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        graphics.PixelOffsetMode = PixelOffsetMode.Half;
        if ((index == 4 || index == 8) && seatDrop > 0)
        {
            var seat = index == 4 ? 301 : 482;
            var upperHeight = (int)Math.Round((seat - crop.Top) * scale);
            var rail = area.Bottom - seatDrop;
            graphics.DrawImage(sheet, new Rectangle(left, rail - upperHeight, width, upperHeight),
                Rectangle.FromLTRB(crop.Left, crop.Top, crop.Right, seat), GraphicsUnit.Pixel);
            graphics.DrawImage(sheet, new Rectangle(left, rail, width, seatDrop),
                Rectangle.FromLTRB(crop.Left, seat, crop.Right, crop.Bottom), GraphicsUnit.Pixel);
        }
        else
            graphics.DrawImage(sheet, new Rectangle(left, area.Bottom - height, width, height), crop, GraphicsUnit.Pixel);
    }
}
