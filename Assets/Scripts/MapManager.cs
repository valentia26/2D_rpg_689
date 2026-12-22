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

    [SerializeField]
    private AreaExit[] areaExits;
    public AreaExit[] AreaExits { get { return areaExits; } }

    [SerializeField]
    private Hero[] heroes;
    public Hero[] Heroes { get { return heroes; } set { heroes = value; } }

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
        if (Setting.isWarping)
            MovePlayerToSpawnPoint();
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
    private void MovePlayerToSpawnPoint()
    {
        int id = Setting.enterPointId;
        player.transform.position = areaExits[id].SpawnPoint.transform.position;
        Setting.isWarping = false;
    }
   
}
