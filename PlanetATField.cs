using System;
using System.IO;
using UnityEngine;

public class PlanetATField
{
	public PlanetATField(PlanetData _planet)
	{
		this.planet = _planet;
		this.factory = this.planet.factory;
		this.defense = this.factory.defenseSystem;
		this.gameData = this.factory.gameData;
		this.spaceSector = this.gameData.spaceSector;
		this.physicsMeshVertsOriginal = Configs.combat.planetATFieldPhysicsVerts;
		this.physicsMeshIndicesOriginal = Configs.combat.planetATFieldPhysicsIndices;
		this.physicsMeshVerts = null;
		this.physicsMeshNorms = null;
		this.physicsArgs = null;
		this.physicsMeshBuffer = null;
		this.physicsArgsBuffer = null;
		this.fieldGenerateShader = Configs.combat.planetATFieldGenerateShader;
		this.physicsMesh = null;
		this.physicsMeshCollider = null;
		this.isEmpty = true;
		this.isSpherical = false;
		this.displayMesh = Configs.combat.planetATFieldDisplayMesh;
		this.displayMaterial = Object.Instantiate<Material>(Configs.combat.planetATFieldDisplayMat);
		this.energy = 0L;
		this.energyMax = 0L;
		this.energyMaxTarget = 0L;
		this.recoverCD = 0;
		this.rigidTime = 0;
		this.generatorCount = 0;
		this.generatorMatrix = null;
		this.generatorCountPresent = 0;
		this.generatorMatrixPresent = null;
	}

	public PlanetATField(PlanetData _planet, bool import)
	{
		this.planet = _planet;
		this.factory = this.planet.factory;
		this.defense = this.factory.defenseSystem;
		this.gameData = this.factory.gameData;
		this.spaceSector = this.gameData.spaceSector;
		this.physicsMeshVertsOriginal = Configs.combat.planetATFieldPhysicsVerts;
		this.physicsMeshIndicesOriginal = Configs.combat.planetATFieldPhysicsIndices;
		this.physicsMeshVerts = null;
		this.physicsMeshNorms = null;
		this.physicsArgs = null;
		this.physicsMeshBuffer = null;
		this.physicsArgsBuffer = null;
		this.fieldGenerateShader = Configs.combat.planetATFieldGenerateShader;
		this.physicsMesh = null;
		this.physicsMeshCollider = null;
		this.isEmpty = true;
		this.isSpherical = false;
		this.displayMesh = Configs.combat.planetATFieldDisplayMesh;
		this.displayMaterial = Object.Instantiate<Material>(Configs.combat.planetATFieldDisplayMat);
		this.energy = 0L;
		this.energyMax = 0L;
		this.energyMaxTarget = 0L;
		this.recoverCD = 0;
		this.rigidTime = 0;
		this.generatorCount = 0;
		this.generatorMatrix = null;
		this.generatorCountPresent = 0;
		this.generatorMatrixPresent = null;
	}

	public void Free()
	{
		this.energy = 0L;
		this.energyMax = 0L;
		this.energyMaxTarget = 0L;
		this.recoverCD = 0;
		this.rigidTime = 0;
		this.generatorCount = 0;
		this.generatorMatrix = null;
		this.generatorCountPresent = 0;
		this.generatorMatrixPresent = null;
		this.gameData = null;
		this.spaceSector = null;
		this.planet = null;
		this.factory = null;
		this.spaceSector = null;
		this.defense = null;
		this.planetUPos = VectorLF3.zero;
		this.planetPrevUPos = VectorLF3.zero;
		this.planetURot = Quaternion.identity;
		this.planetPrevURot = Quaternion.identity;
		this.physicsMeshVertsOriginal = null;
		this.physicsMeshIndicesOriginal = null;
		this.physicsMeshVerts = null;
		this.physicsMeshNorms = null;
		this.physicsArgs = null;
		this.isEmpty = false;
		this.isSpherical = false;
		if (this.physicsMeshBuffer != null)
		{
			this.physicsMeshBuffer.Release();
			this.physicsMeshBuffer = null;
		}
		if (this.physicsArgsBuffer != null)
		{
			this.physicsArgsBuffer.Release();
			this.physicsArgsBuffer = null;
		}
		this.fieldGenerateShader = null;
		if (this.physicsMeshCollider != null)
		{
			Object.Destroy(this.physicsMeshCollider.gameObject);
			this.physicsMeshCollider = null;
		}
		if (this.physicsMesh != null)
		{
			Object.Destroy(this.physicsMesh);
			this.physicsMesh = null;
		}
		this.displayMesh = null;
		if (this.displayMaterial != null)
		{
			Object.Destroy(this.displayMaterial);
			this.displayMaterial = null;
		}
	}

