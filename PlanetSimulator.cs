using System;
using UnityEngine;
using UnityEngine.Rendering;

public class PlanetSimulator : MonoBehaviour
{
	public void SetPlanetData(PlanetData planet)
	{
		this.planetData = planet;
		if (this.planetData.atmosMaterial != null)
		{
			this.atmoTrans0 = new GameObject("Atmosphere")
			{
				layer = 31
			}.transform;
			this.atmoTrans0.parent = base.transform;
			this.atmoTrans0.localPosition = Vector3.zero;
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
			gameObject.layer = 31;
			this.atmoTrans1 = gameObject.transform;
			this.atmoTrans1.parent = this.atmoTrans0;
			this.atmoTrans1.localPosition = Vector3.zero;
			Object.Destroy(gameObject.GetComponent<Collider>());
			Renderer component = gameObject.GetComponent<Renderer>();
			this.atmoMat = this.planetData.atmosMaterial;
			this.atmoMatLate = this.planetData.atmosMaterialLate;
			component.sharedMaterials = new Material[] { this.atmoMat, this.atmoMatLate };
			component.shadowCastingMode = ShadowCastingMode.Off;
			component.receiveShadows = false;
			component.lightProbeUsage = LightProbeUsage.Off;
			component.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
			this.atmoTrans1.localScale = Vector3.one * (planet.realRadius * 5f);
			this.atmoMatRadiusParam = this.atmoMat.GetVector("_PlanetRadius");
			this.oceanMat = this.planetData.oceanMaterial;
			if (this.oceanMat != null)
			{
				this.oceanRenderQueue = this.oceanMat.renderQueue;
			}
		}
		this.lookCamera = Camera.main.transform;
		this.universe = GameMain.universeSimulator;
		this.star = this.universe.FindStarSimulator(planet.star);
	}

	public void SetLayers()
	{
		if (!this.layerSet)
		{
			this.planetData.gameObject.layer = 0;
			this.planetData.bodyObject.SetLayer(9, true);
			if (this.oceanCollider != null)
			{
				if (this.planetData.iceFlag > 0)
				{
					this.oceanCollider.gameObject.layer = 9;
					this.oceanCollider.isTrigger = false;
				}
				else
				{
					this.oceanCollider.gameObject.layer = 4;
				}
			}
			if (this.atmoTrans0 != null)
			{
				this.atmoTrans0.gameObject.layer = 0;
			}
			if (this.atmoTrans1 != null)
			{
				this.atmoTrans1.gameObject.layer = 0;
			}
			if (this.cloudSimulator != null)
			{
				this.cloudSimulator.gameObject.layer = 0;
			}
			this.layerSet = true;
		}
	}

