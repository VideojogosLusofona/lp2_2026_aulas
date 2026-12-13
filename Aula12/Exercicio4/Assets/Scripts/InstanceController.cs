using UnityEngine;

public class InstanceController : MonoBehaviour, IGameObjectFactory, IGameObjectRecycler
{
    [SerializeField]
    private GameObject circlePrefab;

    public virtual GameObject Create()
    {
        GameObject newCircle = Instantiate(circlePrefab, transform);

        // Is the CircleModel script instance the same as in the original prefab?
        bool sameScript =
            circlePrefab.GetComponent<CircleModel>()
            ==
            newCircle.GetComponent<CircleModel>();

        Debug.Log($"Same script instance? {sameScript}");

        // Is the sprite object the same as in the original prefab?
        bool sameSprite =
            circlePrefab.GetComponent<SpriteRenderer>().sprite
            ==
            newCircle.GetComponent<SpriteRenderer>().sprite;

        Debug.Log($"Same sprite instance? {sameSprite}");

        return newCircle;
    }

    public virtual void Remove(GameObject gameObject)
    {
        Destroy(gameObject);
    }
}
