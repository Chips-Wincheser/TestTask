using System.Collections.Generic;
using UnityEngine;

public class Pool<T> : MonoBehaviour where T : Component
{
    [SerializeField] private T _prefab;

    protected Queue<T> _pool;
    public List<T> _activeObjects;

    private void Awake()
    {
        _pool = new Queue<T>();
    }

    public T GetObject()
    {
        if (_pool.Count == 0)
        {
            var poolObject = Instantiate(_prefab);

            _activeObjects.Add(poolObject);
            return poolObject;
        }

        return _pool.Dequeue();
    }

    public void PutObject(T poolObject)
    {
        _pool.Enqueue(poolObject);
        poolObject.gameObject.SetActive(false);
        _activeObjects.Remove(poolObject);
    }

    public void Reset()
    {
        _pool.Clear();
    }
}