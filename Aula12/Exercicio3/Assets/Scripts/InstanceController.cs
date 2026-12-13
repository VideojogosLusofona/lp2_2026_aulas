using UnityEngine;

public class InstanceController : MonoBehaviour, IGameObjectFactory, IGameObjectRecycler
{
    [SerializeField]
    private GameObject circlePrefab;

    public virtual GameObject Create()
    {
        return Instantiate(circlePrefab, transform);
    }

    public virtual void Remove(GameObject gameObject)
    {
        Destroy(gameObject);
    }
}
