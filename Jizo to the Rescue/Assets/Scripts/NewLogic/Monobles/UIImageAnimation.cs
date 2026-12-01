using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class UIImageAnimation : MonoBehaviour
{
    //this is assigned by interview controller based on what judgement is picked
    public List<Sprite> hellFrames;
    public List<Sprite> humanFrames;
    public List<Sprite> heavenFrames;
    List<Sprite> sprites;

    [SerializeField] Image image;

    public float animSpeed = 1;
    private int index;
    public bool isDone;


    public void StartAnimation(Realm realm)
    {
        switch(realm)
        {
            case Realm.Hell:
            sprites = hellFrames;
            break;
            case Realm.Human:
            sprites = humanFrames;
            break;
            case Realm.Heaven:
            sprites = heavenFrames;
            break;
        }
        index = 0; 
        isDone = false;
        StartCoroutine(StartAnim());
    }

    IEnumerator StartAnim()
    {
        Debug.Log(sprites);
        while(index< sprites.Count)
        {
            Debug.Log(index +sprites.Count);
            image.sprite = sprites[index];
            yield return new WaitForSeconds(animSpeed);
            index++;
        }
        isDone = true;
    }
}
