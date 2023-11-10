using Artistar.Rhythm.Controller;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(ParticleSystem))]
public class ParticleSystemCallback : MonoBehaviour
{
	[SerializeField]
	private ParticleSystem effectParticle;

	private TouchEffectController effectController;

	public void SetCallback(TouchEffectController controller)
	{
		this.effectController = controller;

		var main = effectParticle.main;
		main.stopAction = ParticleSystemStopAction.Callback;
	}

	void OnParticleSystemStopped()
	{
		if (this.gameObject.activeInHierarchy)
		{
			if (this.gameObject.activeInHierarchy && this.effectController != null)
			{
			//	this.effectController.particleSystemStopCallback?.Invoke();
			}
		}
	}

}
