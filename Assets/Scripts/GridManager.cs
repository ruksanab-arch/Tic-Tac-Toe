using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GridManager : MonoBehaviour
{
    public Image[] cellImage;
    public Sprite x;
    public Sprite o;
    static bool xTurn = true;
    public TextMeshProUGUI xWinsText;
    public TextMeshProUGUI oWinText;
    int xWins = 0;
    int oWins = 0;
    bool gameOver = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnClickButton(int index)
    {
        if (gameOver)
        {
            return;
        }
       if (cellImage[index].sprite==null)
        {
            if(xTurn)
            {
                cellImage[index].sprite = x;
            }
            else
            {
                cellImage[index].sprite = o;
            }
        
        CheckWin();
               // switch turn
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
    void CheckWin()
    {
        //row 1
        if(cellImage[0].sprite!=null && cellImage[0].sprite==cellImage[1].sprite && cellImage[1].sprite==cellImage[2].sprite)
        {
            DeclareWinter(cellImage[0].sprite);
            
        }
        //row 2
        if(cellImage[3].sprite!=null && cellImage[3].sprite==cellImage[4].sprite && cellImage[4].sprite==cellImage[5].sprite)
        {
            DeclareWinter(cellImage[3].sprite);
           
        }
        //row 3
        if(cellImage[6].sprite!=null && cellImage[6].sprite==cellImage[7].sprite && cellImage[7].sprite==cellImage[8].sprite)
        {
            DeclareWinter(cellImage[6].sprite);
            
        }
        //Column 1
        if (cellImage[0].sprite!=null && cellImage[0].sprite==cellImage[3].sprite && cellImage[3].sprite==cellImage[6].sprite)
        {
           DeclareWinter(cellImage[0].sprite);
           
        }
        //Column 2
        if (cellImage[1].sprite!=null && cellImage[1].sprite==cellImage[4].sprite && cellImage[4].sprite==cellImage[7].sprite)
        {
            DeclareWinter(cellImage[1].sprite);
            
        }
        //Column 3
        if(cellImage[2].sprite!=null && cellImage[2].sprite==cellImage[5].sprite && cellImage[5].sprite==cellImage[8].sprite)
        {
            DeclareWinter(cellImage[2].sprite);
           
        }
        //Daigonal 1
        if (cellImage[0].sprite!=null && cellImage[0].sprite==cellImage[4].sprite && cellImage[4].sprite==cellImage[8].sprite)
        {
            DeclareWinter(cellImage[0].sprite);
            
        }
        //Daigonal 2
        if (cellImage[2].sprite!=null && cellImage[2].sprite==cellImage[4].sprite && cellImage[4].sprite==cellImage[6].sprite)
        {
            DeclareWinter(cellImage[2].sprite);
            
        }
        if (!gameOver && IsBoardFull())
{
    gameOver = true;
    Invoke(nameof(ResetBoard), 1.5f);
}
    }
    void DeclareWinter(Sprite winner)
    {
        if (gameOver)
        {
            return;
        }
        gameOver = true;
        if(winner == x)
        {
             xWins++;
        if (xWinsText != null)
            xWinsText.text = "X Wins : " + xWins;
        }
        else if (winner == o)
        {
            oWins++;
        if (oWinText != null)
            oWinText.text = "O Wins : " + oWins;
        }
        Invoke(nameof(ResetBoard), 1.5f);
    }
    
    void ResetBoard()
    {
        for (int i = 0; i < cellImage.Length; i++)
        {
            cellImage[i].sprite = null;
        }

        xTurn = true;
        gameOver = false;
    }
    bool IsBoardFull()
{
    for (int i = 0; i < cellImage.Length; i++)
    {
        if (cellImage[i].sprite == null)
            return false;
    }
    return true;
}

}