using UnityEditor;
using UnityEngine;

public class BasicObjectSpawner : EditorWindow
{
       
    string objectBaseName = "";         // stores the base name
    int objectID = 1;                   // gives each object a unique ID 
    GameObject objectToSpawn;           // reference to the prefab when spawned
    float objectScale;                  // controls the scale
    float spawnRadius = 5f;             // maximum distance from the center

    [MenuItem("Tools/Basic Object Spawner")]
    public static void ShowWindow()
    {
        //GetWindow is a method from the EditorWindow class
        GetWindow(typeof(BasicObjectSpawner));      
    }
    // Draw and manage the custom editor window interface where the user inputs spawn settings
    private void OnGUI()
    {
        GUILayout.Label("Spawn New Object", EditorStyles.boldLabel);
        
        objectBaseName = EditorGUILayout.TextField("Base Name", objectBaseName);
        objectID = EditorGUILayout.IntField("Object ID", objectID);
        objectScale = EditorGUILayout.Slider("Object Scale", objectScale, 0.5f, 3f);
        spawnRadius = EditorGUILayout.FloatField("Spawn Radius", spawnRadius);
        objectToSpawn = EditorGUILayout.ObjectField("Prefab to Spawn", objectToSpawn, typeof(GameObject), false) as GameObject;

        if (GUILayout.Button("Spawn Object"))
        {
            SpawnObject();
        }
    }
    // Confirm user input, calculate a random spawn position, create the object, and apply naming and scale
    private void SpawnObject()
    {
        if(objectToSpawn == null)
        {
            Debug.LogError("Error: Please assign an object to be spawned.");
            return;
        }
        if (objectBaseName == string.Empty) {
            Debug.LogError("Error: Please enter a base name for the object.");
            return;
        }

        Vector2 spawnCircle = Random.insideUnitCircle * spawnRadius;
        Vector3 spawnPos = new Vector3(spawnCircle.x, 0f, spawnCircle.y);

        GameObject newObject = Instantiate(objectToSpawn, spawnPos, Quaternion.identity);
        newObject.name = objectBaseName + objectID;
        newObject.transform.localScale = Vector3.one * objectScale;

        objectID++;
    }
}
