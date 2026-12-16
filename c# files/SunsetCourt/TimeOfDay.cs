// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct TimeOfDay.Preset // TypeDefIndex: 2640
{
	// Fields
	public Vector3 amb; // 0x0
	public Vector3 sunCol; // 0xC
	public Vector3 skyRefl; // 0x18
	public Vector3 skyHi; // 0x24
	public Vector4 tod; // 0x30
	public Vector4 haze; // 0x40
	public Vector4 shade; // 0x50
	public Vector4 fill; // 0x60
	public Vector4 clouds; // 0x70
	public Color lightCol; // 0x80
	public Color ambient; // 0x90
	public Color window; // 0xA0
	public Color fog; // 0xB0
	public float lightInt; // 0xC0
	public float elev; // 0xC4
	public float fogDensity; // 0xC8
	public float caustic; // 0xCC
	public bool sunUp; // 0xD0
	public Quaternion rot; // 0xD4
	public Vector3 sunDir; // 0xE4
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class TimeOfDay.<>c // TypeDefIndex: 2641
{
	// Fields
	public static readonly TimeOfDay.<>c <>9; // 0x0
	public static Func<float, float, float> <>9__91_0; // 0x8
	public static Func<float, float, float> <>9__92_0; // 0x10

	// Methods

	private static void .cctor()
	{
		Il2CppClass *this;

		this = func_0x02615454(SunsetCourt_TimeOfDay_<>c_TypeInfo);
		System_Object.ctor(this);
		SunsetCourt_TimeOfDay_<>c_TypeInfo.interfaceOffsets.interfaceType = this;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)SunsetCourt_TimeOfDay_<>c_TypeInfo.interfaceOffsets >> 0xc & 0x3f),((ulong)SunsetCourt_TimeOfDay_<>c_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	public void .ctor()
	{
		return;
	}

	internal float <BeamTex>b__91_0(float u, float v)
	{
		MethodInfo *extraout_x1;
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;

		if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_TimeOfDay_TypeInfo,method);
		}
		fVar1 = SunsetCourt_TimeOfDay.Ss(0.0,0.18,u);
		fVar2 = SunsetCourt_TimeOfDay.Ss(1.0,0.82,u);
		fVar3 = SunsetCourt_TimeOfDay.Ss(0.0,0.25,v);
		fVar4 = (float)func_0x05c33a30(u * 37.0 + 1.3);
		return (fVar4 * 0.18 + 0.82) * fVar3 * (v * 0.85 * v + 0.15) * fVar1 * fVar2;
	}

	internal float <PatchTex>b__92_0(float u, float v)
	{
		MethodInfo *extraout_x1;
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		double dVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		double dStack_58;

		if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_TimeOfDay_TypeInfo,method);
		}
		fVar1 = SunsetCourt_TimeOfDay.Ss(0.0,0.05,u);
		fVar2 = SunsetCourt_TimeOfDay.Ss(1.0,0.95,u);
		fVar3 = SunsetCourt_TimeOfDay.Ss(0.0,0.08,v);
		fVar4 = SunsetCourt_TimeOfDay.Ss(1.0,0.92,v);
		fVar9 = u * 6.0;
		dVar6 = (double)func_0x05c33aa0((double)fVar9,&dStack_58);
		if (0.0 <= fVar9) {
			if (dVar6 == 0.5) {
				fVar7 = 1.0;
				goto LAB_02964a50;
			}
			fVar10 = (float)(int)(fVar9 + 0.5);
		}
		else if (dVar6 == -0.5) {
			fVar7 = -1.0;
		LAB_02964a50:
			fVar10 = (float)dStack_58;
			if (((long)dStack_58 & 1U) != 0) {
				fVar10 = (float)dStack_58 + fVar7;
			}
		}
		else {
			fVar10 = (float)(int)(fVar9 + -0.5);
		}
		fVar7 = v * 3.0;
		dVar6 = (double)func_0x05c33aa0((double)fVar7,&dStack_58);
		if (0.0 <= fVar7) {
			if (dVar6 != 0.5) {
				fVar5 = (float)(int)(fVar7 + 0.5);
				goto LAB_02964b00;
			}
			fVar8 = 1.0;
		}
		else {
			if (dVar6 != -0.5) {
				fVar5 = (float)(int)(fVar7 + -0.5);
				goto LAB_02964b00;
			}
			fVar8 = -1.0;
		}
		fVar5 = (float)dStack_58;
		if (((long)dStack_58 & 1U) != 0) {
			fVar5 = (float)dStack_58 + fVar8;
		}
		LAB_02964b00:
		fVar9 = SunsetCourt_TimeOfDay.Ss(0.02,0.06,ABS(fVar9 - fVar10));
		fVar7 = SunsetCourt_TimeOfDay.Ss(0.03,0.09,ABS(fVar7 - fVar5));
		return fVar1 * fVar2 * fVar3 * fVar4 * (fVar9 * fVar7 * 0.75 + 0.25);
	}
}

// Namespace: 
[CompilerGenerated]
private struct TimeOfDay.<>c__DisplayClass86_0 // TypeDefIndex: 2642
{
	// Fields
	public Vector3 d; // 0x0
	public TimeOfDay <>4__this; // 0x10
}

// Namespace: SunsetCourt
public class TimeOfDay : MonoBehaviour // TypeDefIndex: 2643
{
	// Fields
	public const int Night = 0;
	public const int Sunset = 1;
	public const int Day = 2;
	public const int Sundown = 3;
	public static readonly string[] Names; // 0x0
	[Tooltip("Indoor maps get softer daylight through the windows and no direct sun on the walls.")]
	public bool indoor; // 0x20
	[Tooltip("The sky dome (outdoor maps).")]
	public Renderer sky; // 0x28
	[Tooltip("Sky pictures: night, sunset, day, sundown.")]
	public Texture[] skies; // 0x30
	[Tooltip("Which way the sun sets (degrees round from +Z toward +X).")]
	public float sunAzimuth; // 0x38
	[Tooltip("How thick the haze over the city is on this map (the Rooftop looks 200 m down, so it needs less).")]
	public float hazeScale; // 0x3C
	[Tooltip("Under the sea (Atlantis): the light is tinted by the water, everything fades into the water's colour with distance, caustics crawl over the floor, and there are no clouds.")]
	public bool underwater; // 0x40
	[Tooltip("The look the editor's picture tools use for this map (-1 = night). In the game the player's own clock decides (2026-12-11).")]
	public int defaultMode; // 0x44
	[Tooltip("No cartoon clouds (a map with a roof over it, like the crystal cave).")]
	public bool noClouds; // 0x48
	[Tooltip("A mirror lake (SunsetCourt/MirrorWater) and its baked reflections: night, sunset, day, sundown.")]
	public Renderer mirror; // 0x50
	public Texture[] mirrorTex; // 0x58
	[Tooltip("Glowing windows (indoor maps): tinted to match the sky outside.")]
	public Renderer[] windows; // 0x60
	[Tooltip("Indoor sun shafts: the wall the sun comes in through (x), the window bays along it (z0, z1), their sill and head heights, the floor height.")]
	public float shaftWall; // 0x68
	public Vector2[] shaftBays; // 0x70
	public float shaftLo; // 0x78
	public float shaftHi; // 0x7C
	public float floorY; // 0x80
	private static readonly List<TimeOfDay> all; // 0x8
	private Light sun; // 0x88
	private Quaternion nightRot; // 0x90
	private Color nightCol; // 0xA0
	private float nightInt; // 0xB0
	private Color nightAmbient; // 0xB4
	private LightShadows nightShadows; // 0xC4
	private Color windowNight; // 0xC8
	private MaterialPropertyBlock mpb; // 0xD8
	private GameObject shafts; // 0xE0
	private Material shaftSheet; // 0xE8
	private Material shaftPatch; // 0xF0
	private int applied; // 0xF8
	private static readonly int IdAmb; // 0x10
	private static readonly int IdSun; // 0x14
	private static readonly int IdTod; // 0x18
	private static readonly int IdSkyRefl; // 0x1C
	private static readonly int IdHaze; // 0x20
	private static readonly int IdSkyHi; // 0x24
	private static readonly float[] ClockHour; // 0x28
	private static readonly int[] ClockMode; // 0x30
	public static float TestHour; // 0x38
	private static int forced; // 0x3C
	private int lastA; // 0xFC
	private int lastB; // 0x100
	private float lastT; // 0x104
	private float nextCheck; // 0x108
	private bool ready; // 0x10C
	private static readonly int IdFill; // 0x40
	private static readonly int IdShade; // 0x44
	private static readonly int IdSkyClouds; // 0x48
	private static readonly int IdCloudTex; // 0x4C
	private static Texture2D cloudTex; // 0x50
	private static readonly int IdWater; // 0x58
	private static readonly int IdCaustic; // 0x5C
	private static readonly int IdSunDisc; // 0x60
	private int shaftMode; // 0x110
	private Renderer[] skyline; // 0x118
	private Color[] skylineBase; // 0x120
	private static readonly int IdBaseColor; // 0x64
	private static Texture2D beamTex; // 0x68
	private static Texture2D patchTex; // 0x70

	// Properties
	public static float Hour { get; }
	public int Applied { get; }

	// Methods

