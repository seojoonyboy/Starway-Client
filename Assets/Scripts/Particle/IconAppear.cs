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
        public enum Direction
        {
            Right=300,
            Left=-300
        }

        public delegate void IconAppearComplete();
        public static IconAppearComplete iconCallback { private set; get; }


        public static void InScene(Sequence showSequence,GameObject icon,Direction direction, IconAppearComplete callback=null)
        {
            iconCallback = callback;

            showSequence = DOTween.Sequence().
                SetAutoKill(false)
                .Append(icon.transform.DOLocalMoveX(0, 1).From((float)direction, false))
                .Join(icon.transform.DOScale(1, 1).From(0).SetEase(Ease.OutBounce))
                .Join(icon.GetComponent<CanvasGroup>().DOFade(1, 2).From(0));
        }
    }
}
