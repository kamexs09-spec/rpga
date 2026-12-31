using System;
using System.Collections.Generic;

sealed class SpriteTests : ArtCanvas
{
    readonly HashSet<string> palette = new HashSet<string>();
    bool active;
    int completed, count;
    public override void BeginActor(float x, float y)
    {
        if (active) throw new Exception("Nested actor");
        active = true;
        palette.Clear();
        count = 0;
    }
    public override void Rect(float x, float y, float w, float h, string color)
    {
        if (!active || !(w > 0 && h > 0) || float.IsNaN(x+y) || float.IsInfinity(x+y))
            throw new Exception("Invalid sprite geometry");
        if (color == null || color.Length != 7 || color[0] != '#')
            throw new Exception("Unexpected sprite color " + color);
        Convert.ToInt32(color.Substring(1),16);
        palette.Add(color);
        count++;
    }
    public override void EndActor()
    {
        if (!active || count < 10 || palette.Count < 4) throw new Exception("Missing sprite detail");
        active = false;
        completed++;
    }
    public override void Text(string text,float x,float y,float w,float h,int size,string color,int align,bool bold,bool serif) { throw new NotSupportedException(); }
    public override void Image(string asset,float x,float y,float w,float h) { throw new NotSupportedException(); }
    public override void Line(float x,float y,float x2,float y2,float w,string color) { throw new NotSupportedException(); }

    static void Main()
    {
        var canvas = new SpriteTests();
        for (int run=0; run<2; run++)
        for (int frame=0; frame<8; frame++)
        {
            foreach (var pose in new[] {"idle","attack","cast","hit","down","walk"})
                for (int hero=0; hero<9; hero++)
                    Actors.Draw(canvas,hero,800,450,2.9f,pose,frame/8f);
            foreach (var pose in new[] {"idle","attack","hit"})
                for (int enemy=0; enemy<3; enemy++)
                    EnemyArt.Draw(canvas,enemy,300,485,3.15f,pose,frame/8f);
        }
        if (canvas.active || canvas.completed != 1008) throw new Exception("Actor boundaries missing");
        Console.WriteLine("Sprite frames and cache replay OK: " + canvas.completed);
    }
}
