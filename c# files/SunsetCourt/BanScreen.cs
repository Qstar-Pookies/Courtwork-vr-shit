// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum BanScreen.PreviewKind // TypeDefIndex: 2290
{
	// Fields
	public int value__; // 0x0
	public const BanScreen.PreviewKind BanTemp = 0;
	public const BanScreen.PreviewKind BanLife = 1;
	public const BanScreen.PreviewKind Kick = 2;
	public const BanScreen.PreviewKind ApkBlock = 3;
}

// Namespace: SunsetCourt
public class BanScreen : MonoBehaviour // TypeDefIndex: 2291
{
	// Fields
	public const string LayerName = "BanScreen";
	private const int FallbackLayer = 9;
	private static BanScreen I; // 0x0
	public static bool Preview; // 0x8
	public static int PreviewMins; // 0xC
	public static BanScreen.PreviewKind PreviewMode; // 0x10
	public static string PreviewReason; // 0x18
	public static bool PreviewHwidIp; // 0x20
	private Camera cam; // 0x20
	private int savedMask; // 0x28
	private CameraClearFlags savedFlags; // 0x2C
	private Color savedBg; // 0x30
	private float savedVolume; // 0x40
	private bool shown; // 0x44
	private float fade; // 0x48
	private Canvas canvas; // 0x50
	private CanvasGroup group; // 0x58
	private Image cardBg; // 0x60
	private Image cardRing; // 0x68
	private Image topBar; // 0x70
	private Image badgeBg; // 0x78
	private Image progressTrack; // 0x80
	private Image progressFill; // 0x88
	private Image reasonCard; // 0x90
	private Image detailCard; // 0x98
	private TextMeshProUGUI badgeText; // 0xA0
	private TextMeshProUGUI headline; // 0xA8
	private TextMeshProUGUI durationLine; // 0xB0
	private TextMeshProUGUI countdownLine; // 0xB8
	private TextMeshProUGUI reasonValue; // 0xC0
	private TextMeshProUGUI detailLabel; // 0xC8
	private TextMeshProUGUI detailValue; // 0xD0
	private TextMeshProUGUI footerText; // 0xD8
	private float nextText; // 0xE0
	private long previewUntil; // 0xE8
	private static readonly Color VoidBg; // 0x24
	private static readonly Color CardSurface; // 0x34
	private static readonly Color SubCardSurface; // 0x44
	private static readonly Color TrackSurface; // 0x54
	private static readonly Color Crimson; // 0x64
	private static readonly Color Coral; // 0x74
	private static readonly Color Amber; // 0x84
	private static readonly Color Flame; // 0x94

	// Properties
	private static int Layer { get; }

