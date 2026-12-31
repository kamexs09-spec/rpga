using System;
using System.Collections.Generic;

public static class EnemyArt
{
    // All three bosses and the airship share the same brass, moonlight and deep blue.
    const string Ink = "#100F26", Deep = "#1C2340", Metal = "#324965",
        Steel = "#54738C", Edge = "#9AC6CB", Light = "#EEFFF2",
        Rust = "#703530", Brass = "#BA662D", Gold = "#F3AB3A", Sun = "#FFEC92",
        Teal = "#096582", Blue = "#17C4D3", Ice = "#87FFF6",
        Wine = "#622245", Red = "#C13B47", Flame = "#FF7747",
        Black = "#261B45", Violet = "#4A2972", Lilac = "#814BBA",
        Pink = "#E16BD7", Glow = "#FFC7FF";

    struct Tile
    {
        public int X, Y, W, H;
        public string Color;
    }
    static readonly Dictionary<int, Tile[]> Frames = new Dictionary<int, Tile[]>();

    public static void Draw(ArtCanvas c, int id, float x, float y, float scale, string pose, float progress)
    {
        if ((uint)id > 3 || scale <= 0) return;
        int action = pose == "attack" ? 1 : pose == "hit" ? 2 : 0;
        int frame = Math.Max(0, Math.Min(7, (int)(progress * 8)));
        int key = id * 24 + action * 8 + frame;
        Tile[] tiles;
        if (!Frames.TryGetValue(key, out tiles))
        {
            tiles = new Stamp().Make(id, action, frame);
            Frames.Add(key, tiles);
        }
        if (id != 3) c.BeginActor(x, y);
        foreach (Tile t in tiles)
            c.Rect(x + (t.X - 64) * scale, y + (t.Y - 80) * scale, t.W * scale, t.H * scale, t.Color);
        if (id != 3) c.EndActor();
    }

    sealed class Stamp
    {
        const int W = 136, H = 88;
        readonly string[,] map = new string[H, W];
        int dx, dy, wave, reach, recoil, turn;
        string gem, shine;

