using UnityEngine;

public class GunAnimation
{
    private Animator _animator;

    public GunAnimation(Animator animator)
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
