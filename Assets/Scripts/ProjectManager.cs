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
    // Static reference so the hand scripts can reach this manager
    public static ProjectManager Instance;

    [Header("Positions")]
    public Transform nearPosition;      // Empty GameObject near the camera
    public Transform farPosition;       // Empty GameObject far from the camera

    [Header("Hands")]
    public Transform leftHand;          // Cube at the left hand position
    public Transform rightHand;         // Cube at the right hand position
    public float moveSpeed = 2f;        // Meters per second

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
    // To use only two, remove one entry here
    private const string NORMAL = "normal";
    private const string ROTATION_Z_NEGATIVE = "rotZ_negated";
    private const string ROTATION_Y_180 = "rotY_180";
    private readonly string[] orientations = { NORMAL, ROTATION_Z_NEGATIVE, ROTATION_Y_180 };

    private readonly List<string[]> results = new List<string[]>();  
    private bool nameEntered = false;

    // Set by the hand triggers when a copy touches a hand
    private GameObject touchedObject;
    private string touchedSide = "";

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        StartCoroutine(StartTask());
    }

    // Called by the Touch script when a copy touches a hand
    public void ObjectTouched(GameObject obj, string side)
    {
        touchedObject = obj;
        touchedSide = side;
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

    // Shows one copy, waits for S or L, then sends it to the hand matching the answer
    IEnumerator ShowItem(Item item, Transform target, bool isNear, string orientation)
    {
        // Create the copy with the prefab's own rotation and scale
        GameObject obj = Instantiate(item.prefab, target.position, item.prefab.transform.rotation);

        // Freeze the copy BEFORE changing its orientation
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

        // S sends the object to the left hand, L sends it to the right hand
        string handSide = response == "S" ? "left" : "right";
        Transform hand = handSide == "left" ? leftHand : rightHand;

        // Move toward the hand until it is touched (or time runs out)
        yield return StartCoroutine(MoveToHand(obj, hand));

        string hitHand = touchedSide == "" ? "none" : touchedSide;

        // S should match kitchen, L should match tool
        bool correct = (response == "S") == item.isKitchen;

        results.Add(new string[] {
            participantCode,
            item.prefab.name,
            item.isKitchen ? "kitchen" : "tool",
            item.isDangerous ? "dangerous" : "safe",
            isNear ? "near" : "far",
            orientation,
            handSide,
            hitHand,
            response,
            correct ? "1" : "0",
            Mathf.RoundToInt(reactionMs).ToString()
        });
    }

    // Moves the object toward the chosen hand until a hand touches it, then removes it
IEnumerator MoveToHand(GameObject obj, Transform hand)
{
    touchedObject = null;
    touchedSide = "";

    float timeout = 2f;      // Seconds before the object is removed anyway
    float graceTime = 0.3f;  // Touches in the first moments are ignored
    float elapsed = 0f;

    while (elapsed < timeout)
    {
        if (elapsed < graceTime)
        {
            touchedObject = null;
            touchedSide = "";
        }
        else if (touchedObject == obj)
        {
            break;   // A real touch after the grace period
        }

        obj.transform.position = Vector3.MoveTowards(
            obj.transform.position, hand.position, moveSpeed * Time.deltaTime);

        elapsed += Time.deltaTime;
        yield return null;
    }

    Destroy(obj);   // Remove it from the Hierarchy right away
}

    // Only the Rigidbody is frozen, so physics cannot move the copy.
    // Colliders stay ON so the hand triggers can detect contact.
    void FreezeCopy(GameObject obj)
    {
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
        else if (orientation == ROTATION_Y_180)
        {
            // Turn around the Y axis: the object now faces the other direction
            t.Rotate(0f, 180f, 0f, Space.Self);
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
            new string[] { "participant", "item", "category", "danger", "distance", "orientation", "hand", "hit_hand", "response", "correct", "rt_ms" },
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