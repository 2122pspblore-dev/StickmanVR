using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Builds a complete, original branching stick-figure adventure hub at runtime.
/// Add this component to an empty GameObject in a scene containing an XR Origin
/// and XR Interaction Manager. All geometry is generated from Unity primitives.
/// </summary>
public class StickmanVRBootstrap : MonoBehaviour
{
    [Header("Campaign")]
    [Min(1)] public int missionCount = 100;
    public float tileSpacing = 1.15f;
    public bool buildOnStart = true;

    [Header("Comfort")]
    public Color hubColor = new Color(0.08f, 0.12f, 0.19f);
    public Color accentColor = new Color(0.2f, 0.85f, 1f);

    private readonly List<GameObject> spawned = new List<GameObject>();
    private Transform worldRoot;
    private int activeMission = -1;
    private int completedCount;
    private GUIStyle hudStyle;

    private static readonly string[] Locations = {
        "Clockwork Museum", "Skyport Terminal", "Deep-Sea Lab", "Desert Relay",
        "Neon District", "Arctic Station", "Moon Outpost", "Jungle Vault",
        "Underground Archive", "Theatre of Secrets"
    };
    private static readonly string[] Objectives = {
        "Recover the missing blueprint", "Deliver the mystery package",
        "Find the vanished curator", "Restore the power core",
        "Retrieve the golden key", "Escape the locked exhibit",
        "Protect the prototype", "Decode the strange signal",
        "Rescue the stranded inventor", "Solve the midnight puzzle"
    };
    private static readonly string[] Approaches = { "THE SNEAKY PLAN", "THE BOLD PLAN", "THE ABSURD PLAN" };

    private void Start()
    {
        if (buildOnStart) BuildWorld();
    }

    [ContextMenu("Rebuild Stickman VR World")]
    public void BuildWorld()
    {
        for (int i = 0; i < spawned.Count; i++)
            if (spawned[i] != null) Destroy(spawned[i]);
        spawned.Clear();

        GameObject root = new GameObject("StickmanVR_GeneratedWorld");
        worldRoot = root.transform;
        spawned.Add(root);
        completedCount = PlayerPrefs.GetInt("StickmanVR_Completed", 0);
        activeMission = -1;

        BuildHub();
    }

    private void BuildHub()
    {
        MakeCube("Archive Floor", new Vector3(0, -0.15f, 0), new Vector3(24, 0.3f, 20), hubColor);
        MakeCube("Back Wall", new Vector3(0, 3, 9.8f), new Vector3(24, 6, 0.3f), new Color(.04f,.07f,.12f));
        MakeText("STICKMAN VR // MISSION ARCHIVE", new Vector3(0, 4.3f, 8.9f), 0.55f, accentColor);
        MakeText("100 ORIGINAL MINI-ADVENTURES  |  PICK ANY TILE", new Vector3(0, 3.65f, 8.9f), 0.22f, Color.white);

        for (int i = 0; i < missionCount; i++)
        {
            int col = i % 10;
            int row = i / 10;
            Vector3 p = new Vector3((col - 4.5f) * tileSpacing, 0.85f, 5.8f - row * 1.15f);
            CreateMissionTile(i, p);
        }

        CreateStickman(new Vector3(-8, 0, 1), "ARCHIVIST", new Color(.3f,.9f,1f));
        MakeText("Select a floating mission tile with your controller.", new Vector3(0, 0.25f, -7.5f), .28f, Color.white);
    }

    private void CreateMissionTile(int index, Vector3 position)
    {
        GameObject tile = MakeCube("Mission " + (index + 1), position,
            new Vector3(.92f,.38f,.72f), index < completedCount ? new Color(.12f,.55f,.3f) : accentColor);
        MakeTextOn(tile.transform, (index + 1).ToString("000"), new Vector3(0,.28f,-.02f), .2f, Color.black);
        XRSimpleInteractable interactable = tile.AddComponent<XRSimpleInteractable>();
        interactable.selectEntered.AddListener(_ => LaunchMission(index));
    }

