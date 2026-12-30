using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class TextureFactory
{
    const int Size = 512;
    const string Folder = "Assets/Textures";

    delegate (float height, Color color) Pattern(float u, float v);

    [MenuItem("Elmas Hırsızları/Dokuları Üret")]
    public static void BuildAll()
    {
        ModelLibrary.EnsureFolder(Folder);
        Write("Beton", Concrete, 2f);
        Write("Tugla", Brick, 5f);
        Write("Parke", Parquet, 3f);
        Write("Mermer", Marble, 1.5f);
        Write("BahceTasi", GardenStone, 6f);
        Write("DuvarKagidi", Wallpaper, 1.5f);
        Write("Lambri", Wainscot, 6f);
        Write("Hali", Carpet, 2f);
        Write("Serit", Stripes, 1f);
        WriteSmoke();
        AssetDatabase.Refresh();
    }

    static void WriteSmoke()
    {
        const int size = 128;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = (x + 0.5f) / size, v = (y + 0.5f) / size;
                float edge = Mathf.Clamp01(1f - new Vector2(u - 0.5f, v - 0.5f).magnitude * 2f);
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 1f, edge) * (0.4f + 0.6f * Fbm(u, v, 5, 20))));
            }
        File.WriteAllBytes(Folder + "/Sis.png", texture.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(texture);
    }

    static (float, Color) Concrete(float u, float v)
    {
        float n = Fbm(u, v, 6, 1), fine = Noise(u, v, 90, 2);
        float joint = Mathf.Min(Edge(u * 2f), Edge(v * 2f)) < 0.012f ? 0f : 1f;
        float shade = 0.62f + n * 0.25f + fine * 0.06f;
        return (joint * (0.8f + fine * 0.1f), Gray(shade * (joint > 0f ? 1f : 0.55f)));
    }

    static (float, Color) Brick(float u, float v)
    {
        const int rows = 10, columns = 5;
        float y = v * rows;
        int row = (int)y;
        float x = u * columns + (row % 2) * 0.5f;
        int column = Mathf.FloorToInt(x) % columns;
        bool mortar = Mathf.Min(Edge(x) * 2f, Edge(y)) < 0.07f;
        float tone = 0.72f + Hash(column, row, 3) * 0.3f + (Fbm(u, v, 24, 4) - 0.5f) * 0.25f;
        return mortar ? (0f, Gray(0.42f)) : (0.8f + tone * 0.15f, new Color(0.86f, 0.52f, 0.42f) * tone);
    }

    static (float, Color) Parquet(float u, float v)
    {
        float x = u * 4f, y = v * 4f;
        int cx = (int)x, cy = (int)y;
        bool turned = (cx + cy) % 2 == 0;
        float across = (turned ? x : y) * 4f, along = turned ? y : x;
        int plank = Mathf.FloorToInt(across);
        bool gap = Edge(across) < 0.05f || Edge(along) < 0.012f;
        float tone = 0.75f + Hash(plank, cx + cy * 7, 5) * 0.3f;
        float grain = turned ? Noise2(u, v, 160, 6, 7) : Noise2(u, v, 6, 160, 7);
        return (gap ? 0f : 0.9f, new Color(0.80f, 0.53f, 0.31f) * tone * (0.86f + grain * 0.2f) * (gap ? 0.45f : 1f));
    }

    static (float, Color) Marble(float u, float v)
    {
        float x = u * 2f, y = v * 2f;
        bool dark = ((int)x + (int)y) % 2 == 0;
        float vein = Mathf.Pow(1f - Mathf.Abs(Fbm(u, v, 4, dark ? 8 : 9) * 2f - 1f), 9f);
        bool joint = Mathf.Min(Edge(x), Edge(y)) < 0.008f;
        Color color = dark ? Color.Lerp(new Color(0.10f, 0.17f, 0.18f), new Color(0.42f, 0.55f, 0.52f), vein * 0.7f)
                           : Color.Lerp(new Color(0.88f, 0.84f, 0.76f), new Color(0.58f, 0.54f, 0.48f), vein * 0.6f);
        return (joint ? 0f : 1f, joint ? color * 0.5f : color);
    }

    static (float, Color) GardenStone(float u, float v)
    {
        const int cells = 7;
        float best = 9f, second = 9f, id = 0f;
        for (int i = -1; i <= 1; i++)
            for (int j = -1; j <= 1; j++)
            {
                int cx = Mathf.FloorToInt(u * cells) + i, cy = Mathf.FloorToInt(v * cells) + j;
                int wx = Wrap(cx, cells), wy = Wrap(cy, cells);
                float dx = cx + 0.15f + 0.7f * Hash(wx, wy, 10) - u * cells, dy = cy + 0.15f + 0.7f * Hash(wx, wy, 11) - v * cells;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d < best) { second = best; best = d; id = Hash(wx, wy, 12); }
                else if (d < second) second = d;
            }
        float gap = Mathf.Clamp01((second - best) * 5f);
        float n = Fbm(u, v, 12, 13);
        Color stone = new Color(0.66f, 0.62f, 0.55f) * (0.75f + id * 0.35f) * (0.85f + n * 0.3f);
        Color moss = new Color(0.22f, 0.38f, 0.17f) * (0.7f + n * 0.7f);
        return (gap * (0.85f + n * 0.15f), Color.Lerp(moss, stone, Mathf.SmoothStep(0f, 1f, gap * 1.3f)));
    }

    static (float, Color) Wallpaper(float u, float v)
    {
        float stripe = Mathf.Repeat(u * 4f, 1f) < 0.5f ? 0.86f : 0.95f;
        float x = Mathf.Repeat(u * 4f + (Mathf.Repeat(v * 3f, 2f) < 1f ? 0f : 0.5f), 1f) - 0.5f, y = Mathf.Repeat(v * 3f, 1f) - 0.5f;
        float diamond = Mathf.Abs(x) * 1.5f + Mathf.Abs(y);
        bool motif = diamond < 0.3f && diamond > 0.2f || diamond < 0.09f;
        return (motif ? 1f : 0.6f, Gray(motif ? 1.12f : stripe));
    }

    static (float, Color) Wainscot(float u, float v)
    {
        float ex = Edge(u * 2f), ey = Edge(v);
        float frame = Mathf.Min(ex, ey);
        float height = frame < 0.1f ? 1f : frame < 0.15f ? 1f - (frame - 0.1f) * 16f : frame < 0.2f ? 0.2f + (frame - 0.15f) * 10f : 0.7f;
        float grain = Noise2(u, v, 120, 5, 14);
        return (height, new Color(0.62f, 0.40f, 0.26f) * (0.8f + grain * 0.25f) * (0.75f + height * 0.25f));
    }

    static (float, Color) Carpet(float u, float v)
    {
        float weave = 0.5f + 0.25f * Mathf.Sin(u * Mathf.PI * 2f * 64f) + 0.25f * Mathf.Sin(v * Mathf.PI * 2f * 64f);
        float border = Edge(u);
        bool gold = border > 0.06f && border < 0.10f || border > 0.12f && border < 0.13f;
        float x = Mathf.Abs(u - 0.5f), y = Mathf.Abs(Mathf.Repeat(v * 2f, 1f) - 0.5f);
        bool motif = x * 2f + y < 0.36f && x * 2f + y > 0.28f;
        Color color = gold || motif ? new Color(0.86f, 0.64f, 0.28f) : new Color(0.55f, 0.09f, 0.12f);
        return (weave, color * (0.8f + weave * 0.25f));
    }

    static (float, Color) Stripes(float u, float v)
    {
        bool yellow = Mathf.Repeat((u + v) * 2f, 1f) < 0.5f;
        float wear = Fbm(u, v, 10, 15);
        return (0.5f, (yellow ? new Color(0.98f, 0.72f, 0.12f) : new Color(0.10f, 0.10f, 0.12f)) * (0.75f + wear * 0.4f));
    }

    static void Write(string name, Pattern pattern, float bump)
    {
        var heights = new float[Size, Size];
        var colors = new Color[Size * Size];
        for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
            {
                var (height, color) = pattern((x + 0.5f) / Size, (y + 0.5f) / Size);
                heights[x, y] = height;
                color.a = 1f;
                colors[y * Size + x] = color;
            }

        var normals = new Color[Size * Size];
        for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
            {
                float dx = heights[Wrap(x - 1, Size), y] - heights[Wrap(x + 1, Size), y];
                float dy = heights[x, Wrap(y - 1, Size)] - heights[x, Wrap(y + 1, Size)];
                Vector3 n = new Vector3(dx * bump, dy * bump, 2f).normalized;
                normals[y * Size + x] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f);
            }
        Save($"{Folder}/{name}_Renk.png", colors);
        Save($"{Folder}/{name}_Normal.png", normals);
    }

    static void Save(string path, Color[] pixels)
    {
        var texture = new Texture2D(Size, Size, TextureFormat.RGB24, false);
        texture.SetPixels(pixels);
        File.WriteAllBytes(path, texture.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(texture);
    }

    static Color Gray(float value) => new Color(value, value, value);
    static float Edge(float x) { x = Mathf.Repeat(x, 1f); return Mathf.Min(x, 1f - x); }
    static int Wrap(int x, int n) => (x % n + n) % n;

    static float Hash(int x, int y, int seed)
    {
        unchecked
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177);
            h = (h ^ (h >> 13)) * 1274126177;
            return ((h ^ (h >> 16)) & 0xFFFFFF) / (float)0xFFFFFF;
        }
    }

    static float Noise(float u, float v, int cells, int seed) => Noise2(u, v, cells, cells, seed);

    static float Noise2(float u, float v, int cellsX, int cellsY, int seed)
    {
        float x = u * cellsX, y = v * cellsY;
        int ix = Mathf.FloorToInt(x), iy = Mathf.FloorToInt(y);
        float fx = Mathf.SmoothStep(0f, 1f, x - ix), fy = Mathf.SmoothStep(0f, 1f, y - iy);
        float At(int i, int j) => Hash(Wrap(ix + i, cellsX), Wrap(iy + j, cellsY), seed);
        return Mathf.Lerp(Mathf.Lerp(At(0, 0), At(1, 0), fx), Mathf.Lerp(At(0, 1), At(1, 1), fx), fy);
    }

    static float Fbm(float u, float v, int cells, int seed)
    {
        float sum = 0f, amplitude = 0.5f;
        for (int i = 0; i < 4; i++, cells *= 2, amplitude *= 0.5f) sum += Noise(u, v, cells, seed + i * 31) * amplitude;
        return sum / 0.9375f;
    }
}
