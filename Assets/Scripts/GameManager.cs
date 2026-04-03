using UnityEngine;
using TMPro;
public class GameManager : MonoBehaviour
{
    public TMP_Text monedasNumberText;
    public TMP_Text totalCollectiblesnumberText;
    private int monedasNumber;
    private int totalCollectiblesnumber;            


    void Start()
    {
        totalCollectiblesnumber = transform.childCount;
        totalCollectiblesnumberText.text = totalCollectiblesnumber.ToString();
    }

    
    void Update()
    {
        if (transform.childCount <= 0) { 
            Debug.Log("Has ganado el juego");
        }
    }


    public void Addmonedas() {
        monedasNumber++;
        monedasNumberText.text = monedasNumber.ToString();
    }
}
