using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class PlanetData
{
	public string displayName
	{
		get
		{
			if (!string.IsNullOrEmpty(this.overrideName))
			{
				return this.overrideName;
			}
			return this.name;
		}
	}

	public string nonBreakDisplayName
	{
		get
		{
			return this.displayName.Replace(' ', '\u00a0');
		}
	}

	public float realRadius
	{
		get
		{
			return this.radius * this.scale;
		}
	}

	public VeinGroup[] runtimeVeinGroups
	{
		get
		{
			if (this.factory == null)
			{
				return this.veinGroups;
			}
			return this.factory.veinGroups;
		}
	}

	public VeinData[] runtimeVeinPool
	{
		get
		{
			if (this.factory != null)
			{
				return this.factory.veinPool;
			}
			if (this.data == null)
			{
				return null;
			}
			return this.data.veinPool;
		}
	}

	public int runtimeVeinCursor
	{
		get
		{
			if (this.factory != null)
			{
				return this.factory.veinCursor;
			}
			if (this.data == null)
			{
				return 0;
			}
			return this.data.veinCursor;
		}
	}

	public bool runtimeVeinGroupsScanned
	{
		get
		{
			return (this.factory != null && this.factory.veinGroups != null && this.factory.veinGroups.Length != 0) || (this.factory == null && this.veinGroups != null && this.veinGroups.Length != 0);
		}
	}

	public event Action<PlanetData> onLoaded;

	public event Action<PlanetData> onFactoryLoaded;

	public event Action<PlanetData> onDisplayNameChange;

	public int astroId
	{
		get
		{
			return this.id;
		}
	}

	public static PlanetData GetUnloadedCopy(PlanetData p)
	{
		PlanetData planetData = p.MemberwiseClone() as PlanetData;
		planetData.data = null;
		planetData.modData = null;
		planetData.veinGroupsLock = new Mutex();
		planetData.veinGroups = null;
		planetData.veinBiasVector = Vector3.zero;
		planetData.gameObject = null;
		planetData.bodyObject = null;
		planetData.terrainMaterial = null;
		planetData.oceanMaterial = null;
		planetData.atmosMaterial = null;
		planetData.atmosMaterialLate = null;
		planetData.nephogramMaterial = null;
		planetData.cloudMaterial = null;
		planetData.minimapMaterial = null;
		planetData.reformMaterial0 = null;
		planetData.reformMaterial1 = null;
		planetData.heightmap = null;
		planetData.ambientDesc = null;
		planetData.groundScreenColor = Color.white;
		planetData.ambientSfx = null;
		planetData.ambientSfxVolume = 0f;
		planetData.meshes = null;
		planetData.meshRenderers = null;
		planetData.meshColliders = null;
		planetData.dirtyFlags = null;
		planetData.landPercentDirtyFlag = false;
		planetData.factory = null;
		planetData.physics = null;
		planetData.audio = null;
		planetData.factoryModel = null;
		planetData.factoryAudio = null;
		planetData.aux = null;
		planetData.loaded = false;
		planetData.wanted = false;
		planetData.loading = false;
		planetData.scanning = false;
		planetData.scanned = false;
		planetData.factoryLoaded = false;
		planetData.factoryLoading = false;
		planetData.factingCompletedStage = -1;
		planetData.onLoaded = null;
		planetData.onFactoryLoaded = null;
		planetData.onDisplayNameChange = null;
		return planetData;
	}

	public static void ReleaseCopy(PlanetData copy)
	{
		if (copy != null)
		{
			Assert.Null(copy.factory);
			copy.UnloadData();
			copy.modData = null;
			copy.veinGroups = null;
			copy.gasItems = null;
			copy.gasSpeeds = null;
			copy.gasHeatValues = null;
			if (copy.aux != null)
			{
				copy.aux.Free();
				copy.aux = null;
			}
		}
	}

	public bool SummarizeVeinAmountsByFilter(ref long[] veinAmounts, HashSet<int> hashes, int filterType)
	{
		if (veinAmounts == null)
		{
			veinAmounts = new long[64];
		}
		Array.Clear(veinAmounts, 0, veinAmounts.Length);
		hashes.Clear();
		VeinGroup[] runtimeVeinGroups = this.runtimeVeinGroups;
		if (filterType == 1)
		{
			if (this.factory != null)
			{
				MinerComponent[] minerPool = this.factory.factorySystem.minerPool;
				int minerCursor = this.factory.factorySystem.minerCursor;
				PowerConsumerComponent[] consumerPool = this.factory.powerSystem.consumerPool;
				VeinData[] veinPool = this.factory.veinPool;
				hashes.Clear();
				for (int i = 0; i < minerCursor; i++)
				{
					ref MinerComponent ptr = ref minerPool[i];
					if (ptr.id == i && ptr.type != EMinerType.Water && consumerPool[ptr.pcId].networkId > 0)
					{
						for (int j = 0; j < ptr.veinCount; j++)
						{
							int num = ptr.veins[j];
							if (num > 0 && veinPool[num].id == num && !hashes.Contains(num))
							{
								veinAmounts[(int)veinPool[num].type] += (long)veinPool[num].amount;
								hashes.Add(num);
							}
						}
					}
				}
			}
		}
		else if (filterType == 2)
		{
			if (runtimeVeinGroups != null)
			{
				Mutex mutex = this.veinGroupsLock;
				lock (mutex)
				{
					for (int k = 1; k < runtimeVeinGroups.Length; k++)
					{
						veinAmounts[(int)runtimeVeinGroups[k].type] += runtimeVeinGroups[k].amount;
					}
				}
			}
			if (this.factory != null)
			{
				MinerComponent[] minerPool2 = this.factory.factorySystem.minerPool;
				int minerCursor2 = this.factory.factorySystem.minerCursor;
				PowerConsumerComponent[] consumerPool2 = this.factory.powerSystem.consumerPool;
				VeinData[] veinPool2 = this.factory.veinPool;
				hashes.Clear();
				for (int l = 0; l < minerCursor2; l++)
				{
					ref MinerComponent ptr2 = ref minerPool2[l];
					if (ptr2.id == l && ptr2.type != EMinerType.Water && consumerPool2[ptr2.pcId].networkId > 0)
					{
						for (int m = 0; m < ptr2.veinCount; m++)
						{
							int num2 = ptr2.veins[m];
							if (num2 > 0 && veinPool2[num2].id == num2 && !hashes.Contains(num2))
							{
								veinAmounts[(int)veinPool2[num2].type] -= (long)veinPool2[num2].amount;
								hashes.Add(num2);
							}
						}
					}
				}
			}
		}
		else if (runtimeVeinGroups != null)
		{
			Mutex mutex = this.veinGroupsLock;
			lock (mutex)
			{
				for (int n = 1; n < runtimeVeinGroups.Length; n++)
				{
					veinAmounts[(int)runtimeVeinGroups[n].type] += runtimeVeinGroups[n].amount;
				}
			}
		}
		veinAmounts[0] = 0L;
		return runtimeVeinGroups != null;
	}

	public bool SummarizeVeinCountsByFilter(ref int[] veinCounts, HashSet<int> hashes, int filterType)
	{
		if (veinCounts == null)
		{
			veinCounts = new int[64];
		}
		Array.Clear(veinCounts, 0, veinCounts.Length);
		hashes.Clear();
		VeinGroup[] runtimeVeinGroups = this.runtimeVeinGroups;
		if (filterType == 1)
		{
			if (this.factory != null)
			{
				MinerComponent[] minerPool = this.factory.factorySystem.minerPool;
				int minerCursor = this.factory.factorySystem.minerCursor;
				PowerConsumerComponent[] consumerPool = this.factory.powerSystem.consumerPool;
				VeinData[] veinPool = this.factory.veinPool;
				hashes.Clear();
				for (int i = 0; i < minerCursor; i++)
				{
					ref MinerComponent ptr = ref minerPool[i];
					if (ptr.id == i && ptr.type != EMinerType.Water && consumerPool[ptr.pcId].networkId > 0)
					{
						for (int j = 0; j < ptr.veinCount; j++)
						{
							int num = ptr.veins[j];
							if (num > 0 && veinPool[num].id == num && !hashes.Contains(num))
							{
								veinCounts[(int)veinPool[num].type]++;
								hashes.Add(num);
							}
						}
					}
				}
			}
		}
		else if (filterType == 2)
		{
			if (runtimeVeinGroups != null)
			{
				Mutex mutex = this.veinGroupsLock;
				lock (mutex)
				{
					for (int k = 1; k < runtimeVeinGroups.Length; k++)
					{
						veinCounts[(int)runtimeVeinGroups[k].type] += runtimeVeinGroups[k].count;
					}
				}
			}
			if (this.factory != null)
			{
				MinerComponent[] minerPool2 = this.factory.factorySystem.minerPool;
				int minerCursor2 = this.factory.factorySystem.minerCursor;
				PowerConsumerComponent[] consumerPool2 = this.factory.powerSystem.consumerPool;
				VeinData[] veinPool2 = this.factory.veinPool;
				hashes.Clear();
				for (int l = 0; l < minerCursor2; l++)
				{
					ref MinerComponent ptr2 = ref minerPool2[l];
					if (ptr2.id == l && ptr2.type != EMinerType.Water && consumerPool2[ptr2.pcId].networkId > 0)
					{
						for (int m = 0; m < ptr2.veinCount; m++)
						{
							int num2 = ptr2.veins[m];
							if (num2 > 0 && veinPool2[num2].id == num2 && !hashes.Contains(num2))
							{
								veinCounts[(int)veinPool2[num2].type]--;
								hashes.Add(num2);
							}
						}
					}
				}
			}
		}
		else if (runtimeVeinGroups != null)
		{
			Mutex mutex = this.veinGroupsLock;
			lock (mutex)
			{
				for (int n = 1; n < runtimeVeinGroups.Length; n++)
				{
					veinCounts[(int)runtimeVeinGroups[n].type] += runtimeVeinGroups[n].count;
				}
			}
		}
		veinCounts[0] = 0;
		return runtimeVeinGroups != null;
	}

	public bool ValidateScanningStatus(out bool error)
	{
		error = false;
		if (!this.scanned)
		{
			return false;
		}
		if (this.veinGroups != null && this.veinGroups.Length >= 1 && (double)this.birthPoint.sqrMagnitude > 1E-08)
		{
			return true;
		}
		error = true;
		return false;
	}

	public string typeString
	{
		get
		{
			string text = "未知".Translate();
			ThemeProto themeProto = LDB.themes.Select(this.theme);
			if (themeProto != null)
			{
				text = themeProto.displayName;
			}
			return text;
		}
	}

	public string briefString
	{
		get
		{
			string text = "";
			ThemeProto themeProto = LDB.themes.Select(this.theme);
			if (themeProto != null)
			{
				text = themeProto.BriefIntroduction;
			}
			return text;
		}
	}

	public string singularityString
	{
		get
		{
			string text = "";
			if (this.orbitAround > 0)
			{
				text += "卫星".Translate();
			}
			if ((this.singularity & EPlanetSingularity.TidalLocked) != EPlanetSingularity.None)
			{
				text += "潮汐锁定永昼永夜".Translate();
			}
			if ((this.singularity & EPlanetSingularity.TidalLocked2) != EPlanetSingularity.None)
			{
				text += "潮汐锁定1:2".Translate();
			}
			if ((this.singularity & EPlanetSingularity.TidalLocked4) != EPlanetSingularity.None)
			{
				text += "潮汐锁定1:4".Translate();
			}
			if ((this.singularity & EPlanetSingularity.LaySide) != EPlanetSingularity.None)
			{
				text += "横躺自转".Translate();
			}
			if ((this.singularity & EPlanetSingularity.ClockwiseRotate) != EPlanetSingularity.None)
			{
				text += "反向自转".Translate();
			}
			if ((this.singularity & EPlanetSingularity.MultipleSatellites) != EPlanetSingularity.None)
			{
				text += "多卫星".Translate();
			}
			return text;
		}
	}

	public float atmosphereHeight
	{
		get
		{
			if (!(this.atmosMaterial == null))
			{
				return this.atmosMaterial.GetVector("_PlanetRadius").z - this.realRadius;
			}
			return 0f;
		}
	}

	public void Load()
	{
		PlanetModelingManager.RequestLoadPlanet(this);
	}

	public void LoadFactory()
	{
		this.bodyObject.SetActive(true);
		PlanetModelingManager.RequestLoadPlanetFactory(this);
	}

	public void Unload()
	{
		if (!this.loading)
		{
			this.loaded = false;
			this.factoryLoaded = false;
			this.wanted = false;
			this.loading = false;
			this.factoryLoading = false;
			this.UnloadFactory();
			this.UnloadData();
			this.UnloadMeshes();
		}
	}

	public void RunScanThread()
	{
		PlanetModelingManager.RequestScanPlanet(this);
	}

	public void UnloadFactory()
	{
		this.factoryLoading = false;
		this.factoryLoaded = false;
		if (this.physics != null)
		{
			this.physics.Free();
			this.physics = null;
		}
		if (this.audio != null)
		{
			this.audio.Free();
			this.audio = null;
		}
		if (this.factoryModel != null)
		{
			this.factoryModel.Free();
			Object.Destroy(this.factoryModel.gameObject);
			this.factoryModel = null;
		}
		if (this.factoryAudio != null)
		{
			this.factoryAudio.Free();
			Object.Destroy(this.factoryAudio.gameObject);
			this.factoryAudio = null;
		}
		if (this.factory != null)
		{
			this.factory.UnloadDisplay();
			this.factory.FlushPools();
		}
	}

	public void Free()
	{
		this.loaded = false;
		this.factoryLoaded = false;
		this.wanted = false;
		this.loading = false;
		this.factoryLoading = false;
		this.UnloadFactory();
		this.UnloadData();
		this.UnloadMeshes();
		this.modData = null;
		this.veinGroups = null;
		this.gasItems = null;
		this.gasSpeeds = null;
		this.gasHeatValues = null;
		if (this.aux != null)
		{
			this.aux.Free();
			this.aux = null;
		}
	}

	public void NotifyLoaded()
	{
		this.loaded = true;
		this.loading = false;
		this.wanted = true;
		if (this.onLoaded != null)
		{
			this.onLoaded(this);
		}
	}

	public void NotifyFactoryLoaded()
	{
		this.factoryLoaded = true;
		this.factoryLoading = false;
		this.factingCompletedStage = -1;
		this.wanted = true;
		if (this.onFactoryLoaded != null)
		{
			this.onFactoryLoaded(this);
		}
	}

	public void NotifyFactingStageComplete(int stage)
	{
		this.factingCompletedStage = stage;
	}

	public void NotifyScanEnded()
	{
		this.scanned = true;
		this.scanning = false;
	}

	public void NotifyOnDisplayNameChange()
	{
		if (this.onDisplayNameChange != null)
		{
			this.onDisplayNameChange(this);
		}
	}

	public void RegenerateName(bool notifychange)
	{
		string text;
		if (this.star.planetCount <= 20)
		{
			text = NameGen.roman[this.index + 1];
		}
		else
		{
			text = (this.index + 1).ToString();
		}
		this.name = this.star.displayName + " " + text + "号星".Translate();
		if (notifychange && string.IsNullOrEmpty(this.overrideName))
		{
			this.NotifyOnDisplayNameChange();
		}
	}

	public void UnloadData()
	{
		if (this.data != null)
		{
			this.data.Free();
			this.data = null;
		}
	}

	private void UnloadMeshes()
	{
		for (int i = 0; i < this.meshes.Length; i++)
		{
			if (this.meshes[i] != null)
			{
				Object.Destroy(this.meshes[i]);
				this.meshes[i] = null;
			}
		}
		if (this.gameObject != null)
		{
			Object.Destroy(this.gameObject);
			this.gameObject = null;
		}
		if (this.terrainMaterial != null)
		{
			Object.Destroy(this.terrainMaterial);
			this.terrainMaterial = null;
		}
		if (this.oceanMaterial != null)
		{
			Object.Destroy(this.oceanMaterial);
			this.oceanMaterial = null;
		}
		if (this.atmosMaterial != null)
		{
			Object.Destroy(this.atmosMaterial);
			this.atmosMaterial = null;
		}
		if (this.atmosMaterialLate != null)
		{
			Object.Destroy(this.atmosMaterialLate);
			this.atmosMaterialLate = null;
		}
		if (this.nephogramMaterial != null)
		{
			Object.Destroy(this.nephogramMaterial);
			this.nephogramMaterial = null;
		}
		if (this.cloudMaterial != null)
		{
			Object.Destroy(this.cloudMaterial);
			this.cloudMaterial = null;
		}
		if (this.minimapMaterial != null)
		{
			Object.Destroy(this.minimapMaterial);
			this.minimapMaterial = null;
		}
		if (this.reformMaterial0 != null)
		{
			Object.Destroy(this.reformMaterial0);
			this.reformMaterial0 = null;
		}
		if (this.reformMaterial1 != null)
		{
			Object.Destroy(this.reformMaterial1);
			this.reformMaterial1 = null;
		}
		if (this.heightmap != null)
		{
			this.heightmap.Release();
			Object.Destroy(this.heightmap);
			this.heightmap = null;
		}
	}

	public void SummarizeVeinGroups()
	{
		if (this.data != null)
		{
			VeinData[] veinPool = this.data.veinPool;
			int veinCursor = this.data.veinCursor;
			int num = 0;
			for (int i = 1; i < veinCursor; i++)
			{
				int groupIndex = (int)veinPool[i].groupIndex;
				if (groupIndex > num)
				{
					num = groupIndex;
				}
			}
			Mutex mutex = this.veinGroupsLock;
			lock (mutex)
			{
				if (this.veinGroups == null || this.veinGroups.Length != num + 1)
				{
					this.veinGroups = new VeinGroup[num + 1];
				}
				Array.Clear(this.veinGroups, 0, this.veinGroups.Length);
				this.veinGroups[0].SetNull();
				for (int j = 1; j < veinCursor; j++)
				{
					if (veinPool[j].id == j)
					{
						int groupIndex2 = (int)veinPool[j].groupIndex;
						this.veinGroups[groupIndex2].type = veinPool[j].type;
						VeinGroup[] array = this.veinGroups;
						int num2 = groupIndex2;
						array[num2].pos = array[num2].pos + veinPool[j].pos;
						VeinGroup[] array2 = this.veinGroups;
						int num3 = groupIndex2;
						array2[num3].count = array2[num3].count + 1;
						VeinGroup[] array3 = this.veinGroups;
						int num4 = groupIndex2;
						array3[num4].amount = array3[num4].amount + (long)veinPool[j].amount;
					}
				}
				this.veinGroups[0].type = EVeinType.None;
				for (int k = 0; k < this.veinGroups.Length; k++)
				{
					this.veinGroups[k].pos.Normalize();
				}
			}
		}
	}

	public void GenVeinBiasVector()
	{
		if (this.veinBiasVector.sqrMagnitude == 0f)
		{
			DotNet35Random dotNet35Random = new DotNet35Random(this.seed);
			dotNet35Random.Next();
			dotNet35Random.Next();
			dotNet35Random.Next();
			dotNet35Random.Next();
			dotNet35Random.Next();
			if (this.galaxy != null && this.galaxy.birthPlanetId == this.id)
			{
				if (!this.loaded)
				{
					PlanetData unloadedCopy = PlanetData.GetUnloadedCopy(this);
					unloadedCopy.RegenerateRawDataImmediately();
					this.birthPoint = unloadedCopy.birthPoint;
					PlanetData.ReleaseCopy(unloadedCopy);
				}
				this.veinBiasVector = this.birthPoint;
				this.veinBiasVector.Normalize();
				this.veinBiasVector *= 0.75f;
				return;
			}
			DotNet35Random dotNet35Random2 = new DotNet35Random(dotNet35Random.Next());
			Vector3 vector;
			vector.x = (float)dotNet35Random2.NextDouble() * 2f - 1f;
			vector.y = (float)dotNet35Random2.NextDouble() - 0.5f;
			vector.z = (float)dotNet35Random2.NextDouble() * 2f - 1f;
			vector.Normalize();
			vector *= (float)(dotNet35Random2.NextDouble() * 0.4 + 0.2);
			this.veinBiasVector = vector;
		}
	}

	public void GenBirthPoints()
	{
		if (this.type == EPlanetType.Gas)
		{
			this.birthPoint = new Vector3(0f, 0f, -this.realRadius - 25f);
			this.birthResourcePoint0 = Vector3.up;
			this.birthResourcePoint1 = Vector3.down;
			return;
		}
		DotNet35Random dotNet35Random = new DotNet35Random(this.seed);
		dotNet35Random.Next();
		dotNet35Random.Next();
		dotNet35Random.Next();
		dotNet35Random.Next();
		int num = dotNet35Random.Next();
		this.GenBirthPoints(this.data, num);
	}

	public void GenBirthPoints(PlanetRawData rawData, int _birthSeed)
	{
		DotNet35Random dotNet35Random = new DotNet35Random(_birthSeed);
		Pose pose = this.PredictPose(85.0);
		Vector3 vector = Maths.QInvRotateLF(pose.rotation, this.star.uPosition - pose.position * 40000.0);
		vector.Normalize();
		Vector3 vector2 = Vector3.Cross(vector, Vector3.up).normalized;
		Vector3 vector3 = Vector3.Cross(vector2, vector).normalized;
		int i = 0;
		int num = 256;
		while (i < num)
		{
			float num2 = (float)(dotNet35Random.NextDouble() * 2.0 - 1.0) * 0.5f;
			float num3 = (float)(dotNet35Random.NextDouble() * 2.0 - 1.0) * 0.5f;
			Vector3 vector4 = vector + num2 * vector2 + num3 * vector3;
			vector4.Normalize();
			this.birthPoint = vector4 * (this.realRadius + 0.2f + 1.45f);
			vector2 = Vector3.Cross(vector4, Vector3.up).normalized;
			vector3 = Vector3.Cross(vector2, vector4).normalized;
			bool flag = false;
			for (int j = 0; j < 10; j++)
			{
				float num4 = (float)(dotNet35Random.NextDouble() * 2.0 - 1.0);
				float num5 = (float)(dotNet35Random.NextDouble() * 2.0 - 1.0);
				Vector2 vector5 = new Vector2(num4, num5).normalized * 0.1f;
				Vector2 vector6 = -vector5;
				float num6 = (float)(dotNet35Random.NextDouble() * 2.0 - 1.0) * 0.06f;
				float num7 = (float)(dotNet35Random.NextDouble() * 2.0 - 1.0) * 0.06f;
				vector6.x += num6;
				vector6.y += num7;
				Vector3 normalized = (vector4 + vector5.x * vector2 + vector5.y * vector3).normalized;
				Vector3 normalized2 = (vector4 + vector6.x * vector2 + vector6.y * vector3).normalized;
				this.birthResourcePoint0 = normalized.normalized;
				this.birthResourcePoint1 = normalized2.normalized;
				float num8 = this.realRadius + 0.2f;
				if (rawData.QueryHeight(vector4) > num8 && rawData.QueryHeight(normalized) > num8 && rawData.QueryHeight(normalized2) > num8)
				{
					Vector3 vector7 = normalized + vector2 * 0.03f;
					Vector3 vector8 = normalized - vector2 * 0.03f;
					Vector3 vector9 = normalized + vector3 * 0.03f;
					Vector3 vector10 = normalized - vector3 * 0.03f;
					Vector3 vector11 = normalized2 + vector2 * 0.03f;
					Vector3 vector12 = normalized2 - vector2 * 0.03f;
					Vector3 vector13 = normalized2 + vector3 * 0.03f;
					Vector3 vector14 = normalized2 - vector3 * 0.03f;
					if (rawData.QueryHeight(vector7) > num8 && rawData.QueryHeight(vector8) > num8 && rawData.QueryHeight(vector9) > num8 && rawData.QueryHeight(vector10) > num8 && rawData.QueryHeight(vector11) > num8 && rawData.QueryHeight(vector12) > num8 && rawData.QueryHeight(vector13) > num8 && rawData.QueryHeight(vector14) > num8)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				break;
			}
			i++;
		}
		if (i >= num)
		{
			this.birthPoint = new Vector3(0f, this.realRadius + 5f, 0f);
		}
	}

	public void UpdateRuntimePose(double time)
	{
		double num = time / this.orbitalPeriod + (double)this.orbitPhase / 360.0;
		int num2 = (int)(num + 0.1);
		num -= (double)num2;
		this.runtimeOrbitPhase = (float)num * 360f;
		num *= 6.283185307179586;
		double num3 = time / this.rotationPeriod + (double)this.rotationPhase / 360.0;
		int num4 = (int)(num3 + 0.1);
		num3 = (num3 - (double)num4) * 360.0;
		this.runtimeRotationPhase = (float)num3;
		VectorLF3 vectorLF = Maths.QRotateLF(this.runtimeOrbitRotation, new VectorLF3(Math.Cos(num) * (double)this.orbitRadius, 0.0, Math.Sin(num) * (double)this.orbitRadius));
		if (this.orbitAroundPlanet != null)
		{
			vectorLF.x += this.orbitAroundPlanet.runtimePosition.x;
			vectorLF.y += this.orbitAroundPlanet.runtimePosition.y;
			vectorLF.z += this.orbitAroundPlanet.runtimePosition.z;
		}
		this.runtimePosition = vectorLF;
		this.runtimeRotation = this.runtimeSystemRotation * Quaternion.AngleAxis((float)num3, Vector3.down);
		this.uPosition.x = this.star.uPosition.x + vectorLF.x * 40000.0;
		this.uPosition.y = this.star.uPosition.y + vectorLF.y * 40000.0;
		this.uPosition.z = this.star.uPosition.z + vectorLF.z * 40000.0;
		this.runtimeLocalSunDirection = Maths.QInvRotate(this.runtimeRotation, -vectorLF);
		double num5 = time + 0.016666666666666666;
		double num6 = num5 / this.orbitalPeriod + (double)this.orbitPhase / 360.0;
		int num7 = (int)(num6 + 0.1);
		num6 -= (double)num7;
		num6 *= 6.283185307179586;
		double num8 = num5 / this.rotationPeriod + (double)this.rotationPhase / 360.0;
		int num9 = (int)(num8 + 0.1);
		num8 = (num8 - (double)num9) * 360.0;
		VectorLF3 vectorLF2 = Maths.QRotateLF(this.runtimeOrbitRotation, new VectorLF3(Math.Cos(num6) * (double)this.orbitRadius, 0.0, Math.Sin(num6) * (double)this.orbitRadius));
		if (this.orbitAroundPlanet != null)
		{
			vectorLF2.x += this.orbitAroundPlanet.runtimePositionNext.x;
			vectorLF2.y += this.orbitAroundPlanet.runtimePositionNext.y;
			vectorLF2.z += this.orbitAroundPlanet.runtimePositionNext.z;
		}
		this.runtimePositionNext = vectorLF2;
		this.runtimeRotationNext = this.runtimeSystemRotation * Quaternion.AngleAxis((float)num8, Vector3.down);
		this.uPositionNext.x = this.star.uPosition.x + vectorLF2.x * 40000.0;
		this.uPositionNext.y = this.star.uPosition.y + vectorLF2.y * 40000.0;
		this.uPositionNext.z = this.star.uPosition.z + vectorLF2.z * 40000.0;
		this.galaxy.astrosData[this.id].uPos = this.uPosition;
		this.galaxy.astrosData[this.id].uRot = this.runtimeRotation;
		this.galaxy.astrosData[this.id].uPosNext = this.uPositionNext;
		this.galaxy.astrosData[this.id].uRotNext = this.runtimeRotationNext;
		this.galaxy.astrosFactory[this.id] = this.factory;
	}

	public Pose PredictPose(double time)
	{
		double num = time / this.orbitalPeriod + (double)this.orbitPhase / 360.0;
		int num2 = (int)(num + 0.1);
		num -= (double)num2;
		num *= 6.283185307179586;
		double num3 = time / this.rotationPeriod + (double)this.rotationPhase / 360.0;
		int num4 = (int)(num3 + 0.1);
		num3 = (num3 - (double)num4) * 360.0;
		Vector3 vector = new Vector3((float)Math.Cos(num) * this.orbitRadius, 0f, (float)Math.Sin(num) * this.orbitRadius);
		vector = Maths.QRotate(this.runtimeOrbitRotation, vector);
		if (this.orbitAroundPlanet != null)
		{
			Pose pose = this.orbitAroundPlanet.PredictPose(time);
			vector.x += pose.position.x;
			vector.y += pose.position.y;
			vector.z += pose.position.z;
		}
		return new Pose(vector, this.runtimeSystemRotation * Quaternion.AngleAxis((float)num3, Vector3.down));
	}

	public void PredictPose(double time, out VectorLF3 pos, out Quaternion rot)
	{
		double num = time / this.orbitalPeriod + (double)this.orbitPhase / 360.0;
		int num2 = (int)(num + 0.1);
		num -= (double)num2;
		num *= 6.283185307179586;
		double num3 = time / this.rotationPeriod + (double)this.rotationPhase / 360.0;
		int num4 = (int)(num3 + 0.1);
		num3 = (num3 - (double)num4) * 360.0;
		pos = new VectorLF3(Math.Cos(num) * (double)this.orbitRadius, 0.0, Math.Sin(num) * (double)this.orbitRadius);
		pos = Maths.QRotateLF(this.runtimeOrbitRotation, pos);
		if (this.orbitAroundPlanet != null)
		{
			VectorLF3 vectorLF;
			Quaternion quaternion;
			this.orbitAroundPlanet.PredictPose(time, out vectorLF, out quaternion);
			pos.x += vectorLF.x;
			pos.y += vectorLF.y;
			pos.z += vectorLF.z;
		}
		rot = this.runtimeSystemRotation * Quaternion.AngleAxis((float)num3, Vector3.down);
	}

	public void PredictUPose(double time, out VectorLF3 uPos, out Quaternion uRot)
	{
		VectorLF3 vectorLF;
		Quaternion quaternion;
		this.PredictPose(time, out vectorLF, out quaternion);
		uPos.x = vectorLF.x * 40000.0 + this.star.uPosition.x;
		uPos.y = vectorLF.y * 40000.0 + this.star.uPosition.y;
		uPos.z = vectorLF.z * 40000.0 + this.star.uPosition.z;
		uRot = quaternion;
	}

	public VectorLF3 GetUniversalVelocityAtLocalPoint(double time, Vector3 lpoint)
	{
		double num = time + 0.016666666666666666;
		VectorLF3 vectorLF;
		Quaternion quaternion;
		this.PredictUPose(time, out vectorLF, out quaternion);
		VectorLF3 vectorLF2;
		Quaternion quaternion2;
		this.PredictUPose(num, out vectorLF2, out quaternion2);
		VectorLF3 vectorLF3 = vectorLF + quaternion * lpoint;
		return (vectorLF2 + quaternion2 * lpoint - vectorLF3) / 0.016666666666666666;
	}

	private void PredictLocalGeography(Vector3 local, double time, out float sunMaxAngle, out float sunMinAngle, out float sunAngle)
	{
		Pose pose = this.PredictPose(time);
		float num = 90f - Vector3.Angle(pose.rotation * Vector3.up, -pose.position);
		float num2 = 90f - Vector3.Angle(Vector3.up, local);
		sunMaxAngle = 90f - Mathf.Abs(num - num2);
		sunMinAngle = 90f - Mathf.Abs(num - (180f - num2));
		if (sunMinAngle < -180f)
		{
			sunMinAngle += 360f;
		}
		if (sunMinAngle > 90f)
		{
			sunMinAngle = 180f - sunMinAngle;
		}
		if (sunMinAngle < -90f)
		{
			sunMinAngle = -180f - sunMinAngle;
		}
		sunAngle = 90f - Vector3.Angle(pose.rotation * local, -pose.position);
	}

	public void GetLocalGeography(Vector3 local, double time, out int summerWinter, out bool tropical, out bool polar, out float sunMaxAngle, out float sunMinAngle, out int dayNight, out float remainTime)
	{
		float num = 90f - Vector3.Angle(this.runtimeRotation * Vector3.up, -this.runtimePosition);
		float num2 = 90f - Vector3.Angle(Vector3.up, local);
		sunMaxAngle = 90f - Mathf.Abs(num - num2);
		sunMinAngle = 90f - Mathf.Abs(num - (180f - num2));
		if (sunMinAngle < -180f)
		{
			sunMinAngle += 360f;
		}
		if (sunMinAngle > 90f)
		{
			sunMinAngle = 180f - sunMinAngle;
		}
		if (sunMinAngle < -90f)
		{
			sunMinAngle = -180f - sunMinAngle;
		}
		float num3 = 90f - Vector3.Angle(this.runtimeRotation * local, -this.runtimePosition);
		dayNight = ((num3 >= 0f) ? 1 : (-1));
		remainTime = 10000000f;
		float num4 = Vector3.Angle(this.runtimeRotation * Vector3.up, Vector3.up);
		summerWinter = ((num * num2 >= 0f) ? 1 : (-1));
		tropical = (Mathf.Abs(num2) < num4 && sunMaxAngle > 70f) || sunMaxAngle > 85f;
		polar = sunMaxAngle < 0f || sunMinAngle > 0f;
		bool flag = false;
		int num5 = 0;
		double num6 = ((this.orbitAround == 0) ? this.orbitalPeriod : this.orbitAroundPlanet.orbitalPeriod);
		double num7 = this.rotationPeriod;
		bool flag2 = Math.Abs(this.rotationPeriod - num6) < 1.0;
		if (!flag2)
		{
			num7 = 1.0 / (1.0 / this.rotationPeriod - 1.0 / num6);
		}
		num7 = Math.Abs(num7);
		if (dayNight >= 0)
		{
			float num8 = sunMaxAngle;
			float num9 = sunMinAngle;
			float num10 = num3;
			double num11 = time;
			double num12 = time + num7 * 0.8;
			double num13 = time + num7 * 0.4;
			double num15;
			do
			{
				if (num9 > 0f)
				{
					double num14 = ((this.orbitAroundPlanet != null) ? this.orbitAroundPlanet.orbitalPeriod : this.orbitalPeriod);
					num11 = time;
					num12 = time + num14 * 0.8;
					for (;;)
					{
						num13 = (num11 + num12) * 0.5;
						this.PredictLocalGeography(local, num13, out num8, out num9, out num10);
						if (num9 > 0f)
						{
							num11 = num13;
						}
						else
						{
							num12 = num13;
						}
						if (num12 - num11 < 1.0)
						{
							break;
						}
						if (num5++ >= 100)
						{
							goto IL_02A5;
						}
					}
					num11 = num13;
					num12 = num13 + num7 * 0.8;
				}
				for (;;)
				{
					IL_02A5:
					num13 = (num11 + num12) * 0.5;
					this.PredictLocalGeography(local, num13, out num8, out num9, out num10);
					if (num10 > 0f)
					{
						num11 = num13;
					}
					else
					{
						num12 = num13;
					}
					if (num12 - num11 < 0.10000000149011612)
					{
						break;
					}
					if (num5++ >= 100)
					{
						goto IL_049A;
					}
				}
				num15 = num11 - time;
				if (num15 <= num7 * 0.8 - 0.10999999940395355 || flag)
				{
					break;
				}
				flag = true;
			}
			while (num5++ < 100);
			remainTime = (float)num15;
		}
		else
		{
			float num16 = sunMaxAngle;
			float num17 = sunMinAngle;
			float num18 = num3;
			double num19 = time;
			double num20 = time + num7 * 0.8;
			double num21 = time + num7 * 0.4;
			double num23;
			do
			{
				if (num16 < 0f)
				{
					double num22 = ((this.orbitAroundPlanet != null) ? this.orbitAroundPlanet.orbitalPeriod : this.orbitalPeriod);
					num19 = time;
					num20 = time + num22 * 0.8;
					for (;;)
					{
						num21 = (num19 + num20) * 0.5;
						this.PredictLocalGeography(local, num21, out num16, out num17, out num18);
						if (num16 < 0f)
						{
							num19 = num21;
						}
						else
						{
							num20 = num21;
						}
						if (num20 - num19 < 1.0)
						{
							break;
						}
						if (num5++ >= 100)
						{
							goto IL_040C;
						}
					}
					num19 = num21;
					num20 = num21 + num7 * 0.8;
				}
				for (;;)
				{
					IL_040C:
					num21 = (num19 + num20) * 0.5;
					this.PredictLocalGeography(local, num21, out num16, out num17, out num18);
					if (num18 < 0f)
					{
						num19 = num21;
					}
					else
					{
						num20 = num21;
					}
					if (num20 - num19 < 0.10000000149011612)
					{
						break;
					}
					if (num5++ >= 100)
					{
						goto IL_049A;
					}
				}
				num23 = num19 - time;
				if (num23 <= num7 * 0.8 - 0.10999999940395355 || flag)
				{
					break;
				}
				flag = true;
			}
			while (num5++ < 100);
			remainTime = (float)num23;
		}
		IL_049A:
		if (flag2)
		{
			remainTime = 10000000f;
		}
	}

	public void AddHeightMapModLevel(int index, int level)
	{
		if (this.data.AddModLevel(index, level))
		{
			int num = this.precision / this.segment;
			int num2 = index % this.data.stride;
			int num3 = index / this.data.stride;
			int num4 = ((num2 < this.data.substride) ? 0 : 1) + ((num3 < this.data.substride) ? 0 : 2);
			int num5 = num2 % this.data.substride;
			int num6 = num3 % this.data.substride;
			int num7 = (num5 - 1) / num;
			int num8 = (num6 - 1) / num;
			int num9 = num5 / num;
			int num10 = num6 / num;
			if (num9 >= this.segment)
			{
				num9 = this.segment - 1;
			}
			if (num10 >= this.segment)
			{
				num10 = this.segment - 1;
			}
			int num11 = num4 * this.segment * this.segment;
			int num12 = num7 + num8 * this.segment + num11;
			int num13 = num9 + num8 * this.segment + num11;
			int num14 = num7 + num10 * this.segment + num11;
			int num15 = num9 + num10 * this.segment + num11;
			this.dirtyFlags[num12] = true;
			this.dirtyFlags[num13] = true;
			this.dirtyFlags[num14] = true;
			this.dirtyFlags[num15] = true;
		}
	}

	public bool UpdateDirtyMeshes()
	{
		bool flag = false;
		for (int i = 0; i < this.dirtyFlags.Length; i++)
		{
			if (this.UpdateDirtyMesh(i))
			{
				flag = true;
			}
		}
		return flag;
	}

	public bool UpdateDirtyMesh(int dirtyIdx)
	{
		if (this.dirtyFlags[dirtyIdx])
		{
			this.dirtyFlags[dirtyIdx] = false;
			int num = this.precision / this.segment;
			int num2 = this.segment * this.segment;
			int num3 = dirtyIdx / num2;
			int num4 = num3 % 2;
			int num5 = num3 / 2;
			int num6 = dirtyIdx % num2;
			int num7 = num6 % this.segment * num + num4 * this.data.substride;
			int num8 = num6 / this.segment * num + num5 * this.data.substride;
			int stride = this.data.stride;
			float num9 = this.radius * this.scale + 0.2f;
			Mesh mesh = this.meshes[dirtyIdx];
			Vector3[] vertices = mesh.vertices;
			Vector3[] normals = mesh.normals;
			int num10 = 0;
			for (int i = num8; i <= num8 + num; i++)
			{
				for (int j = num7; j <= num7 + num; j++)
				{
					int num11 = j + i * stride;
					float num12 = (float)this.data.heightData[num11] * 0.01f * this.scale;
					float num13 = (float)this.data.GetModLevel(num11) * 0.3333333f;
					float num14 = num9;
					if (num13 > 0f)
					{
						num14 = (float)this.data.GetModPlane(num11) * 0.01f * this.scale;
					}
					float num15 = num12 * (1f - num13) + num14 * num13;
					vertices[num10].x = this.data.vertices[num11].x * num15;
					vertices[num10].y = this.data.vertices[num11].y * num15;
					vertices[num10].z = this.data.vertices[num11].z * num15;
					normals[num10].x = this.data.normals[num11].x * (1f - num13) + this.data.vertices[num11].x * num13;
					normals[num10].y = this.data.normals[num11].y * (1f - num13) + this.data.vertices[num11].y * num13;
					normals[num10].z = this.data.normals[num11].z * (1f - num13) + this.data.vertices[num11].z * num13;
					normals[num10].Normalize();
					num10++;
				}
			}
			mesh.vertices = vertices;
			mesh.normals = normals;
			this.meshColliders[dirtyIdx].sharedMesh = null;
			this.meshColliders[dirtyIdx].sharedMesh = mesh;
			return true;
		}
		return false;
	}

	public void RegenerateRawDataTerrainOnlyImmediately()
	{
		PlanetAlgorithm planetAlgorithm = PlanetModelingManager.Algorithm(this);
		this.data = new PlanetRawData(this.precision);
		this.modData = this.data.InitModData(this.modData);
		this.data.CalcVerts();
		this.aux = new PlanetAuxData(this);
		planetAlgorithm.GenerateTerrain(this.mod_x, this.mod_y);
		planetAlgorithm.CalcWaterPercent();
		this.GenBirthPoints();
	}

	public void RegenerateRawDataImmediately()
	{
		PlanetAlgorithm planetAlgorithm = PlanetModelingManager.Algorithm(this);
		this.data = new PlanetRawData(this.precision);
		this.modData = this.data.InitModData(this.modData);
		this.data.CalcVerts();
		this.aux = new PlanetAuxData(this);
		planetAlgorithm.GenerateTerrain(this.mod_x, this.mod_y);
		planetAlgorithm.CalcWaterPercent();
		this.data.vegeCursor = 1;
		if (this.type != EPlanetType.Gas)
		{
			planetAlgorithm.GenerateVegetables();
		}
		this.data.veinCursor = 1;
		if (this.type != EPlanetType.Gas)
		{
			planetAlgorithm.GenerateVeins();
		}
		this.SummarizeVeinGroups();
		this.GenBirthPoints();
	}

	public void RegenerateVegetationImmediately()
	{
		this.data.vegeCursor = 1;
		PlanetModelingManager.Algorithm(this).GenerateVegetables();
	}

	public void ExportRuntime(BinaryWriter w)
	{
		w.Write(this.modData.Length);
		w.Write(this.modData);
		w.Write(0);
		w.Write(0);
	}

	public void ImportRuntime(BinaryReader r)
	{
		int num = r.ReadInt32();
		this.modData = r.ReadBytes(num);
		int num2 = r.ReadInt32();
		for (int i = 0; i < num2; i++)
		{
			r.ReadInt64();
		}
		int num3 = r.ReadInt32();
		for (int j = 0; j < num3; j++)
		{
			r.ReadInt32();
			r.ReadSingle();
			r.ReadSingle();
			r.ReadSingle();
			r.ReadInt32();
			r.ReadInt64();
		}
	}

	public void ExportScannedData(BinaryWriter w)
	{
		w.Write(0);
		w.Write(this.landPercent);
		w.Write(this.veinBiasVector.x);
		w.Write(this.veinBiasVector.y);
		w.Write(this.veinBiasVector.z);
		w.Write(this.birthPoint.x);
		w.Write(this.birthPoint.y);
		w.Write(this.birthPoint.z);
		w.Write(this.birthResourcePoint0.x);
		w.Write(this.birthResourcePoint0.y);
		w.Write(this.birthResourcePoint0.z);
		w.Write(this.birthResourcePoint1.x);
		w.Write(this.birthResourcePoint1.y);
		w.Write(this.birthResourcePoint1.z);
		Mutex mutex = this.veinGroupsLock;
		lock (mutex)
		{
			Assert.NotNull(this.veinGroups);
			if (this.veinGroups != null)
			{
				int num = this.veinGroups.Length;
				Assert.Positive(num);
				w.Write(num);
				for (int i = 1; i < num; i++)
				{
					this.veinGroups[i].Export(w);
				}
			}
		}
	}

	public void ImportScannedData(BinaryReader r)
	{
		r.ReadInt32();
		Assert.False(this.scanning);
		this.scanned = true;
		this.scanning = false;
		this.landPercent = r.ReadSingle();
		this.veinBiasVector.x = r.ReadSingle();
		this.veinBiasVector.y = r.ReadSingle();
		this.veinBiasVector.z = r.ReadSingle();
		this.birthPoint.x = r.ReadSingle();
		this.birthPoint.y = r.ReadSingle();
		this.birthPoint.z = r.ReadSingle();
		this.birthResourcePoint0.x = r.ReadSingle();
		this.birthResourcePoint0.y = r.ReadSingle();
		this.birthResourcePoint0.z = r.ReadSingle();
		this.birthResourcePoint1.x = r.ReadSingle();
		this.birthResourcePoint1.y = r.ReadSingle();
		this.birthResourcePoint1.z = r.ReadSingle();
		Mutex mutex = this.veinGroupsLock;
		lock (mutex)
		{
			int num = r.ReadInt32();
			Assert.Positive(num);
			if (num > 0)
			{
				this.veinGroups = new VeinGroup[num];
				this.veinGroups[0].SetNull();
				for (int i = 1; i < num; i++)
				{
					this.veinGroups[i].Import(r);
				}
			}
		}
	}

	public void CopyScannedDataFrom(PlanetData copy)
	{
		this.landPercent = copy.landPercent;
		this.veinBiasVector = copy.veinBiasVector;
		this.birthPoint = copy.birthPoint;
		this.birthResourcePoint0 = copy.birthResourcePoint0;
		this.birthResourcePoint1 = copy.birthResourcePoint1;
		this.veinGroups = new VeinGroup[copy.veinGroups.Length];
		this.veinGroups[0].SetNull();
		for (int i = 1; i < copy.veinGroups.Length; i++)
		{
			this.veinGroups[i] = copy.veinGroups[i];
		}
	}

	public override string ToString()
	{
		return "Planet " + this.displayName;
	}

	public GalaxyData galaxy;

	public StarData star;

	public int seed;

	public int infoSeed;

	public int id;

	public int index;

	public int orbitAround;

	public int number;

	public int orbitIndex;

	public string name = "";

	public string overrideName = "";

	public float orbitRadius = 1f;

	public float orbitInclination;

	public float orbitLongitude;

	public double orbitalPeriod = 3600.0;

	public float orbitPhase;

	public float obliquity;

	public double rotationPeriod = 480.0;

	public float rotationPhase;

	public float radius = 200f;

	public float scale = 1f;

	public float sunDistance;

	public float habitableBias;

	public float temperatureBias;

	public float ionHeight;

	public float windStrength;

	public float luminosity;

	public float landPercent;

	public double mod_x;

	public double mod_y;

	public float waterHeight;

	public int waterItemId;

	public bool levelized;

	public int iceFlag;

	public EPlanetType type;

	public EPlanetSingularity singularity;

	public int theme;

	public int algoId;

	public int style;

	public PlanetData orbitAroundPlanet;

	public VectorLF3 runtimePosition;

	public VectorLF3 runtimePositionNext;

	public Quaternion runtimeRotation;

	public Quaternion runtimeRotationNext;

	public Quaternion runtimeSystemRotation;

	public Quaternion runtimeOrbitRotation;

	public float runtimeOrbitPhase;

	public float runtimeRotationPhase;

	public VectorLF3 uPosition;

	public VectorLF3 uPositionNext;

	public Vector3 runtimeLocalSunDirection;

	public byte[] modData;

	public int precision;

	public int segment;

	public PlanetRawData data;

	public Mutex veinGroupsLock = new Mutex();

	public VeinGroup[] veinGroups;

	public Vector3 veinBiasVector;

	public const int kMaxMeshCnt = 100;

	public GameObject gameObject;

	public GameObject bodyObject;

	public Material terrainMaterial;

	public Material oceanMaterial;

	public Material atmosMaterial;

	public Material atmosMaterialLate;

	public Material nephogramMaterial;

	public Material cloudMaterial;

	public Material minimapMaterial;

	public Material reformMaterial0;

	public Material reformMaterial1;

	public RenderTexture heightmap;

	public AmbientDesc ambientDesc;

	public Color groundScreenColor;

	public AudioClip ambientSfx;

	public float ambientSfxVolume;

	public Mesh[] meshes = new Mesh[100];

	public MeshRenderer[] meshRenderers = new MeshRenderer[100];

	public MeshCollider[] meshColliders = new MeshCollider[100];

	public bool[] dirtyFlags = new bool[100];

	public bool landPercentDirtyFlag;

	public int factoryIndex = -1;

	public PlanetFactory factory;

	public PlanetPhysics physics;

	public PlanetAudio audio;

	public FactoryModel factoryModel;

	public FactoryAudio factoryAudio;

	public PlanetAuxData aux;

	public int[] gasItems;

	public float[] gasSpeeds;

	public float[] gasHeatValues;

	public double gasTotalHeat;

	public Vector3 birthPoint;

	public Vector3 birthResourcePoint0;

	public Vector3 birthResourcePoint1;

	public bool loaded;

	public bool wanted;

	public bool loading;

	public bool scanning;

	public bool scanned;

	public bool factoryLoaded;

	public bool factoryLoading;

	public int factingCompletedStage = -1;

	public const float kEnterAltitude = 1000f;

	public const float kBirthHeightShift = 1.45f;
}
