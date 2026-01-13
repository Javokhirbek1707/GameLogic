using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField]
    private float _canFire = -1f;
    [SerializeField]
    private float _fireRate = 2f;
    [SerializeField]
    private int _ammoAmount = 25;

    private Camera _cam;
    private AudioSource _audioSource;

    void Start()
    {
        _cam = Camera.main;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        UIManager.Instance.UpdateAmmoCount(_ammoAmount);

        _audioSource = GetComponent<AudioSource>();
        if (_audioSource == null)
            Debug.LogError("The AudioSource is NULL");
    }


    void Update()
    {
        FireMethod();
        ReChargeAmmo();
    }
    private void FireMethod()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && _ammoAmount > 0 && Time.time > _canFire)
        {
            _canFire = Time.time + _fireRate;
            Debug.Log("fire!");

            _ammoAmount--;
            UIManager.Instance.UpdateAmmoCount(_ammoAmount);

            //Play sound HERE
            _audioSource.Play();
            Debug.Log("PLAY SOUND");

            RaycastHit hitInfo;
            Ray origin = _cam.ViewportPointToRay(new Vector3(.5f, .5f, 0));

            int mask = LayerMask.GetMask("AI"); 

            if (Physics.Raycast(origin, out hitInfo, Mathf.Infinity, mask))
            {
                Debug.Log("Hit: " + hitInfo.collider.name);

                IDamageable hit =
                hitInfo.collider.GetComponent<IDamageable>() ??
                hitInfo.collider.GetComponentInParent<IDamageable>() ??
                hitInfo.collider.GetComponentInChildren<IDamageable>();

                if (hit != null)
                {
                    hit.Damage();
                    Debug.Log("DAMAGE APPLIED to: " + hitInfo.collider.name);
                }
                else
                {
                    Debug.Log("NO IDAMAGEABLE FOUND on: " + hitInfo.collider.name);
                }
            }
        }
    }

    
    private void ReChargeAmmo()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            _ammoAmount = 25;
            UIManager.Instance.UpdateAmmoCount(_ammoAmount);
        }
    }
}
