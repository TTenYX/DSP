using System;
using UnityEngine;

public class PlanetEnvironment : MonoBehaviour
{
	private void Start()
	{
		this.ambientColor0 = Color.black;
		this.ambientColor1 = Color.black;
		this.ambientColor2 = Color.black;
		this.waterAmbientColor0 = Color.black;
		this.waterAmbientColor1 = Color.black;
		this.waterAmbientColor2 = Color.black;
		GameMain.onGameEnded += this.OnGameEnded;
	}

	private void OnDestroy()
	{
		GameMain.onGameEnded -= this.OnGameEnded;
	}

	private void OnGameEnded()
	{
		this.initColors = true;
	}

	private void LateUpdate()
	{
		DeepProfiler.BeginSample(DPEntry.Renderer, -1, 61L);
		if (!this.debugMode)
		{
			float num = 0.01f;
			GameCamera.instance.camLight.enabled = FactoryModel.whiteMode0;
			GameData data = GameMain.data;
			Cubemap[] array = ((GameMain.universeSimulator == null) ? null : GameMain.universeSimulator.reflectionTexs);
			Quaternion quaternion = ((data == null) ? Quaternion.identity : data.relativeRot);
			if (GameMain.isRunning && this.initColors)
			{
				num = 1f;
				this.initColors = false;
			}
			if (GameMain.localPlanet != null && GameMain.localPlanet.ambientDesc != null)
			{
				AmbientDesc ambientDesc = GameMain.localPlanet.ambientDesc;
				this.ambientColor0 = Color.Lerp(this.ambientColor0, ambientDesc.ambientColor0, num);
				this.ambientColor1 = Color.Lerp(this.ambientColor1, ambientDesc.ambientColor1, num);
				this.ambientColor2 = Color.Lerp(this.ambientColor2, ambientDesc.ambientColor2, num);
				this.waterAmbientColor0 = Color.Lerp(this.waterAmbientColor0, ambientDesc.waterAmbientColor0, num);
				this.waterAmbientColor1 = Color.Lerp(this.waterAmbientColor1, ambientDesc.waterAmbientColor1, num);
				this.waterAmbientColor2 = Color.Lerp(this.waterAmbientColor2, ambientDesc.waterAmbientColor2, num);
				this.biomoColor0 = ambientDesc.biomoColor0;
				this.biomoColor1 = ambientDesc.biomoColor1;
				this.biomoColor2 = ambientDesc.biomoColor2;
				Shader.SetGlobalTexture("_Global_PGI", ambientDesc.reflectionMap);
				if (array != null && array.Length != 0)
				{
					Shader.SetGlobalTexture("_Global_UGI", array[0]);
				}
				Shader.SetGlobalVector("_Global_UGI_Rotation", quaternion.ConvertToVec4());
				Shader.SetGlobalColor("_Global_GroundScreenColor", GameMain.localPlanet.groundScreenColor);
				this.themeCustomColor0 = ambientDesc.customColor0;
				this.themeCustomColor1 = ambientDesc.customColor1;
				this.themeCustomColor2 = ambientDesc.customColor2;
				this.themeCustomColor3 = ambientDesc.customColor3;
			}
			else
			{
				this.ambientColor0 = Color.Lerp(this.ambientColor0, Color.black, num);
				this.ambientColor1 = Color.Lerp(this.ambientColor1, Color.black, num);
				this.ambientColor2 = Color.Lerp(this.ambientColor2, Color.black, num);
				this.waterAmbientColor0 = Color.Lerp(this.waterAmbientColor0, this.waterAmbientColor0def, num);
				this.waterAmbientColor1 = Color.Lerp(this.waterAmbientColor1, this.waterAmbientColor1def, num);
				this.waterAmbientColor2 = Color.Lerp(this.waterAmbientColor2, this.waterAmbientColor2def, num);
				this.biomoColor0 = new Color(1f, 1f, 1f, 0f);
				this.biomoColor1 = new Color(1f, 1f, 1f, 0f);
				this.biomoColor2 = new Color(1f, 1f, 1f, 0f);
				Shader.SetGlobalTexture("_Global_PGI", null);
				if (array != null && array.Length != 0)
				{
					Shader.SetGlobalTexture("_Global_UGI", array[0]);
				}
				Shader.SetGlobalVector("_Global_UGI_Rotation", quaternion.ConvertToVec4());
				Shader.SetGlobalColor("_Global_GroundScreenColor", Color.black);
				this.themeCustomColor0 = new Color(1f, 1f, 1f, 1f);
				this.themeCustomColor1 = new Color(0f, 0f, 0f, 1f);
				this.themeCustomColor2 = new Color(1f, 1f, 1f, 1f);
				this.themeCustomColor3 = new Color(0f, 0f, 0f, 1f);
			}
		}
		float num2 = 1f;
		this.useAmbientColor = 0.3f;
		if (GameMain.localPlanet != null)
		{
			float num3 = GameCamera.main.transform.position.magnitude - GameMain.localPlanet.realRadius;
			this.useAmbientColor = Mathf.Clamp01(Mathf.Max(0f, (200f - num3) / 150f) + 0.4f);
			num2 = this.useAmbientColor;
			Shader.SetGlobalTexture("_Global_LocalPlanetHeightmap", GameMain.localPlanet.heightmap);
		}
		this.useAmbientColor = 1f;
		if (!FactoryModel.whiteMode0)
		{
			Shader.SetGlobalColor("_Global_AmbientColor0", Color.Lerp(Color.black, this.ambientColor0, this.useAmbientColor));
			Shader.SetGlobalColor("_Global_AmbientColor1", Color.Lerp(Color.black, this.ambientColor1, this.useAmbientColor));
			Shader.SetGlobalColor("_Global_AmbientColor2", Color.Lerp(Color.black, this.ambientColor2, this.useAmbientColor * num2));
			Shader.SetGlobalColor("_Global_WaterAmbientColor0", this.waterAmbientColor0 * this.useAmbientColor);
			Shader.SetGlobalColor("_Global_WaterAmbientColor1", this.waterAmbientColor1 * this.useAmbientColor);
			Shader.SetGlobalColor("_Global_WaterAmbientColor2", this.waterAmbientColor2 * this.useAmbientColor * num2);
			Shader.SetGlobalColor("_Global_Biomo_Color0", this.biomoColor0);
			Shader.SetGlobalColor("_Global_Biomo_Color1", this.biomoColor1);
			Shader.SetGlobalColor("_Global_Biomo_Color2", this.biomoColor2);
			Shader.SetGlobalFloat("_Global_Planet_Radius", (GameMain.localPlanet != null) ? GameMain.localPlanet.realRadius : 200f);
			Shader.SetGlobalColor("_Global_ThemeCustomColor0", this.themeCustomColor0);
			Shader.SetGlobalColor("_Global_ThemeCustomColor1", this.themeCustomColor1);
			Shader.SetGlobalColor("_Global_ThemeCustomColor2", this.themeCustomColor2);
			Shader.SetGlobalColor("_Global_ThemeCustomColor3", this.themeCustomColor3);
		}
		else
		{
			Shader.SetGlobalColor("_Global_AmbientColor0", new Color(0.2f, 0.2f, 0.2f));
			Shader.SetGlobalColor("_Global_AmbientColor1", new Color(0.2f, 0.2f, 0.2f));
			Shader.SetGlobalColor("_Global_AmbientColor2", new Color(0.2f, 0.2f, 0.2f));
			Shader.SetGlobalColor("_Global_WaterAmbientColor0", new Color(0.2f, 0.2f, 0.2f));
			Shader.SetGlobalColor("_Global_WaterAmbientColor1", new Color(0.2f, 0.2f, 0.2f));
			Shader.SetGlobalColor("_Global_WaterAmbientColor2", new Color(0.2f, 0.2f, 0.2f));
			Shader.SetGlobalColor("_Global_Biomo_Color0", new Color(0.7f, 0.7f, 0.7f));
			Shader.SetGlobalColor("_Global_Biomo_Color1", new Color(0.7f, 0.7f, 0.7f));
			Shader.SetGlobalColor("_Global_Biomo_Color2", new Color(0.7f, 0.7f, 0.7f));
			Shader.SetGlobalFloat("_Global_Planet_Radius", (GameMain.localPlanet != null) ? GameMain.localPlanet.realRadius : 200f);
			Shader.SetGlobalColor("_Global_ThemeCustomColor0", new Color(1f, 1f, 1f, 1f));
			Shader.SetGlobalColor("_Global_ThemeCustomColor1", new Color(0f, 0f, 0f, 1f));
			Shader.SetGlobalColor("_Global_ThemeCustomColor2", new Color(1f, 1f, 1f, 1f));
			Shader.SetGlobalColor("_Global_ThemeCustomColor3", new Color(0f, 0f, 0f, 1f));
		}
		DeepProfiler.EndSample(-1, -2L);
	}

	public Color ambientColor0 = Color.black;

	public Color ambientColor1 = Color.black;

	public Color ambientColor2 = Color.black;

	public Color waterAmbientColor0 = Color.black;

	public Color waterAmbientColor1 = Color.black;

	public Color waterAmbientColor2 = Color.black;

	public Color biomoColor0 = Color.black;

	public Color biomoColor1 = Color.black;

	public Color biomoColor2 = Color.black;

	public Color themeCustomColor0 = Color.white;

	public Color themeCustomColor1 = Color.black;

	public Color themeCustomColor2 = Color.white;

	public Color themeCustomColor3 = Color.black;

	public float useAmbientColor;

	public bool debugMode;

	public Color waterAmbientColor0def = Color.black;

	public Color waterAmbientColor1def = Color.black;

	public Color waterAmbientColor2def = Color.black;

	private bool initColors = true;
}
