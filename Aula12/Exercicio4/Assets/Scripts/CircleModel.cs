using System.Collections;
using UnityEngine;

public class CircleModel : MonoBehaviour
{
    [SerializeField]
    private float minSeconds = 1;
    [SerializeField]
    private float maxSeconds = 10;

    private IGameObjectRecycler recycler;


    private void Awake()
    {
        recycler = GetComponentInParent<IGameObjectRecycler>();
        StartCoroutine(DestroyMe());
    }

    private IEnumerator DestroyMe()
    {
        yield return new WaitForSeconds(Random.Range(minSeconds, maxSeconds));
        recycler.Remove(gameObject);
    }
}
