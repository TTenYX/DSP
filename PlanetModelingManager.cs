using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Rendering;

public static class PlanetModelingManager
{
	public static void RequestLoadPlanetFactory(PlanetData planet)
	{
		if (planet.factoryLoaded)
		{
			return;
		}
		if (planet.factoryLoading)
		{
			return;
		}
		PlanetModelingManager.fctPlanetReqList.Enqueue(planet);
	}

	public static void LoadingPlanetFactoryCoroutine()
	{
		if (PlanetModelingManager.currentFactingPlanet == null)
		{
			PlanetData planetData = null;
			Queue<PlanetData> queue = PlanetModelingManager.fctPlanetReqList;
			lock (queue)
			{
				if (PlanetModelingManager.fctPlanetReqList.Count > 0)
				{
					planetData = PlanetModelingManager.fctPlanetReqList.Dequeue();
				}
			}
			if (planetData != null)
			{
				PlanetModelingManager.currentFactingPlanet = planetData;
				PlanetModelingManager.currentFactingStage = 0;
			}
		}
		if (PlanetModelingManager.currentFactingPlanet != null)
		{
			try
			{
				PlanetModelingManager.LoadingPlanetFactoryMain(PlanetModelingManager.currentFactingPlanet);
			}
			catch (Exception ex)
			{
				Debug.LogError(ex);
				PlanetModelingManager.currentFactingPlanet.UnloadFactory();
				PlanetModelingManager.currentFactingPlanet.factoryLoaded = false;
				PlanetModelingManager.currentFactingPlanet = null;
				PlanetModelingManager.currentFactingStage = 0;
			}
		}
	}

	private static void LoadingPlanetFactoryMain(PlanetData planet)
	{
		planet.factoryLoading = true;
		if (PlanetModelingManager.currentFactingStage > PlanetModelingManager.Debug_LoadingPlanetFactoryMain_MaxStage)
		{
			return;
		}
		if (PlanetModelingManager.currentFactingStage == 0)
		{
			Debug.Log("Loading [" + planet.displayName + "] factory");
			if (planet.factory == null)
			{
				GameMain.data.GetOrCreateFactory(planet);
			}
			if (planet.physics == null)
			{
				planet.physics = new PlanetPhysics(planet);
				planet.physics.Init();
			}
			if (planet.audio == null)
			{
				planet.audio = new PlanetAudio(planet);
				planet.audio.Init();
			}
			if (planet.factoryModel == null)
			{
				GameObject gameObject = new GameObject("Factory Model");
				gameObject.transform.SetParent(planet.gameObject.transform, false);
				planet.factoryModel = gameObject.AddComponent<FactoryModel>();
				planet.factoryModel.planet = planet;
				planet.factoryModel.Init();
			}
			if (planet.factoryAudio == null)
			{
				GameObject gameObject2 = new GameObject("Factory Audio");
				gameObject2.transform.SetParent(planet.gameObject.transform, false);
				planet.factoryAudio = gameObject2.AddComponent<FactoryAudio>();
				planet.factoryAudio.planet = planet;
				planet.factoryAudio.Init();
			}
			Debug.Log("step 0 complete");
			planet.NotifyFactingStageComplete(0);
			PlanetModelingManager.currentFactingStage = 1;
			return;
		}
		PlanetFactory factory = planet.factory;
		PlanetPhysics physics = planet.physics;
		FactoryModel factoryModel = planet.factoryModel;
		ItemProtoSet items = LDB.items;
		if (PlanetModelingManager.currentFactingStage == 1)
		{
			VegeData[] vegePool = factory.vegePool;
			Debug.Log("vege count = " + (factory.vegeCursor - 1).ToString());
			for (int i = 1; i < factory.vegeCursor; i++)
			{
				if (vegePool[i].id == i)
				{
					VegeProto vegeProto = PlanetModelingManager.vegeProtos[(int)vegePool[i].protoId];
					if (vegeProto != null)
					{
						vegePool[i].modelId = 0;
						vegePool[i].colliderId = 0;
						vegePool[i].modelId = factoryModel.gpuiManager.AddModel((int)vegePool[i].modelIndex, i, vegePool[i].pos, vegePool[i].rot, false);
						ColliderData[] colliders = vegeProto.prefabDesc.colliders;
						int num = 0;
						while (colliders != null && num < colliders.Length)
						{
							vegePool[i].colliderId = physics.AddColliderData(colliders[num].BindToObject(i, vegePool[i].colliderId, EObjectType.Vegetable, vegePool[i].pos, vegePool[i].rot, vegePool[i].scl));
							num++;
						}
					}
				}
			}
			Debug.Log("step 1 complete : vegetation model & physics");
			planet.NotifyFactingStageComplete(1);
			PlanetModelingManager.currentFactingStage = 2;
			return;
		}
		if (PlanetModelingManager.currentFactingStage == 2)
		{
			VeinData[] veinPool = factory.veinPool;
			AnimData[] veinAnimPool = factory.veinAnimPool;
			Debug.Log("vein count = " + (factory.veinCursor - 1).ToString());
			for (int j = 1; j < factory.veinCursor; j++)
			{
				if (veinPool[j].id == j)
				{
					if (veinPool[j].amount <= 0)
					{
						factory.RemoveVeinData(j);
					}
					else
					{
						VeinProto veinProto = PlanetModelingManager.veinProtos[(int)veinPool[j].type];
						if (veinProto != null)
						{
							veinPool[j].modelId = 0;
							veinPool[j].colliderId = 0;
							veinPool[j].minerBaseModelId = 0;
							veinPool[j].minerCircleModelId0 = 0;
							veinPool[j].minerCircleModelId1 = 0;
							veinPool[j].minerCircleModelId2 = 0;
							veinPool[j].minerCircleModelId3 = 0;
							veinAnimPool[j].time = ((veinPool[j].amount >= 20000) ? 0f : (1f - (float)veinPool[j].amount * 5E-05f));
							veinAnimPool[j].prepare_length = 0f;
							veinAnimPool[j].working_length = 1f;
							veinAnimPool[j].state = (uint)veinPool[j].type;
							veinAnimPool[j].power = 0f;
							veinPool[j].modelId = factoryModel.gpuiManager.AddModel((int)veinPool[j].modelIndex, j, veinPool[j].pos, Maths.SphericalRotation(veinPool[j].pos, Random.value * 360f), false);
							ColliderData[] colliders2 = veinProto.prefabDesc.colliders;
							int num2 = 0;
							while (colliders2 != null && num2 < colliders2.Length)
							{
								veinPool[j].colliderId = physics.AddColliderData(colliders2[num2].BindToObject(j, veinPool[j].colliderId, EObjectType.Vein, veinPool[j].pos, Quaternion.FromToRotation(Vector3.up, veinPool[j].pos.normalized)));
								num2++;
							}
							factory.RefreshVeinMiningDisplay(j, 0, 0);
						}
					}
				}
			}
			Debug.Log("step 2 complete : vein model & physics");
			planet.NotifyFactingStageComplete(2);
			PlanetModelingManager.currentFactingStage = 3;
			return;
		}
		if (PlanetModelingManager.currentFactingStage == 3)
		{
			PrebuildData[] prebuildPool = factory.prebuildPool;
			for (int k = 1; k < factory.prebuildCursor; k++)
			{
				if (prebuildPool[k].id == k)
				{
					ItemProto itemProto = items.Select((int)prebuildPool[k].protoId);
					if (itemProto != null)
					{
						prebuildPool[k].modelId = 0;
						prebuildPool[k].colliderId = 0;
						prebuildPool[k].modelId = factoryModel.gpuiManager.AddPrebuildModel((int)prebuildPool[k].modelIndex, k, prebuildPool[k].pos, prebuildPool[k].rot, false);
						ColliderData[] colliders3 = itemProto.prefabDesc.colliders;
						int num3 = 0;
						while (colliders3 != null && num3 < colliders3.Length)
						{
							prebuildPool[k].colliderId = physics.AddColliderData(colliders3[num3].BindToObject(k, prebuildPool[k].colliderId, EObjectType.Prebuild, prebuildPool[k].pos, prebuildPool[k].rot));
							num3++;
						}
						factory.PostRefreshPrebuildDisplay(k, true);
					}
				}
			}
			Debug.Log("step 3 complete : prebuild model & physics");
			planet.NotifyFactingStageComplete(3);
			PlanetModelingManager.currentFactingStage = 4;
			return;
		}
		if (PlanetModelingManager.currentFactingStage == 4)
		{
			EntityData[] entityPool = factory.entityPool;
			for (int l = 1; l < factory.entityCursor; l++)
			{
				if (entityPool[l].id == l)
				{
					entityPool[l].modelId = 0;
					entityPool[l].mmblockId = 0;
					entityPool[l].colliderId = 0;
					entityPool[l].audioId = 0;
					factory.CreateEntityDisplayComponents(l);
				}
			}
			Debug.Log("step 4 complete : entity model & physics");
			planet.NotifyFactingStageComplete(4);
			PlanetModelingManager.currentFactingStage = 5;
			return;
		}
		if (PlanetModelingManager.currentFactingStage == 5)
		{
			CraftData[] craftPool = factory.craftPool;
			for (int m = 1; m < factory.craftCursor; m++)
			{
				if (craftPool[m].id == m)
				{
					craftPool[m].modelId = 0;
					craftPool[m].mmblockId = 0;
					craftPool[m].colliderId = 0;
					craftPool[m].audioId = 0;
					factory.CreateCraftDisplayComponents(m);
				}
			}
			Debug.Log("step 5 complete : craft model & physics");
			planet.NotifyFactingStageComplete(5);
			PlanetModelingManager.currentFactingStage = 6;
			return;
		}
		if (PlanetModelingManager.currentFactingStage == 6)
		{
			EnemyData[] enemyPool = factory.enemyPool;
			for (int n = 1; n < factory.enemyCursor; n++)
			{
				if (enemyPool[n].id == n)
				{
					enemyPool[n].modelId = 0;
					enemyPool[n].mmblockId = 0;
					enemyPool[n].colliderId = 0;
					enemyPool[n].audioId = 0;
					factory.CreateEnemyDisplayComponents(n);
				}
			}
			Debug.Log("step 6 complete : enemy model & physics");
			planet.NotifyFactingStageComplete(6);
			PlanetModelingManager.currentFactingStage = 7;
			return;
		}
		if (PlanetModelingManager.currentFactingStage == 7)
		{
			RuinData[] ruinPool = factory.ruinPool;
			for (int num4 = 1; num4 < factory.ruinCursor; num4++)
			{
				if (ruinPool[num4].id == num4)
				{
					ruinPool[num4].modelId = 0;
					ruinPool[num4].mmblockId = 0;
					ruinPool[num4].colliderId = 0;
					factory.CreateRuinDisplayComponent(num4);
				}
			}
			Debug.Log("step 7 complete : ruin model & physics");
			planet.NotifyFactingStageComplete(7);
			PlanetModelingManager.currentFactingStage = 8;
			return;
		}
		if (PlanetModelingManager.currentFactingStage == 8)
		{
			HighStopwatch highStopwatch = new HighStopwatch();
			highStopwatch.Begin();
			factory.cargoTraffic.CreateRenderingBatches();
			factoryModel.gpuiManager.SyncAllGPUBuffer();
			factoryModel.RefreshPowerNodes();
			factoryModel.RefreshTurrets();
			Debug.Log("step 8 complete : create rendering batch and sync buffers, time cost: " + (highStopwatch.duration * 1000.0).ToString("0.000") + " ms");
			planet.NotifyFactingStageComplete(8);
		}
		factory.LocalizeEntities();
		planet.NotifyFactoryLoaded();
		PlanetModelingManager.currentFactingStage = 0;
		PlanetModelingManager.currentFactingPlanet = null;
	}

