using UnityEngine;

public class EnemyAnimation : MonoBehaviour
{
    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void AnimateRun(bool inst) => _animator.SetBool("run", inst);

    public void AnimateShoot(bool inst) => _animator.SetTrigger("shoot");
}
