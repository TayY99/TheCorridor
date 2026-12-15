using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory instance; 
    public List<int> keys = new List<int>(); // store all picked-up key IDs

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    public void PickUpKey(int keyID)
    {
        if (!keys.Contains(keyID))
        {
            keys.Add(keyID);
            Debug.Log("Picked up key with ID: " + keyID);
        }
    }

    public bool HasKey(int keyID)
    {
        return keys.Contains(keyID);
    }
}
