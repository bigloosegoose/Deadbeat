using System.Globalization;
using System.Collections.Generic;
using UnityEngine;
public static class OsuParser
{
    public static BeatmapData Parse(string text)
    {
        var map = new BeatmapData();
        string section = "";

        foreach (string raw in text.Split('\n')) //foreach line
        {
            string line = raw.Trim();
            if (line.Length == 0 || line.StartsWith("//")) continue;
            if (line[0] == '[') { section = line; continue; }

            switch (section)
            {
                case "[General]":      ParseGeneral(line, map);    break;
                case "[Editor]":                                 break; //not in use rn
                case "[Metadata]":     ParseMetadata(line, map);   break;
                case "[Difficulty]":   ParseDifficulty(line, map); break;
                case "[Events]":                                 break; //not in use rn
                case "[TimingPoints]": ParseTiming(line, map); break; 
                case "[HitObjects]":   ParseHitObject(line, map); break; 
            }

        }

        if (map.Mode != 0) return null; //only normal osu maps allowed
        if (map.ApproachRate < 0f) map.ApproachRate = map.OverallDifficulty; //is this even needed?

        return map;
    }

    static float F(string s) => float.Parse(s, CultureInfo.InvariantCulture);
    static int I(string s) => int.Parse(s, CultureInfo.InvariantCulture);

    static bool TrySplit(string line, out string key, out string value)
    {
        string[] parts = line.Split(new[] { ':' }, 2 );
        if (parts.Length < 2) { key = value = null; return false; }
        key = parts[0].Trim(); 
        value = parts[1].Trim();
        return true;
    }

   
    static void ParseGeneral(string line, BeatmapData map)
    {
        if (!TrySplit(line, out string key, out string value)) return; 
        switch (key)
        {
            case "AudioFilename": map.AudioFilename = value; break;
            case "AudioLeadIn":   map.AudioLeadIn = I(value); break;
            case "Mode":          map.Mode = I(value); break;
        }

    }

    static void ParseDifficulty(string line, BeatmapData map)
    {
        if (!TrySplit(line, out string key, out string value)) return; 

        switch (key)
        {
            case "CircleSize":        map.CircleSize = F(value); break;
            case "OverallDifficulty": map.OverallDifficulty = F(value); break;
            case "ApproachRate":      map.ApproachRate = F(value); break;
            case "SliderMultiplier":  map.SliderMultiplier = F(value); break;
       }

    }

    static void ParseMetadata(string line, BeatmapData map)
    {
        if (!TrySplit(line, out string key, out string value)) return; 

        switch (key)
        {
            case "Title": map.Title = value; break;
            case "Artist": map.Artist = value; break;
            case "Version": map.Version = value; break;
        }
    }

    static void ParseTiming(string line, BeatmapData map)
    {
        string[] f = line.Split(',');
        if (f.Length < 2) return;

        var tp = new TimingPoint
        {
            time = F(f[0]),
            beatLength = F(f[1]),
            uninherited = f.Length < 7 || f[6].Trim() == "1"
        };
        map.Timing.Add(tp);
    }

    static void ParseHitObject(string line, BeatmapData map)
    {
        string[] f = line.Split(',');
        if (f.Length < 5) return;

        int type = I(f[3]);
        bool isCircle = (type & 1) != 0;
        bool isSlider = (type & 2) != 0;
        if (!isCircle && !isSlider) return;

        var ho = new HitObjectData
        {
            pos = new Vector2(F(f[0]), F(f[1])),
            timeMs = F(f[2]),
            kind = isCircle ? HitKind.Circle : HitKind.Slider
        };

        if (isSlider)
        {
            if (f.Length < 8) return;
            string[] curve = f[5].Split('|');
            ho.curveType = curve[0][0];
            ho.points = new List<Vector2> { ho.pos };
            for (int i = 1; i < curve.Length; i++)
            {
                string[] xy = curve[i].Split(':');
                ho.points.Add(new Vector2(F(xy[0]), F(xy[1])));
            }
            ho.slides = I(f[6]);
            ho.length = F(f[7]);
        }

        map.HitObjects.Add(ho);
    }

    static void GetSliderEnds(BeatmapData map)
    {
        foreach (var ho in map.HitObjects)
        {
            if (ho.kind != HitKind.Slider) continue;

            float beatLength = 500f;
            float sv = 1f;
            foreach (var tp in map.Timing)
            {
                if (tp.time > ho.timeMs) break;
                if (tp.uninherited) { beatLength = tp.beatLength; sv = 1f; }
                else if (tp.beatLength < 0f) sv = -100f / tp.beatLength;
            }

            float msPerSlide = ho.length / (map.SliderMultiplier * 100f * sv) * beatLength;
            ho.endTimeMs = ho.timeMs + msPerSlide * ho.slides;

        }
    }

}