using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PacuController : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 0f;
    public float maxSpeed = 12f;
    public float drag = 3f;


    [Header("Tap")]
    public float tapPower = 4f;

    [Header("Energy")]
    public float maxEnergy = 100f;
    public float energy;
    public float energyCostPerTap = 8f;
    public float energyRegen = 15f;

    [Header("Low Energy Effect")]
    [Range(0f, 1f)]
    public float lowEnergyMultiplier = 0.4f; // tap jadi lemah

    private Animator anim;
    private bool isTappingThisFrame;

    void Awake()
    {
        anim = GetComponent<Animator>();
        energy = maxEnergy;
    }

    void Update()
    {
        isTappingThisFrame = false;

        // INPUT KEYBOARD
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Tap();
        }

        // GERAK KE KIRI
        transform.Translate(Vector3.left * speed * Time.deltaTime);

        // DRAG
        speed -= drag * Time.deltaTime;
        if (speed < 0.05f) speed = 0f;

        // ENERGY REGEN (hanya kalau tidak tap)
        if (!isTappingThisFrame)
        {
            energy += energyRegen * Time.deltaTime;
            energy = Mathf.Clamp(energy, 0f, maxEnergy);
        }

        // ANIMASI
        if (anim != null)
            anim.SetFloat("Speed", speed);
    }

    // DIPANGGIL BUTTON & KEYBOARD
    public void Tap()
    {
        isTappingThisFrame = true;

        float actualTapPower = tapPower;

        // Kalau energy rendah, tap jadi lemah
        if (energy < 20f)
        {
            actualTapPower *= lowEnergyMultiplier;
        }

        speed += actualTapPower;
        speed = Mathf.Clamp(speed, 0f, maxSpeed);

        energy -= energyCostPerTap;
        energy = Mathf.Clamp(energy, 0f, maxEnergy);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("TRIGGER DENGAN: " + other.name);

        if (other.CompareTag("Finish"))
        {
            Debug.Log("WIN");
            GameManagerPacu.Instance.Win();
        }
    }
}






