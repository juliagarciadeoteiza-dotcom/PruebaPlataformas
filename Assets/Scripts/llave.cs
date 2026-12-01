using UnityEngine;

public class llave : MonoBehaviour
{

    public GameObject Llave;
    public Transform mano; 
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (Llave != null )
            {
                Llave.transform.SetParent(mano);
                Llave.transform.localPosition = Vector3.zero;
                Llave.transform.localRotation = Quaternion.identity;
            }
        }
    }
}
