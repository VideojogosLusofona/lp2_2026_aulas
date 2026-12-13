using UnityEngine;

public class InstanceController : MonoBehaviour, IGameObjectFactory, IGameObjectRecycler
{
    [SerializeField]
    private GameObject circlePrefab;

    public GameObject Create()
    {
        return Instantiate(circlePrefab, transform);
    }

    public void Remove(GameObject gameObject)
    {
        Destroy(gameObject);
    }
}