	public double energyFill
	{
		get
		{
			double num = (((double)this.energyMax < 400000000.0) ? 400000000.0 : ((double)this.energyMax));
			return (double)this.energy / num;
		}
	}

	public double fillDemandRatio { get; private set; }

	public double globeFillRatio
	{
		get
		{
			return this.physicsArgs[0] / ((double)this.physicsMeshVertsOriginal.Length * 1000.0);
		}
	}

	public double globeDefenceCoveryRatio
	{
		get
		{
			return this.physicsArgs[1] / ((double)this.physicsMeshVertsOriginal.Length * 1000.0);
		}
	}

	public void GameTick(long tick, bool isActive)
	{
		bool flag = this.defense.fieldGenerators.count > 0;
		if (flag)
		{
			DeepProfiler.BeginSample(DPEntry.PlanetATField, -1, (long)this.planet.id);
		}
		if (isActive)
		{
			if (this.factory.index % 60 == (int)(tick % 60L))
			{
				this.SetPhysicsChangeSensitivity(85.8f);
			}
		}
		else if (this.factory.index % 180 == (int)(tick % 180L))
		{
			this.SetPhysicsChangeSensitivity(28.6f);
		}
		this.UpdatePlanetPose(tick);
		if (flag)
		{
			DeepProfiler.BeginSample(DPEntry.PlanetATFieldGenerator, -1, (long)this.planet.id);
		}
		this.UpdateGeneratorMatrix();
		this.CheckChangesForRecalculatePhysics();
		if (flag)
		{
			DeepProfiler.EndSample(-1, -2L);
		}
		this.UpdateColliderHotTicks();
		this.UpdateEnergy();
		this.ScrollFieldResistHistory();
		if (flag)
		{
			DeepProfiler.EndSample(-1, -2L);
		}
	}

	public void UpdatePhysicsShape(bool updateGeneratorMatrix = false)
	{
		if (updateGeneratorMatrix)
		{
			this.UpdateGeneratorMatrix();
		}
		this.SetPhysicsChangeSensitivity(10000f);
		this.CheckChangesForRecalculatePhysics();
	}

	public void UpdateGeneratorMatrix()
	{
		DataPool<FieldGeneratorComponent> fieldGenerators = this.defense.fieldGenerators;
		int count = fieldGenerators.count;
		this.generatorCount = 0;
		if (this.generatorMatrix != null)
		{
			Array.Clear(this.generatorMatrix, 0, 80);
		}
		if (count > 0)
		{
			if (this.generatorMatrix == null)
			{
				this.generatorMatrix = new Vector4[80];
			}
			if (this.generatorMatrixPresent == null)
			{
				this.generatorMatrixPresent = new Vector4[80];
			}
			FieldGeneratorComponent[] buffer = fieldGenerators.buffer;
			int cursor = fieldGenerators.cursor;
			Array.Clear(this.generatorMatrix, 0, 80);
			for (int i = 1; i < cursor; i++)
			{
				if (buffer[i].id == i)
				{
					this.generatorMatrix[this.generatorCount] = buffer[i].holder;
					this.generatorCount++;
					if (this.generatorCount == 80)
					{
						break;
					}
				}
			}
		}
	}

	public void UpdateFillDemandRatio()
	{
		lock (this)
		{
			if (this.energyMax == 0L || this.isEmpty || this.recoverCD > 0)
			{
				this.fillDemandRatio = 0.0;
			}
			else
			{
				this.fillDemandRatio = 3.001 - this.energyFill * 3.0;
				this.fillDemandRatio = ((this.fillDemandRatio < 1.0) ? ((this.fillDemandRatio < 0.0) ? 0.0 : this.fillDemandRatio) : 1.0);
			}
		}
	}

	private void UpdateEnergy()
	{
		if (this.energyMaxTarget > 0L)
		{
			this.energyMax = (long)((double)this.energyMax * 0.99 + (double)this.energyMaxTarget * 0.01 + 0.9999);
		}
		else
		{
			this.energyMax = 0L;
		}
		if (this.energy > this.energyMax)
		{
			this.energy = this.energyMax;
		}
		if (this.recoverCD > 0)
		{
			this.recoverCD--;
		}
		if (this.rigidTime > 0)
		{
			this.rigidTime--;
		}
	}