	public void UpdateUniversalPosition(VectorLF3 playerUPos, Vector3 cameraPos)
	{
		if (this.planetData == null || this.planetData.loading || this.planetData.factoryLoading)
		{
			return;
		}
		this.SetLayers();
		PlanetData localPlanet = GameMain.localPlanet;
		bool flag = this.isLocal != (localPlanet == this.planetData);
		this.isLocal = localPlanet == this.planetData;
		bool flag2 = PlanetSimulator.sOptionCastShadow != this.optionCastShadow;
		if (flag || flag2)
		{
			foreach (Renderer renderer in this.surfaceRenderer)
			{
				renderer.receiveShadows = this.isLocal;
				renderer.shadowCastingMode = ((this.isLocal && PlanetSimulator.sOptionCastShadow) ? ShadowCastingMode.On : ShadowCastingMode.Off);
			}
			this.optionCastShadow = PlanetSimulator.sOptionCastShadow;
		}
		this.reformRenderer.receiveShadows = this.isLocal;
		bool flag3 = this.isLocal && this.planetData.type != EPlanetType.Gas;
		if (this.sphereCollider.enabled == flag3)
		{
			Collider[] array2 = this.surfaceCollider;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].enabled = flag3;
			}
			if (this.oceanCollider != null)
			{
				this.oceanCollider.enabled = flag3;
			}
			this.sphereCollider.enabled = !flag3;
		}
		VectorLF3 vectorLF = this.planetData.uPosition;
		Quaternion quaternion = Quaternion.identity;
		if (localPlanet != null)
		{
			quaternion = localPlanet.runtimeRotation;
			if (localPlanet == this.planetData)
			{
				vectorLF = VectorLF3.zero;
			}
			else
			{
				vectorLF -= localPlanet.uPosition;
				vectorLF = Maths.QInvRotateLF(quaternion, vectorLF);
			}
		}
		else
		{
			vectorLF -= playerUPos;
		}
		float num = 1f;
		Vector3 vector;
		UniverseSimulator.VirtualMapping(vectorLF.x, vectorLF.y, vectorLF.z, cameraPos, out vector, out num, 10000.0);
		Vector3 vector2 = Vector3.one * num;
		if (base.transform.localPosition != vector)
		{
			base.transform.localPosition = vector;
		}
		if (this.planetData == localPlanet)
		{
			if (base.transform.localPosition.sqrMagnitude > 0f)
			{
				base.transform.localPosition = Vector3.zero;
			}
			if (base.transform.localRotation != Quaternion.identity)
			{
				base.transform.localRotation = Quaternion.identity;
			}
		}
		else
		{
			base.transform.localRotation = Quaternion.Inverse(quaternion) * this.planetData.runtimeRotation;
		}
		if (base.transform.localScale != vector2)
		{
			base.transform.localScale = vector2;
		}
		Vector3 vector3 = Quaternion.Inverse(quaternion) * (this.planetData.star.uPosition - this.planetData.uPosition).normalized;
		if (localPlanet == this.planetData && FactoryModel.whiteMode0)
		{
			vector3 = -GameCamera.instance.camLight.transform.forward;
		}
		float magnitude = (this.lookCamera.localPosition - base.transform.localPosition).magnitude;
		Quaternion localRotation = base.transform.localRotation;
		Vector4 vector4 = new Vector4(localRotation.x, localRotation.y, localRotation.z, localRotation.w);
		if (this.surfaceRenderer != null && this.surfaceRenderer.Length != 0)
		{
			Material sharedMaterial = this.surfaceRenderer[0].sharedMaterial;
			sharedMaterial.SetVector("_SunDir", vector3);
			sharedMaterial.SetVector("_Rotation", new Vector4(localRotation.x, localRotation.y, localRotation.z, localRotation.w));
			sharedMaterial.SetFloat("_Distance", magnitude);
		}
		if (this.reformRenderer != null && this.reformMat0 != null && this.reformMat1 != null && this.planetData.factory != null)
		{
			PlatformSystem platformSystem = this.planetData.factory.platformSystem;
			ComputeBuffer reformOffsetsBuffer = platformSystem.reformOffsetsBuffer;
			ComputeBuffer reformDataBuffer = platformSystem.reformDataBuffer;
			this.reformMat0.SetFloat("_LatitudeCount", (float)platformSystem.latitudeCount);
			this.reformMat0.SetVector("_SunDir", vector3);
			this.reformMat0.SetFloat("_Distance", magnitude);
			this.reformMat0.SetVector("_Rotation", vector4);
			this.reformMat0.SetTexture("_ColorsTexture", platformSystem.reformColorsTex);
			this.reformMat1.SetFloat("_LatitudeCount", (float)platformSystem.latitudeCount);
			this.reformMat1.SetVector("_SunDir", vector3);
			this.reformMat1.SetFloat("_Distance", magnitude);
			this.reformMat1.SetVector("_Rotation", vector4);
			this.reformMat1.SetTexture("_ColorsTexture", platformSystem.reformColorsTex);
			if (platformSystem.reformData != null && reformDataBuffer != null)
			{
				reformOffsetsBuffer.SetData(platformSystem.reformOffsets);
				reformDataBuffer.SetData(platformSystem.reformData);
				this.reformMat0.SetBuffer("_OffsetsBuffer", reformOffsetsBuffer);
				this.reformMat0.SetBuffer("_DataBuffer", reformDataBuffer);
				this.reformMat1.SetBuffer("_OffsetsBuffer", reformOffsetsBuffer);
				this.reformMat1.SetBuffer("_DataBuffer", reformDataBuffer);
			}
		}
	}

	private void LateUpdate()
	{
		PlanetData localPlanet = GameMain.localPlanet;
		Quaternion quaternion = ((localPlanet != null) ? localPlanet.runtimeRotation : Quaternion.identity);
		Vector3 vector = Quaternion.Inverse(quaternion) * (this.planetData.star.uPosition - this.planetData.uPosition).normalized;
		if (FactoryModel.whiteMode0)
		{
			vector = -GameCamera.instance.camLight.transform.forward;
		}
		if (localPlanet == this.planetData && localPlanet != null)
		{
			if (this.surfaceRenderer != null && this.surfaceRenderer.Length != 0)
			{
				this.surfaceRenderer[0].sharedMaterial.SetVector("_SunDir", vector);
			}
			if (this.reformMat0 != null)
			{
				this.reformMat0.SetVector("_SunDir", vector);
			}
			if (this.reformMat1 != null)
			{
				this.reformMat1.SetVector("_SunDir", vector);
			}
			if (this.atmoMat != null)
			{
				this.atmoMat.SetVector("_SunDir", vector);
				this.atmoMat.SetVector("_PlanetPos", base.transform.localPosition);
			}
			if (this.atmoMatLate != null)
			{
				this.atmoMatLate.SetVector("_SunDir", vector);
				this.atmoMatLate.SetVector("_PlanetPos", base.transform.localPosition);
			}
		}
		if (this.cloudSimulator != null)
		{
			this.cloudSimulator.OnLateUpdate();
		}
		if (this.oceanMat != null)
		{
			if (this.oceanRenderQueue > 2987)
			{
				this.oceanMat.renderQueue = ((localPlanet == this.planetData) ? this.oceanRenderQueue : 2988);
			}
			this.oceanMat.SetColor("_Planet_WaterAmbientColor0", this.planetData.ambientDesc.waterAmbientColor0);
			this.oceanMat.SetColor("_Planet_WaterAmbientColor1", this.planetData.ambientDesc.waterAmbientColor1);
			this.oceanMat.SetColor("_Planet_WaterAmbientColor2", this.planetData.ambientDesc.waterAmbientColor2);
		}
		if (this.atmoTrans0 != null && this.planetData != null && !this.planetData.loading && !this.planetData.factoryLoading)
		{
			this.atmoTrans0.rotation = this.lookCamera.localRotation;
			Vector4 vector2 = ((GameCamera.generalTarget == null) ? Vector3.zero : GameCamera.generalTarget.position);
			Vector3 position = GameCamera.main.transform.position;
			if (vector2.sqrMagnitude == 0f)
			{
				if (GameCamera.instance.isPlanetMode)
				{
					vector2 = (position + GameCamera.main.transform.forward * 30f).normalized * this.planetData.realRadius;
				}
				else
				{
					vector2 = GameMain.mainPlayer.position;
				}
			}
			Vector3 vector3 = this.lookCamera.localPosition - base.transform.localPosition;
			float magnitude = vector3.magnitude;
			VectorLF3 vectorLF = this.planetData.uPosition;
			if (localPlanet != null)
			{
				quaternion = localPlanet.runtimeRotation;
				if (localPlanet == this.planetData)
				{
					vectorLF = VectorLF3.zero;
				}
				else
				{
					vectorLF -= localPlanet.uPosition;
					vectorLF = Maths.QInvRotateLF(quaternion, vectorLF);
				}
			}
			else if (GameMain.mainPlayer != null)
			{
				vectorLF -= GameMain.mainPlayer.uPosition;
			}
			float num = 1f;
			Vector3 vector4;
			UniverseSimulator.VirtualMapping(vectorLF.x, vectorLF.y, vectorLF.z, position, out vector4, out num, 10000.0);
			float num2 = Vector3.Dot(vector3, this.lookCamera.forward);
			this.atmoTrans1.localPosition = new Vector3(0f, 0f, Mathf.Clamp(num2 + 10f, 0f, 320f));
			float fieldOfView = GameCamera.main.fieldOfView;
			float aspect = GameCamera.main.aspect;
			float num3 = Mathf.Atan(Mathf.Tan(fieldOfView / 2f * 0.017453292f) * aspect) * 2f * 57.29578f;
			if (num3 > 90f)
			{
				this.atmoTrans1.localScale = Vector3.one * (this.planetData.realRadius * 5f * Mathf.Tan(num3 / 2f * 0.017453292f));
			}
			else if (this.atmoTrans1.localScale.x != this.planetData.realRadius * 5f)
			{
				this.atmoTrans1.localScale = Vector3.one * (this.planetData.realRadius * 5f);
			}
			float num4 = Mathf.Clamp01(8000f / magnitude);
			float num5 = Mathf.Clamp01(4000f / magnitude);
			float num6 = Mathf.Max(0f, magnitude / 6000f - 1f);
			Vector4 vector5 = this.atmoMatRadiusParam;
			vector5.z = vector5.x + (this.atmoMatRadiusParam.z - this.atmoMatRadiusParam.x) * (2.7f - num5 * 1.7f);
			vector5 *= num;
			this.atmoMat.SetVector("_PlanetPos", base.transform.localPosition);
			this.atmoMat.SetVector("_SunDir", vector);
			this.atmoMat.SetVector("_PlanetRadius", vector5);
			this.atmoMat.SetColor("_Color4", this.star.sunAtmosColor);
			this.atmoMat.SetColor("_Sky4", this.star.sunriseAtmosColor);
			this.atmoMat.SetVector("_LocalPos", vector2);
			this.atmoMat.SetFloat("_SunRiseScatterPower", Mathf.Max(60f, (magnitude - this.planetData.realRadius * 2f) * 0.18f));
			this.atmoMat.SetFloat("_IntensityControl", num4);
			this.atmoMat.SetFloat("_DistanceControl", num6);
			this.atmoMat.renderQueue = ((this.planetData == localPlanet) ? 2991 : 2989);
			this.atmoMatLate.SetVector("_PlanetPos", base.transform.localPosition);
			this.atmoMatLate.SetVector("_SunDir", vector);
			this.atmoMatLate.SetVector("_PlanetRadius", vector5);
			this.atmoMatLate.SetColor("_Color4", this.star.sunAtmosColor);
			this.atmoMatLate.SetColor("_Sky4", this.star.sunriseAtmosColor);
			this.atmoMatLate.SetVector("_LocalPos", vector2);
			this.atmoMatLate.SetFloat("_SunRiseScatterPower", Mathf.Max(60f, (magnitude - this.planetData.realRadius * 2f) * 0.18f));
			this.atmoMatLate.SetFloat("_IntensityControl", num4);
			this.atmoMatLate.SetFloat("_DistanceControl", num6);
			if (this.planetData == localPlanet)
			{
				this.atmoMatLate.renderQueue = 3200;
				this.atmoMatLate.SetInt("_StencilRef", 2);
				this.atmoMatLate.SetInt("_StencilComp", 3);
			}
			else
			{
				this.atmoMatLate.renderQueue = 2989;
				this.atmoMatLate.SetInt("_StencilRef", 0);
				this.atmoMatLate.SetInt("_StencilComp", 1);
			}
		}
		this.GpuAnalysis();
	}

	private void GpuAnalysis()
	{
		if (PerformanceMonitor.GpuProfilerOn)
		{
			if (this.surfaceRenderer != null)
			{
				foreach (Renderer renderer in this.surfaceRenderer)
				{
					if (renderer != null && renderer.enabled && renderer.gameObject.activeInHierarchy)
					{
						PerformanceMonitor.RecordGpuWork(EGpuWorkEntry.Universe, 1, renderer.GetComponent<MeshFilter>().sharedMesh.vertexCount);
					}
				}
			}
			if (this.reformRenderer != null && this.reformRenderer.enabled && this.reformRenderer.gameObject.activeInHierarchy)
			{
				PerformanceMonitor.RecordGpuWork(EGpuWorkEntry.Universe, 1, this.reformRenderer.GetComponent<MeshFilter>().sharedMesh.vertexCount);
			}
			if (this.oceanCollider != null && this.oceanCollider.gameObject.activeInHierarchy)
			{
				MeshFilter component = this.oceanCollider.GetComponent<MeshFilter>();
				if (component != null)
				{
					PerformanceMonitor.RecordGpuWork(EGpuWorkEntry.Universe, 1, component.sharedMesh.vertexCount);
				}
			}
		}
	}

	public PlanetData planetData;

	public Renderer[] surfaceRenderer;

	public Renderer atmosRenderer;

	public Renderer farRenderer;

	public Renderer reformRenderer;

	public Collider[] surfaceCollider;

	public Collider oceanCollider;

	public SphereCollider sphereCollider;

	public Transform atmoTrans0;

	public Transform atmoTrans1;

	public Material atmoMat;

	public Material atmoMatLate;

	public Vector4 atmoMatRadiusParam;

	public Material oceanMat;

	public int oceanRenderQueue;

	public CloudSimulator cloudSimulator;

	public Material reformMat0;

	public Material reformMat1;

	public static bool sOptionCastShadow;

	public bool optionCastShadow;

	private Transform lookCamera;

	private UniverseSimulator universe;

	private StarSimulator star;

	private bool layerSet;

	private bool isLocal;
}