	public static void Start()
	{
		PlanetModelingManager.cpuTopology = CpuTopology.DetectCpuTopology();
		PlanetModelingManager.PrepareWorks();
		PlanetModelingManager.StartPlanetComputeThread();
		PlanetModelingManager.StartPlanetScanThread();
	}

	public static void End()
	{
		PlanetModelingManager.ThreadFlagLock threadFlagLock = PlanetModelingManager.planetProcessingLock;
		lock (threadFlagLock)
		{
			PlanetModelingManager.EndPlanetComputeThread();
			PlanetModelingManager.EndPlanetScanThread();
		}
		if (PlanetModelingManager.cpuTopology != null)
		{
			PlanetModelingManager.cpuTopology.Free();
			PlanetModelingManager.cpuTopology = null;
		}
	}

	public static void Update()
	{
		PlanetModelingManager.ModelingPlanetCoroutine();
		PlanetModelingManager.LoadingPlanetFactoryCoroutine();
		string text = PlanetModelingManager.planetComputeThreadError;
		lock (text)
		{
			if (!string.IsNullOrEmpty(PlanetModelingManager.planetComputeThreadError))
			{
				Debug.LogError("Compute Thread Error: \r\n" + PlanetModelingManager.planetComputeThreadError);
				PlanetModelingManager.planetComputeThreadError = "";
			}
		}
		if (PlanetModelingManager.planetComputeThreadLogs != null)
		{
			List<string> list = PlanetModelingManager.planetComputeThreadLogs;
			lock (list)
			{
				foreach (string text2 in PlanetModelingManager.planetComputeThreadLogs)
				{
					if (!string.IsNullOrEmpty(text2))
					{
						Debug.Log("Compute Thread Log: \r\n" + text2);
					}
				}
				PlanetModelingManager.planetComputeThreadLogs.Clear();
			}
		}
		text = PlanetModelingManager.planetScanThreadError;
		lock (text)
		{
			if (!string.IsNullOrEmpty(PlanetModelingManager.planetScanThreadError))
			{
				Debug.LogError("Scanning Thread Error: \r\n" + PlanetModelingManager.planetScanThreadError);
				PlanetModelingManager.planetScanThreadError = "";
			}
		}
		if (PlanetModelingManager.planetScanThreadLogs != null)
		{
			List<string> list = PlanetModelingManager.planetScanThreadLogs;
			lock (list)
			{
				foreach (string text3 in PlanetModelingManager.planetScanThreadLogs)
				{
					if (!string.IsNullOrEmpty(text3))
					{
						Debug.Log("Scanning Thread Log: \r\n" + text3);
					}
				}
				PlanetModelingManager.planetScanThreadLogs.Clear();
			}
		}
	}

	public static void RequestLoadStar(StarData star)
	{
		Queue<PlanetData> queue = PlanetModelingManager.genPlanetReqList;
		lock (queue)
		{
			for (int i = 0; i < star.planetCount; i++)
			{
				star.planets[i].wanted = true;
				if (!star.planets[i].loaded && !star.planets[i].loading)
				{
					star.planets[i].loading = true;
					PlanetModelingManager.genPlanetReqList.Enqueue(star.planets[i]);
					PlanetModelingManager.computeBusy = true;
				}
			}
		}
	}

	public static void RequestLoadPlanet(PlanetData planet)
	{
		Queue<PlanetData> queue = PlanetModelingManager.genPlanetReqList;
		lock (queue)
		{
			planet.wanted = true;
			if (!planet.loaded && !planet.loading)
			{
				planet.loading = true;
				PlanetModelingManager.genPlanetReqList.Enqueue(planet);
				PlanetModelingManager.computeBusy = true;
			}
		}
	}

	public static void RequestScanStar(StarData star)
	{
		Queue<PlanetData> queue = PlanetModelingManager.scnPlanetReqList;
		lock (queue)
		{
			for (int i = 0; i < star.planetCount; i++)
			{
				if (!star.planets[i].scanned && !star.planets[i].scanning && star.planets[i].data == null && !star.planets[i].loaded && !star.planets[i].loading)
				{
					star.planets[i].scanning = true;
					PlanetModelingManager.scnPlanetReqList.Enqueue(star.planets[i]);
					PlanetModelingManager.scanBusy = true;
				}
			}
		}
	}

	public static void RequestScanPlanet(PlanetData planet)
	{
		Queue<PlanetData> queue = PlanetModelingManager.scnPlanetReqList;
		lock (queue)
		{
			if (!planet.scanned && !planet.scanning && planet.data == null)
			{
				if (!planet.loaded && !planet.loading)
				{
					planet.scanning = true;
					PlanetModelingManager.scnPlanetReqList.Enqueue(planet);
					PlanetModelingManager.scanBusy = true;
				}
			}
		}
	}

