


using UnityEngine;
using UnityEngine.Pool;

public class PooledSwordSlash : MonoBehaviour
{
    
    public ParticleSystem particle;
    public IObjectPool<PooledSwordSlash> pool;
    Animator animator;

    void Awake()
    {
        
       var main = particle.main;
       main.stopAction = ParticleSystemStopAction.Callback;
    }

    public void SetPool(IObjectPool<PooledSwordSlash> pool) => this.pool = pool;

    public void OnSpawn(Vector3 postition , Quaternion quaternion, Animator animator)
    {
        
        transform.SetPositionAndRotation(postition,quaternion);
        this.animator = animator;
        gameObject.SetActive(true);
        particle.Clear();
        particle.Play();
    }

    public void onDespawn()
    {
        
        particle.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        gameObject.SetActive(false);
    }

    void OnParticleSystemStopped()
    {
        animator.SetBool("isAttacking",false);
        pool?.Release(this);
    }
}