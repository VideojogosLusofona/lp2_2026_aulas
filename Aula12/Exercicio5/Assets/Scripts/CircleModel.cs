using System.Collections;
using UnityEngine;

public class CircleModel : MonoBehaviour
{
    [SerializeField]
    private float minSeconds = 1;
    [SerializeField]
    private float maxSeconds = 10;

    private IGameObjectRecycler recycler;
    private IEnumerator destroyCoroutine;

    private void Awake()
    {
        recycler = GetComponentInParent<IGameObjectRecycler>();
        StartCoroutine(DestroyMe());
    }

    private void OnEnable()
    {
        destroyCoroutine = DestroyMe();
        StartCoroutine(destroyCoroutine);
    }

    private void OnDisable()
    {
        StopCoroutine(destroyCoroutine);
    }

    private IEnumerator DestroyMe()
    {
        yield return new WaitForSeconds(Random.Range(minSeconds, maxSeconds));
        recycler.Remove(gameObject);
    }
}