	private static void PrepareWorks()
	{
		int num = 0;
		VegeProto[] dataArray = LDB.veges.dataArray;
		for (int i = 0; i < dataArray.Length; i++)
		{
			num = dataArray[i].ID + 1;
		}
		PlanetModelingManager.vegeHps = new short[num];
		PlanetModelingManager.vegeScaleRanges = new Vector4[num];
		PlanetModelingManager.vegeProtos = new VegeProto[num];
		for (int j = 0; j < dataArray.Length; j++)
		{
			PlanetModelingManager.vegeHps[dataArray[j].ID] = (short)dataArray[j].HpMax;
			PlanetModelingManager.vegeScaleRanges[dataArray[j].ID] = dataArray[j].ScaleRange;
			PlanetModelingManager.vegeProtos[dataArray[j].ID] = dataArray[j];
		}
		VeinProto[] dataArray2 = LDB.veins.dataArray;
		for (int k = 0; k < dataArray2.Length; k++)
		{
			num = dataArray2[k].ID + 1;
		}
		PlanetModelingManager.veinProducts = new int[num];
		PlanetModelingManager.veinModelIndexs = new int[num];
		PlanetModelingManager.veinModelCounts = new int[num];
		PlanetModelingManager.veinProtos = new VeinProto[num];
		for (int l = 0; l < dataArray2.Length; l++)
		{
			PlanetModelingManager.veinProducts[dataArray2[l].ID] = dataArray2[l].MiningItem;
			PlanetModelingManager.veinModelIndexs[dataArray2[l].ID] = dataArray2[l].ModelIndex;
			PlanetModelingManager.veinModelCounts[dataArray2[l].ID] = dataArray2[l].ModelCount;
			PlanetModelingManager.veinProtos[dataArray2[l].ID] = dataArray2[l];
		}
	}

	private static void StartPlanetComputeThread()
	{
		if (PlanetModelingManager.genPlanetReqList == null)
		{
			PlanetModelingManager.genPlanetReqList = new Queue<PlanetData>(50);
		}
		if (PlanetModelingManager.modPlanetReqList == null)
		{
			PlanetModelingManager.modPlanetReqList = new Queue<PlanetData>(50);
		}
		if (PlanetModelingManager.fctPlanetReqList == null)
		{
			PlanetModelingManager.fctPlanetReqList = new Queue<PlanetData>(50);
		}
		PlanetModelingManager.ThreadFlagLock threadFlagLock = PlanetModelingManager.planetComputeThreadFlagLock;
		lock (threadFlagLock)
		{
			if (PlanetModelingManager.planetComputeThreadFlag == PlanetModelingManager.ThreadFlag.Ended)
			{
				PlanetModelingManager.planetComputeThread = new Thread(new ThreadStart(PlanetModelingManager.PlanetComputeThreadMain));
				PlanetModelingManager.planetComputeThread.Name = "Planet Compute Thread";
				PlanetModelingManager.planetComputeThread.Start();
				PlanetModelingManager.planetComputeThreadFlag = PlanetModelingManager.ThreadFlag.Running;
			}
			else
			{
				PlanetModelingManager.planetComputeThreadFlag = PlanetModelingManager.ThreadFlag.Running;
			}
		}
	}

	private static void EndPlanetComputeThread()
	{
		Queue<PlanetData> queue = PlanetModelingManager.genPlanetReqList;
		lock (queue)
		{
			PlanetModelingManager.genPlanetReqList.Clear();
		}
		queue = PlanetModelingManager.modPlanetReqList;
		lock (queue)
		{
			PlanetModelingManager.modPlanetReqList.Clear();
		}
		queue = PlanetModelingManager.fctPlanetReqList;
		lock (queue)
		{
			PlanetModelingManager.fctPlanetReqList.Clear();
		}
		PlanetModelingManager.ThreadFlagLock threadFlagLock = PlanetModelingManager.planetComputeThreadFlagLock;
		lock (threadFlagLock)
		{
			PlanetModelingManager.planetComputeThreadFlag = PlanetModelingManager.ThreadFlag.Ending;
		}
	}

	private static void StartPlanetScanThread()
	{
		if (PlanetModelingManager.scnPlanetReqList == null)
		{
			PlanetModelingManager.scnPlanetReqList = new Queue<PlanetData>(50);
		}
		PlanetModelingManager.ThreadFlagLock threadFlagLock = PlanetModelingManager.planetScanThreadFlagLock;
		lock (threadFlagLock)
		{
			if (PlanetModelingManager.planetScanThreadFlag == PlanetModelingManager.ThreadFlag.Ended)
			{
				PlanetModelingManager.planetScanThread = new Thread(new ThreadStart(PlanetModelingManager.PlanetScanThreadMain));
				PlanetModelingManager.planetScanThread.Name = "Planet Scan Thread";
				PlanetModelingManager.planetScanThread.Start();
				PlanetModelingManager.planetScanThreadFlag = PlanetModelingManager.ThreadFlag.Running;
			}
			else
			{
				PlanetModelingManager.planetScanThreadFlag = PlanetModelingManager.ThreadFlag.Running;
			}
		}
	}

	private static void EndPlanetScanThread()
	{
		Queue<PlanetData> queue = PlanetModelingManager.scnPlanetReqList;
		lock (queue)
		{
			PlanetModelingManager.scnPlanetReqList.Clear();
		}
		PlanetModelingManager.ThreadFlagLock threadFlagLock = PlanetModelingManager.planetScanThreadFlagLock;
		lock (threadFlagLock)
		{
			PlanetModelingManager.planetScanThreadFlag = PlanetModelingManager.ThreadFlag.Ending;
		}
	}

	public static PlanetAlgorithm Algorithm(PlanetData planet)
	{
		PlanetAlgorithm planetAlgorithm;
		switch (planet.algoId)
		{
		case 1:
			planetAlgorithm = new PlanetAlgorithm1();
			break;
		case 2:
			planetAlgorithm = new PlanetAlgorithm2();
			break;
		case 3:
			planetAlgorithm = new PlanetAlgorithm3();
			break;
		case 4:
			planetAlgorithm = new PlanetAlgorithm4();
			break;
		case 5:
			planetAlgorithm = new PlanetAlgorithm5();
			break;
		case 6:
			planetAlgorithm = new PlanetAlgorithm6();
			break;
		case 7:
			planetAlgorithm = new PlanetAlgorithm7();
			break;
		case 8:
			planetAlgorithm = new PlanetAlgorithm8();
			break;
		case 9:
			planetAlgorithm = new PlanetAlgorithm9();
			break;
		case 10:
			planetAlgorithm = new PlanetAlgorithm10();
			break;
		case 11:
			planetAlgorithm = new PlanetAlgorithm11();
			break;
		case 12:
			planetAlgorithm = new PlanetAlgorithm12();
			break;
		case 13:
			planetAlgorithm = new PlanetAlgorithm13();
			break;
		case 14:
			planetAlgorithm = new PlanetAlgorithm14();
			break;
		default:
			planetAlgorithm = new PlanetAlgorithm0();
			break;
		}
		if (planetAlgorithm != null)
		{
			planetAlgorithm.Reset(planet.seed, planet);
		}
		return planetAlgorithm;
	}

	public static bool computeThreadBusy
	{
		get
		{
			Queue<PlanetData> queue = PlanetModelingManager.genPlanetReqList;
			bool flag2;
			lock (queue)
			{
				flag2 = PlanetModelingManager.computeBusy;
			}
			return flag2;
		}
	}

	public static bool scanThreadBusy
	{
		get
		{
			Queue<PlanetData> queue = PlanetModelingManager.genPlanetReqList;
			bool flag2;
			lock (queue)
			{
				flag2 = PlanetModelingManager.scanBusy;
			}
			return flag2;
		}
	}

	private static void BindThreadAffinity()
	{
		if (PlanetModelingManager.cpuTopology != null && string.IsNullOrEmpty(PlanetModelingManager.cpuTopology.errors))
		{
			int num = PlanetModelingManager.cpuTopology.maxCoreCount - 3;
			if (num == 1)
			{
				num = 2;
			}
			else if (num == 0)
			{
				num = 1;
			}
			else if (num == -1)
			{
				num = 1;
			}
			if (num < 0)
			{
				num = 0;
			}
			PlanetModelingManager.threadAffinityMask = ThreadAffinityMask.SinglePhysicalCore(PlanetModelingManager.cpuTopology, num);
		}
		else
		{
			int num2 = GlobalEnvironment.maxProcessorCount - 3;
			if (num2 == 1)
			{
				num2 = 2;
			}
			else if (num2 == 0)
			{
				num2 = 1;
			}
			else if (num2 == -1)
			{
				num2 = 1;
			}
			if (num2 < 0)
			{
				num2 = 0;
			}
			PlanetModelingManager.threadAffinityMask = ThreadAffinityMask.SingleProcessor(num2);
		}
		ThreadAffinity.BindCurrentThreadToProcessorEx(PlanetModelingManager.threadAffinityMask);
	}

