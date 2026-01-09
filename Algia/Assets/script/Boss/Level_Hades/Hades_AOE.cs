using UnityEngine;
using System.Collections;

public class Hades_AOE : MonoBehaviour
{
    private bossHealth_multiplayer bh;
    private int _time;
    public bool ok { get; set; }
    
    public GameObject boss;
    public GameObject midle;
    public GameObject DarkArrow;
    public GameObject BaseArrow;

    public GameObject cible1;
    public GameObject cible2;
    public GameObject cible3;
    public GameObject cible4;
    public GameObject cible5;
    public GameObject cible6;

    void Start()
    {
        
        bh = GetComponent<bossHealth_multiplayer>();
        ok = true;
        _time = 0;  
    }
    
    public void AOE()
    {
        bh.SetInvincible(true);
        boss.transform.position = midle.transform.position;
        Vector3 dir = new Vector3(BaseArrow.transform.position.x, BaseArrow.transform.position.y, BaseArrow.transform.position.z);
        GameObject ball1 = Instantiate(DarkArrow, dir, Quaternion.identity);
        ball1.GetComponent<Hades_AOE_Arrow>().destination = cible1;  
        GameObject ball2 = Instantiate(DarkArrow, dir, Quaternion.identity);
        ball1.GetComponent<Hades_AOE_Arrow>().destination = cible1;           
        GameObject ball3 = Instantiate(DarkArrow, dir, Quaternion.identity);
        ball1.GetComponent<Hades_AOE_Arrow>().destination = cible1;          
        GameObject ball4 = Instantiate(DarkArrow, dir, Quaternion.identity);
        ball1.GetComponent<Hades_AOE_Arrow>().destination = cible1;            
        GameObject ball5 = Instantiate(DarkArrow, dir, Quaternion.identity);
        ball1.GetComponent<Hades_AOE_Arrow>().destination = cible1;           
        GameObject ball6 = Instantiate(DarkArrow, dir, Quaternion.identity);
        ball1.GetComponent<Hades_AOE_Arrow>().destination = cible1;
        ok = false;
        bh.SetInvincible(false);
        StartCoroutine(wait(_time));
        
    }

    private IEnumerator wait(float time)
    {
        yield return new WaitForSeconds(time);
        ok = true;
    }
}
