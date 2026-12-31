using System;
using System.Collections.Generic;

// A frame is composed on a 1:1 grid once. Both renderers replay the same opaque spans.
public static class Actors
{
    // Four hair shades, three fabric shades, two accent shades and the iris.
    private static readonly string[] Themes = {
        "462433 73352F B65533 EE9951 283659 3B5581 647A9A AE1D3E FF4F3D 27C6C2", // Ian
        "211C45 313278 4568B9 71B6E8 256A98 53BADD A2ECFF 4155A4 76EAFF 628BF7", // Sera
        "6B3728 B76E39 F6B84F FFF1A5 116062 179780 65D5AA A84A24 FFC557 44CBB7", // Roen
        "53173D 9C2548 E95152 FF9C68 273F70 276398 46ACC4 813341 FBA750 20979A", // Nia
        "263049 485068 959FB8 D6E3EE 4D3546 982D46 DB5542 4B5C73 97CCE3 ED974D",
        "512038 9E4522 DA721F FFB95D 6D2F22 A3512B D98749 7E284F FE477D 47E2CD",
        "2F1747 622D7F A655C3 F09DEA 322D68 5851A6 8A89E4 095D67 35D3BE D068F2",
        "121534 282342 494468 807197 703522 BE5B24 FFAD3C 83343B F94D5A 92C846",
        "5462A0 8EA2C5 D5E8F8 FFFDF2 453987 8562C8 C9B6FF 2F667B 64FFFF 61E3ED"
    };

    private static readonly string[] Hair = {
        @"...........##..#
......####.##h#h#
...###HhHH#HHHHh##
..#HHLHLHHHHLHhHHh##
.#hHLHHLLLHHHLLHHHHh#
##HHHHhHHLHHHhHhHHhh#
.#HhHhhHHhHHHhhhhhbhh#
#HhHhbbhHhbhHHhbhhbh#
.#hhb..bhhb.bHhbbhbh#
.#hb....bh...bhbbbhb#
..b......b....bh..bhb
..............b....b#
..................bh#
..................b#
.................bh#
..................#",
        @".......########
.....##hhHHHHhh##
...##hHHHHLLHHHhh#
..#hhHHLLLLLHLHHhh#
..#hHLLHHHHHHHHHHhb#
.#hHHHHhHHhHHhHHHhbb#
.#HhhHHhHHhhHHhhHhhb#
.#hhbhHhhHhbhHHbhHhb#
.#hb.bhbbhhb.bhHbhhb#
.#b...b..bb...bhbhbb#
..#...........bHhhbb#
..............bHhhhb#
..............bHhb#b#
..............bhhb#b#
..............bhhb#b#
..............bhb..b#
..............bb...b#",
        @"........###.###
......##HHL#HHL##
....##HLLHHLLHHHh###
..##hHLHHHHHHHLHhHHh#
.#hHHHhhHLLhhHHHHHh#
.#HHhbhHHHhbhHLHhHhh#
.#HhbbbbhhbbbhHHhhhh#
..#b....b....bhhbhbh#
.............bHhbbhb#
.............bhb..bb#
..............b....b#
..................bb#
..................hh#
.................bh#
..................#",
        @"...........#####
......#####HHHLh##
....##HHHHLHLHHLHh#
...#hHLLHLHHHHHHHhh#
..#hHHHHHHhHHhHHHhhb#
.#hHHHhhHhHHhbhHHhhb#
.#HHhbhHhhHhb.bhHHhb#
.#HhbhHhbhhb...bhHhb#
.#hb.hbbb.b...bhHhhb#
..#b..........bhHhbb#
..............bhhb.b#
..............bhb..b#
..............bhb..b#
..............bb...#"
    };

