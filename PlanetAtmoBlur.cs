using System;
using UnityEngine;

public class PlanetAtmoBlur : MonoBehaviour
{
	private void Start()
	{
		this.planetAtmoBlurRTex = new RenderTexture(Screen.width / 4, Screen.height / 4, 24);
		this.cam.targetTexture = this.planetAtmoBlurRTex;
		this.cam.cullingMask = 1 << base.gameObject.layer;
		this.blurMat = Object.Instantiate<Material>(this.blurRenderer.sharedMaterial);
		this.blurRenderer.sharedMaterial = this.blurMat;
		Shader.SetGlobalTexture("_Global_AtmoBlurTex", this.planetAtmoBlurRTex);
		this.updatedCameraPos = Vector3.zero;
		this.updatedCameraRot = Quaternion.identity;
	}

	private void OnDestroy()
	{
		if (this.planetAtmoBlurRTex != null)
		{
			Object.Destroy(this.planetAtmoBlurRTex);
			this.planetAtmoBlurRTex = null;
		}
		if (this.blurMat != null)
		{
			Object.Destroy(this.blurMat);
			this.blurMat = null;
		}
	}

	private void Update()
	{
		DeepProfiler.BeginSample(DPEntry.LocalVFX, -1, 73L);
		bool flag = GameMain.localPlanet != null && GameMain.localPlanet.type != EPlanetType.Gas;
		float num = (flag ? Mathf.Clamp01((800f - GameMain.mainPlayer.position.magnitude) / 300f) : 0f);
		if (num < 0.0001f)
		{
			flag = false;
		}
		if (DSPGame.globalOption.dof == 0f)
		{
			flag = false;
		}
		if (flag)
		{
			Vector3 localPosition = GameCamera.main.transform.localPosition;
			Quaternion localRotation = GameCamera.main.transform.localRotation;
			if (Vector3.SqrMagnitude(this.updatedCameraPos - localPosition) > 0.5f || Quaternion.Angle(localRotation, this.updatedCameraRot) > 0.2f)
			{
				this.updatedCameraPos = localPosition;
				this.updatedCameraRot = localRotation;
				this.cam.enabled = true;
			}
			else
			{
				this.cam.enabled = false;
			}
			this.blurRenderer.enabled = true;
			this.cam.fieldOfView = Camera.main.fieldOfView;
			this.blurMat.SetVector("_PlanetRadius", new Vector4(200f, 200f, 240f, num));
			Shader.SetGlobalTexture("_Global_AtmoBlurTex", this.planetAtmoBlurRTex);
			this.disableCountdown = 2;
		}
		else if (this.disableCountdown <= 0)
		{
			this.cam.enabled = false;
			this.blurRenderer.enabled = false;
		}
		else
		{
			this.disableCountdown--;
			this.cam.enabled = true;
			this.blurRenderer.enabled = true;
		}
		DeepProfiler.EndSample(-1, -2L);
	}

	public Camera cam;

	public RenderTexture planetAtmoBlurRTex;

	public Renderer blurRenderer;

	public Material blurMat;

	private Vector3 updatedCameraPos;

	private Quaternion updatedCameraRot;

	private int disableCountdown;
}
