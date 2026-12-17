using UnityEngine;

// Simple supply crate prototype. Add a trigger collider and assign a crate visual.
public class SupplyDrop : MonoBehaviour
{
    public GameObject crateVisual;
    public int ammoBonus = 30;
    public bool collected;

    void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player")) return;
        WeaponController weapon = other.GetComponent<WeaponController>();
        if (weapon) {
            weapon.AddAmmo(ammoBonus);
            collected = true;
            if (crateVisual) crateVisual.SetActive(false);
            else gameObject.SetActive(false);
        }
    }
}