    private static readonly string[] Garb = {
        @"...##aaaAAAa##..
..#AAaaAAAAaaa#.
.#AaaAAAaaaAaag#
.#CCaaaaaWWgGmg#
#cCCcCCWggaGMMm#
#ccdcWggaC.#gmg#
.##dWggaCCCdc##.
..#WgaCCcCcdcd#.
..#aCCcCCCCdcd#.
..#gggGGgggggg#.
.#dccaGgaccdcd#.
.#cCCW#WCCcddd#.
#cCCcd#dCCCcdd#.
#gGgd##dgGGggg#.
.####..#######..",
        @"...#ggggggg#....
..#WwCWWCwWW#...
.#CwCwCwwCwCC#..
.#CcWCgGgCWCcc#.
.#ccWgGAgGWccd#.
..#cCWgGgCCcd#..
..#CCcCWCCCcd#..
..#ggggAggggg#..
..#CWCgGgCWCc#..
.#CCWCcgcCWCcc#.
.#CWWcCgcCWwcd#.
.#CWwcccCCWwcd#.
#CCWwcCgcCWwccd#
#WWCcCgggCCcCWW#
#ggGGggggggGGgg#
#acccaaaaacccca#
.##############.",
        @"...#gGGGGgg#....
..#aACCCccAAa#..
.#CccaAAAacdCc#.
.#CWcggGggccCc#.
#CWWCcGAGcCWCc#.
#CCWccgggcCWccd#
.#cCWwcgcWwCcd#.
..#CWwCACWwCd#..
..#gggGGGgggg#..
..#CWwCACWwCd#..
..#CWwcgcWwCd#..
.#CCWwcgcWwCcd#.
.#CCWwcgcWwCcd#.
#CCCWwcgcWwCccd#
#gggGGgggGGgggg#
.##############.",
        @"...#WwWWWww#....
..#AAaWAaAAa#...
.#WwaAAAaawWW#..
.#wwCWwWCCcwWw#.
.#cCggWwCCcgGw#.
..#CcggCWcgGg#..
..#CCCggCgGgd#..
..#cCcCggGgcc#..
..#aaagGgaaaa#..
..#krrgAggrrr#..
.#cCcrrrrccCcd#.
.#ccgGgcCcCCcd#.
#dcaAAaCCgcCCcd#
#gGggggggGggggg#
.##############."
    };

    private const int Width = 72, Height = 52;
    private const int Left = 32, Top = 10;
    private struct Strip
    {
        public int X, Y, W, H;
        public string Color;
    }
    private static readonly Dictionary<int, Strip[]> Cache = new Dictionary<int, Strip[]>();

    public static void Draw(ArtCanvas c, int hero, float x, float y, float scale, string pose, float progress, bool faceRight=false, bool silhouette=false)
    {
        if ((uint)hero >= Themes.Length || scale <= 0) return;
        int action = pose == "attack" ? 1 : pose == "cast" ? 2 : pose == "hit" ? 3 : pose == "down" ? 4 : pose=="walk"?5:0;
        int frame = action == 4 ? 0 : Math.Max(0, Math.Min(7, (int)(progress * 8)));
        int key = hero * 100 + action * 10 + frame;
        Strip[] pixels;
        if (!Cache.TryGetValue(key, out pixels))
        {
            pixels = new Sprite(hero, action, frame).Flatten();
            Cache.Add(key, pixels);
        }
        if(!silhouette) c.BeginActor(x, y);
        foreach (Strip r in pixels)
            c.Rect(x + (faceRight?-r.X-r.W:r.X) * scale * .5f, y + r.Y * scale * .5f, r.W * scale * .5f, r.H * scale * .5f, silhouette?"#8EEFFF68":r.Color);
        if(!silhouette) c.EndActor();
    }

    private sealed class Sprite
    {
        private readonly char[,] grid = new char[Height, Width];
        private readonly string[] colors = new string[128];

        private void Dot(int x, int y, char value)
        {
            if ((uint)(x + Left) < Width && (uint)(y + Top) < Height) grid[y + Top, x + Left] = value;
        }

        private void Paint(int x, int y, string pattern)
        {
            int column = x;
            foreach (char item in pattern)
            {
                if (item == '\n') { y++; column = x; continue; }
                if (item == '\r') continue;
                if (item != '.') Dot(column, y, item);
                column++;
            }
        }

        private void Tint(string symbols, string shades)
        {
            string[] hex = shades.Split(' ');
            for (int i = 0; i < symbols.Length; i++) colors[symbols[i]] = "#" + hex[i];
        }

