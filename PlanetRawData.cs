using System;
using UnityEngine;

public class PlanetRawData
{
	public PlanetRawData(int _precision)
	{
		this.precision = _precision;
		int dataLength = this.dataLength;
		this.heightData = new ushort[dataLength];
		this.vegeIds = new ushort[dataLength];
		this.biomoData = new byte[dataLength];
		this.temprData = new short[dataLength];
		this.vertices = new Vector3[dataLength];
		this.normals = new Vector3[dataLength];
		this.indexMapPrecision = this.precision >> 2;
		this.indexMapFaceStride = this.indexMapPrecision * this.indexMapPrecision;
		this.indexMapCornerStride = this.indexMapFaceStride * 3;
		this.indexMapDataLength = this.indexMapCornerStride * 8;
		this.indexMap = new int[this.indexMapDataLength];
		this.SetVegeCapacity(32);
		this.SetVeinCapacity(32);
	}

	public byte[] InitModData(byte[] refModData)
	{
		if (refModData != null)
		{
			this.modData = refModData;
		}
		else
		{
			this.modData = new byte[this.dataLength / 2];
		}
		return this.modData;
	}

	public void Free()
	{
		this.precision = 0;
		this.heightData = null;
		this.modData = null;
		this.vegeIds = null;
		this.biomoData = null;
		this.temprData = null;
		this.vertices = null;
		this.normals = null;
		this.indexMap = null;
		this.veinPool = null;
		this.vegePool = null;
		this.indexMapPrecision = 0;
		this.indexMapDataLength = 0;
		this.indexMapFaceStride = 0;
		this.indexMapCornerStride = 0;
		this.veinCursor = 1;
		this.veinCapacity = 0;
		this.vegeCursor = 1;
		this.vegeCapacity = 0;
	}

	public int dataLength
	{
		get
		{
			return (this.precision + 1) * (this.precision + 1) * 4;
		}
	}

	public int stride
	{
		get
		{
			return (this.precision + 1) * 2;
		}
	}

	public int substride
	{
		get
		{
			return this.precision + 1;
		}
	}

