using System.Collections;
using UnityEngine;


public class attaque : MonoBehaviour
{
    public GameObject LavaBall;
    public Transform A;
    public Transform B;
    public int _time;
    private bool ok;

    private void Start()
    {
        ok = true;
    }
    void Update()
    {
        if (ok)
        {
            int num = Random.Range(2, 6);
            for (int i = 0; i < num; i++)
            {
                float X = Random.Range(A.position.x, B.position.x);
                Vector3 dir = new Vector3(X, A.position.y, A.position.z);
                GameObject ball = Instantiate(LavaBall, dir, Quaternion.identity);
            }
            ok = false;
            StartCoroutine(wait(_time));
        }

    }

    private IEnumerator wait(float time)
    {
        yield return new WaitForSeconds(time);
        ok = true;
    }
}
