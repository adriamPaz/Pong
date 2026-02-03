using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    [SerializeField] float duration; 

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.anyKeyDown){
            StartCoroutine("StartNextLevel");
        }
    }

    IEnumerator StartNextLevel(){
        
        SceneManager.LoadScene(0);
        yield break;
    }
}