	private void UpdatePlanetPose(long time)
	{
		this.planetUPos = this.planet.uPosition;
		this.planetURot = this.planet.runtimeRotation;
		if (this.energy > 0L)
		{
			this.planet.PredictUPose((double)(time - 1L) * 0.016666666666666666, out this.planetPrevUPos, out this.planetPrevURot);
			return;
		}
		this.planetPrevUPos = this.planetUPos;
		this.planetPrevURot = this.planetURot;
	}

	public void BreakShield()
	{
		this.energy = 0L;
		if (this.rigidTime == 0)
		{
			this.recoverCD = 360;
		}
		this.ClearFieldResistHistory();
	}

	private void CheckChangesForRecalculatePhysics()
	{
		if (this.physicsChangeSensitivity > 0f)
		{
			float num = 0f;
			int num2 = ((this.generatorCountPresent > this.generatorCount) ? this.generatorCountPresent : this.generatorCount);
			if (num2 > 0)
			{
				for (int i = 0; i < num2; i++)
				{
					float num3 = this.generatorMatrixPresent[i].w;
					float num4 = this.generatorMatrix[i].w;
					float num5 = num4 - num3;
					if (num5 != 0f)
					{
						if (num4 == 1f)
						{
							num4 += 2f;
						}
						else if (num4 == 0f)
						{
							num4 -= 2f;
						}
						if (num3 == 1f)
						{
							num3 += 2f;
						}
						else if (num3 == 0f)
						{
							num3 -= 2f;
						}
						num5 = num4 - num3;
					}
					float num6 = this.generatorMatrix[i].x - this.generatorMatrixPresent[i].x;
					float num7 = this.generatorMatrix[i].y - this.generatorMatrixPresent[i].y;
					float num8 = this.generatorMatrix[i].z - this.generatorMatrixPresent[i].z;
					num += ((num6 < 0f) ? (-num6) : num6);
					num += ((num7 < 0f) ? (-num7) : num7);
					num += ((num8 < 0f) ? (-num8) : num8);
					num += ((num5 < 0f) ? (-num5) : num5);
					if (num * this.physicsChangeSensitivity > 0.9999f)
					{
						this.RecalculatePhysicsShape();
						break;
					}
				}
			}
		}
		this.physicsChangeSensitivity = 0f;
	}

	private void CreatePhysics()
	{
		int num = this.physicsMeshVertsOriginal.Length;
		if (this.physicsMeshVerts == null)
		{
			this.physicsMeshVerts = new Vector3[num];
		}
		if (this.physicsMeshNorms == null)
		{
			this.physicsMeshNorms = new Vector3[num];
		}
		if (this.physicsArgs == null)
		{
			this.physicsArgs = new uint[10];
		}
		if (this.physicsMeshBuffer == null)
		{
			this.physicsMeshBuffer = new ComputeBuffer(num * 2, 12, ComputeBufferType.Default);
		}
		if (this.physicsArgsBuffer == null)
		{
			this.physicsArgsBuffer = new ComputeBuffer(10, 4, ComputeBufferType.Default);
		}
		if (this.physicsMesh == null)
		{
			this.physicsMesh = new Mesh();
			this.physicsMesh.vertices = this.physicsMeshVertsOriginal;
			this.physicsMesh.normals = this.physicsMeshNorms;
			this.physicsMesh.triangles = this.physicsMeshIndicesOriginal;
			float num2 = (this.planet.realRadius + 60.8f + 0.2f) * 2f * 0.05f;
			this.physicsMesh.bounds = new Bounds(new Vector3(0f, 0f, 0f), new Vector3(num2, num2, num2));
		}
	}

	private void ClearPhysics()
	{
		this.physicsMeshVerts = null;
		this.physicsMeshNorms = null;
		this.physicsArgs = null;
		if (this.physicsMeshBuffer != null)
		{
			this.physicsMeshBuffer.Release();
			this.physicsMeshBuffer = null;
		}
		if (this.physicsArgsBuffer != null)
		{
			this.physicsArgsBuffer.Release();
			this.physicsArgsBuffer = null;
		}
		if (this.physicsMesh != null)
		{
			Object.Destroy(this.physicsMesh);
			this.physicsMesh = null;
		}
		if (this.physicsMeshCollider != null)
		{
			Object.Destroy(this.physicsMeshCollider.gameObject);
			this.physicsMeshCollider = null;
		}
		this.isEmpty = true;
		this.isSpherical = false;
	}

