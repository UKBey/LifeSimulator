using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;
using System.Linq;
public class Reporter : MonoBehaviour
{
    public static List<KeklikInfo> keklik = new List<KeklikInfo>();
    public static int keklikNo = 0;
    private int cycleNo = 0;
    public static CycleInfo cycleInfo;

    private StringBuilder csv = new StringBuilder();

    private void Awake()
    {
        ResetAllReportData();
    }

    public void ResetAllReportData()
    {
        keklik.Clear();
        keklikNo = 0;
        cycleNo = 0;
        cycleInfo = null;
        csv.Clear();
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    public void startReporter()
    {
        // Ensure any previously scheduled reporting calls are cancelled (e.g., if user presses Start multiple times)
        CancelInvoke();

        // Clear per-run reporting data (but not the keklik list, which is reset before spawning)
        cycleNo = 0;
        cycleInfo = null;
        csv.Clear();

        csv.AppendLine("CycleNo,AvgSpeed,AvgRange,AvgMaxAge,MaleCount,FemaleCount,KeklikCount");
        InvokeRepeating(nameof(UpdateReportData), 0f, 0.5f);
        InvokeRepeating(nameof(WriteKekliksToCsv), 0f, 10f);
    }
    // Update is called once per frame
    void Update()
    {
    }
    public void UpdateReportData()
    {
        if (keklik == null || keklik.Count == 0)
        {
            // No kekliks yet; keep cycleInfo null so UI can ignore it.
            return;
        }

        cycleInfo = new CycleInfo(cycleNo,
            keklik.Average(k => k.Speed),
            keklik.Average(k => k.VisionRange),
            keklik.Average(k => k.MaxAge),
            keklik.Count,
            keklik.Count(k => k.GenderIsMale),
            keklik.Count(k => !k.GenderIsMale));
    }

    public void WriteKekliksToCsv()
    {
        if (cycleInfo == null)
        {
            // Nothing to write yet.
            return;
        }

        csv.AppendLine($"{cycleInfo.CycleNo},({cycleInfo.AverageSpeed}),({cycleInfo.AverageVisionRange}),{(int)cycleInfo.AverageMaxAge},{cycleInfo.MaleCount},{cycleInfo.FemaleCount},{cycleInfo.KeklikCount}");

        File.WriteAllText(Application.dataPath + "/KeklikReport.csv", csv.ToString());
        cycleNo++;
    }
}

public class KeklikInfo
{
    public KeklikInfo(int id, float speed, float visionRange, float maxAge, bool genderIsMale, Color color)
    {
        Id = id;
        Speed = speed;
        VisionRange = visionRange;
        Color = color;
        GenderIsMale = genderIsMale;
        MaxAge = maxAge;
    }
    public int Id { get; set; }
    public float Speed { get; set; }
    public float VisionRange { get; set; }
    public float MaxAge { get; set; }
    public bool GenderIsMale { get; set; }
    public Color Color { get; set; }
}

public class CycleInfo
{
    public CycleInfo(int cycleNo, float averageSpeed, float averageVisionRange, float averageMaxAge, int keklikCount, int maleCount, int femaleCount)
    {
        CycleNo = cycleNo;
        AverageSpeed = averageSpeed;
        AverageVisionRange = averageVisionRange;
        KeklikCount = keklikCount;
        MaleCount = maleCount;
        FemaleCount = femaleCount;
        AverageMaxAge = averageMaxAge;
    }
    public int CycleNo { set; get; }
    public float AverageSpeed { set; get; }
    public float AverageVisionRange { set; get; }
    public float AverageMaxAge { set; get; }
    public int MaleCount { set; get; }
    public int FemaleCount { set; get; }
    public int KeklikCount { set; get; }
}