using UnityEngine;

//[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class HorizontalCamera : MonoBehaviour
{
	[HideInInspector]
	public float designTimeVerticalFieldOfView = 119;

	[HideInInspector]
	public int designTimeWidth = 2048;

	[HideInInspector]
	public int designTimeHeight = 1440;

	private float hFOVInRads;

	private int prevWidth;
	private int prevHeight;

	void Awake()
	{

		prevWidth = designTimeWidth;
		prevHeight = designTimeHeight;

		float aspectRatio = (float)designTimeWidth / (float)designTimeHeight;
		float vFOVInRads = designTimeVerticalFieldOfView * Mathf.Deg2Rad;
		hFOVInRads = 2f * Mathf.Atan(Mathf.Tan(vFOVInRads / 2f) * aspectRatio);

		SetRatio();
	}

	/*void Update()
	{

		if (Screen.width != prevWidth || Screen.height != prevHeight)
		{

			float aspectRatio = (float)Screen.width / (float)Screen.height;

			float vFOVInRads = 2f * Mathf.Atan(Mathf.Tan(hFOVInRads / 2f) / aspectRatio);

			Debug.Log("Screen resolution change. Recomputing aspect ratio (" + aspectRatio + ") and field of view (" + vFOVInRads * Mathf.Rad2Deg + ")");

			foreach (Camera cam in GameObject.FindObjectsOfType(typeof(Camera)))
			{
				cam.fieldOfView = vFOVInRads * Mathf.Rad2Deg;
			}
		}
	}*/

	void SetRatio()
    {
		if (Screen.width != prevWidth || Screen.height != prevHeight)
		{
			float aspectRatio = (float)Screen.width / (float)Screen.height;

			float baseRatio = (float)designTimeWidth / (float)designTimeHeight;

			if (aspectRatio > baseRatio)
			{
				float vFOVInRads = 2f * Mathf.Atan(Mathf.Tan(hFOVInRads / 2f) / aspectRatio);

				SBDebug.Log("Screen resolution change. Recomputing aspect ratio (" + aspectRatio + ") and field of view (" + vFOVInRads * Mathf.Rad2Deg + ")");

				/*foreach (Camera cam in GameObject.FindObjectsOfType(typeof(Camera)))
				{
					cam.fieldOfView = vFOVInRads * Mathf.Rad2Deg;
				}*/
				this.GetComponent<Camera>().fieldOfView = vFOVInRads * Mathf.Rad2Deg;
			}
		}
		else
        {
			/*foreach (Camera cam in GameObject.FindObjectsOfType(typeof(Camera)))
			{
				cam.fieldOfView = designTimeVerticalFieldOfView;
			}*/
			this.GetComponent<Camera>().fieldOfView = designTimeVerticalFieldOfView;
		}
	}

	/*private Camera m_camera;
	private float lastAspect;

#pragma warning disable 0649
	[SerializeField]
	private float m_fieldOfView = 100f;
	public float FieldOfView
	{
		get { return m_fieldOfView; }
		set
		{
			if (m_fieldOfView != value)
			{
				m_fieldOfView = value;
				RefreshCamera();
			}
		}
	}

	[SerializeField]
	private float m_orthographicSize = 5f;
	public float OrthographicSize
	{
		get { return m_orthographicSize; }
		set
		{
			if (m_orthographicSize != value)
			{
				m_orthographicSize = value;
				RefreshCamera();
			}
		}
	}
#pragma warning restore 0649

	private void OnEnable()
	{
		RefreshCamera();

#if UNITY_EDITOR
		UnityEditor.EditorApplication.update -= Update;
		UnityEditor.EditorApplication.update += Update;
#endif
	}

	private void Update()
	{
		float aspect = m_camera.aspect;
		if (aspect != lastAspect)
			AdjustCamera(aspect);
	}

	public void RefreshCamera()
	{
		if (!m_camera)
			m_camera = GetComponent<Camera>();

		AdjustCamera(m_camera.aspect);
	}

	private void AdjustCamera(float aspect)
	{
		lastAspect = aspect;

		// Credit: https://forum.unity.com/threads/how-to-calculate-horizontal-field-of-view.16114/#post-2961964
		float _1OverAspect = 1.777f / aspect;
		m_camera.fieldOfView = 2f * Mathf.Atan(Mathf.Tan(m_fieldOfView * Mathf.Deg2Rad * 0.5f) * _1OverAspect) * Mathf.Rad2Deg;
		m_camera.orthographicSize = m_orthographicSize * _1OverAspect;
	}

#if UNITY_EDITOR
	private void OnValidate()
	{
		RefreshCamera();
	}

	private void OnDisable()
	{
		UnityEditor.EditorApplication.update -= Update;
	}
#endif*/
}