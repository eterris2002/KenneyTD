using UnityEngine;

public enum TowerAnimStyle
{
    None,
    Recoil,        // Cannon kickback along local -Z
    CatapultFling, // Catapult arm snaps forward on local X, then reloads
    BallistaTwang  // Bow snaps with a damped spring twang + optional bolt reload
}

public class TowerVisuals : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Tower tower;
    [Tooltip("Child mesh inside Turret_Pivot (barrel for Recoil, arm for CatapultFling, weapon-ballista for BallistaTwang).")]
    [SerializeField] private Transform animatedPart;

    [Header("Animation")]
    [SerializeField] private TowerAnimStyle animStyle = TowerAnimStyle.Recoil;

    [Header("Recoil Settings")]
    [SerializeField] private float recoilDistance = 0.18f;
    [SerializeField] private float recoilRecoverSpeed = 10f;

    [Header("Catapult Settings")]
    [Tooltip("Flip the sign (e.g., -60 vs +60) if the catapult arm swings the wrong way.")]
    [SerializeField] private float flingAngle = 60f;
    [SerializeField] private float flingSnapSpeed = 28f;
    [SerializeField] private float flingResetSpeed = 4.5f;

    [Header("Ballista Twang Settings")]
    [SerializeField] private float twangAmplitude = 0.18f;
    [SerializeField] private float twangDuration = 0.28f;
    [SerializeField] private float twangCycles = 3f;
    [Tooltip("Optional: arrow/bolt child on the rail that disappears on fire and winches back in.")]
    [SerializeField] private Transform loadedBolt;
    [SerializeField] private float boltReloadDuration = 0.45f;
    [SerializeField] private float boltDrawDistance = 0.15f;

    [Header("Muzzle Flash (Optional)")]
    [SerializeField] private ParticleSystem muzzleFlashParticles;
    [SerializeField] private Light muzzleLight;
    [SerializeField] private float muzzleLightDuration = 0.06f;

    private Vector3 _restLocalPos;
    private Quaternion _restLocalRot;
    private Vector3 _restLocalScale;
    private Quaternion _flingTargetRot;
    private bool _flingingForward;

    private float _twangTimer;
    private Vector3 _restBoltPos;
    private Vector3 _restBoltScale;
    private float _boltReloadProgress = 1f;

    private float _lightTimer;

    private void Awake()
    {
        if (tower == null)
            tower = GetComponent<Tower>();

        if (animatedPart != null)
        {
            _restLocalPos = animatedPart.localPosition;
            _restLocalRot = animatedPart.localRotation;
            _restLocalScale = animatedPart.localScale;
            _flingTargetRot = _restLocalRot * Quaternion.Euler(flingAngle, 0f, 0f);
        }

        if (loadedBolt != null)
        {
            _restBoltPos = loadedBolt.localPosition;
            _restBoltScale = loadedBolt.localScale;
        }

        if (muzzleLight != null)
            muzzleLight.enabled = false;
    }

    private void OnEnable()
    {
        if (tower != null)
            tower.OnFired += HandleFired;
    }

    private void OnDisable()
    {
        if (tower != null)
            tower.OnFired -= HandleFired;
    }

    private void HandleFired()
    {
        if (muzzleFlashParticles != null)
            muzzleFlashParticles.Play();

        if (muzzleLight != null)
        {
            muzzleLight.enabled = true;
            _lightTimer = muzzleLightDuration;
        }

        if (animatedPart == null) return;

        switch (animStyle)
        {
            case TowerAnimStyle.Recoil:
                animatedPart.localPosition = _restLocalPos - Vector3.forward * recoilDistance;
                break;

            case TowerAnimStyle.CatapultFling:
                _flingTargetRot = _restLocalRot * Quaternion.Euler(flingAngle, 0f, 0f);
                _flingingForward = true;
                break;

            case TowerAnimStyle.BallistaTwang:
                _twangTimer = twangDuration;
                if (loadedBolt != null)
                {
                    _boltReloadProgress = 0f;
                    loadedBolt.localScale = Vector3.zero;
                }
                break;
        }
    }

    private void Update()
    {
        if (_lightTimer > 0f)
        {
            _lightTimer -= Time.deltaTime;
            if (_lightTimer <= 0f && muzzleLight != null)
                muzzleLight.enabled = false;
        }

        if (animatedPart == null) return;

        switch (animStyle)
        {
            case TowerAnimStyle.Recoil:
                animatedPart.localPosition = Vector3.Lerp(
                    animatedPart.localPosition,
                    _restLocalPos,
                    recoilRecoverSpeed * Time.deltaTime
                );
                break;

            case TowerAnimStyle.CatapultFling:
                if (_flingingForward)
                {
                    animatedPart.localRotation = Quaternion.Slerp(
                        animatedPart.localRotation,
                        _flingTargetRot,
                        flingSnapSpeed * Time.deltaTime
                    );

                    if (Quaternion.Angle(animatedPart.localRotation, _flingTargetRot) < 2f)
                        _flingingForward = false;
                }
                else
                {
                    animatedPart.localRotation = Quaternion.Slerp(
                        animatedPart.localRotation,
                        _restLocalRot,
                        flingResetSpeed * Time.deltaTime
                    );
                }
                break;

            case TowerAnimStyle.BallistaTwang:
                UpdateBallistaTwang();
                break;
        }
    }

    private void UpdateBallistaTwang()
    {
        if (_twangTimer > 0f)
        {
            _twangTimer = Mathf.Max(0f, _twangTimer - Time.deltaTime);
            float progress = 1f - (_twangTimer / Mathf.Max(0.01f, twangDuration));
            float damping = 1f - progress;
            float wave = Mathf.Sin(progress * twangCycles * Mathf.PI * 2f) * damping;

            // Bow snaps forward on Z while flexing inward/outward on X
            float xScale = 1f - wave * twangAmplitude;
            float zScale = 1f + wave * twangAmplitude * 1.25f;

            animatedPart.localScale = new Vector3(
                _restLocalScale.x * xScale,
                _restLocalScale.y,
                _restLocalScale.z * zScale
            );
        }
        else if (animatedPart.localScale != _restLocalScale)
        {
            animatedPart.localScale = _restLocalScale;
        }

        if (loadedBolt != null && _boltReloadProgress < 1f)
        {
            _boltReloadProgress = Mathf.MoveTowards(
                _boltReloadProgress,
                1f,
                Time.deltaTime / Mathf.Max(0.05f, boltReloadDuration)
            );

            // Brief pause after firing, then pop in and winch back onto the rail
            float t = Mathf.Clamp01((_boltReloadProgress - 0.2f) / 0.8f);
            float smooth = t * t * (3f - 2f * t);

            loadedBolt.localScale = Vector3.Lerp(Vector3.zero, _restBoltScale, Mathf.Clamp01(t * 2.5f));
            loadedBolt.localPosition = Vector3.Lerp(
                _restBoltPos + Vector3.forward * boltDrawDistance,
                _restBoltPos,
                smooth
            );
        }
    }
}