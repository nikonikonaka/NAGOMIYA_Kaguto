using UnityEngine;

public class IgnoreParentCollision : MonoBehaviour
{
    private GameObject owner;

    public void SetOwner(GameObject target)
    {
        owner = target;

        Collider2D[] myCols =
            GetComponentsInChildren<Collider2D>(true);

        Collider2D[] ownerCols =
            owner.GetComponentsInChildren<Collider2D>(true);

        int count = 0;

        foreach (Collider2D myCol in myCols)
        {
            foreach (Collider2D ownerCol in ownerCols)
            {
                if (myCol == null || ownerCol == null)
                    continue;

                Physics2D.IgnoreCollision(
                    myCol,
                    ownerCol,
                    true
                );

                count++;
            }
        }

        Debug.Log(
            $"{name} IgnoreCollision�ݒ萔 = {count}"
        );
    }

    public bool IsOwner(Collider2D col)
    {
        if (owner == null)
            return false;

        return col.transform.root ==
               owner.transform.root;
    }
}