using TMPro;
using UnityEngine;

public class HPScript : MonoBehaviour
{
    public int maxHP = 100;
    public TMP_Text hpText;

    private float currentHP;

    public UnityEngine.Events.UnityEvent<float> onHPChange;

    private void Start()
    {
        currentHP = maxHP;
        hpText.text = "HP: " + currentHP.ToString("0");
    }
    
    public void hpChange(float change)
    {
        currentHP += change;
        if (currentHP <= 0)
        {
            currentHP = maxHP;
        }
        Debug.Log("[HPScript] HP changed by " + change + ", current HP: " + currentHP);

        onHPChange?.Invoke(currentHP / maxHP);

        hpText.text = "HP: " + currentHP.ToString("0");
    }
}
