using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] TextAsset osuFile;
    private void Start()
    {
        var map = OsuParser.Parse(osuFile.text);
        Debug.Log($"DATA -> {map.Title} / {map.Artist} AR{map.ApproachRate} OD{map.OverallDifficulty} timing:{map.Timing.Count}");
    }
}
