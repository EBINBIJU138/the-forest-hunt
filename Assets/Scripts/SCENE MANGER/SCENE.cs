using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.Audio;

public class SCENE : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip clicksound;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    private System.Collections.IEnumerator play()
    {
        audioSource.PlayOneShot(clicksound);
        yield return new WaitForSeconds(clicksound.length);
        Debug.Log("game was worked developed by ebinbiju, Continue is Currently Unavailable");
        SceneManager.LoadScene(1);

    }
    private System.Collections.IEnumerator quit()
    {
        audioSource.PlayOneShot(clicksound);
        yield return new WaitForSeconds(clicksound.length);
        Application.Quit();
    }



    public void playgame()
    {
        StartCoroutine(play());
    }
    public void quitgame()
    {
        Application.Quit();
    }

}
