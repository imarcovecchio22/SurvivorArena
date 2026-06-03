using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Pool genérico basado en prefabs.
/// Uso: ObjectPool.Instance.Get(prefab, pos, rot) / ObjectPool.Instance.Return(obj)
/// Setup: añadir este componente a cualquier GameObject en GameScene.
/// </summary>
public class ObjectPool : MonoBehaviour
{
    public static ObjectPool Instance { get; private set; }

    private readonly Dictionary<GameObject, Queue<GameObject>> _pools = new();

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    // ---------------------------------------------------------------
    // API pública
    // ---------------------------------------------------------------

    /// <summary>Devuelve una instancia activa del prefab, reutilizando del pool si hay disponible.</summary>
    public GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null)
    {
        if (!_pools.TryGetValue(prefab, out var queue))
        {
            queue = new Queue<GameObject>();
            _pools[prefab] = queue;
        }

        GameObject obj;
        if (queue.Count > 0)
        {
            obj = queue.Dequeue();
            obj.transform.SetParent(parent, false);
            obj.transform.SetPositionAndRotation(position, rotation);
            obj.SetActive(true);
        }
        else
        {
            obj = Instantiate(prefab, position, rotation, parent);
            obj.AddComponent<PooledObject>().SourcePrefab = prefab;
        }

        return obj;
    }

    /// <summary>Devuelve el objeto al pool (lo desactiva).</summary>
    public void Return(GameObject obj)
    {
        var pooled = obj.GetComponent<PooledObject>();
        if (pooled == null)
        {
            // No viene del pool: destruir normalmente
            Destroy(obj);
            return;
        }

        obj.SetActive(false);
        obj.transform.SetParent(transform, false);

        if (!_pools.TryGetValue(pooled.SourcePrefab, out var queue))
        {
            queue = new Queue<GameObject>();
            _pools[pooled.SourcePrefab] = queue;
        }

        queue.Enqueue(obj);
    }
}

/// <summary>Marcador que guarda referencia al prefab original. Se añade automáticamente por ObjectPool.</summary>
public class PooledObject : MonoBehaviour
{
    public GameObject SourcePrefab { get; set; }
}
