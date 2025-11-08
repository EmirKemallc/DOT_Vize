using System;
using UnityEngine;

public class FruitCatch : MonoBehaviour
{
   [SerializeField] private ScoreManager scoreManager;
   [SerializeField] private AudioManager audioManager;
   private void Start()
   {
       scoreManager = GameObject.Find("ScoreManager").GetComponent<ScoreManager>();
       audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
       
   }
   private void OnTriggerEnter(Collider other)
   {
       switch (this.tag)
       {
           case "Apple":
               scoreManager.AddScore(2);
               Destroy(this.gameObject);
               audioManager.Play("Collect");
               break;
           case "Banana":
               scoreManager.AddScore(3);
               Destroy(this.gameObject);
               audioManager.Play("Collect");
               break;
           case "Pear":
               scoreManager.AddScore(4);
               Destroy(this.gameObject);
               audioManager.Play("Collect");
               break;
           case "Orange":
               scoreManager.AddScore(1);
               Destroy(this.gameObject);
               audioManager.Play("Collect");
               break;
           case "Pineapple":
               scoreManager.AddScore(5);
               Destroy(this.gameObject);
               audioManager.Play("Collect");
               break;
           case "Bomb":
               scoreManager.SubtractScore(10);
               Destroy(this.gameObject);
               audioManager.Play("Boom");
               break;
       }
   }
}
