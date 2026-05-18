using UnityEngine;

public class Persistente : MonoBehaviour
{
    private void Awake()
    {
       
        DontDestroyOnLoad(this.gameObject);
    }
}