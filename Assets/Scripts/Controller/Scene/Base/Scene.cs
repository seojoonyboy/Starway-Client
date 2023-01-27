using System;
using UnityEngine;
using com.snowballs.SWHJ.client.view;


namespace com.snowballs.SWHJ.presenter
{
    public class Scene : MonoBehaviour
    {
        [SerializeField] protected View mainSceneView;

        int state;
        public int State { get { return this.state; } }

        private event Action stateFunctor;
        private event Action stateCloseFunctor;

        protected void SetState<T>(T state)
        {
            Debug.Log(string.Format("State changed to {0}", state.ToString()));
            this.state = state.GetHashCode();

            var stateClose = this.stateCloseFunctor;
            this.stateCloseFunctor = null;
            this.stateFunctor = null;

            if (stateClose != null)
                stateClose();
        }

        private void Update()
        {
            this.OnUpdate();

            if (this.stateFunctor != null)
                this.stateFunctor();
        }

        protected void AddStateTask(Action task)
        {
            this.stateFunctor += task;
        }

        protected void RemoveStateTask(Action task)
        {
            this.stateFunctor -= task;
        }

        public void Back()
        {
            CommonProcessController.PlayButtonSound();
            this.OnBack();
        }

        protected virtual void OnUpdate() { }
        protected virtual void OnClose() { }

        protected virtual void OnBack() { }

        private void OnDestroy()
        {
            this.OnClose();
        }
    }
}
