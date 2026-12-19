using UnityEngine;
using UnityEngine.EventSystems;
public class DragObject : MonoBehaviour,IDragHandler,IEndDragHandler,IBeginDragHandler
{
    public string hedefobje="";
    public string basaridurumu="eslesmedi";
    RectTransform rt; 
    Vector2 startpos; 
    Canvas canvas;
    public bool ismatched=false;
    CanvasGroup cg;
 
    
    
    void Start()
    {
        rt=this.GetComponent<RectTransform>();
        canvas=GetComponentInParent<Canvas>();
        startpos=rt.anchoredPosition;
        cg=GetComponent<CanvasGroup>();
    }
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        basaridurumu="eslesmedi";
        cg.blocksRaycasts=false;
        ismatched=false;
    }
    
    public void OnDrag(PointerEventData eventData)
    {

        rt.anchoredPosition+=eventData.delta/canvas.scaleFactor;
    }
    
    public void OnEndDrag(PointerEventData eventData)
    {
        if(!ismatched)
            cg.blocksRaycasts=true;

            basadon();
        
    }
    
    public void basadon()
    {
        if (!ismatched)
            rt.anchoredPosition=startpos;
    }
    
    
}
