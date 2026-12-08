using UnityEngine;

/// <summary>
/// Tạo và cache các sprite pixel-art / hình khối UI dùng chung (Trái Đất pixel xoay, hào quang, vòng sáng, khung bo)
/// để dùng đồng nhất giữa Main Menu và Ending Cutscene mà không trùng lặp code.
/// </summary>
public static class ProceduralArtHelper
{
    public static Sprite CreateSquareSprite()
    {
        Texture2D sq = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        for (int y = 0; y < 4; y++)
        {
            for (int x = 0; x < 4; x++) sq.SetPixel(x, y, Color.white);
        }
        sq.Apply();
        return Sprite.Create(sq, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
    }

    public static Sprite CreateDiskSprite(int size = 32)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float half = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(half, half)) / half;
                float a = d <= 1f ? Mathf.Pow(1f - d, 1.5f) : 0f;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    public static Sprite CreateRingSprite(int size = 64)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float half = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(half, half)) / half;
                float a = Mathf.Exp(-Mathf.Pow((d - 0.9f) / 0.07f, 2f));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(a)));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    public static Sprite CreateBeamSprite()
    {
        Texture2D col = new Texture2D(32, 64, TextureFormat.RGBA32, false);
        for (int y = 0; y < 64; y++)
        {
            float ny = y / 63f;
            float v = Mathf.SmoothStep(0f, 0.08f, ny);
            for (int x = 0; x < 32; x++)
            {
                float nx = (x / 31f) * 2f - 1f;
                float h = Mathf.Pow(Mathf.Clamp01(1f - Mathf.Abs(nx)), 1.7f);
                col.SetPixel(x, y, new Color(1f, 1f, 1f, h * v));
            }
        }
        col.Apply();
        return Sprite.Create(col, new Rect(0, 0, 32, 64), new Vector2(0.5f, 0.5f), 32f);
    }

    public static Sprite CreatePixelCardSprite(int width = 32, int height = 32, int borderPx = 2)
    {
        return CreatePixelCardSprite(
            width,
            height,
            borderPx,
            new Color(0.55f, 0.85f, 1f, 0.85f),
            new Color(0.05f, 0.09f, 0.20f, 0.88f),
            false);
    }

    public static Sprite CreatePixelCardSprite(int width, int height, int borderPx, Color borderCol, Color innerCol, bool bevelTop = false)
    {
        Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;

        Color topBevelCol = Color.Lerp(innerCol, Color.white, 0.24f);
        topBevelCol.a = innerCol.a;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                bool corner = (x == 0 || x == width - 1) && (y == 0 || y == height - 1);
                if (corner)
                {
                    tex.SetPixel(x, y, Color.clear);
                    continue;
                }

                bool isBorder = x < borderPx || x >= width - borderPx || y < borderPx || y >= height - borderPx;
                if (isBorder)
                {
                    tex.SetPixel(x, y, borderCol);
                }
                else if (bevelTop && y >= height - borderPx - 1)
                {
                    tex.SetPixel(x, y, topBevelCol);
                }
                else
                {
                    tex.SetPixel(x, y, innerCol);
                }
            }
        }
        tex.Apply();
        Vector4 border = new Vector4(borderPx, borderPx, borderPx, borderPx);
        return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), width, 0, SpriteMeshType.FullRect, border);
    }

    public static Sprite[] CreatePixelEarthFrames(int frameCount = 16, int size = 40)
    {
        Sprite[] frames = new Sprite[frameCount];
        for (int f = 0; f < frameCount; f++)
        {
            frames[f] = CreatePixelEarthFrame(size, (f / (float)frameCount) * Mathf.PI * 2f);
        }
        return frames;
    }

    private static Sprite CreatePixelEarthFrame(int size, float lonOffset)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;

        float half = (size - 1) * 0.5f;
        float radius = half - 1.5f;

        Color deepOcean = new Color(0.11f, 0.36f, 0.78f, 1f);
        Color brightOcean = new Color(0.20f, 0.62f, 0.94f, 1f);
        Color lushLand = new Color(0.22f, 0.76f, 0.38f, 1f);
        Color lightLand = new Color(0.42f, 0.88f, 0.44f, 1f);
        Color desertLand = new Color(0.84f, 0.76f, 0.38f, 1f);
        Color iceCap = new Color(0.92f, 0.98f, 1f, 1f);
        Color cloudWhite = new Color(0.98f, 0.99f, 1f, 1f);
        Color rimGlow = new Color(0.45f, 0.92f, 1f, 0.92f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - half) / radius;
                float dy = (y - half) / radius;
                float r2 = dx * dx + dy * dy;

                if (r2 > 1.08f)
                {
                    tex.SetPixel(x, y, Color.clear);
                    continue;
                }
                if (r2 > 0.96f)
                {
                    tex.SetPixel(x, y, rimGlow);
                    continue;
                }

                float z = Mathf.Sqrt(Mathf.Max(0f, 1f - r2));
                float lon = Mathf.Atan2(dx, z) + lonOffset;
                float lat = Mathf.Asin(Mathf.Clamp(dy, -1f, 1f));
                float sun = Mathf.Clamp01(0.48f + (-dx * 0.32f + dy * 0.28f + z * 0.62f) * 0.55f);

                Color baseCol;
                if (Mathf.Abs(dy) > 0.80f + 0.05f * Mathf.Sin(lon * 4f))
                {
                    baseCol = iceCap;
                }
                else
                {
                    float continent = Mathf.Sin(lon * 2.0f + 0.4f) * Mathf.Cos(lat * 2.2f)
                        + 0.48f * Mathf.Cos(lon * 3.0f - lat * 1.8f)
                        + 0.25f * Mathf.Sin(lon * 5.0f + lat * 3.0f);

                    if (continent > 0.26f)
                    {
                        baseCol = (Mathf.Abs(lat) < 0.35f && continent > 0.58f)
                            ? desertLand
                            : (continent > 0.62f ? lightLand : lushLand);
                    }
                    else
                    {
                        baseCol = continent > 0.05f ? brightOcean : deepOcean;
                    }

                    float cloud = Mathf.Sin(lon * 3.0f + lonOffset * 0.5f + lat * 4.0f) * Mathf.Cos(lat * 5.0f - lon * 2.0f);
                    if (cloud > 0.52f)
                    {
                        baseCol = Color.Lerp(baseCol, cloudWhite, 0.82f);
                    }
                }

                baseCol.r *= sun;
                baseCol.g *= sun;
                baseCol.b *= Mathf.Lerp(sun, 1f, 0.12f);
                baseCol.a = 1f;
                tex.SetPixel(x, y, baseCol);
            }
        }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}
