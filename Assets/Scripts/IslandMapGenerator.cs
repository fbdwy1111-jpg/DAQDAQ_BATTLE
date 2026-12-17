using UnityEngine;

// Step 2: creates a lightweight greybox island map from Unity primitives.
// Add this component to an empty GameObject and press Play.
public class IslandMapGenerator : MonoBehaviour
{
    [Header("Map size")]
    public int mapSize = 180;
    public int roadWidth = 12;
    public int buildingCount = 18;
    public int treeCount = 90;
    public int rockCount = 35;
    public int seed = 1234;

    [Header("Optional materials")]
    public Material groundMaterial;
    public Material roadMaterial;
    public Material buildingMaterial;
    public Material treeMaterial;

    void Start()
    {
        Random.InitState(seed);
        CreateGround();
        CreateRoads();
        CreateBuildings();
        CreateTrees();
        CreateRocks();
    }

    void CreateGround()
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Island_Ground";
        ground.transform.SetParent(transform);
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(mapSize / 10f, 1, mapSize / 10f);
        Apply(ground, groundMaterial, new Color(0.30f, 0.42f, 0.27f));
    }

    void CreateRoads()
    {
        MakeRoad("Main_Road", new Vector3(0, 0.04f, 0), new Vector3(roadWidth, 0.08f, mapSize * 0.9f));
        MakeRoad("Cross_Road", new Vector3(0, 0.05f, 0), new Vector3(mapSize * 0.75f, 0.08f, roadWidth));
    }

    void MakeRoad(string roadName, Vector3 pos, Vector3 scale)
    {
        GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = roadName;
        road.transform.SetParent(transform);
        road.transform.position = pos;
        road.transform.localScale = scale;
        Apply(road, roadMaterial, new Color(0.18f, 0.19f, 0.20f));
    }

    void CreateBuildings()
    {
        for (int i = 0; i < buildingCount; i++)
        {
            Vector2 p = RandomPoint();
            if (Mathf.Abs(p.x) < roadWidth * 1.4f || Mathf.Abs(p.y) < roadWidth * 1.4f)
                continue;

            float w = Random.Range(7f, 14f);
            float h = Random.Range(5f, 16f);
            float d = Random.Range(7f, 14f);
            GameObject b = GameObject.CreatePrimitive(PrimitiveType.Cube);
            b.name = "Building_" + i;
            b.transform.SetParent(transform);
            b.transform.position = new Vector3(p.x, h / 2f, p.y);
            b.transform.localScale = new Vector3(w, h, d);
            Apply(b, buildingMaterial, new Color(Random.Range(.35f,.65f), Random.Range(.32f,.55f), Random.Range(.25f,.42f)));
        }
    }

    void CreateTrees()
    {
        for (int i = 0; i < treeCount; i++)
        {
            Vector2 p = RandomPoint();
            if (Mathf.Abs(p.x) < roadWidth * 1.2f || Mathf.Abs(p.y) < roadWidth * 1.2f)
                continue;

            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Tree_Trunk_" + i;
            trunk.transform.SetParent(transform);
            trunk.transform.position = new Vector3(p.x, 1.5f, p.y);
            trunk.transform.localScale = new Vector3(.45f, 1.5f, .45f);
            Apply(trunk, null, new Color(.28f,.17f,.09f));

            GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crown.name = "Tree_Crown_" + i;
            crown.transform.SetParent(transform);
            crown.transform.position = new Vector3(p.x, 4f, p.y);
            crown.transform.localScale = new Vector3(3.4f, 3.2f, 3.4f);
            Apply(crown, treeMaterial, new Color(.16f,.34f,.15f));
        }
    }

    void CreateRocks()
    {
        for (int i = 0; i < rockCount; i++)
        {
            Vector2 p = RandomPoint();
            GameObject rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rock.name = "Rock_" + i;
            rock.transform.SetParent(transform);
            rock.transform.position = new Vector3(p.x, .7f, p.y);
            rock.transform.localScale = new Vector3(Random.Range(1f,3f), Random.Range(.8f,2f), Random.Range(1f,2.5f));
            Apply(rock, null, new Color(.34f,.35f,.32f));
        }
    }

    Vector2 RandomPoint()
    {
        float limit = mapSize * .43f;
        return new Vector2(Random.Range(-limit, limit), Random.Range(-limit, limit));
    }

    void Apply(GameObject obj, Material material, Color fallback)
    {
        Renderer r = obj.GetComponent<Renderer>();
        if (!r) return;
        if (material) r.sharedMaterial = material;
        else r.material.color = fallback;
    }
}
