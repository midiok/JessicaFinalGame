using UnityEngine;

public class SimpleTreeConverter : MonoBehaviour
{
    public Terrain terrain;

    void Start()
    {
        if (terrain == null)
            terrain = GetComponent<Terrain>();

        ConvertNow();
    }

    void ConvertNow()
    {
        if (terrain == null || terrain.terrainData == null)
        {
            Debug.LogError("No terrain found!");
            return;
        }

        Debug.Log("Starting conversion...");

        // Создаем родителя для новых деревьев
        GameObject newTreesParent = new GameObject("Real_Trees_With_Colliders");
        newTreesParent.transform.parent = terrain.transform;

        // Получаем все деревья террейна
        TreeInstance[] allTrees = terrain.terrainData.treeInstances;
        TreePrototype[] treePrototypes = terrain.terrainData.treePrototypes;

        Debug.Log($"Found {allTrees.Length} trees on terrain");

        int convertedCount = 0;

        for (int i = 0; i < allTrees.Length; i++)
        {
            TreeInstance tree = allTrees[i];

            // Проверяем индекс префаба
            if (tree.prototypeIndex >= treePrototypes.Length ||
                treePrototypes[tree.prototypeIndex].prefab == null)
                continue;

            // Получаем префаб
            GameObject treePrefab = treePrototypes[tree.prototypeIndex].prefab;

            // Конвертируем позицию
            Vector3 worldPosition = TerrainToWorldPosition(tree.position);

            // Создаем дерево
            GameObject newTree = Instantiate(treePrefab, worldPosition,
                Quaternion.Euler(0f, tree.rotation * Mathf.Rad2Deg, 0f),
                newTreesParent.transform);

            // Применяем масштаб
            newTree.transform.localScale = new Vector3(
                tree.widthScale,
                tree.heightScale,
                tree.widthScale
            );

            convertedCount++;

            // Выводим прогресс каждые 100 деревьев
            if (i % 100 == 0)
                Debug.Log($"Converted {i} of {allTrees.Length} trees");
        }

        Debug.Log($"SUCCESS! Converted {convertedCount} trees with colliders!");

        // Очищаем деревья с террейна (опционально)
        // ClearTerrainTrees();
    }

    Vector3 TerrainToWorldPosition(Vector3 terrainPosition)
    {
        Vector3 worldPosition = Vector3.Scale(terrainPosition, terrain.terrainData.size)
                              + terrain.transform.position;
        worldPosition.y = terrain.SampleHeight(worldPosition);
        return worldPosition;
    }

    void ClearTerrainTrees()
    {
        // Очищаем массив деревьев на террейне
        terrain.terrainData.treeInstances = new TreeInstance[0];
        Debug.Log("Cleared trees from terrain");
    }

    // Кнопка в инспекторе
    [ContextMenu("⚠️ CONVERT TREES NOW ⚠️")]
    void ConvertFromInspector()
    {
        ConvertNow();
    }
}