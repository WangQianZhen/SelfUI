using UnityEngine;
using UnityEngine.UI;

// Fixed Chinese status label, drawn as vector strokes without a font dependency.
[ExecuteAlways]
public class S4ChineseFont : MaskableGraphic
{
    // Each group is a glyph on a 16 x 16 grid, y measured downwards.
    private static readonly float[][] Strokes = {
        new float[] {3,5,13,5, 1,8,15,8, 8,1,8,15, 8,8,2,14, 8,8,14,14},
        new float[] {2,3,2,11, 2,11,6,9, 6,1,6,15, 10,1,8,6, 9,5,15,5, 13,5,12,10, 12,10,8,15, 9,7,12,11, 12,11,15,15},
        new float[] {1,3,15,3, 5,1,5,5, 11,1,11,5, 3,6,2,13, 2,13,1,15, 3,6,14,6, 5,8,5,14, 5,8,10,8, 5,10,9,10, 9,10,9,12, 9,12,5,12, 5,14,10,14, 11,5,12,12, 12,12,15,15, 14,10,11,14, 11,14,9,15, 14,7,15,8}
    };
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Rect r = rectTransform.rect;
        float s = Mathf.Min(1f, Mathf.Min(r.width / 52f, r.height / 16f));
        if (s <= 0) return;
        for (int i = 0; i < 2; i++)
        {
            float[] lines = Strokes[i];
            for (int j = 0; j < lines.Length; j += 4)
            {
                Vector2 a = r.center + new Vector2((i * 18 + lines[j] - 26) * s, (8 - lines[j+1]) * s);
                Vector2 b = r.center + new Vector2((i * 18 + lines[j+2] - 26) * s, (8 - lines[j+3]) * s);
                Vector2 v = b-a;
                Vector2 n = new Vector2(-v.y,v.x).normalized * (.65f*s);
                int k = vh.currentVertCount;
                vh.AddVert(a+n,color,Vector2.zero); vh.AddVert(b+n,color,Vector2.zero);
                vh.AddVert(b-n,color,Vector2.zero); vh.AddVert(a-n,color,Vector2.zero);
                vh.AddTriangle(k,k+1,k+2); vh.AddTriangle(k,k+2,k+3);
            }
        }
        // Rasterized from the supplied Huninn glyph, rather than hand-drawn strokes.
        string[] glyph = { "0000000001100000001110000000000000",
            "0000000001100000001110000000000000",
            "0111111111111111111111111111100000",
            "0111111111111111111111111111100000",
            "0000000001100000001110000100000000",
            "0000000001100000001110001100000000",
            "0000000000000000001100011000000000",
            "0000000000000000001100011000000000",
            "1100011111111111111111111100000000",
            "1100111111111111111111111100000000",
            "1100111000000000001100000000000000",
            "1110110000000000001100000000000000",
            "1111110011111111111110000100000000",
            "0111110011111111101100011100000000",
            "0001100110001100001100011100000000",
            "1111100111111111001100011000000000",
            "1111100111111111101100111000000000",
            "1101100110000001100110111000000000",
            "1101100110000001100110110000000000",
            "1101100110000001100111110000000000",
            "1101100111111111100111100000000000",
            "1101100111111111100011100110000000",
            "1100110011000110000001100110000000",
            "1100111111111000111100110000000000",
            "1100011111111111111110110000000000",
            "1110000111111111100111110000000000",
            "1110000000000001111000011110000000",
            "0100000000000000110000001100000000" };
        float pixel = s * 16f / glyph.Length;
        for (int y = 0; y < glyph.Length; y++)
        for (int x = 0; x < glyph[y].Length; x++)
        {
            if (glyph[y][x] != '1') continue;
            Vector2 a = r.center + new Vector2(10*s + x*pixel, 8*s-y*pixel);
            int k = vh.currentVertCount;
            vh.AddVert(a,color,Vector2.zero);
            vh.AddVert(a+new Vector2(pixel,0),color,Vector2.zero);
            vh.AddVert(a+new Vector2(pixel,-pixel),color,Vector2.zero);
            vh.AddVert(a+new Vector2(0,-pixel),color,Vector2.zero);
            vh.AddTriangle(k,k+1,k+2); vh.AddTriangle(k,k+2,k+3);
        }
    }
}
