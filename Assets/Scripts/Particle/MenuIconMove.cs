using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using com.snowballs.SWHJ.client.view;
using DG.Tweening;
using UnityEngine;
using static SceneController;
using Sequence = DG.Tweening.Sequence;

namespace Assets.Scripts.Particle
{
    public class MenuIconMove
    {
        private const float surviveTime = 0.1f;

        public delegate void MenuMoveComplete();

        public static MenuMoveComplete menuCallback { private set; get; }
        
        public static void MenuMove(Sequence showSequce,GameObject icon,GameObject obj, MenuMoveComplete callback = null)
        {
            MenuIconMove.menuCallback = callback;

            showSequce = DOTween.Sequence().
                SetAutoKill(false).
                Append(icon.transform.DOMoveX(obj.transform.position.x, LoadingIndicator.instance.survivalTime + surviveTime).SetEase(Ease.Linear)).
                Join(icon.GetComponent<CanvasGroup>().DOFade(1, 2).From(0));
        }
    }
}