	public void SetPhysicsChangeSensitivity(float sens)
	{
		if (sens > this.physicsChangeSensitivity)
		{
			this.physicsChangeSensitivity = sens;
		}
	}

	public int colliderHotTicks { get; private set; }

	private void RecalculatePhysicsShape()
	{
		HighStopwatch highStopwatch = new HighStopwatch();
		highStopwatch.Begin();
		if (this.generatorCount > 0)
		{
			this.CreatePhysics();
			int num = this.physicsMeshVertsOriginal.Length;
			Array.Copy(this.physicsMeshVertsOriginal, this.physicsMeshVerts, num);
			Array.Clear(this.physicsArgs, 0, this.physicsArgs.Length);
			this.physicsMeshBuffer.SetData(this.physicsMeshVerts, 0, 0, num);
			this.physicsArgsBuffer.SetData(this.physicsArgs, 0, 0, this.physicsArgs.Length);
			this.fieldGenerateShader.SetInt("_VertexCount", num);
			this.fieldGenerateShader.SetBuffer(0, "_VertexBuffer", this.physicsMeshBuffer);
			this.fieldGenerateShader.SetBuffer(0, "_ArgsBuffer", this.physicsArgsBuffer);
			this.fieldGenerateShader.SetFloat("_PlanetRadius", this.planet.realRadius);
			this.fieldGenerateShader.SetFloat("_PhysicsScale", 0.05f);
			this.fieldGenerateShader.SetFloat("_FieldAltitude", 60.8f);
			this.fieldGenerateShader.SetFloat("_K", this.displayMaterial.GetFloat("_K"));
			this.fieldGenerateShader.SetInt("_GeneratorCount", this.generatorCount);
			this.fieldGenerateShader.SetVectorArray("_GeneratorMatrix", this.generatorMatrix);
			this.fieldGenerateShader.Dispatch(0, (num - 1) / 256 + 1, 1, 1);
			this.physicsMeshBuffer.GetData(this.physicsMeshVerts, 0, 0, num);
			this.physicsMeshBuffer.GetData(this.physicsMeshNorms, 0, num, num);
			this.physicsArgsBuffer.GetData(this.physicsArgs, 0, 0, this.physicsArgs.Length);
			if (this.physicsArgs[0] > 0U && this.isEmpty)
			{
				this.rigidTime = 600;
			}
			if (this.physicsArgs[0] == 0U)
			{
				this.isEmpty = true;
				this.isSpherical = false;
			}
			else if ((ulong)this.physicsArgs[0] >= (ulong)((long)(num * 1000)))
			{
				this.isEmpty = false;
				this.isSpherical = true;
			}
			else
			{
				this.isEmpty = false;
				this.isSpherical = false;
			}
			double num2 = this.physicsArgs[0] / ((double)num * 1000.0);
			this.energyMaxTarget = (long)(1200000000000.0 * num2 + 0.5);
			if (this.isEmpty || this.isSpherical)
			{
				this.CloseColliderObject();
			}
			else if (this.colliderHotTicks > 0)
			{
				this.OpenColliderObject();
			}
			else
			{
				this.CloseColliderObject();
			}
			if (this.physicsMeshCollider != null)
			{
				this.physicsMeshCollider.sharedMesh = null;
			}
			if (!this.isEmpty)
			{
				this.physicsMesh.vertices = this.physicsMeshVerts;
				this.physicsMesh.normals = this.physicsMeshNorms;
			}
			if (this.physicsMeshCollider != null)
			{
				this.physicsMeshCollider.sharedMesh = this.physicsMesh;
			}
			PlanetATField.recalculatePhysCounter++;
		}
		else
		{
			this.ClearPhysics();
			this.energyMaxTarget = 0L;
		}
		this.generatorCountPresent = this.generatorCount;
		if (this.generatorMatrix != null)
		{
			if (this.generatorMatrixPresent == null)
			{
				this.generatorMatrixPresent = new Vector4[80];
			}
			Array.Copy(this.generatorMatrix, this.generatorMatrixPresent, 80);
		}
		else
		{
			this.generatorMatrixPresent = null;
		}
		PlanetATField.recalculateCounter++;
		PlanetATField.recalculateTimeCost += highStopwatch.duration;
	}

