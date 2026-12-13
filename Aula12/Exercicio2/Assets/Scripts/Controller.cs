using System;
using UnityEngine;

[RequireComponent(typeof(IView))]
public class Controller : MonoBehaviour
{
    [SerializeField]
    private GameObject circlePrefab;

    private IView view;

    private void Awake()
    {
        view = GetComponent<IView>();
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
        Instantiate(circlePrefab, pos, Quaternion.identity);
    }
}
