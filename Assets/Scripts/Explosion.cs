using UnityEngine;

public class Explosion : MonoBehaviour
{
    public ParticleSystem sparks, flash, fire, smoke;
   
    public void toggleExplosion()
    {
        sparks.Play();
        flash.Play();
        fire.Play();
        smoke.Play();
    }
}
