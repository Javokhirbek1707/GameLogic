using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BarrelsScript : MonoBehaviour, IDamageable
{
    [SerializeField] 
    private float _explosionRadius = 1f;
    [SerializeField] 
    private LayerMask _aiLayer;
    [SerializeField] 
    private GameObject _explosionVFX;
    [SerializeField] 
    private AudioClip _boomClip;

    private bool _exploded = false;

    public void Damage()
    {
        if (_exploded) return;
        _exploded = true;

        Explode();
        Debug.Log("BARREL DAMAGED");
    }

    private void Explode()
    {
        if (_boomClip != null)
        {
            GameObject sfx = new GameObject("BoomSFX");
            AudioSource a = sfx.AddComponent<AudioSource>();
            a.clip = _boomClip;
            a.volume = 1f;
            a.spatialBlend = 0f; 
            a.Play();
            Destroy(sfx, _boomClip.length);
        }
        else
        {
            Debug.LogError("Boom clip is NOT assigned!");
        }

        if (_explosionVFX != null)
            Instantiate(_explosionVFX, transform.position, Quaternion.identity);

        Collider[] hits = Physics.OverlapSphere(transform.position, _explosionRadius, _aiLayer);
        Debug.Log("EXPLOSION HIT COUNT: " + hits.Length);

        foreach (Collider c in hits)
        {
            if (c.transform == transform || c.transform.IsChildOf(transform))
                continue;

            AI ai = c.GetComponentInParent<AI>();
            if (ai != null)
            {
                ai.Damage();
                Debug.Log("AI DAMAGED BY EXPLOSION: " + ai.name);
            }
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _explosionRadius);
    }
}
