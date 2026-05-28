using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnergyUI : MonoBehaviour
{
    [SerializeField] private PacuController pacu;
    [SerializeField] private Slider energySlider;

    void Start()
    {
        energySlider.maxValue = pacu.maxEnergy;
        energySlider.value = pacu.energy;
    }

    void Update()
    {
        energySlider.value = pacu.energy;

        if (pacu.energy < 20f)
            energySlider.fillRect.GetComponent<Image>().color = Color.red;
        else
            energySlider.fillRect.GetComponent<Image>().color = Color.green;

    }
}

