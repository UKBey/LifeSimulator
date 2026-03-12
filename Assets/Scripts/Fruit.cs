using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Fruit : MonoBehaviour
{
    private int growthValue;
    private int maxGrowthValue; // Maximum growth value for the fruit
    private int nutritionValue ; // Amount of nutrition provided when consumed

    private float growthRate; // Time in seconds for the fruit to grow
    public int GrowthValue
    {
        get { return growthValue; }
        set
        {
            if (value < 0)
            {
                growthValue = 0;
            }
            else if (value > maxGrowthValue)
            {
                growthValue = maxGrowthValue;
            }
            else
            {
                growthValue = value;
            }
        }
    }
    public int MaxGrowthValue
    {
        get { return maxGrowthValue; }
        set
        {
            if (value < 0)
            {
                maxGrowthValue = 0;
            }
            else
            {
                maxGrowthValue = value;
            }
        }
    }
    public int NutritionValue
    {
        get { return nutritionValue; }
        set
        {
            if (value < 0)
            {
                nutritionValue = 0;
            }
            else
            {
                nutritionValue = value;
            }
        }
    }
    public float GrowthRate
    {
        get { return growthRate; }
        set
        {
            if (value < 0)
            {
                growthRate = 0;
            }
            else
            {
                growthRate = value;
            }
        }
    }
    public void InitFruit(int _growthValue, int _maxGrowth, int _nutrition, float _rate)
    {
        MaxGrowthValue = _maxGrowth;
        GrowthValue = _growthValue;
        NutritionValue = _nutrition;
        GrowthRate = _rate;

        InvokeRepeating("Growth", GrowthRate, GrowthRate);
    }
    // Start is called before the first frame update
    void Start()
    {
        // Initialize the fruit with default values
        InitFruit(0, 100, 50, 0.1f);
        UpdateScale(); // Set the initial scale based on growth value
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void Growth()
    {
        if (GrowthValue < MaxGrowthValue)
        {
            GrowthValue++;
            UpdateScale(); // Update the scale of the fruit based on growth value
        }
        else
        {
            CancelInvoke("Growth");
        }
    }
    public void UpdateScale()
    {
        float scaleFactor = (float)GrowthValue / maxGrowthValue; // Calculate scale factor based on growth value
        transform.localScale = new Vector3(scaleFactor * 0.2f, scaleFactor * 0.4f, 1); // Update the scale of the fruit
    }
    public bool Consume()
    {
        if (GrowthValue == MaxGrowthValue)
        {
            GrowthValue = 0;
            InvokeRepeating("Growth", GrowthRate, GrowthRate);
            return true; // Return true to indicate the fruit was consumed
        }
        else
        {
            return false; // Return false if the fruit was not consumed
        }
    }
}