	private static void PlanetComputeThreadMain()
	{
		object obj = null;
		PlanetModelingManager.ThreadFlagLock threadFlagLock = PlanetModelingManager.planetComputeThreadFlagLock;
		lock (threadFlagLock)
		{
			obj = PlanetModelingManager.planetComputeThread;
		}
		PlanetModelingManager.BindThreadAffinity();
		for (;;)
		{
			PlanetData planetData = null;
			threadFlagLock = PlanetModelingManager.planetProcessingLock;
			lock (threadFlagLock)
			{
				PlanetModelingManager.ThreadFlagLock threadFlagLock2 = PlanetModelingManager.planetComputeThreadFlagLock;
				lock (threadFlagLock2)
				{
					if (PlanetModelingManager.planetComputeThreadFlag != PlanetModelingManager.ThreadFlag.Running)
					{
						PlanetModelingManager.planetComputeThreadFlag = PlanetModelingManager.ThreadFlag.Ended;
						break;
					}
					if (obj != PlanetModelingManager.planetComputeThread)
					{
						break;
					}
				}
				Queue<PlanetData> queue = PlanetModelingManager.genPlanetReqList;
				lock (queue)
				{
					if (PlanetModelingManager.genPlanetReqList.Count > 0)
					{
						planetData = PlanetModelingManager.genPlanetReqList.Dequeue();
					}
					PlanetModelingManager.computeBusy = planetData != null;
					PlanetModelingManager.computeRunningProcessorIndex = (PlanetModelingManager.computeBusy ? ThreadAffinity.GetCurrentThreadRunningProcessorIndex() : (-1));
				}
				if (planetData != null)
				{
					try
					{
						DeepProfiler.BeginExtraThreadSample(DPEntry.PlanetLoading, 0, planetData.astroId);
						PlanetAlgorithm planetAlgorithm = PlanetModelingManager.Algorithm(planetData);
						if (planetAlgorithm != null)
						{
							HighStopwatch highStopwatch = new HighStopwatch();
							highStopwatch.Begin();
							planetData.data = new PlanetRawData(planetData.precision);
							planetData.modData = planetData.data.InitModData(planetData.modData);
							planetData.data.CalcVerts();
							planetData.aux = new PlanetAuxData(planetData);
							planetAlgorithm.GenerateTerrain(planetData.mod_x, planetData.mod_y);
							planetAlgorithm.CalcWaterPercent();
							double duration = highStopwatch.duration;
							highStopwatch.Begin();
							planetData.data.vegeCursor = 1;
							if (planetData.type != EPlanetType.Gas)
							{
								planetAlgorithm.GenerateVegetables();
							}
							double duration2 = highStopwatch.duration;
							highStopwatch.Begin();
							planetData.data.veinCursor = 1;
							if (planetData.type != EPlanetType.Gas)
							{
								planetAlgorithm.GenerateVeins();
							}
							planetData.SummarizeVeinGroups();
							planetData.GenBirthPoints();
							double duration3 = highStopwatch.duration;
							if (PlanetModelingManager.planetComputeThreadLogs != null)
							{
								List<string> list = PlanetModelingManager.planetComputeThreadLogs;
								lock (list)
								{
									PlanetModelingManager.planetComputeThreadLogs.Add(string.Format("{0}\r\nGenerate Terrain {1:F5} s\r\nGenerate Vegetables {2:F5} s\r\nGenerate Veins {3:F5} s\r\n", new object[] { planetData.displayName, duration, duration2, duration3 }));
								}
							}
							planetData.scanned = true;
						}
					}
					catch (Exception ex)
					{
						string text = PlanetModelingManager.planetComputeThreadError;
						lock (text)
						{
							if (string.IsNullOrEmpty(PlanetModelingManager.planetComputeThreadError))
							{
								PlanetModelingManager.planetComputeThreadError = ex.ToString();
							}
						}
					}
					finally
					{
						DeepProfiler.EndExtraThreadSample(0);
					}
					queue = PlanetModelingManager.modPlanetReqList;
					lock (queue)
					{
						PlanetModelingManager.modPlanetReqList.Enqueue(planetData);
					}
				}
			}
			if (planetData == null)
			{
				Thread.Sleep(50);
			}
			else
			{
				Thread.Sleep(2);
			}
		}
	}

	private static void PlanetScanThreadMain()
	{
		object obj = null;
		PlanetModelingManager.ThreadFlagLock threadFlagLock = PlanetModelingManager.planetScanThreadFlagLock;
		lock (threadFlagLock)
		{
			obj = PlanetModelingManager.planetScanThread;
		}
		PlanetModelingManager.BindThreadAffinity();
		for (;;)
		{
			PlanetData planetData = null;
			threadFlagLock = PlanetModelingManager.planetProcessingLock;
			lock (threadFlagLock)
			{
				PlanetModelingManager.ThreadFlagLock threadFlagLock2 = PlanetModelingManager.planetScanThreadFlagLock;
				lock (threadFlagLock2)
				{
					if (PlanetModelingManager.planetScanThreadFlag != PlanetModelingManager.ThreadFlag.Running)
					{
						PlanetModelingManager.planetScanThreadFlag = PlanetModelingManager.ThreadFlag.Ended;
						break;
					}
					if (obj != PlanetModelingManager.planetScanThread)
					{
						break;
					}
				}
				Queue<PlanetData> queue = PlanetModelingManager.scnPlanetReqList;
				lock (queue)
				{
					if (PlanetModelingManager.scnPlanetReqList.Count > 0)
					{
						planetData = PlanetModelingManager.scnPlanetReqList.Dequeue();
					}
					PlanetModelingManager.scanBusy = planetData != null;
					PlanetModelingManager.scanRunningProcessorIndex = (PlanetModelingManager.scanBusy ? ThreadAffinity.GetCurrentThreadRunningProcessorIndex() : (-1));
				}
				if (planetData != null && planetData.loading)
				{
					planetData.scanning = false;
					planetData = null;
				}
				if (planetData != null)
				{
					try
					{
						DeepProfiler.BeginExtraThreadSample(DPEntry.PlanetLoading, 1, planetData.astroId);
						PlanetData unloadedCopy = PlanetData.GetUnloadedCopy(planetData);
						PlanetAlgorithm planetAlgorithm = PlanetModelingManager.Algorithm(unloadedCopy);
						if (planetAlgorithm != null)
						{
							HighStopwatch highStopwatch = new HighStopwatch();
							highStopwatch.Begin();
							unloadedCopy.data = new PlanetRawData(unloadedCopy.precision);
							unloadedCopy.modData = unloadedCopy.data.InitModData(planetData.modData);
							unloadedCopy.data.CalcVerts();
							unloadedCopy.aux = new PlanetAuxData(unloadedCopy);
							planetAlgorithm.GenerateTerrain(unloadedCopy.mod_x, unloadedCopy.mod_y);
							planetAlgorithm.CalcWaterPercent();
							double duration = highStopwatch.duration;
							highStopwatch.Begin();
							unloadedCopy.data.vegeCursor = 1;
							if (unloadedCopy.type != EPlanetType.Gas)
							{
								planetAlgorithm.GenerateVegetables();
							}
							double duration2 = highStopwatch.duration;
							highStopwatch.Begin();
							unloadedCopy.data.veinCursor = 1;
							if (unloadedCopy.type != EPlanetType.Gas)
							{
								planetAlgorithm.GenerateVeins();
							}
							unloadedCopy.SummarizeVeinGroups();
							unloadedCopy.GenBirthPoints();
							planetData.CopyScannedDataFrom(unloadedCopy);
							PlanetData.ReleaseCopy(unloadedCopy);
							double duration3 = highStopwatch.duration;
							if (PlanetModelingManager.planetScanThreadLogs != null)
							{
								List<string> list = PlanetModelingManager.planetScanThreadLogs;
								lock (list)
								{
									PlanetModelingManager.planetScanThreadLogs.Add(string.Format("{0}\r\nGenerate Terrain {1:F5} s\r\nGenerate Vegetables {2:F5} s\r\nGenerate Veins {3:F5} s\r\n", new object[] { planetData.displayName, duration, duration2, duration3 }));
								}
							}
							planetData.NotifyScanEnded();
						}
					}
					catch (Exception ex)
					{
						string text = PlanetModelingManager.planetScanThreadError;
						lock (text)
						{
							if (string.IsNullOrEmpty(PlanetModelingManager.planetScanThreadError))
							{
								PlanetModelingManager.planetScanThreadError = ex.ToString();
							}
						}
						planetData.scanned = false;
					}
					finally
					{
						DeepProfiler.EndExtraThreadSample(1);
					}
					planetData.scanning = false;
				}
			}
			if (planetData == null)
			{
				Thread.Sleep(50);
			}
			else
			{
				Thread.Sleep(2);
			}
		}
	}