        void Box(string col, int x, int y, int w = 1, int h = 1)
        {
            int endX = Math.Min(W, x + dx + w), endY = Math.Min(H, y + dy + h);
            for (int j = Math.Max(0, y + dy); j < endY; j++)
                for (int i = Math.Max(0, x + dx); i < endX; i++) map[j, i] = col;
        }
        void Oval(string col, int x, int y, int w, int h)
        {
            for (int i = -h; i <= h; i++)
            {
                int a = (int)Math.Round(w * Math.Sqrt(1 - (double)(i * i) / (h * h)));
                Box(col, x - a, y + i, 2 * a + 1);
            }
        }
        void Line(string col, int x, int y, int u, int v, int width = 1)
        {
            int n = Math.Max(1, Math.Max(Math.Abs(x - u), Math.Abs(y - v)));
            for (int i = 0; i <= n; i++)
                Box(col, x + (u - x) * i / n, y + (v - y) * i / n, width, width);
        }
        // Concave silhouettes with a pixel-aligned edge.
        void Shape(string col, params int[] points)
        {
            int top = H, bottom = 0;
            var cuts = new List<int>();
            for (int i = 1; i < points.Length; i += 2)
            {
                top = Math.Min(top, points[i]); bottom = Math.Max(bottom, points[i]);
            }
            for (int y = top; y < bottom; y++)
            {
                cuts.Clear();
                for (int i = 0, j = points.Length - 2; i < points.Length; j = i, i += 2)
                {
                    int a = points[i + 1], b = points[j + 1];
                    if ((a > y) != (b > y))
                        cuts.Add(points[i] + (y - a) * (points[j] - points[i]) / (b - a));
                }
                cuts.Sort();
                for (int i = 0; i < cuts.Count; i += 2)
                    Box(col, cuts[i], y, cuts[i + 1] - cuts[i] + 1);
            }
        }
        void Jewel(int x, int y)
        {
            Oval(Ink, x, y, 6, 6); Oval(Brass, x, y, 5, 5); Oval(Sun, x, y - 1, 4, 3);
            Oval(Deep, x, y, 3, 3); Oval(gem, x, y, 2, 2);
            Box(shine, x - 1, y - 1, 2, 2); Box(Light, x, y - 1);
        }
        void Leg(int x)
        {
            Box(Ink, x - 8, 54, 17, 23);
            for (int i = 0; i < 3; i++)
            {
                Box(Metal, x - 7, 57 + 4 * i, 15, 3);
                Box(Edge, x + 3, 57 + 4 * i, 3, 2);
            }
            Box(Brass, x - 8, 67, 17, 4); Box(Gold, x - 6, 67, 14, 2);
            Box(Ink, x - 9, 71, 24, 9); Box(Metal, x - 8, 72, 22, 5);
            Box(Steel, x + 1, 72, 13, 4); Box(Edge, x + 4, 72, 8, 2);
            Box(Brass, x - 7, 77, 21); Box(Teal, x - 5, 73, 4, 2);
        }
        void Fist(int x, int y)
        {
            Oval(Ink, x, y, 11, 12);
            Box(Metal, x - 9, y - 9, 17, 18);
            Box(Brass, x - 9, y - 6, 3, 13);
            for (int i = 0; i < 3; i++)
            {
                int a = y - 9 + 6 * i;
                Box(Deep, x - 4, a, 14, 6); Box(Steel, x - 3, a + 1, 12, 4);
                Box(Edge, x + 3, a + 1, 5, 2);
                Box(Metal, x - 3, a + 2, 4, 3);
            }
            Box(Rust, x - 4, y - 11, 10, 6); Box(Gold, x - 3, y - 10, 8, 3);
            Box(Sun, x + 1, y - 10, 3);
        }
        void Guardian()
        {
            Leg(75); Leg(48);
            dx = reach / 3 - recoil; dy = wave + recoil / 2;
            int thrust = reach * 2;
            Oval(Ink, 85, 38, 15, 13); Oval(Steel, 86, 37, 13, 12);
            Oval(Brass, 89, 35, 9, 10); Oval(Gold, 89, 33, 8, 7);
            Box(Sun, 91, 28, 4, 2);
            Line(Ink, 85, 38, 88 + thrust, 48 - reach, 11);
            Line(Steel, 85, 38, 88 + thrust, 48 - reach, 6);
            Fist(93 + thrust, 56 - reach);
            // Soot-stained chimneys and pressure pipes behind the cuirass.
            for (int i = 0; i < 2; i++)
            {
                int x = 31 + i * 12, y = 15 - i * 6;
                Box(Deep, x, y, 10, 23); Box(Steel, x + 2, y + 3, 6, 19);
                Box(Brass, x - 1, y, 12, 4); Box(Gold, x, y, 10, 2);
                Box(Edge, x + 5, y + 5, 2, 11); Box(Deep, x + 1, y + 7, 8, 2);
                Box(gem, x + 2, y + 7, 3);
            }
            Oval(Ink, 62, 43, 26, 21); Oval(Metal, 63, 42, 24, 20);
            Oval(Steel, 66, 40, 19, 17);
            Shape(Deep, 44,44, 65,54, 85,43, 81,56, 69,63, 49,60);
            Line(Gold, 51, 54, 67, 61, 2); Line(Brass, 67, 61, 81, 55, 2);
            Oval(Ink, 69, 46, 11, 11); Oval(Rust, 69, 46, 10, 10);
            Oval(Gold, 69, 45, 9, 9); Oval(Deep, 69, 46, 8, 8);
            Jewel(69, 46);
            for (int i = 0; i < 4; i++)
            {
                double a = Math.PI / 8 * turn + i * Math.PI / 2;
                Box(shine, 68 + (int)(8 * Math.Cos(a)), 45 + (int)(8 * Math.Sin(a)), 2, 2);
            }
            // Diving helm. The iris recedes into the slit on impact.
            Oval(Ink, 67, 24, 17, 14); Oval(Brass, 67, 23, 15, 12);
            Oval(Gold, 69, 21, 13, 10); Oval(Sun, 70, 15, 7, 3);
            Oval(Steel, 68, 22, 11, 10); Oval(Edge, 70, 19, 9, 6);
            Box(Deep, 63, 21, 20, 10); Box(Ink, 67, 22, 15, 7);
            Box(Teal, 68, 23, 14, 4); Box(gem, 72, 23, 9, 3);
            if (recoil < 2) Box(Light, 76, 22, 3, 5);
            Box(Gold, 65, 30, 16, 2); Box(Sun, 74, 30, 7);
            Jewel(56, 24);
            for (int i = 0; i < 3; i++) Box(Ink, 69 + 4 * i, 32, 2, 3);
            // Near arm and oversized riveted shoulder.
            int arm = 44 + reach, hand = 58 - reach / 2;
            Line(Ink, 27, 37, arm - 7, hand - 9, 15);
            Line(Brass, 29, 38, arm - 5, hand - 8, 11);
            Oval(Ink, 38, 37, 17, 16); Oval(Metal, 38, 37, 16, 15);
            Oval(Brass, 38, 35, 15, 13); Oval(Gold, 39, 33, 13, 11);
            Oval(Sun, 40, 30, 11, 7); Oval(Steel, 37, 36, 12, 11);
            Oval(Metal, 36, 37, 10, 9); Oval(Edge, 36, 31, 7, 4);
            Jewel(36, 37);
            Box(Sun, 24, 37, 2, 2); Box(Sun, 47, 36, 2, 2);
            Fist(arm, hand);
        }

