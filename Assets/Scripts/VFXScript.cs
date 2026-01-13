using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VFXScript : MonoBehaviour
{
    [SerializeField] 
    private float lifeTime = 2f;
    void Start()
    {
        Destroy(gameObject, lifeTime);
        Debug.Log("VFX SPAWNED");
    }

}
