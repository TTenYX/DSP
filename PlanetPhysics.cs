using System;
using UnityEngine;

public class PlanetPhysics
{
	public PlanetPhysics(PlanetData _planet)
	{
		this.planet = _planet;
		this.colChunks = null;
	}

	public PlanetData planet { get; private set; }

	public void Init()
	{
		this.colChunks = new ColliderContainer[600];
		for (int i = 0; i < 600; i++)
		{
			this.colChunks[i] = new ColliderContainer();
		}
		this.nearColliderLogic = new NearColliderLogic();
		this.nearColliderLogic.Init(this.planet);
		this.raycastLogic = new RaycastLogic();
		this.raycastLogic.Init(this.planet);
	}

	public void Free()
	{
		for (int i = 0; i < 600; i++)
		{
			this.colChunks[i].Free();
			this.colChunks[i] = null;
		}
		this.colChunks = null;
		if (this.nearColliderLogic != null)
		{
			this.nearColliderLogic.Free();
			this.nearColliderLogic = null;
		}
		if (this.raycastLogic != null)
		{
			this.raycastLogic.Free();
			this.raycastLogic = null;
		}
	}

	public int AddColliderData(ColliderData cd)
	{
		int num = PlanetPhysics.HashPhysBlock(cd.pos);
		if (num < 0)
		{
			return -1;
		}
		int num2 = this.colChunks[num].AddColliderData(cd);
		return (num << 20) | num2;
	}

	public void RemoveColliderData(int colId)
	{
		int num = colId >> 20;
		colId &= 1048575;
		this.colChunks[num].RemoveColliderData(colId);
	}

	public void RemoveLinkedColliderData(int colId)
	{
		while (colId > 0)
		{
			int num = colId >> 20;
			colId &= 1048575;
			int link = this.colChunks[num].colliderPool[colId].link;
			this.colChunks[num].RemoveColliderData(colId);
			colId = link;
		}
	}

	public ColliderData GetColliderData(int colId)
	{
		int num = colId >> 20;
		colId &= 1048575;
		return this.colChunks[num].colliderPool[colId];
	}

	public ref ColliderData GetColliderDataRef(int colId)
	{
		int num = colId >> 20;
		colId &= 1048575;
		return ref this.colChunks[num].colliderPool[colId];
	}

	public void SetColliderData(int colId, ColliderData cd)
	{
		int num = colId >> 20;
		colId &= 1048575;
		this.colChunks[num].colliderPool[colId] = cd;
		this.isPlanetPhysicsColliderDirty = true;
	}

	public bool GetColliderData(Collider cc, out ColliderData cd)
	{
		int num = this.nearColliderLogic.FindColliderId(cc);
		if (num <= 0)
		{
			cd = default(ColliderData);
			return false;
		}
		int num2 = num >> 20;
		num &= 1048575;
		cd = this.colChunks[num2].colliderPool[num];
		return true;
	}

	public static IntVector3 PhysBlockIPos(Vector3 pos)
	{
		if (pos.x == 0f && pos.y == 0f && pos.z == 0f)
		{
			return IntVector3.minusone;
		}
		float num = ((pos.x > 0f) ? pos.x : (-pos.x));
		float num2 = ((pos.y > 0f) ? pos.y : (-pos.y));
		float num3 = ((pos.z > 0f) ? pos.z : (-pos.z));
		if (num >= num2 && num >= num3)
		{
			pos.x /= num;
			pos.y /= num;
			pos.z /= num;
			return new IntVector3((pos.x > 0f) ? 0 : 1, (int)((pos.y + 0.9999f) * 0.5f * 10f), (int)((pos.z + 0.9999f) * 0.5f * 10f));
		}
		if (num2 >= num && num2 >= num3)
		{
			pos.x /= num2;
			pos.y /= num2;
			pos.z /= num2;
			return new IntVector3((pos.y > 0f) ? 2 : 3, (int)((pos.z + 0.9999f) * 0.5f * 10f), (int)((pos.x + 0.9999f) * 0.5f * 10f));
		}
		pos.x /= num3;
		pos.y /= num3;
		pos.z /= num3;
		return new IntVector3((pos.z > 0f) ? 4 : 5, (int)((pos.x + 0.9999f) * 0.5f * 10f), (int)((pos.y + 0.9999f) * 0.5f * 10f));
	}

	public static int IPosToHash(IntVector3 ipos)
	{
		return ipos.x * 100 + ipos.y * 10 + ipos.z;
	}

	public static int HashPhysBlock(Vector3 pos)
	{
		if (pos.x == 0f && pos.y == 0f && pos.z == 0f)
		{
			return -1;
		}
		float num = ((pos.x > 0f) ? pos.x : (-pos.x));
		float num2 = ((pos.y > 0f) ? pos.y : (-pos.y));
		float num3 = ((pos.z > 0f) ? pos.z : (-pos.z));
		if (num >= num2 && num >= num3)
		{
			pos.x /= num;
			pos.y /= num;
			pos.z /= num;
			return ((pos.x > 0f) ? 0 : 1) * 100 + (int)((pos.y + 0.9999f) * 0.5f * 10f) * 10 + (int)((pos.z + 0.9999f) * 0.5f * 10f);
		}
		if (num2 >= num && num2 >= num3)
		{
			pos.x /= num2;
			pos.y /= num2;
			pos.z /= num2;
			return ((pos.y > 0f) ? 2 : 3) * 100 + (int)((pos.z + 0.9999f) * 0.5f * 10f) * 10 + (int)((pos.x + 0.9999f) * 0.5f * 10f);
		}
		pos.x /= num3;
		pos.y /= num3;
		pos.z /= num3;
		return ((pos.z > 0f) ? 4 : 5) * 100 + (int)((pos.x + 0.9999f) * 0.5f * 10f) * 10 + (int)((pos.y + 0.9999f) * 0.5f * 10f);
	}

	public void Update()
	{
		this.nearColliderLogic.Update();
	}

	public void GameTick()
	{
		this.nearColliderLogic.GameTick();
		this.raycastLogic.GameTick();
	}

	public void LateUpdate()
	{
		this.RefreshColliders();
	}

	public void RefreshColliders()
	{
		if (!this.isPlanetPhysicsColliderDirty)
		{
			return;
		}
		if (GameMain.localPlanet == this.planet)
		{
			this.nearColliderLogic.RefreshCollidersOnArrayChange();
		}
		this.isPlanetPhysicsColliderDirty = false;
	}

	public void SetPlanetPhysicsColliderDirty()
	{
		this.isPlanetPhysicsColliderDirty = true;
	}

	public void UpdateCollidersForCursor()
	{
		this.nearColliderLogic.UpdateCursorNear();
	}

	public void NotifyObjectRemove(EObjectType objType, int objId)
	{
		this.raycastLogic.NotifyObjectRemove(objType, objId);
		this.SetPlanetPhysicsColliderDirty();
	}

	public NearColliderLogic nearColliderLogic;

	public RaycastLogic raycastLogic;

	public ColliderContainer[] colChunks;

	public const int kColBlockPerAxis = 10;

	public const int kColBlockPerFace = 100;

	public const int kColBlockCount = 600;

	public bool isPlanetPhysicsColliderDirty;
}
