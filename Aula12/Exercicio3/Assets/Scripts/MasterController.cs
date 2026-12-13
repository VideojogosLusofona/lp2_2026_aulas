using UnityEngine;

[RequireComponent(typeof(IView))]
[RequireComponent(typeof(IGameObjectFactory))]
public class MasterController : MonoBehaviour
{
    private IView view;
    private IGameObjectFactory factory;

    private void Awake()
    {
        view = GetComponent<IView>();
        factory = GetComponent<IGameObjectFactory>();
    }

    private void OnEnable()
    {
        view.Click += PlaceCircle;
    }

    private void OnDisable()
    {
        view.Click -= PlaceCircle;
    }

    private void PlaceCircle(Vector2 pos)
    {
        GameObject circleToPlace = factory.Create();
        circleToPlace.transform.position = pos;
    }
}
