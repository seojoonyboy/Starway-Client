using UnityEngine;


[RequireComponent(typeof(ParticleSystem))]
public class ParticleSystemNormalCallback : MonoBehaviour
{
	[SerializeField]
	private GameObject obj;

	void OnParticleSystemStopped()
	{
		if (obj != null)
			this.obj.SetActive(false);
	}

}
