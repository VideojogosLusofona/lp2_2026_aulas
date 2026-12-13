using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour, IGameObjectFactory, IGameObjectRecycler
{
    [SerializeField]
    private GameObject circlePrefab;
    [SerializeField]
    private int initPoolSize = 10;

    private Stack<GameObject> pool;

    private void Awake()
    {
        pool = new Stack<GameObject>();

        for (int i = 0; i < initPoolSize; i++)
        {
            GameObject newCircle = CreateFromScratch();
            newCircle.SetActive(false);
            pool.Push(newCircle);
        }
    }

    private GameObject CreateFromScratch()
    {
        return Instantiate(circlePrefab, transform);
    }


    public GameObject Create()
    {
        GameObject circle;
        if (pool.Count > 0)
        {
            circle = pool.Pop();
            circle.SetActive(true);
        }
        else
        {
            circle = CreateFromScratch();
        }
        return circle;
    }

    public void Remove(GameObject gameObject)
    {
        gameObject.SetActive(false);
        pool.Push(gameObject);
    }
}