	private static void ModelingPlanetCoroutine()
	{
		if (PlanetModelingManager.currentModelingPlanet == null)
		{
			PlanetData planetData = null;
			Queue<PlanetData> queue = PlanetModelingManager.modPlanetReqList;
			lock (queue)
			{
				if (PlanetModelingManager.modPlanetReqList.Count > 0)
				{
					planetData = PlanetModelingManager.modPlanetReqList.Dequeue();
				}
			}
			if (planetData != null)
			{
				PlanetModelingManager.currentModelingPlanet = planetData;
				PlanetModelingManager.currentModelingStage = 0;
				PlanetModelingManager.currentModelingSeamNormal = 0;
			}
		}
		if (PlanetModelingManager.currentModelingPlanet != null)
		{
			try
			{
				PlanetModelingManager.ModelingPlanetMain(PlanetModelingManager.currentModelingPlanet);
			}
			catch (Exception ex)
			{
				Debug.LogError(ex);
				PlanetModelingManager.currentModelingPlanet.Unload();
				PlanetModelingManager.currentModelingPlanet.factoryLoaded = false;
				PlanetModelingManager.currentModelingPlanet = null;
				PlanetModelingManager.currentModelingStage = 0;
				PlanetModelingManager.currentModelingSeamNormal = 0;
			}
		}
	}

