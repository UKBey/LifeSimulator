using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class KeklikStats : MonoBehaviour
{
    private Keklik keklik;
    private float food;
    private float maxFood;
    private float foodDecayRate;
    private float water;
    private float maxWater;
    private float waterDecayRate;
    private float speed;
    private float visionRange;
    private Color skinColor;
    private bool genderIsMale;
    private float pregnancy;
    private float maxPregnancy;
    private float pregnancyDecayRate;
    private float age;
    private float maxAge; // Maximum age for Keklik
    private string gen;
    public float Age
    {
        get { return age; }
        set
        {
            if (value < 0)
            {
                age = 0;
                Debug.Log("Age cannot be negative.");
            }
            else if (value > maxAge)
            {
                age = maxAge;
                //Debug.Log("Age cannot exceed maximum age.");
            }
            else
            {
                age = value;
            }
        }
    }
    public float MaxAge
    {
        get { return maxAge; }
        set
        {
            if (value < 0)
            {
                maxAge = 0;
                Debug.Log("MaxAge cannot be negative.");
            }
            else
            {
                maxAge = value;
            }
        }
    }
    public string Gen
    {
        get { return gen; }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                Debug.LogError("Genomes cannot be null or empty.");
            }
            else
            {
                gen = value;
            }
        }
    }
    public GameObject horns;
    public float visualSpeed;
    public float visualRange;
    public int KeklikId { get; set; }
    public float Pregnancy
    {
        get { return pregnancy; }
        set
        {
            if (value < 0)
            {
                pregnancy = 0;
                Debug.Log("Pregmancy 0'dan küçük bir değere atanmaya çalışıldı!");
            }
            else if (value > 100)
            {
                pregnancy = 100;
                Debug.Log("Pregmancy 100'den büyük bir değere atanmaya çalışıldı!");
            }
            else
            {
                pregnancy = value;
            }
        }
    }
    public float MaxPregnancy
    {
        get { return maxPregnancy; }
        set
        {
            if (value < 0)
            {
                maxPregnancy = 0;
                Debug.Log("MaxPregnancy 0'dan küçük bir değere atanmaya çalışıldı!");
            }
            else
            {
                maxPregnancy = value;
            }
        }
    }
    public float PregnancyDecayRate
    {
        get { return pregnancyDecayRate; }
        set
        {
            if (value < 0)
            {
                pregnancyDecayRate = 0;
                Debug.Log("PregnancyDecayRate 0'dan küçük bir değere atanmaya çalışıldı!");
            }
            else
            {
                pregnancyDecayRate = value;
            }
        }
    }
    public float Food
    {
        get { return food; }
        set
        {
            if (value < 0)
            {
                food = 0;
                Debug.Log("Hunger 0'dan küçük bir değere atanmaya çalışıldı!");
            }
            else if (value > maxFood)
            {
                food = maxFood;
                Debug.Log($"Hunger MaxHunger'dan({maxFood}) büyük bir değere atanmaya çalışıldı!");
            }
            else
            {
                food = value;
            }
        }
    }
    public float MaxFood
    {
        get { return maxFood; }
        set
        {
            if (value < 0)
            {
                maxFood = 0;
                Debug.Log("MaxHunger 0'dan küçük bir değere atanmaya çalışıldı!");
            }
            else
            {
                maxFood = value;
            }
        }
    }
    public float FoodDecayRate
    {
        get { return foodDecayRate; }
        set
        {
            if (value < 0)
            {
                foodDecayRate = 0;
                Debug.Log("FoodDecayRate 0'dan küçük bir değere atanmaya çalışıldı!");
            }
            else
            {
                foodDecayRate = value;
            }
        }
    }
    public float Water
    {
        get { return water; }
        set
        {
            if (value < 0)
            {
                water = 0;
                Debug.Log("Thirst 0'dan küçük bir değere atanmaya çalışıldı!");
            }
            else if (value > maxWater)
            {
                water = maxWater;
                Debug.Log($"Thirst MaxThirst'den({maxWater}) küçük bir değere atanmaya çalışıldı!");
            }
            else
            {
                water = value;
            }
        }
    }
    public float MaxWater
    {
        get { return maxWater; }
        set
        {
            if (value < 0)
            {
                maxWater = 0;
                Debug.Log("MaxThirst 0'dan küçük bir değere atanmaya çalışıldı!");
            }
            else
            {
                maxWater = value;
            }
        }
    }
    public float WaterDecayRate
    {
        get { return waterDecayRate; }
        set
        {
            if (value < 0)
            {
                waterDecayRate = 0;
                Debug.Log("WaterDecayRate 0'dan küçük bir değere atanmaya çalışıldı!");
            }
            else
            {
                waterDecayRate = value;
            }
        }
    }
    public float Speed
    {
        get { return speed; }
        set
        {
            if (value < 0)
            {
                speed = 0;
                Debug.Log("Speed 0'dan küçük bir değere atanmaya çalışıldı!");
            }
            else if (value > 10)
            {
                speed = 10;
                Debug.Log("Speed 5'den büyük bir değere atanmaya çalışıldı!");
            }
            else
            {
                speed = value;
            }
        }
    }
    public float VisionRange
    {
        get { return visionRange; }
        set
        {
            if (value < 0)
            {
                visionRange = 0;
                Debug.Log("VisionRange 0'dan küçük bir değere atanmaya çalışıldı!");
            }
            else if (value > 10)
            {
                visionRange = 10;
                Debug.Log("VisionRange 10'den büyük bir değere atanmaya çalışıldı!");
            }
            else
            {
                visionRange = value;
            }
            keklik.UpdateVisionRange();
        }
    }
    public Color SkinColor
    {
        get { return skinColor; }
        set { skinColor = value; keklik.UpdateSkinColor(); skinColor.a = 1.0f; }
    }
    public bool GenderIsMale
    {
        get { return genderIsMale; }
        set { genderIsMale = value; keklik.UpdateHorns(); }
    }

    void Awake()
    {
        keklik = GetComponent<Keklik>();
    }
}
