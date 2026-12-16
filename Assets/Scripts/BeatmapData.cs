using System.Collections.Generic;
using UnityEngine;

public enum HitKind { Slider, Circle };//my way

public class TimingPoint
{
    public float time;
    public float beatLength;
    public bool uninherited;
}

public class HitObjectData
{
    public HitKind kind;
    public Vector2 pos;
    public float timeMs;
    //sliders below
    public char curveType;
    public List<Vector2> points;
    public int slides;
    public float length;
    public float endTimeMs; //filled by parsing
}

public class BeatmapData
{
    public string Title, Artist, Version; //metadata

    public string AudioFilename; //general
    public int AudioLeadIn; //general
    public int Mode; //general

    public float CircleSize, ApproachRate, OverallDifficulty, SliderMultiplier; //difficulty
    public List<TimingPoint> Timing = new List<TimingPoint>();
    public List<HitObjectData> HitObjects = new List<HitObjectData>();
}