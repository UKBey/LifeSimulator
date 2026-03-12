using System.Collections;
using UnityEngine;
using System.Globalization;

public class Keklik : MonoBehaviour
{
    private KeklikNeeds needs;
    private KeklikMovement movements;
    private KeklikGens gens;
    private KeklikStats stat;
    public void InitKeklik()
    {
        stat.MaxFood = 100;
        stat.Food = stat.MaxFood;
        stat.MaxWater = 100;
        stat.Water = stat.MaxWater;
        stat.Speed = 5;
        stat.VisionRange = 5;
        stat.SkinColor = Color.gray;
        stat.GenderIsMale = Random.value > 0.5f;
        stat.FoodDecayRate = 1f;
        stat.WaterDecayRate = 1f;
        stat.Age = 0;
        stat.MaxAge = Random.Range(50f, 100f); // Random max age between 50 and 100
        if (!stat.GenderIsMale)
        {
            stat.MaxPregnancy = 100;
            stat.Pregnancy = stat.MaxPregnancy;
            stat.PregnancyDecayRate = 5f;
        }
        Debug.Log("Keklik nesnesi varsayılan değerlerle oluşturuldu.");
    }
    public void InitKeklik(float maxFood, float maxWater, float speed, float visionRange, Color skinColor, bool genderIsMale, float foodDecayRate, float waterDecayRate)
    {
        stat.MaxFood = maxFood;
        stat.Food = maxFood;
        stat.MaxWater = maxWater;
        stat.Water = maxWater;
        stat.Speed = speed;
        stat.VisionRange = visionRange;
        stat.SkinColor = skinColor;
        stat.GenderIsMale = genderIsMale;
        stat.FoodDecayRate = foodDecayRate;
        stat.WaterDecayRate = waterDecayRate;
        stat.Age = 0;
        stat.MaxAge = Random.Range(50f, 100f); // Random max age between 50 and
        if (!stat.GenderIsMale)
        {
            stat.MaxPregnancy = 100;
            stat.Pregnancy = stat.MaxPregnancy;
            stat.PregnancyDecayRate = 5f;
        }
        Debug.Log("Keklik nesnesi parametrelerle oluşturuldu.");
    }
    public void InitBabyFromParents(Keklik mother, Keklik father)
    {
        stat.MaxFood = (mother.stat.MaxFood + father.stat.MaxFood) / 2;
        stat.Food = stat.MaxFood;
        stat.MaxWater = (mother.stat.MaxWater + father.stat.MaxWater) / 2;
        stat.Water = stat.MaxWater;
        stat.Speed = (mother.stat.Speed + father.stat.Speed) / 2 + Random.Range(-0.5f, 0.5f); // Random variation in speed
        stat.VisionRange = (mother.stat.VisionRange + father.stat.VisionRange) / 2 + Random.Range(-0.5f, 0.5f); // Random variation in vision range
        stat.SkinColor = Color.Lerp(mother.stat.SkinColor, father.stat.SkinColor, Random.value);
        stat.GenderIsMale = Random.value > 0.5f;
        stat.WaterDecayRate = (mother.stat.WaterDecayRate + father.stat.WaterDecayRate) / 2;
        stat.FoodDecayRate = (mother.stat.FoodDecayRate + father.stat.FoodDecayRate) / 2;
        stat.Age = 0;
        stat.MaxAge = (mother.stat.MaxAge + father.stat.MaxAge) / 2 + Random.Range(-5f, 5f); // Random max age variation
        if (!stat.GenderIsMale)
        {
            stat.MaxPregnancy = 100;
            stat.Pregnancy = stat.MaxPregnancy;
            stat.PregnancyDecayRate = 5f;
        }
        Debug.Log("Keklik ebeveynlerden oluşturuldu.");
    }
    public void InitKeklikFromGenome(string gen)
    {
        gens.ReadGens(gen);
        Debug.Log("Keklik nesnesi genomdan oluşturuldu.");
    }
    void Awake()
    {
        needs = GetComponent<KeklikNeeds>();
        gens = GetComponent<KeklikGens>();
        movements = GetComponent<KeklikMovement>();
        stat = GetComponent<KeklikStats>();
    }
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(movements.RoamAround()); // Keklik'in tüm hareket döngüsünü başlat
        stat.visualRange = stat.VisionRange;
        stat.visualSpeed = stat.Speed;
        Reporter.keklik.Add(new KeklikInfo(Reporter.keklikNo, stat.Speed, stat.VisionRange, stat.MaxAge, stat.GenderIsMale, stat.SkinColor));
        stat.KeklikId = Reporter.keklikNo++;
        gameObject.name = "Keklik_" + stat.KeklikId;
        if (stat.GenderIsMale)
        {
            InvokeRepeating(nameof(CallManNeeds), 0.5f, 0.5f);
            StartCoroutine(Mating());
        }
        else
        {
            InvokeRepeating(nameof(CallWomanNeeds), 0.5f, 0.5f);
        }
    }
    public void CallManNeeds()
    {
        needs.Starve();
        needs.Thirsty();
        needs.Aging();
    }
    public void CallWomanNeeds()
    {
        needs.Starve();
        needs.Thirsty();
        needs.UpdatePregnancy();
        needs.Aging();
    }
    public void UpdateHorns()
    {
        if (stat.horns != null)
        {
            stat.horns.SetActive(stat.GenderIsMale);
        }
        else
        {
            Debug.LogWarning("Horn objesi atanmamış.");
        }
    }
    public IEnumerator Mating()
    {
        if (stat.Food > stat.MaxFood * 0.75f && stat.Water > stat.MaxWater * 0.75f)
        {
            yield return StartCoroutine(FindMate());
        }
        else
        {
            yield return new WaitForSeconds(Random.Range(1f, 3f)); // Wait before next mating attempt
        }
        StartCoroutine(Mating()); // Continue searching for a mate
        yield break; // Stop the coroutine
    }
    IEnumerator StartChildProcess(Keklik mother, Keklik father)
    {
        var fatherCopy = father;
        yield return new WaitForSeconds(mother.stat.MaxPregnancy / Mathf.Max(mother.stat.PregnancyDecayRate, 0.001f) * 0.5f); // Simulate time taken for pregnancy
        if (mother == null || mother.gameObject == null)
        {
            Debug.Log("Anne öldü çocuk doğamaz.");
            yield break;
        }
        else if (fatherCopy == null || fatherCopy.gameObject == null)
        {
            Debug.LogError("Baba Null çocuk oluşamaz.");
            yield break;
        }
        var childKeklik = Instantiate(Spawner.Instance.keklikPrefab, mother.transform.position, Quaternion.identity);
        childKeklik.GetComponent<Keklik>().InitBabyFromParents(mother, fatherCopy);
        yield break;
    }
    public IEnumerator FindMate()
    {
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, stat.VisionRange);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Keklik") && hitCollider.GetComponent<Keklik>() != null)
            {
                Keklik otherKeklik = hitCollider.GetComponent<Keklik>();
                if (!otherKeklik.stat.GenderIsMale && otherKeklik.stat.Food >= otherKeklik.stat.MaxFood * 0.75f
                && otherKeklik.stat.Water >= otherKeklik.stat.MaxWater * 0.75f && otherKeklik.stat.Pregnancy == 0)
                {
                    otherKeklik.stat.Pregnancy = otherKeklik.stat.MaxPregnancy; // Set pregnancy
                    StartCoroutine(StartChildProcess(otherKeklik, this));
                    yield break;
                }
            }
        }
        yield break; // Stop searching if no mate found
    }
    public void KillKeklik()
    {
        Reporter.keklik.RemoveAll(k => k.Id == stat.KeklikId);
        StopAllCoroutines(); // Stop all coroutines related to this Keklik
        Destroy(gameObject);
    }
    public void UpdateSkinColor()
    {
        gameObject.GetComponent<SpriteRenderer>().color = stat.SkinColor;

    }
    public void UpdateVisionRange()
    {
        gameObject.GetComponent<CircleCollider2D>().radius = stat.VisionRange;
    }
}
