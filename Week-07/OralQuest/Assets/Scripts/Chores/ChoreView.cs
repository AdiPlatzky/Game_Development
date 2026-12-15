using UnityEngine;

/// <summary>
/// Base for the chore pictures. The picture is built from Unity primitives the first time its chore
/// starts, is visible only while that chore is the current one (and during the calm after it),
/// and is hidden again when another chore starts or all the extra chores are done.
/// </summary>
public abstract class ChoreView : MonoBehaviour
{
    [SerializeField] private ChoreSession session;

    private GameObject visual;

    /// <summary>The id of the chore this picture belongs to.</summary>
    protected abstract string ChoreId { get; }

    protected ChoreSession Session => session;
    protected bool IsShown => visual != null && visual.activeSelf;

    /// <summary>Creates the parts of the picture under the given parent.</summary>
    protected abstract void Build(Transform parent);

    protected virtual void OnShown() { }
    protected virtual void OnProgress(float progress) { }
    protected virtual void OnRepetition(int count) { }

    private void OnEnable()
    {
        if (visual != null) visual.SetActive(false);
        if (session == null) return;
        session.StageStarted += HandleStageStarted;
        session.StageProgress += HandleProgress;
        session.RepetitionCompleted += HandleRepetition;
        session.AllExtraStagesCompleted += Hide;
    }

    private void OnDisable()
    {
        if (session == null) return;
        session.StageStarted -= HandleStageStarted;
        session.StageProgress -= HandleProgress;
        session.RepetitionCompleted -= HandleRepetition;
        session.AllExtraStagesCompleted -= Hide;
    }

    private void HandleStageStarted(ChoreDefinition chore)
    {
        if (chore != null && chore.id == ChoreId) Show();
        else Hide();
    }

    private void HandleProgress(float progress)
    {
        if (IsShown) OnProgress(progress);
    }

    private void HandleRepetition(int count)
    {
        if (IsShown) OnRepetition(count);
    }

    private void Show()
    {
        if (visual == null)
        {
            visual = new GameObject(name + " picture");
            visual.transform.SetParent(transform, false);
            Build(visual.transform);
        }
        visual.SetActive(true);
        OnShown();
    }

    private void Hide()
    {
        if (visual != null) visual.SetActive(false);
    }

    /// <summary>One primitive without a collider, placed under a parent.</summary>
    protected static GameObject Part(Transform parent, PrimitiveType type, string partName, Vector3 position,
        Vector3 scale, Material material, float zRotation = 0f)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        Destroy(part.GetComponent<Collider>());
        part.name = partName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        part.transform.localRotation = Quaternion.Euler(0f, 0f, zRotation);
        if (material != null) part.GetComponent<Renderer>().sharedMaterial = material;
        return part;
    }
}
