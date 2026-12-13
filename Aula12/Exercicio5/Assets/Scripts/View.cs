using System;
using UnityEngine;
using UnityEngine.InputSystem;


public class View : MonoBehaviour, IView
{
    [SerializeField]
    private Color backgroundColor = Color.black;

    public event Action<Vector2> Click;

    private void Start()
    {
        Camera.main.backgroundColor = backgroundColor;
    }

    private void Update()
    {
        if (Mouse.current?.leftButton.wasPressedThisFrame ?? false)
        {
            Vector2 screenPosition = Mouse.current.position.ReadValue();

            Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);

            OnClick(worldPosition);
        }
    }

    protected virtual void OnClick(Vector2 pos) => Click?.Invoke(pos);
}

