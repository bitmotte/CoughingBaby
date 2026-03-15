using UnityEngine;

namespace CoughingBaby;

class RandomRotation : MonoBehaviour
{
    void Awake()
    {
        SlowUpdate();
    }

    void SlowUpdate()
    {
        Invoke("SlowUpdate", .5f);
        transform.rotation = new(Random.Range(-1f,1f),Random.Range(-1f,1f),Random.Range(-1f,1f),Random.Range(-1f,1f));
    }
}