	public static int recalculateCounter { get; private set; }

	public static int recalculatePhysCounter { get; private set; }

	public static double recalculateTimeCost { get; private set; }

	public static double recalculateAverageTimeCost
	{
		get
		{
			return PlanetATField.recalculateTimeCost / ((double)PlanetATField.recalculatePhysCounter + 1E-06);
		}
	}

	public void SetColliderHot(int hotTicks = 900)
	{
		this.colliderHotTicks = ((this.colliderHotTicks > hotTicks) ? this.colliderHotTicks : hotTicks);
		if (hotTicks > 0)
		{
			if (this.isEmpty || this.isSpherical)
			{
				this.CloseColliderObject();
				return;
			}
			this.OpenColliderObject();
		}
	}

	private void UpdateColliderHotTicks()
	{
		if (this.colliderHotTicks > 0)
		{
			int colliderHotTicks = this.colliderHotTicks;
			this.colliderHotTicks = colliderHotTicks - 1;
			if (this.colliderHotTicks <= 0)
			{
				this.CloseColliderObject();
			}
		}
	}

	private static Transform colliderGroup
	{
		get
		{
			if (PlanetATField._colliderGroup == null)
			{
				PlanetATField._colliderGroup = new GameObject("ATF Colliders")
				{
					transform = 
					{
						position = Vector3.zero,
						rotation = Quaternion.identity
					}
				}.transform;
			}
			return PlanetATField._colliderGroup;
		}
	}

	private void OpenColliderObject()
	{
		if (this.physicsMeshCollider == null)
		{
			GameObject gameObject = new GameObject(this.planet.displayName);
			gameObject.transform.SetParent(PlanetATField.colliderGroup, false);
			gameObject.transform.SetIdentity();
			gameObject.layer = 1;
			gameObject.SetActive(true);
			this.physicsMeshCollider = gameObject.AddComponent<MeshCollider>();
			this.physicsMeshCollider.convex = false;
			this.physicsMeshCollider.cookingOptions = MeshColliderCookingOptions.None;
			if (this.physicsMesh != null)
			{
				this.physicsMeshCollider.sharedMesh = this.physicsMesh;
			}
		}
	}

	private void CloseColliderObject()
	{
		if (this.physicsMeshCollider != null)
		{
			if (PlanetATField.colliderGroup.childCount <= 1)
			{
				Object.Destroy(PlanetATField.colliderGroup.gameObject);
			}
			else
			{
				Object.Destroy(this.physicsMeshCollider.gameObject);
			}
			this.physicsMeshCollider = null;
		}
	}

	public bool rayTesting { get; private set; }

	public void BeginRayTests(int hotTicks = 900)
	{
		if (!this.rayTesting)
		{
			this.SetColliderHot(hotTicks);
			this.rayTesting = true;
			this.rayTestCursor = 1;
			if (this.rayTests == null)
			{
				this.rayTests = new PlanetATField.RayTest[32];
			}
		}
	}

	public void AddRaycastTest(ERayTestSkillType skillType, int skillId, ref Vector3 beginPos, ref Vector3 endPos, float extendDist)
	{
		if (!this.rayTesting)
		{
			return;
		}
		if (this.rayTestCursor == this.rayTests.Length)
		{
			PlanetATField.RayTest[] array = this.rayTests;
			this.rayTests = new PlanetATField.RayTest[this.rayTests.Length * 2];
			Array.Copy(array, this.rayTests, array.Length);
		}
		ref PlanetATField.RayTest ptr = ref this.rayTests[this.rayTestCursor];
		ptr.skillType = skillType;
		ptr.skillId = skillId;
		ptr.testState = 0;
		ptr.beginPos = beginPos;
		ptr.endPos = endPos;
		ptr.endNormal.x = endPos.x - beginPos.x;
		ptr.endNormal.y = endPos.y - beginPos.y;
		ptr.endNormal.z = endPos.z - beginPos.z;
		ptr.dist = ptr.endNormal.magnitude;
		if (ptr.dist > 0f)
		{
			ref PlanetATField.RayTest ptr2 = ref ptr;
			ptr2.endNormal.x = ptr2.endNormal.x / ptr.dist;
			ref PlanetATField.RayTest ptr3 = ref ptr;
			ptr3.endNormal.y = ptr3.endNormal.y / ptr.dist;
			ref PlanetATField.RayTest ptr4 = ref ptr;
			ptr4.endNormal.z = ptr4.endNormal.z / ptr.dist;
		}
		ptr.dist += extendDist;
		this.rayTestCursor++;
	}

