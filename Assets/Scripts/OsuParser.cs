using System.Globalization;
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
                case "[HitObjects]":  break; 
            }

        }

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
        if (f.Length < 2) return; //if not TimingPoint

        var tp = new TimingPoint
        {
            time = F(f[0]),
            beatLength = F(f[1]),
            uninherited = f.Length < 7 || f[6].Trim() == "1"
        };
        map.Timing.Add(tp);
    }

}