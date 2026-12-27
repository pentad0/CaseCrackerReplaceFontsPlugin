
using BepInEx;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Globalization;

namespace CaseCrackerReplaceFontsPlugin;

[BepInPlugin(
    MyPluginInfo.PLUGIN_GUID,
    MyPluginInfo.PLUGIN_NAME,
    MyPluginInfo.PLUGIN_VERSION
)]
public class Plugin : BaseUnityPlugin
{
    private const int FontSize = 35;
    private const float DefaultMonitorInterval = 0.1f;
    private const string ConfigFileName = "CaseCrackerReplaceFontsPlugin.cfg";

    private float monitorInterval = DefaultMonitorInterval;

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
                    "# フォント監視間隔（秒）",
                    "MonitorInterval = 0.1",
                    "",
                    "# 通常のUI文字",
                    "NotoSansHans-Medium = Yu Gothic Bold",
                    "",
                    "# 見出しなど",
                    "SourceHanSerifCN-Heavy = Yu Gothic Bold",
                    "",
                    "# ロゴなど",
                    "SourceHanSerifCN-SemiBold = Yu Gothic Bold",
                    "",
                    "# テキストボックスなど",
                    "LegacyRuntime = Yu Gothic Bold"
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

            if (sourceFont.Equals(
                "MonitorInterval",
                StringComparison.OrdinalIgnoreCase))
            {
                if (float.TryParse(
                    targetFont,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out float interval) &&
                    interval > 0f &&
                    !float.IsInfinity(interval) &&
                    !float.IsNaN(interval))
                {
                    monitorInterval = interval;
                }
                else
                {
                    Logger.LogWarning(
                        $"Invalid MonitorInterval: {targetFont}. Using default: {DefaultMonitorInterval}"
                    );
                }

                continue;
            }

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

        Logger.LogInfo(
            $"Font monitor interval: {monitorInterval} seconds"
        );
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

            yield return new WaitForSeconds(monitorInterval);
        }
    }
}
