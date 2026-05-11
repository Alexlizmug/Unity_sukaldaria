using UnityEngine;

public class ArcadeAudio : MonoBehaviour
{
    private static AudioSource source;
    private static AudioClip buttonClip;
    private static AudioClip startClip;
    private static AudioClip goodClip;
    private static AudioClip badClip;

    public static void Init()
    {
        if (source != null) return;

        GameObject go = new GameObject("ArcadeAudio");
        Object.DontDestroyOnLoad(go);

        source = go.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.volume = 0.9f;

        buttonClip = Resources.Load<AudioClip>("button");
        startClip = Resources.Load<AudioClip>("start");
        goodClip = Resources.Load<AudioClip>("good");
        badClip = Resources.Load<AudioClip>("bad");
    }

    public static void Button()
    {
        Init();
        if (buttonClip != null) source.PlayOneShot(buttonClip);
    }

    public static void StartGame()
    {
        Init();
        if (startClip != null) source.PlayOneShot(startClip);
    }

    public static void Good()
    {
        Init();
        if (goodClip != null) source.PlayOneShot(goodClip);
        else if (buttonClip != null) source.PlayOneShot(buttonClip);
    }

    public static void Bad()
    {
        Init();
        if (badClip != null) source.PlayOneShot(badClip);
        else if (buttonClip != null) source.PlayOneShot(buttonClip);
    }
}