    private void LaunchMission(int index)
    {
        activeMission = index;
        ClearMissionRoom();
        string location = Locations[index % Locations.Length];
        string objective = Objectives[(index / Locations.Length + index) % Objectives.Length];

        MakeCube("Mission Room Floor", new Vector3(0, -.1f, 0), new Vector3(12,.2f,10), new Color(.12f,.15f,.2f));
        MakeText("MISSION " + (index + 1).ToString("000"), new Vector3(0,3.1f,4.4f), .5f, accentColor);
        MakeText(location + " // " + objective, new Vector3(0,2.55f,4.4f), .25f, Color.white);
        CreateStickman(new Vector3(-2,0,1), "CONTACT", new Color(1f,.75f,.25f));
        CreateStickman(new Vector3(2,0,1), "MYSTERY FIGURE", new Color(.9f,.45f,.8f));

        string[] props = { "Odd Key", "Mystery Gadget", "Suspicious Sandwich" };
        for (int i = 0; i < props.Length; i++)
        {
            GameObject prop = GameObject.CreatePrimitive(PrimitiveType.Cube);
            prop.name = props[i];
            prop.transform.SetParent(worldRoot, false);
            prop.transform.position = new Vector3(-2 + i * 2, 1.1f, -1.2f);
            prop.transform.localScale = Vector3.one * .28f;
            prop.AddComponent<Rigidbody>().mass = .25f;
            prop.AddComponent<XRGrabInteractable>();
            spawned.Add(prop);
            MakeText(props[i], prop.transform.position + Vector3.up * .35f, .14f, Color.white);
        }

        for (int i = 0; i < 3; i++)
        {
            int choice = i;
            Vector3 p = new Vector3((i - 1) * 3.2f, .8f, -3.2f);
            GameObject station = MakeCube("Choice " + (i + 1), p, new Vector3(2.6f,.65f,1.2f),
                i == 0 ? new Color(.15f,.55f,.35f) : i == 1 ? new Color(.2f,.4f,.8f) : new Color(.65f,.3f,.7f));
            MakeTextOn(station.transform, Approaches[i], new Vector3(0,.45f,-.02f), .18f, Color.white);
            XRSimpleInteractable click = station.AddComponent<XRSimpleInteractable>();
            click.selectEntered.AddListener(_ => ResolveChoice(index, choice));
        }

        GameObject back = MakeCube("Return to Archive", new Vector3(0,.6f,-4.6f), new Vector3(2.4f,.45f,.55f), Color.gray);
        MakeTextOn(back.transform, "RETURN TO ARCHIVE", new Vector3(0,.34f,0), .15f, Color.white);
        back.AddComponent<XRSimpleInteractable>().selectEntered.AddListener(_ => BuildWorld());
    }

    private void ResolveChoice(int mission, int choice)
    {
        string[] results = {
            "A flawless sneak... mostly. You found a secret shortcut!",
            "You went all in. The plan worked, with a spectacular detour.",
            "Nobody expected that. Somehow, the sandwich saved the day."
        };
        bool firstClear = PlayerPrefs.GetInt("StickmanVR_Mission_" + mission, 0) == 0;
        PlayerPrefs.SetInt("StickmanVR_Mission_" + mission, 1);
        if (firstClear) completedCount++;
        PlayerPrefs.SetInt("StickmanVR_Completed", completedCount);
        PlayerPrefs.Save();

        ClearMissionRoom();
        MakeCube("Ending Floor", new Vector3(0,-.1f,0), new Vector3(10,.2f,8), hubColor);
        MakeText(choice == 0 ? "SNEAKY SUCCESS!" : choice == 1 ? "BOLD SUCCESS!" : "CHAOS SUCCESS!",
            new Vector3(0,2.5f,2.8f), .55f, accentColor);
        MakeText(results[choice], new Vector3(0,1.8f,2.8f), .24f, Color.white);
        MakeText("MISSIONS COMPLETED: " + completedCount + " / " + missionCount,
            new Vector3(0,1.1f,2.8f), .22f, Color.white);
        GameObject back = MakeCube("Back to Archive", new Vector3(0,.6f,-2), new Vector3(3,.5f,1), accentColor);
        MakeTextOn(back.transform, "BACK TO ARCHIVE", new Vector3(0,.4f,0), .18f, Color.black);
        back.AddComponent<XRSimpleInteractable>().selectEntered.AddListener(_ => BuildWorld());
    }