        void Wing(int x, int y)
        {
            // The leading edge lifts independently of the feather tips.
            int lift = wave * 3 + reach / 2;
            int tx = x - 43, ty = y - 37 - lift;
            Shape(Ink, x,y, x-10,y-31, tx,ty, tx+8,ty+15, tx-4,ty+11,
                tx+9,ty+27, tx,ty+25, tx+20,ty+42, x-29,y+5, x-4,y+8);
            for (int i = 0; i < 5; i++)
            {
                int u = tx + (i < 2 ? 0 : (i - 2) * 5), v = ty + i * 10;
                Shape(i % 2 == 0 ? Metal : Deep, x-2,y+4, u,v, u+15,v+10, x-12,y+5);
                Line(i == 0 ? Sun : Edge, u+2,v+2, u+15,v+10, 2);
                Line(Teal, u+10,v+6, x-8,y-2, 2);
            }
            Shape(Brass, x,y, x-13,y-24, tx,ty, x-10,y-30, x+2,y-2);
            Line(Gold, tx,ty, x-10,y-29, 2); Line(Sun, x-11,y-29, x-3,y-9, 2);
            Line(Blue, x-11,y-24, x-6,y-9, 2);
        }
        void Beast()
        {
            dx = reach - recoil; dy = wave + recoil / 2;
            Wing(79, 43);
            Line(Ink, 36, 48, 14, 57, 5); Line(Ink, 14, 57, 8, 44, 5);
            Line(Brass, 36, 48, 15, 58, 3); Line(Gold, 15, 58, 9, 44, 3);
            Shape(Sun, 11,48, 5,42, 6,34, 11,38, 15,31, 14,44);
            Oval(Ink, 53, 51, 30, 16); Oval(Brass, 53, 51, 28, 14);
            Oval(Gold, 55, 48, 26, 11); Oval(Rust, 42, 55, 15, 10);
            int[] paws = { 51, 34, 86, 70 };
            for (int l = 0; l < paws.Length; l++)
            {
                int paw = paws[l];
                int foot = paw + (l == 2 ? reach * 2 : 0), y = 77 - dy - (l == 2 ? reach * 2 : 0);
                int joint = paw + (l < 2 ? -5 : 2), knee = (y + 52)/2;
                string fur = l % 2 == 0 ? Rust : Brass;
                Line(Ink, paw - 5, 50, joint - 5, knee - 5, 11);
                Line(Ink, joint - 5, knee - 5, foot - 6, y - 9, 10);
                Line(fur, paw - 4, 51, joint - 4, knee - 4, 9);
                Line(fur, joint - 4, knee - 4, foot - 5, y - 9, 8);
                Line(Gold, joint + 1, knee - 3, foot, y - 7, 3);
                Box(Deep, foot - 6, y - 8, 11, 4);
                Box(Teal, foot - 5, y - 7, 9, 2);
                Box(Blue, foot, y - 7, 3, 2);
                Box(Deep, foot - 6, y - 5, 16, 7); Box(Gold, foot - 5, y - 4, 11, 5);
                for (int i = 0; i < 3; i++) Line(Sun, foot + 3*i, y-2, foot+2+3*i, y, 2);
            }
            Wing(61, 44);
            // Falcon mask above the layered ruff.
            Shape(Ink, 50,59, 62,29, 66,15, 77,30, 86,18, 89,32, 96,36, 93,51, 82,64, 73,69, 66,61);
            Shape(Edge, 54,58, 65,32, 68,23, 78,32, 87,27, 91,45, 75,66, 73,54);
            Shape(Light, 61,52, 72,27, 84,35, 90,46, 81,54, 79,48, 70,58, 72,46);
            Shape(Gold, 56,38, 66,21, 58,13, 74,23, 84,17, 81,27, 98,37, 82,44, 70,39, 65,43);
            Shape(Brass, 58,13, 74,29, 93,36, 78,36, 70,34, 68,39);
            Shape(Deep, 72,31, 92,36, 84,44, 77,40);
            Line(Flame, 78,36, 86,38, 2); Box(Sun, 83, 37, 2, 3);
            Shape(Rust, 89,39, 100,42, 102,54, 96,50, 84,47);
            Shape(Gold, 89,38, 99,42, 102,51, 96,46, 86,45);
            Line(Sun, 90,39, 98,42, 2);
            Jewel(70, 48);
        }

