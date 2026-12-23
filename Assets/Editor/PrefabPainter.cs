using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class PrefabPainter : EditorWindow
{
    enum BrushMode { Off, Paint, Erase }

    GameObject prefabToPaint;
    Transform parentTransform;
    Terrain targetTerrain;
    BrushMode currentMode = BrushMode.Off;

    bool randomRotation = true;
    float minScale = 0.85f;
    float maxScale = 1.15f;
    float yOffset = -0.1f;
    float minDistance = 3.0f;
    float trunkCheckRadius = 0.8f;

    // Ustawienia gumki (usuwania)
    float eraserRadius = 5.0f;

    // Opcje do masowego generowania
    int treeCount = 50;
    bool keepExistingTrees = true;

    [MenuItem("Tools/Prefab Painter")]
    public static void ShowWindow()
    {
        GetWindow<PrefabPainter>("Prefab Painter");
    }

    void OnEnable()
    {
        SceneView.duringSceneGui += OnSceneGUI;
        if (targetTerrain == null)
            targetTerrain = Terrain.activeTerrain;
    }

    void OnDisable() => SceneView.duringSceneGui -= OnSceneGUI;

    void OnGUI()
    {
        GUILayout.Label("Malowanie i Usuwanie Prefabów na Terrain", EditorStyles.boldLabel);
        targetTerrain = (Terrain)EditorGUILayout.ObjectField("Teren (Terrain)", targetTerrain, typeof(Terrain), true);
        prefabToPaint = (GameObject)EditorGUILayout.ObjectField("Prefab drzewa", prefabToPaint, typeof(GameObject), false);
        parentTransform = (Transform)EditorGUILayout.ObjectField("Rodzic (np. pusty obiekt Drzewa)", parentTransform, typeof(Transform), true);

        EditorGUILayout.Space(6);
        randomRotation = EditorGUILayout.Toggle("Losowy obrót (oś Y)", randomRotation);
        minScale = EditorGUILayout.FloatField("Min skala", minScale);
        maxScale = EditorGUILayout.FloatField("Max skala", maxScale);
        yOffset = EditorGUILayout.FloatField("Offset Y (wysokość)", yOffset);
        trunkCheckRadius = EditorGUILayout.FloatField("Promień podstawy pnia (zbocze)", trunkCheckRadius);
        minDistance = EditorGUILayout.FloatField("Min odległość między drzewami", minDistance);

        EditorGUILayout.Space(8);
        GUILayout.Label("Tryb pędzla w oknie Scene", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();

        GUI.backgroundColor = currentMode == BrushMode.Off ? Color.gray : Color.white;
        if (GUILayout.Button("Wyłączony", GUILayout.Height(28)))
            currentMode = BrushMode.Off;

        GUI.backgroundColor = currentMode == BrushMode.Paint ? Color.green : Color.white;
        if (GUILayout.Button("Malowanie (LPM)", GUILayout.Height(28)))
            currentMode = BrushMode.Paint;

        GUI.backgroundColor = currentMode == BrushMode.Erase ? new Color(1f, 0.45f, 0.45f) : Color.white;
        if (GUILayout.Button("Usuwanie (Gumka)", GUILayout.Height(28)))
            currentMode = BrushMode.Erase;

        EditorGUILayout.EndHorizontal();
        GUI.backgroundColor = Color.white;

        if (currentMode == BrushMode.Erase)
        {
            eraserRadius = EditorGUILayout.Slider("Promień gumki (m)", eraserRadius, 1f, 30f);
            EditorGUILayout.HelpBox("Przytrzymaj i przeciągaj LPM po terenie, aby usuwać drzewa będące dziećmi obiektu Rodzic.", MessageType.Warning);
        }

        // Sekcja automatycznego wypełniania
        EditorGUILayout.Space(12);
        GUILayout.Label("Automatyczne wypełnianie terenu", EditorStyles.boldLabel);
        treeCount = EditorGUILayout.IntField("Ile drzew wygenerować", treeCount);
        keepExistingTrees = EditorGUILayout.Toggle("Zostaw istniejące drzewa", keepExistingTrees);

        GUI.backgroundColor = new Color(0.6f, 0.9f, 1f);
        if (GUILayout.Button("Wypełnij teren drzewami", GUILayout.Height(30)))
        {
            FillTerrainWithTrees();
        }
        GUI.backgroundColor = Color.white;

        EditorGUILayout.HelpBox("Aby uniknąć nachodzenia drzew i ułatwić ich usuwanie gumką, przypisz pusty obiekt (np. Drzewa) w polu Rodzic.", MessageType.Info);
    }

    void FillTerrainWithTrees()
    {
        if (targetTerrain == null)
            targetTerrain = Terrain.activeTerrain;

        if (targetTerrain == null || prefabToPaint == null)
        {
            EditorUtility.DisplayDialog("Brak danych", "Przypisz najpierw Terrain oraz Prefab drzewa!", "OK");
            return;
        }

        if (!keepExistingTrees && parentTransform != null)
        {
            for (int i = parentTransform.childCount - 1; i >= 0; i--)
            {
                Undo.DestroyObjectImmediate(parentTransform.GetChild(i).gameObject);
            }
        }

        TerrainData terrainData = targetTerrain.terrainData;
        Vector3 terrainPos = targetTerrain.transform.position;
        Vector3 terrainSize = terrainData.size;

        List<Vector2> placedPositions = new List<Vector2>();
        if (keepExistingTrees && parentTransform != null)
        {
            foreach (Transform child in parentTransform)
            {
                placedPositions.Add(new Vector2(child.position.x, child.position.z));
            }
        }

        int spawned = 0;
        int maxAttempts = Mathf.Max(treeCount * 20, 100);
        int attempts = 0;

        while (spawned < treeCount && attempts < maxAttempts)
        {
            attempts++;

            float randomX = terrainPos.x + Random.Range(0f, terrainSize.x);
            float randomZ = terrainPos.z + Random.Range(0f, terrainSize.z);
            Vector2 candidate2D = new Vector2(randomX, randomZ);

            if (minDistance > 0f && IsTooCloseToList(candidate2D, placedPositions))
                continue;

            float heightY = GetLowestHeightAround(targetTerrain, randomX, randomZ, trunkCheckRadius);
            Vector3 spawnPos = new Vector3(randomX, heightY + yOffset, randomZ);

            SpawnPrefab(spawnPos);
            placedPositions.Add(candidate2D);
            spawned++;
        }

        Debug.Log($"Wygenerowano {spawned} / {treeCount} drzew (prób: {attempts}).");
    }

    float GetLowestHeightAround(Terrain terrain, float x, float z, float radius)
    {
        float terrainPosY = terrain.transform.position.y;
        float hCenter = terrain.SampleHeight(new Vector3(x, 0f, z));
        float hRight  = terrain.SampleHeight(new Vector3(x + radius, 0f, z));
        float hLeft   = terrain.SampleHeight(new Vector3(x - radius, 0f, z));
        float hFwd    = terrain.SampleHeight(new Vector3(x, 0f, z + radius));
        float hBack   = terrain.SampleHeight(new Vector3(x, 0f, z - radius));

        float minH = Mathf.Min(hCenter, hRight, hLeft, hFwd, hBack);
        return minH + terrainPosY;
    }

    bool IsTooCloseToList(Vector2 candidate, List<Vector2> positions)
    {
        for (int i = 0; i < positions.Count; i++)
        {
            if (Vector2.Distance(candidate, positions[i]) < minDistance)
                return true;
        }
        return false;
    }

    void SpawnPrefab(Vector3 spawnPos)
    {
        GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(prefabToPaint);
        obj.transform.position = spawnPos;

        if (randomRotation)
            obj.transform.rotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);

        float scale = Random.Range(minScale, maxScale);
        obj.transform.localScale = Vector3.one * scale;

        if (parentTransform != null)
            obj.transform.SetParent(parentTransform);

        Undo.RegisterCreatedObjectUndo(obj, "Paint/Fill Prefab");
    }

    void EraseTreesInRadius(Vector3 center)
    {
        if (parentTransform == null) return;

        Vector2 center2D = new Vector2(center.x, center.z);
        for (int i = parentTransform.childCount - 1; i >= 0; i--)
        {
            Transform child = parentTransform.GetChild(i);
            Vector2 child2D = new Vector2(child.position.x, child.position.z);

            if (Vector2.Distance(center2D, child2D) <= eraserRadius)
            {
                Undo.DestroyObjectImmediate(child.gameObject);
            }
        }
    }

    void OnSceneGUI(SceneView sceneView)
    {
        if (currentMode == BrushMode.Off) return;

        if (targetTerrain == null)
            targetTerrain = Terrain.activeTerrain;

        if (targetTerrain == null) return;

        TerrainCollider terrainCollider = targetTerrain.GetComponent<TerrainCollider>();
        if (terrainCollider == null) return;

        Event e = Event.current;
        Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);

        // Blokuje zaznaczanie innych obiektów podczas malowania / usuwania
        int controlId = GUIUtility.GetControlID(FocusType.Passive);
        if (!e.alt)
        {
            HandleUtility.AddDefaultControl(controlId);
        }

        if (terrainCollider.Raycast(ray, out RaycastHit hit, 1000f))
        {
            if (currentMode == BrushMode.Erase)
            {
                // Rysuj czerwony okrąg zasięgu gumki na terenie
                Handles.color = new Color(1f, 0.2f, 0.2f, 0.9f);
                Handles.DrawWireDisc(hit.point, hit.normal, eraserRadius);
                Handles.color = new Color(1f, 0.2f, 0.2f, 0.15f);
                Handles.DrawSolidDisc(hit.point, hit.normal, eraserRadius);
                sceneView.Repaint();

                if ((e.type == EventType.MouseDown || e.type == EventType.MouseDrag) && e.button == 0 && !e.alt)
                {
                    EraseTreesInRadius(hit.point);
                    e.Use();
                }
            }
            else if (currentMode == BrushMode.Paint && prefabToPaint != null)
            {
                // Podgląd zielonego punktu stawiania drzewa
                Handles.color = new Color(0.2f, 1f, 0.2f, 0.8f);
                Handles.DrawWireDisc(hit.point, hit.normal, Mathf.Max(0.5f, minDistance * 0.5f));
                sceneView.Repaint();

                if (e.type == EventType.MouseDown && e.button == 0 && !e.alt)
                {
                    float heightY = GetLowestHeightAround(targetTerrain, hit.point.x, hit.point.z, trunkCheckRadius);
                    Vector3 spawnPos = new Vector3(hit.point.x, heightY + yOffset, hit.point.z);

                    if (IsTooClose(spawnPos))
                    {
                        e.Use();
                        return;
                    }

                    SpawnPrefab(spawnPos);
                    e.Use();
                }
            }
        }
    }

    bool IsTooClose(Vector3 position)
    {
        if (minDistance <= 0f) return false;

        if (parentTransform != null)
        {
            Vector2 a = new Vector2(position.x, position.z);
            foreach (Transform child in parentTransform)
            {
                Vector2 b = new Vector2(child.position.x, child.position.z);
                if (Vector2.Distance(a, b) < minDistance)
                    return true;
            }
            return false;
        }

        Collider[] hits = Physics.OverlapSphere(position, minDistance);
        foreach (Collider col in hits)
        {
            if (col.GetComponent<TerrainCollider>() == null)
                return true;
        }
        return false;
    }
}