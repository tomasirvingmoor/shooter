using UnityEngine;

public class GunAnimationConroller
{
    private Animator _animator;

    public GunAnimationConroller(Animator animator)
    {
        _animator = animator;
    }

    public void PlayShootAnimation(bool input)
    {
        _animator.SetBool("Shoot", input);
    }

    public void PlayTakeAnimation()
    {
        _animator.SetTrigger("Take");
    }
}
