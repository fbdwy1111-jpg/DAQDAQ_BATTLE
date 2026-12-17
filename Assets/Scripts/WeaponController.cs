using UnityEngine;

// Step 10: hitscan weapon with muzzle flash, impact feedback and hit confirmation.
public class WeaponController : MonoBehaviour
{
    [Header("Weapon")]
    public Camera aimCamera;
    public float damage = 25f;
    public float range = 120f;
    public float shotsPerSecond = 4f;
    public int magazineSize = 24;
    public int reserveAmmo = 120;
    public LayerMask hitMask = ~0;

    [Header("Effects")]
    [Tooltip("Optional ParticleSystem placed at the weapon muzzle.")]
    public ParticleSystem muzzleFlash;
    [Tooltip("Optional prefab spawned at the point where a collider is hit.")]
    public GameObject impactEffectPrefab;
    [Min(0.1f)] public float impactEffectLifetime = 2.5f;
    public AudioSource shotAudio;

    public int AmmoInMagazine { get; private set; }
    public float LastShotTime { get; private set; } = -100f;
    public bool LastShotHitTarget { get; private set; }
    public float LastConfirmedHitTime { get; private set; } = -100f;

    private float nextShotTime;
    private bool triggerHeld;

    void Awake()
    {
        magazineSize = Mathf.Max(1, magazineSize);
        AmmoInMagazine = magazineSize;
        if (!aimCamera) aimCamera = Camera.main;
    }

    void Update()
    {
        if (Input.GetButton("Fire1")) Fire();
        if (Input.GetKeyDown(KeyCode.R)) Reload();
        if (triggerHeld) Fire();
    }

    public void StartFiring() { triggerHeld = true; }
    public void StopFiring() { triggerHeld = false; }
    public void FireButton() { Fire(); }

    public void Fire()
    {
        if (Time.time < nextShotTime || AmmoInMagazine <= 0 || !aimCamera)
            return;

        nextShotTime = Time.time + 1f / Mathf.Max(0.1f, shotsPerSecond);
        AmmoInMagazine--;
        LastShotTime = Time.time;
        LastShotHitTarget = false;

        if (muzzleFlash)
        {
            muzzleFlash.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            muzzleFlash.Play(true);
        }
        if (shotAudio) shotAudio.Play();
        if (BattleAudioManager.Instance) BattleAudioManager.Instance.PlayShot();

        Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
            return;

        Health health = hit.collider.GetComponentInParent<Health>();
        if (impactEffectPrefab)
        {
            Quaternion rotation = hit.normal.sqrMagnitude > 0.001f
                ? Quaternion.LookRotation(hit.normal) : Quaternion.identity;
            GameObject effect = Instantiate(impactEffectPrefab, hit.point, rotation);
            Destroy(effect, impactEffectLifetime);
        }

        if (health && health.CurrentHealth > 0f)
        {
            health.TakeDamage(damage);
            LastShotHitTarget = true;
            LastConfirmedHitTime = Time.time;
            if (BattleAudioManager.Instance) BattleAudioManager.Instance.PlayHit();
        }
    }

    public void Reload()
    {
        if (AmmoInMagazine >= magazineSize || reserveAmmo <= 0) return;
        int needed = magazineSize - AmmoInMagazine;
        int loaded = Mathf.Min(needed, reserveAmmo);
        AmmoInMagazine += loaded;
        reserveAmmo -= loaded;
        if (BattleAudioManager.Instance) BattleAudioManager.Instance.PlayReload();
    }
}
