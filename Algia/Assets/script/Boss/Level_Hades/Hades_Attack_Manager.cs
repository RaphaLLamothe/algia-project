using UnityEngine;

public class Hades_Attack_Manager : MonoBehaviour
{
    public bossHealth_multiplayer bh;
    private Hades_AOE AOE;
    private Hades_Stab Stab;

    void Start()
    {
        AOE = GetComponent<Hades_AOE>();
        Stab = GetComponent<Hades_Stab>();
    }

    
    void Update()
    {
        
        if (bh.Health <= 350 && Stab.ok)
        {
            Stab.Stab();
        }
        if (bh.Health <= 750 && AOE.ok)
        {
            AOE.AOE();
        }
        else
        {

        }
    }
}
