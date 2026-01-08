using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GridManager : MonoBehaviour
{
    public Image CellImage;
    public Sprite x;
    public Sprite o;
    static bool xTurn = true;


    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnClicked()
    {
        if(CellImage.sprite==null)
        {
            if(xTurn)
            {
                CellImage.sprite = x;
            }
            else
            {
                CellImage.sprite = o;
            }
        }
        if(xTurn==true)
        {
            xTurn = false;
        }
        else
        {
            xTurn = true;
        }
        
    }
}
