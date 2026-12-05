using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

/// <summary>
/// Tạo và cache TMP_FontAsset hỗ trợ đầy đủ tiếng Việt có dấu (DynamicOS từ Windows/Android hoặc từ Font TTF dự án)
/// để chữ tiếng Việt hiển thị đồng nhất, sắc nét và không bị trộn font lỗi ô vuông.
/// </summary>
public static class RuntimeFontHelper
{
    private static TMP_FontAsset cachedUnicodeFont;

    private struct FontChoice
    {
        public readonly string Family;
        public readonly string Style;
        public FontChoice(string family, string style)
        {
            Family = family;
            Style = style;
        }
    }

    private static readonly FontChoice[] PreferredOsChoices =
    {
        new FontChoice("Segoe UI", "Bold"),
        new FontChoice("Segoe UI", "Semibold"),
        new FontChoice("Segoe UI", "Regular"),
        new FontChoice("Roboto", "Bold"),
        new FontChoice("Roboto", "Regular"),
        new FontChoice("Noto Sans", "Bold"),
        new FontChoice("Noto Sans", "Regular"),
        new FontChoice("Arial", "Bold"),
        new FontChoice("Arial", "Regular"),
        new FontChoice("Tahoma", "Bold"),
        new FontChoice("Tahoma", "Regular")
    };

    private static readonly string[] PreferredFileTokens =
    {
        "segoeuib",
        "segoeui",
        "roboto-bold",
        "roboto-regular",
        "notosans-bold",
        "notosans-regular",
        "arialbd",
        "arial",
        "tahomabd",
        "tahoma"
    };

    public static TMP_FontAsset GetUnicodeTmpFont(Font bundledFallbackFont = null)
    {
        if (cachedUnicodeFont != null) return cachedUnicodeFont;

        cachedUnicodeFont = TryCreateFromOsFamily();
        if (cachedUnicodeFont == null)
        {
            cachedUnicodeFont = TryCreateFromOsFilePath();
        }
        if (cachedUnicodeFont == null && bundledFallbackFont != null)
        {
            cachedUnicodeFont = TMP_FontAsset.CreateFontAsset(
                bundledFallbackFont, 72, 7, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
        }

        if (cachedUnicodeFont != null)
        {
            cachedUnicodeFont.name = "RuntimeVietnameseUnicodeSDF";
        }
        return cachedUnicodeFont;
    }

    public static void RegisterVietnameseFallback(TMP_FontAsset primaryFont, Font bundledFallbackFont = null)
    {
        if (primaryFont == null) return;
        TMP_FontAsset unicode = GetUnicodeTmpFont(bundledFallbackFont);
        if (unicode == null || unicode == primaryFont) return;

        if (primaryFont.fallbackFontAssetTable == null)
        {
            primaryFont.fallbackFontAssetTable = new List<TMP_FontAsset>();
        }
        if (!primaryFont.fallbackFontAssetTable.Contains(unicode))
        {
            primaryFont.fallbackFontAssetTable.Add(unicode);
        }
    }

    private static TMP_FontAsset TryCreateFromOsFamily()
    {
        for (int i = 0; i < PreferredOsChoices.Length; i++)
        {
            FontChoice choice = PreferredOsChoices[i];
            TMP_FontAsset asset = TMP_FontAsset.CreateFontAsset(choice.Family, choice.Style, 72);
            if (asset != null)
            {
                return asset;
            }
        }
        return null;
    }

    private static TMP_FontAsset TryCreateFromOsFilePath()
    {
        string[] paths = Font.GetPathsToOSFonts();
        if (paths == null || paths.Length == 0) return null;

        for (int t = 0; t < PreferredFileTokens.Length; t++)
        {
            string token = PreferredFileTokens[t];
            for (int i = 0; i < paths.Length; i++)
            {
                string path = paths[i];
                if (string.IsNullOrEmpty(path)) continue;
                string fileName = Path.GetFileNameWithoutExtension(path);
                if (fileName.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    TMP_FontAsset asset = TMP_FontAsset.CreateFontAsset(
                        path, 0, 72, 7, GlyphRenderMode.SDFAA, 1024, 1024);
                    if (asset != null)
                    {
                        return asset;
                    }
                }
            }
        }
        return null;
    }
}
