using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DestroyFruits : MonoBehaviour
{
   [SerializeField] private ScoreManager scoreManager;
   [SerializeField] private AudioManager audioManager;

   private void Start()
   {
      scoreManager = GameObject.Find("ScoreManager").GetComponent<ScoreManager>();
      audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
   }

   private void OnCollisionEnter(Collision other)
   {
      if (other.gameObject.tag == "Floor")
      {
         scoreManager.SubtractScore(1);
         Destroy(this.gameObject);
         audioManager.Play("Lost");
      }
   }
}