        public Sprite(int hero, int action, int f)
        {
            bool strike = action == 1 && f >= 2 && f <= 5;
            bool cast = action == 2 && f >= 1 && f < 7;
            bool hurt = action == 3 && f < 6;
            bool fallen = action == 4;
            bool wizard = hero == 1 || hero == 2 || hero == 6 || hero == 8;
            Tint("bhHLdcCaAe", Themes[hero]);
            Tint("#gGwWmMrk", "14122A A15B28 FFD073 B2CCD8 FFF8E2 526685 8AADC4 985132 4A2730");
            Tint("psST", hero == 2 || hero == 4 ? "652934 A55436 DA8051 FFBC74" : "A04438 E38357 FFC18A FFE1AF");
            Tint("ui", "A0FFFF 28D5EE");
            // Body, head, cape and forward hand move on different tracks.
            int lean = strike ? -3 : hurt ? (f < 4 ? 3 : 1) : fallen ? -4 : 0;
            int lift = fallen ? 6 : cast ? -1 : (hurt || strike || (f >= 3 && f < 6)) ? 1 : 0;
            int stride = action==5 ? (int)Math.Round(2*Math.Sin(Math.PI*f/4)) : 0;
            if(action==5) lift = Math.Abs(stride)==2 ? 0 : -1;
            int hx = lean + (hurt ? 2 : strike || fallen ? -1 : 0);
            int hy = lift + (fallen ? 2 : cast ? -1 : 0);
            int wind = f >= 3 && f <= 5 ? 1 : 0;
            int handX = (strike ? -3 : cast ? 0 : wizard || hero == 3 || hero == 7 ? 2 : 4) + lean;
            int handY = (cast ? 14 : strike ? 21 : 24) + lift;
            if (wizard || hero == 0 || hero == 4)
                Paint(15 + lean, 16 + lift, @"##...
#dc#..
#Ccd#.
#Ccd#.
#Cccd#
#Cccd#
#Ccccd#
#Ccccd#
#cCccd#
#cCcccd#
#ccCccd#
#ccCcccd#
#cccCccd#
#cccCcccd#
#cccdcccd#
#dcd#ddddd#
.#d#.######
..#");
            if (hero == 1 || hero == 6 || hero == 8)
                Paint(hx + 12, hy + 6, @"..######
..#hHHhh#
..#hHHHh#
..#hhHHhb#
..#hhHHhb#
..#hhHHhb#
.#hhHhHhh#
.#bhHhhHhb#
.#bhhhhHhb#
.#bhhhhhhbb#
.#bhbbhhhbb#
#bhbhbbhhbb#
#bbhb##bhbbb#
#bb#...#b#bb#
#b#.....#.###
.#");
            if (hero == 3 || hero == 5)
                Paint(hx + 17, hy + 1 - wind, @"..####
.#HHLH##
#HHLHHHh#
#hHHhHHHh#
#aAhhhHHhb#
#ga#bhhHHhb#
.##.#bhhHh#
....#bhhhh#
...#bhhhbb#
...#bhbb#.#
...#bb#..
....#");
            if (!fallen)
            {
                Paint(12 + (strike ? 2 : stride), 28-Math.Max(0,stride), @"######
#dmmmd#
#dmmmd#
#ggGgg#
#rkkk#
#rkrk#
#krkr#
#rrkrk#
#mwwMmk#
########");
                Paint(4 + (strike ? -2 : -stride), 28+Math.Min(0,stride), @"..######
..#dmmMd#
..#dmmMd#
..#ggGGg#
..#rrkk#
..#rkrk#
..#rkrk#
.##rrkk#
#wMMmrk#
########");
            }
            else Paint(2, 32, @"...........#########
..........#krrrkkMmg#
.##########kkrrrmmmg#
#kmMMkkkrrrk##kkkkm#
#gmMMkkkkkkkk######.
.############");
            int suit = new[] { 0, 1, 2, 3, 0, 3, 1, 2, 1 }[hero];
            Paint(4 + lean, 15 + lift, Garb[suit]);
            // Back arm with pauldron, edging and gauntlet.
            Paint(15 + lean, 17 + lift, wizard ? @"..###
.#CCw#
#CCWWw#
#cCWWw#
#ccCCc#
.#cCcc#
.#cCWc#
.#cWWc#
.#ggGg#
.#sSSp#
..#ss#
...##" : @"..###
.#gGGg#
#gWwwMg#
#gMmmmg#
#ggGGgg#
.#Ccccd#
.#ccdcd#
..#mMm#
..#ggg#
..#krk#
..#rrk#
...###");
            if (hero == 0)
                Paint(15 + lean, 13 + lift - wind, @"..........##
.......###AA#
....###AAAAa#
..##AAAaaaa#
.#AAaaa####..
#AAAAa#..####
.aaAAa###AAA#
..#aaaAAAaa#
...###aaa##
......###");
            if (hero == 4) Paint(10 + lean, 19 + lift, @"..GGGGG
.gGWWwwg
.gWwwMMg
gGWWwMMmg
gWwGAGMmG
gWwAAAMmG
gwwGAGMmg
.gwwMMmg
.gwwMMmg
..gMMmg
...gmg
....g");
            Face(hero, hx, hy, hurt || fallen || cast && f < 5);
            if (strike) Paint(handX + 1, handY - 2, @"..#######
.#ggccCcc#
#GmMwcCCCc#
.gggcccccc#
..#######");
            else if (cast) Paint(handX, handY, @"...##
..#sS#
.#TSs#
#gggg#
#CCcw#
#CCcw#
.#CCcw#
.#cCcw#
..#cCc#
...###");
            else Paint(handX, handY - 5, @"..####
.#Cccc#
#CCccc#
#Ccccd#
#Gggg#
.#mm#
..##");
            if (!fallen)
            {
                Weapon(hero, handX + 1, handY, strike, cast, f);
                Paint(handX - 1, handY - 1, @"..###
.#TSs#
#SSsp#
.#ps#
..##");
            }
        }

        private void Face(int hero, int x, int y, bool closed)
        {
            Paint(x + 3, y + 5, @"..############
.#ssSSSSSSSSss#
#ssSSSTTTSSsss##
#sSSSSTTTSSSss###
#sS##STTT###SSpSS#
#ST#WSTTT#W#SSSTs#
#ST#eSTTT#e#SSSTp#
#sS#sSTTT##SSSpp#
#sSsSTTTTSSSSsg#
.#sSSSSSSSSss#G
..#sSppSSsss#.g
...#ssssspp#
....#######");
            if (closed)
                Paint(x + 4, y + 9, @"SSSSTTSSSSS
TTSTTTTSTTS
###STT####S
SSSSTTSSSSS");
            Paint(x, y, Hair[new[] { 0, 1, 2, 3, 2, 3, 1, 0, 1 }[hero]]);
            if (hero == 1)
                Paint(x + 14, y + 5, @"..gGGg
.gGwwGg
gGw#wwGg
gGw##wGg
.gGwwGg
..gGGg
...g
...A");
            if (hero == 3) Paint(x + 12, y + 5, @"......AAG
...AAAGGa
AAAGGgaaa
gGgaaa...
aaa......");
            if (hero == 4) Paint(x + 12, y + 1, @"#gggggg#
gWWwwwMMg
gwwwMMMMmg
.gmMMmmmmg
..ggGGgggg
..#gMMmmg#
...gMmgg#");
            if (hero == 5) Paint(x + 1, y + 2, @"..###...###......
.#GGG###GGG#....#
#GWWiGgGWwiG####g
#GuimGgGummGgggga
.#ggg###ggg#aaaa#
............####");
            if (hero == 6) Paint(x + 8, y + 8, @"..gGGg....gg
.g...ggggg
g.....g..
g.....g..
.g...g...
..ggg....");
            if (hero == 7) Paint(x + 2, y + 5, @"............aaAAg#
......AAAAAAGGgga
AAAAAAGGggggaaa.
ggggggaaaaaa...
aaaaaa.........");
            if (hero == 8) Paint(x + 1, y + 4, @".........G.....G
...G....GGG...Gg
..gGg..GGAAGGGg.
ggGGGgggGAAGgg..
..ggg...GGG....
...G.....G.....");
        }

        private void Weapon(int hero, int x, int y, bool thrust, bool raised, int frame)
        {
            bool lance = hero == 3;
            bool blade = hero == 0 || hero == 4 || hero == 5;
            if (hero == 6)
            {
                Paint(x - 7, y - 5, @"..######
.#GWWWWG#
#gagggga#
#AaaGGaa#
#AagAaga#
#AaaGGaa#
#gagggga#
.#######");
                return;
            }
            if (blade)
            {
                if (thrust)
                    Paint(x - 22, y - 4, @"...................#
..................#G#
....##############gGg
..##wwWWWWWWWWWWWWgGG####
##WWWWwwwwwwwwwwMMgAGkrkrG
..##MMMMMMMMMMMMmmgGg####
....###############G#
..................#G#
...................#");
                else if (raised)
                    Paint(x - 3, y - 14, @"...#
..#W#
..#Wm#
..#Wm#
..#Wm#
..#Wm#
..#Wm#
..#Wm#
..#wm#
..#wm#
.#gAGg#
..gGg
..#k#
..#r#
..#k#");
                else
                {
                    for (int i = 0; i < 11; i++)
                        Paint(x - i - 2, y + i, i < 9 ? "#WwM#" : "#WM#");
                    Paint(x - 13, y + 11, "#W#");
                    Paint(x - 4, y - 3, @"#....gG#
#G#..kr.
.#Ggkr..
..gAG...
...gG#..
....#G#.
.....#");
                }
                return;
            }
            if (lance && thrust)
            {
                for (int i = -26; i < 10; i++) Paint(x + i, y - 1, @"#
r
k");
                Paint(x - 27, y - 4, @"...##....#
...##Ww##G#
.....##WMG#
...###.gGG#
#WWWWWWGAG#
...###.gGG#
.....##WMG#
...##Ww##G#
...##....#");
                return;
            }
            x -= 2;
            for (int i = -16; i <= 10; i++)
                Paint(x + i / 4, y + i, i % 6 == 0 ? "#Gg#" : "#rk#");
            int tip = y - 22;
            if (lance)
                Paint(x - 6, tip - 2, @"....#
...#W#
...#WM#
#..#WM#..#
#W##WM##W#
#W##WM##W#
.#wgGggM#
..#gGgg#
...#AG#
...#Gg#");
            else if (hero == 7)
                Paint(x - 7, tip, @"...ggg
..#GgG#
.#GGGgg#
.#GAGAg#
.#GGGgg#
#GWWGGgg#
#########
...GGg");
            else
                Paint(x - 7, tip, @"....#
...#G#
..#GAG#
.#GAWAG#
#GAuuAAG#
.#GAAAG#
..#GAG#
...#G#
...#g#");
            if (raised && !lance)
            {
                Paint(x - 4, tip - 1, ".W.");
                Paint(x - 8 + frame % 2, tip + 1, "u");
                Paint(x + 3 - frame % 2, tip + 6, "W");
            }
        }

        private void Blend(char target, char source, char light, int weight)
        {
            string shade = "#";
            for (int i = 1; i < 7; i += 2)
            {
                int a = Convert.ToInt32(colors[source].Substring(i, 2), 16);
                int b = Convert.ToInt32(colors[light].Substring(i, 2), 16);
                shade += ((a * (8 - weight) + b * weight) / 8).ToString("X2");
            }
            colors[target] = shade;
        }

        // Resolve fine details after occlusion, once per cached pose. Keep
        // highlights anchored to material boundaries as the actor moves.
        private char[,] Detail()
        {
            Blend('1', 'L', 'W', 4);
            Blend('2', 'H', 'L', 4);
            Blend('3', 'S', 's', 4);
            Blend('4', 'C', 'W', 2);
            Blend('5', 'c', 'd', 4);
            Blend('6', 'A', 'W', 3);
            Blend('7', 'G', 'W', 6);
            Blend('8', 'e', 'u', 4);
            var fine = new char[Height * 2, Width * 2];
            for (int row = 0; row < Height; row++)
            for (int col = 0; col < Width; col++)
            {
                char p = grid[row, col];
                if (p == 0) continue;
                char above = row > 0 ? grid[row - 1, col] : (char)0;
                char below = row + 1 < Height ? grid[row + 1, col] : (char)0;
                char left = col > 0 ? grid[row, col - 1] : (char)0;
                int x = col * 2, y = row * 2;
                fine[y, x] = fine[y, x + 1] = fine[y + 1, x] = fine[y + 1, x + 1] = p;
                if (p == 'L' && above != 'L') fine[y, x] = '1';
                if (p == 'H' && left == 'L') fine[y, x] = fine[y + 1, x + 1] = '2';
                if (p == 'S' && "bhH".IndexOf(above) >= 0) fine[y, x] = fine[y, x + 1] = '3';
                if (p == 'e') fine[y + 1, x] = '8';
                if (p == 'C' && left == '#') fine[y, x] = fine[y + 1, x] = '4';
                if (p == 'c' && (below == 'd' || below == '#')) fine[y + 1, x] = fine[y + 1, x + 1] = '5';
                if (p == 'A' && above == 'a') fine[y, x] = fine[y, x + 1] = '6';
                if (p == 'G' && above != 'G') fine[y, x] = '7';
                if (p == 'M' && left == 'w') fine[y, x] = 'W';
            }
            return fine;
        }

        public Strip[] Flatten()
        {
            var fine = Detail();
            var spans = new List<Strip>();
            for (int y = 0; y < Height * 2; y++)
            {
                for (int x = 0; x < Width * 2;)
                {
                    int start = x;
                    char pixel = fine[y, x++];
                    if (pixel == 0) continue;
                    while (x < Width * 2 && fine[y, x] == pixel) x++;
                    int stop = y + 1;
                    while (stop < Height * 2)
                    {
                        int check = start;
                        while (check < x && fine[stop, check] == pixel) check++;
                        if (check != x) break;
                        for (int k = start; k < x; k++) fine[stop, k] = (char)0;
                        stop++;
                    }
                    spans.Add(new Strip {
                        X = start - (Left + 12) * 2, Y = y - (Top + 38) * 2, W = x - start, H = stop - y,
                        Color = colors[pixel]
                    });
                }
            }
            return spans.ToArray();
        }
    }
}
