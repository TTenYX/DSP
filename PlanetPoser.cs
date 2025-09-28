using System;
using UnityEngine;

public class PlanetPoser : CameraPoser
{
	public float distMin
	{
		get
		{
			return this.planetRadius * 0.1f;
		}
	}

	public float distMax
	{
		get
		{
			return this.planetRadius * 3.2f;
		}
	}

	public float distBegin
	{
		get
		{
			return this.planetRadius * 2f;
		}
	}

	public float altMax
	{
		get
		{
			return this.planetRadius * 1.05f;
		}
	}

	public void ResetVars()
	{
		if (!this.useGlobal)
		{
			this.alt = 0f;
			this.dist = (this.distWanted = this.distBegin);
			this.rotation = (this.rotationWanted = this.rotationBegin);
		}
	}

	public override void Init()
	{
		this.ResetVars();
	}

	public void ToWanted()
	{
		this.dist = this.distWanted;
		this.rotation = this.rotationWanted;
		this.Calculate();
	}

	public override void Calculate()
	{
		this.maxDistanceReached = false;
		this.inNearView = false;
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		if (VFInput._cameraRTSRotateButton.pressing && !VFInput.inFullscreenGUI)
		{
			num += VFInput.mouseMoveAxis.x * 5f * this.mouseRotateXSens * GameCamera.camRotSensX * this.weight;
			num2 += VFInput.mouseMoveAxis.y * 5f * this.mouseRotateYSens * GameCamera.camRotSensY * this.weight;
		}
		if (VFInput._cameraRTSRollButton.pressing && !VFInput.inFullscreenGUI)
		{
			num3 += VFInput.mouseMoveAxis.x * 5f * this.mouseRotateXSens * GameCamera.camRotSensX * this.weight;
		}
		if (this.target != null)
		{
			CameraPose cameraPose = this.target.cameraPose;
			Vector3 vector = this.rotation * Vector3.right;
			Vector3 vector2 = this.rotation * Vector3.up;
			Vector3 vector3 = this.rotation * Vector3.forward;
			float num4 = (VFInput.inFullscreenGUI ? 0f : ((VFInput._cameraZoomIn + VFInput._cameraZoomOut) * GameCamera.camZoomSens * this.planetRadius * -2f));
			this.distWanted += num4;
			this.distWanted = Mathf.Clamp(this.distWanted, this.distMin, this.distMax);
			if (this.distWanted > this.distMax - 0.01f && this.weight > 0.99f)
			{
				this.maxDistanceReached = true;
			}
			if (this.dist / this.distMin < 1.1f && this.weight > 0.99f)
			{
				this.inNearView = true;
			}
			this.dist = Lerp.Tween(this.dist, this.distWanted, this.damp * 100f);
			float num5 = Mathf.InverseLerp(this.distMin, this.distMax, this.dist);
			float num6 = Mathf.Sqrt(num * num + num2 * num2) * (num5 * 0.87f + 0.13f);
			float num7 = num3;
			if (num6 > 0f)
			{
				Quaternion quaternion = Quaternion.AngleAxis(num6, (vector3 * num - vector * num2).normalized);
				this.rotationWanted = quaternion * this.rotationWanted;
			}
			if (num7 != 0f)
			{
				Quaternion quaternion2 = Quaternion.AngleAxis(num7, vector2);
				this.rotationWanted = quaternion2 * this.rotationWanted;
			}
			this.rotation = Lerp.Tween(this.rotation, this.rotationWanted, this.damp * 100f);
			float num8 = this.altDistCurve.Evaluate(num5);
			float num9 = this.pitchAltCurve.Evaluate(num8) * 90f;
			this.alt = num8 * this.altMax;
			cameraPose.position = this.alt * (this.rotation * Vector3.up);
			Vector3 zero = Vector3.zero;
			Quaternion identity = Quaternion.identity;
			cameraPose.rotation = this.rotation;
			this.target.cameraPose = cameraPose;
			Vector3 position = cameraPose.position;
			Quaternion quaternion3 = cameraPose.rotation;
			Vector3 vector4 = quaternion3 * (Quaternion.AngleAxis(num9, Vector3.left) * Vector3.up);
			Vector3 vector5 = quaternion3 * Vector3.forward;
			Vector3 vector6 = position + vector4 * this.dist - vector5 * this.planetRadius * 0.1f * Mathf.Clamp01(Mathf.Pow(num5, 3f));
			Quaternion quaternion4 = Quaternion.LookRotation(-vector4, this.rotation * Vector3.forward);
			base.cameraPose = new CameraPose(vector6, quaternion4, this.normalFov, this.near, this.far);
		}
	}

	public CameraPoser target;

	[Range(-4f, 4f)]
	public float mouseRotateXSens = 1f;

	[Range(-4f, 4f)]
	public float mouseRotateYSens = 1f;

	[Range(0.005f, 1f)]
	public float damp = 0.1f;

	public float planetRadius = 200f;

	public bool maxDistanceReached;

	public bool inNearView;

	public float normalFov = 60f;

	[NonSerialized]
	public Quaternion rotationBegin;

	[NonSerialized]
	public float weight = 1f;

	[NonSerialized]
	public float alt;

	[NonSerialized]
	public float dist;

	[NonSerialized]
	public float distWanted;

	[NonSerialized]
	public Quaternion rotation;

	[NonSerialized]
	public Quaternion rotationWanted;

	public AnimationCurve altDistCurve = AnimationCurve.Constant(0f, 1f, 0f);

	public AnimationCurve pitchAltCurve = AnimationCurve.Constant(0f, 1f, 0f);

	public bool useGlobal;

	public bool lockCursor;
}
