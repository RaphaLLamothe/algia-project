using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar_multiplayer : MonoBehaviour
{
    public Slider sd;
    public PlayerHealth_multiplayer ph;

    public void Start()
    {
        sd.maxValue = ph.maxHealth;
        sd.value = ph.maxHealth;
    }
    public void Update()
    {
        sd.value = ph.currentHealth;
    }
}