        void Magister()
        {
            dx = reach / 2 - recoil; dy = wave;
            // A suspended dial with twelve fixed marks and two moving hands.
            Oval(Black, 59, 38, 30, 30); Oval(Gold, 59, 38, 29, 29);
            Oval(Violet, 59, 38, 28, 28); Oval(Black, 59, 38, 24, 24);
            for (int i = 0; i < 12; i++)
            {
                double a = i * Math.PI / 6;
                int x = 59 + (int)Math.Round(26 * Math.Cos(a)), y = 38 + (int)Math.Round(26 * Math.Sin(a));
                if (i % 3 == 0) Oval(Gold,x,y,3,3);
                Box(Sun, x-1,y-1,2,2);
            }
            double angle = turn * Math.PI / 4;
            Line(Pink,59,38,59+(int)(21*Math.Cos(angle)),38+(int)(21*Math.Sin(angle)),2);
            Line(Lilac,59,38,59-(int)(19*Math.Sin(angle)),38+(int)(19*Math.Cos(angle)),2);
            // Split cloak, moving hem and gold lining.
            int trail = 15 - reach / 2 + wave * 2;
            Shape(Ink, 63,29, 75,32, 81,47, 90,75, 69,79, 60,76, 40,80, trail,74, 37,62);
            Shape(Violet, 59,34, 69,49, 49,74, trail+4,73, 40,62);
            Shape(Lilac, 56,42, 41,68, trail+8,72, 44,61);
            Shape(Black, 62,38, 74,36, 88,74, 73,68, 68,75, 47,76);
            Shape(Violet, 65,45, 70,53, 56,72, 49,74);
            Shape(Lilac, 68,49, 77,48, 84,70, 74,64);
            Line(Brass, trail+4,73, 40,77,2); Line(Gold, 40,77, 61,54,2);
            Line(Gold, 69,46, 81,70,2); Line(Sun, 83,71, 87,73,2);
            Line(Rust, 73,39, 88+reach,35-reach,8);
            Line(Lilac, 74,38, 88+reach,35-reach,5);
            Shape(Violet, 51,38, 76,30, 74,49, 65,55, 59,50);
            Shape(Gold, 46,28, 62,34, 78,28, 75,36, 67,46, 55,42);
            Shape(Lilac, 49,31, 67,37, 77,31, 70,42, 58,40);
            // Hood and obsidian mask with an asymmetric crown.
            Oval(Ink,65,26,11,11); Oval(Lilac,65,25,10,10); Oval(Black,68,28,8,8);
            Shape(Ink, 57,28, 52,11, 62,18, 66,5, 71,19, 82,10, 77,27);
            Shape(Brass,58,26, 54,14, 63,21, 66,7, 71,21, 79,15, 76,26);
            Line(Gold,57,20, 67,25,2); Line(Sun,67,25, 76,21,2);
            Shape(Pink,63,20, 66,13, 69,20, 66,24);
            Box(Glow,66,17,1,4); Box(Pink,64,29,5,2); Box(Pink,72,29,3,2);
            Box(Light,67,29,2); Box(Light,73,29);
            Line(Edge,56,26, 52,41,3); Line(Light,57,27, 54,39,2);
            Jewel(67,41);
            Shape(Ink,54,36, 67,44, 79,54, 62,63, 48,50);
            Shape(Lilac,54,38, 67,47, 74,54, 63,60, 50,49);
            Line(Gold,53,42, 67,53,2); Line(Brass,67,53, 61,59,2);
            Box(Glow,69,48,7,5);
            int staff = 94 + reach, center = 20 - reach / 2;
            Box(Ink, staff-2,center,5,74-center); Box(Brass, staff-1,center,3,73-center);
            Box(Sun, staff,center,1,72-center);
            Shape(Gold,staff-10,center-5, staff-5,center+3, staff,center+7,
                staff+10,center-5, staff+7,center+7, staff,center+13, staff-8,center+6);
            Jewel(staff, center);
            Box(Glow,staff,center-9,1,5);
            Box(Ink,staff-3,35-reach,7,6);
            Box(Edge,staff-3,36-reach,6,4);
            Box(Light,staff-2,36-reach,5,2);
        }