	public void CalcVerts()
	{
		if (this.precision == 200 && PlanetRawData.verts200 != null)
		{
			Array.Copy(PlanetRawData.verts200, this.vertices, PlanetRawData.verts200.Length);
			Array.Copy(PlanetRawData.indexMap200, this.indexMap, PlanetRawData.indexMap200.Length);
			return;
		}
		if (this.precision == 80 && PlanetRawData.verts80 != null)
		{
			Array.Copy(PlanetRawData.verts80, this.vertices, PlanetRawData.verts80.Length);
			Array.Copy(PlanetRawData.indexMap80, this.indexMap, PlanetRawData.indexMap80.Length);
			return;
		}
		for (int i = 0; i < this.indexMapDataLength; i++)
		{
			this.indexMap[i] = -1;
		}
		int num = (this.precision + 1) * 2;
		int num2 = this.precision + 1;
		for (int j = 0; j < this.dataLength; j++)
		{
			int num3 = j % num;
			int num4 = j / num;
			int num5 = num3 % num2;
			int num6 = num4 % num2;
			int num7 = (((num3 >= num2) ? 1 : 0) + ((num4 >= num2) ? 1 : 0) * 2) * 2 + ((num5 >= num6) ? 0 : 1);
			float num8 = (float)((num5 >= num6) ? (this.precision - num5) : num5);
			float num9 = (float)((num5 >= num6) ? num6 : (this.precision - num6));
			float num10 = (float)this.precision - num9;
			num9 /= (float)this.precision;
			num8 = ((num10 > 0f) ? (num8 / num10) : 0f);
			Vector3 vector;
			Vector3 vector2;
			Vector3 vector3;
			int num11;
			switch (num7)
			{
			case 0:
				vector = PlanetRawData.poles[2];
				vector2 = PlanetRawData.poles[0];
				vector3 = PlanetRawData.poles[4];
				num11 = 7;
				break;
			case 1:
				vector = PlanetRawData.poles[3];
				vector2 = PlanetRawData.poles[4];
				vector3 = PlanetRawData.poles[0];
				num11 = 5;
				break;
			case 2:
				vector = PlanetRawData.poles[2];
				vector2 = PlanetRawData.poles[4];
				vector3 = PlanetRawData.poles[1];
				num11 = 6;
				break;
			case 3:
				vector = PlanetRawData.poles[3];
				vector2 = PlanetRawData.poles[1];
				vector3 = PlanetRawData.poles[4];
				num11 = 4;
				break;
			case 4:
				vector = PlanetRawData.poles[2];
				vector2 = PlanetRawData.poles[1];
				vector3 = PlanetRawData.poles[5];
				num11 = 2;
				break;
			case 5:
				vector = PlanetRawData.poles[3];
				vector2 = PlanetRawData.poles[5];
				vector3 = PlanetRawData.poles[1];
				num11 = 0;
				break;
			case 6:
				vector = PlanetRawData.poles[2];
				vector2 = PlanetRawData.poles[5];
				vector3 = PlanetRawData.poles[0];
				num11 = 3;
				break;
			case 7:
				vector = PlanetRawData.poles[3];
				vector2 = PlanetRawData.poles[0];
				vector3 = PlanetRawData.poles[5];
				num11 = 1;
				break;
			default:
				vector = PlanetRawData.poles[2];
				vector2 = PlanetRawData.poles[0];
				vector3 = PlanetRawData.poles[4];
				num11 = 7;
				break;
			}
			this.vertices[j] = Vector3.Slerp(Vector3.Slerp(vector, vector3, num9), Vector3.Slerp(vector2, vector3, num9), num8);
			int num12 = this.PositionHash(this.vertices[j], num11);
			if (this.indexMap[num12] == -1)
			{
				this.indexMap[num12] = j;
			}
		}
		int num13 = 0;
		for (int k = 1; k < this.indexMapDataLength; k++)
		{
			if (this.indexMap[k] == -1)
			{
				this.indexMap[k] = this.indexMap[k - 1];
				num13++;
			}
		}
		if (this.precision == 200)
		{
			if (PlanetRawData.verts200 == null)
			{
				PlanetRawData.verts200 = new Vector3[this.vertices.Length];
				PlanetRawData.indexMap200 = new int[this.indexMap.Length];
				Array.Copy(this.vertices, PlanetRawData.verts200, this.vertices.Length);
				Array.Copy(this.indexMap, PlanetRawData.indexMap200, this.indexMap.Length);
				return;
			}
		}
		else if (this.precision == 80 && PlanetRawData.verts80 == null)
		{
			PlanetRawData.verts80 = new Vector3[this.vertices.Length];
			PlanetRawData.indexMap80 = new int[this.indexMap.Length];
			Array.Copy(this.vertices, PlanetRawData.verts80, this.vertices.Length);
			Array.Copy(this.indexMap, PlanetRawData.indexMap80, this.indexMap.Length);
		}
	}

	public int QueryIndex(Vector3 vpos)
	{
		vpos.Normalize();
		int num = this.PositionHash(vpos, 0);
		int num2 = this.indexMap[num];
		float num3 = 3.1415927f / (float)(this.precision * 2) * 0.25f;
		num3 *= num3;
		int stride = this.stride;
		float num4 = 10f;
		int num5 = num2;
		for (int i = -1; i <= 3; i++)
		{
			for (int j = -1; j <= 3; j++)
			{
				int num6 = num2 + i + j * stride;
				if ((ulong)num6 < (ulong)((long)this.dataLength))
				{
					float sqrMagnitude = (this.vertices[num6] - vpos).sqrMagnitude;
					if (sqrMagnitude < num3)
					{
						return num6;
					}
					if (sqrMagnitude < num4)
					{
						num4 = sqrMagnitude;
						num5 = num6;
					}
				}
			}
		}
		return num5;
	}

	public int GetModLevel(int index)
	{
		return (this.modData[index >> 1] >> ((index & 1) << 2)) & 3;
	}

	public short GetModPlane(int index)
	{
		return (short)(((this.modData[index >> 1] >> ((index & 1) << 2) + 2) & 3) * 133 + 20020);
	}

	public void SetModLevel(int index, int level)
	{
		int num = (index & 1) << 2;
		int num2 = ~(3 << num);
		int num3 = (level & 3) << num;
		byte[] array = this.modData;
		int num4 = index >> 1;
		array[num4] &= (byte)num2;
		byte[] array2 = this.modData;
		int num5 = index >> 1;
		array2[num5] |= (byte)num3;
	}

