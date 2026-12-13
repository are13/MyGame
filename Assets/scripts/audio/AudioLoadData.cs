using UnityEngine;

[CreateAssetMenu(fileName = "AudioLoadData", menuName = "Game/Audio")]
public class AudioLoadData : ScriptableObject
{
    public string id;
    public Priority priority = 0;
    public AudioClip clip;
    public bool loop = true;
    public float volume = 0.8f;
}

public enum Priority
{
    SCENE = 0, BATTLE = 10, SPECIFIC = 999
}