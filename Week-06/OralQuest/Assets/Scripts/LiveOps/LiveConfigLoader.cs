using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>Loads the live configuration and announces which event is active.</summary>
public class LiveConfigLoader : MonoBehaviour
{
    [SerializeField] private TextAsset defaultConfig;
    [SerializeField] private string remoteUrl = "";
    [SerializeField, Min(1)] private int timeoutSeconds = 8;

    public event Action<LiveEvent> ActiveEventChanged;
    public LiveEvent ActiveEvent { get; private set; }

    private IEnumerator Start()
    {
        // The bundled copy works immediately and also offline.
        Apply(defaultConfig != null ? LiveConfig.Parse(defaultConfig.text) : null, "bundled");

        if (string.IsNullOrWhiteSpace(remoteUrl)) yield break;
        // The unique query avoids an old cached copy.
        string url = remoteUrl + "?t=" + DateTime.UtcNow.Ticks;
        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.timeout = timeoutSeconds;
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning("Live config: using the bundled copy. " + request.error);
                yield break;
            }
            LiveConfig remote = LiveConfig.Parse(request.downloadHandler.text);
            if (remote == null)
            {
                Debug.LogWarning("Live config: the remote file is invalid, using the bundled copy.");
                yield break;
            }
            Apply(remote, "remote");
        }
    }

    private void Apply(LiveConfig config, string source)
    {
        if (config == null) return;
        ActiveEvent = config.FindActive(DateTime.UtcNow);
        Debug.Log($"Live config ({source}): active event = {ActiveEvent?.id ?? "none"}");
        ActiveEventChanged?.Invoke(ActiveEvent);
    }
}
