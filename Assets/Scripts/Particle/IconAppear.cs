using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using Sequence = DG.Tweening.Sequence;

namespace Assets.Scripts.Particle
{
    public class IconAppear : MonoBehaviour
    {
        // 로비에서 오른쪽 왼쪽 방향 조절
        public enum Direction
        {
            Right=300,
            Left=-300
        }

        public delegate void IconAppearComplete();
        public static IconAppearComplete iconCallback { private set; get; }

        public static Sequence iconSequence;

        // 아이콘이 나타날때 이펙트 설정
        public static void InScene(GameObject icon, Direction direction,
            float iconSpeed = 0.5f, float scaleSpeed = 1.0f, float fadeSpeed = 1.0f,
            IconAppearComplete callback = null)
        {
            iconCallback = callback;
            
            iconSequence = DOTween.Sequence()
                .Append(icon.transform.DOLocalMoveX(0, iconSpeed).From((float)direction, false))
                .Join(icon.transform.DOScale(1, scaleSpeed).From(0).SetEase(Ease.OutBounce))
                .Join(icon.GetComponent<CanvasGroup>().DOFade(1, fadeSpeed).From(0).OnComplete(()
                =>
                { iconSequence.Kill(); }
                ));

            // Dotween.Kill로 접근할수 있게 id설정
            iconSequence.SetId("iconTween");
        }
    }
}
