using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

[RequireComponent(typeof(Collider))]
public class TriggerZoneController : MonoBehaviour
{
    public PostProcessVolume volume;
    public bool useWeight = true; //kiem tra bat/tat post process

    // Start is called before the first frame update
    void Start()
    {
        var col = GetComponent<Collider>();
        col.isTrigger = true;

        volume.weight = 0f; //tat post processing khi vua khoi tao
    }

    void OnTriggerEnter(Collider other)
    {
        //kiem tra doi tuong va cham co tag Player khong
        if (!other.CompareTag("Player")) return;

        Debug.Log("player in");
        //khi nhan vat di vao trigger zone thi bat post process
        volume.weight = 1f;
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        Debug.Log("player out");
        //tat post process khi nhan vat di ra ngoai trigger zone
        volume.weight = 0f;
    }
}
