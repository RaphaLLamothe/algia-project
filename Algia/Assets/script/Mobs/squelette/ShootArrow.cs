using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootArrow : MonoBehaviour
{
    public bool combat;
    public bool ok;
    public Transform player;
    public GameObject arrow;
    private GameObject arrow2;

    private void Start()
    {
        combat = false;
        ok = true;
    }

    private void Update()
    {
        if (ok && combat)
        {
            var dest = new Vector3(transform.position.x, transform.position.y+1, transform.position.z);
            arrow2 = Instantiate(arrow, dest, Quaternion.identity);
            arrow2.transform.right = player.position - arrow2.transform.position;
            arrow2.GetComponent<Rigidbody2D>().AddForce(arrow2.transform.right * 900);
            ok = false;
            StartCoroutine(wait_shoot());
        }
    }

    private IEnumerator wait_shoot()
    {
        yield return new WaitForSeconds(2);
        ok = true;
    }
}
