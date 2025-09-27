using UnityEngine;
using System.Collections.Generic;

public class BeanStack : MonoBehaviour
{
    [Header("Stack Settings")]
    public int maxStackSize = 3;
    public Transform stackParent;
    public float stackSpacing = 0.3f;
    
    private List<GameObject> stackedBeans = new List<GameObject>();
    
    public bool CanAddBean()
    {
        return stackedBeans.Count < maxStackSize;
    }
    
    public bool AddBean(GameObject beanPrefab)
    {
        if (!CanAddBean()) return false;
        
        GameObject newBean = Instantiate(beanPrefab, stackParent);
        newBean.transform.localPosition = Vector3.up * (stackedBeans.Count * stackSpacing);
        
        stackedBeans.Add(newBean);
        return true;
    }
    
    public bool RemoveBean()
    {
        if (stackedBeans.Count == 0) return false;
        
        GameObject lastBean = stackedBeans[stackedBeans.Count - 1];
        stackedBeans.RemoveAt(stackedBeans.Count - 1);
        Destroy(lastBean);
        
        return true;
    }
    
    public int GetBeanCount()
    {
        return stackedBeans.Count;
    }
    
    public bool HasBeans()
    {
        return stackedBeans.Count > 0;
    }
}
