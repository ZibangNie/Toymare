using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class Bullet : MonoBehaviourPun
{
    public float speed = 600f;
    public float life = 3f;
    public ParticleSystem normalTrailParticles;
    public ParticleSystem bounceTrailParticles;
    public ParticleSystem pierceTrailParticles;
    public ParticleSystem ImpactParticles;

    [Tooltip("子弹造成的伤害（多人模式下由 PlayerShooting 赋值为 6）")]
    public int damage = 20;

    public bool piercing = false;
    public bool bounce    = false;
    public Color bulletColor;
    public AudioClip bounceSound;
    public AudioClip hitSound;

    private Vector3   velocity;
    private Vector3   newPos;
    private Vector3   oldPos;
    private Vector3   direction;
    private bool      hasHit = false;
    private RaycastHit lastHit;
    private AudioSource bulletAudio;
    private float      timer;
    private bool networkShot;
    private HashSet<int> hitPlayers;

    void Awake()
    {
        bulletAudio = GetComponent<AudioSource>();
    }

    void Start()
    {
        networkShot = PhotonNetwork.InRoom && photonView != null;
        if (networkShot)
        {
            var data = photonView.InstantiationData;
            if (data != null && data.Length == 7)
            {
                damage = (int)data[0];
                bounce = (bool)data[1];
                piercing = (bool)data[2];
                bulletColor = new Color((float)data[3], (float)data[4], (float)data[5], (float)data[6]);
            }
            if (photonView.IsMine) hitPlayers = new HashSet<int>();
        }

        newPos = transform.position;
        oldPos = newPos;

        // 设置粒子颜色
        normalTrailParticles.startColor = bulletColor;
        bounceTrailParticles.startColor = bulletColor;
        pierceTrailParticles.startColor = bulletColor;
        ImpactParticles.startColor = bulletColor;

        normalTrailParticles.gameObject.SetActive(!bounce && !piercing);
        if (bounce)
        {
            bounceTrailParticles.gameObject.SetActive(true);
            speed = 20f;
            life  = 1f;
        }
        if (piercing)
        {
            pierceTrailParticles.gameObject.SetActive(true);
            speed = 40f;
        }
    }

    void Update()
    {
        if (hasHit) return;

        timer += Time.deltaTime;
        if (timer >= life)
        {
            Dissipate();
            return;
        }

        velocity = transform.forward;
        velocity.y = 0f;
        velocity = velocity.normalized * speed;
        newPos += velocity * Time.deltaTime;

        direction = newPos - oldPos;
        float distance = direction.magnitude;
        if (distance > 0f)
        {
            RaycastHit[] hits = Physics.RaycastAll(oldPos, direction, distance);
            foreach (var hit in hits)
            {
                if (lastHit.collider == hit.collider && lastHit.point == hit.point)
                    continue;
                OnHit(hit);
                lastHit = hit;
                if (hasHit)
                {
                    newPos = hit.point;
                    break;
                }
            }
        }

        oldPos = transform.position;
        transform.position = newPos;
    }

    void OnHit(RaycastHit hit)
    {
        Quaternion rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);

        // 1) 环境碰撞
        if (hit.transform.CompareTag("Environment"))
        {
            newPos = hit.point;
            ImpactParticles.transform.position = hit.point;
            ImpactParticles.transform.rotation = rotation;
            ImpactParticles.Play();

            if (bounce)
            {
                Vector3 reflect = Vector3.Reflect(direction, hit.normal);
                transform.forward = reflect;
                bulletAudio.clip = bounceSound;
                bulletAudio.pitch = Random.Range(0.8f, 1.2f);
                bulletAudio.Play();
            }
            else
            {
                hasHit = true;
                bulletAudio.clip = hitSound;
                bulletAudio.volume = 0.5f;
                bulletAudio.pitch = Random.Range(1.2f, 1.3f);
                bulletAudio.Play();
                DelayedDestroy();
            }
            return;
        }

        // 2) 玩家碰撞
        var ph = hit.collider.GetComponent<PlayerHealth>();
        if (ph != null)
        {
            if (!ph.IsAlive()) return;
            var pv = ph.GetComponent<PhotonView>();
            if (networkShot && (pv == null || pv.Owner == null || pv.Owner == photonView.Owner))
                return;

            ImpactParticles.transform.position = hit.point;
            ImpactParticles.transform.rotation = rotation;
            ImpactParticles.Play();

            // Only the shooter's copy requests damage, once per target even for piercing shots.
            if (!networkShot)
                ph.TakeDamage(damage);
            else if (photonView.IsMine && hitPlayers != null && hitPlayers.Add(pv.ViewID))
                pv.RPC(nameof(PlayerHealth.ReceiveProjectileHit), pv.Owner, damage);

            if (!piercing)
            {
                hasHit = true;
                DelayedDestroy();
            }

            bulletAudio.clip = hitSound;
            bulletAudio.volume = 0.5f;
            bulletAudio.pitch = Random.Range(1.2f, 1.3f);
            bulletAudio.Play();
            return;
        }

        // 3) AI 敌人碰撞
        if (hit.transform.CompareTag("Enemy"))
        {
            ImpactParticles.transform.position = hit.point;
            ImpactParticles.transform.rotation = rotation;
            ImpactParticles.Play();

            var enemyHealth = hit.collider.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
                enemyHealth.TakeDamage(damage, hit.point);

            if (!piercing)
            {
                hasHit = true;
                DelayedDestroy();
            }

            bulletAudio.clip = hitSound;
            bulletAudio.volume = 0.5f;
            bulletAudio.pitch = Random.Range(1.2f, 1.3f);
            bulletAudio.Play();
            return;
        }
    }

    void Dissipate()
    {
        normalTrailParticles.Stop();
        Destroy(normalTrailParticles.gameObject, normalTrailParticles.main.duration);

        if (bounce)
        {
            bounceTrailParticles.Stop();
            Destroy(bounceTrailParticles.gameObject, bounceTrailParticles.main.duration);
        }
        if (piercing)
        {
            pierceTrailParticles.Stop();
            Destroy(pierceTrailParticles.gameObject, pierceTrailParticles.main.duration);
        }

        hasHit = true;
        RemoveBullet();
    }

    void RemoveBullet()
    {
        if (!networkShot) Destroy(gameObject);
        else if (PhotonNetwork.InRoom && photonView.IsMine) PhotonNetwork.Destroy(gameObject);
    }

    void DelayedDestroy()
    {
        normalTrailParticles.gameObject.SetActive(false);
        if (bounce)   bounceTrailParticles.gameObject.SetActive(false);
        if (piercing) pierceTrailParticles.gameObject.SetActive(false);
        Invoke(nameof(RemoveBullet), hitSound != null ? hitSound.length : 0f);
    }
}
