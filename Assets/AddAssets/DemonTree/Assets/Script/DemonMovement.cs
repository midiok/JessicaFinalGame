using UnityEngine;
using System.Collections;

public class DemonMovement : MonoBehaviour
{
    private Animator anim;

    int hIdles;
    int hAngry;
    int hAttack;
    int hGrabs;
    int hThumbsUp;

    void Start()
    {
        anim = GetComponent<Animator>();

        hIdles = Animator.StringToHash("Idles");
        hAngry = Animator.StringToHash("Angry");
        hAttack = Animator.StringToHash("Attack");
        hGrabs = Animator.StringToHash("Grabs");
        hThumbsUp = Animator.StringToHash("ThumbsUp");

        // Запускаем корутину, которая крутит анимации по кругу
        StartCoroutine(PlayAnimations());
    }

    IEnumerator PlayAnimations()
    {
        while (true)
        {
            // Список анимаций, которые должны проигрываться по очереди
            yield return PlayState(hAngry, 3f);     // Angry на 3 секунды
            yield return PlayState(hAttack, 2.5f);  // Attack на 2.5 сек
            yield return PlayState(hGrabs, 2f);     // Grabs на 2 сек
            yield return PlayState(hThumbsUp, 2f);  // ThumbsUp на 2 сек
            yield return PlayState(hIdles, 4f);     // Idle на 4 сек
        }
    }

    IEnumerator PlayState(int stateHash, float duration)
    {
        // Сбрасываем все флаги
        anim.SetBool(hIdles, false);
        anim.SetBool(hAngry, false);
        anim.SetBool(hAttack, false);
        anim.SetBool(hGrabs, false);
        anim.SetBool(hThumbsUp, false);

        // Активируем нужный
        anim.SetBool(stateHash, true);

        // Ждём перед переходом к следующей
        yield return new WaitForSeconds(duration);
    }
}
