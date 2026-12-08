using UnityEngine;
using UnityEngine.Tilemaps;
public class MapManager : MonoBehaviour
{
    [SerializeField]
    private Player player;
    public Player Player { get { return player; } }

    [SerializeField]
    private Tilemap theMap;
    public Tilemap TheMap { get { return theMap; } }

    [SerializeField]
    private GameObject playerPrefab;

    public static MapManager instance;

    public Player FindPlayer()
    {
        return FindAnyObjectByType<Player>();
    }
    void Awake()
    {
        instance = this;

        if (Setting.isNewGame)
            GeneratePlayer();
        else
            player = FindPlayer();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void GeneratePlayer()
    {
        GameObject playerObj = Instantiate(playerPrefab);
        player = playerObj.GetComponent<Player>();

        Setting.isNewGame = false;
    }
}
