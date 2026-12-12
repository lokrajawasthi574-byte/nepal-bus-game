using UnityEngine;

public class EnvironmentManager : MonoBehaviour
{
    [Header("🌳 Tree Setup")]
    public GameObject[] treePrefabs;   // Yaha 3-4 wota tree model drag garnu
    public Transform[] spawnPoints;    // Sadak ko kinara ma tree rakhne points
    public int treesPerPoint = 2;      // Euta point ma kati wota tree

    [Header("🍃 Wind Animation")]
    public bool windEnabled = true;
    public float windStrength = 2f;    // Kati hallekhane
    public float windSpeed = 1.5f;     // Kati chito hallekhane
    private float windTimer = 0f;

    [Header("🌗 Day/Night Leaf Color")]
    public Material treeMaterial;      // Tree ko material (leaf color change)
    public Color dayLeafColor = new Color(0.2f, 0.6f, 0.2f);   // Hariyo
    public Color nightLeafColor = new Color(0.1f, 0.25f, 0.1f); // Dhimto hariyo
    public Color sunsetLeafColor = new Color(0.6f, 0.4f, 0.1f); // Bire ko rang

    private GameObject[] spawnedTrees;

    void Start()
    {
        SpawnAllTrees();
    }

    void SpawnAllTrees()
    {
        if (treePrefabs.Length == 0 || spawnPoints.Length == 0) return;

        int totalTrees = spawnPoints.Length * treesPerPoint;
        spawnedTrees = new GameObject[totalTrees];
        int index = 0;

        foreach (Transform point in spawnPoints)
        {
            for (int i = 0; i < treesPerPoint; i++)
            {
                GameObject tree = Instantiate(
                    treePrefabs[Random.Range(0, treePrefabs.Length)],
                    point.position + Random.insideUnitSphere * 2f,
                    Quaternion.Euler(0, Random.Range(0, 360), 0)
                );
                tree.transform.SetParent(transform);
                spawnedTrees[index++] = tree;
            }
        }
    }

    void Update()
    {
        if (windEnabled) AnimateWind();
    }

    void AnimateWind()
    {
        windTimer += Time.deltaTime * windSpeed;
        float sway = Mathf.Sin(windTimer) * windStrength;

        foreach (GameObject tree in spawnedTrees)
        {
            if (tree != null)
            {
                // Tree ko top hallekhne (rotation wobble)
                tree.transform.localRotation = Quaternion.Euler(sway, 0, sway * 0.5f);
            }
        }
    }

    // Day/Night anusar tree ko rang change garne
    public void SetTimeOfDay(float dayFactor) // 0 = raat, 0.5 = sunset, 1 = din
    {
        if (treeMaterial == null) return;

        Color targetColor;
        if (dayFactor > 0.7f) targetColor = dayLeafColor;
        else if (dayFactor > 0.3f) targetColor = sunsetLeafColor;
        else targetColor = nightLeafColor;

        treeMaterial.color = Color.Lerp(treeMaterial.color, targetColor, Time.deltaTime * 2f);
    }
} 