    private void ClearMissionRoom()
    {
        // Keep the root and destroy all generated children; rebuild hub only when requested.
        for (int i = worldRoot.childCount - 1; i >= 0; i--)
            Destroy(worldRoot.GetChild(i).gameObject);
    }

    private GameObject MakeCube(string name, Vector3 position, Vector3 scale, Color color)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(worldRoot, false);
        go.transform.position = position;
        go.transform.localScale = scale;
        Renderer renderer = go.GetComponent<Renderer>();
        renderer.material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
        renderer.material.color = color;
        spawned.Add(go);
        return go;
    }

    private void CreateStickman(Vector3 p, string label, Color color)
    {
        GameObject person = new GameObject(label);
        person.transform.SetParent(worldRoot, false);
        person.transform.position = p;
        spawned.Add(person);
        MakePart(person.transform, PrimitiveType.Sphere, new Vector3(0,1.65f,0), new Vector3(.38f,.38f,.38f), color);
        MakePart(person.transform, PrimitiveType.Capsule, new Vector3(0,1.05f,0), new Vector3(.22f,.75f,.18f), Color.white);
        MakePart(person.transform, PrimitiveType.Cylinder, new Vector3(-.22f,.45f,0), new Vector3(.07f,.55f,.07f), Color.white).transform.localRotation = Quaternion.Euler(0,0,12);
        MakePart(person.transform, PrimitiveType.Cylinder, new Vector3(.22f,.45f,0), new Vector3(.07f,.55f,.07f), Color.white).transform.localRotation = Quaternion.Euler(0,0,-12);
        MakeText(label, p + new Vector3(0,2.05f,0), .16f, color);
    }

    private GameObject MakePart(Transform parent, PrimitiveType type, Vector3 localPos, Vector3 scale, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPos;
        part.transform.localScale = scale;
        part.GetComponent<Renderer>().material.color = color;
        Collider c = part.GetComponent<Collider>();
        if (c != null) c.enabled = false;
        return part;
    }

    private void MakeText(string value, Vector3 position, float size, Color color)
    {
        GameObject go = new GameObject("Label: " + value);
        go.transform.SetParent(worldRoot, false);
        go.transform.position = position;
        go.transform.rotation = Quaternion.identity;
        TextMesh mesh = go.AddComponent<TextMesh>();
        mesh.text = value;
        mesh.fontSize = 64;
        mesh.characterSize = size / 4f;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.color = color;
        spawned.Add(go);
    }

    private void MakeTextOn(Transform parent, string value, Vector3 localPos, float size, Color color)
    {
        GameObject go = new GameObject("Label: " + value);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = Quaternion.identity;
        TextMesh mesh = go.AddComponent<TextMesh>();
        mesh.text = value;
        mesh.fontSize = 64;
        mesh.characterSize = size / 4f;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.color = color;
    }

    private void OnGUI()
    {
        if (hudStyle == null)
        {
            hudStyle = new GUIStyle(GUI.skin.label) { fontSize = 20, normal = { textColor = Color.white } };
        }
        GUI.Label(new Rect(16, 16, 500, 34), "STICKMAN VR  |  COMPLETED " + completedCount + " / " + missionCount, hudStyle);
    }
}
