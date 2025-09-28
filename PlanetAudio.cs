using System;
using System.Collections.Generic;
using UnityEngine;

public class PlanetAudio
{
	public PlanetAudio(PlanetData _planet)
	{
		this.planet = _planet;
		this.auChunks = null;
	}

	public PlanetData planet { get; private set; }

	public void Init()
	{
		this.auChunks = new AudioContainer[601];
		for (int i = 0; i < 601; i++)
		{
			this.auChunks[i] = new AudioContainer();
		}
		this.nearAudioLogic = new NearAudioLogic();
		this.nearAudioLogic.Init(this.planet);
		this.audioCounts = new int[4096];
	}

	public void Free()
	{
		for (int i = 0; i < 601; i++)
		{
			this.auChunks[i].Free();
			this.auChunks[i] = null;
		}
		this.auChunks = null;
		if (this.nearAudioLogic != null)
		{
			this.nearAudioLogic.Free();
			this.nearAudioLogic = null;
		}
		this.audioCounts = null;
	}

	public int AddAudioData(int _objId, EObjectType _objType, Vector3 _pos, PrefabDesc _pdesc)
	{
		int num = (_pdesc.isSpeaker ? 600 : PlanetAudio.HashAuBlock(_pos));
		if (num < 0)
		{
			return -1;
		}
		int num2 = this.auChunks[num].AddAudioData(_objId, _objType, _pos, _pdesc);
		return (num << 20) | num2;
	}

	public void ChangeAudioSpeakerInfo(int _auId, int _speakerId0, int _speakerId1, int _repeatTimes)
	{
		int num = _auId >> 20;
		_auId &= 1048575;
		this.auChunks[num].audioPool[_auId].speakerId0 = _speakerId0;
		this.auChunks[num].audioPool[_auId].speakerId1 = _speakerId1;
		this.auChunks[num].audioPool[_auId].speakerRepeatTimes = _repeatTimes;
	}

	public void ChangeAudioDataVolume(int auId, float volume)
	{
		int num = auId >> 20;
		auId &= 1048575;
		this.auChunks[num].audioPool[auId].volume = (short)(volume * 10000f);
	}

	public void ChangeAudioDataFalloff(int auId, float start, float end)
	{
		int num = auId >> 20;
		auId &= 1048575;
		this.auChunks[num].audioPool[auId].radius0 = (short)(start * 10f);
		this.auChunks[num].audioPool[auId].radius1 = (short)(end * 10f);
	}

	public void RemoveAudioData(int auId)
	{
		int num = auId >> 20;
		auId &= 1048575;
		this.auChunks[num].RemoveAudioData(auId);
	}

	public AudioData GetAudioData(int auId)
	{
		int num = auId >> 20;
		auId &= 1048575;
		return this.auChunks[num].audioPool[auId];
	}

	public bool GetAudioData(AudioSource ausrc, out AudioData au)
	{
		int num = this.nearAudioLogic.FindAudioId(ausrc);
		if (num <= 0)
		{
			au = default(AudioData);
			return false;
		}
		int num2 = num >> 20;
		num &= 1048575;
		au = this.auChunks[num2].audioPool[num];
		return true;
	}

	public static IntVector3 AuBlockIPos(Vector3 pos)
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

