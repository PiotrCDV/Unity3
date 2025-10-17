using TMPro;
using UnityEngine;

public class TestMoney : MonoBehaviour
{
    public static TestMoney Instance { get; private set; }

    public TextMeshProUGUI moneyText;
    public int money = 0;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }
    void Start()
    {
        
    }

    public void AddMoney(int amount)
    {
        money += amount;
        moneyText.text = "Money: " + money; 
    }

    public void ResetMoney()
    {
        money = 0;
        moneyText.text = "Money: " + money; 
    }
  

}
