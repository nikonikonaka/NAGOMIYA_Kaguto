using UnityEngine;
using System.Collections.Generic;

public class IgnoreColliders : MonoBehaviour
{
    [SerializeField]
    private List<GameObject> ignoreObjects = new List<GameObject>();

    private void Start()
    {
        Collider2D[] myColliders = GetComponentsInChildren<Collider2D>();

        foreach (GameObject obj in ignoreObjects)
        {
            if (obj == null) continue;

            Collider2D[] targetColliders = obj.GetComponentsInChildren<Collider2D>();

            foreach (Collider2D myCol in myColliders)
            {
                foreach (Collider2D targetCol in targetColliders)
                {
                    Physics2D.IgnoreCollision(myCol, targetCol, true);
                }
            }
        }
    }
}