	public static int HashAuBlock(Vector3 pos)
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
		this.nearAudioLogic.Update();
		Array.Clear(this.audioCounts, 0, this.audioCounts.Length);
		if (this.planet.factoryLoaded)
		{
			Dictionary<int, AudioObject> audioObjs = this.nearAudioLogic.audioObjs;
			AnimData[] entityAnimPool = this.planet.factory.entityAnimPool;
			AnimData[] craftAnimPool = this.planet.factory.craftAnimPool;
			AnimData[] enemyAnimPool = this.planet.factory.enemyAnimPool;
			Vector3 position = VFListener.listenerTransform.position;
			this.systemVolume = VFAudio.finalSoundVolume;
			this.combatVolume = VFAudio.finalCombatVolume;
			if (DSPGame.IsCombatCutscene)
			{
				this.systemVolume = 0f;
				this.combatVolume = 0f;
			}
			float num = 0f;
			foreach (KeyValuePair<int, AudioObject> keyValuePair in audioObjs)
			{
				AudioData audioData = this.GetAudioData(keyValuePair.Key);
				AudioSource ausrc = keyValuePair.Value.ausrc;
				float magnitude = (position - audioData.pos).magnitude;
				num += 0.1491f;
				if (num >= 1f)
				{
					num -= 1f;
				}
				EObjectType objType = audioData.objType;
				if (objType == EObjectType.None)
				{
					this.SetEntityAudioRuntimeParams(ausrc, audioData, magnitude, num, entityAnimPool);
				}
				else if (objType == EObjectType.Craft)
				{
					this.SetCraftAudioRuntimeParams(ausrc, audioData, magnitude, num, craftAnimPool);
				}
				else if (objType == EObjectType.Enemy)
				{
					this.SetEnemyAudioRuntimeParams(ausrc, audioData, magnitude, num, enemyAnimPool);
				}
			}
		}
	}

	public void LateUpdate()
	{
		this.RefreshAudios();
	}

	public void GameTick()
	{
		this.nearAudioLogic.GameTick();
	}

	public void RefreshAudios()
	{
		if (!this.isPlanetAudioDirty)
		{
			return;
		}
		if (GameMain.localPlanet == this.planet)
		{
			this.nearAudioLogic.RefreshAudiosOnArrayChange();
		}
		this.isPlanetAudioDirty = false;
	}

	public void SetPlanetAudioDirty()
	{
		this.isPlanetAudioDirty = true;
	}

	public void NotifyObjectRemove(EObjectType objType, int objId)
	{
		this.SetPlanetAudioDirty();
	}

	private void SetEntityAudioRuntimeParams(AudioSource ausrc, AudioData au, float dist, float rand, AnimData[] animPool)
	{
		int logic = au.logic;
		float num = au.GetVolume(dist) * ((logic == 8) ? this.combatVolume : this.systemVolume);
		float num2 = 1f;
		bool flag = num > 0.001f;
		bool flag2 = false;
		if (logic == 1)
		{
			bool flag3 = animPool[au.objId].power > 0.1f && animPool[au.objId].state > 0U;
			bool flag4 = flag && flag3;
			ausrc.loop = true;
			ausrc.clip = AudioData.audioClipById[(int)au.clip0];
			flag4 &= ausrc.clip != null;
			if (flag4)
			{
				this.audioCounts[(int)au.clip0]++;
			}
			if (flag4 && !ausrc.isPlaying)
			{
				if (this.audioCounts[(int)au.clip0] <= 3)
				{
					ausrc.time = rand * ausrc.clip.length;
					ausrc.volume = 0f;
					ausrc.Play();
				}
			}
			else if (!flag4)
			{
				num = 0f;
			}
		}
		else if (logic == 2)
		{
			bool flag5 = animPool[au.objId].power > 0.001f;
			bool flag6 = flag && flag5;
			ausrc.loop = true;
			ausrc.clip = AudioData.audioClipById[(int)au.clip0];
			flag6 &= ausrc.clip != null;
			if (flag6)
			{
				this.audioCounts[(int)au.clip0]++;
			}
			if (flag6 && !ausrc.isPlaying)
			{
				if (this.audioCounts[(int)au.clip0] <= 3)
				{
					ausrc.time = rand * ausrc.clip.length;
					ausrc.volume = 0f;
					ausrc.Play();
				}
			}
			else if (!flag6)
			{
				num = 0f;
			}
		}
		else if (logic == 3)
		{
			bool flag7 = animPool[au.objId].power > 0.001f;
			bool flag8 = flag && flag7;
			PlanetFactory factory = this.nearAudioLogic.planet.factory;
			int num3 = 0;
			if (au.objId > 0)
			{
				int powerGenId = factory.entityPool[au.objId].powerGenId;
				if (powerGenId > 0 && factory.powerSystem.genPool[powerGenId].productId > 0)
				{
					num3 = 1;
				}
			}
			ausrc.loop = true;
			ausrc.clip = AudioData.audioClipById[(int)((num3 == 0) ? au.clip0 : au.clip1)];
			flag8 &= ausrc.clip != null;
			if (flag8)
			{
				this.audioCounts[(int)au.clip0]++;
			}
			float num4 = animPool[au.objId].power;
			if (num4 > 2f)
			{
				num4 = 2f;
			}
			else if (num4 < 0f)
			{
				num4 = 0f;
			}
			num *= num4;
			if (flag8 && !ausrc.isPlaying)
			{
				if (this.audioCounts[(int)au.clip0] <= 3)
				{
					ausrc.time = rand * ausrc.clip.length;
					ausrc.volume = 0f;
					ausrc.Play();
				}
			}
			else if (!flag8)
			{
				num = 0f;
			}
		}
		else if (logic == 4)
		{
			bool flag9 = animPool[au.objId].state > 0U;
			bool flag10 = flag && flag9;
			ausrc.loop = true;
			ausrc.clip = AudioData.audioClipById[(int)au.clip0];
			flag10 &= ausrc.clip != null;
			if (flag10)
			{
				this.audioCounts[(int)au.clip0]++;
			}
			if (flag10 && !ausrc.isPlaying)
			{
				if (this.audioCounts[(int)au.clip0] <= 3)
				{
					ausrc.time = rand * ausrc.clip.length;
					ausrc.volume = 0f;
					ausrc.Play();
				}
			}
			else if (!flag10)
			{
				num = 0f;
			}
		}
		else if (logic == 5)
		{
			bool flag11 = animPool[au.objId].state > 0U;
			bool flag12 = flag && flag11;
			ausrc.loop = true;
			ausrc.clip = AudioData.audioClipById[(int)au.clip0];
			flag12 &= ausrc.clip != null;
			if (flag12)
			{
				this.audioCounts[(int)au.clip0]++;
			}
			if (flag12 && !ausrc.isPlaying)
			{
				if (this.audioCounts[(int)au.clip0] <= 3)
				{
					ausrc.time = rand * ausrc.clip.length;
					ausrc.volume = 0f;
					ausrc.Play();
				}
			}
			else if (!flag12)
			{
				num = 0f;
			}
		}
		else if (logic == 6)
		{
			bool flag13 = animPool[au.objId].power > 0.1f && animPool[au.objId].state > 0U;
			bool flag14 = flag && flag13;
			PlanetFactory factory2 = this.nearAudioLogic.planet.factory;
			int num5 = 0;
			if (au.objId > 0)
			{
				int labId = factory2.entityPool[au.objId].labId;
				if (labId > 0 && factory2.factorySystem.labPool[labId].techId > 0)
				{
					num5 = 1;
				}
			}
			ausrc.loop = true;
			ausrc.clip = AudioData.audioClipById[(int)((num5 == 0) ? au.clip0 : au.clip1)];
			flag14 &= ausrc.clip != null;
			if (flag14)
			{
				this.audioCounts[(int)au.clip0]++;
			}
			if (flag14 && !ausrc.isPlaying)
			{
				if (this.audioCounts[(int)au.clip0] <= 3)
				{
					ausrc.time = rand * ausrc.clip.length;
					ausrc.volume = 0f;
					ausrc.Play();
				}
			}
			else if (!flag14)
			{
				num = 0f;
			}
		}
		else if (logic == 7)
		{
			PlanetFactory factory3 = this.nearAudioLogic.planet.factory;
			int speakerId = factory3.entityPool[au.objId].speakerId;
			if (speakerId != 0)
			{
				num = 0f;
				SpeakerComponent speakerComponent = factory3.digitalSystem.speakerPool[speakerId];
				if (speakerComponent.id == speakerId)
				{
					EntityData[] entityPool = factory3.entityPool;
					int entityId = speakerComponent.entityId;
					MIDIProto midiproto = LDB.MIDIs.Select((int)speakerComponent.MIDIId);
					if (midiproto != null)
					{
						int num6;
						midiproto.GetKeyIndex(speakerComponent.pitch, out num6);
						AudioProto audioProto = LDB.audios[midiproto.Name];
						AudioClip audioClip = audioProto.audioClipGroup[num6];
						bool flag15 = audioProto.Loop && speakerComponent.repeat && Mathf.Abs(audioClip.length - speakerComponent.length) < 0.0167f;
						float magnitude = VFListener.listenerTransform.position.magnitude;
						float num7 = this.planet.ionHeight * 0.5f + this.planet.realRadius + 0.2f;
						float num8 = this.planet.ionHeight + 10f + this.planet.realRadius + 0.2f;
						float heightVolumeFactor = this.GetHeightVolumeFactor(magnitude, num7, num8, au.falloff);
						num2 = speakerComponent.speed;
						num = au.GetVolume(dist) * this.systemVolume * speakerComponent.volumeFade * (float)speakerComponent.volume * 0.01f * speakerComponent.powerRatio * heightVolumeFactor;
						if (speakerComponent.oneShotAudioId != au.speakerId1)
						{
							this.ChangeAudioSpeakerInfo(this.nearAudioLogic.FindAudioId(ausrc), au.speakerId0, speakerComponent.oneShotAudioId, au.speakerRepeatTimes);
							VFAudio vfaudio = VFAudio.Create(midiproto.Name, AudioPool.instance.transform, au.pos, false, 0, num6, ((long)speakerComponent.oneShotAudioId << 32) + (long)speakerComponent.entityId);
							vfaudio.pitchOverride = speakerComponent.speed;
							vfaudio.volumeMultiplier = (float)speakerComponent.volume * 0.01f * speakerComponent.powerRatio;
							vfaudio.fadeInDuration = speakerComponent.fadeInDuration;
							vfaudio.fadeOutDuration = speakerComponent.fadeOutDuration;
							vfaudio.lengthOverride = ((audioClip.length - speakerComponent.fadeOutDuration < 0f) ? 0f : (audioClip.length - speakerComponent.fadeOutDuration));
							vfaudio.Play();
						}
						if (speakerComponent.playing)
						{
							if (speakerComponent.audioId != au.speakerId0)
							{
								this.ChangeAudioSpeakerInfo(this.nearAudioLogic.FindAudioId(ausrc), speakerComponent.audioId, au.speakerId1, speakerComponent.repeatTimes);
								if (ausrc.isPlaying)
								{
									AudioObject audioObject = this.nearAudioLogic.FindAudioObject(ausrc);
									AudioDestoryTimer.Create(audioObject.ausrc, speakerComponent.fadeOutDuration);
									audioObject.ausrc = AudioPool.TakeAudio(au);
									ausrc = audioObject.ausrc;
								}
								ausrc.clip = audioClip;
								ausrc.loop = flag15;
								ausrc.time = 0f;
								ausrc.volume = num;
								ausrc.pitch = speakerComponent.speed;
								ausrc.Play();
							}
							else if (speakerComponent.repeatTimes != au.speakerRepeatTimes && Mathf.Abs(audioClip.length - speakerComponent.length) >= 0.0167f)
							{
								this.ChangeAudioSpeakerInfo(this.nearAudioLogic.FindAudioId(ausrc), speakerComponent.audioId, au.speakerId1, speakerComponent.repeatTimes);
								if (ausrc.isPlaying)
								{
									AudioObject audioObject2 = this.nearAudioLogic.FindAudioObject(ausrc);
									AudioDestoryTimer.Create(audioObject2.ausrc, speakerComponent.fadeOutDuration);
									audioObject2.ausrc = AudioPool.TakeAudio(au);
									ausrc = audioObject2.ausrc;
								}
								ausrc.clip = audioClip;
								ausrc.loop = flag15;
								ausrc.time = 0f;
								ausrc.volume = num;
								ausrc.pitch = speakerComponent.speed;
								ausrc.Play();
							}
							else if (!ausrc.isPlaying && flag15)
							{
								ausrc.clip = audioClip;
								ausrc.loop = flag15;
								ausrc.time = 0f;
								ausrc.volume = num;
								ausrc.pitch = speakerComponent.speed;
								ausrc.Play();
							}
						}
						else if (ausrc.isPlaying)
						{
							AudioObject audioObject3 = this.nearAudioLogic.FindAudioObject(ausrc);
							AudioDestoryTimer.Create(audioObject3.ausrc, speakerComponent.fadeOutDuration);
							audioObject3.ausrc = AudioPool.TakeAudio(au);
						}
					}
				}
			}
		}
		else if (logic == 8)
		{
			bool flag16 = animPool[au.objId].state >= 3U && animPool[au.objId].state % 10U > 0U;
			bool flag17 = flag16 && flag;
			flag2 = flag16;
			if (flag17)
			{
				PlanetFactory factory4 = this.nearAudioLogic.planet.factory;
				int num9 = 0;
				float num10 = 0f;
				bool flag18 = false;
				if (au.objId > 0)
				{
					int turretId = factory4.entityPool[au.objId].turretId;
					if (turretId > 0 && factory4.defenseSystem.turrets.buffer[turretId].id == turretId)
					{
						PrefabDesc prefabDesc = PlanetFactory.PrefabDescByModelIndex[(int)factory4.entityPool[au.objId].modelIndex];
						if (animPool[au.objId].time < 10f)
						{
							float num11 = (float)prefabDesc.turretRoundInterval / (float)prefabDesc.turretROF / 60f;
							num10 = 2.6f + animPool[au.objId].time / 10f * num11;
							num9 = 1;
						}
						else
						{
							num10 = 3f;
							num9 = 1;
						}
						if (animPool[au.objId].time < 1f)
						{
							flag18 = true;
						}
					}
				}
				if (num9 == 1)
				{
					ausrc.clip = AudioData.audioClipById[(int)au.clip1];
					ausrc.loop = true;
					this.audioCounts[(int)au.clip1]++;
					if (!ausrc.isPlaying)
					{
						if (this.audioCounts[(int)au.clip1] <= 4)
						{
							ausrc.time = num10;
							ausrc.volume = 0f;
							ausrc.Play();
						}
					}
					else if (flag18 && Mathf.Abs(ausrc.time - num10) > 0.8f)
					{
						ausrc.time = num10;
					}
				}
				else
				{
					num = 0f;
				}
			}
			else
			{
				num = 0f;
			}
		}
		else if (logic == 9)
		{
			bool flag19 = animPool[au.objId].power % 5f > 0.1f && animPool[au.objId].state % 100U > 0U;
			bool flag20 = flag && flag19;
			ausrc.loop = true;
			ausrc.clip = AudioData.audioClipById[(int)au.clip0];
			flag20 &= ausrc.clip != null;
			if (flag20)
			{
				this.audioCounts[(int)au.clip0]++;
			}
			if (flag20 && !ausrc.isPlaying)
			{
				if (this.audioCounts[(int)au.clip0] <= 3)
				{
					ausrc.time = rand * ausrc.clip.length;
					ausrc.volume = 0f;
					ausrc.Play();
				}
			}
			else if (!flag20)
			{
				num = 0f;
			}
		}
		else if (logic == 11)
		{
			bool flag21 = animPool[au.objId].power > 0.1f && animPool[au.objId].state > 0U;
			bool flag22 = flag && flag21;
			ausrc.loop = true;
			ausrc.clip = AudioData.audioClipById[(int)au.clip0];
			flag22 &= ausrc.clip != null;
			if (flag22)
			{
				this.audioCounts[(int)au.clip0]++;
			}
			if (flag22 && !ausrc.isPlaying)
			{
				if (this.audioCounts[(int)au.clip0] <= 3)
				{
					ausrc.time = (float)Maths.Repeat(GlobalObject.timeSinceStart, (double)ausrc.clip.length);
					ausrc.volume = 0f;
					ausrc.Play();
				}
			}
			else if (!flag22)
			{
				num = 0f;
			}
		}
		else if (logic == 12)
		{
			bool flag23 = animPool[au.objId].power > 0.001f;
			bool flag24 = flag && flag23;
			ausrc.loop = true;
			ausrc.clip = AudioData.audioClipById[(int)au.clip0];
			flag24 &= ausrc.clip != null;
			if (flag24)
			{
				this.audioCounts[(int)au.clip0]++;
			}
			if (flag24 && !ausrc.isPlaying)
			{
				if (this.audioCounts[(int)au.clip0] <= 3)
				{
					ausrc.time = (float)Maths.Repeat(GlobalObject.timeSinceStart, (double)ausrc.clip.length);
					ausrc.volume = 0f;
					ausrc.pitch = 1.2f;
					ausrc.Play();
				}
			}
			else if (!flag24)
			{
				num = 0f;
			}
		}
		if (logic == 7)
		{
			ausrc.volume = Lerp.Tween(ausrc.volume, num, 30f);
		}
		else if (logic == 8)
		{
			float num12 = Time.unscaledDeltaTime * (this.combatVolume * 0.95f + 0.05f);
			float unscaledDeltaTime = Time.unscaledDeltaTime;
			float num13 = num * 2f;
			float num14 = ausrc.volume;
			float num15 = ausrc.pitch / 1.2f;
			if (num14 < num13)
			{
				num14 += num12 * 4f;
				if (num14 > num13)
				{
					num14 = num13;
				}
				num15 += unscaledDeltaTime * 6f;
				if (num14 > 1f)
				{
					num14 = 1f;
				}
				if (num15 > 1f)
				{
					num15 = 1f;
				}
			}
			else if (num14 > num13)
			{
				num14 -= num12;
				if (num14 < num13)
				{
					num14 = num13;
				}
				if (!flag2)
				{
					num15 -= unscaledDeltaTime * 0.6f;
				}
				if (num14 < 0f)
				{
					num14 = 0f;
				}
				if (num15 < 0f)
				{
					num15 = 0f;
				}
			}
			ausrc.volume = num14;
			num2 = num15 * 1.2f;
		}
		else
		{
			ausrc.volume = Lerp.Tween(ausrc.volume, num, 20f);
		}
		if (ausrc.volume < 0.001f)
		{
			if (ausrc.isPlaying && logic != 7)
			{
				ausrc.Stop();
			}
			if (logic == 8)
			{
				ausrc.pitch = 1f;
			}
		}
		ausrc.pitch = num2;
	}

	private void SetCraftAudioRuntimeParams(AudioSource ausrc, AudioData au, float dist, float rand, AnimData[] animPool)
	{
	}

	private void SetEnemyAudioRuntimeParams(AudioSource ausrc, AudioData au, float dist, float rand, AnimData[] animPool)
	{
	}

	public float GetHeightVolumeFactor(float height, float startHeight, float endHeight, float falloff)
	{
		float num = (endHeight - height) / (endHeight - startHeight);
		if (num > 1f)
		{
			return 1f;
		}
		if (num < 0f)
		{
			return 0f;
		}
		return Mathf.Pow(num, falloff);
	}

	public NearAudioLogic nearAudioLogic;

	public AudioContainer[] auChunks;

	public const int kAuBlockPerAxis = 10;

	public const int kAuBlockPerFace = 100;

	public const int kAuBlockCount = 600;

	public const int kSpeakerHash = 600;

	public const int kMaxSpecialHashCount = 1;

	public const int kAuHashLength = 601;

	private float systemVolume = 1f;

	private float combatVolume = 1f;

	public bool isPlanetAudioDirty;

	private const int kAudioIdMax = 4096;

	private int[] audioCounts;
}
