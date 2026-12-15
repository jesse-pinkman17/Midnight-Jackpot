
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class HexagonalPanel : MaskableGraphic
{
    [Header("Panel Appearance")]
    [SerializeField] private float cornerSize = 30f;
    [SerializeField] private float borderWidth = 3f;

    [SerializeField]
    private Color panelColor =
        new Color32(32, 20, 58, 255);

    [SerializeField]
    private Color borderColor =
        new Color32(157, 120, 213, 255);

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        Rect rect = rectTransform.rect;

        DrawShape(vh, rect, cornerSize, borderColor);

        // Draw a smaller shape to create the border.
        Rect innerRect = new Rect(
            rect.x + borderWidth,
            rect.y + borderWidth,
            rect.width - borderWidth * 2,
            rect.height - borderWidth * 2
        );

        DrawShape(
            vh,
            innerRect,
            Mathf.Max(0, cornerSize - borderWidth),
            panelColor
        );
    }

    private void DrawShape(
        VertexHelper vh,
        Rect r,
        float corner,
        Color shapeColor)
    {
        corner = Mathf.Clamp(
            corner, 0,
            Mathf.Min(r.width, r.height) / 2f
        );

        Vector2[] points =
        {
            new Vector2(r.xMin + corner, r.yMax),
            new Vector2(r.xMax - corner, r.yMax),
            new Vector2(r.xMax, r.yMax - corner),
            new Vector2(r.xMax, r.yMin + corner),
            new Vector2(r.xMax - corner, r.yMin),
            new Vector2(r.xMin + corner, r.yMin),
            new Vector2(r.xMin, r.yMin + corner),
            new Vector2(r.xMin, r.yMax - corner)
        };

        int index = vh.currentVertCount;

        vh.AddVert(r.center, shapeColor, Vector2.zero);

        foreach (Vector2 point in points)
        {
            vh.AddVert(point, shapeColor, Vector2.zero);
        }

        for (int i = 0; i < points.Length; i++)
        {
            vh.AddTriangle(
                index,
                index + 1 + i,
                index + 1 + (i + 1) % points.Length
            );
        }
    }
}
