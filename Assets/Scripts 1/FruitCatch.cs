using System;
using UnityEngine;


public class FruitCatch : MonoBehaviour
{
   [SerializeField] private ScoreManager scoreManager;
   [SerializeField] private AudioManager audioManager;
   
   private void Start()
   {
       scoreManager = GameObject.Find("Canvas").GetComponent<ScoreManager>();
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
   private void OnCollisionEnter(Collision other)
   {
       if (other.gameObject.tag == "Floor" && this.tag == "Bomb")
       {
           Destroy(this.gameObject);
           audioManager.Play("Lost");
       }
       else if (other.gameObject.tag == "Floor")
       {
           scoreManager.SubtractScore(1);
           Destroy(this.gameObject);
           audioManager.Play("Lost");
       }
   }
}