	public void DoRayTests()
	{
		if (!this.rayTesting)
		{
			return;
		}
		if (this.rayTestCursor <= 1)
		{
			return;
		}
		if (this.isEmpty)
		{
			return;
		}
		if (this.energy <= 0L)
		{
			return;
		}
		this.SetColliderHot(1);
		float num = this.planet.realRadius - 2f;
		num *= num;
		float num2 = this.planet.realRadius + 60.8f;
		for (int i = 1; i < this.rayTestCursor; i++)
		{
			ref PlanetATField.RayTest ptr = ref this.rayTests[i];
			float dist = ptr.dist;
			Vector3 endNormal = ptr.endNormal;
			if (this.isSpherical)
			{
				ptr.testState = 0;
				if (Phys.RayCastSphere(ref ptr.beginPos, ref endNormal, dist, ref this._zeroVector, num2, out this._rchcpu))
				{
					ptr.testState = 3;
					ptr.dist = this._rchcpu.dist;
					ptr.endPos = this._rchcpu.point;
					ptr.endNormal = this._rchcpu.normal;
				}
			}
			else
			{
				ptr.testState = 0;
				if (this.physicsMeshCollider.Raycast(new Ray(ptr.beginPos * 0.05f, endNormal), out this._rch, dist * 0.05f))
				{
					ptr.endPos = this._rch.point;
					ref PlanetATField.RayTest ptr2 = ref ptr;
					ptr2.endPos.x = ptr2.endPos.x * 20f;
					ref PlanetATField.RayTest ptr3 = ref ptr;
					ptr3.endPos.y = ptr3.endPos.y * 20f;
					ref PlanetATField.RayTest ptr4 = ref ptr;
					ptr4.endPos.z = ptr4.endPos.z * 20f;
					if (ptr.endPos.sqrMagnitude >= num)
					{
						ptr.testState = 2;
						ptr.dist = this._rch.distance * 20f;
						ptr.endNormal = this._rch.normal;
					}
					else
					{
						ptr.testState = 1;
						ptr.dist = this._rch.distance * 20f;
						ptr.endNormal = this._rch.normal;
					}
				}
			}
		}
	}

	public void EndRayTests()
	{
		int astroId = this.factory.planet.astroId;
		for (int i = 1; i < this.rayTestCursor; i++)
		{
			if (this.rayTests[i].skillId > 0 && this.rayTests[i].testState > 0)
			{
				this.factory.skillSystem.PlanetATFieldRaycastHitCallback(astroId, i, ref this.rayTests[i]);
			}
		}
		this.rayTesting = false;
	}

	public int TakeDamage(int damage, long energyRate)
	{
		long num = this.energy / energyRate;
		if (num > (long)damage)
		{
			num = (long)damage;
		}
		this.energy -= (long)damage * energyRate;
		this.MarkFieldResist(damage, energyRate);
		if (this.energy < energyRate)
		{
			this.BreakShield();
		}
		damage -= (int)num;
		return damage;
	}

	public bool TestRelayCondition(Vector3 relayPos)
	{
		if (this.rayTesting)
		{
			return false;
		}
		if (this.isEmpty || this.energy <= 0L)
		{
			return true;
		}
		if (this.isSpherical)
		{
			return false;
		}
		this.BeginRayTests(90);
		Vector3 vector = relayPos * 1.4f;
		Vector3 vector2 = relayPos * 0.5f;
		this.AddRaycastTest(ERayTestSkillType.None, 0, ref vector, ref vector2, 0f);
		this.DoRayTests();
		this.EndRayTests();
		return this.rayTests[1].testState <= 1;
	}

	public long atFieldResistCurrent
	{
		get
		{
			if (this.atFieldResistHistory == null)
			{
				return 0L;
			}
			long num = 0L;
			int num2 = this.atFieldResistHistory.Length;
			for (int i = 0; i < num2; i++)
			{
				num += this.atFieldResistHistory[i];
			}
			return num;
		}
	}