	public static float get_Hour()
	{
		int iVar1;
		int iVar2;
		int iVar3;
		float fVar4;
		float fVar5;
		System_DateTime_o SStack_18;

		if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar4 = (float)SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[3].offset;
		if (0.0 <= fVar4) {
			fVar4 = fVar4 - (float)(int)(fVar4 / 24.0) * 24.0;
			fVar5 = 0.0;
			if ((0.0 <= fVar4) && (fVar5 = fVar4, 24.0 < fVar4)) {
				fVar5 = 24.0;
			}
		}
		else {
			if (*(int *)&System_DateTime_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			SStack_18 = System_DateTime.get_Now();
			iVar1 = System_DateTime.get_Hour(&SStack_18);
			iVar2 = System_DateTime.get_Minute(&SStack_18);
			iVar3 = System_DateTime.get_Second(&SStack_18);
			fVar5 = (float)iVar2 / 60.0 + (float)iVar1 + (float)iVar3 / 3600.0;
		}
		return fVar5;
	}

	public static void At(float hour, out int a, out int b, out float t)
	{
		ulong uVar1;
		int iVar2;
		uint uVar3;
		bool bVar4;
		SunsetCourt_TimeOfDay_c *pSVar5;
		Il2CppClass *pIVar6;
		long lVar7;
		ulong uVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;

		fVar9 = hour - (float)(int)(hour / 24.0) * 24.0;
		fVar11 = 0.0;
		if ((0.0 <= fVar9) && (fVar11 = fVar9, 24.0 < fVar9)) {
			fVar11 = 24.0;
		}
		bVar4 = false;
		pSVar5 = SunsetCourt_TimeOfDay_TypeInfo;
		uVar1 = 0;
		do {
			uVar8 = uVar1;
			if (!bVar4) {
				if (*(int *)&pSVar5.field_0xdc == 0) {
					func_0x02615088();
					pSVar5 = SunsetCourt_TimeOfDay_TypeInfo;
				}
				bVar4 = true;
			}
			lVar7 = *(long *)&pSVar5.interfaceOffsets[2].offset;
			if (lVar7 == 0) goto LAB_0295e390;
			if ((long)((int)*(ulong *)(lVar7 + 0x18) + -1) <= (long)uVar8) {
				*b = 0;
				*a = 0;
				fVar11 = 0.0;
				goto LAB_0295e378;
			}
			uVar1 = uVar8 + 1;
			if ((*(ulong *)(lVar7 + 0x18) & 0xffffffff) <= uVar1) goto LAB_0295e394;
		} while (*(float *)(lVar7 + uVar8 * 4 + 0x24) <= fVar11);
		pIVar6 = pSVar5.interfaceOffsets[3].interfaceType;
		if (pIVar6 != null) {
			uVar3 = (uint)uVar1;
			if (uVar3 - 1 < *(uint *)&pIVar6.namespaze) {
				*a = *(int *)((long)&(pIVar6.byval_arg).data + uVar8 * 4);
				pIVar6 = SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[3].interfaceType;
				if (pIVar6 == null) goto LAB_0295e390;
				if (uVar3 < *(uint *)&pIVar6.namespaze) {
					iVar2 = *(int *)((long)&(pIVar6.byval_arg).data + uVar8 * 4 + 4);
					*b = iVar2;
					lVar7 = *(long *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[2].offset;
					if (lVar7 == 0) goto LAB_0295e390;
					if ((uVar3 - 1 < *(uint *)(lVar7 + 0x18)) && (uVar3 < *(uint *)(lVar7 + 0x18))) {
						lVar7 = lVar7 + uVar1 * 4;
						fVar10 = *(float *)(lVar7 + 0x1c);
						fVar12 = *(float *)(lVar7 + 0x20);
						fVar9 = 0.0;
						if (fVar10 != fVar12) {
							fVar11 = (fVar11 - fVar10) / (fVar12 - fVar10);
							fVar9 = 0.0;
							if ((0.0 <= fVar11) && (fVar9 = fVar11, 1.0 < fVar11)) {
								fVar9 = 1.0;
							}
						}
						fVar11 = 0.0;
						if (*a != iVar2) {
							fVar11 = fVar9 * fVar9 * (3.0 - (fVar9 + fVar9));
						}
		LAB_0295e378:
						*t = fVar11;
						return;
					}
				}
			}
		LAB_0295e394:
			ThrowIndexOutOfRangeException();
		}
		LAB_0295e390:
		ThrowNullReferenceException();
	}

	public static void Set(int mode)
	{
		bool bVar1;
		SunsetCourt_TimeOfDay_c *pSVar2;
		System_Object_array *this;
		bool bVar3;
		System_Collections_Generic_List_T__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		undefined1 auStack_58 [8];
		undefined8 uStack_50;
		char cStack_48;
		undefined7 uStack_47;
		undefined1 auStack_40 [16];
		System_Object_array *pSStack_30;

		if (2 < mode) {
			mode = 3;
		}
		if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_TimeOfDay_TypeInfo,method);
		}
		pSVar2 = SunsetCourt_TimeOfDay_TypeInfo;
		*(uint *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[3].field_0xc = mode & (mode >> 0x1f ^ 0xffffffffU);
		__this_00 = *(System_Collections_Generic_List_T__o **)&pSVar2.interfaceOffsets.offset;
		if (__this_00 != null) {
			System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_58,__this_00, 0x0);
			auStack_40._8_8_ = uStack_50;
			pSStack_30 = CONCAT71(uStack_47,cStack_48);
			bVar1 = false;
			uStack_50._0_4_ = 0;
			uStack_50._4_4_ = 0;
			auStack_40._0_8_ = auStack_58;
			cStack_48 = '\0';
			auStack_58 = (undefined1  [8])auStack_40;
			while( true ) {
				do {
					bVar3 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_40, 0x0);
					this = pSStack_30;
					if (!bVar3) {
						System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_58, 0x0);
						if (cStack_48 == '\0') {
							return;
						}
						FUN_0264fc44();
					}
					if (!bVar1) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar1 = true;
					}
					method_00 = 0x0;
					bVar3 = UnityEngine_Object.op_Inequality(this,null);
				} while (!bVar3);
				if (this == null) break;
				SunsetCourt_TimeOfDay.Refresh(this,true,method_00);
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	public static void UseClock()
	{
		bool bVar1;
		SunsetCourt_TimeOfDay_c *pSVar2;
		System_Object_array *this;
		bool bVar3;
		System_Collections_Generic_List_T__o *__this_00;
		MethodInfo *method_00;
		undefined1 auStack_58 [8];
		undefined8 uStack_50;
		char cStack_48;
		undefined7 uStack_47;
		undefined1 auStack_40 [16];
		System_Object_array *pSStack_30;

		if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar2 = SunsetCourt_TimeOfDay_TypeInfo;
		*(undefined4 *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[3].field_0xc = 0xffffffff;
		__this_00 = *(System_Collections_Generic_List_T__o **)&pSVar2.interfaceOffsets.offset;
		if (__this_00 != null) {
			System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_58,__this_00, 0x0);
			auStack_40._8_8_ = uStack_50;
			pSStack_30 = CONCAT71(uStack_47,cStack_48);
			bVar1 = false;
			uStack_50._0_4_ = 0;
			uStack_50._4_4_ = 0;
			auStack_40._0_8_ = auStack_58;
			cStack_48 = '\0';
			auStack_58 = (undefined1  [8])auStack_40;
			while( true ) {
				do {
					bVar3 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_40, 0x0);
					this = pSStack_30;
					if (!bVar3) {
						System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_58, 0x0);
						if (cStack_48 == '\0') {
							return;
						}
						FUN_0264fc44();
					}
					if (!bVar1) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar1 = true;
					}
					method_00 = 0x0;
					bVar3 = UnityEngine_Object.op_Inequality(this,null);
				} while (!bVar3);
				if (this == null) break;
				SunsetCourt_TimeOfDay.Refresh(this,true,method_00);
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	public void Refresh(bool force)
	{
		uint uVar1;
		byte bVar2;
		UnityEngine_Vector4_o tod;
		UnityEngine_Vector3_o skyRefl;
		UnityEngine_Vector4_o haze;
		UnityEngine_Vector3_o skyHi;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined8 uVar6;
		undefined4 uVar7;
		undefined8 uVar8;
		undefined4 uVar9;
		undefined8 uVar10;
		undefined8 uVar11;
		undefined8 uVar12;
		undefined8 uVar13;
		undefined8 uVar14;
		undefined8 uVar15;
		undefined8 uVar16;
		undefined8 uVar17;
		undefined8 uVar18;
		undefined8 uVar19;
		undefined8 uVar20;
		undefined8 uVar21;
		undefined8 uVar22;
		undefined8 uVar23;
		undefined8 uVar24;
		undefined8 uVar25;
		undefined8 uVar26;
		undefined8 uVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		undefined4 uVar31;
		bool bVar32;
		undefined8 uVar33;
		bool bVar34;
		SunsetCourt_TimeOfDay_c *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x0;
		MethodInfo *extraout_x0_00;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *pMVar35;
		MethodInfo *extraout_x1;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *pMVar36;
		MethodInfo *method_05;
		MethodInfo *in_x3;
		ulong uVar37;
		UnityEngine_Texture_array *pUVar38;
		Il2CppRuntimeInterfaceOffsetPair *pIVar39;
		byte bVar40;
		byte bVar41;
		UnityEngine_Object_o *pUVar42;
		UnityEngine_Renderer_array *pUVar43;
		ulong uVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		undefined8 uVar48;
		ulong uVar49;
		uint uVar51;
		float fVar52;
		Il2CppClass *pIVar50;
		float fVar53;
		float fVar54;
		float fVar55;
		float fVar56;
		float fVar57;
		float fVar58;
		float fVar59;
		float fVar60;
		float fVar61;
		undefined4 uVar62;
		float fVar63;
		float fVar64;
		float fVar65;
		float fVar66;
		undefined8 uVar67;
		undefined8 uVar68;
		float fVar69;
		float fVar70;
		float fVar71;
		float fVar72;
		float fVar73;
		float fVar74;
		float fVar75;
		float fVar76;
		undefined8 uVar77;
		undefined8 uVar78;
		float fVar79;
		undefined8 uVar80;
		undefined8 uVar81;
		undefined8 uVar82;
		undefined8 uVar83;
		float fVar84;
		undefined8 uVar85;
		float fVar86;
		float fVar87;
		undefined8 uVar88;
		float fVar89;
		float fVar90;
		float fVar91;
		UnityEngine_Vector4_o fill;
		UnityEngine_Vector4_o water;
		UnityEngine_Color_o value;
		UnityEngine_Quaternion_o value_00;
		UnityEngine_Color_o value_01;
		UnityEngine_Color_o value_02;
		UnityEngine_Color_o value_03;
		UnityEngine_Vector4_o value_04;
		UnityEngine_Vector4_o value_05;
		UnityEngine_Vector3_o amb;
		UnityEngine_Vector3_o sunCol;
		UnityEngine_Vector4_o shade;
		UnityEngine_Vector4_o caustic;
		UnityEngine_Vector3_o sunCol_00;
		float fStack_214;
		undefined1 auStack_1a0 [236];
		float fStack_b4;
		UnityEngine_Quaternion_o UStack_b0;
		uint uVar92;

		uVar92 = 0;
		if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		uVar51 = *(uint *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[3].field_0xc;
		pMVar35 = (ulong)uVar51;
		if ((int)uVar51 < 0) {
			fVar61 = SunsetCourt_TimeOfDay.get_Hour(SunsetCourt_TimeOfDay_TypeInfo);
			SunsetCourt_TimeOfDay.At(fVar61,(int *)&stack0xffffffffffffffdc,(int *)&stack0xffffffffffffffd8, (float *)&stack0xffffffffffffffcc,in_x3);
			pMVar35 = 0x0;
			if (!force) goto LAB_0295fbc8;
		LAB_0295fba4:
			pMVar36 = (ulong)uVar92;
		}
		else {
			uVar92 = uVar51;
			if (force) goto LAB_0295fba4;
		LAB_0295fbc8:
			pMVar36 = (ulong)uVar92;
			if ((((int)pMVar35 == this.lastA) && (uVar92 == this.lastB)) && (ABS(0.0 - this.lastT) < 0.004)) {
				return;
			}
		}
		method_03 = pMVar35;
		method_05 = pMVar36;
		SunsetCourt_TimeOfDay.Init(this,method_03);
		uVar48 = NEON_smin(CONCAT44((int)pMVar36,(int)pMVar35),0x300000003,4);
		uVar49 = NEON_smax(uVar48,0,4);
		uVar51 = (uint)(uVar49 >> 0x20);
		uVar92 = (uint)uVar49;
		this.lastA = (int)uVar49;
		this.lastB = (int)(uVar49 >> 0x20);
		this.lastT = 0.0;
		SunsetCourt_TimeOfDay.Make(auStack_1a0,this,uVar92,method_05);
		fVar61 = fStack_b4;
		uVar33 = auStack_1a0._228_8_;
		bVar32 = auStack_1a0[0xd0];
		uVar31 = auStack_1a0._204_4_;
		uVar30 = auStack_1a0._200_4_;
		uVar29 = auStack_1a0._196_4_;
		uVar28 = auStack_1a0._192_4_;
		uVar27 = auStack_1a0._184_8_;
		uVar26 = auStack_1a0._176_8_;
		uVar25 = auStack_1a0._168_8_;
		uVar24 = auStack_1a0._160_8_;
		uVar23 = auStack_1a0._152_8_;
		uVar22 = auStack_1a0._144_8_;
		uVar21 = auStack_1a0._136_8_;
		uVar20 = auStack_1a0._128_8_;
		uVar19 = auStack_1a0._120_8_;
		uVar18 = auStack_1a0._112_8_;
		uVar17 = auStack_1a0._104_8_;
		uVar16 = auStack_1a0._96_8_;
		uVar15 = auStack_1a0._88_8_;
		uVar14 = auStack_1a0._80_8_;
		uVar13 = auStack_1a0._72_8_;
		uVar12 = auStack_1a0._64_8_;
		uVar11 = auStack_1a0._56_8_;
		uVar10 = auStack_1a0._48_8_;
		uVar9 = auStack_1a0._44_4_;
		uVar8 = auStack_1a0._36_8_;
		uVar7 = auStack_1a0._32_4_;
		uVar6 = auStack_1a0._24_8_;
		uVar5 = auStack_1a0._20_4_;
		uVar4 = auStack_1a0._16_4_;
		uVar3 = auStack_1a0._12_4_;
		uVar62 = auStack_1a0._8_4_;
		uVar48 = auStack_1a0._0_8_;
		fStack_214 = (float)auStack_1a0._44_4_;
		pIVar50 = auStack_1a0._228_8_;
		uVar67 = auStack_1a0._160_8_;
		uVar68 = auStack_1a0._168_8_;
		uVar77 = auStack_1a0._112_8_;
		uVar78 = auStack_1a0._120_8_;
		uVar80 = auStack_1a0._144_8_;
		uVar81 = auStack_1a0._152_8_;
		uVar82 = auStack_1a0._128_8_;
		uVar83 = auStack_1a0._136_8_;
		uVar85 = auStack_1a0._176_8_;
		uVar88 = auStack_1a0._184_8_;
		fVar59 = fStack_b4;
		fVar66 = (float)auStack_1a0._204_4_;
		fVar46 = (float)auStack_1a0._200_4_;
		fVar56 = (float)auStack_1a0._192_4_;
		fVar79 = (float)auStack_1a0._196_4_;
		bVar2 = auStack_1a0[0xd0];
		if (uVar92 != uVar51) {
			SunsetCourt_TimeOfDay.Make(auStack_1a0,this,uVar51,method_05);
			fStack_214 = (float)auStack_1a0._44_4_;
			pIVar50 = auStack_1a0._228_8_;
			uVar67 = auStack_1a0._160_8_;
			uVar68 = auStack_1a0._168_8_;
			uVar77 = auStack_1a0._112_8_;
			uVar78 = auStack_1a0._120_8_;
			uVar80 = auStack_1a0._144_8_;
			uVar81 = auStack_1a0._152_8_;
			uVar82 = auStack_1a0._128_8_;
			uVar83 = auStack_1a0._136_8_;
			uVar85 = auStack_1a0._176_8_;
			uVar88 = auStack_1a0._184_8_;
			fVar59 = fStack_b4;
			fVar66 = (float)auStack_1a0._204_4_;
			fVar46 = (float)auStack_1a0._200_4_;
			fVar56 = (float)auStack_1a0._192_4_;
			fVar79 = (float)auStack_1a0._196_4_;
			bVar2 = auStack_1a0[0xd0];
		}
		fVar84 = (float)uVar14;
		fVar86 = SUB84(uVar14,4);
		fVar87 = (float)uVar15;
		fVar89 = SUB84(uVar15,4);
		fVar45 = (float)uVar16;
		fVar52 = SUB84(uVar16,4);
		fVar72 = (float)uVar17;
		fVar65 = SUB84(uVar17,4);
		fVar76 = (float)auStack_1a0._8_4_ - (float)uVar62;
		fVar70 = (float)uVar48;
		fVar74 = (float)auStack_1a0._0_8_;
		fVar75 = SUB84(auStack_1a0._0_8_,4);
		fVar71 = SUB84(uVar48,4);
		fVar73 = (float)auStack_1a0._12_4_ - (float)uVar3;
		fVar90 = (float)uVar6;
		fVar91 = SUB84(uVar6,4);
		fVar58 = (float)uVar8;
		fVar69 = SUB84(uVar8,4);
		fVar60 = (float)uVar10;
		fVar63 = SUB84(uVar10,4);
		fVar64 = (float)uVar11;
		fVar57 = SUB84(uVar11,4);
		fVar47 = (float)uVar12;
		fVar53 = SUB84(uVar12,4);
		fVar54 = (float)uVar13;
		fVar55 = SUB84(uVar13,4);
		shade.x = fVar84 + ((float)auStack_1a0._80_8_ - fVar84) * 0.0;
		shade.y = fVar86 + (SUB84(auStack_1a0._80_8_,4) - fVar86) * 0.0;
		shade.w = fVar89 + (SUB84(auStack_1a0._88_8_,4) - fVar89) * 0.0;
		shade.z = fVar87 + ((float)auStack_1a0._88_8_ - fVar87) * 0.0;
		fill.y = fVar52 + (SUB84(auStack_1a0._96_8_,4) - fVar52) * 0.0;
		fill.x = fVar45 + ((float)auStack_1a0._96_8_ - fVar45) * 0.0;
		fill.w = fVar65 + (SUB84(auStack_1a0._104_8_,4) - fVar65) * 0.0;
		fill.z = fVar72 + ((float)auStack_1a0._104_8_ - fVar72) * 0.0;
		method_00 = SunsetCourt_TimeOfDay_TypeInfo;
		if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		amb.x = fVar70 + (fVar74 - fVar70) * 0.0;
		amb.y = fVar71 + (fVar75 - fVar71) * 0.0;
		fVar45 = (float)uVar3 + fVar73 * 0.0;
		fVar52 = (float)uVar4 + ((float)auStack_1a0._16_4_ - (float)uVar4) * 0.0;
		sunCol.y = fVar52;
		sunCol.x = fVar45;
		fVar72 = (float)uVar5 + ((float)auStack_1a0._20_4_ - (float)uVar5) * 0.0;
		skyRefl.y = fVar91 + (SUB84(auStack_1a0._24_8_,4) - fVar91) * 0.0;
		skyRefl.x = fVar90 + ((float)auStack_1a0._24_8_ - fVar90) * 0.0;
		skyHi.y = fVar69 + (SUB84(auStack_1a0._36_8_,4) - fVar69) * 0.0;
		skyHi.x = fVar58 + ((float)auStack_1a0._36_8_ - fVar58) * 0.0;
		tod.y = fVar63 + (SUB84(auStack_1a0._48_8_,4) - fVar63) * 0.0;
		tod.x = fVar60 + ((float)auStack_1a0._48_8_ - fVar60) * 0.0;
		fVar57 = fVar57 + (SUB84(auStack_1a0._56_8_,4) - fVar57) * 0.0;
		tod.w = fVar57;
		tod.z = fVar64 + ((float)auStack_1a0._56_8_ - fVar64) * 0.0;
		haze.y = fVar53 + (SUB84(auStack_1a0._64_8_,4) - fVar53) * 0.0;
		haze.x = fVar47 + ((float)auStack_1a0._64_8_ - fVar47) * 0.0;
		haze.w = fVar55 + (SUB84(auStack_1a0._72_8_,4) - fVar55) * 0.0;
		haze.z = fVar54 + ((float)auStack_1a0._72_8_ - fVar54) * 0.0;
		SunsetCourt_TimeOfDay.Look(fill,shade,method_00);
		if (this.underwater == false) {
			SunsetCourt_TimeOfDay.Water(*UnityEngine_Vector4_TypeInfo.interfaceOffsets, *UnityEngine_Vector4_TypeInfo.interfaceOffsets,method_01);
			pMVar35 = extraout_x0_00;
		}
		else {
			fVar53 = (float)uVar26;
			fVar54 = SUB84(uVar26,4);
			fVar55 = (float)uVar27;
			fVar58 = SUB84(uVar27,4);
			fVar53 = fVar53 + ((float)uVar85 - fVar53) * 0.0;
			fVar54 = fVar54 + (SUB84(uVar85,4) - fVar54) * 0.0;
			fVar55 = fVar55 + ((float)uVar88 - fVar55) * 0.0;
			fVar69 = (float)uVar30 + (fVar46 - (float)uVar30) * 0.0;
			water.x = UnityEngine_Mathf.GammaToLinearSpace(fVar53);
			fVar46 = UnityEngine_Mathf.GammaToLinearSpace(fVar54);
			fVar47 = UnityEngine_Mathf.GammaToLinearSpace(fVar55);
			caustic.x = (float)uVar31 + (fVar66 - (float)uVar31) * 0.0;
			water.y = fVar46;
			water.w = fVar69;
			water.z = fVar47;
			caustic.y = 0.42;
			caustic.z = 0.55;
			caustic.w = 0.0;
			SunsetCourt_TimeOfDay.Water(water,caustic,method_02);
			UnityEngine_RenderSettings.set_fog(true);
			UnityEngine_RenderSettings.set_fogMode(2);
			value.g = fVar54;
			value.r = fVar53;
			value.a = fVar58 + (SUB84(uVar88,4) - fVar58) * 0.0;
			value.b = fVar55;
			UnityEngine_RenderSettings.set_fogColor(value);
			UnityEngine_RenderSettings.set_fogDensity(fVar69);
			pMVar35 = extraout_x0;
		}
		skyRefl.z = (float)uVar7 + ((float)auStack_1a0._32_4_ - (float)uVar7) * 0.0;
		skyHi.z = (float)uVar9 + (fStack_214 - (float)uVar9) * 0.0;
		amb.z = (float)uVar62 + fVar76 * 0.0;
		sunCol.z = fVar72;
		SunsetCourt_TimeOfDay.Globals(amb,sunCol,tod,skyRefl,haze,skyHi,pMVar35);
		pUVar42 = this.sun;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pMVar35 = 0x0;
		bVar34 = UnityEngine_Object.op_Inequality(pUVar42,null);
		if (bVar34) {
			if (this.sun == null) goto LAB_02960a50;
			__this_00 = UnityEngine_Component.get_transform(this.sun);
			pMVar35 = 0x0;
			auStack_1a0._8_4_ = (undefined4)auStack_1a0._220_8_;
			auStack_1a0._12_4_ = SUB84(auStack_1a0._220_8_,4);
			auStack_1a0._0_8_ = auStack_1a0._212_8_;
			value_00 = UnityEngine_Quaternion.Internal_Slerp(auStack_1a0,&UStack_b0,0.0);
			if (__this_00 == null) goto LAB_02960a50;
			UnityEngine_Transform.set_rotation(__this_00,value_00);
			if (this.sun == null) goto LAB_02960a50;
			fVar66 = (float)uVar20;
			fVar46 = SUB84(uVar20,4);
			fVar47 = (float)uVar21;
			fVar53 = SUB84(uVar21,4);
			value_01.r = fVar66 + ((float)uVar82 - fVar66) * 0.0;
			value_01.g = fVar46 + (SUB84(uVar82,4) - fVar46) * 0.0;
			value_01.a = fVar53 + (SUB84(uVar83,4) - fVar53) * 0.0;
			value_01.b = fVar47 + ((float)uVar83 - fVar47) * 0.0;
			UnityEngine_Light.set_color(this.sun,value_01);
			if (this.sun == null) goto LAB_02960a50;
			UnityEngine_Light.set_intensity(this.sun,(float)uVar28 + (fVar56 - (float)uVar28) * 0.0);
		}
		fVar66 = (float)uVar22;
		fVar46 = SUB84(uVar22,4);
		fVar56 = (float)uVar23;
		fVar47 = SUB84(uVar23,4);
		value_02.r = fVar66 + ((float)uVar80 - fVar66) * 0.0;
		value_02.g = fVar46 + (SUB84(uVar80,4) - fVar46) * 0.0;
		value_02.a = fVar47 + (SUB84(uVar81,4) - fVar47) * 0.0;
		value_02.b = fVar56 + ((float)uVar81 - fVar56) * 0.0;
		UnityEngine_RenderSettings.set_ambientLight(value_02);
		if (this.indoor != false) {
			pUVar43 = this.windows;
			if ((pUVar43 != null) && (0 < (int)pUVar43.Length)) {
				uVar44 = 0;
				uVar37 = pUVar43.Length & 0xffffffff;
				fVar66 = (float)uVar24;
				fVar46 = SUB84(uVar24,4);
				fVar56 = (float)uVar25;
				fVar47 = SUB84(uVar25,4);
				value_03.r = fVar66 + ((float)uVar67 - fVar66) * 0.0;
				do {
					if (uVar37 <= uVar44) goto LAB_02960a54;
					pUVar42 = pUVar43[uVar44];
					pMVar35 = 0x0;
					bVar34 = UnityEngine_Object.op_Equality(pUVar42,null);
					if (!bVar34) {
						if (pUVar42 == null) goto LAB_02960a50;
						UnityEngine_Renderer.GetPropertyBlock(pUVar42,this.mpb);
						if (this.mpb == null) goto LAB_02960a50;
						value_03.g = fVar46 + (SUB84(uVar67,4) - fVar46) * 0.0;
						value_03.a = fVar47 + (SUB84(uVar68,4) - fVar47) * 0.0;
						value_03.b = fVar56 + ((float)uVar68 - fVar56) * 0.0;
						UnityEngine_MaterialPropertyBlock.SetColor(this.mpb,"_BaseColor",value_03);
						pMVar35 = 0x0;
						UnityEngine_Renderer.SetPropertyBlock(pUVar42,this.mpb);
					}
					uVar1 = (uint)pUVar43.Length;
					uVar37 = (ulong)uVar1;
					uVar44 = uVar44 + 1;
				} while ((long)uVar44 < (long)(int)uVar1);
			}
			if (uVar92 != this.shaftMode) {
				this.shaftMode = uVar92;
				SunsetCourt_TimeOfDay.Shafts(this,uVar92,pMVar35);
			}
		}
		SunsetCourt_TimeOfDay.SetSky(this,uVar92,uVar51,0.0,in_x3);
		SunsetCourt_TimeOfDay.SkylineDark(this,fVar57,method_04);
		if (((this.indoor == false) && (bVar34 = UnityEngine_Object.op_Inequality(this.mirror,null), bVar34)) && ((pUVar38 = this.mirrorTex, pUVar38 != 0x0 && (uVar1 = (uint)pUVar38.Length, (int)uVar92 < (int)uVar1)))) {
			if (uVar1 <= uVar92) {
		LAB_02960a54:
				ThrowIndexOutOfRangeException();
			}
			bVar34 = UnityEngine_Object.op_Inequality(pUVar38[uVar49 & 0xffffffff], 0x0);
			if (bVar34) {
				if (this.mirror == null) {
		LAB_02960a50:
					ThrowNullReferenceException();
				}
				UnityEngine_Renderer.GetPropertyBlock(this.mirror,this.mpb);
				pUVar38 = this.mirrorTex;
				if (pUVar38 == null) goto LAB_02960a50;
				if ((uint)pUVar38.Length <= uVar92) goto LAB_02960a54;
				if (this.mpb == null) goto LAB_02960a50;
				UnityEngine_MaterialPropertyBlock.SetTexture(this.mpb,"_Refl",pUVar38[uVar49 & 0xffffffff]);
				if (this.mirror == null) goto LAB_02960a50;
				UnityEngine_Renderer.SetPropertyBlock(this.mirror,this.mpb);
			}
		}
		bVar40 = bVar32 & 1;
		pIVar39 = UnityEngine_Vector4_TypeInfo.interfaceOffsets;
		if (this.indoor == false) {
			if (((bVar32 & 1U) != 0) && ((bVar2 & 1) != 0)) {
				fVar66 = (float)uVar33 + (SUB84(pIVar50,0) - (float)uVar33) * 0.0;
				fVar46 = SUB84(uVar33,4) + ((float)((ulong)pIVar50 >> 0x20) - SUB84(uVar33,4)) * 0.0;
				fVar61 = fVar61 + (fVar59 - fVar61) * 0.0;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar59 = SQRT(fVar61 * fVar61 + fVar46 * fVar46 + fVar66 * fVar66);
				if (fVar59 <= 1e-05) {
					uVar62 = 0x3f800000;
					bVar41 = 1;
					pIVar50 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
					fVar59 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
				}
				else {
					uVar62 = 0x3f800000;
					bVar41 = 1;
					pIVar50 = CONCAT44(fVar46 / fVar59,fVar66 / fVar59);
					fVar59 = fVar61 / fVar59;
				}
				goto LAB_02960814;
			}
			uVar62 = 0x3f800000;
			if ((bVar32 & 1U) != 0) {
				bVar41 = 1;
				pIVar50 = uVar33;
				fVar59 = fVar61;
				goto LAB_02960814;
			}
			bVar41 = 0;
			bVar40 = 0;
			if ((bVar2 & 1) != 0) goto LAB_02960814;
		}
		pIVar50 = pIVar39.interfaceType;
		fVar59 = (float)pIVar39.offset;
		uVar62 = *(undefined4 *)&pIVar39.field_0xc;
		bVar41 = bVar40;
		LAB_02960814:
		value_04.w = (float)uVar62;
		value_04.z = fVar59;
		value_04._0_8_ = pIVar50;
		UnityEngine_Shader.SetGlobalVector(*(int *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[6].interfaceType,value_04);
		fVar61 = 0.0;
		if (bVar41 != 0) {
			fVar61 = (float)uVar29;
		}
		fVar59 = 0.0;
		if ((bVar2 & 1) != 0) {
			fVar59 = fVar79;
		}
		if (*(int *)&SunsetCourt_MapLook_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		sunCol_00.y = fVar52;
		sunCol_00.x = fVar45;
		sunCol_00.z = fVar72;
		SunsetCourt_MapLook.Apply(this,uVar92,uVar51,0.0,sunCol_00,fVar61 + (fVar59 - fVar61) * 0.0);
		fVar61 = (float)uVar18;
		fVar59 = SUB84(uVar18,4);
		fVar66 = (float)uVar19;
		fVar46 = SUB84(uVar19,4);
		value_05.x = fVar61 + ((float)uVar77 - fVar61) * 0.0;
		value_05.y = fVar59 + (SUB84(uVar77,4) - fVar59) * 0.0;
		value_05.w = fVar46 + (SUB84(uVar78,4) - fVar46) * 0.0;
		value_05.z = fVar66 + ((float)uVar78 - fVar66) * 0.0;
		UnityEngine_Shader.SetGlobalVector(SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[4].offset,value_05);
		this.applied = uVar92;
		return;
	}

	private void Update()
	{
		uint uVar1;
		byte bVar2;
		UnityEngine_Vector4_o tod;
		UnityEngine_Vector3_o skyRefl;
		UnityEngine_Vector4_o haze;
		UnityEngine_Vector3_o skyHi;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined8 uVar6;
		undefined4 uVar7;
		undefined8 uVar8;
		undefined4 uVar9;
		undefined8 uVar10;
		undefined8 uVar11;
		undefined8 uVar12;
		undefined8 uVar13;
		undefined8 uVar14;
		undefined8 uVar15;
		undefined8 uVar16;
		undefined8 uVar17;
		undefined8 uVar18;
		undefined8 uVar19;
		undefined8 uVar20;
		undefined8 uVar21;
		undefined8 uVar22;
		undefined8 uVar23;
		undefined8 uVar24;
		undefined8 uVar25;
		undefined8 uVar26;
		undefined8 uVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		undefined4 uVar31;
		bool bVar32;
		undefined8 uVar33;
		bool bVar34;
		SunsetCourt_TimeOfDay_c *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x0;
		MethodInfo *extraout_x0_00;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *pMVar35;
		MethodInfo *extraout_x1;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *in_x3;
		ulong uVar36;
		UnityEngine_Texture_array *pUVar37;
		Il2CppRuntimeInterfaceOffsetPair *pIVar38;
		byte bVar39;
		byte bVar40;
		UnityEngine_Object_o *pUVar41;
		UnityEngine_Renderer_array *pUVar42;
		ulong uVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		undefined8 uVar48;
		ulong uVar49;
		uint mode;
		float fVar51;
		Il2CppClass *pIVar50;
		float fVar52;
		float fVar53;
		float fVar54;
		float fVar55;
		float fVar56;
		float fVar57;
		float fVar58;
		float fVar59;
		undefined4 uVar60;
		float fVar61;
		float fVar62;
		float fVar63;
		float fVar64;
		undefined8 uVar65;
		undefined8 uVar66;
		float fVar67;
		float fVar68;
		float fVar69;
		float fVar70;
		float fVar71;
		float fVar72;
		float fVar73;
		float fVar74;
		undefined8 uVar75;
		undefined8 uVar76;
		float fVar77;
		undefined8 uVar78;
		undefined8 uVar79;
		undefined8 uVar80;
		undefined8 uVar81;
		float fVar82;
		undefined8 uVar83;
		float fVar84;
		float fVar85;
		undefined8 uVar86;
		float fVar87;
		float fVar88;
		float fVar89;
		UnityEngine_Vector3_o amb;
		UnityEngine_Vector3_o sunCol;
		UnityEngine_Vector4_o fill;
		UnityEngine_Vector4_o water;
		UnityEngine_Color_o value;
		UnityEngine_Quaternion_o value_00;
		UnityEngine_Color_o value_01;
		UnityEngine_Color_o value_02;
		UnityEngine_Color_o value_03;
		UnityEngine_Vector4_o value_04;
		UnityEngine_Vector4_o value_05;
		UnityEngine_Vector4_o shade;
		UnityEngine_Vector4_o caustic;
		UnityEngine_Vector3_o sunCol_00;
		float fStack_214;
		undefined1 auStack_1a0 [236];
		float fStack_b4;
		UnityEngine_Quaternion_o UStack_b0;
		uint uVar90;

		fVar47 = UnityEngine_Time.get_unscaledTime();
		if (fVar47 < this.nextCheck) {
			return;
		}
		fVar47 = UnityEngine_Time.get_unscaledTime();
		this.nextCheck = fVar47 + 10.0;
		if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		uVar90 = *(uint *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[3].field_0xc;
		if ((int)uVar90 < 0) {
			fVar47 = SunsetCourt_TimeOfDay.get_Hour(SunsetCourt_TimeOfDay_TypeInfo);
			SunsetCourt_TimeOfDay.At(fVar47,(int *)&stack0xffffffffffffffdc,(int *)&stack0xffffffffffffffd8, (float *)&stack0xffffffffffffffcc,in_x3);
			uVar90 = 0;
		}
		pMVar35 = (ulong)uVar90;
		method_04 = (ulong)uVar90;
		if (((uVar90 == this.lastA) && (uVar90 == this.lastB)) && (ABS(0.0 - this.lastT) < 0.004)) {
			return;
		}
		SunsetCourt_TimeOfDay.Init(this,pMVar35);
		uVar48 = NEON_smin(CONCAT44(uVar90,uVar90),0x300000003,4);
		uVar49 = NEON_smax(uVar48,0,4);
		mode = (uint)(uVar49 >> 0x20);
		uVar90 = (uint)uVar49;
		this.lastA = (int)uVar49;
		this.lastB = (int)(uVar49 >> 0x20);
		this.lastT = 0.0;
		SunsetCourt_TimeOfDay.Make(auStack_1a0,this,uVar90,method_04);
		fVar47 = fStack_b4;
		uVar33 = auStack_1a0._228_8_;
		bVar32 = auStack_1a0[0xd0];
		uVar31 = auStack_1a0._204_4_;
		uVar30 = auStack_1a0._200_4_;
		uVar29 = auStack_1a0._196_4_;
		uVar28 = auStack_1a0._192_4_;
		uVar27 = auStack_1a0._184_8_;
		uVar26 = auStack_1a0._176_8_;
		uVar25 = auStack_1a0._168_8_;
		uVar24 = auStack_1a0._160_8_;
		uVar23 = auStack_1a0._152_8_;
		uVar22 = auStack_1a0._144_8_;
		uVar21 = auStack_1a0._136_8_;
		uVar20 = auStack_1a0._128_8_;
		uVar19 = auStack_1a0._120_8_;
		uVar18 = auStack_1a0._112_8_;
		uVar17 = auStack_1a0._104_8_;
		uVar16 = auStack_1a0._96_8_;
		uVar15 = auStack_1a0._88_8_;
		uVar14 = auStack_1a0._80_8_;
		uVar13 = auStack_1a0._72_8_;
		uVar12 = auStack_1a0._64_8_;
		uVar11 = auStack_1a0._56_8_;
		uVar10 = auStack_1a0._48_8_;
		uVar9 = auStack_1a0._44_4_;
		uVar8 = auStack_1a0._36_8_;
		uVar7 = auStack_1a0._32_4_;
		uVar6 = auStack_1a0._24_8_;
		uVar5 = auStack_1a0._20_4_;
		uVar4 = auStack_1a0._16_4_;
		uVar3 = auStack_1a0._12_4_;
		uVar60 = auStack_1a0._8_4_;
		uVar48 = auStack_1a0._0_8_;
		fStack_214 = (float)auStack_1a0._44_4_;
		pIVar50 = auStack_1a0._228_8_;
		uVar65 = auStack_1a0._160_8_;
		uVar66 = auStack_1a0._168_8_;
		uVar75 = auStack_1a0._112_8_;
		uVar76 = auStack_1a0._120_8_;
		uVar78 = auStack_1a0._144_8_;
		uVar79 = auStack_1a0._152_8_;
		uVar80 = auStack_1a0._128_8_;
		uVar81 = auStack_1a0._136_8_;
		uVar83 = auStack_1a0._176_8_;
		uVar86 = auStack_1a0._184_8_;
		fVar58 = fStack_b4;
		fVar64 = (float)auStack_1a0._204_4_;
		fVar45 = (float)auStack_1a0._200_4_;
		fVar55 = (float)auStack_1a0._192_4_;
		fVar77 = (float)auStack_1a0._196_4_;
		bVar2 = auStack_1a0[0xd0];
		if (uVar90 != mode) {
			SunsetCourt_TimeOfDay.Make(auStack_1a0,this,mode,method_04);
			fStack_214 = (float)auStack_1a0._44_4_;
			pIVar50 = auStack_1a0._228_8_;
			uVar65 = auStack_1a0._160_8_;
			uVar66 = auStack_1a0._168_8_;
			uVar75 = auStack_1a0._112_8_;
			uVar76 = auStack_1a0._120_8_;
			uVar78 = auStack_1a0._144_8_;
			uVar79 = auStack_1a0._152_8_;
			uVar80 = auStack_1a0._128_8_;
			uVar81 = auStack_1a0._136_8_;
			uVar83 = auStack_1a0._176_8_;
			uVar86 = auStack_1a0._184_8_;
			fVar58 = fStack_b4;
			fVar64 = (float)auStack_1a0._204_4_;
			fVar45 = (float)auStack_1a0._200_4_;
			fVar55 = (float)auStack_1a0._192_4_;
			fVar77 = (float)auStack_1a0._196_4_;
			bVar2 = auStack_1a0[0xd0];
		}
		fVar82 = (float)uVar14;
		fVar84 = SUB84(uVar14,4);
		fVar85 = (float)uVar15;
		fVar87 = SUB84(uVar15,4);
		fVar44 = (float)uVar16;
		fVar51 = SUB84(uVar16,4);
		fVar70 = (float)uVar17;
		fVar63 = SUB84(uVar17,4);
		fVar74 = (float)auStack_1a0._8_4_ - (float)uVar60;
		fVar68 = (float)uVar48;
		fVar72 = (float)auStack_1a0._0_8_;
		fVar73 = SUB84(auStack_1a0._0_8_,4);
		fVar69 = SUB84(uVar48,4);
		fVar71 = (float)auStack_1a0._12_4_ - (float)uVar3;
		fVar88 = (float)uVar6;
		fVar89 = SUB84(uVar6,4);
		fVar57 = (float)uVar8;
		fVar67 = SUB84(uVar8,4);
		fVar59 = (float)uVar10;
		fVar61 = SUB84(uVar10,4);
		fVar62 = (float)uVar11;
		fVar56 = SUB84(uVar11,4);
		fVar46 = (float)uVar12;
		fVar52 = SUB84(uVar12,4);
		fVar53 = (float)uVar13;
		fVar54 = SUB84(uVar13,4);
		shade.x = fVar82 + ((float)auStack_1a0._80_8_ - fVar82) * 0.0;
		shade.y = fVar84 + (SUB84(auStack_1a0._80_8_,4) - fVar84) * 0.0;
		shade.w = fVar87 + (SUB84(auStack_1a0._88_8_,4) - fVar87) * 0.0;
		shade.z = fVar85 + ((float)auStack_1a0._88_8_ - fVar85) * 0.0;
		fill.y = fVar51 + (SUB84(auStack_1a0._96_8_,4) - fVar51) * 0.0;
		fill.x = fVar44 + ((float)auStack_1a0._96_8_ - fVar44) * 0.0;
		fill.w = fVar63 + (SUB84(auStack_1a0._104_8_,4) - fVar63) * 0.0;
		fill.z = fVar70 + ((float)auStack_1a0._104_8_ - fVar70) * 0.0;
		method_00 = SunsetCourt_TimeOfDay_TypeInfo;
		if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		amb.x = fVar68 + (fVar72 - fVar68) * 0.0;
		amb.y = fVar69 + (fVar73 - fVar69) * 0.0;
		fVar44 = (float)uVar3 + fVar71 * 0.0;
		fVar51 = (float)uVar4 + ((float)auStack_1a0._16_4_ - (float)uVar4) * 0.0;
		sunCol.y = fVar51;
		sunCol.x = fVar44;
		fVar70 = (float)uVar5 + ((float)auStack_1a0._20_4_ - (float)uVar5) * 0.0;
		skyRefl.y = fVar89 + (SUB84(auStack_1a0._24_8_,4) - fVar89) * 0.0;
		skyRefl.x = fVar88 + ((float)auStack_1a0._24_8_ - fVar88) * 0.0;
		skyHi.y = fVar67 + (SUB84(auStack_1a0._36_8_,4) - fVar67) * 0.0;
		skyHi.x = fVar57 + ((float)auStack_1a0._36_8_ - fVar57) * 0.0;
		tod.y = fVar61 + (SUB84(auStack_1a0._48_8_,4) - fVar61) * 0.0;
		tod.x = fVar59 + ((float)auStack_1a0._48_8_ - fVar59) * 0.0;
		fVar56 = fVar56 + (SUB84(auStack_1a0._56_8_,4) - fVar56) * 0.0;
		tod.w = fVar56;
		tod.z = fVar62 + ((float)auStack_1a0._56_8_ - fVar62) * 0.0;
		haze.y = fVar52 + (SUB84(auStack_1a0._64_8_,4) - fVar52) * 0.0;
		haze.x = fVar46 + ((float)auStack_1a0._64_8_ - fVar46) * 0.0;
		haze.w = fVar54 + (SUB84(auStack_1a0._72_8_,4) - fVar54) * 0.0;
		haze.z = fVar53 + ((float)auStack_1a0._72_8_ - fVar53) * 0.0;
		SunsetCourt_TimeOfDay.Look(fill,shade,method_00);
		if (this.underwater == false) {
			SunsetCourt_TimeOfDay.Water(*UnityEngine_Vector4_TypeInfo.interfaceOffsets, *UnityEngine_Vector4_TypeInfo.interfaceOffsets,method_01);
			pMVar35 = extraout_x0_00;
		}
		else {
			fVar52 = (float)uVar26;
			fVar53 = SUB84(uVar26,4);
			fVar54 = (float)uVar27;
			fVar57 = SUB84(uVar27,4);
			fVar52 = fVar52 + ((float)uVar83 - fVar52) * 0.0;
			fVar53 = fVar53 + (SUB84(uVar83,4) - fVar53) * 0.0;
			fVar54 = fVar54 + ((float)uVar86 - fVar54) * 0.0;
			fVar67 = (float)uVar30 + (fVar45 - (float)uVar30) * 0.0;
			water.x = UnityEngine_Mathf.GammaToLinearSpace(fVar52);
			fVar45 = UnityEngine_Mathf.GammaToLinearSpace(fVar53);
			fVar46 = UnityEngine_Mathf.GammaToLinearSpace(fVar54);
			caustic.x = (float)uVar31 + (fVar64 - (float)uVar31) * 0.0;
			water.y = fVar45;
			water.w = fVar67;
			water.z = fVar46;
			caustic.y = 0.42;
			caustic.z = 0.55;
			caustic.w = 0.0;
			SunsetCourt_TimeOfDay.Water(water,caustic,method_02);
			UnityEngine_RenderSettings.set_fog(true);
			UnityEngine_RenderSettings.set_fogMode(2);
			value.g = fVar53;
			value.r = fVar52;
			value.a = fVar57 + (SUB84(uVar86,4) - fVar57) * 0.0;
			value.b = fVar54;
			UnityEngine_RenderSettings.set_fogColor(value);
			UnityEngine_RenderSettings.set_fogDensity(fVar67);
			pMVar35 = extraout_x0;
		}
		skyRefl.z = (float)uVar7 + ((float)auStack_1a0._32_4_ - (float)uVar7) * 0.0;
		skyHi.z = (float)uVar9 + (fStack_214 - (float)uVar9) * 0.0;
		amb.z = (float)uVar60 + fVar74 * 0.0;
		sunCol.z = fVar70;
		SunsetCourt_TimeOfDay.Globals(amb,sunCol,tod,skyRefl,haze,skyHi,pMVar35);
		pUVar41 = this.sun;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pMVar35 = 0x0;
		bVar34 = UnityEngine_Object.op_Inequality(pUVar41,null);
		if (bVar34) {
			if (this.sun == null) goto LAB_02960a50;
			__this_00 = UnityEngine_Component.get_transform(this.sun);
			pMVar35 = 0x0;
			auStack_1a0._8_4_ = (undefined4)auStack_1a0._220_8_;
			auStack_1a0._12_4_ = SUB84(auStack_1a0._220_8_,4);
			auStack_1a0._0_8_ = auStack_1a0._212_8_;
			value_00 = UnityEngine_Quaternion.Internal_Slerp(auStack_1a0,&UStack_b0,0.0);
			if (__this_00 == null) goto LAB_02960a50;
			UnityEngine_Transform.set_rotation(__this_00,value_00);
			if (this.sun == null) goto LAB_02960a50;
			fVar64 = (float)uVar20;
			fVar45 = SUB84(uVar20,4);
			fVar46 = (float)uVar21;
			fVar52 = SUB84(uVar21,4);
			value_01.r = fVar64 + ((float)uVar80 - fVar64) * 0.0;
			value_01.g = fVar45 + (SUB84(uVar80,4) - fVar45) * 0.0;
			value_01.a = fVar52 + (SUB84(uVar81,4) - fVar52) * 0.0;
			value_01.b = fVar46 + ((float)uVar81 - fVar46) * 0.0;
			UnityEngine_Light.set_color(this.sun,value_01);
			if (this.sun == null) goto LAB_02960a50;
			UnityEngine_Light.set_intensity(this.sun,(float)uVar28 + (fVar55 - (float)uVar28) * 0.0);
		}
		fVar64 = (float)uVar22;
		fVar45 = SUB84(uVar22,4);
		fVar55 = (float)uVar23;
		fVar46 = SUB84(uVar23,4);
		value_02.r = fVar64 + ((float)uVar78 - fVar64) * 0.0;
		value_02.g = fVar45 + (SUB84(uVar78,4) - fVar45) * 0.0;
		value_02.a = fVar46 + (SUB84(uVar79,4) - fVar46) * 0.0;
		value_02.b = fVar55 + ((float)uVar79 - fVar55) * 0.0;
		UnityEngine_RenderSettings.set_ambientLight(value_02);
		if (this.indoor != false) {
			pUVar42 = this.windows;
			if ((pUVar42 != null) && (0 < (int)pUVar42.Length)) {
				uVar43 = 0;
				uVar36 = pUVar42.Length & 0xffffffff;
				fVar64 = (float)uVar24;
				fVar45 = SUB84(uVar24,4);
				fVar55 = (float)uVar25;
				fVar46 = SUB84(uVar25,4);
				value_03.r = fVar64 + ((float)uVar65 - fVar64) * 0.0;
				do {
					if (uVar36 <= uVar43) goto LAB_02960a54;
					pUVar41 = pUVar42[uVar43];
					pMVar35 = 0x0;
					bVar34 = UnityEngine_Object.op_Equality(pUVar41,null);
					if (!bVar34) {
						if (pUVar41 == null) goto LAB_02960a50;
						UnityEngine_Renderer.GetPropertyBlock(pUVar41,this.mpb);
						if (this.mpb == null) goto LAB_02960a50;
						value_03.g = fVar45 + (SUB84(uVar65,4) - fVar45) * 0.0;
						value_03.a = fVar46 + (SUB84(uVar66,4) - fVar46) * 0.0;
						value_03.b = fVar55 + ((float)uVar66 - fVar55) * 0.0;
						UnityEngine_MaterialPropertyBlock.SetColor(this.mpb,"_BaseColor",value_03);
						pMVar35 = 0x0;
						UnityEngine_Renderer.SetPropertyBlock(pUVar41,this.mpb);
					}
					uVar1 = (uint)pUVar42.Length;
					uVar36 = (ulong)uVar1;
					uVar43 = uVar43 + 1;
				} while ((long)uVar43 < (long)(int)uVar1);
			}
			if (uVar90 != this.shaftMode) {
				this.shaftMode = uVar90;
				SunsetCourt_TimeOfDay.Shafts(this,uVar90,pMVar35);
			}
		}
		SunsetCourt_TimeOfDay.SetSky(this,uVar90,mode,0.0,in_x3);
		SunsetCourt_TimeOfDay.SkylineDark(this,fVar56,method_03);
		if (((this.indoor == false) && (bVar34 = UnityEngine_Object.op_Inequality(this.mirror,null), bVar34)) && ((pUVar37 = this.mirrorTex, pUVar37 != 0x0 && (uVar1 = (uint)pUVar37.Length, (int)uVar90 < (int)uVar1)))) {
			if (uVar1 <= uVar90) {
		LAB_02960a54:
				ThrowIndexOutOfRangeException();
			}
			bVar34 = UnityEngine_Object.op_Inequality(pUVar37[uVar49 & 0xffffffff], 0x0);
			if (bVar34) {
				if (this.mirror == null) {
		LAB_02960a50:
					ThrowNullReferenceException();
				}
				UnityEngine_Renderer.GetPropertyBlock(this.mirror,this.mpb);
				pUVar37 = this.mirrorTex;
				if (pUVar37 == null) goto LAB_02960a50;
				if ((uint)pUVar37.Length <= uVar90) goto LAB_02960a54;
				if (this.mpb == null) goto LAB_02960a50;
				UnityEngine_MaterialPropertyBlock.SetTexture(this.mpb,"_Refl",pUVar37[uVar49 & 0xffffffff]);
				if (this.mirror == null) goto LAB_02960a50;
				UnityEngine_Renderer.SetPropertyBlock(this.mirror,this.mpb);
			}
		}
		bVar39 = bVar32 & 1;
		pIVar38 = UnityEngine_Vector4_TypeInfo.interfaceOffsets;
		if (this.indoor == false) {
			if (((bVar32 & 1U) != 0) && ((bVar2 & 1) != 0)) {
				fVar64 = (float)uVar33 + (SUB84(pIVar50,0) - (float)uVar33) * 0.0;
				fVar45 = SUB84(uVar33,4) + ((float)((ulong)pIVar50 >> 0x20) - SUB84(uVar33,4)) * 0.0;
				fVar47 = fVar47 + (fVar58 - fVar47) * 0.0;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar58 = SQRT(fVar47 * fVar47 + fVar45 * fVar45 + fVar64 * fVar64);
				if (fVar58 <= 1e-05) {
					uVar60 = 0x3f800000;
					bVar40 = 1;
					pIVar50 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
					fVar58 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
				}
				else {
					uVar60 = 0x3f800000;
					bVar40 = 1;
					pIVar50 = CONCAT44(fVar45 / fVar58,fVar64 / fVar58);
					fVar58 = fVar47 / fVar58;
				}
				goto LAB_02960814;
			}
			uVar60 = 0x3f800000;
			if ((bVar32 & 1U) != 0) {
				bVar40 = 1;
				pIVar50 = uVar33;
				fVar58 = fVar47;
				goto LAB_02960814;
			}
			bVar40 = 0;
			bVar39 = 0;
			if ((bVar2 & 1) != 0) goto LAB_02960814;
		}
		pIVar50 = pIVar38.interfaceType;
		fVar58 = (float)pIVar38.offset;
		uVar60 = *(undefined4 *)&pIVar38.field_0xc;
		bVar40 = bVar39;
		LAB_02960814:
		value_04.w = (float)uVar60;
		value_04.z = fVar58;
		value_04._0_8_ = pIVar50;
		UnityEngine_Shader.SetGlobalVector(*(int *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[6].interfaceType,value_04);
		fVar47 = 0.0;
		if (bVar40 != 0) {
			fVar47 = (float)uVar29;
		}
		fVar58 = 0.0;
		if ((bVar2 & 1) != 0) {
			fVar58 = fVar77;
		}
		if (*(int *)&SunsetCourt_MapLook_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		sunCol_00.y = fVar51;
		sunCol_00.x = fVar44;
		sunCol_00.z = fVar70;
		SunsetCourt_MapLook.Apply(this,uVar90,mode,0.0,sunCol_00,fVar47 + (fVar58 - fVar47) * 0.0);
		fVar47 = (float)uVar18;
		fVar58 = SUB84(uVar18,4);
		fVar64 = (float)uVar19;
		fVar45 = SUB84(uVar19,4);
		value_05.x = fVar47 + ((float)uVar75 - fVar47) * 0.0;
		value_05.y = fVar58 + (SUB84(uVar75,4) - fVar58) * 0.0;
		value_05.w = fVar45 + (SUB84(uVar76,4) - fVar45) * 0.0;
		value_05.z = fVar64 + ((float)uVar76 - fVar64) * 0.0;
		UnityEngine_Shader.SetGlobalVector(SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[4].offset,value_05);
		this.applied = uVar90;
		return;
	}

	private void Awake()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		int iVar4;
		System_Collections_Generic_List_T__o *__this_00;
		UnityEngine_MaterialPropertyBlock_o *__this_01;
		UnityEngine_Light_o *pUVar5;
		System___Canon_array *pSVar6;
		UnityEngine_Transform_o *__this_02;
		UnityEngine_Material_o *pUVar7;
		MethodInfo *extraout_x1;
		System_Object_array *pSVar8;
		UnityEngine_Renderer_array *pUVar9;
		UnityEngine_Light_o **ppUVar10;
		UnityEngine_Object_o *x;
		long lVar11;
		float fVar12;
		UnityEngine_Quaternion_o UVar13;
		UnityEngine_Color_o UVar14;

		if (this.ready == false) {
			this.ready = true;
			if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Application_TypeInfo,method);
			}
			bVar3 = UnityEngine_Application.get_isPlaying();
			if (bVar3) {
				if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pMVar2 = Method_System_Collections_Generic_List<TimeOfDay>_Add__;
				__this_00 = *(System_Collections_Generic_List_T__o **) &SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets.offset;
				if (__this_00 == null) goto LAB_02960e08;
				pSVar8 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar8 == null) goto LAB_02960e08;
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pSVar8.Length) {
					__this_00._size = uVar1 + 1;
					if ((uint)pSVar8.Length <= uVar1) goto LAB_02960e0c;
					pSVar8[(int)uVar1] = this;
					func_0x02614f88(pSVar8.m_Items + (int)uVar1,this);
				}
				else {
					System_Collections_Generic_List<__Canon>.AddWithResize(__this_00,this, *(MethodInfo_35D41F4 **)(*(long *)(pMVar2 + 0x38) + 0x58));
				}
			}
			__this_01 =  func_0x02615454(UnityEngine_MaterialPropertyBlock_TypeInfo);
			UnityEngine_MaterialPropertyBlock.ctor(__this_01);
			this.mpb = __this_01;
			func_0x02614f88(&this.mpb,__this_01);
			pUVar5 = UnityEngine_RenderSettings.get_sun();
			ppUVar10 = &this.sun;
			*ppUVar10 = pUVar5;
			func_0x02614f88(ppUVar10,pUVar5);
			x = *ppUVar10;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar3 = UnityEngine_Object.op_Equality(x,null);
			if (bVar3) {
				pSVar6 = UnityEngine_Object.FindObjectsByType<__Canon>(Method_UnityEngine_Object_FindObjectsByType<Light>__);
				if (pSVar6 == null) goto LAB_02960e08;
				uVar1 = (uint)pSVar6.Length;
				if (0 < (int)uVar1) {
					lVar11 = 0;
					do {
						if (uVar1 <= (uint)lVar11) goto LAB_02960e0c;
						pUVar5 = pSVar6[lVar11];
						if (pUVar5 == null) goto LAB_02960e08;
						iVar4 = UnityEngine_Light.get_type(pUVar5);
						if (iVar4 == 1) {
							*ppUVar10 = pUVar5;
							func_0x02614f88(ppUVar10,pUVar5);
							break;
						}
						uVar1 = (uint)pSVar6.Length;
						lVar11 = lVar11 + 1;
					} while ((int)lVar11 < (int)uVar1);
				}
			}
			bVar3 = UnityEngine_Object.op_Inequality(*ppUVar10,null);
			if (bVar3) {
				if ((*ppUVar10 == null) || (__this_02 = UnityEngine_Component.get_transform(*ppUVar10), __this_02 == null)) goto LAB_02960e08;
				UVar13 = UnityEngine_Transform.get_rotation(__this_02);
				pUVar5 = this.sun;
				(this.nightRot).x = UVar13.x;
				(this.nightRot).y = UVar13.y;
				(this.nightRot).z = UVar13.z;
				(this.nightRot).w = UVar13.w;
				if (pUVar5 == null) goto LAB_02960e08;
				UVar14 = UnityEngine_Light.get_color(pUVar5);
				pUVar5 = this.sun;
				(this.nightCol).r = UVar14.r;
				(this.nightCol).g = UVar14.g;
				(this.nightCol).b = UVar14.b;
				(this.nightCol).a = UVar14.a;
				if (pUVar5 == null) goto LAB_02960e08;
				fVar12 = UnityEngine_Light.get_intensity(pUVar5);
				this.nightInt = fVar12;
				if (this.sun == null) goto LAB_02960e08;
				iVar4 = UnityEngine_Light.get_shadows(this.sun);
				this.nightShadows = iVar4;
			}
			UVar14 = UnityEngine_RenderSettings.get_ambientLight();
			pUVar9 = this.windows;
			(this.nightAmbient).r = UVar14.r;
			(this.nightAmbient).g = UVar14.g;
			(this.nightAmbient).b = UVar14.b;
			(this.nightAmbient).a = UVar14.a;
			if ((pUVar9 != null) && (pUVar9.Length != 0)) {
				if ((int)pUVar9.Length == 0) {
		LAB_02960e0c:
					ThrowIndexOutOfRangeException();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar9[0],null);
				if (bVar3) {
					pUVar9 = this.windows;
					if (pUVar9 != null) {
						if ((int)pUVar9.Length == 0) goto LAB_02960e0c;
						if (pUVar9[0] != null) {
							pUVar7 = UnityEngine_Renderer.get_sharedMaterial(pUVar9[0]);
							bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
							if (!bVar3) {
								return;
							}
							pUVar9 = this.windows;
							if (pUVar9 != null) {
								if ((int)pUVar9.Length == 0) goto LAB_02960e0c;
								if ((pUVar9[0] != null) && (pUVar7 = UnityEngine_Renderer.get_sharedMaterial(pUVar9[0]), pUVar7 != null)) {
									UVar14 = UnityEngine_Material.GetColor(pUVar7,"_BaseColor");
									(this.windowNight).r = UVar14.r;
									(this.windowNight).g = UVar14.g;
									(this.windowNight).b = UVar14.b;
									(this.windowNight).a = UVar14.a;
									return;
								}
							}
						}
					}
		LAB_02960e08:
					ThrowNullReferenceException();
				}
			}
		}
		return;
	}

	public void Init()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		int iVar4;
		System_Collections_Generic_List_T__o *__this_00;
		UnityEngine_MaterialPropertyBlock_o *__this_01;
		UnityEngine_Light_o *pUVar5;
		System___Canon_array *pSVar6;
		UnityEngine_Transform_o *__this_02;
		UnityEngine_Material_o *pUVar7;
		MethodInfo *extraout_x1;
		System_Object_array *pSVar8;
		UnityEngine_Renderer_array *pUVar9;
		UnityEngine_Light_o **ppUVar10;
		UnityEngine_Object_o *x;
		long lVar11;
		float fVar12;
		UnityEngine_Quaternion_o UVar13;
		UnityEngine_Color_o UVar14;

		if (this.ready == false) {
			this.ready = true;
			if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Application_TypeInfo,method);
			}
			bVar3 = UnityEngine_Application.get_isPlaying();
			if (bVar3) {
				if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pMVar2 = Method_System_Collections_Generic_List<TimeOfDay>_Add__;
				__this_00 = *(System_Collections_Generic_List_T__o **) &SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets.offset;
				if (__this_00 == null) goto LAB_02960e08;
				pSVar8 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar8 == null) goto LAB_02960e08;
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pSVar8.Length) {
					__this_00._size = uVar1 + 1;
					if ((uint)pSVar8.Length <= uVar1) goto LAB_02960e0c;
					pSVar8[(int)uVar1] = this;
					func_0x02614f88(pSVar8.m_Items + (int)uVar1,this);
				}
				else {
					System_Collections_Generic_List<__Canon>.AddWithResize(__this_00,this, *(MethodInfo_35D41F4 **)(*(long *)(pMVar2 + 0x38) + 0x58));
				}
			}
			__this_01 =  func_0x02615454(UnityEngine_MaterialPropertyBlock_TypeInfo);
			UnityEngine_MaterialPropertyBlock.ctor(__this_01);
			this.mpb = __this_01;
			func_0x02614f88(&this.mpb,__this_01);
			pUVar5 = UnityEngine_RenderSettings.get_sun();
			ppUVar10 = &this.sun;
			*ppUVar10 = pUVar5;
			func_0x02614f88(ppUVar10,pUVar5);
			x = *ppUVar10;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar3 = UnityEngine_Object.op_Equality(x,null);
			if (bVar3) {
				pSVar6 = UnityEngine_Object.FindObjectsByType<__Canon>(Method_UnityEngine_Object_FindObjectsByType<Light>__);
				if (pSVar6 == null) goto LAB_02960e08;
				uVar1 = (uint)pSVar6.Length;
				if (0 < (int)uVar1) {
					lVar11 = 0;
					do {
						if (uVar1 <= (uint)lVar11) goto LAB_02960e0c;
						pUVar5 = pSVar6[lVar11];
						if (pUVar5 == null) goto LAB_02960e08;
						iVar4 = UnityEngine_Light.get_type(pUVar5);
						if (iVar4 == 1) {
							*ppUVar10 = pUVar5;
							func_0x02614f88(ppUVar10,pUVar5);
							break;
						}
						uVar1 = (uint)pSVar6.Length;
						lVar11 = lVar11 + 1;
					} while ((int)lVar11 < (int)uVar1);
				}
			}
			bVar3 = UnityEngine_Object.op_Inequality(*ppUVar10,null);
			if (bVar3) {
				if ((*ppUVar10 == null) || (__this_02 = UnityEngine_Component.get_transform(*ppUVar10), __this_02 == null)) goto LAB_02960e08;
				UVar13 = UnityEngine_Transform.get_rotation(__this_02);
				pUVar5 = this.sun;
				(this.nightRot).x = UVar13.x;
				(this.nightRot).y = UVar13.y;
				(this.nightRot).z = UVar13.z;
				(this.nightRot).w = UVar13.w;
				if (pUVar5 == null) goto LAB_02960e08;
				UVar14 = UnityEngine_Light.get_color(pUVar5);
				pUVar5 = this.sun;
				(this.nightCol).r = UVar14.r;
				(this.nightCol).g = UVar14.g;
				(this.nightCol).b = UVar14.b;
				(this.nightCol).a = UVar14.a;
				if (pUVar5 == null) goto LAB_02960e08;
				fVar12 = UnityEngine_Light.get_intensity(pUVar5);
				this.nightInt = fVar12;
				if (this.sun == null) goto LAB_02960e08;
				iVar4 = UnityEngine_Light.get_shadows(this.sun);
				this.nightShadows = iVar4;
			}
			UVar14 = UnityEngine_RenderSettings.get_ambientLight();
			pUVar9 = this.windows;
			(this.nightAmbient).r = UVar14.r;
			(this.nightAmbient).g = UVar14.g;
			(this.nightAmbient).b = UVar14.b;
			(this.nightAmbient).a = UVar14.a;
			if ((pUVar9 != null) && (pUVar9.Length != 0)) {
				if ((int)pUVar9.Length == 0) {
		LAB_02960e0c:
					ThrowIndexOutOfRangeException();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar9[0],null);
				if (bVar3) {
					pUVar9 = this.windows;
					if (pUVar9 != null) {
						if ((int)pUVar9.Length == 0) goto LAB_02960e0c;
						if (pUVar9[0] != null) {
							pUVar7 = UnityEngine_Renderer.get_sharedMaterial(pUVar9[0]);
							bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
							if (!bVar3) {
								return;
							}
							pUVar9 = this.windows;
							if (pUVar9 != null) {
								if ((int)pUVar9.Length == 0) goto LAB_02960e0c;
								if ((pUVar9[0] != null) && (pUVar7 = UnityEngine_Renderer.get_sharedMaterial(pUVar9[0]), pUVar7 != null)) {
									UVar14 = UnityEngine_Material.GetColor(pUVar7,"_BaseColor");
									(this.windowNight).r = UVar14.r;
									(this.windowNight).g = UVar14.g;
									(this.windowNight).b = UVar14.b;
									(this.windowNight).a = UVar14.a;
									return;
								}
							}
						}
					}
		LAB_02960e08:
					ThrowNullReferenceException();
				}
			}
		}
		return;
	}

	private void Start()
	{
		UnityEngine_Application_c *pUVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *in_x2;
		Il2CppClass *x_00;
		float fVar3;

		SunsetCourt_TimeOfDay.Refresh(this,true,in_x2);
		fVar3 = UnityEngine_Time.get_unscaledTime();
		pUVar1 = UnityEngine_Application_TypeInfo;
		this.nextCheck = fVar3 + 10.0;
		if (*(int *)&pUVar1.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Application.get_isPlaying();
		if (((bVar2) && (this.underwater == false)) && (this.noClouds == false)) {
			if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			x_00 = SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[5].interfaceType;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(x_00,null);
			if (bVar2) {
				if (this != null) {
					x =  UnityEngine_Component.GetComponent<__Canon>(this, Method_UnityEngine_Component_GetComponent<ToonClouds>__);
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(x,null);
					if (bVar2) {
						__this_00 = UnityEngine_Component.get_gameObject(this);
						if (__this_00 == null) goto LAB_02964c5c;
						x =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<ToonClouds>__);
					}
					if (x != null) {
						x[1].m_CachedPtr = (longlong)this;
						func_0x02614f88(&x[1].m_CachedPtr,this);
						return;
					}
				}
		LAB_02964c5c:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void OnDestroy()
	{
		bool bVar1;
		System_Collections_Generic_List_T__o *__this_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		undefined8 uVar2;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		long lVar3;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;
		longlong lVar5;
		UnityEngine_Material_o *pUVar6;

		if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_TimeOfDay_TypeInfo,method);
		}
		__this_00 = *(System_Collections_Generic_List_T__o **) &SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets.offset;
		if (__this_00 != null) {
			bVar1 = System_Collections_Generic_List<__Canon>.Remove(__this_00,this,  Method_System_Collections_Generic_List<TimeOfDay>_Remove__);
			lVar3 = *(long *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets.offset;
			if (lVar3 != 0) {
				if (*(int *)(lVar3 + 0x18) == 0) {
					pIVar4 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
					SunsetCourt_TimeOfDay.Globals(*pIVar4,*pIVar4, *UnityEngine_Vector4_TypeInfo.interfaceOffsets, *pIVar4, *UnityEngine_Vector4_TypeInfo.interfaceOffsets, *pIVar4,(ulong)bVar1);
					SunsetCourt_TimeOfDay.Water(*UnityEngine_Vector4_TypeInfo.interfaceOffsets, *UnityEngine_Vector4_TypeInfo.interfaceOffsets, method_00);
					SunsetCourt_TimeOfDay.Look(*UnityEngine_Vector4_TypeInfo.interfaceOffsets, *UnityEngine_Vector4_TypeInfo.interfaceOffsets, method_01);
					if (*(int *)&SunsetCourt_MapLook_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					SunsetCourt_MapLook.Clear();
					UnityEngine_Shader.SetGlobalVector(SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[4].offset, *UnityEngine_Vector4_TypeInfo.interfaceOffsets);
					UnityEngine_Shader.SetGlobalVector(*(int *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[6].interfaceType, *UnityEngine_Vector4_TypeInfo.interfaceOffsets);
				}
				pUVar6 = this.shaftSheet;
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar6,null);
				if (bVar1) {
					UnityEngine_Object.Destroy(this.shaftSheet);
				}
				bVar1 = UnityEngine_Object.op_Inequality(this.shaftPatch,null);
				if (bVar1) {
					pUVar6 = this.shaftPatch;
					uVar2 = 0;
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
						uVar2 = extraout_x1_01;
					}
					lVar5 = 0;
					if (pUVar6 != null) {
						lVar5 = pUVar6.m_CachedPtr;
					}
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					if (pcRam00000000063b9db8 == (code *)0x0) {
						pcRam00000000063b9db8 = (code *)func_0x02614fa0(&UNK_011474be /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
					}
					(*pcRam00000000063b9db8)(0,lVar5);
					return;
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private static void Look(Vector4 fill, Vector4 shade)
	{
		undefined4 uVar1;

		if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UnityEngine_Shader.SetGlobalVector(*(int *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[4].interfaceType,fill);
		uVar1 = *(undefined4 *) ((long)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[4].interfaceType + 4);
		if (pcRam00000000063b8e40 == (code *)0x0) {
			pcRam00000000063b8e40 = (code *)func_0x02614fa0(&UNK_0111d32f /* constant table: int[] {1953066581, 1735279993, 778399337, 1684105299} */,0);
		}
		(*pcRam00000000063b8e40)(uVar1,&stack0xffffffffffffffd0);
		return;
	}

	private static void Globals(Vector3 amb, Vector3 sunCol, Vector4 tod, Vector3 skyRefl, Vector4 haze, Vector3 skyHi)
	{
		undefined4 uVar1;
		UnityEngine_Vector4_o value;
		UnityEngine_Vector4_o value_00;
		UnityEngine_Vector4_o value_01;

		if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		value.w = 0.0;
		value._0_12_ = amb;
		UnityEngine_Shader.SetGlobalVector(*(int *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[1].interfaceType,value);
		value_00.w = 0.0;
		value_00._0_12_ = sunCol;
		UnityEngine_Shader.SetGlobalVector(*(int *)((long)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[1].interfaceType + 4), value_00);
		UnityEngine_Shader.SetGlobalVector(SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[1].offset,tod);
		value_01.w = 0.0;
		value_01._0_12_ = skyRefl;
		UnityEngine_Shader.SetGlobalVector(*(int *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[1].field_0xc,value_01);
		UnityEngine_Shader.SetGlobalVector(*(int *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[2].interfaceType,haze);
		uVar1 = *(undefined4 *) ((long)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[2].interfaceType + 4);
		if (pcRam00000000063b8e40 == (code *)0x0) {
			pcRam00000000063b8e40 = (code *)func_0x02614fa0(&UNK_0111d32f /* constant table: int[] {1953066581, 1735279993, 778399337, 1684105299} */,0);
		}
		(*pcRam00000000063b8e40)(uVar1,&stack0xffffffffffffffd0);
		return;
	}

	private Vector4 CloudsFor(int mode)
	{
		SunsetCourt_TimeOfDay_c *pSVar1;
		bool bVar2;
		UnityEngine_GameObject_o *__this_00;
		System_String_o *scene;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		Il2CppClass *pIVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		float fVar6;
		UnityEngine_Vector4_o UVar7;
		UnityEngine_SceneManagement_Scene_o UStack_48;

		UStack_48.m_Handle.m_Value.m_rawData = (UnityEngine_SceneManagement_SceneHandle_o)(UnityEngine_EntityId_o)0x0;
		if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[5].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(pIVar3,null);
		if (bVar2) {
			pIVar3 =  UnityEngine_Resources.Load<__Canon>("CW_CloudNoise", Method_UnityEngine_Resources_Load<Texture2D>__);
			pSVar1 = SunsetCourt_TimeOfDay_TypeInfo;
			SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[5].interfaceType = pIVar3;
			func_0x02614f88(pSVar1.interfaceOffsets + 5,pIVar3);
		}
		bVar2 = UnityEngine_Object.op_Inequality( SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[5].interfaceType, 0x0);
		if (bVar2) {
			UnityEngine_Shader.SetGlobalTexture(*(int *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[4].field_0xc,  SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[5].interfaceType);
		}
		if (mode == 1) {
			uVar4 = 0x3f800000;
			fVar6 = 0.42;
			uVar5 = 0x3f59999a;
		}
		else if (mode == 2) {
			__this_00 = UnityEngine_Component.get_gameObject(this);
			UStack_48 = UnityEngine_GameObject.get_scene(__this_00);
			scene = UnityEngine_SceneManagement_Scene.get_name(&UStack_48);
			method_00 = extraout_x1;
			if (*(int *)&SunsetCourt_Style_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_Style_TypeInfo);
				method_00 = extraout_x1_00;
			}
			SunsetCourt_Style.V3(scene,method_00);
			uVar4 = 0x3f800000;
			fVar6 = 0.26;
			uVar5 = 0x3e3851ec;
		}
		else {
			uVar4 = 0;
			if (mode == 3) {
				fVar6 = 0.38;
				uVar5 = 0x3ee66666;
			}
			else {
				fVar6 = 0.32;
				uVar5 = 0x3e19999a;
			}
		}
		if (((this.underwater != false) || (this.noClouds != false)) || (bVar2 = UnityEngine_Object.op_Equality( SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[5].interfaceType, 0x0), bVar2)) {
			fVar6 = 0.0;
			uVar5 = 0;
		}
		if (this.indoor != false) {
			fVar6 = fVar6 * 0.7;
		}
		UVar7.z = (this.sunAzimuth + 105.0) * 0.017453292;
		UVar7.y = (float)uVar5;
		UVar7.x = fVar6;
		UVar7.w = (float)uVar4;
		return UVar7;
	}

	private static void Water(Vector4 water, Vector4 caustic)
	{
		undefined4 uVar1;

		if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UnityEngine_Shader.SetGlobalVector(SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[5].offset,water);
		uVar1 = *(undefined4 *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[5].field_0xc;
		if (pcRam00000000063b8e40 == (code *)0x0) {
			pcRam00000000063b8e40 = (code *)func_0x02614fa0(&UNK_0111d32f /* constant table: int[] {1953066581, 1735279993, 778399337, 1684105299} */,0);
		}
		(*pcRam00000000063b8e40)(uVar1,&stack0xffffffffffffffd0);
		return;
	}

	private static Vector3 V(float r, float g, float b)
	{
		UnityEngine_Vector3_o UVar1;

		UVar1.y = g;
		UVar1.x = r;
		UVar1.z = b;
		return UVar1;
	}

	private static Vector3 Mul(Vector3 a, Vector3 b)
	{
		UnityEngine_Vector3_o UVar1;

		UVar1.x = a.x * b.x;
		UVar1.y = a.y * b.y;
		UVar1.z = a.z * b.z;
		return UVar1;
	}

	public static void Sea(int mode, out Color fog, out float density, out Vector3 tint, out float caustic)
	{
		int iVar1;
		float fVar2;
		undefined8 uVar3;
		float fVar4;

		if (mode == 1) {
			fVar2 = 0.65;
			fog.b = 0.44;
			fog.a = 1.0;
			fog.r = 0.12;
			fog.g = 0.37;
			fVar4 = 0.92;
			*density = 0.012;
			uVar3 = 0x3f6147ae3f59999a;
		LAB_02961828:
			iVar1 = *(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc;
		}
		else {
			if (mode == 3) {
				fVar2 = 0.25;
				fog.b = 0.3;
				fog.a = 1.0;
				fog.r = 0.05;
				fog.g = 0.18;
				*density = 0.013;
				uVar3 = 0x3f59999a3f19999a;
			}
			else {
				if (mode == 2) {
					fVar2 = 1.0;
					fog.b = 0.58;
					fog.a = 1.0;
					fog.r = 0.1;
					fog.g = 0.52;
					fVar4 = 1.02;
					*density = 0.0105;
					uVar3 = 0x3f7ae1483f1eb852;
					goto LAB_02961828;
				}
				fVar2 = 0.0;
				fog.b = 0.11;
				fog.a = 1.0;
				fog.r = 0.016;
				fog.g = 0.06;
				*density = 0.0135;
				uVar3 = 0x3f6666663f333333;
			}
			iVar1 = *(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc;
			fVar4 = 1.05;
		}
		if (iVar1 == 0) {
			func_0x02615088();
		}
		tint.x = (float)(int)uVar3;
		tint.y = (float)(int)((ulong)uVar3 >> 0x20);
		tint.z = fVar4;
		*caustic = fVar2;
		return;
	}

	private Vector3 SunDir(float elevation, float azimuthOffset = 0)
	{
		UnityEngine_Vector3_o UVar1;
		float fStack_30;
		float fStack_2c;
		float fStack_28;
		undefined4 uStack_24;

		func_0x05c33a10((this.sunAzimuth + azimuthOffset) * 0.017453292,&fStack_2c,&fStack_30);
		func_0x05c33a10(elevation * 0.017453292,&uStack_24,&fStack_28);
		UVar1.z = fStack_28 * fStack_30;
		UVar1.x = fStack_28 * fStack_2c;
		UVar1.y = (float)uStack_24;
		return UVar1;
	}

	public void Apply(int mode)
	{
		uint uVar1;
		byte bVar2;
		uint mode_00;
		UnityEngine_Vector4_o tod;
		UnityEngine_Vector3_o skyRefl;
		UnityEngine_Vector4_o haze;
		UnityEngine_Vector3_o skyHi;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined8 uVar6;
		undefined4 uVar7;
		undefined8 uVar8;
		undefined4 uVar9;
		undefined8 uVar10;
		undefined8 uVar11;
		undefined8 uVar12;
		undefined8 uVar13;
		undefined8 uVar14;
		undefined8 uVar15;
		undefined8 uVar16;
		undefined8 uVar17;
		undefined8 uVar18;
		undefined8 uVar19;
		undefined8 uVar20;
		undefined8 uVar21;
		undefined8 uVar22;
		undefined8 uVar23;
		undefined8 uVar24;
		undefined8 uVar25;
		undefined8 uVar26;
		undefined8 uVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		undefined4 uVar31;
		bool bVar32;
		undefined8 uVar33;
		bool bVar34;
		SunsetCourt_TimeOfDay_c *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x0;
		MethodInfo *extraout_x0_00;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *pMVar35;
		MethodInfo *in_x3;
		ulong uVar36;
		UnityEngine_Texture_array *pUVar37;
		Il2CppRuntimeInterfaceOffsetPair *pIVar38;
		byte bVar39;
		byte bVar40;
		UnityEngine_Object_o *pUVar41;
		UnityEngine_Renderer_array *pUVar42;
		ulong uVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		undefined8 uVar47;
		ulong uVar48;
		uint mode_01;
		float fVar50;
		Il2CppClass *pIVar49;
		float fVar51;
		float fVar52;
		float fVar53;
		float fVar54;
		float fVar55;
		float fVar56;
		float fVar57;
		float fVar58;
		float fVar59;
		undefined4 uVar60;
		float fVar61;
		float fVar62;
		float fVar63;
		float fVar64;
		undefined8 uVar65;
		undefined8 uVar66;
		float fVar67;
		float fVar68;
		float fVar69;
		float fVar70;
		float fVar71;
		float fVar72;
		float fVar73;
		float fVar74;
		undefined8 uVar75;
		undefined8 uVar76;
		float fVar77;
		undefined8 uVar78;
		undefined8 uVar79;
		undefined8 uVar80;
		undefined8 uVar81;
		float fVar82;
		undefined8 uVar83;
		float fVar84;
		float fVar85;
		undefined8 uVar86;
		float fVar87;
		float fVar88;
		float fVar89;
		UnityEngine_Vector3_o amb;
		UnityEngine_Vector3_o sunCol;
		UnityEngine_Vector4_o fill;
		UnityEngine_Vector4_o water;
		UnityEngine_Color_o value;
		UnityEngine_Quaternion_o value_00;
		UnityEngine_Color_o value_01;
		UnityEngine_Color_o value_02;
		UnityEngine_Color_o value_03;
		UnityEngine_Vector4_o value_04;
		UnityEngine_Vector4_o value_05;
		UnityEngine_Vector4_o shade;
		UnityEngine_Vector4_o caustic;
		UnityEngine_Vector3_o sunCol_00;
		float fStack_214;
		undefined1 auStack_1a0 [236];
		float fStack_b4;
		UnityEngine_Quaternion_o UStack_b0;

		pMVar35 = (ulong)(uint)mode;
		method_04 = pMVar35;
		SunsetCourt_TimeOfDay.Init(this,pMVar35);
		uVar47 = NEON_smin(CONCAT44(mode,mode),0x300000003,4);
		uVar48 = NEON_smax(uVar47,0,4);
		mode_01 = (uint)(uVar48 >> 0x20);
		mode_00 = (uint)uVar48;
		this.lastA = (int)uVar48;
		this.lastB = (int)(uVar48 >> 0x20);
		this.lastT = 0.0;
		SunsetCourt_TimeOfDay.Make(auStack_1a0,this,mode_00,method_04);
		fVar59 = fStack_b4;
		uVar33 = auStack_1a0._228_8_;
		bVar32 = auStack_1a0[0xd0];
		uVar31 = auStack_1a0._204_4_;
		uVar30 = auStack_1a0._200_4_;
		uVar29 = auStack_1a0._196_4_;
		uVar28 = auStack_1a0._192_4_;
		uVar27 = auStack_1a0._184_8_;
		uVar26 = auStack_1a0._176_8_;
		uVar25 = auStack_1a0._168_8_;
		uVar24 = auStack_1a0._160_8_;
		uVar23 = auStack_1a0._152_8_;
		uVar22 = auStack_1a0._144_8_;
		uVar21 = auStack_1a0._136_8_;
		uVar20 = auStack_1a0._128_8_;
		uVar19 = auStack_1a0._120_8_;
		uVar18 = auStack_1a0._112_8_;
		uVar17 = auStack_1a0._104_8_;
		uVar16 = auStack_1a0._96_8_;
		uVar15 = auStack_1a0._88_8_;
		uVar14 = auStack_1a0._80_8_;
		uVar13 = auStack_1a0._72_8_;
		uVar12 = auStack_1a0._64_8_;
		uVar11 = auStack_1a0._56_8_;
		uVar10 = auStack_1a0._48_8_;
		uVar9 = auStack_1a0._44_4_;
		uVar8 = auStack_1a0._36_8_;
		uVar7 = auStack_1a0._32_4_;
		uVar6 = auStack_1a0._24_8_;
		uVar5 = auStack_1a0._20_4_;
		uVar4 = auStack_1a0._16_4_;
		uVar3 = auStack_1a0._12_4_;
		uVar60 = auStack_1a0._8_4_;
		uVar47 = auStack_1a0._0_8_;
		fStack_214 = (float)auStack_1a0._44_4_;
		pIVar49 = auStack_1a0._228_8_;
		uVar65 = auStack_1a0._160_8_;
		uVar66 = auStack_1a0._168_8_;
		uVar75 = auStack_1a0._112_8_;
		uVar76 = auStack_1a0._120_8_;
		uVar78 = auStack_1a0._144_8_;
		uVar79 = auStack_1a0._152_8_;
		uVar80 = auStack_1a0._128_8_;
		uVar81 = auStack_1a0._136_8_;
		uVar83 = auStack_1a0._176_8_;
		uVar86 = auStack_1a0._184_8_;
		fVar57 = fStack_b4;
		fVar64 = (float)auStack_1a0._204_4_;
		fVar45 = (float)auStack_1a0._200_4_;
		fVar54 = (float)auStack_1a0._192_4_;
		fVar77 = (float)auStack_1a0._196_4_;
		bVar2 = auStack_1a0[0xd0];
		if (mode_00 != mode_01) {
			SunsetCourt_TimeOfDay.Make(auStack_1a0,this,mode_01,method_04);
			fStack_214 = (float)auStack_1a0._44_4_;
			pIVar49 = auStack_1a0._228_8_;
			uVar65 = auStack_1a0._160_8_;
			uVar66 = auStack_1a0._168_8_;
			uVar75 = auStack_1a0._112_8_;
			uVar76 = auStack_1a0._120_8_;
			uVar78 = auStack_1a0._144_8_;
			uVar79 = auStack_1a0._152_8_;
			uVar80 = auStack_1a0._128_8_;
			uVar81 = auStack_1a0._136_8_;
			uVar83 = auStack_1a0._176_8_;
			uVar86 = auStack_1a0._184_8_;
			fVar57 = fStack_b4;
			fVar64 = (float)auStack_1a0._204_4_;
			fVar45 = (float)auStack_1a0._200_4_;
			fVar54 = (float)auStack_1a0._192_4_;
			fVar77 = (float)auStack_1a0._196_4_;
			bVar2 = auStack_1a0[0xd0];
		}
		fVar82 = (float)uVar14;
		fVar84 = SUB84(uVar14,4);
		fVar85 = (float)uVar15;
		fVar87 = SUB84(uVar15,4);
		fVar44 = (float)uVar16;
		fVar50 = SUB84(uVar16,4);
		fVar70 = (float)uVar17;
		fVar63 = SUB84(uVar17,4);
		fVar74 = (float)auStack_1a0._8_4_ - (float)uVar60;
		fVar68 = (float)uVar47;
		fVar72 = (float)auStack_1a0._0_8_;
		fVar73 = SUB84(auStack_1a0._0_8_,4);
		fVar69 = SUB84(uVar47,4);
		fVar71 = (float)auStack_1a0._12_4_ - (float)uVar3;
		fVar88 = (float)uVar6;
		fVar89 = SUB84(uVar6,4);
		fVar56 = (float)uVar8;
		fVar67 = SUB84(uVar8,4);
		fVar58 = (float)uVar10;
		fVar61 = SUB84(uVar10,4);
		fVar62 = (float)uVar11;
		fVar55 = SUB84(uVar11,4);
		fVar46 = (float)uVar12;
		fVar51 = SUB84(uVar12,4);
		fVar52 = (float)uVar13;
		fVar53 = SUB84(uVar13,4);
		shade.x = fVar82 + ((float)auStack_1a0._80_8_ - fVar82) * 0.0;
		shade.y = fVar84 + (SUB84(auStack_1a0._80_8_,4) - fVar84) * 0.0;
		shade.w = fVar87 + (SUB84(auStack_1a0._88_8_,4) - fVar87) * 0.0;
		shade.z = fVar85 + ((float)auStack_1a0._88_8_ - fVar85) * 0.0;
		fill.y = fVar50 + (SUB84(auStack_1a0._96_8_,4) - fVar50) * 0.0;
		fill.x = fVar44 + ((float)auStack_1a0._96_8_ - fVar44) * 0.0;
		fill.w = fVar63 + (SUB84(auStack_1a0._104_8_,4) - fVar63) * 0.0;
		fill.z = fVar70 + ((float)auStack_1a0._104_8_ - fVar70) * 0.0;
		method_00 = SunsetCourt_TimeOfDay_TypeInfo;
		if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		amb.x = fVar68 + (fVar72 - fVar68) * 0.0;
		amb.y = fVar69 + (fVar73 - fVar69) * 0.0;
		fVar44 = (float)uVar3 + fVar71 * 0.0;
		fVar50 = (float)uVar4 + ((float)auStack_1a0._16_4_ - (float)uVar4) * 0.0;
		sunCol.y = fVar50;
		sunCol.x = fVar44;
		fVar70 = (float)uVar5 + ((float)auStack_1a0._20_4_ - (float)uVar5) * 0.0;
		skyRefl.y = fVar89 + (SUB84(auStack_1a0._24_8_,4) - fVar89) * 0.0;
		skyRefl.x = fVar88 + ((float)auStack_1a0._24_8_ - fVar88) * 0.0;
		skyHi.y = fVar67 + (SUB84(auStack_1a0._36_8_,4) - fVar67) * 0.0;
		skyHi.x = fVar56 + ((float)auStack_1a0._36_8_ - fVar56) * 0.0;
		tod.y = fVar61 + (SUB84(auStack_1a0._48_8_,4) - fVar61) * 0.0;
		tod.x = fVar58 + ((float)auStack_1a0._48_8_ - fVar58) * 0.0;
		fVar55 = fVar55 + (SUB84(auStack_1a0._56_8_,4) - fVar55) * 0.0;
		tod.w = fVar55;
		tod.z = fVar62 + ((float)auStack_1a0._56_8_ - fVar62) * 0.0;
		haze.y = fVar51 + (SUB84(auStack_1a0._64_8_,4) - fVar51) * 0.0;
		haze.x = fVar46 + ((float)auStack_1a0._64_8_ - fVar46) * 0.0;
		haze.w = fVar53 + (SUB84(auStack_1a0._72_8_,4) - fVar53) * 0.0;
		haze.z = fVar52 + ((float)auStack_1a0._72_8_ - fVar52) * 0.0;
		SunsetCourt_TimeOfDay.Look(fill,shade,method_00);
		if (this.underwater == false) {
			SunsetCourt_TimeOfDay.Water(*UnityEngine_Vector4_TypeInfo.interfaceOffsets, *UnityEngine_Vector4_TypeInfo.interfaceOffsets,method_01);
			pMVar35 = extraout_x0_00;
		}
		else {
			fVar51 = (float)uVar26;
			fVar52 = SUB84(uVar26,4);
			fVar53 = (float)uVar27;
			fVar56 = SUB84(uVar27,4);
			fVar51 = fVar51 + ((float)uVar83 - fVar51) * 0.0;
			fVar52 = fVar52 + (SUB84(uVar83,4) - fVar52) * 0.0;
			fVar53 = fVar53 + ((float)uVar86 - fVar53) * 0.0;
			fVar67 = (float)uVar30 + (fVar45 - (float)uVar30) * 0.0;
			water.x = UnityEngine_Mathf.GammaToLinearSpace(fVar51);
			fVar45 = UnityEngine_Mathf.GammaToLinearSpace(fVar52);
			fVar46 = UnityEngine_Mathf.GammaToLinearSpace(fVar53);
			caustic.x = (float)uVar31 + (fVar64 - (float)uVar31) * 0.0;
			water.y = fVar45;
			water.w = fVar67;
			water.z = fVar46;
			caustic.y = 0.42;
			caustic.z = 0.55;
			caustic.w = 0.0;
			SunsetCourt_TimeOfDay.Water(water,caustic,method_02);
			UnityEngine_RenderSettings.set_fog(true);
			UnityEngine_RenderSettings.set_fogMode(2);
			value.g = fVar52;
			value.r = fVar51;
			value.a = fVar56 + (SUB84(uVar86,4) - fVar56) * 0.0;
			value.b = fVar53;
			UnityEngine_RenderSettings.set_fogColor(value);
			UnityEngine_RenderSettings.set_fogDensity(fVar67);
			pMVar35 = extraout_x0;
		}
		skyRefl.z = (float)uVar7 + ((float)auStack_1a0._32_4_ - (float)uVar7) * 0.0;
		skyHi.z = (float)uVar9 + (fStack_214 - (float)uVar9) * 0.0;
		amb.z = (float)uVar60 + fVar74 * 0.0;
		sunCol.z = fVar70;
		SunsetCourt_TimeOfDay.Globals(amb,sunCol,tod,skyRefl,haze,skyHi,pMVar35);
		pUVar41 = this.sun;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pMVar35 = 0x0;
		bVar34 = UnityEngine_Object.op_Inequality(pUVar41,null);
		if (bVar34) {
			if (this.sun == null) goto LAB_02960a50;
			__this_00 = UnityEngine_Component.get_transform(this.sun);
			pMVar35 = 0x0;
			auStack_1a0._8_4_ = (undefined4)auStack_1a0._220_8_;
			auStack_1a0._12_4_ = SUB84(auStack_1a0._220_8_,4);
			auStack_1a0._0_8_ = auStack_1a0._212_8_;
			value_00 = UnityEngine_Quaternion.Internal_Slerp(auStack_1a0,&UStack_b0,0.0);
			if (__this_00 == null) goto LAB_02960a50;
			UnityEngine_Transform.set_rotation(__this_00,value_00);
			if (this.sun == null) goto LAB_02960a50;
			fVar64 = (float)uVar20;
			fVar45 = SUB84(uVar20,4);
			fVar46 = (float)uVar21;
			fVar51 = SUB84(uVar21,4);
			value_01.r = fVar64 + ((float)uVar80 - fVar64) * 0.0;
			value_01.g = fVar45 + (SUB84(uVar80,4) - fVar45) * 0.0;
			value_01.a = fVar51 + (SUB84(uVar81,4) - fVar51) * 0.0;
			value_01.b = fVar46 + ((float)uVar81 - fVar46) * 0.0;
			UnityEngine_Light.set_color(this.sun,value_01);
			if (this.sun == null) goto LAB_02960a50;
			UnityEngine_Light.set_intensity(this.sun,(float)uVar28 + (fVar54 - (float)uVar28) * 0.0);
		}
		fVar64 = (float)uVar22;
		fVar45 = SUB84(uVar22,4);
		fVar54 = (float)uVar23;
		fVar46 = SUB84(uVar23,4);
		value_02.r = fVar64 + ((float)uVar78 - fVar64) * 0.0;
		value_02.g = fVar45 + (SUB84(uVar78,4) - fVar45) * 0.0;
		value_02.a = fVar46 + (SUB84(uVar79,4) - fVar46) * 0.0;
		value_02.b = fVar54 + ((float)uVar79 - fVar54) * 0.0;
		UnityEngine_RenderSettings.set_ambientLight(value_02);
		if (this.indoor != false) {
			pUVar42 = this.windows;
			if ((pUVar42 != null) && (0 < (int)pUVar42.Length)) {
				uVar43 = 0;
				uVar36 = pUVar42.Length & 0xffffffff;
				fVar64 = (float)uVar24;
				fVar45 = SUB84(uVar24,4);
				fVar54 = (float)uVar25;
				fVar46 = SUB84(uVar25,4);
				value_03.r = fVar64 + ((float)uVar65 - fVar64) * 0.0;
				do {
					if (uVar36 <= uVar43) goto LAB_02960a54;
					pUVar41 = pUVar42[uVar43];
					pMVar35 = 0x0;
					bVar34 = UnityEngine_Object.op_Equality(pUVar41,null);
					if (!bVar34) {
						if (pUVar41 == null) goto LAB_02960a50;
						UnityEngine_Renderer.GetPropertyBlock(pUVar41,this.mpb);
						if (this.mpb == null) goto LAB_02960a50;
						value_03.g = fVar45 + (SUB84(uVar65,4) - fVar45) * 0.0;
						value_03.a = fVar46 + (SUB84(uVar66,4) - fVar46) * 0.0;
						value_03.b = fVar54 + ((float)uVar66 - fVar54) * 0.0;
						UnityEngine_MaterialPropertyBlock.SetColor(this.mpb,"_BaseColor",value_03);
						pMVar35 = 0x0;
						UnityEngine_Renderer.SetPropertyBlock(pUVar41,this.mpb);
					}
					uVar1 = (uint)pUVar42.Length;
					uVar36 = (ulong)uVar1;
					uVar43 = uVar43 + 1;
				} while ((long)uVar43 < (long)(int)uVar1);
			}
			if (mode_00 != this.shaftMode) {
				this.shaftMode = mode_00;
				SunsetCourt_TimeOfDay.Shafts(this,mode_00,pMVar35);
			}
		}
		SunsetCourt_TimeOfDay.SetSky(this,mode_00,mode_01,0.0,in_x3);
		SunsetCourt_TimeOfDay.SkylineDark(this,fVar55,method_03);
		if ((((this.indoor == false) && (bVar34 = UnityEngine_Object.op_Inequality(this.mirror,null), bVar34)) && (pUVar37 = this.mirrorTex, pUVar37 != null)) && (uVar1 = (uint)pUVar37.Length, (int)mode_00 < (int)uVar1)) {
			if (uVar1 <= mode_00) {
		LAB_02960a54:
				ThrowIndexOutOfRangeException();
			}
			bVar34 = UnityEngine_Object.op_Inequality(pUVar37[uVar48 & 0xffffffff], 0x0);
			if (bVar34) {
				if (this.mirror == null) {
		LAB_02960a50:
					ThrowNullReferenceException();
				}
				UnityEngine_Renderer.GetPropertyBlock(this.mirror,this.mpb);
				pUVar37 = this.mirrorTex;
				if (pUVar37 == null) goto LAB_02960a50;
				if ((uint)pUVar37.Length <= mode_00) goto LAB_02960a54;
				if (this.mpb == null) goto LAB_02960a50;
				UnityEngine_MaterialPropertyBlock.SetTexture(this.mpb,"_Refl",pUVar37[uVar48 & 0xffffffff]);
				if (this.mirror == null) goto LAB_02960a50;
				UnityEngine_Renderer.SetPropertyBlock(this.mirror,this.mpb);
			}
		}
		bVar39 = bVar32 & 1;
		pIVar38 = UnityEngine_Vector4_TypeInfo.interfaceOffsets;
		if (this.indoor == false) {
			if (((bVar32 & 1U) != 0) && ((bVar2 & 1) != 0)) {
				fVar64 = (float)uVar33 + (SUB84(pIVar49,0) - (float)uVar33) * 0.0;
				fVar45 = SUB84(uVar33,4) + ((float)((ulong)pIVar49 >> 0x20) - SUB84(uVar33,4)) * 0.0;
				fVar59 = fVar59 + (fVar57 - fVar59) * 0.0;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar57 = SQRT(fVar59 * fVar59 + fVar45 * fVar45 + fVar64 * fVar64);
				if (fVar57 <= 1e-05) {
					uVar60 = 0x3f800000;
					bVar40 = 1;
					pIVar49 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
					fVar57 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
				}
				else {
					uVar60 = 0x3f800000;
					bVar40 = 1;
					pIVar49 = CONCAT44(fVar45 / fVar57,fVar64 / fVar57);
					fVar57 = fVar59 / fVar57;
				}
				goto LAB_02960814;
			}
			uVar60 = 0x3f800000;
			if ((bVar32 & 1U) != 0) {
				bVar40 = 1;
				pIVar49 = uVar33;
				fVar57 = fVar59;
				goto LAB_02960814;
			}
			bVar40 = 0;
			bVar39 = 0;
			if ((bVar2 & 1) != 0) goto LAB_02960814;
		}
		pIVar49 = pIVar38.interfaceType;
		fVar57 = (float)pIVar38.offset;
		uVar60 = *(undefined4 *)&pIVar38.field_0xc;
		bVar40 = bVar39;
		LAB_02960814:
		value_04.w = (float)uVar60;
		value_04.z = fVar57;
		value_04._0_8_ = pIVar49;
		UnityEngine_Shader.SetGlobalVector(*(int *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[6].interfaceType,value_04);
		fVar59 = 0.0;
		if (bVar40 != 0) {
			fVar59 = (float)uVar29;
		}
		fVar57 = 0.0;
		if ((bVar2 & 1) != 0) {
			fVar57 = fVar77;
		}
		if (*(int *)&SunsetCourt_MapLook_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		sunCol_00.y = fVar50;
		sunCol_00.x = fVar44;
		sunCol_00.z = fVar70;
		SunsetCourt_MapLook.Apply(this,mode_00,mode_01,0.0,sunCol_00,fVar59 + (fVar57 - fVar59) * 0.0);
		fVar59 = (float)uVar18;
		fVar57 = SUB84(uVar18,4);
		fVar64 = (float)uVar19;
		fVar45 = SUB84(uVar19,4);
		value_05.x = fVar59 + ((float)uVar75 - fVar59) * 0.0;
		value_05.y = fVar57 + (SUB84(uVar75,4) - fVar57) * 0.0;
		value_05.w = fVar45 + (SUB84(uVar76,4) - fVar45) * 0.0;
		value_05.z = fVar64 + ((float)uVar76 - fVar64) * 0.0;
		UnityEngine_Shader.SetGlobalVector(SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[4].offset,value_05);
		this.applied = mode_00;
		return;
	}

	private TimeOfDay.Preset Make(int mode)
	{
		uint uVar1;
		uint uVar2;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		UnityEngine_GameObject_o *__this_00;
		System_String_o *scene;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *in_x5;
		Il2CppRuntimeInterfaceOffsetPair *pIVar7;
		float fVar8;
		float fVar9;
		undefined4 uVar10;
		Il2CppClass *pIVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		float fVar15;
		float fVar16;
		undefined4 uVar17;
		undefined8 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		undefined8 uVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		UnityEngine_Vector4_o UVar26;
		UnityEngine_Quaternion_o UVar27;
		undefined8 uStack_1e0;
		undefined8 uStack_1d8;
		float fStack_1c4;
		undefined8 uStack_1b8;
		float fStack_1ac;
		float fStack_1a8;
		float fStack_1a4;
		undefined8 uStack_198;
		undefined8 uStack_190;
		undefined8 uStack_180;
		undefined8 uStack_178;
		undefined8 uStack_170;
		undefined8 uStack_168;
		float fStack_154;
		float fStack_150;
		float fStack_14c;
		float fStack_148;
		float fStack_144;
		UnityEngine_Vector3_o UStack_140;
		float fStack_134;
		UnityEngine_Color_o UStack_130;
		UnityEngine_SceneManagement_Scene_o UStack_120;
		undefined2 uStack_114;
		undefined1 uStack_112;
		UnityEngine_Color_o UStack_110;
		undefined8 uStack_100;
		float fStack_f8;
		float fStack_f4;
		float fStack_f0;
		float fStack_ec;
		Il2CppClass *pIStack_e8;
		float fStack_e0;
		undefined4 uStack_dc;
		undefined4 uStack_d8;
		undefined4 uStack_d4;
		Il2CppClass *pIStack_d0;
		undefined8 uStack_c8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		UnityEngine_Vector3_o UStack_a8;
		UnityEngine_Vector3_o UStack_9c;

		UStack_130.b = 0.0;
		UStack_130.a = 0.0;
		UStack_120.m_Handle.m_Value.m_rawData = (UnityEngine_SceneManagement_SceneHandle_o)(UnityEngine_EntityId_o)0x0;
		UStack_140.z = 0.0;
		fStack_134 = 0.0;
		UStack_130.r = 0.0;
		UStack_130.g = 0.0;
		UStack_140.x = 0.0;
		UStack_140.y = 0.0;
		fStack_144 = 0.0;
		fStack_f8 = 0.0;
		fStack_f4 = 0.0;
		uStack_100 = 0x0;
		pIStack_e8 = 0x0;
		fStack_f0 = 0.0;
		fStack_ec = 0.0;
		uStack_d8 = 0;
		uStack_d4 = 0;
		fStack_e0 = 0.0;
		uStack_dc = 0;
		uStack_c8 = 0;
		pIStack_d0 = 0x0;
		uStack_b8 = 0;
		uStack_c0 = 0;
		UStack_110.r = 0.0;
		UStack_110.g = 0.0;
		UStack_110.b = 0.0;
		UStack_110.a = 0.0;
		uStack_112 = 0;
		uStack_114 = 0;
		if (mode == 3) {
			if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fStack_f8 = 0.2;
			uStack_100 = 0x3de147ae3dcccccd;
			bVar6 = false;
			bVar5 = false;
			bVar4 = false;
			bVar3 = false;
			uStack_1b8 = 0;
			fStack_ec = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
			pIVar11 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
			fStack_e0 = 0.55;
			uStack_dc = 0x3df5c28f;
			pIStack_e8 = 0x3e8f5c293eae147b;
			fStack_f4 = SUB84(pIVar11,0);
			fStack_f0 = (float)((ulong)pIVar11 >> 0x20);
			uStack_198 = 0x3e99999a3fa8f5c3;
			uVar18 = 0x3f570a3d3f570a3d;
			uStack_170 = 0x3f3851ec3f3851ec;
			uStack_168 = 0x3f8000003f800000;
			uStack_c0 = 0x3e851eb83eae147b;
			uStack_c8 = 0x3ee666663e99999a;
			uStack_178 = 0x3f8000003f2e147b;
			uVar22 = 0x3f0000003f051eb8;
			pIStack_d0 = 0x3e19999a3df5c28f;
			uStack_d8 = 0x3e0f5c29;
			uStack_d4 = 0x3eb851ec;
			fStack_1c4 = 0.0;
			uStack_b8 = 0x3b51b7173eeb851f;
			uStack_190 = 0x42b400003f1eb852;
		}
		else if (mode == 2) {
			if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fStack_f8 = 0.52;
			fStack_f4 = 1.2;
			uStack_100 = 0x3ec7ae143ea8f5c3;
			pIStack_e8 = 0x3f28f5c33f000000;
			fStack_f0 = 1.12;
			fStack_ec = 0.98;
			uStack_d8 = 0x3f000000;
			uStack_d4 = 0x3f5c28f6;
			fStack_e0 = 0.86;
			uStack_dc = 0x3e99999a;
			uStack_c8 = 0x3f8000003f800000;
			pIStack_d0 = 0x3f4000003f1eb852;
			uStack_b8 = 0x3b09a0273f666666;
			uStack_c0 = 0x3f428f5c3f28f5c3;
			__this_00 = UnityEngine_Component.get_gameObject(this);
			UStack_120 = UnityEngine_GameObject.get_scene(__this_00);
			scene = UnityEngine_SceneManagement_Scene.get_name(&UStack_120);
			method_00 = extraout_x1;
			if (*(int *)&SunsetCourt_Style_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_Style_TypeInfo);
				method_00 = extraout_x1_00;
			}
			SunsetCourt_Style.V3(scene,method_00);
			bVar5 = false;
			fStack_f0 = 1.2;
			fStack_ec = 0.94;
			uStack_dc = 0x3da3d70a;
			uStack_d8 = 0x3e75c28f;
			uStack_170 = 0x3f6b851f3f800000;
			uStack_168 = 0x3f8000003f47ae14;
			uStack_198 = 0x3e851eb83f9eb852;
			uVar18 = 0x3f75c28f3f570a3d;
			uStack_178 = 0x3f8000003f6147ae;
			uVar22 = 0x3f4a3d713f3d70a4;
			uStack_b8 = 0x3a9d49523f666666;
			uStack_c0 = 0x3f35c28f3f19999a;
			bVar4 = false;
			fStack_f8 = 0.46;
			fStack_f4 = 1.44;
			uStack_100 = 0x3eae147b3e947ae1;
			uStack_1b8 = 0;
			fStack_1c4 = 0.0;
			uStack_190 = 0x425800003fb9999a;
			bVar6 = true;
			bVar3 = true;
			uStack_d4 = 0x3f333333;
		}
		else if (mode == 1) {
			if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar5 = false;
			fStack_f8 = 0.28;
			fStack_f4 = 1.25;
			uStack_100 = 0x3e75c28f3e99999a;
			pIStack_e8 = 0x3f051eb83f733333;
			fStack_f0 = 0.66;
			fStack_ec = 0.36;
			uStack_d8 = 0x3e99999a;
			uStack_d4 = 0x3f051eb8;
			fStack_e0 = 0.4;
			uStack_dc = 0x3eb851ec;
			uStack_198 = 0x3e99999a3fa66666;
			uVar18 = 0x3f4ccccd3f5c28f6;
			bVar3 = false;
			uStack_170 = 0x3f23d70a3f800000;
			uStack_168 = 0x3f8000003ed70a3d;
			uStack_178 = 0x3f8000003f0f5c29;
			uVar22 = 0x3f0000003f1eb852;
			uStack_1b8 = 0;
			fStack_1c4 = 0.0;
			uStack_190 = 0x41c000003f933333;
			bVar6 = true;
			bVar4 = true;
			uStack_c8 = 0x3f4000003f3851ec;
			pIStack_d0 = 0x3f0ccccd3ed70a3d;
			uStack_b8 = 0x3b6bedfa3ecccccd;
			uStack_c0 = 0x3f0000003f5c28f6;
		}
		else {
			pIVar7 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			uStack_100 = pIVar7.interfaceType;
			fStack_f8 = (float)pIVar7.offset;
			fStack_f4 = SUB84(pIVar7.interfaceType,0);
			fStack_f0 = (float)((ulong)pIVar7.interfaceType >> 0x20);
			uStack_c8 = *(undefined8 *)&UnityEngine_Vector4_TypeInfo.interfaceOffsets.offset;
			pIStack_d0 = UnityEngine_Vector4_TypeInfo.interfaceOffsets.interfaceType;
			pIStack_e8 = pIVar7.interfaceType;
			fStack_e0 = (float)pIVar7.offset;
			fStack_ec = fStack_f8;
			if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			uStack_170._0_4_ = (this.nightCol).r;
			uStack_170._4_4_ = (this.nightCol).g;
			uStack_168._0_4_ = (this.nightCol).b;
			uStack_168._4_4_ = (this.nightCol).a;
			uStack_178._0_4_ = (this.nightAmbient).b;
			uStack_178._4_4_ = (this.nightAmbient).a;
			uVar22._0_4_ = (this.nightAmbient).r;
			uVar22._4_4_ = (this.nightAmbient).g;
			bVar6 = false;
			uStack_dc = 0x3d4ccccd;
			uStack_d8 = 0x3d75c28f;
			uStack_b8 = 0x3b2a64c33e051eb8;
			uStack_c0 = 0x3d851eb83d8f5c29;
			uStack_190 = CONCAT44(0x42b40000,this.nightInt);
			uStack_d4 = 0x3e0f5c29;
			uStack_198 = 0x3e99999a3fb33333;
			uVar18 = 0x3f6666663f4ccccd;
			if (mode == 0) {
				bVar4 = false;
				uStack_1b8 = 0x3e428f5c3dc28f5c;
				fStack_1c4 = 0.075;
				bVar3 = false;
				bVar5 = true;
			}
			else {
				bVar5 = false;
				bVar4 = false;
				uStack_1b8 = 0;
				fStack_1c4 = 0.0;
				bVar3 = false;
			}
		}
		if (this.underwater == false) {
			fVar25 = 1.0;
		}
		else {
			pIVar7 = UnityEngine_Vector4_TypeInfo.interfaceOffsets;
			fStack_1c4 = *(float *)&pIVar7.interfaceType;
			fVar25 = *(float *)&pIVar7.field_0xc;
			uStack_1b8 = *(undefined8 *)((long)&pIVar7.interfaceType + 4);
		}
		UVar26 = SunsetCourt_TimeOfDay.CloudsFor(this,mode,method);
		fVar23 = (this.nightRot).x;
		fStack_1a4 = (this.nightRot).y;
		fStack_1a8 = (this.nightRot).z;
		fStack_1ac = (this.nightRot).w;
		fVar8 = (float)((ulong)uStack_170 >> 0x20);
		uStack_180._0_4_ = (float)uVar22;
		uStack_180._4_4_ = (float)((ulong)uVar22 >> 0x20);
		fVar24 = (float)((ulong)uStack_190 >> 0x20);
		if (this.indoor == false) {
			uStack_b8 = CONCAT44(uStack_b8._4_4_ * this.hazeScale,(undefined4)uStack_b8);
			if (this.underwater == false) {
				fVar9 = 0.0;
				fVar8 = 0.0;
				uStack_180 = uVar22;
			}
			else {
				SunsetCourt_TimeOfDay.Sea(mode,&UStack_130,&fStack_134,&UStack_140,&fStack_144,in_x5);
				fVar16 = UStack_140.y;
				fVar9 = UStack_140.x;
				fStack_f8 = UStack_140.z * fStack_f8;
				fStack_f4 = fVar9 * fStack_f4;
				fStack_f0 = fVar16 * fStack_f0;
				fStack_ec = UStack_140.z * fStack_ec;
				fStack_e0 = UStack_140.z * fStack_e0 * 0.6;
				uStack_100 =  CONCAT44(fVar16 * (float)((ulong)uStack_100 >> 0x20),fVar9 * SUB84(uStack_100,0));
				pIStack_e8 =  CONCAT44(fVar16 * (float)((ulong)pIStack_e8 >> 0x20) * 0.6, fVar9 * SUB84(pIStack_e8,0) * 0.6);
				if (!bVar5) {
					uStack_178 = CONCAT44(0x3f800000,UStack_140.z * (float)uStack_178);
					uVar22 = CONCAT44(fVar16 * uStack_180._4_4_,fVar9 * (float)uStack_180);
				}
				uStack_180 = uVar22;
				uStack_168 = CONCAT44(0x3f800000,UStack_140.z * (float)uStack_168);
				uStack_170 = CONCAT44(fVar16 * fVar8,fVar9 * (float)uStack_170);
				fVar8 = UnityEngine_Mathf.GammaToLinearSpace(UStack_130.r);
				fVar9 = UnityEngine_Mathf.GammaToLinearSpace(UStack_130.g);
				fVar16 = UnityEngine_Mathf.GammaToLinearSpace(UStack_130.b);
				uStack_c0 = CONCAT44(fVar9,fVar8);
				uStack_b8 = CONCAT44(fStack_134,fVar16);
				UStack_110.b = UStack_130.b;
				UStack_110.a = UStack_130.a;
				UStack_110.r = UStack_130.r;
				UStack_110.g = UStack_130.g;
				fVar9 = fStack_134;
				fVar8 = fStack_144;
			}
			uStack_1d8 = 0;
			uStack_1e0 = 0;
			if (bVar6) {
				fVar23 = -70.0;
				if (!bVar3) {
					fVar23 = 0.0;
				}
				func_0x05c33a10((fVar23 + this.sunAzimuth) * 0.017453292,&fStack_150,&fStack_154);
				func_0x05c33a10(fVar24 * 0.017453292,&fStack_148,&fStack_14c);
				UStack_9c.x = -(fStack_14c * fStack_150);
				UStack_9c.y = -fStack_148;
				UStack_9c.z = -(fStack_14c * fStack_154);
				fVar24 = fStack_14c * fStack_150;
				pIVar7 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				fVar16 = fStack_14c * fStack_154;
				UStack_a8.x = (float)pIVar7[1].offset;
				UStack_a8.y = *(float *)&pIVar7[1].field_0xc;
				UStack_a8.z = *(float *)&pIVar7[2].interfaceType;
				UVar27 = UnityEngine_Quaternion.Internal_LookRotation(&UStack_9c,&UStack_a8);
				fStack_1ac = UVar27.w;
				fStack_1a8 = UVar27.z;
				fStack_1a4 = UVar27.y;
				fVar23 = UVar27.x;
				goto LAB_02962194;
			}
		}
		else {
			fVar9 = 0.0;
			fVar25 = 0.3;
			fVar16 = 0.62;
			if (!bVar3) {
				fVar16 = 0.24;
			}
			if (mode != 3) {
				fVar25 = 0.0;
			}
			if (1 < mode - 1U) {
				fVar16 = fVar25;
			}
			pIStack_d0 =  CONCAT44((float)((ulong)pIStack_d0 >> 0x20) * 0.2,SUB84(pIStack_d0,0) * 0.25);
			pIVar7 = UnityEngine_Vector4_TypeInfo.interfaceOffsets;
			fStack_e0 = fStack_e0 * 0.15;
			pIStack_e8 =  CONCAT44((float)((ulong)pIStack_e8 >> 0x20) * 0.15,SUB84(pIStack_e8,0) * 0.15);
			uStack_100 =  CONCAT44((float)((ulong)uStack_100 >> 0x20) * fVar16,SUB84(uStack_100,0) * fVar16);
			uStack_1b8 = *(undefined8 *)((long)&pIVar7.interfaceType + 4);
			fStack_f8 = fVar16 * fStack_f8;
			fStack_1c4 = *(float *)&pIVar7.interfaceType;
			fVar25 = *(float *)&pIVar7.field_0xc;
			fVar16 = fVar16 * 1.4;
			pIVar11 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
			fStack_ec = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
			fStack_f4 = SUB84(pIVar11,0);
			fStack_f0 = (float)((ulong)pIVar11 >> 0x20);
			uVar13 = (this.nightAmbient).b;
			uVar14 = (this.nightAmbient).a;
			uVar10 = (this.nightAmbient).r;
			uVar12 = (this.nightAmbient).g;
			fVar15 = 0.0;
			if ((0.0 <= fVar16) && (fVar15 = fVar16, 1.0 < fVar16)) {
				fVar15 = 1.0;
			}
			uStack_178._4_4_ = (float)((ulong)uStack_178 >> 0x20);
			uVar20 = (this.nightCol).b;
			uVar21 = (this.nightCol).a;
			uVar17 = (this.nightCol).r;
			uVar19 = (this.nightCol).g;
			uVar1 = -(uint)bVar3;
			uStack_198 = CONCAT44((float)((ulong)uStack_198 >> 0x20) * 0.5,(int)uStack_198);
			uVar2 = -(uint)(bVar3 || bVar4);
			bVar6 = false;
			uStack_170 = CONCAT44((float)uVar19 + (fVar8 - (float)uVar19) * 0.35, (float)uVar17 + ((float)uStack_170 - (float)uVar17) * 0.35);
			uStack_168 = CONCAT44((float)uVar21 + ((float)((ulong)uStack_168 >> 0x20) - (float)uVar21) * 0.35, (float)uVar20 + ((float)uStack_168 - (float)uVar20) * 0.35);
			uStack_190 = CONCAT44(fVar24,this.nightInt);
			uStack_b8 = CONCAT44(uStack_b8._4_4_ * this.hazeScale,(undefined4)uStack_b8);
			uStack_178 = CONCAT44((float)uVar14 + (uStack_178._4_4_ - (float)uVar14) * fVar15, (float)uVar13 + ((float)uStack_178 - (float)uVar13) * fVar15);
			uStack_180 = CONCAT44((float)uVar12 + (uStack_180._4_4_ - (float)uVar12) * fVar15, (float)uVar10 + ((float)uStack_180 - (float)uVar10) * fVar15);
			if ((!bVar3 && !bVar4) && (mode != 3)) {
				uStack_1d8._0_4_ = (this.windowNight).b;
				uStack_1d8._4_4_ = (this.windowNight).a;
				uStack_1e0._0_4_ = (this.windowNight).r;
				uStack_1e0._4_4_ = (this.windowNight).g;
				fVar8 = 0.0;
				fVar24 = 0.0;
				fVar16 = 0.0;
				bVar6 = false;
				fStack_148 = 0.0;
				goto LAB_02962194;
			}
			uStack_1d8 = CONCAT44(0x3f800000, uVar1 & 0x7f2b62df ^ 0x3f3851ec ^ (uVar1 & 0x7f2b62df ^ 0x90a42f) & ~uVar2);
			uStack_1e0 = CONCAT44(uVar1 & 0x66f1bc ^ 0x3f8a3d71 ^ (uVar1 & 0x66f1bc ^ 0xec5b17) & ~uVar2, uVar1 & 0x200000 ^ 0x3fe00000 ^ (uVar1 & 0x200000 ^ 0xbc28f6) & ~uVar2);
			fVar8 = 0.0;
		}
		fVar24 = 0.0;
		fVar16 = 0.0;
		fStack_148 = 0.0;
		LAB_02962194:
		func_0x05c33a00(__return_storage_ptr__,&uStack_100,0x50);
		(__return_storage_ptr__.fill).w = fVar25;
		(__return_storage_ptr__.clouds).x = UVar26.x;
		(__return_storage_ptr__.shade).z = (float)(undefined4)uStack_198;
		(__return_storage_ptr__.shade).w = (float)uStack_198._4_4_;
		(__return_storage_ptr__.shade).x = (float)(int)uVar18;
		(__return_storage_ptr__.shade).y = (float)(int)((ulong)uVar18 >> 0x20);
		__return_storage_ptr__.fogDensity = fVar9;
		__return_storage_ptr__.caustic = fVar8;
		(__return_storage_ptr__.fill).x = fStack_1c4;
		__return_storage_ptr__.sunUp = bVar6;
		(__return_storage_ptr__.fill).y = (float)(undefined4)uStack_1b8;
		(__return_storage_ptr__.fill).z = (float)uStack_1b8._4_4_;
		__return_storage_ptr__.field_0xd3 = uStack_112;
		*(undefined2 *)&__return_storage_ptr__.field_0xd1 = uStack_114;
		(__return_storage_ptr__.clouds).y = UVar26.y;
		(__return_storage_ptr__.clouds).z = UVar26.z;
		(__return_storage_ptr__.clouds).w = UVar26.w;
		(__return_storage_ptr__.sunDir).x = fVar24;
		(__return_storage_ptr__.sunDir).y = fStack_148;
		(__return_storage_ptr__.sunDir).z = fVar16;
		(__return_storage_ptr__.lightCol).b = (float)(undefined4)uStack_168;
		(__return_storage_ptr__.lightCol).a = (float)uStack_168._4_4_;
		(__return_storage_ptr__.lightCol).r = (float)(undefined4)uStack_170;
		(__return_storage_ptr__.lightCol).g = (float)uStack_170._4_4_;
		(__return_storage_ptr__.ambient).b = (float)uStack_178;
		(__return_storage_ptr__.ambient).a = uStack_178._4_4_;
		(__return_storage_ptr__.ambient).r = (float)uStack_180;
		(__return_storage_ptr__.ambient).g = uStack_180._4_4_;
		(__return_storage_ptr__.window).b = (float)(undefined4)uStack_1d8;
		(__return_storage_ptr__.window).a = (float)uStack_1d8._4_4_;
		(__return_storage_ptr__.window).r = (float)(undefined4)uStack_1e0;
		(__return_storage_ptr__.window).g = (float)uStack_1e0._4_4_;
		(__return_storage_ptr__.fog).b = UStack_110.b;
		(__return_storage_ptr__.fog).a = UStack_110.a;
		(__return_storage_ptr__.fog).r = UStack_110.r;
		(__return_storage_ptr__.fog).g = UStack_110.g;
		__return_storage_ptr__.lightInt = (float)(undefined4)uStack_190;
		__return_storage_ptr__.elev = (float)uStack_190._4_4_;
		(__return_storage_ptr__.rot).x = fVar23;
		(__return_storage_ptr__.rot).y = fStack_1a4;
		(__return_storage_ptr__.rot).z = fStack_1a8;
		(__return_storage_ptr__.rot).w = fStack_1ac;
		return;
	}

	public void ApplyBlend(int a, int b, float t)
	{
		uint mode;
		uint uVar1;
		byte bVar2;
		uint mode_00;
		UnityEngine_Vector4_o tod;
		UnityEngine_Vector3_o skyRefl;
		UnityEngine_Vector4_o haze;
		UnityEngine_Vector3_o skyHi;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined8 uVar6;
		undefined4 uVar7;
		undefined8 uVar8;
		undefined4 uVar9;
		undefined8 uVar10;
		undefined8 uVar11;
		undefined8 uVar12;
		undefined8 uVar13;
		undefined8 uVar14;
		undefined8 uVar15;
		undefined8 uVar16;
		undefined8 uVar17;
		undefined8 uVar18;
		undefined8 uVar19;
		undefined8 uVar20;
		undefined8 uVar21;
		undefined8 uVar22;
		undefined8 uVar23;
		undefined8 uVar24;
		undefined8 uVar25;
		undefined8 uVar26;
		undefined8 uVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		undefined4 uVar31;
		bool bVar32;
		undefined8 uVar33;
		bool bVar34;
		SunsetCourt_TimeOfDay_c *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x0;
		MethodInfo *extraout_x0_00;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *pMVar35;
		ulong uVar36;
		UnityEngine_Texture_array *pUVar37;
		Il2CppRuntimeInterfaceOffsetPair *pIVar38;
		byte bVar39;
		byte bVar40;
		UnityEngine_Object_o *pUVar41;
		UnityEngine_Renderer_array *pUVar42;
		ulong uVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		undefined8 uVar48;
		uint mode_01;
		float fVar50;
		float fVar51;
		Il2CppClass *pIVar49;
		float fVar52;
		float fVar53;
		float fVar54;
		float fVar55;
		float fVar56;
		float fVar57;
		float fVar58;
		float fVar59;
		float fVar60;
		float fVar61;
		float fVar62;
		float fVar63;
		float fVar64;
		float fVar65;
		float fVar66;
		undefined4 uVar67;
		float fVar68;
		float fVar69;
		float fVar70;
		float fVar71;
		float fVar72;
		undefined8 uVar73;
		undefined8 uVar74;
		float fVar75;
		float fVar76;
		float fVar77;
		float fVar78;
		float fVar79;
		float fVar80;
		float fVar81;
		float fVar82;
		float fVar83;
		undefined8 uVar84;
		undefined8 uVar85;
		float fVar86;
		float fVar87;
		undefined8 uVar88;
		undefined8 uVar89;
		undefined8 uVar90;
		undefined8 uVar91;
		float fVar92;
		float fVar93;
		float fVar94;
		undefined8 uVar95;
		float fVar96;
		undefined8 uVar97;
		float fVar98;
		float fVar99;
		float fVar100;
		UnityEngine_Vector3_o amb;
		UnityEngine_Vector4_o fill;
		UnityEngine_Vector4_o water;
		UnityEngine_Color_o value;
		UnityEngine_Quaternion_o value_00;
		UnityEngine_Color_o value_01;
		UnityEngine_Color_o value_02;
		UnityEngine_Color_o value_03;
		UnityEngine_Vector4_o value_04;
		UnityEngine_Vector4_o value_05;
		UnityEngine_Vector3_o sunCol;
		UnityEngine_Vector4_o shade;
		UnityEngine_Vector4_o caustic;
		UnityEngine_Vector3_o sunCol_00;
		float fStack_214;
		undefined1 auStack_1a0 [236];
		float fStack_b4;
		UnityEngine_Quaternion_o UStack_b0;

		method_04 = (ulong)(uint)b;
		pMVar35 = (ulong)(uint)a;
		SunsetCourt_TimeOfDay.Init(this,pMVar35);
		uVar48 = NEON_smin(CONCAT44(b,a),0x300000003,4);
		uVar48 = NEON_smax(uVar48,0,4);
		mode_01 = (uint)((ulong)uVar48 >> 0x20);
		mode_00 = (uint)uVar48;
		fVar62 = 0.0;
		if (((0.0 <= t) && (mode_00 != mode_01)) && (fVar62 = t, 1.0 < t)) {
			fVar62 = 1.0;
		}
		this.lastA = (int)uVar48;
		this.lastB = (int)((ulong)uVar48 >> 0x20);
		this.lastT = fVar62;
		SunsetCourt_TimeOfDay.Make(auStack_1a0,this,mode_00,method_04);
		fVar66 = fStack_b4;
		uVar33 = auStack_1a0._228_8_;
		bVar32 = auStack_1a0[0xd0];
		uVar31 = auStack_1a0._204_4_;
		uVar30 = auStack_1a0._200_4_;
		uVar29 = auStack_1a0._196_4_;
		uVar28 = auStack_1a0._192_4_;
		uVar27 = auStack_1a0._184_8_;
		uVar26 = auStack_1a0._176_8_;
		uVar25 = auStack_1a0._168_8_;
		uVar24 = auStack_1a0._160_8_;
		uVar23 = auStack_1a0._152_8_;
		uVar22 = auStack_1a0._144_8_;
		uVar21 = auStack_1a0._136_8_;
		uVar20 = auStack_1a0._128_8_;
		uVar19 = auStack_1a0._120_8_;
		uVar18 = auStack_1a0._112_8_;
		uVar17 = auStack_1a0._104_8_;
		uVar16 = auStack_1a0._96_8_;
		uVar15 = auStack_1a0._88_8_;
		uVar14 = auStack_1a0._80_8_;
		uVar13 = auStack_1a0._72_8_;
		uVar12 = auStack_1a0._64_8_;
		uVar11 = auStack_1a0._56_8_;
		uVar10 = auStack_1a0._48_8_;
		uVar9 = auStack_1a0._44_4_;
		uVar8 = auStack_1a0._36_8_;
		uVar7 = auStack_1a0._32_4_;
		uVar6 = auStack_1a0._24_8_;
		uVar5 = auStack_1a0._20_4_;
		uVar4 = auStack_1a0._16_4_;
		uVar3 = auStack_1a0._12_4_;
		uVar67 = auStack_1a0._8_4_;
		uVar48 = auStack_1a0._0_8_;
		fStack_214 = (float)auStack_1a0._44_4_;
		pIVar49 = auStack_1a0._228_8_;
		uVar73 = auStack_1a0._160_8_;
		uVar74 = auStack_1a0._168_8_;
		uVar84 = auStack_1a0._112_8_;
		uVar85 = auStack_1a0._120_8_;
		uVar88 = auStack_1a0._144_8_;
		uVar89 = auStack_1a0._152_8_;
		uVar90 = auStack_1a0._128_8_;
		uVar91 = auStack_1a0._136_8_;
		uVar95 = auStack_1a0._176_8_;
		uVar97 = auStack_1a0._184_8_;
		fVar63 = fStack_b4;
		fVar71 = (float)auStack_1a0._204_4_;
		fVar72 = (float)auStack_1a0._200_4_;
		fVar58 = (float)auStack_1a0._192_4_;
		fVar86 = (float)auStack_1a0._196_4_;
		bVar2 = auStack_1a0[0xd0];
		if (mode_00 != mode_01) {
			SunsetCourt_TimeOfDay.Make(auStack_1a0,this,mode_01,method_04);
			fStack_214 = (float)auStack_1a0._44_4_;
			pIVar49 = auStack_1a0._228_8_;
			uVar73 = auStack_1a0._160_8_;
			uVar74 = auStack_1a0._168_8_;
			uVar84 = auStack_1a0._112_8_;
			uVar85 = auStack_1a0._120_8_;
			uVar88 = auStack_1a0._144_8_;
			uVar89 = auStack_1a0._152_8_;
			uVar90 = auStack_1a0._128_8_;
			uVar91 = auStack_1a0._136_8_;
			uVar95 = auStack_1a0._176_8_;
			uVar97 = auStack_1a0._184_8_;
			fVar63 = fStack_b4;
			fVar71 = (float)auStack_1a0._204_4_;
			fVar72 = (float)auStack_1a0._200_4_;
			fVar58 = (float)auStack_1a0._192_4_;
			fVar86 = (float)auStack_1a0._196_4_;
			bVar2 = auStack_1a0[0xd0];
		}
		fVar57 = 0.0;
		if ((0.0 <= fVar62) && (fVar57 = fVar62, 1.0 < fVar62)) {
			fVar57 = 1.0;
		}
		fVar79 = 0.0;
		if ((0.0 <= fVar62) && (fVar79 = fVar62, 1.0 < fVar62)) {
			fVar79 = 1.0;
		}
		fVar60 = 0.0;
		if ((0.0 <= fVar62) && (fVar60 = fVar62, 1.0 < fVar62)) {
			fVar60 = 1.0;
		}
		fVar87 = 0.0;
		if ((0.0 <= fVar62) && (fVar87 = fVar62, 1.0 < fVar62)) {
			fVar87 = 1.0;
		}
		fVar92 = 0.0;
		if ((0.0 <= fVar62) && (fVar92 = fVar62, 1.0 < fVar62)) {
			fVar92 = 1.0;
		}
		fVar46 = 0.0;
		if ((0.0 <= fVar62) && (fVar46 = fVar62, 1.0 < fVar62)) {
			fVar46 = 1.0;
		}
		fVar45 = 0.0;
		if ((0.0 <= fVar62) && (fVar45 = fVar62, 1.0 < fVar62)) {
			fVar45 = 1.0;
		}
		fVar51 = 0.0;
		if ((0.0 <= fVar62) && (fVar51 = fVar62, 1.0 < fVar62)) {
			fVar51 = 1.0;
		}
		fVar94 = 0.0;
		if ((0.0 <= fVar62) && (fVar94 = fVar62, 1.0 < fVar62)) {
			fVar94 = 1.0;
		}
		fVar47 = (float)uVar14;
		fVar76 = SUB84(uVar14,4);
		fVar96 = (float)uVar15;
		fVar98 = SUB84(uVar15,4);
		fVar54 = (float)uVar16;
		fVar55 = SUB84(uVar16,4);
		fVar56 = (float)uVar17;
		fVar70 = SUB84(uVar17,4);
		fVar75 = 0.0;
		if ((0.0 <= fVar62) && (fVar75 = fVar62, 1.0 < fVar62)) {
			fVar75 = 1.0;
		}
		fVar83 = (float)auStack_1a0._8_4_ - (float)uVar67;
		fVar77 = (float)uVar48;
		fVar81 = (float)auStack_1a0._0_8_;
		fVar82 = SUB84(auStack_1a0._0_8_,4);
		fVar78 = SUB84(uVar48,4);
		fVar80 = (float)auStack_1a0._12_4_ - (float)uVar3;
		fVar99 = (float)uVar6;
		fVar100 = SUB84(uVar6,4);
		fVar61 = (float)uVar8;
		fVar64 = SUB84(uVar8,4);
		fVar65 = (float)uVar10;
		fVar68 = SUB84(uVar10,4);
		fVar69 = (float)uVar11;
		fVar59 = SUB84(uVar11,4);
		fVar44 = (float)uVar12;
		fVar50 = SUB84(uVar12,4);
		fVar52 = (float)uVar13;
		fVar53 = SUB84(uVar13,4);
		fVar93 = 0.0;
		if ((0.0 <= fVar62) && (fVar93 = fVar62, 1.0 < fVar62)) {
			fVar93 = 1.0;
		}
		shade.x = fVar47 + ((float)auStack_1a0._80_8_ - fVar47) * fVar45;
		shade.y = fVar76 + (SUB84(auStack_1a0._80_8_,4) - fVar76) * fVar45;
		shade.w = fVar98 + (SUB84(auStack_1a0._88_8_,4) - fVar98) * fVar45;
		shade.z = fVar96 + ((float)auStack_1a0._88_8_ - fVar96) * fVar45;
		fill.y = fVar55 + (SUB84(auStack_1a0._96_8_,4) - fVar55) * fVar51;
		fill.x = fVar54 + ((float)auStack_1a0._96_8_ - fVar54) * fVar51;
		fill.w = fVar70 + (SUB84(auStack_1a0._104_8_,4) - fVar70) * fVar51;
		fill.z = fVar56 + ((float)auStack_1a0._104_8_ - fVar56) * fVar51;
		mode = mode_00;
		if (0.5 <= fVar62) {
			mode = mode_01;
		}
		method_00 = SunsetCourt_TimeOfDay_TypeInfo;
		if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		amb.x = fVar77 + (fVar81 - fVar77) * fVar57;
		amb.y = fVar78 + (fVar82 - fVar78) * fVar57;
		fVar45 = (float)uVar3 + fVar80 * fVar79;
		fVar51 = (float)uVar4 + ((float)auStack_1a0._16_4_ - (float)uVar4) * fVar79;
		sunCol.y = fVar51;
		sunCol.x = fVar45;
		fVar79 = (float)uVar5 + ((float)auStack_1a0._20_4_ - (float)uVar5) * fVar79;
		skyRefl.y = fVar100 + (SUB84(auStack_1a0._24_8_,4) - fVar100) * fVar60;
		skyRefl.x = fVar99 + ((float)auStack_1a0._24_8_ - fVar99) * fVar60;
		skyHi.y = fVar64 + (SUB84(auStack_1a0._36_8_,4) - fVar64) * fVar87;
		skyHi.x = fVar61 + ((float)auStack_1a0._36_8_ - fVar61) * fVar87;
		tod.y = fVar68 + (SUB84(auStack_1a0._48_8_,4) - fVar68) * fVar92;
		tod.x = fVar65 + ((float)auStack_1a0._48_8_ - fVar65) * fVar92;
		fVar59 = fVar59 + (SUB84(auStack_1a0._56_8_,4) - fVar59) * fVar92;
		tod.w = fVar59;
		tod.z = fVar69 + ((float)auStack_1a0._56_8_ - fVar69) * fVar92;
		haze.y = fVar50 + (SUB84(auStack_1a0._64_8_,4) - fVar50) * fVar46;
		haze.x = fVar44 + ((float)auStack_1a0._64_8_ - fVar44) * fVar46;
		haze.w = fVar53 + (SUB84(auStack_1a0._72_8_,4) - fVar53) * fVar46;
		haze.z = fVar52 + ((float)auStack_1a0._72_8_ - fVar52) * fVar46;
		SunsetCourt_TimeOfDay.Look(fill,shade,method_00);
		if (this.underwater == false) {
			SunsetCourt_TimeOfDay.Water(*UnityEngine_Vector4_TypeInfo.interfaceOffsets, *UnityEngine_Vector4_TypeInfo.interfaceOffsets,method_01);
			pMVar35 = extraout_x0_00;
		}
		else {
			fVar92 = 0.0;
			if ((0.0 <= fVar62) && (fVar92 = fVar62, 1.0 < fVar62)) {
				fVar92 = 1.0;
			}
			fVar54 = (float)uVar26;
			fVar55 = SUB84(uVar26,4);
			fVar56 = (float)uVar27;
			fVar70 = SUB84(uVar27,4);
			fVar54 = fVar54 + ((float)uVar95 - fVar54) * fVar92;
			fVar55 = fVar55 + (SUB84(uVar95,4) - fVar55) * fVar92;
			fVar56 = fVar56 + ((float)uVar97 - fVar56) * fVar92;
			fVar46 = 0.0;
			if ((0.0 <= fVar62) && (fVar46 = fVar62, 1.0 < fVar62)) {
				fVar46 = 1.0;
			}
			fVar76 = (float)uVar30 + (fVar72 - (float)uVar30) * fVar46;
			water.x = UnityEngine_Mathf.GammaToLinearSpace(fVar54);
			fVar46 = UnityEngine_Mathf.GammaToLinearSpace(fVar55);
			fVar47 = UnityEngine_Mathf.GammaToLinearSpace(fVar56);
			fVar72 = 0.0;
			if ((0.0 <= fVar62) && (fVar72 = fVar62, 1.0 < fVar62)) {
				fVar72 = 1.0;
			}
			caustic.x = (float)uVar31 + (fVar71 - (float)uVar31) * fVar72;
			water.y = fVar46;
			water.w = fVar76;
			water.z = fVar47;
			caustic.y = 0.42;
			caustic.z = 0.55;
			caustic.w = 0.0;
			SunsetCourt_TimeOfDay.Water(water,caustic,method_02);
			UnityEngine_RenderSettings.set_fog(true);
			UnityEngine_RenderSettings.set_fogMode(2);
			value.g = fVar55;
			value.r = fVar54;
			value.a = fVar70 + (SUB84(uVar97,4) - fVar70) * fVar92;
			value.b = fVar56;
			UnityEngine_RenderSettings.set_fogColor(value);
			UnityEngine_RenderSettings.set_fogDensity(fVar76);
			pMVar35 = extraout_x0;
		}
		skyRefl.z = (float)uVar7 + ((float)auStack_1a0._32_4_ - (float)uVar7) * fVar60;
		skyHi.z = (float)uVar9 + (fStack_214 - (float)uVar9) * fVar87;
		amb.z = (float)uVar67 + fVar83 * fVar57;
		sunCol.z = fVar79;
		SunsetCourt_TimeOfDay.Globals(amb,sunCol,tod,skyRefl,haze,skyHi,pMVar35);
		pUVar41 = this.sun;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pMVar35 = 0x0;
		bVar34 = UnityEngine_Object.op_Inequality(pUVar41,null);
		if (bVar34) {
			if (this.sun == null) goto LAB_02960a50;
			__this_00 = UnityEngine_Component.get_transform(this.sun);
			pMVar35 = 0x0;
			auStack_1a0._8_4_ = (undefined4)auStack_1a0._220_8_;
			auStack_1a0._12_4_ = SUB84(auStack_1a0._220_8_,4);
			auStack_1a0._0_8_ = auStack_1a0._212_8_;
			value_00 = UnityEngine_Quaternion.Internal_Slerp(auStack_1a0,&UStack_b0,fVar62);
			if (__this_00 == null) goto LAB_02960a50;
			UnityEngine_Transform.set_rotation(__this_00,value_00);
			if (this.sun == null) goto LAB_02960a50;
			fVar71 = (float)uVar20;
			fVar72 = SUB84(uVar20,4);
			fVar57 = (float)uVar21;
			fVar60 = SUB84(uVar21,4);
			value_01.r = fVar71 + ((float)uVar90 - fVar71) * fVar94;
			value_01.g = fVar72 + (SUB84(uVar90,4) - fVar72) * fVar94;
			value_01.a = fVar60 + (SUB84(uVar91,4) - fVar60) * fVar94;
			value_01.b = fVar57 + ((float)uVar91 - fVar57) * fVar94;
			UnityEngine_Light.set_color(this.sun,value_01);
			if (this.sun == null) goto LAB_02960a50;
			UnityEngine_Light.set_intensity(this.sun,(float)uVar28 + (fVar58 - (float)uVar28) * fVar93);
		}
		fVar71 = (float)uVar22;
		fVar72 = SUB84(uVar22,4);
		fVar58 = (float)uVar23;
		fVar57 = SUB84(uVar23,4);
		value_02.r = fVar71 + ((float)uVar88 - fVar71) * fVar75;
		value_02.g = fVar72 + (SUB84(uVar88,4) - fVar72) * fVar75;
		value_02.a = fVar57 + (SUB84(uVar89,4) - fVar57) * fVar75;
		value_02.b = fVar58 + ((float)uVar89 - fVar58) * fVar75;
		UnityEngine_RenderSettings.set_ambientLight(value_02);
		if (this.indoor != false) {
			fVar71 = 0.0;
			if ((0.0 <= fVar62) && (fVar71 = fVar62, 1.0 < fVar62)) {
				fVar71 = 1.0;
			}
			pUVar42 = this.windows;
			if ((pUVar42 != null) && (0 < (int)pUVar42.Length)) {
				uVar43 = 0;
				uVar36 = pUVar42.Length & 0xffffffff;
				fVar72 = (float)uVar24;
				fVar58 = SUB84(uVar24,4);
				fVar57 = (float)uVar25;
				fVar60 = SUB84(uVar25,4);
				value_03.r = fVar72 + ((float)uVar73 - fVar72) * fVar71;
				do {
					if (uVar36 <= uVar43) goto LAB_02960a54;
					pUVar41 = pUVar42[uVar43];
					pMVar35 = 0x0;
					bVar34 = UnityEngine_Object.op_Equality(pUVar41,null);
					if (!bVar34) {
						if (pUVar41 == null) goto LAB_02960a50;
						UnityEngine_Renderer.GetPropertyBlock(pUVar41,this.mpb);
						if (this.mpb == null) goto LAB_02960a50;
						value_03.g = fVar58 + (SUB84(uVar73,4) - fVar58) * fVar71;
						value_03.a = fVar60 + (SUB84(uVar74,4) - fVar60) * fVar71;
						value_03.b = fVar57 + ((float)uVar74 - fVar57) * fVar71;
						UnityEngine_MaterialPropertyBlock.SetColor(this.mpb,"_BaseColor",value_03);
						pMVar35 = 0x0;
						UnityEngine_Renderer.SetPropertyBlock(pUVar41,this.mpb);
					}
					uVar1 = (uint)pUVar42.Length;
					uVar36 = (ulong)uVar1;
					uVar43 = uVar43 + 1;
				} while ((long)uVar43 < (long)(int)uVar1);
			}
			if (mode != this.shaftMode) {
				this.shaftMode = mode;
				SunsetCourt_TimeOfDay.Shafts(this,mode,pMVar35);
			}
		}
		SunsetCourt_TimeOfDay.SetSky(this,mode_00,mode_01,fVar62,method);
		SunsetCourt_TimeOfDay.SkylineDark(this,fVar59,method_03);
		if ((((this.indoor == false) && (bVar34 = UnityEngine_Object.op_Inequality(this.mirror,null), bVar34)) && (pUVar37 = this.mirrorTex, pUVar37 != null)) && (uVar1 = (uint)pUVar37.Length, (int)mode < (int)uVar1)) {
			if (uVar1 <= mode) {
		LAB_02960a54:
				ThrowIndexOutOfRangeException();
			}
			bVar34 = UnityEngine_Object.op_Inequality(pUVar37[mode],null);
			if (bVar34) {
				if (this.mirror == null) {
		LAB_02960a50:
					ThrowNullReferenceException();
				}
				UnityEngine_Renderer.GetPropertyBlock(this.mirror,this.mpb);
				pUVar37 = this.mirrorTex;
				if (pUVar37 == null) goto LAB_02960a50;
				if ((uint)pUVar37.Length <= mode) goto LAB_02960a54;
				if (this.mpb == null) goto LAB_02960a50;
				UnityEngine_MaterialPropertyBlock.SetTexture(this.mpb,"_Refl",pUVar37[mode]);
				if (this.mirror == null) goto LAB_02960a50;
				UnityEngine_Renderer.SetPropertyBlock(this.mirror,this.mpb);
			}
		}
		bVar39 = bVar32 & 1;
		pIVar38 = UnityEngine_Vector4_TypeInfo.interfaceOffsets;
		if (this.indoor == false) {
			if (((bVar32 & 1U) != 0) && ((bVar2 & 1) != 0)) {
				fVar71 = (float)uVar33 + (SUB84(pIVar49,0) - (float)uVar33) * fVar62;
				fVar72 = SUB84(uVar33,4) + ((float)((ulong)pIVar49 >> 0x20) - SUB84(uVar33,4)) * fVar62;
				fVar66 = fVar66 + fVar62 * (fVar63 - fVar66);
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar63 = SQRT(fVar66 * fVar66 + fVar72 * fVar72 + fVar71 * fVar71);
				if (fVar63 <= 1e-05) {
					uVar67 = 0x3f800000;
					bVar40 = 1;
					pIVar49 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
					fVar63 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
				}
				else {
					uVar67 = 0x3f800000;
					bVar40 = 1;
					pIVar49 = CONCAT44(fVar72 / fVar63,fVar71 / fVar63);
					fVar63 = fVar66 / fVar63;
				}
				goto LAB_02960814;
			}
			uVar67 = 0x3f800000;
			if ((bVar32 & 1U) != 0) {
				bVar40 = 1;
				pIVar49 = uVar33;
				fVar63 = fVar66;
				goto LAB_02960814;
			}
			bVar40 = 0;
			bVar39 = 0;
			if ((bVar2 & 1) != 0) goto LAB_02960814;
		}
		pIVar49 = pIVar38.interfaceType;
		fVar63 = (float)pIVar38.offset;
		uVar67 = *(undefined4 *)&pIVar38.field_0xc;
		bVar40 = bVar39;
		LAB_02960814:
		value_04.w = (float)uVar67;
		value_04.z = fVar63;
		value_04._0_8_ = pIVar49;
		UnityEngine_Shader.SetGlobalVector(*(int *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[6].interfaceType,value_04);
		fVar66 = 0.0;
		if (bVar40 != 0) {
			fVar66 = (float)uVar29;
		}
		fVar63 = 0.0;
		if ((bVar2 & 1) != 0) {
			fVar63 = fVar86;
		}
		fVar71 = 0.0;
		if ((0.0 <= fVar62) && (fVar71 = fVar62, 1.0 < fVar62)) {
			fVar71 = 1.0;
		}
		if (*(int *)&SunsetCourt_MapLook_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		sunCol_00.y = fVar51;
		sunCol_00.x = fVar45;
		sunCol_00.z = fVar79;
		SunsetCourt_MapLook.Apply(this,mode_00,mode_01,fVar62,sunCol_00,fVar66 + (fVar63 - fVar66) * fVar71);
		fVar66 = 0.0;
		if ((0.0 <= fVar62) && (fVar66 = fVar62, 1.0 < fVar62)) {
			fVar66 = 1.0;
		}
		fVar62 = (float)uVar18;
		fVar63 = SUB84(uVar18,4);
		fVar71 = (float)uVar19;
		fVar72 = SUB84(uVar19,4);
		value_05.x = fVar62 + ((float)uVar84 - fVar62) * fVar66;
		value_05.y = fVar63 + (SUB84(uVar84,4) - fVar63) * fVar66;
		value_05.w = fVar72 + (SUB84(uVar85,4) - fVar72) * fVar66;
		value_05.z = fVar71 + ((float)uVar85 - fVar71) * fVar66;
		UnityEngine_Shader.SetGlobalVector(SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[4].offset,value_05);
		this.applied = mode;
		return;
	}

	private void SkylineDark(float skyLight)
	{
		bool bVar1;
		bool bVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		System_Collections_Generic_List_T__o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_GameObject_array *pUVar5;
		System___Canon_array *pSVar6;
		System_String_o *a;
		UnityEngine_Material_o *pUVar7;
		MethodInfo *extraout_x1;
		UnityEngine_Renderer_array *pUVar8;
		UnityEngine_Color_array *pUVar9;
		System_Object_array *pSVar10;
		UnityEngine_Object_o *pUVar11;
		uint uVar12;
		UnityEngine_MaterialPropertyBlock_o *__this_02;
		uint uVar13;
		long lVar14;
		ulong uVar15;
		float fVar16;
		undefined4 uVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		UnityEngine_Color_o UVar22;
		UnityEngine_SceneManagement_Scene_o UStack_98;

		UStack_98.m_Handle.m_Value.m_rawData = (UnityEngine_SceneManagement_SceneHandle_o)(UnityEngine_EntityId_o)0x0;
		if (((this.indoor != false) || (this.underwater != false)) || (this.defaultMode < 1)) {
			return;
		}
		pUVar8 = this.skyline;
		if (pUVar8 == null) {
			__this_00 =  func_0x02615454(System_Collections_Generic_List<Renderer>_TypeInfo,method);
			System_Collections_Generic_List<__Canon>.ctor(__this_00, Method_System_Collections_Generic_List<Renderer>__ctor__);
			__this_01 = UnityEngine_Component.get_gameObject(this);
			if (__this_01 != null) {
				UStack_98 = UnityEngine_GameObject.get_scene(__this_01);
				pUVar5 = UnityEngine_SceneManagement_Scene.GetRootGameObjects(&UStack_98);
				if (pUVar5 != null) {
					uVar13 = (uint)pUVar5.Length;
					if ((int)uVar13 < 1) {
						bVar2 = false;
						bVar1 = false;
					}
					else {
						bVar1 = false;
						bVar2 = false;
						uVar15 = 0;
						do {
							if (uVar13 <= uVar15) goto LAB_0296393c;
							if ((pUVar5[uVar15] == null) || (pSVar6 = UnityEngine_GameObject.GetComponentsInChildren<__Canon>(pUVar5[uVar15],true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MeshRenderer>__), pSVar6 == null)) goto LAB_02963938;
							uVar13 = (uint)pSVar6.Length;
							if (0 < (int)uVar13) {
								uVar12 = 0;
								do {
									if (uVar13 <= uVar12) goto LAB_0296393c;
									pUVar11 = pSVar6[(int)uVar12];
									if (pUVar11 == null) goto LAB_02963938;
									a = UnityEngine_Object.get_name(pUVar11);
									bVar4 = System_String.op_Equality(a,"Skyline");
									if (bVar4) {
										pUVar7 = UnityEngine_Renderer.get_sharedMaterial(pUVar11);
										if (!bVar1) {
											if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											bVar1 = true;
										}
										bVar4 = UnityEngine_Object.op_Inequality(pUVar7,null);
										if (bVar4) {
											pUVar7 = UnityEngine_Renderer.get_sharedMaterial(pUVar11);
											if (!bVar2) {
												if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
													func_0x02615088();
												}
												bVar2 = true;
											}
											if (pUVar7 == null) goto LAB_02963938;
											bVar4 = UnityEngine_Material.HasProperty(pUVar7,*(int *)((long)&SunsetCourt_TimeOfDay_TypeInfo. interfaceOffsets[6].interfaceType + 4));
											pMVar3 = Method_System_Collections_Generic_List<Renderer>_Add__;
											if (bVar4) {
												if (__this_00 == null) goto LAB_02963938;
												pSVar10 = __this_00._items;
												__this_00._version = __this_00._version + 1;
												if (pSVar10 == null) goto LAB_02963938;
												uVar13 = __this_00._size;
												if (uVar13 < (uint)pSVar10.Length) {
													__this_00._size = uVar13 + 1;
													if ((uint)pSVar10.Length <= uVar13) goto LAB_0296393c;
													pSVar10[(int)uVar13] = pUVar11;
													func_0x02614f88(pSVar10.m_Items + (int)uVar13,pUVar11);
												}
												else {
													System_Collections_Generic_List<__Canon>.AddWithResize(__this_00,pUVar11, *(MethodInfo_35D41F4 **)(*(long *)(pMVar3 + 0x38) + 0x58));
												}
											}
										}
									}
									uVar13 = (uint)pSVar6.Length;
									uVar12 = uVar12 + 1;
								} while ((int)uVar12 < (int)uVar13);
							}
							uVar15 = uVar15 + 1;
							uVar13 = (uint)pUVar5.Length;
						} while ((int)uVar15 < (int)uVar13);
					}
					if (__this_00 != null) {
						pUVar8 =  System_Collections_Generic_List<__Canon>.ToArray(__this_00,  Method_System_Collections_Generic_List<Renderer>_ToArray__);
						this.skyline = pUVar8;
						func_0x02614f88(&this.skyline,pUVar8);
						if (this.skyline != null) {
							pUVar9 =  func_0x02614ff8(UnityEngine_Color_.TypeInfo,(int)this.skyline.Length);
							this.skylineBase = pUVar9;
							func_0x02614f88(&this.skylineBase,pUVar9);
							pUVar8 = this.skyline;
							if (pUVar8 != null) {
								uVar13 = 0;
								do {
									uVar12 = (uint)pUVar8.Length;
									if ((int)uVar12 <= (int)uVar13) goto LAB_029634b4;
									if (uVar12 <= uVar13) goto LAB_0296393c;
									if (pUVar8[(int)uVar13] == null) break;
									pUVar9 = this.skylineBase;
									pUVar7 = UnityEngine_Renderer.get_sharedMaterial(pUVar8[(int)uVar13]);
									if (!bVar2) {
										if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										bVar2 = true;
									}
									if (pUVar7 == null) break;
									UVar22 = UnityEngine_Material.GetColor(pUVar7,*(int *)((long)&SunsetCourt_TimeOfDay_TypeInfo. interfaceOffsets[6].interfaceType + 4));
									if (pUVar9 == null) break;
									if ((uint)pUVar9.Length <= uVar13) goto LAB_0296393c;
									pUVar9[(int)uVar13].r = UVar22.r;
									pUVar9[(int)uVar13].g = UVar22.g;
									pUVar9[(int)uVar13].b = UVar22.b;
									pUVar9[(int)uVar13].a = UVar22.a;
									pUVar8 = this.skyline;
									uVar13 = uVar13 + 1;
								} while (pUVar8 != null);
							}
						}
					}
				}
			}
		}
		else {
			bVar1 = false;
			bVar2 = false;
		LAB_029634b4:
			if (0.0 <= skyLight) {
				fVar18 = 1.0;
				if (skyLight <= 1.0) {
					fVar18 = skyLight * 0.68 + 0.32;
				}
			}
			else {
				fVar18 = 0.32;
			}
			lVar14 = 0;
			uVar15 = 0;
			fVar19 = 1.0;
			if (skyLight <= 1.0) {
				fVar19 = skyLight * 0.58000004 + 0.42;
			}
			fVar16 = 0.42;
			if (0.0 <= skyLight) {
				fVar16 = fVar19;
			}
			fVar19 = 1.0;
			if (skyLight <= 1.0) {
				fVar19 = fVar16;
			}
			fVar16 = 0.42;
			if (0.0 <= skyLight) {
				fVar16 = fVar19;
			}
			do {
				uVar13 = (uint)pUVar8.Length;
				if ((long)(int)uVar13 <= (long)uVar15) {
					return;
				}
				if (uVar13 <= uVar15) goto LAB_0296393c;
				pUVar11 = pUVar8[uVar15];
				if (!bVar1) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar1 = true;
				}
				bVar4 = UnityEngine_Object.op_Equality(pUVar11,null);
				if (!bVar4) {
					if (pUVar11 == null) break;
					UnityEngine_Renderer.GetPropertyBlock(pUVar11,this.mpb);
					pUVar9 = this.skylineBase;
					if (pUVar9 == null) break;
					if ((uint)pUVar9.Length <= uVar15) {
		LAB_0296393c:
						ThrowIndexOutOfRangeException();
					}
					__this_02 = this.mpb;
					fVar19 = *(float *)((long)&pUVar9[0].r + lVar14);
					fVar20 = *(float *)((long)&pUVar9[0].g + lVar14);
					fVar21 = *(float *)((long)&pUVar9[0].b + lVar14);
					uVar17 = *(undefined4 *)((long)&pUVar9[0].a + lVar14);
					if (!bVar2) {
						if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar2 = true;
					}
					if (__this_02 == null) break;
					UVar22.b = fVar21 * fVar16;
					UVar22.g = fVar18 * fVar20;
					UVar22.r = fVar18 * fVar19;
					UVar22.a = (float)uVar17;
					UnityEngine_MaterialPropertyBlock.SetColor(__this_02, *(int *)((long)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[6].interfaceType + 4),UVar22);
					UnityEngine_Renderer.SetPropertyBlock(pUVar11,this.mpb);
				}
				pUVar8 = this.skyline;
				uVar15 = uVar15 + 1;
				lVar14 = lVar14 + 0x10;
			} while (pUVar8 != null);
		}
		LAB_02963938:
		ThrowNullReferenceException();
	}

	private void SetSky(int a, int b, float t)
	{
		UnityEngine_Texture_o *value;
		uint uVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		UnityEngine_Renderer_o *pUVar5;
		UnityEngine_Texture_array *pUVar6;
		long lVar7;
		longlong lVar8;
		UnityEngine_Texture_o *pUVar9;
		UnityEngine_Object_o *x;
		UnityEngine_Texture_o *x_00;
		UnityEngine_MaterialPropertyBlock_o *pUVar10;
		float value_00;

		x = this.sky;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if ((!bVar2) && (pUVar6 = this.skies, pUVar6 != null)) {
			uVar1 = (uint)pUVar6.Length;
			if (a < (int)uVar1) {
				if (uVar1 <= (uint)a) goto LAB_029633a4;
				pUVar9 = pUVar6[a];
			}
			else {
				pUVar9 = 0x0;
			}
			if (b < (int)uVar1) {
				if (uVar1 <= (uint)b) {
		LAB_029633a4:
					ThrowIndexOutOfRangeException();
				}
				x_00 = pUVar6[b];
			}
			else {
				x_00 = 0x0;
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar9,null);
			value = x_00;
			if (!bVar2) {
				value = pUVar9;
			}
			bVar3 = UnityEngine_Object.op_Equality(x_00,null);
			pUVar9 = value;
			if (!bVar3) {
				pUVar9 = x_00;
			}
			bVar4 = UnityEngine_Object.op_Equality(value,null);
			if (!bVar4) {
				if (this.sky != null) {
					UnityEngine_Renderer.GetPropertyBlock(this.sky,this.mpb);
					if (this.mpb != null) {
						UnityEngine_MaterialPropertyBlock.SetTexture(this.mpb,"_BaseMap",value);
						if (this.mpb != null) {
							UnityEngine_MaterialPropertyBlock.SetTexture(this.mpb,"_BaseMap2",pUVar9);
							pUVar10 = this.mpb;
							bVar4 = UnityEngine_Object.op_Equality(value,pUVar9);
							if (pUVar10 != null) {
								value_00 = 0.0;
								if ((!bVar4 && !bVar3) && !bVar2) {
									value_00 = t;
								}
								UnityEngine_MaterialPropertyBlock.SetFloat(pUVar10,"_SkyBlend",value_00);
								pUVar5 = this.sky;
								if (pUVar5 != null) {
									pUVar10 = this.mpb;
									if (pUVar5 == null) {
										ThrowNullReferenceException(0,pUVar10,0);
									}
									lVar7 = pUVar5.m_CachedPtr;
									if (lVar7 == 0) {
										FUN_05931ee8(pUVar5,0);
									}
									lVar8 = 0;
									if (pUVar10 != null) {
										lVar8 = pUVar10.m_Ptr;
									}
									if (pcRam00000000063b8c98 == (code *)0x0) {
										pcRam00000000063b8c98 = (code *)func_0x02614fa0(&UNK_01131bf5 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
									}
									(*pcRam00000000063b8c98)(lVar7,lVar8);
									return;
								}
							}
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void Shafts(int mode)
	{
		uint uVar1;
		uint uVar2;
		bool bVar3;
		SunsetCourt_TimeOfDay_c *method_00;
		UnityEngine_Texture_o *pUVar4;
		UnityEngine_Material_o *pUVar5;
		MethodInfo *pMVar6;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		System_Collections_Generic_List_Vector3__o *__this_02;
		System_Collections_Generic_List_Vector2__o *__this_03;
		System_Collections_Generic_List_int__o *__this_04;
		System_Collections_Generic_List_Vector3__o *__this_05;
		System_Collections_Generic_List_Vector2__o *__this_06;
		System_Collections_Generic_List_int__o *__this_07;
		System_Collections_Generic_IEnumerable_T__o *pSVar7;
		MethodInfo *in_x6;
		UnityEngine_Vector2_array *pUVar8;
		ulong uVar9;
		UnityEngine_Vector3_array *pUVar10;
		UnityEngine_Vector2_array *pUVar11;
		ulong uVar12;
		UnityEngine_GameObject_o **ppUVar13;
		UnityEngine_Object_o *pUVar14;
		UnityEngine_Material_o **ppUVar15;
		UnityEngine_Material_o **ppUVar16;
		int iVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector2_o UVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		UnityEngine_Vector3_o item;
		UnityEngine_Vector3_o item_00;
		UnityEngine_Vector3_o item_01;
		UnityEngine_Vector3_o item_02;
		UnityEngine_Vector3_o item_03;
		UnityEngine_Vector3_o item_04;
		UnityEngine_Vector3_o item_05;
		UnityEngine_Vector3_o item_06;
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		UnityEngine_Color_o value;
		UnityEngine_Color_o value_00;
		float fStack_c0;
		float fStack_bc;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		SunsetCourt_TimeOfDay_o *pSStack_a8;

		uStack_b0 = 0;
		uStack_b8 = 0x0;
		pSStack_a8 = this;
		func_0x02614f88(&pSStack_a8,this);
		if (((mode - 1U < 2) && (this.shaftBays != null)) && (this.shaftBays.Length != 0)) {
			ppUVar13 = &this.shafts;
			pUVar14 = *ppUVar13;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar14,null);
			if (bVar3) {
				if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar3 = UnityEngine_Application.get_isPlaying();
				if (bVar3) {
					UnityEngine_Object.Destroy(*ppUVar13);
				}
				else {
					UnityEngine_Object.DestroyImmediate(*ppUVar13);
				}
			}
			ppUVar15 = &this.shaftSheet;
			bVar3 = UnityEngine_Object.op_Equality(*ppUVar15,null);
			if (bVar3) {
				method_00 = SunsetCourt_TimeOfDay_TypeInfo;
				if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
					method_00 = func_0x02615088();
				}
				pUVar4 = SunsetCourt_TimeOfDay.BeamTex(method_00);
				col.b = 1.0;
				col.a = 1.0;
				col.r = 1.0;
				col.g = 1.0;
				pUVar5 = SunsetCourt_FxKit.Mat(pUVar4,col,false,false);
				this.shaftSheet = pUVar5;
				pMVar6 = func_0x02614f88(ppUVar15,pUVar5);
				pUVar4 = SunsetCourt_TimeOfDay.PatchTex(pMVar6);
				col_00.b = 1.0;
				col_00.a = 1.0;
				col_00.r = 1.0;
				col_00.g = 1.0;
				pUVar5 = SunsetCourt_FxKit.Mat(pUVar4,col_00,false,false);
				ppUVar16 = &this.shaftPatch;
				*ppUVar16 = pUVar5;
				func_0x02614f88(ppUVar16,pUVar5);
				if (*ppUVar16 == null) goto LAB_02963198;
				UnityEngine_Material.set_renderQueue(*ppUVar16,0xbae);
			}
			fVar21 = -1.0;
			if (0.0 <= this.shaftWall) {
				fVar21 = 1.0;
			}
			func_0x05c33a10(*(undefined4 *)(&UNK_011073f0 /* constant table: float[] {0.296706, 0.6283185, 0, 0.92} or int[] {1050143192, 1059117436, 0, 1064011039} */ + (ulong)(mode == 2) * 4),&fStack_bc,&fStack_c0);
			fVar23 = -(fVar21 * fStack_c0);
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar18 = SQRT(*(float *)(&UNK_011072b0 /* constant table: float[] {0.0144, 0.0484, -0.1, -0.7} or int[] {1013706234, 1028013844, -1110651699, -1087163597} */ + (ulong)(mode == 2) * 4) + fStack_bc * fStack_bc + fVar23 * fVar23);
			if (fVar18 <= 1e-05) {
				uStack_b8 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
				fVar18 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
			}
			else {
				uStack_b8 = CONCAT44(-fStack_bc / fVar18,fVar23 / fVar18);
				fVar18 = *(float *)(&UNK_01107aa8 /* constant table: float[] {-0.12, 0.22, 7.1, 9.5} or int[] {-1107967345, 1046562734, 1088631603, 1092091904} */ + (ulong)(mode == 2) * 4) / fVar18;
			}
			uStack_b0 = CONCAT44(uStack_b0._4_4_,fVar18);
			if (*ppUVar15 != null) {
				uVar12 = (ulong)(mode == 2);
				value.g = *(undefined4 *)(&UNK_011082f0 /* constant table: float[] {0.0728, 0.08075, -0.85, 0.22} or int[] {1033181226, 1034248258, -1084647014, 1046562734} */ + uVar12 * 4);
				value.b = *(undefined4 *)(&UNK_01107138 /* constant table: float[] {0.0338, 0.0714, 0.05, 0.03} or int[] {1024094686, 1032993322, 1028443341, 1022739087} */ + uVar12 * 4);
				value.r = *(undefined4 *)(&UNK_01109098 /* constant table: float[] {0.13, 0.085, 0.32, 0.98} or int[] {1040522936, 1034818683, 1050924810, 1065017672} */ + uVar12 * 4);
				value.a = (float)value.r;
				UnityEngine_Material.SetColor(*ppUVar15,"_Color",value);
				if (this.shaftPatch != null) {
					uVar12 = (ulong)(mode == 2);
					value_00.r = *(undefined4 *)(&UNK_01106fd8 /* constant table: float[] {0.55, 0.42, 0.3, 0.25} or int[] {1057803469, 1054280253, 1050253722, 1048576000} */ + uVar12 * 4);
					value_00.g = *(undefined4 *)(&UNK_011075a8 /* constant table: float[] {0.3025, 0.399, -0.55, 1.2} or int[] {1050337608, 1053575610, -1089680179, 1067030938} */ + uVar12 * 4);
					value_00.b = *(undefined4 *)(&UNK_01109218 /* constant table: float[] {0.1485, 0.357, 0.12, -0.25} or int[] {1041764451, 1052166324, 1039516303, -1098907648} */ + uVar12 * 4);
					value_00.a = (float)value_00.r;
					UnityEngine_Material.SetColor(this.shaftPatch,"_Color",value_00);
					__this_00 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(__this_00,"SunShafts");
					*ppUVar13 = __this_00;
					func_0x02614f88(ppUVar13,__this_00);
					if (*ppUVar13 != null) {
						__this_01 = UnityEngine_GameObject.get_transform(*ppUVar13);
						parent = UnityEngine_Component.get_transform(this);
						if (__this_01 != null) {
							UnityEngine_Transform.SetParent(__this_01,parent,false);
							__this_02 =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo);
							System_Collections_Generic_List<Vector3>.ctor(__this_02, Method_System_Collections_Generic_List<Vector3>__ctor__);
							__this_03 =  func_0x02615454(System_Collections_Generic_List<Vector2>_TypeInfo);
							System_Collections_Generic_List<Vector2>.ctor(__this_03, Method_System_Collections_Generic_List<Vector2>__ctor__);
							__this_04 =  func_0x02615454(System_Collections_Generic_List<int>_TypeInfo);
							System_Collections_Generic_List<int>.ctor(__this_04, Method_System_Collections_Generic_List<int>__ctor__);
							__this_05 =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo);
							System_Collections_Generic_List<Vector3>.ctor(__this_05, Method_System_Collections_Generic_List<Vector3>__ctor__);
							__this_06 =  func_0x02615454(System_Collections_Generic_List<Vector2>_TypeInfo);
							System_Collections_Generic_List<Vector2>.ctor(__this_06, Method_System_Collections_Generic_List<Vector2>__ctor__);
							__this_07 =  func_0x02615454(System_Collections_Generic_List<int>_TypeInfo);
							System_Collections_Generic_List<int>.ctor(__this_07, Method_System_Collections_Generic_List<int>__ctor__);
							pUVar8 = this.shaftBays;
							if (pUVar8 != null) {
								if (0 < (int)pUVar8.Length) {
									uVar12 = 0;
									uVar9 = pUVar8.Length & 0xffffffff;
									do {
										if (uVar9 <= uVar12) {
		LAB_0296319c:
											ThrowIndexOutOfRangeException();
										}
										iVar17 = 0;
										fVar18 = this.shaftHi;
										fVar31 = this.shaftLo;
										fVar28 = this.shaftWall - fVar21 * 0.06;
										fVar22 = ((fVar31 - this.floorY) + -0.012) / -uStack_b8._4_4_;
										fVar32 = pUVar8[uVar12].x;
										fVar33 = pUVar8[uVar12].y;
										fVar23 = ((fVar18 - this.floorY) + -0.012) / -uStack_b8._4_4_;
										fVar29 = fVar31 + uStack_b8._4_4_ * fVar22;
										fVar27 = fVar32 + (float)uStack_b0 * fVar22;
										fVar26 = fVar28 + (float)uStack_b8 * fVar22;
										fVar25 = fVar33 + (float)uStack_b0 * fVar22;
										fVar22 = fVar18 + uStack_b8._4_4_ * fVar23;
										fVar24 = fVar28 + (float)uStack_b8 * fVar23;
										item_06.z = fVar32 + (float)uStack_b0 * fVar23;
										fVar23 = fVar33 + (float)uStack_b0 * fVar23;
										do {
											pMVar6 = Method_System_Collections_Generic_List<Vector3>_Add__;
											fVar19 = (float)iVar17 / 2.0;
											fVar30 = 0.0;
											if ((0.0 <= fVar19) && (fVar30 = fVar19, 1.0 < fVar19)) {
												fVar30 = 1.0;
											}
											if (__this_02 == null) goto LAB_02963198;
											uVar1 = __this_02._size;
											pUVar10 = __this_02._items;
											__this_02._version = __this_02._version + 1;
											if (pUVar10 == null) goto LAB_02963198;
											item.x = fVar28 + (fVar28 - fVar28) * fVar30;
											item.y = fVar31 + (fVar18 - fVar31) * fVar30;
											item.z = fVar32 + (fVar32 - fVar32) * fVar30;
											if (uVar1 < (uint)pUVar10.Length) {
												__this_02._size = uVar1 + 1;
												if ((uint)pUVar10.Length <= uVar1) goto LAB_0296319c;
												pUVar10[(int)uVar1].x = item.x;
												pUVar10[(int)uVar1].y = item.y;
												pUVar10[(int)uVar1].z = item.z;
											}
											else {
												System_Collections_Generic_List<Vector3>.AddWithResize(__this_02,item, *(MethodInfo_35C4B08 **)(*(long *)(pMVar6 + 0x38) + 0x58));
											}
											pMVar6 = Method_System_Collections_Generic_List<Vector3>_Add__;
											pUVar10 = __this_02._items;
											__this_02._version = __this_02._version + 1;
											if (pUVar10 == null) goto LAB_02963198;
											uVar2 = __this_02._size;
											item_00.z = fVar33 + (fVar33 - fVar33) * fVar30;
											item_00.y = fVar31 + (fVar18 - fVar31) * fVar30;
											item_00.x = fVar28 + (fVar28 - fVar28) * fVar30;
											if (uVar2 < (uint)pUVar10.Length) {
												__this_02._size = uVar2 + 1;
												if ((uint)pUVar10.Length <= uVar2) goto LAB_0296319c;
												pUVar10[(int)uVar2].x = item_00.x;
												pUVar10[(int)uVar2].y = item_00.y;
												pUVar10[(int)uVar2].z = item_00.z;
											}
											else {
												System_Collections_Generic_List<Vector3>.AddWithResize(__this_02,item_00, *(MethodInfo_35C4B08 **)(*(long *)(pMVar6 + 0x38) + 0x58));
											}
											pMVar6 = Method_System_Collections_Generic_List<Vector3>_Add__;
											pUVar10 = __this_02._items;
											__this_02._version = __this_02._version + 1;
											if (pUVar10 == null) goto LAB_02963198;
											uVar2 = __this_02._size;
											item_01.x = fVar26 + (fVar24 - fVar26) * fVar30;
											item_01.y = fVar29 + (fVar22 - fVar29) * fVar30;
											item_01.z = fVar25 + (fVar23 - fVar25) * fVar30;
											if (uVar2 < (uint)pUVar10.Length) {
												__this_02._size = uVar2 + 1;
												if ((uint)pUVar10.Length <= uVar2) goto LAB_0296319c;
												pUVar10[(int)uVar2].x = item_01.x;
												pUVar10[(int)uVar2].y = item_01.y;
												pUVar10[(int)uVar2].z = item_01.z;
											}
											else {
												System_Collections_Generic_List<Vector3>.AddWithResize(__this_02,item_01, *(MethodInfo_35C4B08 **)(*(long *)(pMVar6 + 0x38) + 0x58));
											}
											pMVar6 = Method_System_Collections_Generic_List<Vector3>_Add__;
											pUVar10 = __this_02._items;
											__this_02._version = __this_02._version + 1;
											if (pUVar10 == null) goto LAB_02963198;
											uVar2 = __this_02._size;
											item_02.x = fVar26 + (fVar24 - fVar26) * fVar30;
											item_02.y = fVar29 + (fVar22 - fVar29) * fVar30;
											item_02.z = fVar27 + (item_06.z - fVar27) * fVar30;
											if (uVar2 < (uint)pUVar10.Length) {
												__this_02._size = uVar2 + 1;
												if ((uint)pUVar10.Length <= uVar2) goto LAB_0296319c;
												pUVar10[(int)uVar2].x = item_02.x;
												pUVar10[(int)uVar2].y = item_02.y;
												pUVar10[(int)uVar2].z = item_02.z;
											}
											else {
												System_Collections_Generic_List<Vector3>.AddWithResize(__this_02,item_02, *(MethodInfo_35C4B08 **)(*(long *)(pMVar6 + 0x38) + 0x58));
											}
											pMVar6 = Method_System_Collections_Generic_List<Vector2>_Add__;
											if (__this_03 == null) goto LAB_02963198;
											pUVar11 = __this_03._items;
											__this_03._version = __this_03._version + 1;
											if (pUVar11 == null) goto LAB_02963198;
											uVar2 = __this_03._size;
											if (uVar2 < (uint)pUVar11.Length) {
												__this_03._size = uVar2 + 1;
												if ((uint)pUVar11.Length <= uVar2) goto LAB_0296319c;
												pUVar11[(int)uVar2].x = 0.0;
												pUVar11[(int)uVar2].y = 1.0;
											}
											else {
												System_Collections_Generic_List<Vector2>.AddWithResize(__this_03,(UnityEngine_Vector2_o)0x3f80000000000000, *(MethodInfo_35C28CC **)(*(long *)(pMVar6 + 0x38) + 0x58));
											}
											pMVar6 = Method_System_Collections_Generic_List<Vector2>_Add__;
											pUVar11 = __this_03._items;
											__this_03._version = __this_03._version + 1;
											if (pUVar11 == null) goto LAB_02963198;
											uVar2 = __this_03._size;
											if (uVar2 < (uint)pUVar11.Length) {
												__this_03._size = uVar2 + 1;
												if ((uint)pUVar11.Length <= uVar2) goto LAB_0296319c;
												UVar20 = (UnityEngine_Vector2_o)NEON_fmov(0x3f800000,4);
												pUVar11[(int)uVar2] = UVar20;
											}
											else {
												System_Collections_Generic_List<Vector2>.AddWithResize(__this_03,(UnityEngine_Vector2_o)0x3f8000003f800000, *(MethodInfo_35C28CC **)(*(long *)(pMVar6 + 0x38) + 0x58));
											}
											pMVar6 = Method_System_Collections_Generic_List<Vector2>_Add__;
											pUVar11 = __this_03._items;
											__this_03._version = __this_03._version + 1;
											if (pUVar11 == null) goto LAB_02963198;
											uVar2 = __this_03._size;
											if (uVar2 < (uint)pUVar11.Length) {
												__this_03._size = uVar2 + 1;
												if ((uint)pUVar11.Length <= uVar2) goto LAB_0296319c;
												pUVar11[(int)uVar2].x = 1.0;
												pUVar11[(int)uVar2].y = 0.0;
											}
											else {
												System_Collections_Generic_List<Vector2>.AddWithResize(__this_03,(UnityEngine_Vector2_o)0x3f800000, *(MethodInfo_35C28CC **)(*(long *)(pMVar6 + 0x38) + 0x58));
											}
											pMVar6 = Method_System_Collections_Generic_List<Vector2>_Add__;
											pUVar11 = __this_03._items;
											__this_03._version = __this_03._version + 1;
											if (pUVar11 == null) goto LAB_02963198;
											uVar2 = __this_03._size;
											if (uVar2 < (uint)pUVar11.Length) {
												__this_03._size = uVar2 + 1;
												if ((uint)pUVar11.Length <= uVar2) goto LAB_0296319c;
												pUVar11[(int)uVar2].x = 0.0;
												pUVar11[(int)uVar2].y = 0.0;
											}
											else {
												System_Collections_Generic_List<Vector2>.AddWithResize(__this_03,(UnityEngine_Vector2_o)0x0, *(MethodInfo_35C28CC **)(*(long *)(pMVar6 + 0x38) + 0x58));
											}
											pSVar7 =  func_0x02614ff8(int___TypeInfo,6);
											if (pSVar7 == null) goto LAB_02963198;
											uVar2 = *(uint *)(pSVar7 + 0x18);
											if (((uVar2 == 0) || (*(uint *)(pSVar7 + 0x20) = uVar1, uVar2 == 1)) || (*(uint *)(pSVar7 + 0x24) = uVar1 + 1, uVar2 < 3)) goto LAB_0296319c;
											*(uint *)(pSVar7 + 0x28) = uVar1 + 2;
											if (((uVar2 == 3) || (*(uint *)(pSVar7 + 0x2c) = uVar1, uVar2 < 5)) || (*(uint *)(pSVar7 + 0x30) = uVar1 + 2, uVar2 == 5)) goto LAB_0296319c;
											*(uint *)(pSVar7 + 0x34) = uVar1 + 3;
											if (__this_04 == null) goto LAB_02963198;
											System_Collections_Generic_List<int>.AddRange(__this_04,pSVar7,  Method_System_Collections_Generic_List<int>_AddRange__);
											pMVar6 = Method_System_Collections_Generic_List<Vector3>_Add__;
											iVar17 = iVar17 + 1;
										} while (iVar17 != 3);
										if (__this_05 == null) goto LAB_02963198;
										uVar1 = __this_05._size;
										item_06.y = fVar22;
										item_06.x = fVar24;
										item_05.y = fVar22;
										item_05.x = fVar24;
										pUVar10 = __this_05._items;
										__this_05._version = __this_05._version + 1;
										if (pUVar10 == null) goto LAB_02963198;
										if (uVar1 < (uint)pUVar10.Length) {
											__this_05._size = uVar1 + 1;
											if ((uint)pUVar10.Length <= uVar1) goto LAB_0296319c;
											pUVar10[(int)uVar1].x = fVar26;
											pUVar10[(int)uVar1].y = fVar29;
											pUVar10[(int)uVar1].z = fVar27;
										}
										else {
											item_03.y = fVar29;
											item_03.x = fVar26;
											item_03.z = fVar27;
											System_Collections_Generic_List<Vector3>.AddWithResize(__this_05,item_03, *(MethodInfo_35C4B08 **)(*(long *)(pMVar6 + 0x38) + 0x58));
										}
										pMVar6 = Method_System_Collections_Generic_List<Vector3>_Add__;
										pUVar10 = __this_05._items;
										__this_05._version = __this_05._version + 1;
										if (pUVar10 == null) goto LAB_02963198;
										uVar2 = __this_05._size;
										if (uVar2 < (uint)pUVar10.Length) {
											__this_05._size = uVar2 + 1;
											if ((uint)pUVar10.Length <= uVar2) goto LAB_0296319c;
											pUVar10[(int)uVar2].x = fVar26;
											pUVar10[(int)uVar2].y = fVar29;
											pUVar10[(int)uVar2].z = fVar25;
										}
										else {
											item_04.y = fVar29;
											item_04.x = fVar26;
											item_04.z = fVar25;
											System_Collections_Generic_List<Vector3>.AddWithResize(__this_05,item_04, *(MethodInfo_35C4B08 **)(*(long *)(pMVar6 + 0x38) + 0x58));
										}
										pMVar6 = Method_System_Collections_Generic_List<Vector3>_Add__;
										pUVar10 = __this_05._items;
										__this_05._version = __this_05._version + 1;
										if (pUVar10 == null) goto LAB_02963198;
										uVar2 = __this_05._size;
										if (uVar2 < (uint)pUVar10.Length) {
											__this_05._size = uVar2 + 1;
											if ((uint)pUVar10.Length <= uVar2) goto LAB_0296319c;
											pUVar10[(int)uVar2].x = fVar24;
											pUVar10[(int)uVar2].y = fVar22;
											pUVar10[(int)uVar2].z = fVar23;
										}
										else {
											item_05.z = fVar23;
											System_Collections_Generic_List<Vector3>.AddWithResize(__this_05,item_05, *(MethodInfo_35C4B08 **)(*(long *)(pMVar6 + 0x38) + 0x58));
										}
										pMVar6 = Method_System_Collections_Generic_List<Vector3>_Add__;
										pUVar10 = __this_05._items;
										__this_05._version = __this_05._version + 1;
										if (pUVar10 == null) goto LAB_02963198;
										uVar2 = __this_05._size;
										if (uVar2 < (uint)pUVar10.Length) {
											__this_05._size = uVar2 + 1;
											if ((uint)pUVar10.Length <= uVar2) goto LAB_0296319c;
											pUVar10[(int)uVar2].x = fVar24;
											pUVar10[(int)uVar2].y = fVar22;
											pUVar10[(int)uVar2].z = item_06.z;
										}
										else {
											System_Collections_Generic_List<Vector3>.AddWithResize(__this_05,item_06, *(MethodInfo_35C4B08 **)(*(long *)(pMVar6 + 0x38) + 0x58));
										}
										pMVar6 = Method_System_Collections_Generic_List<Vector2>_Add__;
										if (__this_06 == null) goto LAB_02963198;
										pUVar11 = __this_06._items;
										__this_06._version = __this_06._version + 1;
										if (pUVar11 == null) goto LAB_02963198;
										uVar2 = __this_06._size;
										if (uVar2 < (uint)pUVar11.Length) {
											__this_06._size = uVar2 + 1;
											if ((uint)pUVar11.Length <= uVar2) goto LAB_0296319c;
											pUVar11[(int)uVar2].x = 0.0;
											pUVar11[(int)uVar2].y = 0.0;
										}
										else {
											System_Collections_Generic_List<Vector2>.AddWithResize(__this_06,(UnityEngine_Vector2_o)0x0, *(MethodInfo_35C28CC **)(*(long *)(pMVar6 + 0x38) + 0x58));
										}
										pMVar6 = Method_System_Collections_Generic_List<Vector2>_Add__;
										pUVar11 = __this_06._items;
										__this_06._version = __this_06._version + 1;
										if (pUVar11 == null) goto LAB_02963198;
										uVar2 = __this_06._size;
										if (uVar2 < (uint)pUVar11.Length) {
											__this_06._size = uVar2 + 1;
											if ((uint)pUVar11.Length <= uVar2) goto LAB_0296319c;
											pUVar11[(int)uVar2].x = 1.0;
											pUVar11[(int)uVar2].y = 0.0;
										}
										else {
											System_Collections_Generic_List<Vector2>.AddWithResize(__this_06,(UnityEngine_Vector2_o)0x3f800000, *(MethodInfo_35C28CC **)(*(long *)(pMVar6 + 0x38) + 0x58));
										}
										pMVar6 = Method_System_Collections_Generic_List<Vector2>_Add__;
										pUVar11 = __this_06._items;
										__this_06._version = __this_06._version + 1;
										if (pUVar11 == null) goto LAB_02963198;
										uVar2 = __this_06._size;
										if (uVar2 < (uint)pUVar11.Length) {
											__this_06._size = uVar2 + 1;
											if ((uint)pUVar11.Length <= uVar2) goto LAB_0296319c;
											UVar20 = (UnityEngine_Vector2_o)NEON_fmov(0x3f800000,4);
											pUVar11[(int)uVar2] = UVar20;
										}
										else {
											System_Collections_Generic_List<Vector2>.AddWithResize(__this_06,(UnityEngine_Vector2_o)0x3f8000003f800000, *(MethodInfo_35C28CC **)(*(long *)(pMVar6 + 0x38) + 0x58));
										}
										pMVar6 = Method_System_Collections_Generic_List<Vector2>_Add__;
										pUVar11 = __this_06._items;
										__this_06._version = __this_06._version + 1;
										if (pUVar11 == null) goto LAB_02963198;
										uVar2 = __this_06._size;
										if (uVar2 < (uint)pUVar11.Length) {
											__this_06._size = uVar2 + 1;
											if ((uint)pUVar11.Length <= uVar2) goto LAB_0296319c;
											pUVar11[(int)uVar2].x = 0.0;
											pUVar11[(int)uVar2].y = 1.0;
										}
										else {
											System_Collections_Generic_List<Vector2>.AddWithResize(__this_06,(UnityEngine_Vector2_o)0x3f80000000000000, *(MethodInfo_35C28CC **)(*(long *)(pMVar6 + 0x38) + 0x58));
										}
										pSVar7 =  func_0x02614ff8(int___TypeInfo,6);
										if (pSVar7 == null) goto LAB_02963198;
										uVar2 = *(uint *)(pSVar7 + 0x18);
										if ((uVar2 == 0) || (*(uint *)(pSVar7 + 0x20) = uVar1, uVar2 == 1)) goto LAB_0296319c;
										*(uint *)(pSVar7 + 0x24) = uVar1 + 2;
										if (((uVar2 < 3) || ((*(uint *)(pSVar7 + 0x28) = uVar1 + 1, uVar2 == 3 || (*(uint *)(pSVar7 + 0x2c) = uVar1, uVar2 < 5)))) || (*(uint *)(pSVar7 + 0x30) = uVar1 + 3, uVar2 == 5)) goto LAB_0296319c;
										*(uint *)(pSVar7 + 0x34) = uVar1 + 2;
										if (__this_07 == null) goto LAB_02963198;
										System_Collections_Generic_List<int>.AddRange(__this_07,pSVar7,  Method_System_Collections_Generic_List<int>_AddRange__);
										uVar1 = (uint)pUVar8.Length;
										uVar9 = (ulong)uVar1;
										uVar12 = uVar12 + 1;
									} while ((long)uVar12 < (long)(int)uVar1);
								}
								SunsetCourt_TimeOfDay.MeshPart(this,"Beams",__this_02,__this_03,__this_04, this.shaftSheet,in_x6);
								SunsetCourt_TimeOfDay.MeshPart(this,"FloorPatches",__this_05,__this_06,__this_07, this.shaftPatch,in_x6);
								return;
							}
						}
					}
				}
			}
		LAB_02963198:
			ThrowNullReferenceException();
		}
		pUVar14 = this.shafts;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar14,null);
		if (bVar3) {
			if (this.shafts == null) goto LAB_02963198;
			UnityEngine_GameObject.SetActive(this.shafts,false);
		}
		return;
	}

	private void MeshPart(string name, List<Vector3> v, List<Vector2> u, List<int> t, Material m)
	{
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		UnityEngine_Object_o *__this_02;
		UnityEngine_MeshFilter_o *__this_03;
		UnityEngine_Renderer_o *__this_04;
		long lVar1;

		__this_00 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,name);
		if (__this_00 != null) {
			__this_01 = UnityEngine_GameObject.get_transform(__this_00);
			if ((this.shafts != null) && (parent = UnityEngine_GameObject.get_transform(this.shafts), __this_01 != null)) {
				UnityEngine_Transform.SetParent(__this_01,parent,false);
				__this_02 = func_0x02615454(UnityEngine_Mesh_TypeInfo);
				UnityEngine_Mesh.ctor(__this_02);
				if (__this_02 != null) {
					UnityEngine_Object.set_name(__this_02,name);
					UnityEngine_Object.set_hideFlags(__this_02,0x34);
					UnityEngine_Mesh.SetVertices(__this_02,v);
					UnityEngine_Mesh.SetUVs(__this_02,0,u);
					UnityEngine_Mesh.SetTriangles(__this_02,t,0);
					UnityEngine_Mesh.RecalculateBounds(__this_02);
					__this_03 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
					if (__this_03 != null) {
						UnityEngine_MeshFilter.set_sharedMesh(__this_03,__this_02);
						__this_04 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
						if (__this_04 != null) {
							UnityEngine_Renderer.set_sharedMaterial(__this_04,m);
							if (__this_04 == null) {
								ThrowNullReferenceException(0,0);
							}
							UnityEngine_Renderer.set_shadowCastingMode(__this_04,0);
							UnityEngine_Renderer.set_receiveShadows(__this_04,false);
							UnityEngine_Renderer.set_lightProbeUsage(__this_04,0);
							if (__this_04 != null) {
								lVar1 = __this_04.m_CachedPtr;
								if (lVar1 == 0) {
									FUN_05931ee8(__this_04,0);
								}
								if (pcRam00000000063b8d00 == (code *)0x0) {
									pcRam00000000063b8d00 = (code *)func_0x02614fa0(&UNK_011ab1ac /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
								}
								(*pcRam00000000063b8d00)(lVar1,0);
								return;
							}
							ThrowNullReferenceException(0,0,0);
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static float Ss(float a, float b, float x)
	{
		float fVar1;
		float fVar2;

		fVar2 = (x - a) / (b - a);
		fVar1 = 0.0;
		if ((0.0 <= fVar2) && (fVar1 = fVar2, 1.0 < fVar2)) {
			fVar1 = 1.0;
		}
		return fVar1 * fVar1 * (3.0 - (fVar1 + fVar1));
	}

	private static Texture2D BeamTex()
	{
		SunsetCourt_TimeOfDay_c *pSVar1;
		SunsetCourt_TimeOfDay___c_c *pSVar2;
		bool bVar3;
		UnityEngine_Texture2D_o *pUVar4;
		MethodInfo *in_x3;
		UnityEngine_Object_o *x;
		System_Func_float__float__float__o *this;
		Il2CppClass *object;

		if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[6].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar3) {
			if (*(int *)&SunsetCourt_TimeOfDay_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			this = *(System_Func_float__float__float__o **) &SunsetCourt_TimeOfDay_<>c_TypeInfo.interfaceOffsets.offset;
			if (this == null) {
				object = SunsetCourt_TimeOfDay_<>c_TypeInfo.interfaceOffsets.interfaceType;
				this =  func_0x02615454(System_Func<float,_float,_float>_TypeInfo);
				in_x3 = 0x0;
				System_Func<float,_float,_float>.ctor(this,object, (longlong)Method_SunsetCourt_TimeOfDay_<>c_<BeamTex>b__91_0__, 0x0);
				pSVar2 = SunsetCourt_TimeOfDay_<>c_TypeInfo;
				*(System_Func_float__float__float__o **) &SunsetCourt_TimeOfDay_<>c_TypeInfo.interfaceOffsets.offset = this;
				func_0x02614f88(&pSVar2.interfaceOffsets.offset,this);
			}
			pUVar4 = SunsetCourt_TimeOfDay.Tex(0x40,0x40,this,in_x3);
			pSVar1 = SunsetCourt_TimeOfDay_TypeInfo;
			*(UnityEngine_Texture2D_o **)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[6].offset = pUVar4;
			func_0x02614f88(&pSVar1.interfaceOffsets[6].offset,pUVar4);
		}
		return *(UnityEngine_Texture2D_o **)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[6].offset;
	}

	private static Texture2D PatchTex()
	{
		SunsetCourt_TimeOfDay_c *pSVar1;
		SunsetCourt_TimeOfDay___c_c *pSVar2;
		bool bVar3;
		MethodInfo *in_x3;
		Il2CppClass *pIVar4;
		Il2CppClass *object;

		if (*(int *)&SunsetCourt_TimeOfDay_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar4 = SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[7].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pIVar4,null);
		if (!bVar3) {
			if (*(int *)&SunsetCourt_TimeOfDay_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar4 = SunsetCourt_TimeOfDay_<>c_TypeInfo.interfaceOffsets[1].interfaceType;
			if (pIVar4 == null) {
				object = SunsetCourt_TimeOfDay_<>c_TypeInfo.interfaceOffsets.interfaceType;
				pIVar4 = func_0x02615454(System_Func<float,_float,_float>_TypeInfo);
				in_x3 = 0x0;
				System_Func<float,_float,_float>.ctor(pIVar4,object, (longlong)Method_SunsetCourt_TimeOfDay_<>c_<PatchTex>b__92_0__, 0x0);
				pSVar2 = SunsetCourt_TimeOfDay_<>c_TypeInfo;
				SunsetCourt_TimeOfDay_<>c_TypeInfo.interfaceOffsets[1].interfaceType = pIVar4;
				func_0x02614f88(pSVar2.interfaceOffsets + 1,pIVar4);
			}
			pIVar4 =  SunsetCourt_TimeOfDay.Tex(0x80,0x40,pIVar4,in_x3);
			pSVar1 = SunsetCourt_TimeOfDay_TypeInfo;
			SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[7].interfaceType = pIVar4;
			func_0x02614f88(pSVar1.interfaceOffsets + 7,pIVar4);
		}
		return  SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[7].interfaceType;
	}

	private static Texture2D Tex(int w, int h, Func<float, float, float> f)
	{
		long lVar1;
		UnityEngine_Texture_o *this;
		UnityEngine_Color32_array *colors;
		uint uVar2;
		long lVar3;
		ulong uVar4;
		ulong uVar5;
		float fVar6;
		float fVar7;

		this = func_0x02615454(UnityEngine_Texture2D_TypeInfo);
		UnityEngine_Texture2D.ctor(this,w,h,4,true);
		if (this != null) {
			UnityEngine_Texture.set_wrapMode(this,1);
			UnityEngine_Object.set_hideFlags(this,0x34);
			colors = func_0x02614ff8(UnityEngine_Color32___TypeInfo,h * w);
			if (0 < h) {
				uVar2 = 0;
				uVar5 = 0;
				do {
					if (0 < w) {
						if (f == null) goto LAB_02964070;
						lVar3 = (ulong)uVar2 << 0x20;
						uVar4 = 0;
						do {
							fVar6 = (float)(*(code *)f.invoke_impl) (((float)(int)uVar4 + 0.5) / (float)w, ((float)(int)uVar5 + 0.5) / (float)h,f.method_code,f.method);
							fVar7 = 0.0;
							if ((0.0 <= fVar6) && (fVar7 = fVar6, 1.0 < fVar6)) {
								fVar7 = 1.0;
							}
							if (colors == null) goto LAB_02964070;
							lVar1 = lVar3 >> 0x1e;
							uVar4 = uVar4 + 1;
							lVar3 = lVar3 + 0x100000000;
							*(uint *)((long)&colors[0].rgba + lVar1) = (int)(fVar7 * 255.0) << 0x18 | 0xffffff;
						} while ((uint)w != uVar4);
					}
					uVar5 = uVar5 + 1;
					uVar2 = uVar2 + w;
				} while (uVar5 != (uint)h);
			}
			UnityEngine_Texture2D.SetPixels32(this,colors);
			UnityEngine_Texture2D.Apply(this,true,true);
			return this;
		}
		LAB_02964070:
		ThrowNullReferenceException();
	}

	public int get_Applied()
	{
		return this.applied;
	}

	public void .ctor()
	{
		Il2CppClass *pIVar1;
		UnityEngine_Texture_array *pUVar2;
		undefined1 auVar3 [16];

		pUVar2 = func_0x02614ff8(UnityEngine_Texture___TypeInfo,4);
		this.skies = pUVar2;
		func_0x02614f88();
		pIVar1 = UnityEngine_Texture___TypeInfo;
		this.defaultMode = -1;
		this.sunAzimuth = 250.0;
		this.hazeScale = 1.0;
		pUVar2 = func_0x02614ff8(pIVar1,4);
		this.mirrorTex = pUVar2;
		func_0x02614f88();
		auVar3 = NEON_fmov(0x3f800000,4);
		this.shaftMode = -1;
		this.shaftWall = 17.0;
		this.shaftLo = 7.1;
		this.shaftHi = 9.5;
		(this.windowNight).b = (float)(int)auVar3._8_8_;
		(this.windowNight).a = (float)(int)((ulong)auVar3._8_8_ >> 0x20);
		(this.windowNight).r = (float)(int)auVar3._0_8_;
		(this.windowNight).g = (float)(int)((ulong)auVar3._0_8_ >> 0x20);
		this.floorY = 0.05;
		this.lastB = -1;
		this.lastT = -1.0;
		this.applied = -1;
		this.lastA = -1;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		SunsetCourt_TimeOfDay_c *pSVar1;
		System_String_o *pSVar2;
		int iVar3;
		Il2CppClass *pIVar4;
		System_Collections_Generic_List_T__o *this;
		long *plVar5;
		undefined8 uVar6;
		uint *puVar7;

		pIVar4 = func_0x02614ff8(string___TypeInfo,4);
		if (*(int *)&pIVar4.namespaze == 0) {
		LAB_029646c4:
			ThrowIndexOutOfRangeException();
		}
		(pIVar4.byval_arg).data = "NIGHT";
		func_0x02614f88(&pIVar4.byval_arg);
		if (((ulong)pIVar4.namespaze & 0xfffffffe) == 0) goto LAB_029646c4;
		puVar7 = &(pIVar4.byval_arg).bits;
		*(System_String_o **)puVar7 = "SUNSET";
		func_0x02614f88(puVar7);
		if (*(uint *)&pIVar4.namespaze < 3) goto LAB_029646c4;
		(pIVar4.this_arg).data = "DAY";
		func_0x02614f88(&pIVar4.this_arg);
		if (((ulong)pIVar4.namespaze & 0xfffffffc) == 0) goto LAB_029646c4;
		*(System_String_o **)&(pIVar4.this_arg).bits = "SUNDOWN";
		func_0x02614f88();
		SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets.interfaceType = pIVar4;
		func_0x02614f88(SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets,pIVar4);
		this =  func_0x02615454(System_Collections_Generic_List<TimeOfDay>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(this,Method_System_Collections_Generic_List<TimeOfDay>__ctor__);
		pSVar1 = SunsetCourt_TimeOfDay_TypeInfo;
		*(System_Collections_Generic_List_T__o **) &SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets.offset = this;
		func_0x02614f88(&pSVar1.interfaceOffsets.offset,this);
		iVar3 = UnityEngine_Shader.PropertyToID("_CW_DayAmb");
		pSVar2 = "_CW_SunCol";
		*(int *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[1].interfaceType = iVar3;
		iVar3 = UnityEngine_Shader.PropertyToID(pSVar2);
		pSVar2 = "_CW_Tod";
		*(int *)((long)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[1].interfaceType + 4) = iVar3;
		iVar3 = UnityEngine_Shader.PropertyToID(pSVar2);
		pSVar2 = "_CW_SkyRefl";
		SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[1].offset = iVar3;
		iVar3 = UnityEngine_Shader.PropertyToID(pSVar2);
		pSVar2 = "_CW_Haze";
		*(int *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[1].field_0xc = iVar3;
		iVar3 = UnityEngine_Shader.PropertyToID(pSVar2);
		pSVar2 = "_CW_SkyHi";
		*(int *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[2].interfaceType = iVar3;
		iVar3 = UnityEngine_Shader.PropertyToID(pSVar2);
		pIVar4 = float___TypeInfo;
		*(int *)((long)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[2].interfaceType + 4) = iVar3;
		plVar5 = (long *)func_0x02614ff8(pIVar4,10);
		if (plVar5 == (long *)0x0) {
		LAB_029646c8:
			uVar6 = func_0x02615498(&UNK_0118a677 /* constant table: int[] {1634890337, 1699151993, 1751336308, 1718960751} */);
		}
		else {
			if (plVar5[3] * (ulong)*(uint *)(*plVar5 + 0xfc) < 0x29) {
				func_0x05c33a00(plVar5 + 4,_DAT_06081a50);
				pSVar1 = SunsetCourt_TimeOfDay_TypeInfo;
				*(long **)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[2].offset = plVar5;
				func_0x02614f88(&pSVar1.interfaceOffsets[2].offset,plVar5);
				pIVar4 = func_0x02614ff8(int___TypeInfo,10);
				if (pIVar4 == null) goto LAB_029646c8;
				if ((long)pIVar4.namespaze * (ulong)*(uint *)(pIVar4.image + 0xfc) < 0x29) {
					func_0x05c33a00(&pIVar4.byval_arg,_DAT_06081dd8);
					pSVar1 = SunsetCourt_TimeOfDay_TypeInfo;
					SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[3].interfaceType = pIVar4;
					func_0x02614f88(pSVar1.interfaceOffsets + 3,pIVar4);
					pSVar2 = "_CW_Fill";
					pSVar1 = SunsetCourt_TimeOfDay_TypeInfo;
					SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[3].offset = -0x40800000;
					*(undefined4 *)&pSVar1.interfaceOffsets[3].field_0xc = 0xffffffff;
					iVar3 = UnityEngine_Shader.PropertyToID(pSVar2);
					pSVar2 = "_CW_Shade";
					*(int *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[4].interfaceType = iVar3;
					iVar3 = UnityEngine_Shader.PropertyToID(pSVar2);
					pSVar2 = "_CW_SkyClouds";
					*(int *)((long)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[4].interfaceType + 4) = iVar3;
					iVar3 = UnityEngine_Shader.PropertyToID(pSVar2);
					pSVar2 = "_CW_CloudTex";
					SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[4].offset = iVar3;
					iVar3 = UnityEngine_Shader.PropertyToID(pSVar2);
					pSVar2 = "_CW_Water";
					*(int *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[4].field_0xc = iVar3;
					iVar3 = UnityEngine_Shader.PropertyToID(pSVar2);
					pSVar2 = "_CW_Caustic";
					SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[5].offset = iVar3;
					iVar3 = UnityEngine_Shader.PropertyToID(pSVar2);
					pSVar2 = "_CW_SunDisc";
					*(int *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[5].field_0xc = iVar3;
					iVar3 = UnityEngine_Shader.PropertyToID(pSVar2);
					pSVar2 = "_BaseColor";
					*(int *)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[6].interfaceType = iVar3;
					iVar3 = UnityEngine_Shader.PropertyToID(pSVar2);
					*(int *)((long)&SunsetCourt_TimeOfDay_TypeInfo.interfaceOffsets[6].interfaceType + 4) = iVar3;
					return;
				}
			}
			uVar6 = func_0x02615494(&UNK_011247a7 /* constant table: int[] {1818585446, 1634230116, 1701602414, 1851867904} */,&UNK_0111ef14 /* constant table: int[] {1818585414, 1869488228, 1634476148, 543516530} */);
		}
		FUN_02615078(uVar6,0);
	}

	[CompilerGenerated]
	private Vector3 <Shafts>g__ToFloor|86_0(Vector3 p, ref TimeOfDay.<>c__DisplayClass86_0 )
	{
		return param_1 + *param_4 * (((param_2 - *(float *)(param_3 + 0x80)) + -0.012) / -param_4[1]);
	}
}

