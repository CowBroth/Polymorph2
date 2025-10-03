using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    void OnMouseOver()
    {
        transform.GetComponent<SpriteRenderer>().color = Color.red;
        EvilVoid();
    }
    void OnMouseExit()
    {
        transform.GetComponent<SpriteRenderer>().color = Color.white;
    }
    public virtual void EvilVoid()
    {
        print("Graaahhh im " + gameObject.name + " and im evil");
    }
}
