
using BepInEx;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace CaseCrackerReplaceFontsPlugin;

[BepInPlugin(
    MyPluginInfo.PLUGIN_GUID,
    MyPluginInfo.PLUGIN_NAME,
    MyPluginInfo.PLUGIN_VERSION
)]
public class Plugin : BaseUnityPlugin
{
    private const int FontSize = 35;
    private const string ConfigFileName = "CaseCrackerReplaceFontsPlugin.cfg";

    private readonly Dictionary<string, Font> replacementFonts =
        new Dictionary<string, Font>(StringComparer.Ordinal);

    private readonly Dictionary<string, Font> fontMappings =
        new Dictionary<string, Font>(StringComparer.Ordinal);

    private void Awake()
    {
        Logger.LogInfo("Plugin started!");

        LoadFontMappings();

        if (fontMappings.Count == 0)
        {
            Logger.LogWarning("No valid font mappings found.");
            return;
        }

        StartCoroutine(ReplaceFonts());
    }

    private void LoadFontMappings()
    {
        string configPath = Path.Combine(
            Paths.ConfigPath,
            ConfigFileName
        );

        if (!File.Exists(configPath))
        {
            File.WriteAllLines(
                configPath,
                new[]
                {
                    "[Font Replacements]",
                    "",
                    "# 通常のUI文字",
                    "NotoSansHans-Medium = Meiryo",
                    "",
                    "# 見出しなど",
                    "SourceHanSerifCN-Heavy = Meiryo Bold",
                    "",
                    "# ロゴなど",
                    "SourceHanSerifCN-SemiBold = Meiryo Bold"
                }
            );
        }

        bool inFontSection = false;

        foreach (string line in File.ReadAllLines(configPath))
        {
            string entry = line.Trim();

            if (string.IsNullOrEmpty(entry))
                continue;

            if (entry.StartsWith("#") || entry.StartsWith(";"))
                continue;

            if (entry.StartsWith("[") && entry.EndsWith("]"))
            {
                inFontSection = entry.Equals(
                    "[Font Replacements]",
                    StringComparison.OrdinalIgnoreCase
                );

                continue;
            }

            if (!inFontSection)
                continue;

            int separator = entry.IndexOf('=');

            if (separator <= 0 || separator >= entry.Length - 1)
                continue;

            string sourceFont = entry.Substring(0, separator).Trim();
            string targetFont = entry.Substring(separator + 1).Trim();

            if (string.IsNullOrEmpty(sourceFont) ||
                string.IsNullOrEmpty(targetFont))
                continue;

            Font replacementFont;

            if (!replacementFonts.TryGetValue(
                targetFont,
                out replacementFont))
            {
                replacementFont = Font.CreateDynamicFontFromOSFont(
                    targetFont,
                    FontSize
                );

                if (replacementFont == null)
                {
                    Logger.LogWarning(
                        $"Failed to load OS font: {targetFont}"
                    );
                    continue;
                }

                replacementFonts[targetFont] = replacementFont;
            }

            fontMappings[sourceFont] = replacementFont;
        }
    }

    private IEnumerator ReplaceFonts()
    {
        while (true)
        {
            Text[] texts = Resources.FindObjectsOfTypeAll<Text>();

            foreach (Text text in texts)
            {
                if (text == null || text.font == null)
                    continue;

                if (fontMappings.TryGetValue(
                    text.font.name,
                    out Font replacementFont))
                {
                    text.font = replacementFont;
                }
            }

            yield return new WaitForSeconds(1f);
        }
    }
}
