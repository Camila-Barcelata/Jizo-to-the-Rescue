using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System;


public class NextComicPage : MonoBehaviour
{
    // //key = page number, val = 
    // public Dictionary<int, List<Sprite>>() pagesDict;
    //objs to set active
    public GameObject[] pageImages;
    int pagesIndex = 0;

    //j = 1 in inspector, only there to increment through 
    public void SetNextPageActive() 
    {
        //does NOT set page1 to active, yes this is the intended outcome
        try
        {
            pagesIndex ++;
            if(pagesIndex >= pageImages.Length)
            {
                SceneManager.LoadScene("ShrineInterview");
            }
            pageImages[pagesIndex].SetActive(true);

        }
        catch(IndexOutOfRangeException indexOutOfRangeException)
        {
            //if we've reached end of array, load next scene
            SceneManager.LoadScene("ShrineInterview");
        }
    }
}
