using System;

// Coordinates are in a 1280 x 720 stage, independent of the host's window size.
public abstract class ArtCanvas
{
    public virtual void BeginActor(float x, float y) {}
    public virtual void EndActor() {}
    public abstract void Rect(float x, float y, float w, float h, string color);
    public abstract void Image(string asset, float x, float y, float w, float h);
    public abstract void Text(string label, float x, float y, float w, float h,
        int size, string color, int align = 0, bool bold = false, bool serif = false);
    public abstract void Line(float x, float y, float x2, float y2, float width, string color);

    public void Frame(float x, float y, float w, float h, string color, float thickness = 1) {
        Rect(x,y,w,thickness,color);
        Rect(x,y+h-thickness,w,thickness,color);
        Rect(x,y,thickness,h,color);
        Rect(x+w-thickness,y,thickness,h,color);
    }

    public void Diamond(float x,float y,int radius,string color) {
        for(int i=1-radius;i<radius;i++) {
            int k=radius-Math.Abs(i);
            Rect(x-k,y+i,k*2,1,color);
        }
    }

    public void Ring(float x,float y,float radius,float ratio,string color,float width=1) {
        float px=x+radius, py=y;
        for(int i=1;i<=64;i++) {
            double a = Math.PI * i / 32;
            float nx=x+radius*(float)Math.Cos(a), ny=y+radius*ratio*(float)Math.Sin(a);
            Line(px,py,nx,ny,width,color);
            px=nx; py=ny;
        }
    }

    public void Shadow(float x,float y,float w,float h) {
        for(int i=0;i<7;i++) {
            float r = w*(float)Math.Sqrt(1 - Math.Pow((i-3)/3.5,2));
            Rect(x-r, y+(i-3)*h/7, r*2, h/7+.2f, "#01071888");
        }
    }
}