	public void SetModPlane(int index, int plane)
	{
		if (plane > 3)
		{
			plane = 3;
		}
		else if (plane < 0)
		{
			plane = 0;
		}
		int num = ((index & 1) << 2) + 2;
		int num2 = ~(3 << num);
		int num3 = (plane & 3) << num;
		byte[] array = this.modData;
		int num4 = index >> 1;
		array[num4] &= (byte)num2;
		byte[] array2 = this.modData;
		int num5 = index >> 1;
		array2[num5] |= (byte)num3;
	}

	public bool AddModLevel(int index, int level)
	{
		int num = (this.modData[index >> 1] >> ((index & 1) << 2)) & 3;
		level += num;
		if (level > 3)
		{
			level = 3;
		}
		if (level == num)
		{
			return false;
		}
		int num2 = (index & 1) << 2;
		int num3 = ~(3 << num2);
		int num4 = (level & 3) << num2;
		byte[] array = this.modData;
		int num5 = index >> 1;
		array[num5] &= (byte)num3;
		byte[] array2 = this.modData;
		int num6 = index >> 1;
		array2[num6] |= (byte)num4;
		return true;
	}

	public void EraseVegetableAtPoint(Vector3 vpos)
	{
		vpos.Normalize();
		int num = this.PositionHash(vpos, 0);
		int num2 = this.indexMap[num];
		int stride = this.stride;
		for (int i = -3; i <= 3; i++)
		{
			for (int j = -3; j <= 3; j++)
			{
				int num3 = num2 + i + j * stride;
				if ((ulong)num3 < (ulong)((long)this.dataLength))
				{
					int num4 = (int)this.vegeIds[num3];
					this.vegePool[num4].SetNull();
				}
			}
		}
	}

	public float QueryHeight(Vector3 vpos)
	{
		vpos.Normalize();
		int num = this.PositionHash(vpos, 0);
		int num2 = this.indexMap[num];
		float num3 = 3.1415927f / (float)(this.precision * 2) * 1.2f;
		float num4 = num3 * num3;
		float num5 = 0f;
		float num6 = 0f;
		int stride = this.stride;
		for (int i = -1; i <= 3; i++)
		{
			for (int j = -1; j <= 3; j++)
			{
				int num7 = num2 + i + j * stride;
				if ((ulong)num7 < (ulong)((long)this.dataLength))
				{
					float sqrMagnitude = (this.vertices[num7] - vpos).sqrMagnitude;
					if (sqrMagnitude <= num4)
					{
						float num8 = 1f - Mathf.Sqrt(sqrMagnitude) / num3;
						float num9 = (float)this.heightData[num7];
						num5 += num8;
						num6 += num9 * num8;
					}
				}
			}
		}
		if (num5 == 0f)
		{
			Debug.LogWarning("bad query");
			return (float)this.heightData[0] * 0.01f;
		}
		return num6 / num5 * 0.01f;
	}

	public float QueryModifiedHeight(Vector3 vpos)
	{
		vpos.Normalize();
		int num = this.PositionHash(vpos, 0);
		int num2 = this.indexMap[num];
		float num3 = 3.1415927f / (float)(this.precision * 2) * 1.2f;
		float num4 = num3 * num3;
		float num5 = 0f;
		float num6 = 0f;
		int stride = this.stride;
		for (int i = -1; i <= 3; i++)
		{
			for (int j = -1; j <= 3; j++)
			{
				int num7 = num2 + i + j * stride;
				if ((ulong)num7 < (ulong)((long)this.dataLength))
				{
					float sqrMagnitude = (this.vertices[num7] - vpos).sqrMagnitude;
					if (sqrMagnitude <= num4)
					{
						float num8 = 1f - Mathf.Sqrt(sqrMagnitude) / num3;
						int modLevel = this.GetModLevel(num7);
						float num9 = (float)this.heightData[num7];
						if (modLevel > 0)
						{
							float num10 = (float)this.GetModPlane(num7);
							if (modLevel == 3)
							{
								num9 = num10;
							}
							else
							{
								float num11 = (float)modLevel * 0.3333333f;
								num9 = (float)this.heightData[num7] * (1f - num11) + num10 * num11;
							}
						}
						num5 += num8;
						num6 += num9 * num8;
					}
				}
			}
		}
		if (num5 == 0f)
		{
			Debug.LogWarning("bad query");
			return (float)this.heightData[0] * 0.01f;
		}
		return num6 / num5 * 0.01f;
	}

