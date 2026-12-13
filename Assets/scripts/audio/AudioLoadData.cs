using UnityEngine;

[CreateAssetMenu(fileName = "AudioLoadData", menuName = "Game/Audio")]
public class AudioLoadData : ScriptableObject
{
    public string id;
    public Priority priority = 0;
    public AudioClip clip;
    public bool loop = true;
    public float volume = 0.8f;   // [Range(0,1)] 这首曲子的"混音电平"
}

public enum Priority
{
    SCENE = 0, BATTLE = 10, SPECIFIC = 999
}