	private static void ModelingPlanetMain(PlanetData planet)
	{
		ThemeProto themeProto = LDB.themes.Select(planet.theme);
		if (PlanetModelingManager.currentModelingStage == 0)
		{
			if (!planet.wanted)
			{
				PlanetModelingManager.currentModelingStage = 4;
				return;
			}
			if (PlanetModelingManager.tmpMeshList == null)
			{
				PlanetModelingManager.tmpMeshList = new List<Mesh>(100);
				PlanetModelingManager.tmpMeshRendererList = new List<MeshRenderer>(100);
				PlanetModelingManager.tmpMeshColliderList = new List<MeshCollider>(100);
				PlanetModelingManager.tmpOceanCollider = null;
				PlanetModelingManager.tmpVerts = new List<Vector3>(1700);
				PlanetModelingManager.tmpNorms = new List<Vector3>(1700);
				PlanetModelingManager.tmpTgnts = new List<Vector4>(1700);
				PlanetModelingManager.tmpUvs = new List<Vector2>(1700);
				PlanetModelingManager.tmpUv2s = new List<Vector4>(1700);
				PlanetModelingManager.tmpTris = new List<int>(10000);
			}
			if (planet.heightmap == null)
			{
				planet.heightmap = new RenderTexture(new RenderTextureDescriptor(512, 512, RenderTextureFormat.RGHalf, 0)
				{
					dimension = TextureDimension.Cube,
					useMipMap = false,
					autoGenerateMips = false
				});
			}
			if (PlanetModelingManager.heightmapCamera == null)
			{
				GameObject gameObject = new GameObject("Heightmap Camera");
				PlanetModelingManager.heightmapCamera = gameObject.AddComponent<Camera>();
				PlanetModelingManager.heightmapCamera.cullingMask = 1073741824;
				PlanetModelingManager.heightmapCamera.enabled = false;
				PlanetModelingManager.heightmapCamera.farClipPlane = 900f;
				PlanetModelingManager.heightmapCamera.nearClipPlane = 10f;
				PlanetModelingManager.heightmapCamera.renderingPath = RenderingPath.Forward;
				PlanetModelingManager.heightmapCamera.allowDynamicResolution = false;
				PlanetModelingManager.heightmapCamera.allowMSAA = false;
				PlanetModelingManager.heightmapCamera.allowHDR = true;
				PlanetModelingManager.heightmapCamera.depthTextureMode = DepthTextureMode.None;
				PlanetModelingManager.heightmapCamera.clearFlags = CameraClearFlags.Color;
				PlanetModelingManager.heightmapCamera.backgroundColor = Color.black;
				PlanetModelingManager.heightmapCamera.depth = 0f;
				PlanetModelingManager.heightmapCamera.SetReplacementShader(Configs.builtin.heightmapShader, "ReplaceTag");
				gameObject.SetActive(false);
			}
			if (planet.terrainMaterial == null)
			{
				if (themeProto != null && themeProto.terrainMat != null)
				{
					planet.terrainMaterial = Object.Instantiate<Material>(themeProto.terrainMat[planet.style % themeProto.terrainMat.Length]);
					planet.terrainMaterial.name = planet.displayName + " Terrain";
					planet.terrainMaterial.SetFloat("_Radius", planet.realRadius);
					if (planet.terrainMaterial.HasProperty("_LightColorScreen"))
					{
						planet.groundScreenColor = planet.terrainMaterial.GetColor("_LightColorScreen");
					}
					else
					{
						planet.groundScreenColor = Color.black;
					}
				}
				else
				{
					planet.terrainMaterial = Object.Instantiate<Material>(Configs.builtin.planetSurfaceMatProto);
					planet.groundScreenColor = Color.black;
				}
			}
			if (planet.oceanMaterial == null)
			{
				if (themeProto != null && themeProto.oceanMat != null)
				{
					planet.oceanMaterial = Object.Instantiate<Material>(themeProto.oceanMat[planet.style % themeProto.oceanMat.Length]);
					planet.oceanMaterial.name = planet.displayName + " Ocean";
					planet.oceanMaterial.SetFloat("_Radius", planet.realRadius);
				}
				else
				{
					planet.oceanMaterial = null;
				}
			}
			if (planet.atmosMaterial == null)
			{
				if (themeProto != null && themeProto.atmosMat != null)
				{
					planet.atmosMaterial = Object.Instantiate<Material>(themeProto.atmosMat[planet.style % themeProto.atmosMat.Length]);
					planet.atmosMaterial.name = planet.displayName + " Atmos";
					planet.atmosMaterialLate = Object.Instantiate<Material>(themeProto.atmosMat[planet.style % themeProto.atmosMat.Length]);
					planet.atmosMaterialLate.name = planet.displayName + " Atmos Late";
				}
				else
				{
					planet.atmosMaterial = null;
					planet.atmosMaterialLate = null;
				}
			}
			if (planet.nephogramMaterial == null)
			{
				if (themeProto != null && themeProto.nephogramMat != null)
				{
					planet.nephogramMaterial = Object.Instantiate<Material>(themeProto.nephogramMat[planet.style % themeProto.nephogramMat.Length]);
					planet.nephogramMaterial.name = planet.displayName + " Nephogram";
				}
				else
				{
					planet.nephogramMaterial = null;
				}
			}
			if (planet.cloudMaterial == null)
			{
				if (themeProto != null && themeProto.cloudMat != null)
				{
					planet.cloudMaterial = Object.Instantiate<Material>(themeProto.cloudMat[planet.style % themeProto.cloudMat.Length]);
					planet.cloudMaterial.name = planet.displayName + " Cloud";
				}
				else
				{
					planet.cloudMaterial = null;
				}
			}
			if (planet.reformMaterial0 == null)
			{
				planet.reformMaterial0 = Object.Instantiate<Material>(Configs.builtin.planetReformMatProto0);
			}
			if (planet.reformMaterial1 == null)
			{
				planet.reformMaterial1 = Object.Instantiate<Material>(Configs.builtin.planetReformMatProto1);
			}
			if (planet.ambientDesc == null)
			{
				if (themeProto != null && themeProto.ambientDesc != null)
				{
					planet.ambientDesc = themeProto.ambientDesc[planet.style % themeProto.ambientDesc.Length];
				}
				else
				{
					planet.ambientDesc = null;
				}
			}
			if (planet.ambientSfx == null && themeProto != null && themeProto.ambientSfx != null)
			{
				planet.ambientSfx = themeProto.ambientSfx[planet.style % themeProto.ambientSfx.Length];
				planet.ambientSfxVolume = themeProto.SFXVolume;
			}
			if (planet.minimapMaterial == null)
			{
				if (themeProto != null && themeProto.minimapMat != null)
				{
					planet.minimapMaterial = Object.Instantiate<Material>(themeProto.minimapMat[planet.style % themeProto.minimapMat.Length]);
				}
				else
				{
					planet.minimapMaterial = Object.Instantiate<Material>(Configs.builtin.planetMinimapDefault);
				}
				planet.minimapMaterial.name = planet.displayName + " Minimap";
				planet.minimapMaterial.SetTexture("_HeightMap", planet.heightmap);
			}
			PlanetModelingManager.tmpMeshList.Clear();
			PlanetModelingManager.tmpMeshRendererList.Clear();
			PlanetModelingManager.tmpMeshColliderList.Clear();
			PlanetModelingManager.tmpOceanCollider = null;
			PlanetModelingManager.tmpTris.Clear();
			PlanetModelingManager.currentModelingStage = 1;
			return;
		}
		else if (PlanetModelingManager.currentModelingStage == 1)
		{
			if (!planet.wanted)
			{
				PlanetModelingManager.currentModelingStage = 4;
				return;
			}
			PlanetModelingManager.tmpPlanetGameObject = new GameObject(planet.displayName);
			PlanetModelingManager.tmpPlanetGameObject.layer = 31;
			PlanetSimulator planetSimulator = PlanetModelingManager.tmpPlanetGameObject.AddComponent<PlanetSimulator>();
			GameMain.universeSimulator.SetPlanetSimulator(planetSimulator, planet);
			PlanetModelingManager.tmpPlanetGameObject.transform.localPosition = Vector3.zero;
			PlanetModelingManager.tmpPlanetBodyGameObject = new GameObject("Planet Body");
			PlanetModelingManager.tmpPlanetBodyGameObject.transform.SetParent(PlanetModelingManager.tmpPlanetGameObject.transform, false);
			PlanetModelingManager.tmpPlanetBodyGameObject.layer = 31;
			PlanetModelingManager.tmpPlanetReformGameObject = new GameObject("Terrain Reform");
			PlanetModelingManager.tmpPlanetReformGameObject.transform.SetParent(PlanetModelingManager.tmpPlanetBodyGameObject.transform, false);
			PlanetModelingManager.tmpPlanetReformGameObject.layer = 14;
			MeshFilter meshFilter = PlanetModelingManager.tmpPlanetReformGameObject.AddComponent<MeshFilter>();
			PlanetModelingManager.tmpPlanetReformRenderer = PlanetModelingManager.tmpPlanetReformGameObject.AddComponent<MeshRenderer>();
			meshFilter.sharedMesh = Configs.builtin.planetReformMesh;
			Material[] array = new Material[] { planet.reformMaterial0, planet.reformMaterial1 };
			PlanetModelingManager.tmpPlanetReformRenderer.sharedMaterials = array;
			PlanetModelingManager.tmpPlanetReformRenderer.receiveShadows = false;
			PlanetModelingManager.tmpPlanetReformRenderer.lightProbeUsage = LightProbeUsage.Off;
			PlanetModelingManager.tmpPlanetReformRenderer.shadowCastingMode = ShadowCastingMode.Off;
			float num = (planet.realRadius + 0.2f + 0.025f) * 2f;
			PlanetModelingManager.tmpPlanetReformRenderer.transform.localScale = new Vector3(num, num, num);
			PlanetModelingManager.tmpPlanetReformRenderer.transform.rotation = Quaternion.identity;
			if (planet.waterItemId != 0)
			{
				int num2 = 0;
				if (planet.waterItemId < 0 && -planet.waterItemId < Configs.builtin.oceanSpheres.Length)
				{
					num2 = -planet.waterItemId;
				}
				GameObject gameObject2 = Object.Instantiate<GameObject>(Configs.builtin.oceanSpheres[num2], PlanetModelingManager.tmpPlanetBodyGameObject.transform);
				gameObject2.name = "Ocean Sphere";
				gameObject2.layer = 31;
				gameObject2.transform.localPosition = Vector3.zero;
				gameObject2.transform.localScale = Vector3.one * ((planet.realRadius + planet.waterHeight) * 2f);
				Renderer component = gameObject2.GetComponent<Renderer>();
				PlanetModelingManager.tmpOceanCollider = gameObject2.GetComponent<Collider>();
				if (component != null)
				{
					component.enabled = planet.oceanMaterial != null;
					component.shadowCastingMode = ShadowCastingMode.Off;
					component.receiveShadows = false;
					component.lightProbeUsage = LightProbeUsage.Off;
					component.sharedMaterial = planet.oceanMaterial;
				}
			}
			int num3 = planet.precision / planet.segment;
			int num4 = num3 + 1;
			for (int i = 0; i < num3; i++)
			{
				for (int j = 0; j < num3; j++)
				{
					PlanetModelingManager.tmpTris.Add(i + 1 + (j + 1) * num4);
					PlanetModelingManager.tmpTris.Add(i + (j + 1) * num4);
					PlanetModelingManager.tmpTris.Add(i + j * num4);
					PlanetModelingManager.tmpTris.Add(i + j * num4);
					PlanetModelingManager.tmpTris.Add(i + 1 + j * num4);
					PlanetModelingManager.tmpTris.Add(i + 1 + (j + 1) * num4);
				}
			}
			PlanetModelingManager.currentModelingStage = 2;
			return;
		}
		else if (PlanetModelingManager.currentModelingStage == 2)
		{
			if (!planet.wanted)
			{
				PlanetModelingManager.currentModelingStage = 4;
				return;
			}
			int precision = planet.precision;
			int num5 = precision / planet.segment;
			PlanetRawData data = planet.data;
			float scale = planet.scale;
			float num6 = planet.radius * scale + 0.2f;
			int stride = data.stride;
			int num7 = 0;
			int num8 = (GameMain.isLoading ? 3 : 2);
			int num9 = 0;
			for (int k = 0; k < 4; k++)
			{
				int num10 = k % 2 * (precision + 1);
				int num11 = k / 2 * (precision + 1);
				for (int l = 0; l < precision; l += num5)
				{
					for (int m = 0; m < precision; m += num5)
					{
						if (num9 == 0 && num7 < PlanetModelingManager.tmpMeshList.Count)
						{
							num7++;
						}
						else
						{
							Mesh mesh = new Mesh();
							PlanetModelingManager.tmpMeshList.Add(mesh);
							PlanetModelingManager.tmpVerts.Clear();
							PlanetModelingManager.tmpNorms.Clear();
							PlanetModelingManager.tmpTgnts.Clear();
							PlanetModelingManager.tmpUvs.Clear();
							PlanetModelingManager.tmpUv2s.Clear();
							GameObject gameObject3 = new GameObject("Surface");
							gameObject3.layer = 30;
							gameObject3.transform.SetParent(PlanetModelingManager.tmpPlanetBodyGameObject.transform, false);
							int num12 = l;
							while (num12 <= l + num5 && num12 <= precision)
							{
								int num13 = m;
								while (num13 <= m + num5 && num13 <= precision)
								{
									int num14 = num10 + num13;
									int num15 = num11 + num12;
									int num16 = num14 + num15 * stride;
									int num17 = num16;
									if (num12 == 0)
									{
										int num18 = (k + 3) % 4;
										int num19 = num18 % 2 * (precision + 1);
										int num20 = num18 / 2 * (precision + 1);
										int num21 = precision;
										int num22 = precision - num13;
										int num23 = num19 + num21;
										int num24 = num20 + num22;
										num17 = num23 + num24 * stride;
									}
									else if (num13 == 0)
									{
										int num25 = (k + 3) % 4;
										int num26 = num25 % 2 * (precision + 1);
										int num27 = num25 / 2 * (precision + 1);
										int num28 = precision - num12;
										int num29 = precision;
										int num30 = num26 + num28;
										int num31 = num27 + num29;
										num17 = num30 + num31 * stride;
									}
									if (num12 == precision)
									{
										int num32 = (k + 1) % 4;
										int num33 = num32 % 2 * (precision + 1);
										int num34 = num32 / 2 * (precision + 1);
										int num35 = 0;
										int num36 = precision - num13;
										int num37 = num33 + num35;
										int num38 = num34 + num36;
										num17 = num37 + num38 * stride;
									}
									else if (num13 == precision)
									{
										int num39 = (k + 1) % 4;
										int num40 = num39 % 2 * (precision + 1);
										int num41 = num39 / 2 * (precision + 1);
										int num42 = precision - num12;
										int num43 = 0;
										int num44 = num40 + num42;
										int num45 = num41 + num43;
										num17 = num44 + num45 * stride;
									}
									float num46 = (float)data.heightData[num16] * 0.01f * scale;
									float num47 = (float)data.GetModLevel(num16) * 0.3333333f;
									float num48 = num6;
									if (num47 > 0f)
									{
										num48 = (float)data.GetModPlane(num16) * 0.01f * scale;
									}
									float num49 = num46 * (1f - num47) + num48 * num47;
									Vector3 vector = data.vertices[num16] * num49;
									PlanetModelingManager.tmpVerts.Add(vector);
									PlanetModelingManager.tmpNorms.Add(data.vertices[num16]);
									Vector3 vector2 = Vector3.Cross(data.vertices[num16], Vector3.up).normalized;
									if (vector2.sqrMagnitude == 0f)
									{
										vector2 = Vector3.right;
									}
									PlanetModelingManager.tmpTgnts.Add(new Vector4(vector2.x, vector2.y, vector2.z, 1f));
									PlanetModelingManager.tmpUvs.Add(new Vector2(((float)num14 + 0.5f) / (float)stride, ((float)num15 + 0.5f) / (float)stride));
									PlanetModelingManager.tmpUv2s.Add(new Vector4((float)data.biomoData[num16] * 0.01f, (float)data.temprData[num16] * 0.01f, (float)num16 + 0.3f, (float)num17 + 0.3f));
									num13++;
								}
								num12++;
							}
							mesh.indexFormat = IndexFormat.UInt16;
							mesh.SetVertices(PlanetModelingManager.tmpVerts);
							mesh.SetNormals(PlanetModelingManager.tmpNorms);
							mesh.SetTangents(PlanetModelingManager.tmpTgnts);
							mesh.SetUVs(0, PlanetModelingManager.tmpUvs);
							mesh.SetUVs(1, PlanetModelingManager.tmpUv2s);
							mesh.SetTriangles(PlanetModelingManager.tmpTris, 0, true, 0);
							mesh.RecalculateNormals();
							mesh.GetNormals(PlanetModelingManager.tmpNorms);
							for (int n = 0; n < PlanetModelingManager.tmpNorms.Count; n++)
							{
								int num50 = (int)PlanetModelingManager.tmpUv2s[n].z;
								int num51 = (int)PlanetModelingManager.tmpUv2s[n].w;
								data.normals[num50] = data.normals[num50] + PlanetModelingManager.tmpNorms[n];
								data.normals[num51] = data.normals[num51] + PlanetModelingManager.tmpNorms[n];
							}
							MeshFilter meshFilter2 = gameObject3.AddComponent<MeshFilter>();
							MeshRenderer meshRenderer = gameObject3.AddComponent<MeshRenderer>();
							MeshCollider meshCollider = gameObject3.AddComponent<MeshCollider>();
							meshFilter2.sharedMesh = mesh;
							meshRenderer.sharedMaterial = planet.terrainMaterial;
							meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
							meshRenderer.receiveShadows = false;
							meshRenderer.lightProbeUsage = LightProbeUsage.Off;
							meshCollider.sharedMesh = mesh;
							PlanetModelingManager.tmpMeshRendererList.Add(meshRenderer);
							PlanetModelingManager.tmpMeshColliderList.Add(meshCollider);
							num9++;
							if (num9 == num8)
							{
								return;
							}
						}
					}
				}
			}
			int num52 = (GameMain.isLoading ? 15 : 5);
			for (int num53 = 0; num53 < PlanetModelingManager.tmpMeshList.Count; num53++)
			{
				int num54 = num53 / num52;
				if (num54 >= PlanetModelingManager.currentModelingSeamNormal)
				{
					if (num54 > PlanetModelingManager.currentModelingSeamNormal)
					{
						PlanetModelingManager.currentModelingSeamNormal++;
						return;
					}
					Mesh mesh2 = PlanetModelingManager.tmpMeshList[num53];
					PlanetModelingManager.tmpNorms.Clear();
					PlanetModelingManager.tmpUv2s.Clear();
					int vertexCount = mesh2.vertexCount;
					mesh2.GetUVs(1, PlanetModelingManager.tmpUv2s);
					for (int num55 = 0; num55 < vertexCount; num55++)
					{
						int num56 = (int)PlanetModelingManager.tmpUv2s[num55].z;
						PlanetModelingManager.tmpNorms.Add(data.normals[num56].normalized);
					}
					mesh2.SetNormals(PlanetModelingManager.tmpNorms);
				}
			}
			PlanetModelingManager.currentModelingStage = 3;
			return;
		}
		else
		{
			if (PlanetModelingManager.currentModelingStage != 3)
			{
				if (PlanetModelingManager.currentModelingStage == 4)
				{
					if (planet.wanted)
					{
						planet.gameObject = PlanetModelingManager.tmpPlanetGameObject;
						planet.bodyObject = PlanetModelingManager.tmpPlanetBodyGameObject;
						PlanetSimulator component2 = PlanetModelingManager.tmpPlanetGameObject.GetComponent<PlanetSimulator>();
						component2.surfaceRenderer = new Renderer[PlanetModelingManager.tmpMeshRendererList.Count];
						component2.surfaceCollider = new Collider[PlanetModelingManager.tmpMeshColliderList.Count];
						for (int num57 = 0; num57 < PlanetModelingManager.tmpMeshList.Count; num57++)
						{
							planet.meshes[num57] = PlanetModelingManager.tmpMeshList[num57];
							planet.meshRenderers[num57] = PlanetModelingManager.tmpMeshRendererList[num57];
							planet.meshColliders[num57] = PlanetModelingManager.tmpMeshColliderList[num57];
						}
						for (int num58 = 0; num58 < PlanetModelingManager.tmpMeshRendererList.Count; num58++)
						{
							PlanetModelingManager.tmpMeshRendererList[num58].gameObject.layer = 31;
							PlanetModelingManager.tmpMeshRendererList[num58].sharedMaterial = planet.terrainMaterial;
							PlanetModelingManager.tmpMeshRendererList[num58].receiveShadows = false;
							PlanetModelingManager.tmpMeshRendererList[num58].shadowCastingMode = ShadowCastingMode.Off;
							component2.surfaceRenderer[num58] = PlanetModelingManager.tmpMeshRendererList[num58];
							component2.surfaceCollider[num58] = PlanetModelingManager.tmpMeshColliderList[num58];
						}
						component2.oceanCollider = PlanetModelingManager.tmpOceanCollider;
						component2.sphereCollider = PlanetModelingManager.tmpPlanetBodyGameObject.AddComponent<SphereCollider>();
						if (component2.sphereCollider != null)
						{
							component2.sphereCollider.enabled = false;
						}
						component2.sphereCollider.radius = planet.realRadius;
						component2.reformRenderer = PlanetModelingManager.tmpPlanetReformRenderer;
						component2.reformMat0 = planet.reformMaterial0;
						component2.reformMat1 = planet.reformMaterial1;
						Material sharedMaterial = component2.surfaceRenderer[0].sharedMaterial;
						if (planet.type != EPlanetType.Gas)
						{
							component2.reformMat0.SetColor("_AmbientColor0", sharedMaterial.GetColor("_AmbientColor0"));
							component2.reformMat0.SetColor("_AmbientColor1", sharedMaterial.GetColor("_AmbientColor1"));
							component2.reformMat0.SetColor("_AmbientColor2", sharedMaterial.GetColor("_AmbientColor2"));
							component2.reformMat0.SetColor("_LightColorScreen", sharedMaterial.GetColor("_LightColorScreen"));
							component2.reformMat0.SetFloat("_Multiplier", sharedMaterial.GetFloat("_Multiplier"));
							component2.reformMat0.SetFloat("_AmbientInc", sharedMaterial.GetFloat("_AmbientInc"));
							component2.reformMat1.SetColor("_AmbientColor0", sharedMaterial.GetColor("_AmbientColor0"));
							component2.reformMat1.SetColor("_AmbientColor1", sharedMaterial.GetColor("_AmbientColor1"));
							component2.reformMat1.SetColor("_AmbientColor2", sharedMaterial.GetColor("_AmbientColor2"));
							component2.reformMat1.SetColor("_LightColorScreen", sharedMaterial.GetColor("_LightColorScreen"));
							component2.reformMat1.SetFloat("_Multiplier", sharedMaterial.GetFloat("_Multiplier"));
							component2.reformMat1.SetFloat("_AmbientInc", sharedMaterial.GetFloat("_AmbientInc"));
						}
						if (planet.nephogramMaterial != null && planet.cloudMaterial != null)
						{
							GameObject gameObject4 = Object.Instantiate<GameObject>(Configs.builtin.nephogramSphere, PlanetModelingManager.tmpPlanetBodyGameObject.transform);
							gameObject4.name = "Nephogram";
							gameObject4.layer = 31;
							gameObject4.transform.localPosition = Vector3.zero;
							component2.cloudSimulator = gameObject4.GetComponent<CloudSimulator>();
							component2.cloudSimulator.planet = planet;
							component2.cloudSimulator.planetSimulator = component2;
							gameObject4.SetActive(true);
						}
						PlanetModelingManager.tmpPlanetGameObject.transform.localPosition = Vector3.zero;
						PlanetModelingManager.heightmapCamera.transform.localPosition = Vector3.zero;
						PlanetModelingManager.tmpPlanetBodyGameObject.SetActive(true);
						PlanetModelingManager.tmpPlanetReformGameObject.SetActive(true);
						PlanetModelingManager.tmpPlanetGameObject = null;
						PlanetModelingManager.tmpPlanetBodyGameObject = null;
						PlanetModelingManager.tmpPlanetReformGameObject = null;
						PlanetModelingManager.tmpPlanetReformRenderer = null;
						PlanetModelingManager.tmpMeshList.Clear();
						PlanetModelingManager.tmpMeshRendererList.Clear();
						PlanetModelingManager.tmpMeshColliderList.Clear();
						PlanetModelingManager.tmpOceanCollider = null;
						PlanetModelingManager.tmpTris.Clear();
						PlanetModelingManager.tmpVerts.Clear();
						PlanetModelingManager.tmpNorms.Clear();
						PlanetModelingManager.tmpTgnts.Clear();
						PlanetModelingManager.tmpUvs.Clear();
						PlanetModelingManager.tmpUv2s.Clear();
						PlanetModelingManager.currentModelingPlanet = null;
						PlanetModelingManager.currentModelingStage = 0;
						PlanetModelingManager.currentModelingSeamNormal = 0;
						planet.NotifyLoaded();
						if (planet.star.loaded)
						{
							planet.star.NotifyLoaded();
							return;
						}
					}
					else
					{
						for (int num59 = 0; num59 < PlanetModelingManager.tmpMeshList.Count; num59++)
						{
							Object.Destroy(PlanetModelingManager.tmpMeshList[num59]);
						}
						Object.Destroy(PlanetModelingManager.tmpPlanetGameObject);
						PlanetModelingManager.tmpPlanetGameObject = null;
						PlanetModelingManager.tmpPlanetBodyGameObject = null;
						PlanetModelingManager.tmpPlanetReformGameObject = null;
						PlanetModelingManager.tmpPlanetReformRenderer = null;
						PlanetModelingManager.tmpMeshList.Clear();
						PlanetModelingManager.tmpTris.Clear();
						PlanetModelingManager.tmpVerts.Clear();
						PlanetModelingManager.tmpNorms.Clear();
						PlanetModelingManager.tmpTgnts.Clear();
						PlanetModelingManager.tmpUvs.Clear();
						PlanetModelingManager.tmpUv2s.Clear();
						PlanetModelingManager.currentModelingPlanet = null;
						PlanetModelingManager.currentModelingStage = 0;
						PlanetModelingManager.currentModelingSeamNormal = 0;
					}
				}
				return;
			}
			if (!planet.wanted)
			{
				PlanetModelingManager.currentModelingStage = 4;
				return;
			}
			PlanetModelingManager.tmpPlanetBodyGameObject.SetActive(true);
			PlanetModelingManager.tmpPlanetReformGameObject.SetActive(true);
			PlanetModelingManager.heightmapCamera.transform.localPosition = PlanetModelingManager.tmpPlanetGameObject.transform.localPosition;
			PlanetModelingManager.heightmapCamera.RenderToCubemap(planet.heightmap, 63);
			PlanetModelingManager.currentModelingStage = 4;
			return;
		}
	}