	private void SetVeinCapacity(int newCapacity)
	{
		VeinData[] array = this.veinPool;
		this.veinPool = new VeinData[newCapacity];
		if (array != null)
		{
			Array.Copy(array, this.veinPool, (newCapacity > this.veinCapacity) ? this.veinCapacity : newCapacity);
		}
		this.veinCapacity = newCapacity;
	}

	public int AddVeinData(VeinData vein)
	{
		int num = this.veinCursor;
		this.veinCursor = num + 1;
		vein.id = num;
		if (vein.id == this.veinCapacity)
		{
			this.SetVeinCapacity(this.veinCapacity * 2);
		}
		this.veinPool[vein.id] = vein;
		return vein.id;
	}

	private void SetVegeCapacity(int newCapacity)
	{
		VegeData[] array = this.vegePool;
		this.vegePool = new VegeData[newCapacity];
		if (array != null)
		{
			Array.Copy(array, this.vegePool, (newCapacity > this.vegeCapacity) ? this.vegeCapacity : newCapacity);
		}
		this.vegeCapacity = newCapacity;
	}

	public int AddVegeData(VegeData vege)
	{
		int num = this.vegeCursor;
		this.vegeCursor = num + 1;
		vege.id = num;
		if (vege.id == this.vegeCapacity)
		{
			this.SetVegeCapacity(this.vegeCapacity * 2);
		}
		this.vegePool[vege.id] = vege;
		return vege.id;
	}

	private int trans(float x, int pr)
	{
		int num = (int)((Mathf.Sqrt(x + 0.23f) - 0.4795832f) / 0.6294705f * (float)pr);
		if (num >= pr)
		{
			num = pr - 1;
		}
		return num;
	}

	public int PositionHash(Vector3 v, int corner = 0)
	{
		if (corner == 0)
		{
			corner = ((v.x > 0f) ? 1 : 0) + ((v.y > 0f) ? 2 : 0) + ((v.z > 0f) ? 4 : 0);
		}
		if (v.x < 0f)
		{
			v.x = -v.x;
		}
		if (v.y < 0f)
		{
			v.y = -v.y;
		}
		if (v.z < 0f)
		{
			v.z = -v.z;
		}
		if ((double)v.x < 1E-06 && (double)v.y < 1E-06 && (double)v.z < 1E-06)
		{
			return 0;
		}
		int num;
		int num2;
		int num3;
		if (v.x >= v.y && v.x >= v.z)
		{
			num = 0;
			num2 = this.trans(v.z / v.x, this.indexMapPrecision);
			num3 = this.trans(v.y / v.x, this.indexMapPrecision);
		}
		else if (v.y >= v.x && v.y >= v.z)
		{
			num = 1;
			num2 = this.trans(v.x / v.y, this.indexMapPrecision);
			num3 = this.trans(v.z / v.y, this.indexMapPrecision);
		}
		else
		{
			num = 2;
			num2 = this.trans(v.x / v.z, this.indexMapPrecision);
			num3 = this.trans(v.y / v.z, this.indexMapPrecision);
		}
		return num2 + num3 * this.indexMapPrecision + num * this.indexMapFaceStride + corner * this.indexMapCornerStride;
	}

	public int precision;

	public ushort[] heightData;

	public byte[] modData;

	public ushort[] vegeIds;

	public byte[] biomoData;

	public short[] temprData;

	public Vector3[] vertices;

	public Vector3[] normals;

	public int[] indexMap;

	public int indexMapPrecision;

	public int indexMapDataLength;

	public int indexMapFaceStride;

	public int indexMapCornerStride;

	private static Vector3[] verts200;

	private static Vector3[] verts80;

	private static int[] indexMap200;

	private static int[] indexMap80;

	public VeinData[] veinPool;

	public int veinCursor = 1;

	private int veinCapacity;

	public VegeData[] vegePool;

	public int vegeCursor = 1;

	private int vegeCapacity;

	public static Vector3[] poles = new Vector3[]
	{
		Vector3.right,
		Vector3.left,
		Vector3.up,
		Vector3.down,
		Vector3.forward,
		Vector3.back
	};
}
