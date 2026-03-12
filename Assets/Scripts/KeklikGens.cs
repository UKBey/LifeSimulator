using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Globalization;

public class KeklikGens : MonoBehaviour
{
    private KeklikStats stat;
    private CultureInfo ci = CultureInfo.InvariantCulture;

    void Awake()
    {
        stat = GetComponent<KeklikStats>();
    }

    public void WriteGens()
    {
        stat.Gen = string.Format(ci,
            "{0},{1},{2},{3},{4},{5},{6},({7}/{8}/{9}),{10},",
            stat.KeklikId,
            stat.MaxFood,
            stat.FoodDecayRate,
            stat.MaxWater,
            stat.WaterDecayRate,
            stat.Speed,
            stat.VisionRange,
            stat.SkinColor.r,
            stat.SkinColor.g,
            stat.SkinColor.b,
            stat.GenderIsMale
        );

        if (!stat.GenderIsMale)
        {
            stat.Gen += $"{stat.Pregnancy.ToString(ci)},{stat.MaxPregnancy.ToString(ci)},{stat.PregnancyDecayRate.ToString(ci)}";
        }
        else
        {
            stat.Gen += "-1,-1,-1"; // No pregnancy
        }
    }
    public void WriteGens(float maxFood, float foodDecayRate, float maxWater, float waterDecayRate, float speed, float visionRange, Color skinColor, bool genderIsMale, float pregnancy = -1f, float maxPregnancy = -1f, float pregnancyDecayRate = -1f)
    {
        stat.Gen = string.Format(ci,
            "{0},{1},{2},{3},{4},{5},{6},({7}/{8}/{9}),{10},{11},{12},{13},{14}",
            -1,
            maxFood,
            foodDecayRate,
            maxWater,
            waterDecayRate,
            speed,
            visionRange,
            skinColor.r,
            skinColor.g,
            skinColor.b,
            genderIsMale,
            pregnancy,
            maxPregnancy,
            pregnancyDecayRate);
    }
    public void ReadGens(string gen)
    {
        string[] parts = gen.Split(',');
        if (parts.Length != 12)
        {
            Debug.LogError("Invalid genome format.");
            return;
        }
        //KeklikId = int.Parse(parts[0]);
        stat.MaxFood = float.Parse(parts[1], ci);
        stat.FoodDecayRate = float.Parse(parts[2], ci);
        stat.MaxWater = float.Parse(parts[3], ci);
        stat.WaterDecayRate = float.Parse(parts[4], ci);
        stat.Speed = float.Parse(parts[5], ci);
        stat.VisionRange = float.Parse(parts[6], ci);
        string[] colorParts = parts[7].Trim('(', ')').Split('/');
        stat.SkinColor = new Color(float.Parse(colorParts[0], ci), float.Parse(colorParts[1], ci), float.Parse(colorParts[2], ci));
        stat.GenderIsMale = bool.Parse(parts[8]);
        if (!stat.GenderIsMale)
        {
            stat.Pregnancy = float.Parse(parts[9], ci);
            stat.MaxPregnancy = float.Parse(parts[10], ci);
            stat.PregnancyDecayRate = float.Parse(parts[11], ci);
        }
    }
}
