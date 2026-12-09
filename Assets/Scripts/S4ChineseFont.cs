using UnityEngine;
using UnityEngine.UI;

// Temporary three-square status placeholder.
[ExecuteAlways]
public class S4ChineseFont : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Rect r = rectTransform.rect;
        float s = Mathf.Min(1f, Mathf.Min(r.width / 52f, r.height / 16f));
        if (s <= 0) return;
        for (int i = 0; i < 3; i++)
        {
            Vector2 p = r.center + new Vector2((i-1)*18*s, 0);
            float h = 6*s, t = 1.3f*s;
            Quad(vh,p.x-h,p.y-h,2*h,t);
            Quad(vh,p.x-h,p.y+h-t,2*h,t);
            Quad(vh,p.x-h,p.y-h+t,t,2*h-2*t);
            Quad(vh,p.x+h-t,p.y-h+t,t,2*h-2*t);
        }
    }
    private void Quad(VertexHelper vh,float x,float y,float w,float h)
    {
        int k=vh.currentVertCount;
        vh.AddVert(new Vector3(x,y),color,Vector2.zero);
        vh.AddVert(new Vector3(x,y+h),color,Vector2.zero);
        vh.AddVert(new Vector3(x+w,y+h),color,Vector2.zero);
        vh.AddVert(new Vector3(x+w,y),color,Vector2.zero);
        vh.AddTriangle(k,k+1,k+2); vh.AddTriangle(k,k+2,k+3);
    }
}
