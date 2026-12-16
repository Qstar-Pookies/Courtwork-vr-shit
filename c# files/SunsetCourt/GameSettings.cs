// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public static class GameSettings // TypeDefIndex: 2663
{
	// Fields
	private const string K = "Courtwork.Set.";
	private static float uiVolume; // 0x0
	private static int haptics; // 0x4
	private static int reduceMotion; // 0x8
	private static int menuSize; // 0xC
	private static int graphics; // 0x10
	private static int frameRate; // 0x14
	[CompilerGenerated]
	private static Action Changed; // 0x18
	private static float sfxVolume; // 0x20
	private static float ambVolume; // 0x24
	private static float musicVolume; // 0x28
	private static int lineWarning; // 0x2C
	private static int cartoonOutlines; // 0x30
	public static readonly string[] MenuSizeNames; // 0x38
	public static readonly string[] GraphicsNames; // 0x40
	public static readonly string[] FrameRateNames; // 0x48

	// Properties
	public static float UiVolume { get; set; }
	public static float SfxVolume { get; set; }
	public static float MusicVolume { get; set; }
	public static float AmbienceVolume { get; set; }
	public static bool Haptics { get; set; }
	public static bool LineWarning { get; set; }
	public static bool CartoonOutlines { get; set; }
	public static bool ReduceMotion { get; set; }
	public static int MenuSize { get; set; }
	public static float MenuScale { get; }
	public static int Graphics { get; set; }
	public static int FrameRate { get; set; }

	// Methods

	[CompilerGenerated]
	public static void add_Changed(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Delegate_o *pSVar3;
		MethodInfo *extraout_x1;
		System_Delegate_o *a;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;

		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GameSettings_TypeInfo,method);
		}
		a = *(System_Delegate_o **)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[1].offset;
		do {
			pSVar2 = System_Delegate.Combine(a,value);
			if ((pSVar2 != null) && (pSVar2.klass != System_Action_TypeInfo)) {
				FUN_026156ac(pSVar2);
			}
			pIVar4 = SunsetCourt_GameSettings_TypeInfo.interfaceOffsets;
			pSVar3 = func_0x02708750(a,pSVar2,&pIVar4[1].offset);
			DataMemoryBarrier(2,3);
			pSVar2 = a;
			if (pSVar3 != a) {
				pSVar2 = pSVar3;
			}
			func_0x026166d0(&pIVar4[1].offset);
			bVar1 = pSVar2 != a;
			a = pSVar2;
		} while (bVar1);
		return;
	}

	[CompilerGenerated]
	public static void remove_Changed(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Delegate_o *pSVar3;
		MethodInfo *extraout_x1;
		System_Delegate_o *source;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;

		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GameSettings_TypeInfo,method);
		}
		source = *(System_Delegate_o **)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[1].offset;
		do {
			pSVar2 = System_Delegate.Remove(source,value);
			if ((pSVar2 != null) && (pSVar2.klass != System_Action_TypeInfo)) {
				FUN_026156ac(pSVar2);
			}
			pIVar4 = SunsetCourt_GameSettings_TypeInfo.interfaceOffsets;
			pSVar3 = func_0x02708750(source,pSVar2,&pIVar4[1].offset);
			DataMemoryBarrier(2,3);
			pSVar2 = source;
			if (pSVar3 != source) {
				pSVar2 = pSVar3;
			}
			func_0x026166d0(&pIVar4[1].offset);
			bVar1 = pSVar2 != source;
			source = pSVar2;
		} while (bVar1);
		return;
	}

	private static void Save()
	{
		long lVar1;

		UnityEngine_PlayerPrefs.Save();
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		lVar1 = *(long *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[1].offset;
		if (lVar1 != 0) {
			(**(code **)(lVar1 + 0x18))(*(undefined8 *)(lVar1 + 0x40),*(undefined8 *)(lVar1 + 0x28));
			return;
		}
		return;
	}

	public static float get_UiVolume()
	{
		float fVar1;
		float fVar2;

		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar1 = *(float *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets.interfaceType;
		if (fVar1 < 0.0) {
			fVar2 = UnityEngine_PlayerPrefs.GetFloat("Courtwork.Set.UiVolume",0.8);
			fVar1 = 0.0;
			if ((0.0 <= fVar2) && (fVar1 = fVar2, 1.0 < fVar2)) {
				fVar1 = 1.0;
			}
			*(float *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets.interfaceType = fVar1;
			fVar1 = *(float *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets.interfaceType;
		}
		return fVar1;
	}

	public static void set_UiVolume(float value)
	{
		SunsetCourt_GameSettings_c *method_00;
		long lVar1;
		float fVar2;
		double dVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		double dStack_18;

		fVar7 = value * 20.0;
		dVar3 = (double)func_0x05c33aa0((double)fVar7,&dStack_18);
		if (0.0 <= fVar7) {
			if (dVar3 != 0.5) {
				fVar7 = (float)(int)(fVar7 + 0.5);
				goto LAB_029773d8;
			}
			fVar5 = 1.0;
		}
		else {
			if (dVar3 != -0.5) {
				fVar7 = (float)(int)(fVar7 + -0.5);
				goto LAB_029773d8;
			}
			fVar5 = -1.0;
		}
		fVar7 = (float)dStack_18;
		if (((long)dStack_18 & 1U) != 0) {
			fVar7 = (float)dStack_18 + fVar5;
		}
		LAB_029773d8:
		fVar7 = fVar7 / 20.0;
		fVar5 = 0.0;
		if ((0.0 <= fVar7) && (fVar5 = fVar7, 1.0 < fVar7)) {
			fVar5 = 1.0;
		}
		method_00 = SunsetCourt_GameSettings_TypeInfo;
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		fVar2 = SunsetCourt_GameSettings.get_UiVolume(method_00);
		fVar7 = ABS(fVar5);
		if (ABS(fVar5) <= ABS(fVar2)) {
			fVar7 = ABS(fVar2);
		}
		fVar6 = *(float *)((long)&UnityEngine_Mathf_TypeInfo.interfaceOffsets.interfaceType + 4);
		fVar4 = fVar7 * 1e-06;
		if (fVar7 * 1e-06 <= fVar6) {
			fVar4 = fVar6;
		}
		if (ABS(fVar2 - fVar5) < fVar4) {
			return;
		}
		*(float *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets.interfaceType = fVar5;
		UnityEngine_PlayerPrefs.SetFloat("Courtwork.Set.UiVolume",fVar5);
		UnityEngine_PlayerPrefs.Save();
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		lVar1 = *(long *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[1].offset;
		if (lVar1 != 0) {
			(**(code **)(lVar1 + 0x18))(*(undefined8 *)(lVar1 + 0x40),*(undefined8 *)(lVar1 + 0x28));
			return;
		}
		return;
	}

	public static float get_SfxVolume()
	{
		SunsetCourt_GameSettings_c *pSVar1;
		SunsetCourt_Sfx_c *pSVar2;
		float fVar3;
		float fVar4;

		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar3 = *(float *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[2].interfaceType;
		if (fVar3 < 0.0) {
			fVar4 = UnityEngine_PlayerPrefs.GetFloat("Courtwork.Set.SfxVolume",1.0);
			pSVar2 = SunsetCourt_Sfx_TypeInfo;
			pSVar1 = SunsetCourt_GameSettings_TypeInfo;
			fVar3 = 0.0;
			if ((0.0 <= fVar4) && (fVar3 = fVar4, 1.0 < fVar4)) {
				fVar3 = 1.0;
			}
			*(float *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[2].interfaceType = fVar3;
			fVar3 = *(float *)&pSVar1.interfaceOffsets[2].interfaceType;
			if (*(int *)&pSVar2.field_0xdc == 0) {
				func_0x02615088();
			}
			SunsetCourt_Sfx.set_MasterVolume(fVar3);
			fVar3 = *(float *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[2].interfaceType;
		}
		return fVar3;
	}

	public static void set_SfxVolume(float value)
	{
		float fVar1;
		SunsetCourt_Sfx_c *pSVar2;
		SunsetCourt_GameSettings_c *method_00;
		long lVar3;
		float fVar4;
		double dVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		double dStack_18;

		fVar8 = value * 20.0;
		dVar5 = (double)func_0x05c33aa0((double)fVar8,&dStack_18);
		if (0.0 <= fVar8) {
			if (dVar5 != 0.5) {
				fVar8 = (float)(int)(fVar8 + 0.5);
				goto LAB_02977658;
			}
			fVar6 = 1.0;
		}
		else {
			if (dVar5 != -0.5) {
				fVar8 = (float)(int)(fVar8 + -0.5);
				goto LAB_02977658;
			}
			fVar6 = -1.0;
		}
		fVar8 = (float)dStack_18;
		if (((long)dStack_18 & 1U) != 0) {
			fVar8 = (float)dStack_18 + fVar6;
		}
		LAB_02977658:
		fVar8 = fVar8 / 20.0;
		fVar6 = 0.0;
		if ((0.0 <= fVar8) && (fVar6 = fVar8, 1.0 < fVar8)) {
			fVar6 = 1.0;
		}
		method_00 = SunsetCourt_GameSettings_TypeInfo;
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		fVar4 = SunsetCourt_GameSettings.get_SfxVolume(method_00);
		pSVar2 = SunsetCourt_Sfx_TypeInfo;
		fVar8 = ABS(fVar6);
		if (ABS(fVar6) <= ABS(fVar4)) {
			fVar8 = ABS(fVar4);
		}
		fVar7 = *(float *)((long)&UnityEngine_Mathf_TypeInfo.interfaceOffsets.interfaceType + 4);
		fVar1 = fVar8 * 1e-06;
		if (fVar8 * 1e-06 <= fVar7) {
			fVar1 = fVar7;
		}
		if (ABS(fVar4 - fVar6) < fVar1) {
			return;
		}
		*(float *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[2].interfaceType = fVar6;
		if (*(int *)&pSVar2.field_0xdc == 0) {
			func_0x02615088();
		}
		SunsetCourt_Sfx.set_MasterVolume(fVar6);
		UnityEngine_PlayerPrefs.SetFloat("Courtwork.Set.SfxVolume",fVar6);
		UnityEngine_PlayerPrefs.Save();
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		lVar3 = *(long *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[1].offset;
		if (lVar3 != 0) {
			(**(code **)(lVar3 + 0x18))(*(undefined8 *)(lVar3 + 0x40),*(undefined8 *)(lVar3 + 0x28));
			return;
		}
		return;
	}

	public static float get_MusicVolume()
	{
		SunsetCourt_GameSettings_c *pSVar1;
		float fVar2;
		float fVar3;

		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar2 = (float)SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[2].offset;
		if (fVar2 < 0.0) {
			fVar3 = UnityEngine_PlayerPrefs.GetFloat("Courtwork.Set.MusicVolume",0.5);
			pSVar1 = SunsetCourt_GameSettings_TypeInfo;
			fVar2 = 0.0;
			if ((0.0 <= fVar3) && (fVar2 = fVar3, 1.0 < fVar3)) {
				fVar2 = 1.0;
			}
			SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[2].offset = (int)fVar2;
			fVar2 = (float)pSVar1.interfaceOffsets[2].offset;
		}
		return fVar2;
	}

	public static void set_MusicVolume(float value)
	{
		System_String_o *key;
		SunsetCourt_GameSettings_c *method_00;
		long lVar1;
		float fVar2;
		double dVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		double dStack_18;

		fVar7 = value * 20.0;
		dVar3 = (double)func_0x05c33aa0((double)fVar7,&dStack_18);
		if (0.0 <= fVar7) {
			if (dVar3 != 0.5) {
				fVar7 = (float)(int)(fVar7 + 0.5);
				goto LAB_029778ac;
			}
			fVar5 = 1.0;
		}
		else {
			if (dVar3 != -0.5) {
				fVar7 = (float)(int)(fVar7 + -0.5);
				goto LAB_029778ac;
			}
			fVar5 = -1.0;
		}
		fVar7 = (float)dStack_18;
		if (((long)dStack_18 & 1U) != 0) {
			fVar7 = (float)dStack_18 + fVar5;
		}
		LAB_029778ac:
		fVar7 = fVar7 / 20.0;
		fVar5 = 0.0;
		if ((0.0 <= fVar7) && (fVar5 = fVar7, 1.0 < fVar7)) {
			fVar5 = 1.0;
		}
		method_00 = SunsetCourt_GameSettings_TypeInfo;
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		fVar2 = SunsetCourt_GameSettings.get_MusicVolume(method_00);
		key = "Courtwork.Set.MusicVolume";
		fVar7 = ABS(fVar5);
		if (ABS(fVar5) <= ABS(fVar2)) {
			fVar7 = ABS(fVar2);
		}
		fVar6 = *(float *)((long)&UnityEngine_Mathf_TypeInfo.interfaceOffsets.interfaceType + 4);
		fVar4 = fVar7 * 1e-06;
		if (fVar7 * 1e-06 <= fVar6) {
			fVar4 = fVar6;
		}
		if (ABS(fVar2 - fVar5) < fVar4) {
			return;
		}
		SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[2].offset = (int)fVar5;
		UnityEngine_PlayerPrefs.SetFloat(key,fVar5);
		UnityEngine_PlayerPrefs.Save();
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		lVar1 = *(long *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[1].offset;
		if (lVar1 != 0) {
			(**(code **)(lVar1 + 0x18))(*(undefined8 *)(lVar1 + 0x40),*(undefined8 *)(lVar1 + 0x28));
			return;
		}
		return;
	}

	public static float get_AmbienceVolume()
	{
		SunsetCourt_GameSettings_c *pSVar1;
		float fVar2;
		float fVar3;

		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar2 = *(float *)((long)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[2].interfaceType + 4);
		if (fVar2 < 0.0) {
			fVar3 = UnityEngine_PlayerPrefs.GetFloat("Courtwork.Set.AmbVolume",1.0);
			pSVar1 = SunsetCourt_GameSettings_TypeInfo;
			fVar2 = 0.0;
			if ((0.0 <= fVar3) && (fVar2 = fVar3, 1.0 < fVar3)) {
				fVar2 = 1.0;
			}
			*(float *)((long)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[2].interfaceType + 4) = fVar2;
			fVar2 = *(float *)((long)&pSVar1.interfaceOffsets[2].interfaceType + 4);
		}
		return fVar2;
	}

	public static void set_AmbienceVolume(float value)
	{
		System_String_o *key;
		SunsetCourt_GameSettings_c *method_00;
		long lVar1;
		float fVar2;
		double dVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		double dStack_18;

		fVar7 = value * 20.0;
		dVar3 = (double)func_0x05c33aa0((double)fVar7,&dStack_18);
		if (0.0 <= fVar7) {
			if (dVar3 != 0.5) {
				fVar7 = (float)(int)(fVar7 + 0.5);
				goto LAB_02977ae4;
			}
			fVar5 = 1.0;
		}
		else {
			if (dVar3 != -0.5) {
				fVar7 = (float)(int)(fVar7 + -0.5);
				goto LAB_02977ae4;
			}
			fVar5 = -1.0;
		}
		fVar7 = (float)dStack_18;
		if (((long)dStack_18 & 1U) != 0) {
			fVar7 = (float)dStack_18 + fVar5;
		}
		LAB_02977ae4:
		fVar7 = fVar7 / 20.0;
		fVar5 = 0.0;
		if ((0.0 <= fVar7) && (fVar5 = fVar7, 1.0 < fVar7)) {
			fVar5 = 1.0;
		}
		method_00 = SunsetCourt_GameSettings_TypeInfo;
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		fVar2 = SunsetCourt_GameSettings.get_AmbienceVolume(method_00);
		key = "Courtwork.Set.AmbVolume";
		fVar7 = ABS(fVar5);
		if (ABS(fVar5) <= ABS(fVar2)) {
			fVar7 = ABS(fVar2);
		}
		fVar6 = *(float *)((long)&UnityEngine_Mathf_TypeInfo.interfaceOffsets.interfaceType + 4);
		fVar4 = fVar7 * 1e-06;
		if (fVar7 * 1e-06 <= fVar6) {
			fVar4 = fVar6;
		}
		if (ABS(fVar2 - fVar5) < fVar4) {
			return;
		}
		*(float *)((long)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[2].interfaceType + 4) = fVar5;
		UnityEngine_PlayerPrefs.SetFloat(key,fVar5);
		UnityEngine_PlayerPrefs.Save();
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		lVar1 = *(long *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[1].offset;
		if (lVar1 != 0) {
			(**(code **)(lVar1 + 0x18))(*(undefined8 *)(lVar1 + 0x40),*(undefined8 *)(lVar1 + 0x28));
			return;
		}
		return;
	}

	public static bool get_Haptics()
	{
		int iVar1;

		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar1 = *(int *)((long)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets.interfaceType + 4);
		if (iVar1 < 0) {
			iVar1 = UnityEngine_PlayerPrefs.GetInt("Courtwork.Set.Haptics",1);
			*(int *)((long)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets.interfaceType + 4) = iVar1;
			iVar1 = *(int *)((long)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets.interfaceType + 4);
		}
		return iVar1 == 1;
	}

	public static void set_Haptics(bool value)
	{
		bool bVar1;
		SunsetCourt_GameSettings_c *method_00;
		MethodInfo *extraout_x1;
		long lVar2;

		method_00 = SunsetCourt_GameSettings_TypeInfo;
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			method_00 =  func_0x02615088(SunsetCourt_GameSettings_TypeInfo,method);
		}
		bVar1 = SunsetCourt_GameSettings.get_Haptics(method_00);
		if ((uint)bVar1 != (uint)value) {
			*(uint *)((long)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets.interfaceType + 4) = (uint)value;
			UnityEngine_PlayerPrefs.SetInt("Courtwork.Set.Haptics", *(int *)((long)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets.interfaceType + 4));
			UnityEngine_PlayerPrefs.Save();
			if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			lVar2 = *(long *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[1].offset;
			if (lVar2 != 0) {
				(**(code **)(lVar2 + 0x18))(*(undefined8 *)(lVar2 + 0x40),*(undefined8 *)(lVar2 + 0x28));
				return;
			}
			return;
		}
		return;
	}

	public static bool get_LineWarning()
	{
		SunsetCourt_GameSettings_c *pSVar1;
		int iVar2;

		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar2 = *(int *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[2].field_0xc;
		if (iVar2 < 0) {
			iVar2 = UnityEngine_PlayerPrefs.GetInt("Courtwork.Set.LineWarn",1);
			pSVar1 = SunsetCourt_GameSettings_TypeInfo;
			*(int *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[2].field_0xc = iVar2;
			iVar2 = *(int *)&pSVar1.interfaceOffsets[2].field_0xc;
		}
		return iVar2 == 1;
	}

	public static void set_LineWarning(bool value)
	{
		bool bVar1;
		SunsetCourt_GameSettings_c *pSVar2;
		MethodInfo *extraout_x1;
		long lVar3;

		pSVar2 = SunsetCourt_GameSettings_TypeInfo;
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			pSVar2 = func_0x02615088(SunsetCourt_GameSettings_TypeInfo,method);
		}
		bVar1 = SunsetCourt_GameSettings.get_LineWarning(pSVar2);
		pSVar2 = SunsetCourt_GameSettings_TypeInfo;
		if ((uint)bVar1 != (uint)value) {
			*(uint *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[2].field_0xc = (uint)value;
			UnityEngine_PlayerPrefs.SetInt("Courtwork.Set.LineWarn",*(int *)&pSVar2.interfaceOffsets[2].field_0xc);
			UnityEngine_PlayerPrefs.Save();
			if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			lVar3 = *(long *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[1].offset;
			if (lVar3 != 0) {
				(**(code **)(lVar3 + 0x18))(*(undefined8 *)(lVar3 + 0x40),*(undefined8 *)(lVar3 + 0x28));
				return;
			}
			return;
		}
		return;
	}

	public static bool get_CartoonOutlines()
	{
		SunsetCourt_GameSettings_c *pSVar1;
		int iVar2;

		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar2 = *(int *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[3].interfaceType;
		if (iVar2 < 0) {
			iVar2 = UnityEngine_PlayerPrefs.GetInt("Courtwork.Set.CartoonOutlines",0);
			pSVar1 = SunsetCourt_GameSettings_TypeInfo;
			*(int *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[3].interfaceType = iVar2;
			iVar2 = *(int *)&pSVar1.interfaceOffsets[3].interfaceType;
		}
		return iVar2 == 1;
	}

	public static void set_CartoonOutlines(bool value)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		System___Canon_array *pSVar4;
		System_String_o *pSVar5;
		SunsetCourt_GameSettings_c *pSVar6;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		UnityEngine_Material_o *this;
		UnityEngine_Object_o *pUVar7;
		uint uVar8;
		float fVar9;

		pSVar6 = SunsetCourt_GameSettings_TypeInfo;
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			pSVar6 = func_0x02615088(SunsetCourt_GameSettings_TypeInfo,method);
		}
		bVar3 = SunsetCourt_GameSettings.get_CartoonOutlines(pSVar6);
		pSVar6 = SunsetCourt_GameSettings_TypeInfo;
		if ((uint)bVar3 == (uint)value) {
			return;
		}
		*(uint *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[3].interfaceType = (uint)value;
		UnityEngine_PlayerPrefs.SetInt("Courtwork.Set.CartoonOutlines",*(int *)&pSVar6.interfaceOffsets[3].interfaceType);
		SunsetCourt_GameSettings.Save(method_00);
		if (*(int *)&SunsetCourt_ToonLook_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = SunsetCourt_GameSettings.get_CartoonOutlines();
		fVar9 = 0.7;
		if (!bVar3) {
			fVar9 = 0.0;
		}
		UnityEngine_Shader.SetGlobalFloat("_CW_InkScale",fVar9);
		pSVar4 = UnityEngine_Resources.FindObjectsOfTypeAll<__Canon>( Method_UnityEngine_Resources_FindObjectsOfTypeAll<ScriptableRendererFeature>__);
		if (pSVar4 == null) {
		LAB_029672ec:
			ThrowNullReferenceException();
		}
		uVar1 = (uint)pSVar4.Length;
		if (0 < (int)uVar1) {
			uVar8 = 0;
			do {
				pUVar7 = pSVar4[(int)uVar8];
				if (pUVar7 == null) goto LAB_029672ec;
				pSVar5 = UnityEngine_Object.get_name(pUVar7);
				bVar2 = System_String.op_Equality(pSVar5,"CW Ink");
				if ((bVar2) && (bVar3 != (*(char *)&pUVar7[1].klass != '\0'))) {
					*(bool *)&pUVar7[1].klass = bVar3;
				}
				uVar1 = (uint)pSVar4.Length;
				uVar8 = uVar8 + 1;
			} while ((int)uVar8 < (int)uVar1);
		}
		if (!bVar3) {
			return;
		}
		if (*(int *)&SunsetCourt_ToonLook_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar4 = UnityEngine_Resources.FindObjectsOfTypeAll<__Canon>( Method_UnityEngine_Resources_FindObjectsOfTypeAll<Material>__);
		if (pSVar4 != null) {
			uVar1 = (uint)pSVar4.Length;
			if (0 < (int)uVar1) {
				bVar3 = false;
				uVar8 = 0;
				do {
					this = pSVar4[(int)uVar8];
					if (this == null) goto LAB_02967504;
					pUVar7 = UnityEngine_Material.get_shader(this);
					if (!bVar3) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar3 = true;
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
					pSVar5 = "";
					if (bVar2) {
						pUVar7 =  UnityEngine_Material.get_shader(this);
						if (pUVar7 == null) goto LAB_02967504;
						pSVar5 = UnityEngine_Object.get_name(pUVar7);
					}
					bVar2 = System_String.op_Equality(pSVar5,"SunsetCourt/GymSurface");
					if ((((bVar2) || (bVar2 = System_String.op_Equality(pSVar5,"SunsetCourt/City"), bVar2)) || ((bVar2 = System_String.op_Equality(pSVar5,"SunsetCourt/ToonTex"), bVar2 && (fVar9 = UnityEngine_Material.GetFloat(this,"_OutlineWidth"), fVar9 <= 0.0)))) && (bVar2 = UnityEngine_Material.GetShaderPassEnabled(this,"CWInk"), bVar2)) {
						UnityEngine_Material.SetShaderPassEnabled(this,"CWInk",false);
					}
					uVar1 = (uint)pSVar4.Length;
					uVar8 = uVar8 + 1;
				} while ((int)uVar8 < (int)uVar1);
			}
			return;
		}
		LAB_02967504:
		ThrowNullReferenceException();
	}

	public static bool get_ReduceMotion()
	{
		SunsetCourt_GameSettings_c *pSVar1;
		int iVar2;

		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar2 = SunsetCourt_GameSettings_TypeInfo.interfaceOffsets.offset;
		if (iVar2 < 0) {
			iVar2 = UnityEngine_PlayerPrefs.GetInt("Courtwork.Set.ReduceMotion",0);
			pSVar1 = SunsetCourt_GameSettings_TypeInfo;
			SunsetCourt_GameSettings_TypeInfo.interfaceOffsets.offset = iVar2;
			iVar2 = pSVar1.interfaceOffsets.offset;
		}
		return iVar2 == 1;
	}

	public static void set_ReduceMotion(bool value)
	{
		bool bVar1;
		SunsetCourt_GameSettings_c *pSVar2;
		MethodInfo *extraout_x1;
		long lVar3;

		pSVar2 = SunsetCourt_GameSettings_TypeInfo;
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			pSVar2 = func_0x02615088(SunsetCourt_GameSettings_TypeInfo,method);
		}
		bVar1 = SunsetCourt_GameSettings.get_ReduceMotion(pSVar2);
		pSVar2 = SunsetCourt_GameSettings_TypeInfo;
		if ((uint)bVar1 != (uint)value) {
			SunsetCourt_GameSettings_TypeInfo.interfaceOffsets.offset = (uint)value;
			UnityEngine_PlayerPrefs.SetInt("Courtwork.Set.ReduceMotion",pSVar2.interfaceOffsets.offset);
			UnityEngine_PlayerPrefs.Save();
			if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			lVar3 = *(long *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[1].offset;
			if (lVar3 != 0) {
				(**(code **)(lVar3 + 0x18))(*(undefined8 *)(lVar3 + 0x40),*(undefined8 *)(lVar3 + 0x28));
				return;
			}
			return;
		}
		return;
	}

	public static int get_MenuSize()
	{
		SunsetCourt_GameSettings_c *pSVar1;
		int iVar2;

		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar2 = *(int *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets.field_0xc;
		if (iVar2 < 0) {
			iVar2 = UnityEngine_PlayerPrefs.GetInt("Courtwork.Set.MenuSize",0);
			pSVar1 = SunsetCourt_GameSettings_TypeInfo;
			*(uint *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets.field_0xc = (uint)(0 < iVar2);
			iVar2 = *(int *)&pSVar1.interfaceOffsets.field_0xc;
		}
		return iVar2;
	}

	public static void set_MenuSize(int value)
	{
		System_String_o *key;
		uint uVar1;
		SunsetCourt_GameSettings_c *method_00;
		MethodInfo *extraout_x1;
		long lVar2;
		uint value_00;

		method_00 = SunsetCourt_GameSettings_TypeInfo;
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			method_00 =  func_0x02615088(SunsetCourt_GameSettings_TypeInfo,method);
		}
		uVar1 = SunsetCourt_GameSettings.get_MenuSize(method_00);
		key = "Courtwork.Set.MenuSize";
		value_00 = (uint)(0 < value);
		if (uVar1 == value_00) {
			return;
		}
		*(uint *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets.field_0xc = (uint)(0 < value);
		UnityEngine_PlayerPrefs.SetInt(key,value_00);
		UnityEngine_PlayerPrefs.Save();
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		lVar2 = *(long *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[1].offset;
		if (lVar2 != 0) {
			(**(code **)(lVar2 + 0x18))(*(undefined8 *)(lVar2 + 0x40),*(undefined8 *)(lVar2 + 0x28));
			return;
		}
		return;
	}

	public static float get_MenuScale()
	{
		int iVar1;
		SunsetCourt_GameSettings_c *method_00;
		float fVar2;

		method_00 = SunsetCourt_GameSettings_TypeInfo;
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		iVar1 = SunsetCourt_GameSettings.get_MenuSize(method_00);
		fVar2 = 1.12;
		if (iVar1 != 1) {
			fVar2 = 1.0;
		}
		return fVar2;
	}

	public static int get_Graphics()
	{
		SunsetCourt_GameSettings_c *pSVar1;
		uint uVar2;
		int iVar3;

		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar3 = *(int *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[1].interfaceType;
		if (iVar3 < 0) {
			uVar2 = UnityEngine_PlayerPrefs.GetInt("Courtwork.Set.Graphics",1);
			pSVar1 = SunsetCourt_GameSettings_TypeInfo;
			if (2 < (int)uVar2) {
				uVar2 = 3;
			}
			*(uint *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[1].interfaceType = uVar2 & ((int)uVar2 >> 0x1f ^ 0xffffffffU);
			iVar3 = *(int *)&pSVar1.interfaceOffsets[1].interfaceType;
		}
		return iVar3;
	}

	public static void set_Graphics(int value)
	{
		uint value_00;
		int iVar1;
		SunsetCourt_MapLook_c *pSVar2;
		System_String_o *key;
		bool bVar3;
		int iVar4;
		int iVar5;
		int iVar6;
		uint uVar7;
		MethodInfo *method_00;
		SunsetCourt_QuestPerformance_c *pSVar8;
		SunsetCourt_GameSettings_c *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1;
		char cVar9;
		Il2CppRuntimeInterfaceOffsetPair *pIVar10;
		UnityEngine_Object_o *x;
		undefined1 uVar11;
		Il2CppClass *pIVar12;
		int iVar13;
		undefined1 uVar14;
		undefined4 uVar15;
		int iVar16;
		float fVar17;
		float level;
		float value_01;
		float fVar18;
		float fVar19;
		UnityEngine_Vector4_o UVar20;

		if (2 < value) {
			value = 3;
		}
		value_00 = value & (value >> 0x1f ^ 0xffffffffU);
		method_01 = SunsetCourt_GameSettings_TypeInfo;
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			method_01 =  func_0x02615088(SunsetCourt_GameSettings_TypeInfo,method);
		}
		uVar7 = SunsetCourt_GameSettings.get_Graphics(method_01);
		key = "Courtwork.Set.Graphics";
		if (value_00 == uVar7) {
			return;
		}
		*(uint *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[1].interfaceType = value_00;
		UnityEngine_PlayerPrefs.SetInt(key,value_00);
		SunsetCourt_GameSettings.Save(method_02);
		if (*(int *)&SunsetCourt_QuestPerformance_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_QuestPerformance_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar12 = SunsetCourt_QuestPerformance_TypeInfo.interfaceOffsets[1].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(pIVar12,null);
		if (bVar3) {
			return;
		}
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar4 = SunsetCourt_GameSettings.get_Graphics();
		iVar6 = SunsetCourt_QuestPerformance_TypeInfo.interfaceOffsets[4].offset;
		if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Application_TypeInfo);
		}
		iVar5 = UnityEngine_Application.get_platform();
		fVar18 = 0.0;
		if (iVar5 == 0xb) {
			if (iVar4 < 1) {
				fVar18 = 1.0;
			}
			else {
				if (*(int *)&SunsetCourt_QuestPerformance_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar18 = 0.0;
				if (1 < SunsetCourt_QuestPerformance_TypeInfo.interfaceOffsets[1].offset) {
					fVar18 = 1.0;
				}
			}
		}
		UnityEngine_Shader.SetGlobalFloat(iVar6,fVar18);
		if (*(int *)&SunsetCourt_QuestPerformance_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		*(int *)&SunsetCourt_QuestPerformance_TypeInfo.interfaceOffsets[2].field_0xc = iVar4;
		iVar6 = UnityEngine_Application.get_platform();
		pIVar10 = SunsetCourt_QuestPerformance_TypeInfo.interfaceOffsets;
		if (iVar6 != 0xb) {
			if (*(char *)((long)&pIVar10[4].interfaceType + 4) == '\0') {
				return;
			}
			if (*(int *)&SunsetCourt_QuestPerformance_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar10 = SunsetCourt_QuestPerformance_TypeInfo.interfaceOffsets;
			uVar11 = 1;
			iVar1 = pIVar10[3].offset;
			iVar6 = *(int *)&pIVar10[3].field_0xc;
			fVar18 = *(float *)&pIVar10[3].interfaceType;
			iVar5 = *(int *)((long)&pIVar10[3].interfaceType + 4);
			fVar19 = *(float *)&pIVar10[4].interfaceType;
			if (iVar6 < 3) {
				iVar6 = 2;
			}
			iVar13 = iVar1;
			iVar16 = iVar5;
			if (iVar4 < 2) {
				if (iVar4 == 0) {
					uVar11 = 0;
					uVar14 = 1;
					iVar6 = 2;
					fVar18 = fVar18 * 0.85;
					iVar13 = 1;
					iVar16 = 0x400;
				}
				else {
					if (0x7ff < iVar5) {
						iVar16 = 0x800;
					}
					if (1 < iVar1) {
						iVar13 = 2;
					}
					uVar11 = 1;
					uVar14 = 0;
					if (iVar4 != 1) {
						iVar13 = iVar1;
						iVar16 = iVar5;
					}
				}
			}
			else {
				if (iVar4 == 2) {
					if (iVar5 < 0x801) {
						iVar5 = 0x800;
					}
				}
				else {
					if (iVar4 != 3) {
						uVar14 = 0;
						goto LAB_0290b810;
					}
					iVar5 = 0x1000;
					fVar18 = fVar18 * 1.2;
					fVar19 = fVar19 * 1.5;
				}
				uVar14 = 0;
				iVar6 = 4;
				iVar13 = 4;
				iVar16 = iVar5;
			}
		LAB_0290b810:
			fVar17 = 0.5;
			if ((0.5 <= fVar18) && (fVar17 = fVar18, 2.0 < fVar18)) {
				fVar17 = 2.0;
			}
			if (pIVar10[1].interfaceType == null) {
		LAB_0290b954:
				ThrowNullReferenceException();
			}
			UnityEngine_Rendering_Universal_UniversalRenderPipelineAsset.set_renderScale( pIVar10[1].interfaceType,fVar17);
			pSVar8 = SunsetCourt_QuestPerformance_TypeInfo;
			pIVar12 = SunsetCourt_QuestPerformance_TypeInfo.interfaceOffsets[1].interfaceType;
			if (pIVar12 == null) goto LAB_0290b954;
			*(int *)&pIVar12.static_fields = iVar16;
			pIVar12 = pSVar8.interfaceOffsets[1].interfaceType;
			if (pIVar12 == null) goto LAB_0290b954;
			UnityEngine_Rendering_Universal_UniversalRenderPipelineAsset.set_shadowCascadeCount(pIVar12,iVar13);
			pSVar8 = SunsetCourt_QuestPerformance_TypeInfo;
			pIVar12 = SunsetCourt_QuestPerformance_TypeInfo.interfaceOffsets[1].interfaceType;
			if (pIVar12 == null) goto LAB_0290b954;
			*(int *)&pIVar12.field_0x64 = iVar6;
			pIVar12 = pSVar8.interfaceOffsets[1].interfaceType;
			if (pIVar12 == null) goto LAB_0290b954;
			UnityEngine_Rendering_Universal_UniversalRenderPipelineAsset.set_shadowDistance(pIVar12,fVar19);
			if (*(int *)&SunsetCourt_QuestPerformance_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			cVar9 = cRam000000000639df95;
			pSVar8 = SunsetCourt_QuestPerformance_TypeInfo;
			*(undefined1 *)&SunsetCourt_QuestPerformance_TypeInfo.interfaceOffsets.offset = uVar14;
			if (cVar9 == '\0') {
				func_0x02614fd4(&SunsetCourt_QuestPerformance_TypeInfo);
				cRam000000000639df95 = '\x01';
				pSVar8 = SunsetCourt_QuestPerformance_TypeInfo;
			}
			if (*(int *)&pSVar8.field_0xdc == 0) {
				func_0x02615088();
				pSVar8 = SunsetCourt_QuestPerformance_TypeInfo;
			}
			*(undefined1 *)((long)&pSVar8.interfaceOffsets.offset + 1) = 0;
			SunsetCourt_ShadowLook.Apply();
			if (*(int *)&SunsetCourt_MapLook_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			goto SunsetCourt_MapLook__SetDetail;
		}
		fVar19 = *(float *)&pIVar10[1].field_0xc;
		fVar18 = *(float *)&pIVar10[2].interfaceType;
		if (iVar4 == 2) {
			level = 1.0;
			fVar17 = 0.1;
			value_01 = 0.6;
		LAB_0290aee4:
			fVar19 = fVar19 + fVar17;
			bVar3 = false;
			uVar15 = 0x800;
			iVar6 = 2;
			uVar11 = 1;
		}
		else if (iVar4 == 0) {
			level = 1.0;
			uVar15 = 0x400;
			value_01 = 0.6;
			iVar6 = 1;
			bVar3 = true;
			fVar19 = fVar19 + -0.1;
			fVar18 = (float)NEON_fminnm(fVar18,0x41400000);
			uVar11 = 0;
		}
		else {
			bVar3 = (char)pIVar10[2].offset != '\0';
			if (iVar4 == 3) {
				value_01 = 1.0;
				fVar17 = 0.2;
				level = 0.5;
				fVar18 = fVar18 * 1.35;
				goto LAB_0290aee4;
			}
			uVar15 = *(undefined4 *)((long)&pIVar10[2].interfaceType + 4);
			uVar11 = 0;
			value_01 = 0.6;
			level = 1.0;
			iVar6 = 1;
		}
		if (*(int *)&SunsetCourt_QuestPerformance_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			cVar9 = cRam000000000639df96;
		}
		else {
			cVar9 = '\x01';
		}
		if (0 < SunsetCourt_QuestPerformance_TypeInfo.interfaceOffsets[1].offset) {
			if (cVar9 == '\0') {
				func_0x02614fd4(&SunsetCourt_QuestPerformance_TypeInfo);
				cRam000000000639df96 = '\x01';
			}
			if (*(int *)&SunsetCourt_QuestPerformance_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				cVar9 = cRam000000000639df96;
			}
			else {
				cVar9 = '\x01';
			}
			level = 1.0;
			uVar11 = 0;
			uVar15 = 0x400;
			iVar6 = 1;
			bVar3 = true;
			value_01 = 0.6;
			fVar19 = fVar19 + (float)SunsetCourt_QuestPerformance_TypeInfo.interfaceOffsets[1].offset * -0.1;
		}
		if (cVar9 == '\0') {
			func_0x02614fd4(&SunsetCourt_QuestPerformance_TypeInfo);
			cRam000000000639df96 = '\x01';
		}
		if (*(int *)&SunsetCourt_QuestPerformance_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			if (12.0 <= fVar18 && 1 < SunsetCourt_QuestPerformance_TypeInfo.interfaceOffsets[1].offset) {
				fVar18 = 12.0;
			}
		}
		else if (12.0 <= fVar18 && 1 < SunsetCourt_QuestPerformance_TypeInfo.interfaceOffsets[1].offset)
		{
			fVar18 = 12.0;
		}
		if (*(int *)&SunsetCourt_QuestPerformance_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar4 = SunsetCourt_QuestPerformance_TypeInfo.interfaceOffsets[1].offset;
		if (*(int *)&SunsetCourt_QuestPerformance_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		*(bool *)((long)&SunsetCourt_QuestPerformance_TypeInfo.interfaceOffsets.offset + 1) = 2 < iVar4;
		UnityEngine_QualitySettings.set_lodBias(value_01);
		SunsetCourt_QuestPerformance.SetFoveation(level,method_00);
		pIVar12 = SunsetCourt_QuestPerformance_TypeInfo.interfaceOffsets[1].interfaceType;
		fVar17 = 0.7;
		if ((0.7 <= fVar19) && (fVar17 = fVar19, 1.3 < fVar19)) {
			fVar17 = 1.3;
		}
		if (pIVar12 != null) {
			UnityEngine_Rendering_Universal_UniversalRenderPipelineAsset.set_renderScale(pIVar12,fVar17);
			pSVar8 = SunsetCourt_QuestPerformance_TypeInfo;
			pIVar12 = SunsetCourt_QuestPerformance_TypeInfo.interfaceOffsets[1].interfaceType;
			if (pIVar12 != null) {
				*(undefined4 *)&pIVar12.static_fields = uVar15;
				pIVar12 = pSVar8.interfaceOffsets[1].interfaceType;
				if (pIVar12 != null) {
					UnityEngine_Rendering_Universal_UniversalRenderPipelineAsset.set_shadowDistance(pIVar12,fVar18);
					pIVar12 = SunsetCourt_QuestPerformance_TypeInfo.interfaceOffsets[1].interfaceType;
					if (pIVar12 != null) {
						UnityEngine_Rendering_Universal_UniversalRenderPipelineAsset.set_shadowCascadeCount(pIVar12,iVar6);
						if (*(int *)&SunsetCourt_QuestPerformance_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						*(bool *)&SunsetCourt_QuestPerformance_TypeInfo.interfaceOffsets.offset = bVar3;
						SunsetCourt_ShadowLook.Apply();
						if (*(int *)&SunsetCourt_MapLook_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
		SunsetCourt_MapLook__SetDetail:
						if (*(int *)&SunsetCourt_MapLook_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						pSVar2 = SunsetCourt_MapLook_TypeInfo;
						*(undefined1 *) ((long)&SunsetCourt_MapLook_TypeInfo.interfaceOffsets[1].interfaceType + 4) = uVar11;
						UVar20 = UnityEngine_Shader.GetGlobalVector(pSVar2.interfaceOffsets.offset);
						x = *(UnityEngine_Object_o **)&SunsetCourt_MapLook_TypeInfo.interfaceOffsets[1].offset;
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088(UVar20.x,UVar20.y,UVar20.z);
						}
						UnityEngine_Object.op_Inequality(x,null);
						iVar6 = SunsetCourt_MapLook_TypeInfo.interfaceOffsets.offset;
						if (pcRam00000000063b8e40 == (code *)0x0) {
							pcRam00000000063b8e40 = (code *)func_0x02614fa0(&UNK_0111d32f /* constant table: int[] {1953066581, 1735279993, 778399337, 1684105299} */,0);
						}
						(*pcRam00000000063b8e40)(iVar6,&stack0xffffffffffffffd0);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static int get_FrameRate()
	{
		SunsetCourt_GameSettings_c *pSVar1;
		uint uVar2;
		int iVar3;

		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar3 = *(int *)((long)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[1].interfaceType + 4);
		if (iVar3 < 0) {
			uVar2 = UnityEngine_PlayerPrefs.GetInt("Courtwork.Set.FrameRate",0);
			pSVar1 = SunsetCourt_GameSettings_TypeInfo;
			if (1 < (int)uVar2) {
				uVar2 = 2;
			}
			*(uint *)((long)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[1].interfaceType + 4) = uVar2 & ((int)uVar2 >> 0x1f ^ 0xffffffffU);
			iVar3 = *(int *)((long)&pSVar1.interfaceOffsets[1].interfaceType + 4);
		}
		return iVar3;
	}

	public static void set_FrameRate(int value)
	{
		SunsetCourt_RefreshRateWatcher_c *pSVar1;
		System_String_o *key;
		bool bVar2;
		bool bVar3;
		uint uVar4;
		System_Single_array *pSVar5;
		SunsetCourt_GameSettings_c *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1;
		ulong uVar6;
		uint uVar7;
		ulong uVar8;
		float *pfVar9;
		Il2CppClass *pIVar10;
		float fVar11;
		float fVar12;
		float hz;

		if (1 < value) {
			value = 2;
		}
		uVar7 = value & (value >> 0x1f ^ 0xffffffffU);
		method_00 = SunsetCourt_GameSettings_TypeInfo;
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			method_00 =  func_0x02615088(SunsetCourt_GameSettings_TypeInfo,method);
		}
		uVar4 = SunsetCourt_GameSettings.get_FrameRate(method_00);
		key = "Courtwork.Set.FrameRate";
		if (uVar7 == uVar4) {
			return;
		}
		*(uint *)((long)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[1].interfaceType + 4) = uVar7;
		UnityEngine_PlayerPrefs.SetInt(key,uVar7);
		SunsetCourt_GameSettings.Save(method_01);
		if (*(int *)&SunsetCourt_RefreshRateWatcher_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_RefreshRateWatcher_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar10 = SunsetCourt_RefreshRateWatcher_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(pIVar10,null);
		if (bVar3) {
			return;
		}
		bVar3 = SunsetCourt_QuestRefreshRate.get_Available();
		if (!bVar3) {
			return;
		}
		pIVar10 = SunsetCourt_RefreshRateWatcher_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar10 != null) {
			fVar11 = SunsetCourt_RefreshRateWatcher.Wanted(pIVar10,method_02);
			pSVar5 = SunsetCourt_QuestRefreshRate.Supported();
			if (pSVar5 != null) {
				uVar7 = (uint)pSVar5.Length;
				if ((int)uVar7 < 1) {
					hz = 0.0;
				}
				else {
					uVar6 = (ulong)(uVar7 & ((int)uVar7 >> 0x1f ^ 0xffffffffU));
					uVar8 = pSVar5.Length & 0xffffffff;
					fVar11 = fVar11 + 0.5;
					hz = 0.0;
					pfVar9 = pSVar5.m_Items;
					do {
						fVar12 = *pfVar9;
						uVar6 = uVar6 - 1;
						uVar8 = uVar8 - 1;
						bVar3 = false;
						bVar2 = true;
						if (hz < fVar12) {
							bVar3 = false;
							bVar2 = true;
							if (!NAN(fVar12) && !NAN(fVar11)) {
								bVar3 = fVar12 == fVar11;
								bVar2 = fVar11 <= fVar12;
							}
						}
						if (bVar2 && !bVar3) {
							fVar12 = hz;
						}
						hz = fVar12;
						pfVar9 = pfVar9 + 1;
					} while (uVar6 != 0);
				}
				if ((0.0 < hz) && (bVar3 = SunsetCourt_QuestRefreshRate.Request(hz), bVar3)) {
					if (*(int *)&SunsetCourt_RefreshRateWatcher_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					pSVar1 = SunsetCourt_RefreshRateWatcher_TypeInfo;
					SunsetCourt_RefreshRateWatcher_TypeInfo.interfaceOffsets.offset = (int)hz;
					pIVar10 = pSVar1.interfaceOffsets.interfaceType;
					fVar11 = UnityEngine_Time.get_unscaledTime();
					if (pIVar10 == null) goto LAB_0290cc04;
					*(float *)((long)&(pIVar10.byval_arg).data + 4) = fVar11 + 6.0;
				}
				return;
			}
		}
		LAB_0290cc04:
		ThrowNullReferenceException();
	}

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics()
	{
		int *piVar1;
		SunsetCourt_GameSettings_c *pSVar2;

		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		*(undefined4 *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets.interfaceType = 0xbf800000;
		pSVar2 = SunsetCourt_GameSettings_TypeInfo;
		SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[2].offset = -0x40800000;
		*(undefined4 *)((long)&pSVar2.interfaceOffsets[1].interfaceType + 4) = 0xffffffff;
		*(undefined4 *)&pSVar2.interfaceOffsets[1].interfaceType = 0xffffffff;
		*(undefined4 *)&pSVar2.interfaceOffsets.field_0xc = 0xffffffff;
		pSVar2.interfaceOffsets.offset = -1;
		*(undefined4 *)((long)&pSVar2.interfaceOffsets.interfaceType + 4) = 0xffffffff;
		pSVar2 = SunsetCourt_GameSettings_TypeInfo;
		*(undefined8 *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets[1].offset = 0;
		piVar1 = &pSVar2.interfaceOffsets[1].offset;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)piVar1 >> 0xc & 0x3f), ((ulong)piVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	private static void .cctor()
	{
		Il2CppClass *pIVar1;
		SunsetCourt_GameSettings_c *pSVar2;
		long lVar3;
		undefined8 *puVar4;

		*(undefined4 *)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets.interfaceType = 0xbf800000;
		*(undefined4 *)((long)&SunsetCourt_GameSettings_TypeInfo.interfaceOffsets.interfaceType + 4) = 0xffffffff;
		pSVar2 = SunsetCourt_GameSettings_TypeInfo;
		pIVar1 = string___TypeInfo;
		SunsetCourt_GameSettings_TypeInfo.interfaceOffsets.offset = -1;
		*(undefined4 *)&pSVar2.interfaceOffsets.field_0xc = 0xffffffff;
		*(undefined4 *)&pSVar2.interfaceOffsets[1].interfaceType = 0xffffffff;
		*(undefined4 *)((long)&pSVar2.interfaceOffsets[1].interfaceType + 4) = 0xffffffff;
		*(undefined4 *)&pSVar2.interfaceOffsets[2].interfaceType = 0xbf800000;
		*(undefined4 *)((long)&pSVar2.interfaceOffsets[2].interfaceType + 4) = 0xbf800000;
		pSVar2.interfaceOffsets[2].offset = -0x40800000;
		*(undefined4 *)&pSVar2.interfaceOffsets[2].field_0xc = 0xffffffff;
		*(undefined4 *)&pSVar2.interfaceOffsets[3].interfaceType = 0xffffffff;
		lVar3 = func_0x02614ff8(pIVar1,2);
		if (lVar3 != 0) {
			if (*(int *)(lVar3 + 0x18) != 0) {
				puVar4 = (undefined8 *)(lVar3 + 0x20);
				*puVar4 = "STANDARD";
				if (iRam00000000065d2fc8 != 0) {
					func_0x027089a0(1L << ((ulong)puVar4 >> 0xc & 0x3f), ((ulong)puVar4 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
				}
				return;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