	public static int Debug_LoadingPlanetFactoryMain_MaxStage = 100;

	public const int NONE = -1;

	public const int FACTORY_MODEL = 0;

	public const int VEGETATION = 1;

	public const int VEIN = 2;

	public const int PREBUILD = 3;

	public const int ENTITY = 4;

	public const int CRAFT = 5;

	public const int ENEMY = 6;

	public const int RUIN = 7;

	public const int RENDERING_BATCH = 8;

	public static CpuTopology cpuTopology = null;

	public static Queue<PlanetData> genPlanetReqList = null;

	public static Queue<PlanetData> modPlanetReqList = null;

	public static Queue<PlanetData> fctPlanetReqList = null;

	public static Queue<PlanetData> scnPlanetReqList = null;

	private static Thread planetComputeThread;

	private static PlanetModelingManager.ThreadFlag planetComputeThreadFlag;

	private static PlanetModelingManager.ThreadFlagLock planetComputeThreadFlagLock = new PlanetModelingManager.ThreadFlagLock();

	public static List<string> planetComputeThreadLogs = new List<string>();

	public static string planetComputeThreadError = "";

	private static Thread planetScanThread;

	private static PlanetModelingManager.ThreadFlag planetScanThreadFlag;

	private static PlanetModelingManager.ThreadFlagLock planetScanThreadFlagLock = new PlanetModelingManager.ThreadFlagLock();

