using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

// One entry in the Inspector list: one prefab + its category
[System.Serializable]
public class Item
{
    public GameObject prefab;     // Drag a prefab here
    public bool isKitchen;        // Tick = kitchen item (correct answer S)
                                  // Untick = tool (correct answer L)
    public bool isDangerous;      // Tick = dangerous item (for later analysis)
}

// Conditions for one single trial
public class Trial
{
    public Item item;
    public bool isNear;
    public string orientation;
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
    public string participantCode = "P001";   // Used only if no code is typed in
    [Min(1)] public int repetitions = 1;      // Applies to every item
    public float waitBetweenTrials = 1f;      // Seconds between trials

    [Header("UI")]
    public TextMeshProUGUI instructionText;   // Instruction text (inside the frame)
    public TMP_InputField participantInput;   // Participant code field (optional)

    // Orientation conditions (names are written to the CSV)
    // To use only two (e.g. right and left), remove one entry here
    private const string NORMAL = "normal";
    private const string ROTATION_Z_NEGATIVE = "rotZ_negated";
    private const string SCALE_X_NEGATIVE = "scaleX_negated";
    private readonly string[] orientations = { NORMAL, ROTATION_Z_NEGATIVE, SCALE_X_NEGATIVE };

    private readonly List<string[]> results = new List<string[]>();
    private bool nameEntered = false;

    void Start()
    {
        StartCoroutine(StartTask());
    }

    // First ask for the participant code, then run the task
    IEnumerator StartTask()
    {
        if (participantInput != null)
        {
            SetText("Write participant name and press Enter");
            participantInput.gameObject.SetActive(true);

            // Fires when the participant presses Enter inside the field
            participantInput.onSubmit.AddListener(OnNameSubmitted);
            participantInput.ActivateInputField();

            // Wait here until a name has been entered
            while (!nameEntered)
                yield return null;

            participantInput.onSubmit.RemoveListener(OnNameSubmitted);

            // Hide the field so S and L are not typed into it during the task
            participantInput.DeactivateInputField();
            participantInput.gameObject.SetActive(false);
        }

        SetText("S: Kitchen item\nL: Tool\nPress a key when the object appears.");
        yield return new WaitForSeconds(2f);   // Let the participant read the instructions

        yield return StartCoroutine(RunTask());
    }

    // Called when the participant presses Enter in the input field
    void OnNameSubmitted(string typed)
    {
        typed = typed.Trim();
        if (typed.Length > 0) participantCode = typed;
        nameEntered = true;
    }

    // Builds every trial, shuffles them into one random block, and runs them
    IEnumerator RunTask()
    {
        List<Trial> trials = new List<Trial>();

        foreach (Item item in items)
        {
            if (item.prefab == null) continue;

            // Same number of repetitions for every item
            for (int rep = 0; rep < repetitions; rep++)
            {
                // Every combination of distance and orientation
                foreach (bool isNear in new bool[] { true, false })
                {
                    foreach (string orientation in orientations)
                    {
                        trials.Add(new Trial { item = item, isNear = isNear, orientation = orientation });
                    }
                }
            }
        }

        // One single block: all trials mixed together
        Shuffle(trials);

        foreach (Trial trial in trials)
        {
            Transform target = trial.isNear ? nearPosition : farPosition;

            yield return StartCoroutine(ShowItem(trial.item, target, trial.isNear, trial.orientation));
            yield return new WaitForSeconds(waitBetweenTrials);
        }

        SaveResults();
    }

    // Creates one copy of the prefab, waits for S or L, then removes it
    IEnumerator ShowItem(Item item, Transform target, bool isNear, string orientation)
    {
        // Create the copy with the prefab's own rotation and scale
        GameObject obj = Instantiate(item.prefab, target.position, item.prefab.transform.rotation);

        // Freeze the copy BEFORE changing its scale, so the box collider never sees a negative scale
        FreezeCopy(obj);

        // Change only the value this trial needs
        ApplyOrientation(obj.transform, orientation);

        SetText("If you see Kitchen item press S  |  If you see Tool item press L");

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
            item.isDangerous ? "dangerous" : "safe",
            isNear ? "near" : "far",
            orientation,
            response,
            correct ? "1" : "0",
            Mathf.RoundToInt(reactionMs).ToString()
        });
    }

    // Turns off physics on the copy so it stays exactly where it is shown
    void FreezeCopy(GameObject obj)
    {
        // Colliders are not needed: the object is only displayed
        foreach (Collider c in obj.GetComponentsInChildren<Collider>())
            c.enabled = false;

        // Kinematic: gravity and forces cannot move or tilt it
        foreach (Rigidbody rb in obj.GetComponentsInChildren<Rigidbody>())
            rb.isKinematic = true;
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

    // Fisher-Yates shuffle, works for any list type
    void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            T temp = list[i];
            list[i] = list[j];
            list[j] = temp;
        }
    }

    // Saves all trials to a CSV file with a timestamp, so runs never overwrite each other
    void SaveResults()
    {
        string timestamp = System.DateTime.Now.ToString("yyyyMMdd_HHmmss");

        CSVYazici.Kaydet("task_" + participantCode + "_" + timestamp + ".csv",
        new string[] { "participant", "item", "category", "danger", "distance", "orientation", "response", "correct", "rt_ms" },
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