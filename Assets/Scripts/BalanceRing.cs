
using UnityEngine;
using UnityEngine.UI;

public class BalanceRing : MaskableGraphic
{
    [Header("Ring Appearance")]
    [SerializeField] private float thickness = 5f;
    [SerializeField] private int segments = 120;

    private float rotation;

    private void Update()
    {
        // Slowly rotate the decorative outer ring.
        rotation += Time.deltaTime * 12f;
        rotation %= 360f;

        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        float radius = Mathf.Min(
            rectTransform.rect.width,
            rectTransform.rect.height
        ) * 0.5f - 10f;

        Color purple = new Color32(149, 113, 218, 180);
        Color gold = new Color32(255, 206, 119, 255);
        Color glow = new Color32(255, 206, 119, 25);
        Color background = new Color32(25, 15, 47, 220);

        // Dark circular background.
        DrawArc(vh, radius, radius,
            0f, 360f, background);

        // Rotating decorative outer segments.
        for (int i = 0; i < 60; i++)
        {
            float angle = i * 6f + rotation;

            DrawArc(vh, radius, 2.5f,
                angle, angle + 2f, purple);
        }

        // Soft glow behind the golden arc.
        DrawArc(vh, radius - 18f,
            thickness + 14f, -55f, 235f, glow);

        // Main golden arc.
        DrawArc(vh, radius - 23f,
            thickness, -55f, 235f, gold);

        // Small decorative bottom line.
        DrawArc(vh, radius - 23f,
            2f, 255f, 285f, purple);
    }

    private void DrawArc(
        VertexHelper vh,
        float radius,
        float width,
        float startAngle,
        float endAngle,
        Color arcColor)
    {
        int steps = Mathf.Max(1, Mathf.CeilToInt(
            segments * (endAngle - startAngle) / 360f
        ));

        Vector2 center = rectTransform.rect.center;

        for (int i = 0; i < steps; i++)
        {
            float a = Mathf.Lerp(
                startAngle, endAngle,
                (float)i / steps
            ) * Mathf.Deg2Rad;

            float b = Mathf.Lerp(
                startAngle, endAngle,
                (float)(i + 1) / steps
            ) * Mathf.Deg2Rad;

            Vector2 dirA = new Vector2(
                Mathf.Cos(a), Mathf.Sin(a)
            );

            Vector2 dirB = new Vector2(
                Mathf.Cos(b), Mathf.Sin(b)
            );

            int index = vh.currentVertCount;

            vh.AddVert(center + dirA * radius,
                arcColor, Vector2.zero);

            vh.AddVert(center + dirB * radius,
                arcColor, Vector2.zero);

            vh.AddVert(center + dirB * (radius - width),
                arcColor, Vector2.zero);

            vh.AddVert(center + dirA * (radius - width),
                arcColor, Vector2.zero);

            vh.AddTriangle(index, index + 2, index + 1);
            vh.AddTriangle(index, index + 3, index + 2);
        }
    }
}