	public static List<string> planetScanThreadLogs = new List<string>();

	public static string planetScanThreadError = "";

	public static PlanetModelingManager.ThreadFlagLock planetProcessingLock = new PlanetModelingManager.ThreadFlagLock();

	private static PlanetData currentModelingPlanet;

	private static int currentModelingStage = 0;

	private static int currentModelingSeamNormal = 0;

	private static PlanetData currentFactingPlanet;

	private static int currentFactingStage = 0;

	private static List<Mesh> tmpMeshList = null;

	private static List<MeshRenderer> tmpMeshRendererList = null;

	private static List<MeshCollider> tmpMeshColliderList = null;

	private static Collider tmpOceanCollider;

	private static List<Vector3> tmpVerts = null;

	private static List<Vector3> tmpNorms = null;

	private static List<Vector4> tmpTgnts = null;

	private static List<Vector2> tmpUvs = null;

	private static List<Vector4> tmpUv2s = null;

	private static List<int> tmpTris = null;

	private static GameObject tmpPlanetGameObject;

	private static GameObject tmpPlanetBodyGameObject;

	private static GameObject tmpPlanetReformGameObject;

	private static MeshRenderer tmpPlanetReformRenderer;

	public static short[] vegeHps;

	public static Vector4[] vegeScaleRanges;

	public static VegeProto[] vegeProtos;

	public static int[] veinProducts;

	public static int[] veinModelIndexs;

	public static int[] veinModelCounts;

	public static VeinProto[] veinProtos;

	public static Camera heightmapCamera;

	public static ThreadAffinityMask threadAffinityMask;

	public static volatile int computeRunningProcessorIndex;

	public static volatile int scanRunningProcessorIndex;

	public static volatile bool computeBusy = false;

	public static volatile bool scanBusy = false;

	private enum ThreadFlag
	{
		Ended,
		Running,
		Ending
	}

	public class ThreadFlagLock
	{
		private int obj;
	}
}
