using System.Collections.Generic;

namespace PersoColor;

/// <summary>
/// Provides utility methods for printing text with custom RGB colors in the console.
/// </summary>
public static class ColorPerso
{
    /// <summary>
    /// Dictionary mapping color names to their respective RGB (Red, Green, Blue) values.
    /// </summary>
    public static Dictionary<string, (int r, int g, int b)> Colors = new()
    {
        { "Red", (255,0,0) },
        { "Green", (0,255,0) },
        { "Blue", (0,0,255) },
        { "Yellow", (255,255,0) },
        { "Cyan", (0,255,255) },
        { "Magenta", (255,0,255) },
        { "Orange", (255,165,0) },
        { "Purple", (128,0,128) },
        { "Pink", (255,192,203) },
        { "Brown", (165,42,42) },
        { "Black", (0,0,0) },
        { "White", (255,255,255) },
        { "Gray", (128,128,128) },
        { "DarkGray", (64,64,64) },
        { "LightGray", (211,211,211) },
        { "Gold", (255,215,0) },
        { "Silver", (192,192,192) },
        { "Beige", (245,245,220) },
        { "Coral", (255,127,80) },
        { "Salmon", (250,128,114) },
        { "Turquoise", (64,224,208) },
        { "Indigo", (75,0,130) },
        { "Violet", (238,130,238) },
        { "Lavender", (230,230,250) },
        { "Olive", (128,128,0) },
        { "Khaki", (240,230,140) },
        { "Crimson", (220,20,60) },
        { "Navy", (0,0,128) },
        { "SkyBlue", (135,206,235) },
        { "Mint", (62,180,137) },
        { "Azure", (240,255,255) },
        { "Ivory", (255,255,240) },
        { "Chocolate", (210,105,30) },
        { "Tan", (210,180,140) },
        { "Plum", (221,160,221) },
        { "Orchid", (218,112,214) },
        { "Teal", (0,128,128) },
        { "Maroon", (128,0,0) },
        { "Lime", (50,205,50) },
        { "ForestGreen", (34,139,34) },
        { "RoyalBlue", (65,105,225) },
        { "DodgerBlue", (30,144,255) },
        { "DeepPink", (255,20,147) },
        { "HotPink", (255,105,180) },
        { "Tomato", (255,99,71) },
        { "FireBrick", (178,34,34) },
        { "DarkOrange", (255,140,0) },
        { "OrangeRed", (255,69,0) },
        { "DarkViolet", (148,0,211) },
        { "BlueViolet", (138,43,226) },
        { "SpringGreen", (0,255,127) },
        { "SeaGreen", (46,139,87) },
        { "DarkCyan", (0,139,139) },
        { "SteelBlue", (70,130,180) },
        { "SlateBlue", (106,90,205) },
        { "MidnightBlue", (25,25,112) },
        { "CornflowerBlue", (100,149,237) },
        { "Chartreuse", (127,255,0) },
        { "Aquamarine", (127,255,212) },
        { "DarkGreen", (0,100,0) },
        { "Sienna", (160,82,45) },
        { "Peru", (205,133,63) },
        { "SandyBrown", (244,164,96) },
        { "RosyBrown", (188,143,143) },
        { "BurlyWood", (222,184,135) },
        { "Wheat", (245,222,179) },
        { "Moccasin", (255,228,181) },
        { "PeachPuff", (255,218,185) },
        { "Bisque", (255,228,196) },
        { "PapayaWhip", (255,239,213) },
        { "LemonChiffon", (255,250,205) },
        { "LightGoldenrodYellow", (250,250,210) },
        { "LightYellow", (255,255,224) },
        { "Honeydew", (240,255,240) },
        { "AliceBlue", (240,248,255) },
        { "GhostWhite", (248,248,255) },
        { "WhiteSmoke", (245,245,245) },
        { "Seashell", (255,245,238) },
        { "OldLace", (253,245,230) },
        { "FloralWhite", (255,250,240) },
        { "AntiqueWhite", (250,235,215) },
        { "Linen", (250,240,230) },
        { "Snow", (255,250,250) },
        { "Gainsboro", (220,220,220) },
        { "DimGray", (105,105,105) },
        { "SlateGray", (112,128,144) },
        { "LightSlateGray", (119,136,153) },
        { "DarkSlateGray", (47,79,79) },
        { "BlackOlive", (59,60,54) },
        { "Jet", (52,52,52) },
        { "Charcoal", (54,69,79) },
        { "Onyx", (53,56,57) },
        { "Gunmetal", (42,52,57) },
        { "OuterSpace", (65,74,76) },
        { "AshGray", (178,190,181) },
        { "CoolGray", (140,146,172) },
        { "CadetGray", (145,163,176) },
        { "BattleshipGray", (132,132,130) },
        { "BlueGray", (102,153,204) },
        { "LightBlue", (173,216,230) },
        { "DarkBlue", (0,0,139) },
        { "MediumBlue", (0,0,205) },
        { "LightCyan", (224,255,255) },
        { "PaleTurquoise", (175,238,238) },
        { "PowderBlue", (176,224,230) },
        { "CadetBlue", (95,158,160) },
        { "MediumTurquoise", (72,209,204) },
        { "DarkTurquoise", (0,206,209) },
        { "LightSeaGreen", (32,178,170) },
        { "MediumAquamarine", (102,205,170) },
        { "PaleGreen", (152,251,152) },
        { "LightGreen", (144,238,144) },
        { "MediumSpringGreen", (0,250,154) },
        { "GreenYellow", (173,255,47) },
        { "LawnGreen", (124,252,0) },
        { "YellowGreen", (154,205,50) },
        { "DarkKhaki", (189,183,107) },
        { "PaleGoldenrod", (238,232,170) },
        { "Goldenrod", (218,165,32) },
        { "DarkGoldenrod", (184,134,11) },
        { "IndianRed", (205,92,92) },
        { "LightCoral", (240,128,128) },
        { "DarkSalmon", (233,150,122) },
        { "LightSalmon", (255,160,122) },
        { "OrangePeel", (255,159,0) },
        { "Amber", (255,191,0) },
        { "Apricot", (251,206,177) },
        { "Bronze", (205,127,50) },
        { "Copper", (184,115,51) },
        { "Ruby", (224,17,95) },
        { "Scarlet", (255,36,0) },
        { "Burgundy", (128,0,32) },
        { "Wine", (114,47,55) },
        { "Raspberry", (227,11,93) },
        { "Fuchsia", (255,119,255) },
        { "Amethyst", (153,102,204) },
        { "Lilac", (200,162,200) },
        { "Mauve", (224,176,255) },
        { "Heliotrope", (223,115,255) },
        { "Eggplant", (97,64,81) },
        { "Pear", (209,226,49) },
        { "AppleGreen", (141,182,0) },
        { "MossGreen", (138,154,91) },
        { "Jade", (0,168,107) },
        { "Emerald", (80,200,120) },
        { "Malachite", (11,218,81) },
        { "PineGreen", (1,121,111) },
        { "HunterGreen", (53,94,59) },
        { "BottleGreen", (0,106,78) },
        { "ArmyGreen", (75,83,32) },
        { "IceBlue", (153,255,255) },
        { "BabyBlue", (137,207,240) },
        { "ElectricBlue", (125,249,255) },
        { "NeonBlue", (77,77,255) },
        { "ArcticBlue", (208,255,255) },
        { "GlacierBlue", (113,166,210) },
        { "OceanBlue", (79,66,181) },
        { "Sapphire", (15,82,186) },
        { "Cobalt", (0,71,171) },
        { "PrussianBlue", (0,49,83) },
        { "Cream", (255,253,208) },
        { "Vanilla", (243,229,171) },
        { "Champagne", (247,231,206) },
        { "Almond", (239,222,205) },
        { "Camel", (193,154,107) },
        { "Coffee", (111,78,55) },
        { "Mocha", (150,75,0) },
        { "Caramel", (255,213,154) },
        { "Cinnamon", (210,105,30) },
        { "Chestnut", (149,69,53) }
    };

    /// <summary>
    /// Writes text to the console with the specified color.
    /// </summary>
    /// <param name="text">The text to write.</param>
    /// <param name="color">The color name.</param>
    public static void Write(string text, string color)
    {
        var (r, g, b) = Colors[color];
        Console.Write($"\x1b[38;2;{r};{g};{b}m{text}\x1b[0m");
        Console.ResetColor();
    }

    /// <summary>
    /// Writes a line of text to the console with the specified color.
    /// </summary>
    /// <param name="text">The text to write.</param>
    /// <param name="color">The color name.</param>
    public static void WriteLine(string text, string color)
    {
        var (r, g, b) = Colors[color];
        Console.WriteLine($"\x1b[38;2;{r};{g};{b}m{text}\x1b[0m");
        Console.ResetColor();
    }

    /// <summary>
    /// Writes a line of text to the console with the specified color (bold/thick variant).
    /// </summary>
    /// <param name="text">The text to write.</param>
    /// <param name="color">The color name.</param>
    public static void WriteLineGras(string text, string color)
    {
        var (r, g, b) = Colors[color];
        Console.WriteLine($"\x1b[38;2;{r};{g};{b}m{text}\x1b[0m");
        Console.ResetColor();
    }
}