	public void MarkFieldResist(int damage, long rate)
	{
		if (this.atFieldResistHistory == null)
		{
			this.atFieldResistHistory = new long[60];
		}
		long num = (long)damage * rate;
		this.atFieldResistHistory[0] += num;
	}

	private void ScrollFieldResistHistory()
	{
		if (this.energy == 0L)
		{
			return;
		}
		if (this.atFieldResistHistory != null)
		{
			Array.Copy(this.atFieldResistHistory, 0, this.atFieldResistHistory, 1, this.atFieldResistHistory.Length - 1);
			this.atFieldResistHistory[0] = 0L;
		}
	}

	public void ClearFieldResistHistory()
	{
		this.atFieldResistHistory = null;
	}

	public void RenderDisplay()
	{
		if (this.generatorCount > 0 && this.generatorMatrix != null)
		{
			float realRadius = this.planet.realRadius;
			float num = (float)(((float)this.energy > 0.001f) ? 0 : 1);
			this.displayMaterial.SetFloat("_IsBroken", num);
			this.displayMaterial.SetFloat("_PlanetRadius", realRadius);
			this.displayMaterial.SetFloat("_FieldAltitude", 60.8f);
			this.displayMaterial.SetInt("_GeneratorCount", this.generatorCount);
			this.displayMaterial.SetVectorArray("_GeneratorMatrix", this.generatorMatrix);
			float num2 = (realRadius + 60.8f + 0.2f) * 2f;
			Matrix4x4 matrix4x = default(Matrix4x4);
			matrix4x.m00 = num2;
			matrix4x.m11 = num2;
			matrix4x.m22 = num2;
			matrix4x.m33 = 1f;
			Graphics.DrawMesh(this.displayMesh, matrix4x, this.displayMaterial, 1);
		}
	}

	public void Export(BinaryWriter w)
	{
		w.Write(0);
		w.Write(this.energy);
		w.Write(this.energyMax);
		w.Write(this.energyMaxTarget);
		w.Write(this.recoverCD);
		w.Write(this.rigidTime);
	}

	public void Import(BinaryReader r)
	{
		r.ReadInt32();
		this.energy = r.ReadInt64();
		this.energyMax = r.ReadInt64();
		this.energyMaxTarget = r.ReadInt64();
		this.recoverCD = r.ReadInt32();
		this.rigidTime = r.ReadInt32();
	}

	public long energy;

	public long energyMax;

	public long energyMaxTarget;

	public int recoverCD;

	public int rigidTime;

	public int generatorCount;

	public Vector4[] generatorMatrix;

	public int generatorCountPresent;

	public Vector4[] generatorMatrixPresent;

	public const int MAX_GENERATOR_COUNT = 80;

	public Vector3[] physicsMeshVertsOriginal;

	public int[] physicsMeshIndicesOriginal;

	public Vector3[] physicsMeshVerts;

	public Vector3[] physicsMeshNorms;

	public uint[] physicsArgs;

	public ComputeBuffer physicsMeshBuffer;

	public ComputeBuffer physicsArgsBuffer;

	public ComputeShader fieldGenerateShader;

	public Mesh physicsMesh;

	public MeshCollider physicsMeshCollider;

	public bool isEmpty;

	public bool isSpherical;

	public Mesh displayMesh;

	public Material displayMaterial;

	public GameData gameData;

	public SpaceSector spaceSector;

	public PlanetData planet;

	public PlanetFactory factory;

	public DefenseSystem defense;

	public VectorLF3 planetUPos;

	public VectorLF3 planetPrevUPos;

	public Quaternion planetURot;

	public Quaternion planetPrevURot;

	private float physicsChangeSensitivity;

	private const float kPhysicsScale = 0.05f;

	private const float kInvPhysicsScale = 20f;

	private static Transform _colliderGroup;

	public int rayTestCursor;

	public PlanetATField.RayTest[] rayTests;

	private RaycastHit _rch;

	private RCHCPU _rchcpu;

	private Vector3 _zeroVector = Vector3.zero;

	public long atFieldRechargeCurrent;

	public long[] atFieldResistHistory;

	public const float kFieldAltitude = 60.8f;

	public struct RayTest
	{
		public ERayTestSkillType skillType;

		public int skillId;

		public int testState;

		public Vector3 beginPos;

		public Vector3 endPos;

		public float dist;

		public Vector3 endNormal;
	}
}