        void Swallow()
        {
            dx = reach - recoil; dy = wave;
            // Tail fins, rigging and the luminous gas envelope.
            Shape(Ink, 11,10, 42,19, 54,35, 32,49, 9,51, 19,33);
            Shape(Red, 14,13, 38,21, 36,42, 12,49, 22,33);
            Line(Gold,15,14, 35,21,2); Line(Brass,13,48, 33,41,2);
            Line(Ink, 35,39, 48,66,2); Line(Ink,92,37,83,66,2); Line(Brass,61,41,61,63,2);
            Oval(Ink,64,29,47,21); Oval(Brass,64,29,45,20);
            Oval(Gold,64,27,43,18); Oval(Sun,64,25,41,15); Oval(Light,66,20,31,9);
            Oval(Brass,64,35,40,11); Oval(Teal,65,34,40,9); Oval(Blue,70,32,34,6);
            Box(Ice,44,30,49,3); Box(Light,63,31,18);
            for (int i = -2; i <= 2; i++)
            {
                int x = 64 + i * 15, y = 9 + i*i;
                int side = x + i*2;
                Line(Rust,x,y,side,29,3); Line(Rust,side,29,x,48-i*i,3);
                Line(Gold,x,y,side,29); Line(Gold,side,29,x,47-i*i);
            }
            Line(Brass,23,28,106,28,2); Line(Sun,26,28,103,28);
            Jewel(65,29);
            Box(Ink,50,51,27,15); Box(Brass,52,52,23,11);
            for (int i=0;i<4;i++) Box(Ice,53+i*6,54,4,5);
            Shape(Ink,23,54, 76,59, 112,46, 91,70, 69,77, 40,74);
            Shape(Rust,27,55, 80,60, 109,48, 89,69, 67,75, 42,72);
            Line(Brass,36,62,85,64,5); Line(Gold,26,55,78,59,2);
            Line(Sun,78,59,109,48,2); Line(Gold,42,71,68,74,2);
            Line(Gold,68,74,89,68,2); Line(Brass,89,68,109,48,2);
            for (int i=0;i<6;i++) Box(Ice,46+i*7,63,3,3);
            Shape(Wine,57,57, 29,45, 6,45, 27,55, 20,56, 55,67);
            Shape(Red,53,57, 28,47, 12,46, 33,56, 29,57, 53,65);
            Line(Gold,13,45,29,47,2); Line(Gold,29,47,52,57,2);
            Jewel(54,61);
            Line(Brass,96,56,115,37,3); Line(Sun,96,55,116,35,2);
            Shape(Sun,103,49, 105,36, 111,28, 110,42, 119,41);
        }

        public Tile[] Make(int id, int action, int frame)
        {
            turn = frame;
            wave = new[] { 0,-1,-1,0,0,1,1,0 }[frame];
            reach = action == 1 ? new[] { 0,-2,-3,5,10,9,4,0 }[frame] : 0;
            recoil = action == 2 ? new[] { 0,4,7,5,3,2,1,0 }[frame] : 0;
            gem = id == 2 ? Pink : action == 1 ? Flame : Blue;
            shine = id == 2 ? Glow : action == 1 ? Sun : Ice;
            if (id == 0) Guardian();
            else if (id == 1) Beast();
            else if (id == 2) Magister();
            else Swallow();

            // Combine horizontal runs with adjacent equal runs, skipping all overdraw.
            var tiles = new List<Tile>();
            var above = new int[W];
            for (int y = 0; y < H; y++)
            {
                for (int x = 0; x < W;)
                {
                    string color = map[y, x];
                    if (color == null) { x++; continue; }
                    int start = x++;
                    while (x < W && map[y,x] == color) x++;
                    int index = above[start] - 1;
                    if (index >= 0)
                    {
                        Tile t = tiles[index];
                        if (t.Y + t.H == y && t.W == x - start && t.Color == color)
                        {
                            t.H++;
                            tiles[index] = t;
                            continue;
                        }
                    }
                    tiles.Add(new Tile { X = start, Y = y, W = x-start, H = 1, Color = color });
                    above[start] = tiles.Count;
                }
            }
            return tiles.ToArray();
        }
    }
}
