namespace TextWatermarkRemover.Models;

public static class CharMaps
{
    public static (Dictionary<char, CharInfo>, Dictionary<char, CharInfo>, Dictionary<char, string>) Build()
    {
        var watermark = new Dictionary<char, CharInfo>
        {
            ['\u200B'] = new("ZWSP", "Zero Width Space - used to separate words without visible space"),
            ['\u200C'] = new("ZWNJ", "Zero Width Non-Joiner - prevents characters from joining in scripts like Arabic"),
            ['\u200D'] = new("ZWJ", "Zero Width Joiner - causes characters to join when they normally wouldn't"),
            ['\uFEFF'] = new("BOM", "Byte Order Mark / Zero Width No-Break Space - used at start of text streams"),

            ['\u00A0'] = new("NBSP", "Non-breaking Space - prevents line breaks at its position"),
            ['\u1680'] = new("OGHAM", "Ogham Space Mark - used in Ogham script"),
            ['\u180E'] = new("MVS", "Mongolian Vowel Separator - controls vowel separation in Mongolian"),
            ['\u2000'] = new("EN QUAD", "En Quad - space equal to half an em"),
            ['\u2001'] = new("EM QUAD", "Em Quad - space equal to one em"),
            ['\u2002'] = new("EN SPACE", "En Space - half an em space"),
            ['\u2003'] = new("EM SPACE", "Em Space - full em space"),
            ['\u2004'] = new("THREE-PER-EM SPACE", "Space equal to one-third of an em"),
            ['\u2005'] = new("FOUR-PER-EM SPACE", "Space equal to one-fourth of an em"),
            ['\u2006'] = new("SIX-PER-EM SPACE", "Space equal to one-sixth of an em"),
            ['\u2007'] = new("FIGURE SPACE", "Space equal to width of digits"),
            ['\u2008'] = new("PUNCT SPACE", "Space equal to width of punctuation"),
            ['\u2009'] = new("THIN SPACE", "Narrower than a space, wider than a hair space"),
            ['\u200A'] = new("HAIR SPACE", "Extremely thin space"),
            ['\u202F'] = new("NNBSP", "Narrow No-Break Space - thin space that prevents line breaks"),
            ['\u205F'] = new("MMSP", "Medium Mathematical Space - used in math notation"),
            ['\u3000'] = new("IDEOGRAPHIC SPACE", "Full-width space used in East Asian typography"),
            ['\u2060'] = new("WJ", "Word Joiner - prevents line breaks without adding space"),
            ['\u2061'] = new("FUNC APP", "Function Application - used in math notation"),
            ['\u2062'] = new("INVISIBLE TIMES", "Invisible multiplication sign in math"),
            ['\u2063'] = new("INVISIBLE SEPARATOR", "Invisible separator in math"),
            ['\u2064'] = new("INVISIBLE PLUS", "Invisible plus sign in math"),
            ['\u206A'] = new("INHIBIT SYMM SWAP", "Inhibit Symmetric Swapping - affects bidirectional text"),
            ['\u206B'] = new("ACTIVATE SYMM SWAP", "Activate Symmetric Swapping - affects bidirectional text"),
            ['\u206C'] = new("INHIBIT ARABIC FORM", "Inhibit Arabic Form Shaping"),
            ['\u206D'] = new("ACTIVATE ARABIC FORM", "Activate Arabic Form Shaping"),
            ['\u206E'] = new("NATIONAL DIGIT SHAPES", "Use national digit shapes"),
            ['\u206F'] = new("NOMINAL DIGIT SHAPES", "Use nominal digit shapes"),
            ['\u2028'] = new("LINE SEP", "Line Separator - forces a line break"),
            ['\u2029'] = new("PARA SEP", "Paragraph Separator - forces a paragraph break")
        };

        var suspects = new Dictionary<char, CharInfo>
        {
            ['\u2014'] = new("EM DASH", "Em dash - often overused in AI text"),
            ['\u2013'] = new("EN DASH", "En dash - used in ranges"),
            ['\u2026'] = new("ELLIPSIS", "Single-character ellipsis"),
            ['\u201C'] = new("L DQUOTE", "Left curly double quote"),
            ['\u201D'] = new("R DQUOTE", "Right curly double quote"),
            ['\u2018'] = new("L SQUOTE", "Left curly single quote"),
            ['\u2019'] = new("R SQUOTE", "Right curly single quote/apostrophe"),
            ['\u2192'] = new("RIGHT ARROW", "Rightwards arrow"),
            ['\u202F'] = new("NNBSP", "Narrow no-break space"),
            ['\u00A0'] = new("NBSP", "Non-breaking space"),
            ['\u2009'] = new("THIN SPACE", "Thin space"),
            ['\u3000'] = new("IDEOGRAPHIC SPACE", "Full-width space")
        };

        var replacements = new Dictionary<char, string>
        {
            ['\u2014'] = "-",
            ['\u2013'] = "-",
            ['\u2026'] = "...",
            ['\u201C'] = "\"",
            ['\u201D'] = "\"",
            ['\u2018'] = "'",
            ['\u2019'] = "'",
            ['\u2192'] = "->",
            ['\u202F'] = " ",
            ['\u00A0'] = " ",
            ['\u2009'] = " ",
            ['\u3000'] = " "
        };

        return (watermark, suspects, replacements);
    }
}