using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        OnClicked();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnClicked()
    {
        Debug.Log("Button Clicked");
    }
}
