using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator _characterAnimator;

    private void Awake()
    {
        _characterAnimator = GetComponent<Animator>();
    }

    private void Update()
    {
        // проверяем нажатие левой кнопки мыши
        if (Input.GetMouseButtonDown(0))
        {
            _characterAnimator.SetTrigger("FellingTree");
        }
    }
}