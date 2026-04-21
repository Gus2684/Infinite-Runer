using Unity.VisualScripting;
using UnityEngine;

public class SpawnPiso : MonoBehaviour
{
    public GameObject groundprofile;
    Vector3 proxspawn;

    public void Suelo ()
    {
        GameObject temp = Instantiate(groundprofile, proxspawn, Quaternion.identity);
        proxspawn = temp.transform.GetChild(1).transform.position;
    }


    void Start()
    {
        for (int i = 0; i < 10; i++)
        {
            Suelo();
        }
    }

}
