using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour {
    public Image heartImage;
    public Sprite heartSprite;
    public Sprite emptyHeartSprite;

    List<Image> lives = new List<Image>();

    public void SetLives(int maxLives) {
        // delete any images in the list
        foreach(Image heart in lives) {
            Destroy(heart.gameObject);
        }

        // remove all items from hearts list
        lives.Clear();

        // create new hearts
        for(int i = 0; i < maxLives; i++) {
            Image newHeart = Instantiate(heartImage, transform);
            newHeart.sprite = heartSprite;
            lives.Add(newHeart);
        }
    }

    public void updateLives(int currentLives) {
        for(int i = 0; i < lives.Count; i++) {
            if(i < currentLives) {
                lives[ i ].sprite = heartSprite;
            }
            else {
                lives[ i ].sprite = emptyHeartSprite;
            }
        }
    }
}