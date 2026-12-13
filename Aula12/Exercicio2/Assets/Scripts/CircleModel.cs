using System.Collections;
using UnityEngine;


public class CircleModel : MonoBehaviour
{
    [SerializeField]
    private float minSeconds = 1;
    [SerializeField]
    private float maxSeconds = 10;

    private void Awake()
    {
        StartCoroutine(DestroyMe());
    }

    private IEnumerator DestroyMe()
    {
        yield return new WaitForSeconds(Random.Range(minSeconds, maxSeconds));
        Destroy(gameObject);
    }
}
