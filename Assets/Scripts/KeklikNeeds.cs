using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeklikNeeds : MonoBehaviour
{
    private Keklik keklik;
    private KeklikStats stat;
    // Start is called before the first frame update
    void Awake()
    {
        keklik = GetComponent<Keklik>();
        stat = GetComponent<KeklikStats>();
    }
    public void Starve()
    {
        if (!stat.GenderIsMale && stat.Pregnancy > 0)
        {
            stat.Food -= stat.FoodDecayRate * 1.5f; // Decrease hunger more for pregnant
        }
        else
        {
            stat.Food -= stat.FoodDecayRate; // Decrease hunger normally
        }
        if (stat.Food <= 0)
        {
            Debug.Log($"Keklik açlıktan öldü. Yaşı {(int)stat.Age}.");
            keklik.KillKeklik();
        }

    }
    public void Thirsty()
    {
        if (!stat.GenderIsMale && stat.Pregnancy > 0)
        {
            stat.Water -= stat.WaterDecayRate * 1.5f; // Decrease thirst more for pregnant
        }
        else
        {
            stat.Water -= stat.WaterDecayRate; // Decrease thirst normally
        }
        if (stat.Water <= 0)
        {
            Debug.Log($"Keklik susuzluktan öldü. Yaşı {(int)stat.Age}.");
            keklik.KillKeklik();
        }
    }
    public void UpdatePregnancy()
    {
        if (stat.Pregnancy > 0)
        {
            stat.Pregnancy -= stat.PregnancyDecayRate;
        }
    }
    public void Aging()
    {
        if (stat.Age < stat.MaxAge)
        {
            stat.Age += 0.1f;
        }
        else
        {
            Debug.Log($"Keklik yaşlılıktan öldü. Yaşı {(int)stat.Age}.");
            keklik.KillKeklik();
        }
    }
}
