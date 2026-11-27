using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

// One entry in the Inspector list: one prefab + its category
[System.Serializable]
public class Item
{
    public GameObject prefab;   // Drag a prefab here
    public bool isKitchen;      // Tick = kitchen item (correct answer S)
                                // Untick = tool (correct answer L)
}

// File name must be ProjectManager.cs
public class ProjectManager : MonoBehaviour
{
    [Header("Positions")]
    public Transform nearPosition;      // Empty GameObject near the camera
    public Transform farPosition;       // Empty GameObject far from the camera

    [Header("Items (set Size to 10)")]
    public Item[] items = new Item[10];

    [Header("Settings")]
    public string participantCode = "P001";
    public float waitBetweenTrials = 1f;   // Seconds between objects

    [Header("UI")]
    public TextMeshProUGUI instructionText;   // Optional: drag a TMP text here

    // Orientation conditions (names are written to the CSV)
    private const string NORMAL = "normal";
    private const string ROTATION_Z_NEGATIVE = "rotZ_negated";
    private const string SCALE_X_NEGATIVE = "scaleX_negated";
    private readonly string[] orientations = { NORMAL, ROTATION_Z_NEGATIVE, SCALE_X_NEGATIVE };

    private readonly List<string[]> results = new List<string[]>();

    void Start()
    {
        SetText("S: Kitchen item\nL: Tool\nPress a key when the object appears.");
        StartCoroutine(RunTask());
    }

    // Runs all trials in random order
    IEnumerator RunTask()
    {
        List<Item> order = new List<Item>();
        foreach (Item item in items)
        {
            if (item.prefab != null) order.Add(item);
        }

        Shuffle(order);

        foreach (Item item in order)
        {
            bool isNear = Random.value < 0.5f;
            string orientation = orientations[Random.Range(0, orientations.Length)];
            Transform target = isNear ? nearPosition : farPosition;

            yield return StartCoroutine(ShowItem(item, target, isNear, orientation));
            yield return new WaitForSeconds(waitBetweenTrials);
        }

        SaveResults();
    }

    // Creates one copy of the prefab, waits for S or L, then removes it
    IEnumerator ShowItem(Item item, Transform target, bool isNear, string orientation)
    {
        // Create the copy with the prefab's own rotation and scale
        GameObject obj = Instantiate(item.prefab, target.position, item.prefab.transform.rotation);

        // Change only the value this trial needs
        ApplyOrientation(obj.transform, orientation);

        SetText("S: Kitchen item   |   L: Tool");

        // Start the timer and wait for the answer
        float startTime = Time.time;
        string response = "";

        while (response == "")
        {
            if (Input.GetKeyDown(KeyCode.S)) response = "S";
            if (Input.GetKeyDown(KeyCode.L)) response = "L";
            yield return null;   // Check again on the next frame
        }

        float reactionMs = (Time.time - startTime) * 1000f;
        Destroy(obj);

        // S should match kitchen, L should match tool
        bool correct = (response == "S") == item.isKitchen;

        results.Add(new string[] {
            participantCode,
            item.prefab.name,
            item.isKitchen ? "kitchen" : "tool",
            isNear ? "near" : "far",
            orientation,
            response,
            correct ? "1" : "0",
            Mathf.RoundToInt(reactionMs).ToString()
        });
    }

    // Applies the chosen change. Everything else stays as the prefab has it.
    void ApplyOrientation(Transform t, string orientation)
    {
        if (orientation == ROTATION_Z_NEGATIVE)
        {
            // Negate only the Z rotation
            Vector3 euler = t.eulerAngles;
            euler.z = -euler.z;
            t.eulerAngles = euler;
        }
        else if (orientation == SCALE_X_NEGATIVE)
        {
            // Negate only the X scale (mirror)
            Vector3 scale = t.localScale;
            scale.x = -scale.x;
            t.localScale = scale;
        }
        // NORMAL: no change
    }

    // Fisher-Yates shuffle
    void Shuffle(List<Item> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            Item temp = list[i];
            list[i] = list[j];
            list[j] = temp;
        }
    }

    // Saves all trials to a CSV file with a timestamp, so runs never overwrite each other
    void SaveResults()
    {
        string timestamp = System.DateTime.Now.ToString("yyyyMMdd_HHmmss");

        CSVYazici.Kaydet("task_" + participantCode + "_" + timestamp + ".csv",
            new string[] { "participant", "item", "category", "distance", "orientation", "response", "correct", "rt_ms" },
            results);

        SetText("Task finished. Thank you.");
        Debug.Log("Task finished. Results saved.");
    }

    // Sets the text only if a TMP field was assigned
    void SetText(string message)
    {
        if (instructionText != null)
            instructionText.text = message;
    }
}