	// Methods

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics()
	{
		SunsetCourt_BanScreen_c *pSVar1;
		System_String_o *pSVar2;

		if (*(int *)&SunsetCourt_BanScreen_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		SunsetCourt_BanScreen_TypeInfo.interfaceOffsets.interfaceType = 0x0;
		func_0x02614f88(SunsetCourt_BanScreen_TypeInfo.interfaceOffsets,0);
		pSVar2 = "Auto-Green / Shot Manipulation";
		pSVar1 = SunsetCourt_BanScreen_TypeInfo;
		*(undefined1 *)&SunsetCourt_BanScreen_TypeInfo.interfaceOffsets.offset = 0;
		*(undefined4 *)&pSVar1.interfaceOffsets.field_0xc = 0x5a0;
		*(undefined4 *)&pSVar1.interfaceOffsets[1].interfaceType = 0;
		*(System_String_o **)&pSVar1.interfaceOffsets[1].offset = pSVar2;
		func_0x02614f88(&pSVar1.interfaceOffsets[1].offset);
		*(undefined1 *)&SunsetCourt_BanScreen_TypeInfo.interfaceOffsets[2].interfaceType = 1;
		return;
	}

	[RuntimeInitializeOnLoadMethod(1)]
	private static void Boot()
	{
		bool bVar1;
		UnityEngine_Object_o *target;
		Il2CppClass *pIVar2;

		if (*(int *)&SunsetCourt_BanScreen_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar2 = SunsetCourt_BanScreen_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pIVar2,null);
		if (!bVar1) {
			if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Application.get_isBatchMode();
			if (!bVar1) {
				target = func_0x02615454(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(target,"BanScreen");
				UnityEngine_Object.DontDestroyOnLoad(target);
				if (target != null) {
					pIVar2 =  UnityEngine_GameObject.AddComponent<__Canon>(target,  Method_UnityEngine_GameObject_AddComponent<BanScreen>__);
					SunsetCourt_BanScreen_TypeInfo.interfaceOffsets.interfaceType = pIVar2;
					if (iRam00000000065d2fc8 != 0) {
						func_0x027089a0(1L << ((ulong)SunsetCourt_BanScreen_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_BanScreen_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
					}
					return;
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void OnDestroy()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		Il2CppClass *x;

		if (*(int *)&SunsetCourt_BanScreen_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_BanScreen_TypeInfo,method);
			method = extraout_x1_00;
		}
		x = SunsetCourt_BanScreen_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,this);
		if (bVar1) {
			SunsetCourt_BanScreen.Hide(this,method_00);
			SunsetCourt_BanScreen_TypeInfo.interfaceOffsets.interfaceType = 0x0;
			if (iRam00000000065d2fc8 != 0) {
				func_0x027089a0(1L << ((ulong)SunsetCourt_BanScreen_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_BanScreen_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
			}
			return;
		}
		return;
	}

	private static int get_Layer()
	{
		int iVar1;

		iVar1 = UnityEngine_LayerMask.NameToLayer("BanScreen");
		if (iVar1 < 0) {
			iVar1 = 9;
		}
		return iVar1;
	}

	public static string Length(int mins)
	{
		System_String_o *pSVar1;
		uint uVar2;
		System_String_o **ppSVar3;
		System_String_o **ppSVar4;
		uint uStack_24;
		uint uStack_18;
		uint uStack_14;

		uStack_14 = mins;
		pSVar1 = "FOR LIFE";
		if (0 < mins) {
			if ((uint)mins % 0x5a0 == 0) {
				uStack_18 = (uint)mins / 0x5a0;
				pSVar1 = System_Int32.ToString((int)&uStack_18);
				ppSVar3 = &" DAY";
				ppSVar4 = &" DAYS";
				uVar2 = uStack_18;
			}
			else if ((uint)mins % 0x3c == 0) {
				uStack_24 = (uint)mins / 0x3c;
				pSVar1 = System_Int32.ToString((int)&uStack_24);
				ppSVar3 = &" HOUR";
				ppSVar4 = &" HOURS";
				uVar2 = uStack_24;
			}
			else {
				pSVar1 = System_Int32.ToString((int)&uStack_14);
				ppSVar3 = &" MINUTE";
				ppSVar4 = &" MINUTES";
				uVar2 = uStack_14;
			}
			if (uVar2 != 1) {
				ppSVar3 = ppSVar4;
			}
			pSVar1 = System_String.Concat("FOR ",pSVar1,*ppSVar3);
		}
		return pSVar1;
	}

	private static string TimeLeft(long until, bool kicked)
	{
		System_String_o *pSVar1;
		System_String_o *pSVar2;
		System_String_array *values;
		System_String_o **ppSVar3;
		double dVar4;
		System_DateTimeOffset_o left;
		System_DateTimeOffset_o right;
		uint uStack_54;
		System_DateTimeOffset_o SStack_50;
		System_TimeSpan_o SStack_38;

		SStack_50 = (System_DateTimeOffset_o)ZEXT816(0);
		uStack_54 = 0;
		if (until < 1) {
			ppSVar3 = &"PERMANENT  ·  THIS BAN DOES NOT EXPIRE";
		LAB_02822ba8:
			return *ppSVar3;
		}
		if (*(int *)&System_DateTimeOffset_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		left = System_DateTimeOffset.FromUnixTimeMilliseconds(until);
		right = System_DateTimeOffset.get_UtcNow();
		SStack_38 = System_DateTimeOffset.op_Subtraction(left,right);
		if (*(int *)&System_TimeSpan_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_TimeSpan_TypeInfo);
		}
		dVar4 = System_TimeSpan.get_TotalSeconds(&SStack_38);
		if (dVar4 < 1.0) {
			if (kicked) {
				ppSVar3 = &"REJOIN AVAILABLE NOW";
			}
			else {
				ppSVar3 = &"ENDING NOW";
			}
			goto LAB_02822ba8;
		}
		SStack_50 = System_DateTimeOffset.FromUnixTimeMilliseconds(until);
		SStack_50 = System_DateTimeOffset.ToLocalTime(&SStack_50);
		pSVar1 = System_DateTimeOffset.ToString(&SStack_50,"MMM d, h:mm tt");
		if (pSVar1 == null) {
		LAB_02823000:
			ThrowNullReferenceException();
		}
		pSVar1 = System_String.ToUpperInvariant(pSVar1);
		if (kicked) {
			dVar4 = System_TimeSpan.get_TotalMinutes(&SStack_38);
			uStack_54 = (int)dVar4 & ((int)dVar4 >> 0x1f ^ 0xffffffffU);
			pSVar1 = System_Int32.ToString((int)&uStack_54);
			uStack_54 = System_TimeSpan.get_Seconds(&SStack_38);
			uStack_54 = uStack_54 & ((int)uStack_54 >> 0x1f ^ 0xffffffffU);
			pSVar2 = System_Int32.ToString((int)&uStack_54,"00");
			pSVar1 = System_String.Concat("REJOIN AVAILABLE IN ",pSVar1,":",pSVar2);
			return pSVar1;
		}
		dVar4 = System_TimeSpan.get_TotalDays(&SStack_38);
		if (1.0 <= dVar4) {
			values = func_0x02614ff8(string___TypeInfo,8);
			if (values == null) goto LAB_02823000;
			if ((int)values.Length == 0) goto LAB_02822ffc;
			values[0] = "TIME LEFT: ";
			func_0x02614f88(values.m_Items);
			dVar4 = System_TimeSpan.get_TotalDays(&SStack_38);
			uStack_54 = (uint)dVar4;
			pSVar2 = System_Int32.ToString((int)&uStack_54);
			if ((values.Length & 0xfffffffe) == 0) goto LAB_02822ffc;
			values[1] = pSVar2;
			func_0x02614f88(values.m_Items + 1,pSVar2);
			if ((uint)values.Length < 3) goto LAB_02822ffc;
			values[2] = "D ";
			func_0x02614f88(values.m_Items + 2);
			uStack_54 = System_TimeSpan.get_Hours(&SStack_38);
			pSVar2 = System_Int32.ToString((int)&uStack_54);
			if ((values.Length & 0xfffffffc) == 0) goto LAB_02822ffc;
			values[3] = pSVar2;
			func_0x02614f88(values.m_Items + 3,pSVar2);
			if ((uint)values.Length < 5) goto LAB_02822ffc;
			values[4] = "H ";
			func_0x02614f88(values.m_Items + 4);
			uStack_54 = System_TimeSpan.get_Minutes(&SStack_38);
			pSVar2 = System_Int32.ToString((int)&uStack_54);
			if ((uint)values.Length < 6) goto LAB_02822ffc;
			values[5] = pSVar2;
			func_0x02614f88(values.m_Items + 5,pSVar2);
			if ((uint)values.Length < 7) goto LAB_02822ffc;
			ppSVar3 = &"M  ·  LIFTS ";
		}
		else {
			dVar4 = System_TimeSpan.get_TotalHours(&SStack_38);
			if (dVar4 < 1.0) {
				values = func_0x02614ff8(string___TypeInfo,5);
				if (values == null) goto LAB_02823000;
				if ((int)values.Length == 0) goto LAB_02822ffc;
				values[0] = "TIME LEFT: ";
				func_0x02614f88(values.m_Items);
				dVar4 = System_TimeSpan.get_TotalMinutes(&SStack_38);
				uStack_54 = (int)dVar4 & ((int)dVar4 >> 0x1f ^ 0xffffffffU);
				pSVar1 = System_Int32.ToString((int)&uStack_54);
				if ((values.Length & 0xfffffffe) == 0) goto LAB_02822ffc;
				values[1] = pSVar1;
				func_0x02614f88(values.m_Items + 1,pSVar1);
				if ((uint)values.Length < 3) goto LAB_02822ffc;
				values[2] = "M ";
				func_0x02614f88(values.m_Items + 2);
				uStack_54 = System_TimeSpan.get_Seconds(&SStack_38);
				uStack_54 = uStack_54 & ((int)uStack_54 >> 0x1f ^ 0xffffffffU);
				pSVar1 = System_Int32.ToString((int)&uStack_54);
				if ((values.Length & 0xfffffffc) == 0) goto LAB_02822ffc;
				values[3] = pSVar1;
				func_0x02614f88(values.m_Items + 3,pSVar1);
				if ((uint)values.Length < 5) goto LAB_02822ffc;
				values[4] = "S";
				func_0x02614f88();
				goto LAB_02822ff0;
			}
			values = func_0x02614ff8(string___TypeInfo,8);
			if (values == null) goto LAB_02823000;
			if ((int)values.Length == 0) goto LAB_02822ffc;
			values[0] = "TIME LEFT: ";
			func_0x02614f88(values.m_Items);
			dVar4 = System_TimeSpan.get_TotalHours(&SStack_38);
			uStack_54 = (uint)dVar4;
			pSVar2 = System_Int32.ToString((int)&uStack_54);
			if ((values.Length & 0xfffffffe) == 0) goto LAB_02822ffc;
			values[1] = pSVar2;
			func_0x02614f88(values.m_Items + 1,pSVar2);
			if ((uint)values.Length < 3) goto LAB_02822ffc;
			values[2] = "H ";
			func_0x02614f88(values.m_Items + 2);
			uStack_54 = System_TimeSpan.get_Minutes(&SStack_38);
			pSVar2 = System_Int32.ToString((int)&uStack_54);
			if ((values.Length & 0xfffffffc) == 0) goto LAB_02822ffc;
			values[3] = pSVar2;
			func_0x02614f88(values.m_Items + 3,pSVar2);
			if ((uint)values.Length < 5) goto LAB_02822ffc;
			values[4] = "M ";
			func_0x02614f88(values.m_Items + 4);
			uStack_54 = System_TimeSpan.get_Seconds(&SStack_38);
			pSVar2 = System_Int32.ToString((int)&uStack_54);
			if ((uint)values.Length < 6) goto LAB_02822ffc;
			values[5] = pSVar2;
			func_0x02614f88(values.m_Items + 5,pSVar2);
			if ((uint)values.Length < 7) goto LAB_02822ffc;
			ppSVar3 = &"S  ·  LIFTS ";
		}
		values[6] = *ppSVar3;
		func_0x02614f88(values.m_Items + 6);
		if ((values.Length & 0xfffffff8) == 0) {
		LAB_02822ffc:
			ThrowIndexOutOfRangeException();
		}
		values[7] = pSVar1;
		func_0x02614f88(values.m_Items + 7,pSVar1);
		LAB_02822ff0:
		pSVar1 = System_String.Concat(values);
		return pSVar1;
	}

	private void LateUpdate()
	{
		SunsetCourt_BanScreen_c *pSVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		int iVar5;
		uint uVar6;
		MethodInfo *pMVar7;
		UnityEngine_Camera_o *__this_00;
		MethodInfo *extraout_x0;
		MethodInfo *extraout_x0_00;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_Transform_o *pUVar9;
		UnityEngine_GameObject_o *pUVar10;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_13;
		MethodInfo *extraout_x1_14;
		MethodInfo *extraout_x1_15;
		MethodInfo *extraout_x1_16;
		longlong lVar11;
		long lVar12;
		UnityEngine_Camera_o **ppUVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Color_o UVar17;
		System_DateTimeOffset_o SStack_60;

		SStack_60 = (System_DateTimeOffset_o)ZEXT816(0);
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method = extraout_x1_00;
		}
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method = extraout_x1_02;
		}
		if (*(char *)((long)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[1].interfaceType + 5) == '\0') {
		LAB_02823180:
			bVar4 = true;
		}
		else {
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				method = extraout_x1_04;
			}
			if (*(long *)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[1].offset < 1) goto LAB_02823180;
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			lVar12 = *(long *)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[1].offset;
			if (*(int *)&System_DateTimeOffset_TypeInfo.field_0xdc == 0) {
				func_0x02615088(System_DateTimeOffset_TypeInfo);
			}
			SStack_60 = System_DateTimeOffset.get_UtcNow();
			pMVar7 =  System_DateTimeOffset.ToUnixTimeMilliseconds(&SStack_60);
			method = extraout_x1_05;
			if (lVar12 <= (long)pMVar7) {
				SunsetCourt_ModGuard.ExpireBan(pMVar7);
				method = extraout_x1_06;
			}
			bVar4 = false;
		}
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method = extraout_x1_08;
		}
		if ((char)SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[4].offset == '\0') {
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar2 = System_String.IsNullOrEmpty( SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[4].interfaceType);
			bVar2 = !bVar2;
			method = extraout_x1_09;
		}
		else {
			bVar2 = true;
		}
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method = extraout_x1_11;
		}
		if (bVar2 == false && *(char *)((long)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[1].interfaceType + 5) == '\0') {
			if (*(int *)&SunsetCourt_BanScreen_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				method = extraout_x1_12;
			}
			if ((char)SunsetCourt_BanScreen_TypeInfo.interfaceOffsets.offset == '\0') {
				if (this.shown == false) {
					return;
				}
				SunsetCourt_BanScreen.Hide(this,method);
				return;
			}
		}
		else if (*(int *)&SunsetCourt_BanScreen_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		__this_00 = SunsetCourt_HeadCam.Get();
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(__this_00,null);
		if (bVar3) {
			return;
		}
		ppUVar13 = &this.cam;
		bVar3 = UnityEngine_Object.op_Inequality(__this_00,*ppUVar13);
		pMVar7 = (ulong)bVar3;
		if (bVar3) {
			SunsetCourt_BanScreen.Hide(this,method_00);
			this.cam = __this_00;
			func_0x02614f88(ppUVar13,__this_00);
			if (__this_00 == null) goto LAB_02823698;
			iVar5 = UnityEngine_Camera.get_cullingMask(__this_00);
			this.savedMask = iVar5;
			iVar5 = UnityEngine_Camera.get_clearFlags(__this_00);
			this.savedFlags = iVar5;
			UVar17 = UnityEngine_Camera.get_backgroundColor(__this_00);
			(this.savedBg).r = UVar17.r;
			(this.savedBg).g = UVar17.g;
			(this.savedBg).b = UVar17.b;
			(this.savedBg).a = UVar17.a;
			pMVar7 = extraout_x0;
		}
		if (this.shown == false) {
			this.fade = 0.0;
			this.shown = true;
			fVar14 = UnityEngine_AudioListener.get_volume();
			pSVar1 = SunsetCourt_BanScreen_TypeInfo;
			this.savedVolume = fVar14;
			pMVar7 = extraout_x1_13;
			if ((char)pSVar1.interfaceOffsets.offset == '\0') {
		LAB_028233b0:
				lVar11 = 0;
			}
			else {
				if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					pMVar7 = extraout_x1_15;
				}
				if ((*(char *)((long)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[1].interfaceType + 5) != '\0') || (*(int *)&SunsetCourt_BanScreen_TypeInfo.interfaceOffsets[1].interfaceType == 1)) goto LAB_028233b0;
				if ((bVar4) && (*(int *)&System_DateTimeOffset_TypeInfo.field_0xdc == 0)) {
					func_0x02615088();
				}
				SStack_60 = System_DateTimeOffset.get_UtcNow();
				lVar11 = System_DateTimeOffset.ToUnixTimeMilliseconds(&SStack_60);
				if (*(int *)&SunsetCourt_BanScreen_TypeInfo.interfaceOffsets[1].interfaceType == 2) {
					uVar6 = 1;
				}
				else {
					uVar6 = *(uint *)&SunsetCourt_BanScreen_TypeInfo.interfaceOffsets.field_0xc;
					if ((int)uVar6 < 2) {
						uVar6 = 1;
					}
				}
				lVar11 = lVar11 + (ulong)uVar6 * 60000;
				pMVar7 = extraout_x1_16;
			}
			this.previewUntil = lVar11;
			SunsetCourt_BanScreen.Build(this,pMVar7);
			pMVar7 = extraout_x0_00;
		}
		uVar6 = SunsetCourt_BanScreen.get_Layer(pMVar7);
		if (*ppUVar13 != null) {
			UnityEngine_Camera.set_cullingMask(*ppUVar13,1 << (ulong)(uVar6 & 0x1f));
			if (*ppUVar13 != null) {
				UnityEngine_Camera.set_clearFlags(*ppUVar13,2);
				if (*ppUVar13 != null) {
					UnityEngine_Camera.set_backgroundColor(*ppUVar13, * ((long)&SunsetCourt_BanScreen_TypeInfo.interfaceOffsets[2].interfaceType + 4));
					UnityEngine_AudioListener.set_volume(0.0);
					if ((this.canvas != null) && (pUVar8 = UnityEngine_Component.get_transform(this.canvas), pUVar8 != null)) {
						pUVar8 = UnityEngine_Transform.get_parent(pUVar8);
						if (*ppUVar13 != null) {
							pUVar9 = UnityEngine_Component.get_transform(*ppUVar13);
							pMVar7 = 0x0;
							bVar4 = UnityEngine_Object.op_Inequality(pUVar8,pUVar9);
							if (bVar4) {
								if (this.canvas == null) goto LAB_02823698;
								pUVar8 = UnityEngine_Component.get_transform(this.canvas);
								if ((*ppUVar13 == null) || (pUVar9 = UnityEngine_Component.get_transform(*ppUVar13), pUVar8 == null)) goto LAB_02823698;
								pMVar7 = 0x0;
								UnityEngine_Transform.SetParent(pUVar8,pUVar9,false);
								if ((this.canvas == null) || (pUVar8 = UnityEngine_Component.get_transform(this.canvas), pUVar8 == null)) goto LAB_02823698;
								UnityEngine_Transform.set_localPosition(pUVar8,(UnityEngine_Vector3_o)(ZEXT412(0x3fb5c28f) << 0x40));
								if ((this.canvas == null) || (pUVar8 = UnityEngine_Component.get_transform(this.canvas), pUVar8 == null)) goto LAB_02823698;
								UnityEngine_Transform.set_localRotation(pUVar8,* UnityEngine_Quaternion_TypeInfo.interfaceOffsets);
							}
							if ((this.canvas != null) && (pUVar10 = UnityEngine_Component.get_gameObject(this.canvas), pUVar10 != null)) {
								bVar4 = UnityEngine_GameObject.get_activeSelf(pUVar10);
								if (!bVar4) {
									if ((this.canvas == null) || (pUVar10 = UnityEngine_Component.get_gameObject(this.canvas), pUVar10 == null)) goto LAB_02823698;
									pMVar7 = 0x0;
									UnityEngine_GameObject.SetActive(pUVar10,true);
								}
								fVar16 = this.fade;
								fVar15 = UnityEngine_Time.get_unscaledDeltaTime();
								fVar15 = fVar15 / 0.35;
								fVar14 = -fVar15;
								if (0.0 <= 1.0 - fVar16) {
									fVar14 = fVar15;
								}
								fVar14 = fVar16 + fVar14;
								if (ABS(1.0 - fVar16) <= fVar15) {
									fVar14 = 1.0;
								}
								this.fade = fVar14;
								fVar15 = 0.0;
								if ((0.0 <= fVar14) && (fVar15 = fVar14, 1.0 < fVar14)) {
									fVar15 = 1.0;
								}
								if (this.group != null) {
									UnityEngine_CanvasGroup.set_alpha(this.group,fVar15 * fVar15 * (3.0 - (fVar15 + fVar15)));
									fVar14 = UnityEngine_Time.get_unscaledTime();
									if (this.nextText <= fVar14) {
										fVar14 = UnityEngine_Time.get_unscaledTime();
										this.nextText = fVar14 + 0.25;
										SunsetCourt_BanScreen.RefreshContent(this,bVar2,pMVar7);
									}
									return;
								}
							}
						}
					}
				}
			}
		}
		LAB_02823698:
		ThrowNullReferenceException();
	}

	private void RefreshContent(bool liveApkBlock)
	{
		System_String_o **ppSVar1;
		int iVar2;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		bool ip;
		bool bVar7;
		bool bVar8;
		MethodInfo *method_00;
		System_String_o *pSVar9;
		TMPro_TextMeshProUGUI_o *pTVar10;
		longlong lVar11;
		Il2CppClass *__this_00;
		System_String_o *pSVar12;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *extraout_x1_13;
		MethodInfo *extraout_x1_14;
		MethodInfo *method_01;
		MethodInfo *pMVar13;
		MethodInfo *in_x3;
		Il2CppRuntimeInterfaceOffsetPair *pIVar14;
		undefined4 *puVar15;
		System_String_o **ppSVar16;
		int *piVar17;
		undefined4 *puVar18;
		long until;
		int mins;
		char cVar19;
		char cVar20;
		float fVar21;
		float fVar22;
		UnityEngine_Color_o accent;
		System_String_o *pSStack_88;
		System_DateTimeOffset_o SStack_80;

		pMVar13 = (ulong)liveApkBlock;
		SStack_80 = (System_DateTimeOffset_o)ZEXT816(0);
		if (*(int *)&SunsetCourt_BanScreen_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			pMVar13 = extraout_x1_00;
		}
		if ((char)SunsetCourt_BanScreen_TypeInfo.interfaceOffsets.offset == '\0') {
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				pMVar13 = extraout_x1_04;
			}
		LAB_02824644:
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				pMVar13 = extraout_x1_06;
			}
			mins = *(int *)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[2].interfaceType;
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				pMVar13 = extraout_x1_08;
			}
			until = *(long *)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[1].offset;
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				pMVar13 = extraout_x1_10;
			}
			pSStack_88 = *(System_String_o **)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[2].offset;
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				pMVar13 = extraout_x1_12;
			}
			cVar20 = (char)SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[3].offset;
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				pMVar13 = extraout_x1_14;
			}
			bVar5 = true;
			cVar19 = *(char *)((long)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[3].offset + 1);
			bVar6 = cVar19 != '\0';
			ip = cVar20 != '\0';
			bVar8 = bVar5;
			if (liveApkBlock) {
		LAB_02824780:
				bVar3 = true;
				bVar8 = true;
				pIVar14 = SunsetCourt_BanScreen_TypeInfo.interfaceOffsets;
				puVar15 = (undefined4 *)((long)&pIVar14[9].interfaceType + 4);
				piVar17 = &pIVar14[9].offset;
				puVar18 = (undefined4 *)&pIVar14[9].field_0xc;
				pIVar14 = pIVar14 + 10;
			}
			else {
		LAB_028247e0:
				bVar5 = bVar8;
				if (mins == 1) {
					bVar3 = false;
					bVar8 = false;
					pIVar14 = SunsetCourt_BanScreen_TypeInfo.interfaceOffsets;
					puVar15 = (undefined4 *)((long)&pIVar14[8].interfaceType + 4);
					piVar17 = &pIVar14[8].offset;
					puVar18 = (undefined4 *)&pIVar14[8].field_0xc;
					pIVar14 = pIVar14 + 9;
				}
				else {
					if ((mins < 1) || (until < 1)) goto LAB_02824850;
					bVar8 = false;
					bVar3 = true;
					pIVar14 = SunsetCourt_BanScreen_TypeInfo.interfaceOffsets;
					puVar15 = (undefined4 *)((long)&pIVar14[7].interfaceType + 4);
					piVar17 = &pIVar14[7].offset;
					puVar18 = (undefined4 *)&pIVar14[7].field_0xc;
					pIVar14 = pIVar14 + 8;
				}
			}
			bVar4 = true;
		}
		else {
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				pMVar13 = extraout_x1_01;
			}
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				pMVar13 = extraout_x1_03;
			}
			if ((*(char *)((long)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[1].interfaceType + 5) != '\0') || (liveApkBlock)) goto LAB_02824644;
			pIVar14 = SunsetCourt_BanScreen_TypeInfo.interfaceOffsets;
			iVar2 = *(int *)&pIVar14[1].interfaceType;
			if (iVar2 == 2) {
				mins = 1;
		LAB_028247b4:
				cVar20 = *(char *)&pIVar14[2].interfaceType;
				until = this.previewUntil;
				bVar5 = false;
				pSStack_88 = *(System_String_o **)&pIVar14[1].offset;
				bVar6 = cVar20 != '\0';
				ip = bVar6;
				bVar8 = false;
				cVar19 = cVar20;
				if (iVar2 == 3) goto LAB_02824780;
				goto LAB_028247e0;
			}
			if (iVar2 != 1) {
				mins = *(int *)&pIVar14.field_0xc;
				goto LAB_028247b4;
			}
			cVar20 = *(char *)&pIVar14[2].interfaceType;
			pSStack_88 = *(System_String_o **)&pIVar14[1].offset;
			mins = 0;
			bVar5 = false;
			until = 0;
			bVar6 = cVar20 != '\0';
			ip = bVar6;
			cVar19 = cVar20;
		LAB_02824850:
			bVar8 = false;
			bVar4 = false;
			bVar3 = true;
			pIVar14 = SunsetCourt_BanScreen_TypeInfo.interfaceOffsets;
			puVar15 = (undefined4 *)((long)&pIVar14[6].interfaceType + 4);
			piVar17 = &pIVar14[6].offset;
			puVar18 = (undefined4 *)&pIVar14[6].field_0xc;
			pIVar14 = pIVar14 + 7;
		}
		accent.r = *puVar15;
		accent.g = *piVar17;
		accent.b = *puVar18;
		accent.a = *(undefined4 *)&pIVar14.interfaceType;
		SunsetCourt_BanScreen.ApplyAccent(this,accent,pMVar13);
		pSVar9 = SunsetCourt_ModGuard.get_MyPublicId(method_00);
		bVar7 = System_String.IsNullOrEmpty(pSVar9);
		pSVar12 = "";
		if (!bVar7) {
			in_x3 = 0x0;
			pSVar12 = System_String.Concat("PLAYER ID: #",pSVar9,"   ·   ");
		}
		pTVar10 = this.badgeText;
		if (bVar8) {
			if (pTVar10 != null) {
				(*(code *)(pTVar10.klass.vtable)._63_get_text.method) (pTVar10,"INTEGRITY CHECK FAILED",(pTVar10.klass.vtable)._64_set_text.methodPtr);
				pTVar10 = this.headline;
				if (pTVar10 != null) {
					(*(code *)(pTVar10.klass.vtable)._63_get_text.method) (pTVar10,"UNOFFICIAL APK BLOCKED",(pTVar10.klass.vtable)._64_set_text.methodPtr);
					pTVar10 = this.durationLine;
					if (pTVar10 != null) {
						(*(code *)(pTVar10.klass.vtable)._63_get_text.method) (pTVar10,"OFFICIAL META QUEST STORE BUILD REQUIRED",(pTVar10.klass.vtable)._64_set_text.methodPtr);
						pTVar10 = this.countdownLine;
						if (pTVar10 != null) {
							pMVar13 = (pTVar10.klass.vtable)._64_set_text.methodPtr;
							(*(code *)(pTVar10.klass.vtable)._63_get_text.method)(pTVar10,"SIDELOADED, RE-SIGNED, OR MODIFIED APKS CANNOT PLAY ONLINE");
							SunsetCourt_BanScreen.SetProgress(this,false,0.0,pMVar13);
							pTVar10 = this.reasonValue;
							if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar6 = System_String.IsNullOrEmpty( SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[4].interfaceType);
							pSVar9 = "UNOFFICIAL APK SOURCE";
							if (!bVar6) {
								if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								__this_00 = SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[4].interfaceType;
								if (__this_00 == null) goto LAB_02825040;
								pSVar9 = System_String.ToUpperInvariant(__this_00);
								pSVar9 = System_String.Concat("DETECTED: ",pSVar9);
							}
							if (pTVar10 != null) {
								(*(code *)(pTVar10.klass.vtable)._63_get_text.method) (pTVar10,pSVar9,(pTVar10.klass.vtable)._64_set_text.methodPtr);
								pTVar10 = this.detailLabel;
								if (pTVar10 != null) {
									(*(code *)(pTVar10.klass.vtable)._63_get_text.method) (pTVar10,"HOW TO FIX", (pTVar10.klass.vtable)._64_set_text.methodPtr);
									pTVar10 = this.detailValue;
									if (pTVar10 != null) {
										(*(code *)(pTVar10.klass.vtable)._63_get_text.method) (pTVar10,"UNINSTALL THIS BUILD AND DOWNLOAD COURTWORK VR DIRECTLY FROM THE META QUEST STORE.", (pTVar10.klass.vtable)._64_set_text.methodPtr);
										pTVar10 = this.footerText;
										pSVar12 = System_String.Concat(pSVar12,"COURTWORK VR  ·  SERVER-SIDED ANTI-CHEAT");
										if (pTVar10 != null) {
											(*(code *)(pTVar10.klass.vtable)._63_get_text.method) (pTVar10,pSVar12,(pTVar10.klass.vtable)._64_set_text.methodPtr);
											return;
										}
									}
								}
							}
						}
					}
				}
			}
			goto LAB_02825040;
		}
		if (bVar3) {
			if (bVar4) {
				if (pTVar10 == null) goto LAB_02825040;
				ppSVar16 = &"TEMPORARY SUSPENSION";
				if (cVar19 != '\0' || cVar20 != '\0') {
					ppSVar16 = &"SUSPENDED · HWID / IP LOCKED";
				}
				(*(code *)(pTVar10.klass.vtable)._63_get_text.method) (pTVar10,*ppSVar16,(pTVar10.klass.vtable)._64_set_text.methodPtr);
				pTVar10 = this.headline;
				if (pTVar10 == null) goto LAB_02825040;
				(*(code *)(pTVar10.klass.vtable)._63_get_text.method) (pTVar10,"YOU HAVE BEEN BANNED",(pTVar10.klass.vtable)._64_set_text.methodPtr);
				pTVar10 = this.durationLine;
				pSVar9 = SunsetCourt_BanScreen.Length(mins,method_01);
				pSVar9 = System_String.Concat("SUSPENDED ",pSVar9);
				if (pTVar10 == null) goto LAB_02825040;
				pMVar13 = (pTVar10.klass.vtable)._64_set_text.methodPtr;
				(*(code *)(pTVar10.klass.vtable)._63_get_text.method)(pTVar10,pSVar9);
				pTVar10 = this.countdownLine;
				pSVar9 = SunsetCourt_BanScreen.TimeLeft(until,false,pMVar13);
				if (pTVar10 == null) goto LAB_02825040;
				pMVar13 = (pTVar10.klass.vtable)._64_set_text.methodPtr;
				(*(code *)(pTVar10.klass.vtable)._63_get_text.method)(pTVar10,pSVar9);
				fVar22 = 60000.0;
				if (60000.0 <= (float)mins * 60000.0) {
					fVar22 = (float)mins * 60000.0;
				}
				fVar21 = 0.0;
				if (0 < until) {
					if (*(int *)&System_DateTimeOffset_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					SStack_80 = System_DateTimeOffset.get_UtcNow();
					lVar11 = System_DateTimeOffset.ToUnixTimeMilliseconds(&SStack_80);
					fVar21 = 0.0;
					if (0.0 <= (float)(until - lVar11)) {
						fVar21 = (float)(until - lVar11);
					}
				}
				fVar21 = fVar21 / fVar22;
				fVar22 = 0.0;
				if ((0.0 <= fVar21) && (fVar22 = fVar21, 1.0 < fVar21)) {
					fVar22 = 1.0;
				}
				bVar8 = true;
			}
			else {
				if (pTVar10 == null) goto LAB_02825040;
				ppSVar16 = &"PERMANENT IP BAN";
				ppSVar1 = &"PERMANENT HWID + IP BAN";
				if (!ip) {
					ppSVar16 = &"PERMANENT BAN";
					ppSVar1 = &"PERMANENT HWID BAN";
				}
				if (!bVar6) {
					ppSVar1 = ppSVar16;
				}
				(*(code *)(pTVar10.klass.vtable)._63_get_text.method) (pTVar10,*ppSVar1,(pTVar10.klass.vtable)._64_set_text.methodPtr);
				pTVar10 = this.headline;
				if (pTVar10 == null) goto LAB_02825040;
				(*(code *)(pTVar10.klass.vtable)._63_get_text.method) (pTVar10,"YOU HAVE BEEN BANNED",(pTVar10.klass.vtable)._64_set_text.methodPtr);
				pTVar10 = this.durationLine;
				if (pTVar10 == null) goto LAB_02825040;
				(*(code *)(pTVar10.klass.vtable)._63_get_text.method) (pTVar10,"BANNED FOR LIFE",(pTVar10.klass.vtable)._64_set_text.methodPtr);
				pTVar10 = this.countdownLine;
				if (pTVar10 == null) goto LAB_02825040;
				pMVar13 = (pTVar10.klass.vtable)._64_set_text.methodPtr;
				(*(code *)(pTVar10.klass.vtable)._63_get_text.method)(pTVar10,"PERMANENT  ·  THIS BAN DOES NOT EXPIRE");
				fVar22 = 0.0;
				bVar8 = false;
			}
			SunsetCourt_BanScreen.SetProgress(this,bVar8,fVar22,pMVar13);
			pTVar10 = this.reasonValue;
			bVar8 = System_String.IsNullOrEmpty(pSStack_88);
			pSVar9 = "BREAKING THE RULES";
			if (!bVar8) {
				if (pSStack_88 == null) goto LAB_02825040;
				pSVar9 = System_String.ToUpperInvariant(pSStack_88);
			}
			if (pTVar10 == null) goto LAB_02825040;
			(*(code *)(pTVar10.klass.vtable)._63_get_text.method) (pTVar10,pSVar9,(pTVar10.klass.vtable)._64_set_text.methodPtr);
			pTVar10 = this.detailLabel;
			if (pTVar10 == null) goto LAB_02825040;
			(*(code *)(pTVar10.klass.vtable)._63_get_text.method) (pTVar10,"ENFORCEMENT LOCKS",(pTVar10.klass.vtable)._64_set_text.methodPtr);
			pTVar10 = this.detailValue;
			if (bVar5) {
				if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				ppSVar16 = (System_String_o **)(SunsetCourt_ModGuard_TypeInfo.interfaceOffsets + 3);
			}
			else {
				ppSVar16 = &"";
			}
			pSVar9 = SunsetCourt_BanScreen.BuildLockLine(ip,bVar6, ((Il2CppRuntimeInterfaceOffsetPair *)ppSVar16).interfaceType,in_x3);
			if (pTVar10 == null) goto LAB_02825040;
			(*(code *)(pTVar10.klass.vtable)._63_get_text.method) (pTVar10,pSVar9,(pTVar10.klass.vtable)._64_set_text.methodPtr);
			ppSVar16 = &"APPEALS: OFFICIAL COURTWORK VR DISCORD";
		}
		else {
			if (pTVar10 == null) goto LAB_02825040;
			(*(code *)(pTVar10.klass.vtable)._63_get_text.method) (pTVar10,"REMOVED FROM LOBBY",(pTVar10.klass.vtable)._64_set_text.methodPtr);
			pTVar10 = this.headline;
			if (pTVar10 == null) goto LAB_02825040;
			(*(code *)(pTVar10.klass.vtable)._63_get_text.method) (pTVar10,"YOU WERE KICKED",(pTVar10.klass.vtable)._64_set_text.methodPtr);
			pTVar10 = this.durationLine;
			if (pTVar10 == null) goto LAB_02825040;
			pMVar13 = (pTVar10.klass.vtable)._64_set_text.methodPtr;
			(*(code *)(pTVar10.klass.vtable)._63_get_text.method)(pTVar10,"TEMPORARY LOBBY COOLDOWN");
			pTVar10 = this.countdownLine;
			pSVar9 = SunsetCourt_BanScreen.TimeLeft(until,true,pMVar13);
			if (pTVar10 == null) goto LAB_02825040;
			pMVar13 = (pTVar10.klass.vtable)._64_set_text.methodPtr;
			(*(code *)(pTVar10.klass.vtable)._63_get_text.method)(pTVar10,pSVar9);
			if (until < 1) {
				fVar22 = 0.0;
			}
			else {
				if (*(int *)&System_DateTimeOffset_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				SStack_80 = System_DateTimeOffset.get_UtcNow();
				lVar11 = System_DateTimeOffset.ToUnixTimeMilliseconds(&SStack_80);
				fVar22 = 0.0;
				if (0.0 <= (float)(until - lVar11)) {
					fVar22 = (float)(until - lVar11);
				}
			}
			fVar21 = 1.0;
			if (fVar22 / 60000.0 <= 1.0) {
				fVar21 = fVar22 / 60000.0;
			}
			SunsetCourt_BanScreen.SetProgress(this,true,fVar21,pMVar13);
			pTVar10 = this.reasonValue;
			bVar6 = System_String.IsNullOrEmpty(pSStack_88);
			pSVar9 = "REMOVED BY MODERATOR";
			if (!bVar6) {
				if (pSStack_88 == null) goto LAB_02825040;
				pSVar9 = System_String.ToUpperInvariant(pSStack_88);
			}
			if (pTVar10 == null) goto LAB_02825040;
			(*(code *)(pTVar10.klass.vtable)._63_get_text.method) (pTVar10,pSVar9,(pTVar10.klass.vtable)._64_set_text.methodPtr);
			pTVar10 = this.detailLabel;
			if (pTVar10 == null) goto LAB_02825040;
			(*(code *)(pTVar10.klass.vtable)._63_get_text.method) (pTVar10,"WHAT HAPPENS NEXT",(pTVar10.klass.vtable)._64_set_text.methodPtr);
			pTVar10 = this.detailValue;
			if (pTVar10 == null) goto LAB_02825040;
			(*(code *)(pTVar10.klass.vtable)._63_get_text.method) (pTVar10,"WAIT FOR THE COOLDOWN TIMER TO FINISH, THEN YOU CAN REJOIN ANY LOBBY.",(pTVar10.klass.vtable)._64_set_text.methodPtr);
			ppSVar16 = &"COURTWORK VR  ·  MODERATION SYSTEM";
		}
		pTVar10 = this.footerText;
		pSVar12 = System_String.Concat(pSVar12,*ppSVar16);
		if (pTVar10 != null) {
			(*(code *)(pTVar10.klass.vtable)._63_get_text.method) (pTVar10,pSVar12,(pTVar10.klass.vtable)._64_set_text.methodPtr);
			return;
		}
		LAB_02825040:
		ThrowNullReferenceException();
	}

	private static string BuildLockLine(bool ip, bool hwid, string block)
	{
		int iVar1;
		System_String_o *pSVar2;
		bool bVar3;
		Il2CppClass *pIVar4;
		Il2CppClass *pIVar5;
		System_String_o *pSVar6;
		Il2CppClass *pIVar7;
		Il2CppClass *pIVar8;

		pIVar4 = "ACCOUNT  ·  META UID";
		if (hwid) {
			pIVar4 =  System_String.Concat("ACCOUNT  ·  META UID","  ·  HEADSET HWID");
		}
		if (ip) {
			pIVar4 =  System_String.Concat(pIVar4,"  ·  IP ADDRESS");
		}
		bVar3 = System_String.IsNullOrEmpty(block);
		if (bVar3) {
			return pIVar4;
		}
		pIVar5 = System_String.ToUpperInvariant(block);
		pSVar2 = "\nCODE: ";
		pIVar8 = "\nCODE: ";
		pIVar7 = pIVar5;
		if (((((pIVar4 != null) && (*(int *)&pIVar4.name != 0)) && (pIVar8 = pIVar4, "\nCODE: " != null)) && (("\nCODE: "._stringLength != 0 && (pIVar7 = "\nCODE: ", pIVar5 != null)))) && (*(int *)&pIVar5.name != 0)) {
			pSVar6 =  func_0x0262c958("\nCODE: "._stringLength + *(int *)&pIVar4.name + *(int *)&pIVar5.name,"\nCODE: ",pIVar5,0);
			FUN_047d481c(pSVar6,0,pIVar4);
			FUN_047d481c(pSVar6,*(undefined4 *)&pIVar4.name,pSVar2);
			FUN_047d481c(pSVar6,pSVar2._stringLength + *(int *)&pIVar4.name,pIVar5);
			return pSVar6;
		}
		if ((pIVar8 == null) || (iVar1 = *(int *)&pIVar8.name, iVar1 == 0)) {
			if ((pIVar7 == null) || (pIVar8 = pIVar7, *(int *)&pIVar7.name == 0)) {
				pIVar8 = string_TypeInfo.interfaceOffsets.interfaceType;
			}
		}
		else if ((pIVar7 != null) && (*(int *)&pIVar7.name != 0)) {
			pIVar4 = func_0x0262c958(*(int *)&pIVar7.name + iVar1,pIVar7,pIVar5,0);
			FUN_047d481c(pIVar4,0,pIVar8);
			FUN_047d481c(pIVar4,iVar1,pIVar7);
			pIVar8 = pIVar4;
		}
		return pIVar8;
	}

	private void ApplyAccent(Color accent)
	{
		bool bVar1;
		TMPro_TextMeshProUGUI_o *pTVar2;
		MethodInfo *extraout_x1;
		UnityEngine_UI_Image_o *pUVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;

		fVar7 = accent.a;
		fVar6 = accent.b;
		fVar5 = accent.g;
		fVar4 = accent.r;
		pUVar3 = this.topBar;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			pUVar3 = this.topBar;
			if (pUVar3 == null) goto LAB_02825238;
			(*(code *)(pUVar3.klass.vtable)._22_get_color.method) (fVar4,fVar5,fVar6,fVar7,pUVar3,(pUVar3.klass.vtable)._23_set_color.methodPtr);
		}
		bVar1 = UnityEngine_Object.op_Inequality(this.cardRing,null);
		if (bVar1) {
			pUVar3 = this.cardRing;
			if (pUVar3 == null) goto LAB_02825238;
			(*(code *)(pUVar3.klass.vtable)._22_get_color.method) (fVar4,fVar5,fVar6,0x3ed70a3d,pUVar3,(pUVar3.klass.vtable)._23_set_color.methodPtr);
		}
		bVar1 = UnityEngine_Object.op_Inequality(this.badgeBg,null);
		if (bVar1) {
			pUVar3 = this.badgeBg;
			if (pUVar3 == null) goto LAB_02825238;
			(*(code *)(pUVar3.klass.vtable)._22_get_color.method) (fVar4,fVar5,fVar6,0x3e3851ec,pUVar3,(pUVar3.klass.vtable)._23_set_color.methodPtr);
		}
		bVar1 = UnityEngine_Object.op_Inequality(this.badgeText,null);
		if (bVar1) {
			pTVar2 = this.badgeText;
			if (pTVar2 == null) goto LAB_02825238;
			(*(code *)(pTVar2.klass.vtable)._22_get_color.method) (fVar4,fVar5,fVar6,fVar7,pTVar2,(pTVar2.klass.vtable)._23_set_color.methodPtr);
		}
		bVar1 = UnityEngine_Object.op_Inequality(this.durationLine,null);
		if (bVar1) {
			pTVar2 = this.durationLine;
			if (pTVar2 == null) goto LAB_02825238;
			(*(code *)(pTVar2.klass.vtable)._22_get_color.method) (fVar4,fVar5,fVar6,fVar7,pTVar2,(pTVar2.klass.vtable)._23_set_color.methodPtr);
		}
		bVar1 = UnityEngine_Object.op_Inequality(this.progressFill,null);
		if (!bVar1) {
			return;
		}
		pUVar3 = this.progressFill;
		if (pUVar3 != null) {
			(*(code *)(pUVar3.klass.vtable)._22_get_color.method) (fVar4,fVar5,fVar6,fVar7,pUVar3,(pUVar3.klass.vtable)._23_set_color.methodPtr);
			return;
		}
		LAB_02825238:
		ThrowNullReferenceException();
	}

	private void SetProgress(bool active, float fraction)
	{
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_RectTransform_o *__this_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		long lVar2;
		UnityEngine_UI_Image_o *x;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector2_o UVar9;
		UnityEngine_Vector2_o UVar10;
		UnityEngine_Vector2_o UVar11;
		UnityEngine_Vector2_o value;

		x = this.progressTrack;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((this.progressTrack == null) || (__this_00 = UnityEngine_Component.get_gameObject(this.progressTrack), __this_00 == null)) goto LAB_02825450;
			UnityEngine_GameObject.SetActive(__this_00,active);
		}
		if ((!active) || (bVar1 = UnityEngine_Object.op_Inequality(this.progressFill,null), !bVar1)) {
			return;
		}
		if ((this.progressFill != null) && (__this_01 = UnityEngine_UI_Graphic.get_rectTransform(this.progressFill), __this_01 != null)) {
			UnityEngine_RectTransform.set_anchorMin(__this_01,(UnityEngine_Vector2_o)0x0);
			fVar6 = 0.0;
			if ((0.0 <= fraction) && (fVar6 = fraction, 1.0 < fraction)) {
				fVar6 = 1.0;
			}
			UVar9.y = 1.0;
			UVar9.x = fVar6;
			UnityEngine_RectTransform.set_anchorMax(__this_01,UVar9);
			UnityEngine_RectTransform.set_offsetMin(__this_01, (UnityEngine_Vector2_o)UnityEngine_Vector2_TypeInfo.interfaceOffsets.interfaceType);
			fVar3 = *(float *)&UnityEngine_Vector2_TypeInfo.interfaceOffsets.interfaceType;
			fVar5 = *(float *)((long)&UnityEngine_Vector2_TypeInfo.interfaceOffsets.interfaceType + 4);
			UVar9 = UnityEngine_RectTransform.get_anchoredPosition(__this_01);
			UVar10 = UnityEngine_RectTransform.get_sizeDelta(__this_01,method_00);
			fVar7 = (float)UnityEngine_Vector2_TypeInfo.interfaceOffsets.offset;
			fVar8 = *(float *)&UnityEngine_Vector2_TypeInfo.interfaceOffsets.field_0xc;
			fVar6 = UVar10.y;
			fVar4 = (float)FUN_0591f9e8(__this_01);
			UVar11 = UnityEngine_RectTransform.get_sizeDelta(__this_01,method_01);
			value.x = UVar11.x + (fVar3 - (UVar9.x + UVar10.x * (fVar7 - fVar4)));
			value.y = UVar11.y + (fVar5 - (UVar9.y + UVar10.y * (fVar8 - fVar6)));
			UnityEngine_RectTransform.set_sizeDelta(__this_01,value,method_02);
			UnityEngine_RectTransform.get_anchoredPosition(__this_01,method_03);
			FUN_0591f9e8(__this_01);
			if (__this_01 != null) {
				lVar2 = __this_01.m_CachedPtr;
				if (lVar2 == 0) {
					FUN_05931ee8(__this_01,0);
				}
				if (pcRam00000000063ba2b0 == (code *)0x0) {
					pcRam00000000063ba2b0 = (code *)func_0x02614fa0(&UNK_011661d4 /* constant table: int[] {1953066581, 1735279993, 778399337, 1952671058} */);
				}
				(*pcRam00000000063ba2b0)(lVar2,&stack0xffffffffffffffe8);
				return;
			}
			ThrowNullReferenceException();
		}
		LAB_02825450:
		ThrowNullReferenceException();
	}

	private static Camera HeadCamera()
	{
		MethodInfo *pMVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		ulong uVar3;
		long *plVar4;
		UnityEngine_Camera_o *pUVar5;
		Il2CppClass *pIVar6;
		undefined8 uVar7;
		long lVar8;
		float fVar9;

		pIVar6 = SunsetCourt_HeadCam_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Equality(pIVar6,null);
		if ((bVar2) && (fVar9 = UnityEngine_Time.get_unscaledTime(), (float)SunsetCourt_HeadCam_TypeInfo.interfaceOffsets.offset <= fVar9)) {
			fVar9 = UnityEngine_Time.get_unscaledTime();
			pMVar1 = Method_UnityEngine_Object_FindAnyObjectByType<VRPlayerRig>__;
			SunsetCourt_HeadCam_TypeInfo.interfaceOffsets.offset = (int)(fVar9 + 0.5);
			x =  UnityEngine_Object.FindAnyObjectByType<__Canon>(pMVar1);
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				if (x == null) goto LAB_02ac0bd0;
				bVar2 = UnityEngine_Object.op_Inequality(x[10].m_CachedPtr,null);
				if (bVar2) {
					if (x[10].m_CachedPtr == null) goto LAB_02ac0bd0;
					pIVar6 =  UnityEngine_Component.GetComponent<__Canon>(x[10].m_CachedPtr,  Method_UnityEngine_Component_GetComponent<Camera>__);
					SunsetCourt_HeadCam_TypeInfo.interfaceOffsets.interfaceType = pIVar6;
					func_0x02614f88(SunsetCourt_HeadCam_TypeInfo.interfaceOffsets,pIVar6);
				}
			}
		}
		bVar2 = UnityEngine_Object.op_Inequality( SunsetCourt_HeadCam_TypeInfo.interfaceOffsets.interfaceType, 0x0);
		if (bVar2) {
			pIVar6 = SunsetCourt_HeadCam_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar6 == null) {
		LAB_02ac0bd0:
				ThrowNullReferenceException();
			}
			bVar2 = UnityEngine_Behaviour.get_isActiveAndEnabled(pIVar6);
			if (bVar2) {
				return SunsetCourt_HeadCam_TypeInfo.interfaceOffsets.interfaceType;
			}
		}
		if (pcRam00000000063b8550 == (code *)0x0) {
			pcRam00000000063b8550 = (code *)func_0x02614fa0(&UNK_011363e0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */);
		}
		uVar3 = (*pcRam00000000063b8550)();
		pMVar1 = Method_UnityEngine_Object_MarshalledUnityObject_Unmarshal<Camera>__;
		if (*(long *)(Method_UnityEngine_Object_MarshalledUnityObject_Unmarshal<Camera>__ + 0x38) == 0) {
			func_0x02650e78(Method_UnityEngine_Object_MarshalledUnityObject_Unmarshal<Camera>__);
		}
		if (uVar3 != 0) {
			if ((uVar3 & 1) == 0) {
				plVar4 = (long *)FUN_048f03d4();
				lVar8 = *plVar4;
			}
			else {
				lVar8 = FUN_047be584(uVar3,0);
			}
			if (lVar8 != 0) {
				uVar7 = **(undefined8 **)(pMVar1 + 0x38);
				pUVar5 = func_0x0261508c(lVar8,uVar7);
				if (pUVar5 != null) {
					return pUVar5;
				}
				FUN_026156ac(lVar8,uVar7);
			}
		}
		return 0x0;
	}

	private void Build()
	{
		System_RuntimeTypeHandle_o handle;
		bool bVar1;
		int layer;
		System_Type_array *components;
		System_Type_o *pSVar2;
		long lVar3;
		UnityEngine_Object_o *target;
		UnityEngine_RectTransform_o *pUVar4;
		UnityEngine_CanvasGroup_o *pUVar5;
		UnityEngine_UI_Image_o *pUVar6;
		UnityEngine_RectTransform_o *pUVar7;
		TMPro_TextMeshProUGUI_o *pTVar8;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		UnityEngine_Canvas_o *pUVar9;
		UnityEngine_Canvas_o **ppUVar10;
		UnityEngine_CanvasGroup_o **ppUVar11;
		UnityEngine_UI_Image_o **ppUVar12;
		TMPro_TextMeshProUGUI_o **ppTVar13;
		UnityEngine_UI_Image_o **ppUVar14;
		undefined8 uVar15;
		UnityEngine_Vector3_o value;
		UnityEngine_Color_o UVar16;
		UnityEngine_Color_o color;
		TMPro_TextMeshProUGUI_o *pTStack_68;

		pTStack_68 = 0x0;
		ppUVar10 = &this.canvas;
		pUVar9 = *ppUVar10;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar9,null);
		if (bVar1) {
			return;
		}
		components = func_0x02614ff8(System_Type___TypeInfo,1);
		handle.value = _DAT_06026e20;
		if (*(int *)&System_Type_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Type_TypeInfo);
		}
		pSVar2 = System_Type.GetTypeFromHandle(handle);
		if (components != null) {
			components[0] = pSVar2;
			func_0x02614f88(components.m_Items,pSVar2);
			target = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(target,"BanCanvas",components);
			UnityEngine_Object.DontDestroyOnLoad(target);
			if (target != null) {
				pUVar9 =  UnityEngine_GameObject.AddComponent<__Canon>(target, Method_UnityEngine_GameObject_AddComponent<Canvas>__);
				*ppUVar10 = pUVar9;
				func_0x02614f88(ppUVar10,pUVar9);
				if (*ppUVar10 != null) {
					UnityEngine_Canvas.set_renderMode(*ppUVar10,2);
					pUVar4 =  UnityEngine_GameObject.get_transform(target);
					if (pUVar4 != null) {
						if (pUVar4.klass != UnityEngine_RectTransform_TypeInfo) {
							FUN_026156ac(pUVar4);
						}
						UnityEngine_RectTransform.set_sizeDelta(pUVar4,(UnityEngine_Vector2_o)0x4443000044ac8000);
						uVar15 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets.field_0xc;
						value.x = (float)uVar15 * 0.001;
						value.z = *(float *)((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1]. interfaceType + 4) * 0.001;
						value.y = (float)((ulong)uVar15 >> 0x20) * 0.001;
						UnityEngine_Transform.set_localScale(pUVar4,value);
						pUVar5 =  UnityEngine_GameObject.AddComponent<__Canon>(target,  Method_UnityEngine_GameObject_AddComponent<CanvasGroup>__);
						ppUVar11 = &this.group;
						*ppUVar11 = pUVar5;
						func_0x02614f88(ppUVar11,pUVar5);
						if (*ppUVar11 != null) {
							UnityEngine_CanvasGroup.set_alpha(*ppUVar11,0.0);
							if (*ppUVar11 != null) {
								UnityEngine_CanvasGroup.set_interactable(*ppUVar11,false);
								if (*ppUVar11 != null) {
									UnityEngine_CanvasGroup.set_blocksRaycasts(*ppUVar11,false);
									if (*(int *)&SunsetCourt_BanScreen_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									UVar16 = * ((long)&SunsetCourt_BanScreen_TypeInfo.interfaceOffsets[3].interfaceType + 4);
									if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									pUVar6 = SunsetCourt_UIKit.Box("Card",pUVar4,UVar16, 20.0,null);
									ppUVar12 = &this.cardBg;
									*ppUVar12 = pUVar6;
									func_0x02614f88(ppUVar12,pUVar6);
									if (*ppUVar12 != null) {
										pUVar7 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar12);
										SunsetCourt_UIKit.Fill(pUVar7,0.0);
										UVar16.b = 0.28;
										UVar16.a = 0.42;
										UVar16.r = 1.0;
										UVar16.g = 0.25;
										pUVar6 = SunsetCourt_UIKit.Ring("Ring",pUVar4,UVar16,20.0);
										ppUVar12 = &this.cardRing;
										*ppUVar12 = pUVar6;
										func_0x02614f88(ppUVar12,pUVar6);
										if (*ppUVar12 != null) {
											pUVar7 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar12);
											SunsetCourt_UIKit.Fill(pUVar7,0.0);
											pUVar6 = SunsetCourt_UIKit.Box("TopBar",pUVar4, * ((long)&SunsetCourt_BanScreen_TypeInfo.interfaceOffsets[6] .interfaceType + 4),0.0,null);
											ppUVar12 = &this.topBar;
											*ppUVar12 = pUVar6;
											func_0x02614f88(ppUVar12,pUVar6);
											if (*ppUVar12 != null) {
												pUVar7 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar12);
												SunsetCourt_BanScreen.PlaceTop(pUVar7,0.0,10.0,0.0,method_01);
												color.b = 0.28;
												color.a = 0.18;
												color.r = 1.0;
												color.g = 0.23;
												pUVar6 = SunsetCourt_UIKit.Box("BadgeBg",pUVar4, color,10.0,null);
												ppUVar12 = &this.badgeBg;
												*ppUVar12 = pUVar6;
												func_0x02614f88(ppUVar12,pUVar6);
												if ((*ppUVar12 != null) && (pUVar7 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar12), pUVar7 != null)) {
													UnityEngine_RectTransform.set_anchorMax(pUVar7,(UnityEngine_Vector2_o)0x3f8000003f000000);
													UnityEngine_RectTransform.set_anchorMin(pUVar7,(UnityEngine_Vector2_o)0x3f8000003f000000);
													UnityEngine_RectTransform.set_pivot(pUVar7,(UnityEngine_Vector2_o)0x3f8000003f000000);
													UnityEngine_RectTransform.set_anchoredPosition(pUVar7,(UnityEngine_Vector2_o)0xc238000000000000);
													UnityEngine_RectTransform.set_sizeDelta(pUVar7,(UnityEngine_Vector2_o)0x42500000440c0000);
													pTVar8 = SunsetCourt_UIKit.Title("BadgeText",pUVar7, "PERMANENT BAN",28.0, * ((long)&SunsetCourt_BanScreen_TypeInfo. interfaceOffsets[6].interfaceType + 4),0x202, 3.0,false);
													ppTVar13 = &this.badgeText;
													*ppTVar13 = pTVar8;
													func_0x02614f88(ppTVar13,pTVar8);
													if (*ppTVar13 != null) {
														pUVar7 = TMPro_TMP_Text.get_rectTransform(*ppTVar13);
														SunsetCourt_UIKit.Fill(pUVar7,0.0);
														if (*(int *)&SunsetCourt_UITheme_TypeInfo.field_0xdc == 0) {
															func_0x02615088();
														}
														pTVar8 = SunsetCourt_UIKit.Title("Headline", pUVar4, "YOU HAVE BEEN BANNED",86.0, * (SunsetCourt_UITheme_TypeInfo.interfaceOffsets + 9), 0x202,2.0,false);
														ppTVar13 = &this.headline;
														*ppTVar13 = pTVar8;
														func_0x02614f88(ppTVar13,pTVar8);
														if (*ppTVar13 != null) {
															pUVar7 = TMPro_TMP_Text.get_rectTransform(*ppTVar13);
															SunsetCourt_BanScreen.PlaceTop(pUVar7,118.0,112.0,48.0,method_02);
															if (*ppTVar13 != null) {
																TMPro_TMP_Text.set_enableAutoSizing(*ppTVar13,true);
																if (*ppTVar13 != null) {
																	TMPro_TMP_Text.set_fontSizeMin(*ppTVar13,54.0);
																	if (*ppTVar13 != null) {
																		TMPro_TMP_Text.set_fontSizeMax(*ppTVar13,86.0);
																		pTVar8 = SunsetCourt_UIKit.Title("Duration", pUVar4, "BANNED FOR LIFE",44.0, * ((long)&SunsetCourt_BanScreen_TypeInfo. interfaceOffsets[6].interfaceType + 4),0x202,2.2,false);
																		ppTVar13 = &this.durationLine;
																		*ppTVar13 = pTVar8;
																		func_0x02614f88(ppTVar13,pTVar8);
																		if (*ppTVar13 != null) {
																			pUVar7 = TMPro_TMP_Text.get_rectTransform(*ppTVar13);
																			SunsetCourt_BanScreen.PlaceTop(pUVar7,232.0,58.0,48.0,method_03);
																			method_07 = 0x0;
																			pTVar8 = SunsetCourt_UIKit.Label("Countdown", pUVar4, "",26.0, * (SunsetCourt_UITheme_TypeInfo. interfaceOffsets + 10),true,0x202,2.2);
																			ppTVar13 = &this.countdownLine;
																			*ppTVar13 = pTVar8;
																			func_0x02614f88(ppTVar13,pTVar8);
																			if (*ppTVar13 != null) {
																				pUVar7 = TMPro_TMP_Text.get_rectTransform(*ppTVar13);
																				SunsetCourt_BanScreen.PlaceTop(pUVar7,298.0,42.0,64.0,method_04);
																				pUVar6 = SunsetCourt_UIKit.Box("ProgressTrack", pUVar4, * ((long)&SunsetCourt_BanScreen_TypeInfo. interfaceOffsets[5].interfaceType + 4),5.0,null);
																				ppUVar12 = &this.progressTrack;
																				*ppUVar12 = pUVar6;
																				func_0x02614f88(ppUVar12,pUVar6);
																				if ((*ppUVar12 != null) && (pUVar7 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar12), pUVar7 != null)) {
																					UnityEngine_RectTransform.set_anchorMax(pUVar7,(UnityEngine_Vector2_o)0x3f8000003f000000);
																					UnityEngine_RectTransform.set_anchorMin(pUVar7,(UnityEngine_Vector2_o)0x3f8000003f000000);
																					UnityEngine_RectTransform.set_pivot(pUVar7,(UnityEngine_Vector2_o)0x3f8000003f000000);
																					UnityEngine_RectTransform.set_anchoredPosition(pUVar7,(UnityEngine_Vector2_o)0xc3b0000000000000);
																					UnityEngine_RectTransform.set_sizeDelta(pUVar7,(UnityEngine_Vector2_o)0x41200000443e0000);
																					pUVar6 = SunsetCourt_UIKit.Box("ProgressFill", pUVar7, * ((long)&SunsetCourt_BanScreen_TypeInfo .interfaceOffsets[8]. interfaceType + 4),5.0, 0x0);
																					ppUVar14 = &this.progressFill;
																					*ppUVar14 = pUVar6;
																					func_0x02614f88(ppUVar14,pUVar6);
																					if (*ppUVar14 != null) {
																						pUVar7 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar14);
																						SunsetCourt_UIKit.Fill(pUVar7,0.0);
																						if ((*ppUVar12 != null) && (__this_00 = UnityEngine_Component.get_gameObject( *ppUVar12), __this_00 != null)) {
																							UnityEngine_GameObject.SetActive(__this_00,false);
																							pUVar6 = SunsetCourt_BanScreen.BuildInfoCard(pUVar4,"ReasonCard",56.0, 396.0,620.0,236.0, "REASON",&pTStack_68, &this.reasonValue,method_07);
																							this.reasonCard = pUVar6;
																							func_0x02614f88();
																							pUVar6 = SunsetCourt_BanScreen.BuildInfoCard(pUVar4,"DetailCard",704.0, 396.0,620.0,236.0, "ENFORCEMENT LOCKS", &this.detailLabel, &this.detailValue,method_07);
																							this.detailCard = pUVar6;
																							func_0x02614f88();
																							pUVar6 = SunsetCourt_UIKit.Box("FooterDiv", pUVar4, * (SunsetCourt_UITheme_TypeInfo. interfaceOffsets + 8),0.0, 0x0);
																							if (pUVar6 != null) {
																								pUVar7 = UnityEngine_UI_Graphic.get_rectTransform(pUVar6);
																								SunsetCourt_BanScreen.PlaceBottom(pUVar7,92.0,2.0,56.0,method_05);
																								pTVar8 = SunsetCourt_UIKit.Label("Footer", pUVar4, "COURTWORK VR  ·  MODERATION SYSTEM",22.0, * (SunsetCourt_UITheme_TypeInfo. interfaceOffsets + 0xb),true, 0x202,2.4);
																								ppTVar13 = &this.footerText;
																								*ppTVar13 = pTVar8;
																								func_0x02614f88(ppTVar13,pTVar8);
																								if (*ppTVar13 != null) {
																									pUVar4 = TMPro_TMP_Text.get_rectTransform(*ppTVar13);
																									SunsetCourt_BanScreen.PlaceBottom(pUVar4,26.0,46.0,56.0,method_06);
																									layer = SunsetCourt_BanScreen.get_Layer(method_00);
																									SunsetCourt_UIKit.SetLayerRecursive(target,layer);
																									this.nextText = 0.0;
																									return;
																								}
																							}
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static Image BuildInfoCard(RectTransform parent, string name, float x, float top, float w, float h, string title, out TextMeshProUGUI lbl, out TextMeshProUGUI val)
	{
		UnityEngine_Color_o color;
		UnityEngine_UI_Image_o *this;
		UnityEngine_RectTransform_o *pUVar1;
		UnityEngine_UI_Image_o *__this_00;
		UnityEngine_RectTransform_o *pUVar2;
		TMPro_TextMeshProUGUI_o *pTVar3;
		UnityEngine_Vector2_o value;
		UnityEngine_Vector2_o value_00;

		if (*(int *)&SunsetCourt_BanScreen_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		color = * ((long)&SunsetCourt_BanScreen_TypeInfo.interfaceOffsets[4].interfaceType + 4);
		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		this = SunsetCourt_UIKit.Box(name,parent,color,14.0,null);
		if ((this != null) && (pUVar1 = UnityEngine_UI_Graphic.get_rectTransform(this), pUVar1 != null)) {
			UnityEngine_RectTransform.set_anchorMax(pUVar1,(UnityEngine_Vector2_o)0x3f80000000000000);
			UnityEngine_RectTransform.set_anchorMin(pUVar1,(UnityEngine_Vector2_o)0x3f80000000000000);
			UnityEngine_RectTransform.set_pivot(pUVar1,(UnityEngine_Vector2_o)0x3f80000000000000);
			value.y = -top;
			value.x = x;
			UnityEngine_RectTransform.set_anchoredPosition(pUVar1,value);
			value_00.y = h;
			value_00.x = w;
			UnityEngine_RectTransform.set_sizeDelta(pUVar1,value_00);
			if (*(int *)&SunsetCourt_UITheme_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			__this_00 = SunsetCourt_UIKit.Ring("Edge",pUVar1, * (SunsetCourt_UITheme_TypeInfo.interfaceOffsets + 3),14.0);
			if (__this_00 != null) {
				pUVar2 = UnityEngine_UI_Graphic.get_rectTransform(__this_00);
				SunsetCourt_UIKit.Fill(pUVar2,0.0);
				pTVar3 = SunsetCourt_UIKit.Label("Cap",pUVar1,title,20.0, * (SunsetCourt_UITheme_TypeInfo.interfaceOffsets + 0xb),true,0x1001,2.5);
				*lbl = pTVar3;
				func_0x02614f88(lbl,pTVar3);
				if ((*lbl != null) && (pUVar2 = TMPro_TMP_Text.get_rectTransform(*lbl), pUVar2 != null)) {
					UnityEngine_RectTransform.set_anchorMin(pUVar2,(UnityEngine_Vector2_o)0x3f80000000000000);
					UnityEngine_RectTransform.set_anchorMax(pUVar2,(UnityEngine_Vector2_o)0x3f8000003f800000);
					UnityEngine_RectTransform.set_pivot(pUVar2,(UnityEngine_Vector2_o)0x3f8000003f000000);
					UnityEngine_RectTransform.set_anchoredPosition(pUVar2,(UnityEngine_Vector2_o)0xc1c0000000000000);
					UnityEngine_RectTransform.set_sizeDelta(pUVar2,(UnityEngine_Vector2_o)0x42080000c2600000);
					pTVar3 = SunsetCourt_UIKit.Body("Val",pUVar1, "",30.0, * (SunsetCourt_UITheme_TypeInfo.interfaceOffsets + 9),0x101,true);
					*val = pTVar3;
					func_0x02614f88(val,pTVar3);
					if (*val != null) {
						TMPro_TMP_Text.set_enableAutoSizing(*val,true);
						if (*val != null) {
							TMPro_TMP_Text.set_fontSizeMin(*val,20.0);
							if (*val != null) {
								TMPro_TMP_Text.set_fontSizeMax(*val,30.0);
								if ((*val != null) && (pUVar1 = TMPro_TMP_Text.get_rectTransform(*val), pUVar1 != null)) {
									UnityEngine_RectTransform.set_anchorMin(pUVar1,(UnityEngine_Vector2_o)0x0);
									UnityEngine_RectTransform.set_anchorMax(pUVar1,(UnityEngine_Vector2_o)0x3f8000003f800000);
									UnityEngine_RectTransform.set_pivot(pUVar1,(UnityEngine_Vector2_o)0x3f0000003f000000);
									UnityEngine_RectTransform.set_offsetMin(pUVar1,(UnityEngine_Vector2_o)0x41b0000041e00000);
									UnityEngine_RectTransform.set_offsetMax(pUVar1,(UnityEngine_Vector2_o)0xc2880000c1e00000);
									return this;
								}
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static void PlaceTop(RectTransform r, float top, float h, float padX = 0)
	{
		long lVar1;

		UnityEngine_RectTransform.set_anchorMin(r,(UnityEngine_Vector2_o)0x3f80000000000000);
		UnityEngine_RectTransform.set_anchorMax(r,(UnityEngine_Vector2_o)0x3f8000003f800000);
		UnityEngine_RectTransform.set_pivot(r,(UnityEngine_Vector2_o)0x3f8000003f000000);
		UnityEngine_RectTransform.set_anchoredPosition(r,(UnityEngine_Vector2_o)((ulong)(uint)-top << 0x20));
		if (r != null) {
			lVar1 = r.m_CachedPtr;
			if (lVar1 == 0) {
				FUN_05931ee8(r,0);
			}
			if (pcRam00000000063ba2c0 == (code *)0x0) {
				pcRam00000000063ba2c0 = (code *)func_0x02614fa0(&UNK_0117ef01 /* constant table: int[] {1953066581, 1735279993, 778399337, 1952671058} */);
			}
			(*pcRam00000000063ba2c0)(lVar1,&stack0xffffffffffffffe8);
			return;
		}
		ThrowNullReferenceException(0,0);
	}

	private static void PlaceBottom(RectTransform r, float bottom, float h, float padX = 0)
	{
		long lVar1;

		UnityEngine_RectTransform.set_anchorMin(r,(UnityEngine_Vector2_o)0x0);
		UnityEngine_RectTransform.set_anchorMax(r,(UnityEngine_Vector2_o)0x3f800000);
		UnityEngine_RectTransform.set_pivot(r,(UnityEngine_Vector2_o)0x3f000000);
		UnityEngine_RectTransform.set_anchoredPosition(r,(UnityEngine_Vector2_o)((ulong)(uint)bottom << 0x20));
		if (r != null) {
			lVar1 = r.m_CachedPtr;
			if (lVar1 == 0) {
				FUN_05931ee8(r,0);
			}
			if (pcRam00000000063ba2c0 == (code *)0x0) {
				pcRam00000000063ba2c0 = (code *)func_0x02614fa0(&UNK_0117ef01 /* constant table: int[] {1953066581, 1735279993, 778399337, 1952671058} */);
			}
			(*pcRam00000000063ba2c0)(lVar1,&stack0xffffffffffffffe8);
			return;
		}
		ThrowNullReferenceException(0,0);
	}

	private void Hide()
	{
		UnityEngine_Object_c *pUVar1;
		bool bVar2;
		UnityEngine_GameObject_o *pUVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Camera_o **ppUVar4;
		long lVar5;
		UnityEngine_Camera_o *x;

		if (this.shown != false) {
			ppUVar4 = &this.cam;
			x = *ppUVar4;
			this.shown = false;
			pUVar1 = UnityEngine_Object_TypeInfo;
			this.fade = 0.0;
			if (*(int *)&pUVar1.field_0xdc == 0) {
				func_0x02615088(pUVar1,method);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				if (*ppUVar4 == null) goto LAB_02822748;
				UnityEngine_Camera.set_cullingMask(*ppUVar4,this.savedMask);
				if (this.cam == null) goto LAB_02822748;
				UnityEngine_Camera.set_clearFlags(this.cam,this.savedFlags);
				if (this.cam == null) goto LAB_02822748;
				UnityEngine_Camera.set_backgroundColor(this.cam,this.savedBg);
			}
			this.cam = 0x0;
			func_0x02614f88(ppUVar4,0);
			UnityEngine_AudioListener.set_volume(this.savedVolume);
			bVar2 = UnityEngine_Object.op_Inequality(this.canvas,null);
			if (bVar2) {
				if ((this.canvas != null) && (pUVar3 = UnityEngine_Component.get_gameObject(this.canvas), pUVar3 != null)) {
					if (pUVar3 == null) {
						ThrowNullReferenceException(0,0,0);
					}
					lVar5 = pUVar3.m_CachedPtr;
					if (lVar5 == 0) {
						FUN_05931ee8(pUVar3,0);
					}
					if (pcRam00000000063b9c08 == (code *)0x0) {
						pcRam00000000063b9c08 = (code *)func_0x02614fa0(&UNK_0119c57f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
					}
					(*pcRam00000000063b9c08)(lVar5,0);
					return;
				}
		LAB_02822748:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void .ctor()
	{
		this.savedVolume = 1.0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		SunsetCourt_BanScreen_c *pSVar1;
		System_String_o *pSVar2;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;

		pSVar2 = "Auto-Green / Shot Manipulation";
		pSVar1 = SunsetCourt_BanScreen_TypeInfo;
		*(undefined4 *)&SunsetCourt_BanScreen_TypeInfo.interfaceOffsets.field_0xc = 0x5a0;
		*(undefined4 *)&pSVar1.interfaceOffsets[1].interfaceType = 0;
		*(System_String_o **)&pSVar1.interfaceOffsets[1].offset = pSVar2;
		func_0x02614f88(&pSVar1.interfaceOffsets[1].offset);
		pSVar1 = SunsetCourt_BanScreen_TypeInfo;
		*(undefined1 *)&SunsetCourt_BanScreen_TypeInfo.interfaceOffsets[2].interfaceType = 1;
		pIVar3 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar3[2].field_0xc = 0x3f8000003d909091;
		*(undefined8 *)((long)&pIVar3[2].interfaceType + 4) = 0x3d0080813ca0a0a1;
		pIVar3 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar3[3].field_0xc = 0x3f8000003e088889;
		*(undefined8 *)((long)&pIVar3[3].interfaceType + 4) = 0x3d8080813d20a0a1;
		pIVar3 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar3[4].field_0xc = 0x3f8000003e50d0d1;
		*(undefined8 *)((long)&pIVar3[4].interfaceType + 4) = 0x3dc0c0c13d70f0f1;
		pIVar3 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar3[5].field_0xc = 0x3f8000003e888889;
		*(undefined8 *)((long)&pIVar3[5].interfaceType + 4) = 0x3e0888893db0b0b1;
		pIVar3 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar3[6].field_0xc = 0x3f8000003e8e8e8f;
		*(undefined8 *)((long)&pIVar3[6].interfaceType + 4) = 0x3e6ceced3f800000;
		pIVar3 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar3[7].field_0xc = 0x3f8000003ea8a8a9;
		*(undefined8 *)((long)&pIVar3[7].interfaceType + 4) = 0x3ec0c0c13f800000;
		pIVar3 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar3[8].field_0xc = 0x3f8000003e8e8e8f;
		*(undefined8 *)((long)&pIVar3[8].interfaceType + 4) = 0x3f35b5b63f800000;
		pIVar3 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar3[9].field_0xc = 0x3f8000003e38b8b9;
		*(undefined8 *)((long)&pIVar3[9].interfaceType + 4) = 0x3e9a9a9b3f800000;
		return;
	}
}

