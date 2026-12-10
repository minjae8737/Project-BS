using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public abstract class UIPanel : MonoBehaviour
{
    [SerializeField] protected bool closeOnEsc;
    [SerializeField] protected bool pausesTime;
    [SerializeField,Min(0)] protected float inputBlockDuration;
    [SerializeField] protected GameObject defaultFocusTarget;
    
    protected GameObject lastSelected;
    protected CanvasGroup canvasGroup;
    
    public bool CloseOnEsc => closeOnEsc;
    public float InputBlockDuration => inputBlockDuration;
    public bool PausesTime => pausesTime;
    
    protected virtual void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Show()
    {
        gameObject.SetActive(true);
        OnShown();
    }
    
    public void Hide()
    {
        gameObject.SetActive(false);
        OnHidden();
        lastSelected = null;
    }
    
    public virtual bool TryHandleCancel()
    {
        if (closeOnEsc)
        {
            UIManager.Instance.Close();
        }

        return closeOnEsc;
    }
    
    protected virtual void OnShown() { }
    protected virtual void OnHidden() { }
    
    public GameObject TakeFocusTarget()
    {
        GameObject selected = lastSelected;
        lastSelected = defaultFocusTarget;
        return selected ? selected : defaultFocusTarget;
    }

    public void Cover(GameObject currentSelection)
    {
        canvasGroup.interactable = false;
        
        if (currentSelection != null && currentSelection.transform.IsChildOf(transform))
        {
            lastSelected = currentSelection;
        }
        else
        {
            lastSelected = defaultFocusTarget;
        }
    }

    public void Uncover()
    {
        canvasGroup.interactable = true;
    }
}