// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private class ShotTracker.Shot // TypeDefIndex: 2618
{
	// Fields
	public Basketball ball; // 0x10
	public HoopRim rim; // 0x18
	public Vector3 release; // 0x20
	public Vector3 fwd; // 0x2C
	public Vector3 right; // 0x38
	public float time; // 0x44
	public float distance; // 0x48
	public float arc; // 0x4C
	public float minDist; // 0x50
	public float lastRimHit; // 0x54
	public float defender; // 0x58
	public int rimHits; // 0x5C
	public bool board; // 0x60
	public bool boardFirst; // 0x61
	public bool dunk; // 0x62
	public bool crossed; // 0x63
	public Vector2 crossOff; // 0x64

	// Methods

	public void .ctor()
	{
		this.defender = 99.0;
		this.minDist = 99.0;
		this.lastRimHit = -1.0;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class ShotTracker.<>c__DisplayClass50_0 // TypeDefIndex: 2619
{
	// Fields
	public Basketball ball; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Cancel>b__0(ShotTracker.Shot x)
	{
		bool bVar1;
		long lVar2;
		SunsetCourt_Basketball_o *pSVar3;
		SunsetCourt_Basketball_o *pSVar4;

		pSVar3 = x.ball;
		pSVar4 = this.ball;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (pSVar3 == 0x0 && pSVar4 == null) {
			bVar1 = true;
		}
		else {
			if (pSVar4 == null) {
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				lVar2 = pSVar3.m_CachedPtr;
			}
			else {
				if (pSVar3 != null) {
					return pSVar3 == pSVar4;
				}
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				lVar2 = pSVar4.m_CachedPtr;
			}
			bVar1 = lVar2 == 0;
		}
		return bVar1;
	}
}

// Namespace: SunsetCourt
public class ShotTracker : MonoBehaviour // TypeDefIndex: 2620
{
	// Fields
	public VRPlayerRig rig; // 0x20
	public ShotFeedbackHUD hud; // 0x28
	[Tooltip("Shots further than this from the rim (m) count as threes (FIBA/NBA line ≈ 6.75 m).")]
	public float threePointDistance; // 0x30
	public const float ThreeDistance = 6.6;
	public static readonly Color Green; // 0x0
	public static readonly Color White; // 0x10
	public static readonly Color Blue; // 0x20
	public static readonly Color Orange; // 0x30
	public static readonly Color Yellow; // 0x40
	public static readonly Color Red; // 0x50
	public static readonly Color Magenta; // 0x60
	[CompilerGenerated]
	private string <LastResult>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <LastDetail>k__BackingField; // 0x40
	[CompilerGenerated]
	private int <Streak>k__BackingField; // 0x48
	[Tooltip("Makes in a row that start a heat check.")]
	public int heatCheckStreak; // 0x4C
	private bool heatShown; // 0x50
	public const float LayupRange = 1.9;
	public const bool ShowFeedback = False;
	[CompilerGenerated]
	private static Action<bool, int, int> ShotResolved; // 0x70
	[CompilerGenerated]
	private static Action<float, float, bool, bool> ShotGraded; // 0x78
	[CompilerGenerated]
	private Action<bool> HeatChanged; // 0x58
	private readonly List<ShotTracker.Shot> shots; // 0x60

	// Properties
	public string LastResult { get; set; }
	public string LastDetail { get; set; }
	public int Streak { get; set; }
	public bool HeatCheck { get; }
	private static bool InGame { get; }

	// Methods

	public static bool IsThree(Vector3 release, Vector3 rim)
	{
		bool bVar1;
		Il2CppClass *pIVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;

		fVar7 = rim.z;
		fVar5 = release.z;
		fVar3 = release.x;
		pIVar2 = SunsetCourt_MiniCourt_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pIVar2,null);
		if (bVar1) {
			pIVar2 = SunsetCourt_MiniCourt_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar2 != null) {
				fVar6 = *(float *)&(pIVar2.byval_arg).field_0xc;
				fVar4 = *(float *)&(pIVar2.this_arg).data;
				fVar8 = -fVar5;
				if (0.0 <= fVar7) {
					fVar8 = fVar5;
				}
				if (fVar8 <= ABS(fVar7) - SQRT(fVar6 * fVar6 - fVar4 * fVar4)) {
					fVar8 = fVar8 - ABS(fVar7);
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					fVar4 = *(float *)&(pIVar2.byval_arg).field_0xc;
					fVar3 = SQRT(fVar3 * fVar3 + fVar8 * fVar8);
				}
				else {
					fVar3 = ABS(fVar3);
				}
				return fVar4 + (float)(pIVar2.byval_arg).bits < fVar3;
			}
			ThrowNullReferenceException();
		}
		fVar3 = rim.x - fVar3;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return 6.6 <= SQRT(fVar3 * fVar3 + (fVar7 - fVar5) * (fVar7 - fVar5));
	}

	[CompilerGenerated]
	public string get_LastResult()
	{
		return this._LastResult_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastResult(string value)
	{
		System_String_o **ppSVar1;

		ppSVar1 = &this._LastResult_k__BackingField;
		*ppSVar1 = value;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)ppSVar1 >> 0xc & 0x3f), ((ulong)ppSVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	[CompilerGenerated]
	public string get_LastDetail()
	{
		return this._LastDetail_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastDetail(string value)
	{
		System_String_o **ppSVar1;

		ppSVar1 = &this._LastDetail_k__BackingField;
		*ppSVar1 = value;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)ppSVar1 >> 0xc & 0x3f), ((ulong)ppSVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	[CompilerGenerated]
	public int get_Streak()
	{
		return this._Streak_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Streak(int value)
	{
		this._Streak_k__BackingField = value;
		return;
	}

	public bool get_HeatCheck()
	{
		bool bVar1;
		int iVar2;
		SunsetCourt_ShotTracker_c *method_00;
		MethodInfo *extraout_x1;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;

		method_00 = SunsetCourt_ShotTracker_TypeInfo;
		if (*(int *)&SunsetCourt_ShotTracker_TypeInfo.field_0xdc == 0) {
			method_00 =  func_0x02615088(SunsetCourt_ShotTracker_TypeInfo,method);
		}
		bVar1 = SunsetCourt_ShotTracker.get_InGame(method_00);
		if ((bVar1) && (this.heatCheckStreak <= this._Streak_k__BackingField)) {
			return true;
		}
		if (*(int *)&SunsetCourt_OwnerPowers_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_OwnerPowers_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(char *)((long)&SunsetCourt_OwnerPowers_TypeInfo.interfaceOffsets.offset + 1) != '\0') {
			iVar2 = UnityEngine_Time.get_frameCount();
			if (*(int *)&SunsetCourt_OwnerPowers_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_OwnerPowers_TypeInfo);
			}
			pIVar3 = SunsetCourt_OwnerPowers_TypeInfo.interfaceOffsets;
			if (iVar2 != *(int *)&pIVar3.interfaceType) {
				*(int *)&pIVar3.interfaceType = iVar2;
				bVar1 = SunsetCourt_Staff.get_CanDashboard();
				*(bool *)((long)&SunsetCourt_OwnerPowers_TypeInfo.interfaceOffsets.interfaceType + 4) = bVar1;
				pIVar3 = SunsetCourt_OwnerPowers_TypeInfo.interfaceOffsets;
			}
			return (bool)*(undefined1 *)((long)&pIVar3.interfaceType + 4);
		}
		return false;
	}

	private static bool get_InGame()
	{
		bool bVar1;
		SunsetCourt_OneOnOne_Court_o *pSVar2;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_OneOnOne_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_OneOnOne_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_OneOnOne_TypeInfo.interfaceOffsets[2].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pIVar3,null);
		if (!bVar1) {
			return false;
		}
		if (*(int *)&SunsetCourt_OneOnOne_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_OneOnOne_TypeInfo.interfaceOffsets[2].interfaceType;
		if (pIVar3 != null) {
			if (pIVar3.field_0x58 != '\0') {
				pSVar2 = SunsetCourt_OneOnOne.MyCourt(pIVar3);
				return pSVar2 != 0x0;
			}
			return false;
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		bool bVar1;
		SunsetCourt_ShotTracker_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		System_Action_bool__o *pSVar2;

		if (this._Streak_k__BackingField != 0) {
			method_00 = SunsetCourt_ShotTracker_TypeInfo;
			if (*(int *)&SunsetCourt_ShotTracker_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			bVar1 = SunsetCourt_ShotTracker.get_InGame(method_00);
			method = extraout_x1_00;
			if (!bVar1) {
				this._Streak_k__BackingField = 0;
			}
		}
		bVar1 = SunsetCourt_ShotTracker.get_HeatCheck(this,method);
		if (this.heatShown != bVar1) {
			pSVar2 = this.HeatChanged;
			this.heatShown = bVar1;
			if (pSVar2 != null) {
				(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,bVar1,pSVar2.method);
				return;
			}
		}
		return;
	}

	[CompilerGenerated]
	public static void add_ShotResolved(Action<bool, int, int> value)
	{
		Il2CppClass *pIVar1;
		System_Action_bool__int__int__c *pSVar2;
		bool bVar3;
		System_Delegate_o *pSVar4;
		long lVar5;
		Il2CppClass *pIVar6;
		MethodInfo *extraout_x1;
		Il2CppClass *a;
		Il2CppRuntimeInterfaceOffsetPair *pIVar7;

		if (*(int *)&SunsetCourt_ShotTracker_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_ShotTracker_TypeInfo,method);
		}
		a = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets[7].interfaceType;
		do {
			pSVar4 = System_Delegate.Combine(a,value);
			pSVar2 = System_Action<bool,_int,_int>_TypeInfo;
			if (pSVar4 == null) {
				lVar5 = 0;
			}
			else {
				lVar5 = func_0x0261508c(pSVar4,System_Action<bool,_int,_int>_TypeInfo);
				if (lVar5 == 0) {
					FUN_026156ac(pSVar4,pSVar2);
				}
			}
			pIVar7 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
			pIVar6 = func_0x02708750(a,lVar5,pIVar7 + 7);
			DataMemoryBarrier(2,3);
			pIVar1 = a;
			if (pIVar6 != a) {
				pIVar1 = pIVar6;
			}
			func_0x026166d0(pIVar7 + 7);
			bVar3 = pIVar1 != a;
			a = pIVar1;
		} while (bVar3);
		return;
	}

	[CompilerGenerated]
	public static void remove_ShotResolved(Action<bool, int, int> value)
	{
		Il2CppClass *pIVar1;
		System_Action_bool__int__int__c *pSVar2;
		bool bVar3;
		System_Delegate_o *pSVar4;
		long lVar5;
		Il2CppClass *pIVar6;
		MethodInfo *extraout_x1;
		Il2CppClass *source;
		Il2CppRuntimeInterfaceOffsetPair *pIVar7;

		if (*(int *)&SunsetCourt_ShotTracker_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_ShotTracker_TypeInfo,method);
		}
		source = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets[7].interfaceType;
		do {
			pSVar4 = System_Delegate.Remove(source,value);
			pSVar2 = System_Action<bool,_int,_int>_TypeInfo;
			if (pSVar4 == null) {
				lVar5 = 0;
			}
			else {
				lVar5 = func_0x0261508c(pSVar4,System_Action<bool,_int,_int>_TypeInfo);
				if (lVar5 == 0) {
					FUN_026156ac(pSVar4,pSVar2);
				}
			}
			pIVar7 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
			pIVar6 = func_0x02708750(source,lVar5,pIVar7 + 7);
			DataMemoryBarrier(2,3);
			pIVar1 = source;
			if (pIVar6 != source) {
				pIVar1 = pIVar6;
			}
			func_0x026166d0(pIVar7 + 7);
			bVar3 = pIVar1 != source;
			source = pIVar1;
		} while (bVar3);
		return;
	}

	[CompilerGenerated]
	public static void add_ShotGraded(Action<float, float, bool, bool> value)
	{
		System_Action_float__float__bool__bool__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Delegate_o *pSVar5;
		MethodInfo *extraout_x1;
		System_Delegate_o *a;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;

		if (*(int *)&SunsetCourt_ShotTracker_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_ShotTracker_TypeInfo,method);
		}
		a = *(System_Delegate_o **)&SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets[7].offset;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<float,_float,_bool,_bool>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x0261508c(pSVar3,System_Action<float,_float,_bool,_bool>_TypeInfo);
				if (lVar4 == 0) {
					FUN_026156ac(pSVar3,pSVar1);
				}
			}
			pIVar6 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
			pSVar5 = func_0x02708750(a,lVar4,&pIVar6[7].offset);
			DataMemoryBarrier(2,3);
			pSVar3 = a;
			if (pSVar5 != a) {
				pSVar3 = pSVar5;
			}
			func_0x026166d0(&pIVar6[7].offset);
			bVar2 = pSVar3 != a;
			a = pSVar3;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_ShotGraded(Action<float, float, bool, bool> value)
	{
		System_Action_float__float__bool__bool__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Delegate_o *pSVar5;
		MethodInfo *extraout_x1;
		System_Delegate_o *source;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;

		if (*(int *)&SunsetCourt_ShotTracker_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_ShotTracker_TypeInfo,method);
		}
		source = *(System_Delegate_o **)&SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets[7].offset;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<float,_float,_bool,_bool>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x0261508c(pSVar3,System_Action<float,_float,_bool,_bool>_TypeInfo);
				if (lVar4 == 0) {
					FUN_026156ac(pSVar3,pSVar1);
				}
			}
			pIVar6 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
			pSVar5 = func_0x02708750(source,lVar4,&pIVar6[7].offset);
			DataMemoryBarrier(2,3);
			pSVar3 = source;
			if (pSVar5 != source) {
				pSVar3 = pSVar5;
			}
			func_0x026166d0(&pIVar6[7].offset);
			bVar2 = pSVar3 != source;
			source = pSVar3;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_HeatChanged(Action<bool> value)
	{
		System_Action_bool__o *pSVar1;
		System_Action_bool__c *pSVar2;
		bool bVar3;
		System_Delegate_o *pSVar4;
		long lVar5;
		System_Action_bool__o *pSVar6;
		System_Action_bool__o **ppSVar7;
		System_Action_bool__o *a;

		ppSVar7 = &this.HeatChanged;
		a = *ppSVar7;
		do {
			pSVar4 = System_Delegate.Combine(a,value);
			pSVar2 = System_Action<bool>_TypeInfo;
			if (pSVar4 == null) {
				lVar5 = 0;
			}
			else {
				lVar5 = func_0x0261508c(pSVar4,System_Action<bool>_TypeInfo);
				if (lVar5 == 0) {
					FUN_026156ac(pSVar4,pSVar2);
				}
			}
			pSVar6 = func_0x02708750(a,lVar5,ppSVar7);
			DataMemoryBarrier(2,3);
			pSVar1 = a;
			if (pSVar6 != a) {
				pSVar1 = pSVar6;
			}
			func_0x026166d0(ppSVar7);
			bVar3 = pSVar1 != a;
			a = pSVar1;
		} while (bVar3);
		return;
	}

	[CompilerGenerated]
	public void remove_HeatChanged(Action<bool> value)
	{
		System_Action_bool__o *pSVar1;
		System_Action_bool__c *pSVar2;
		bool bVar3;
		System_Delegate_o *pSVar4;
		long lVar5;
		System_Action_bool__o *pSVar6;
		System_Action_bool__o **ppSVar7;
		System_Action_bool__o *source;

		ppSVar7 = &this.HeatChanged;
		source = *ppSVar7;
		do {
			pSVar4 = System_Delegate.Remove(source,value);
			pSVar2 = System_Action<bool>_TypeInfo;
			if (pSVar4 == null) {
				lVar5 = 0;
			}
			else {
				lVar5 = func_0x0261508c(pSVar4,System_Action<bool>_TypeInfo);
				if (lVar5 == 0) {
					FUN_026156ac(pSVar4,pSVar2);
				}
			}
			pSVar6 = func_0x02708750(source,lVar5,ppSVar7);
			DataMemoryBarrier(2,3);
			pSVar1 = source;
			if (pSVar6 != source) {
				pSVar1 = pSVar6;
			}
			func_0x026166d0(ppSVar7);
			bVar3 = pSVar1 != source;
			source = pSVar1;
		} while (bVar3);
		return;
	}

	private void Awake()
	{
		bool bVar1;
		SunsetCourt_VRPlayerRig_o **ppSVar2;
		SunsetCourt_ShotFeedbackHUD_o *pSVar3;
		MethodInfo *extraout_x1;
		SunsetCourt_VRPlayerRig_o *pSVar4;
		undefined8 unaff_x30;

		ppSVar2 = &this.rig;
		pSVar4 = *ppSVar2;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pSVar4,null);
		if (bVar1) {
			pSVar4 =  UnityEngine_Component.GetComponent<__Canon>(this,  Method_UnityEngine_Component_GetComponent<VRPlayerRig>__);
			this.rig = pSVar4;
			unaff_x30 = 0x2947670;
			register0x00000008 = (BADSPACEBASE *)&stack0xffffffffffffffe0;
		}
		else {
			ppSVar2 = (SunsetCourt_VRPlayerRig_o **)&this.hud;
			bVar1 = UnityEngine_Object.op_Equality(*ppSVar2,null);
			if (!bVar1) {
				return;
			}
			pSVar3 =  UnityEngine_Component.GetComponent<__Canon>(this,  Method_UnityEngine_Component_GetComponent<ShotFeedbackHUD>__);
			this.hud = pSVar3;
		}
		if (iRam00000000065d2fc8 != 0) {
			*(undefined8 *)((long)register0x00000008 + -0x10) = unaff_x30;
			func_0x027089a0(1L << ((ulong)ppSVar2 >> 0xc & 0x3f), ((ulong)ppSVar2 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	private void OnEnable()
	{
		System_Action_HoopRim__Basketball__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Delegate_o *pSVar5;
		System_Action_Basketball__SurfaceKind__Vector3__float__o *value;
		System_Delegate_o *b;
		MethodInfo *extraout_x1;
		System_Delegate_o *a;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;

		value =  func_0x02615454(System_Action<Basketball,_SurfaceKind,_Vector3,_float>_TypeInfo,method);
		System_Action<__Canon,___Il2CppInt32Enum,_Vector3,_float>.ctor(value,this, (longlong)Method_SunsetCourt_ShotTracker_OnImpact__,null);
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		SunsetCourt_Basketball.add_Impact(value);
		b = func_0x02615454(System_Action<HoopRim,_Basketball>_TypeInfo);
		System_Action<__Canon,___Canon>.ctor(b,this, (longlong)Method_SunsetCourt_ShotTracker_OnScored__,null);
		if (*(int *)&JapanCourt_HoopRim_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&JapanCourt_HoopRim_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		a = *(System_Delegate_o **)&JapanCourt_HoopRim_TypeInfo.interfaceOffsets.offset;
		do {
			pSVar3 = System_Delegate.Combine(a,b);
			pSVar1 = System_Action<HoopRim,_Basketball>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x0261508c(pSVar3,System_Action<HoopRim,_Basketball>_TypeInfo);
				if (lVar4 == 0) {
					FUN_026156ac(pSVar3,pSVar1);
				}
			}
			pIVar6 = JapanCourt_HoopRim_TypeInfo.interfaceOffsets;
			pSVar5 = func_0x02708750(a,lVar4,&pIVar6.offset);
			DataMemoryBarrier(2,3);
			pSVar3 = a;
			if (pSVar5 != a) {
				pSVar3 = pSVar5;
			}
			func_0x026166d0(&pIVar6.offset);
			bVar2 = pSVar3 != a;
			a = pSVar3;
		} while (bVar2);
		return;
	}

	private void OnDisable()
	{
		System_Action_HoopRim__Basketball__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Delegate_o *pSVar5;
		System_Action_Basketball__SurfaceKind__Vector3__float__o *value;
		System_Delegate_o *value_00;
		MethodInfo *extraout_x1;
		System_Delegate_o *source;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;

		value =  func_0x02615454(System_Action<Basketball,_SurfaceKind,_Vector3,_float>_TypeInfo,method);
		System_Action<__Canon,___Il2CppInt32Enum,_Vector3,_float>.ctor(value,this, (longlong)Method_SunsetCourt_ShotTracker_OnImpact__,null);
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		SunsetCourt_Basketball.remove_Impact(value);
		value_00 = func_0x02615454(System_Action<HoopRim,_Basketball>_TypeInfo);
		System_Action<__Canon,___Canon>.ctor(value_00,this, (longlong)Method_SunsetCourt_ShotTracker_OnScored__,null);
		if (*(int *)&JapanCourt_HoopRim_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&JapanCourt_HoopRim_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		source = *(System_Delegate_o **)&JapanCourt_HoopRim_TypeInfo.interfaceOffsets.offset;
		do {
			pSVar3 = System_Delegate.Remove(source,value_00);
			pSVar1 = System_Action<HoopRim,_Basketball>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x0261508c(pSVar3,System_Action<HoopRim,_Basketball>_TypeInfo);
				if (lVar4 == 0) {
					FUN_026156ac(pSVar3,pSVar1);
				}
			}
			pIVar6 = JapanCourt_HoopRim_TypeInfo.interfaceOffsets;
			pSVar5 = func_0x02708750(source,lVar4,&pIVar6.offset);
			DataMemoryBarrier(2,3);
			pSVar3 = source;
			if (pSVar5 != source) {
				pSVar3 = pSVar5;
			}
			func_0x026166d0(&pIVar6.offset);
			bVar2 = pSVar3 != source;
			source = pSVar3;
		} while (bVar2);
		return;
	}

	public void BeginShot(Basketball ball, Vector3 from, Vector3 velocity)
	{
		System_Object_array *pSVar1;
		bool bVar2;
		Il2CppClass *__this_00;
		UnityEngine_Transform_o *__this_01;
		MethodInfo *in_x4;
		System_Object_array *rim;
		float fVar3;
		float fVar4;
		float fVar5;
		double dVar6;
		undefined4 uVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;
		undefined1 auStack_c8 [8];
		undefined8 uStack_c0;
		char cStack_b8;
		undefined7 uStack_b7;
		undefined1 auStack_b0 [8];
		void *pvStack_a8;
		System_Object_array *pSStack_a0;

		fVar9 = velocity.z;
		fVar8 = velocity.x;
		auStack_b0 = (undefined1  [8])0x0;
		pvStack_a8 = (void *)0x0;
		pSStack_a0 = 0x0;
		SunsetCourt_ShotTracker.Cancel(this,ball,method);
		if (-0.5 <= velocity.y) {
			if (*(int *)&JapanCourt_HoopRim_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			__this_00 = JapanCourt_HoopRim_TypeInfo.interfaceOffsets.interfaceType;
			System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_c8, __this_00,null);
			pvStack_a8 = uStack_c0;
			pSStack_a0 = CONCAT71(uStack_b7,cStack_b8);
			cStack_b8 = '\0';
			uStack_c0._0_4_ = 0;
			uStack_c0._4_4_ = 0;
			auStack_b0 = auStack_c8;
			fVar11 = fVar8 * fVar8 + fVar9 * fVar9;
			auStack_c8 = (undefined1  [8])auStack_b0;
			fVar3 = 28.0;
			rim = 0x0;
			while( true ) {
				uVar7 = 0;
				bVar2 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_b0, 0x0);
				pSVar1 = pSStack_a0;
				if (!bVar2) break;
				__this_01 = UnityEngine_Component.get_transform(pSStack_a0);
				UVar14 = UnityEngine_Transform.get_position(__this_01);
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar10 = UVar14.x - from.x;
				fVar12 = UVar14.z - from.z;
				fVar13 = fVar10 * fVar10 + fVar12 * fVar12;
				fVar4 = SQRT(fVar13);
				if (fVar4 <= 16.0) {
					fVar5 = 0.0;
					if ((0.9 <= fVar4) && (fVar5 = 90.0, 0.04 <= fVar11)) {
						if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						fVar4 = SQRT(fVar11 * fVar13);
						fVar5 = 0.0;
						if (1e-15 <= fVar4) {
							fVar4 = (fVar9 * fVar12 + fVar8 * fVar10 + 0.0) / fVar4;
							fVar10 = -1.0;
							if ((-1.0 <= fVar4) && (fVar10 = fVar4, 1.0 < fVar4)) {
								fVar10 = 1.0;
							}
							dVar6 = (double)FUN_05c33ae0((double)fVar10);
							fVar5 = (float)dVar6 * 57.29578;
						}
					}
					if (fVar5 < fVar3) {
						fVar3 = fVar5;
						rim = pSVar1;
					}
				}
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_c8, 0x0);
			if (cStack_b8 != '\0') {
				FUN_0264fc44();
			}
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar2 = UnityEngine_Object.op_Equality(rim,null);
			if (!bVar2) {
				SunsetCourt_ShotTracker.Track(this,ball,rim,from,velocity,false,in_x4);
			}
		}
		return;
	}

	public void BeginDunk(Basketball ball, HoopRim rim) { /* the decompiler could not read this method */ }

	private void Track(Basketball ball, HoopRim rim, Vector3 from, Vector3 v, bool dunk) { /* the decompiler could not read this method */ }

	private void Cancel(Basketball ball)
	{
		uint uVar1;
		Il2CppObject *__this_00;
		System_Predicate_T__o *__this_01;
		ulong uVar2;
		ulong uVar3;
		int iVar4;
		SunsetCourt_ShotTracker_Shot_array *pSVar5;
		System_Collections_Generic_List_ShotTracker_Shot__o *pSVar6;
		uint index;
		uint uVar7;
		ulong uVar8;

		__this_00 =  func_0x02615454(SunsetCourt_ShotTracker_<>c__DisplayClass50_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].klass = ball;
			func_0x02614f88(__this_00 + 1,ball);
			pSVar6 = this.shots;
			__this_01 =  func_0x02615454(System_Predicate<ShotTracker_Shot>_TypeInfo);
			System_Predicate<__Canon>.ctor(__this_01,__this_00, (longlong)Method_SunsetCourt_ShotTracker_<>c__DisplayClass50_0_<Cancel>b__0__, 0x0);
			if (pSVar6 != null) {
				if (__this_01 == null) {
					FUN_048b80b4(8,0,0);
				}
				iVar4 = pSVar6._size;
				if (iVar4 < 1) {
					uVar8 = 0;
				}
				else {
					uVar8 = 0;
					do {
						pSVar5 = pSVar6._items;
						if (pSVar5 == null) goto LAB_036d55ec;
						if ((uint)pSVar5.Length <= uVar8) goto LAB_036d55f0;
						if (__this_01 == null) goto LAB_036d55ec;
						uVar2 = (**(code **)(__this_01 + 0x18)) (*(undefined8 *)(__this_01 + 0x40),pSVar5[uVar8], *(undefined8 *)(__this_01 + 0x28));
						iVar4 = pSVar6._size;
					} while (((uVar2 & 1) == 0) && (uVar8 = uVar8 + 1, (long)uVar8 < (long)iVar4));
				}
				if (iVar4 <= (int)uVar8) {
					return;
				}
				uVar2 = uVar8 & 0xffffffff;
				while( true ) {
					uVar8 = (ulong)((int)uVar8 + 1);
					do {
						index = (uint)uVar2;
						if (iVar4 <= (int)uVar8) {
							System_Array.Clear(pSVar6._items,index,iVar4 - index);
							pSVar6._size = index;
							pSVar6._version = pSVar6._version + 1;
							return;
						}
						uVar8 = (ulong)(int)uVar8;
						do {
							pSVar5 = pSVar6._items;
							if (pSVar5 == null) goto LAB_036d55ec;
							if ((uint)pSVar5.Length <= (uint)uVar8) goto LAB_036d55f0;
							if (__this_01 == null) goto LAB_036d55ec;
							uVar3 = (**(code **)(__this_01 + 0x18)) (*(undefined8 *)(__this_01 + 0x40),pSVar5[uVar8], *(undefined8 *)(__this_01 + 0x28));
							iVar4 = pSVar6._size;
						} while (((uVar3 & 1) != 0) && (uVar8 = uVar8 + 1, (long)uVar8 < (long)iVar4));
						uVar7 = (uint)uVar8;
					} while (iVar4 <= (int)uVar7);
					pSVar5 = pSVar6._items;
					if (pSVar5 == null) break;
					uVar1 = (uint)pSVar5.Length;
					if ((uVar1 <= uVar7) || (uVar1 <= index)) {
		LAB_036d55f0:
						ThrowIndexOutOfRangeException();
					}
					uVar2 = (ulong)(index + 1);
					pSVar5[(int)index] = pSVar5[(int)uVar7];
					func_0x02614f88();
					iVar4 = pSVar6._size;
				}
		LAB_036d55ec:
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	private static float NearestDefender(Vector3 from)
	{
		SunsetCourt_NetPlayer_o *this;
		bool bVar1;
		bool bVar2;
		Il2CppClass *pIVar3;
		System_Collections_Generic_IEnumerable_Transform__o *pSVar4;
		MethodInfo **ppMVar5;
		System_Collections_Generic_List_T__c *pSVar6;
		UnityEngine_Transform_o *__this_00;
		byte *pbVar7;
		undefined8 uVar8;
		System_Collections_Generic_IEnumerable_Transform__c *pSVar9;
		Il2CppImage *pIVar10;
		System_Collections_Generic_List_T__c *pSVar11;
		ulong uVar12;
		int *piVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector3_o UVar18;
		undefined1 auStack_b0 [8];
		System_Object_array *pSStack_a8;
		char cStack_a0;
		undefined7 uStack_9f;
		undefined1 auStack_98 [16];
		System_Object_array *pSStack_88;
		SunsetCourt_NetPlayer_o *pSStack_80;

		fVar14 = from.x;
		auStack_98._8_8_ = 0x0;
		pSStack_88 = 0x0;
		pSStack_80 = 0x0;
		auStack_98._0_8_ = 0x0;
		if (*(int *)&SunsetCourt_NetPlayer_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_NetPlayer_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar3 != null) {
			System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_b0, pIVar3,null);
			pSStack_88 = pSStack_a8;
			pSStack_80 = CONCAT71(uStack_9f,cStack_a0);
			pSStack_a8 = 0x0;
			auStack_98._8_8_ = auStack_b0;
			bVar2 = false;
			cStack_a0 = '\0';
			fVar17 = 99.0;
			auStack_b0 = (undefined1  [8])(auStack_98 + 8);
			while (bVar1 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext((auStack_98 + 8), 0x0), this = pSStack_80, bVar1) {
				if (!bVar2) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar2 = true;
				}
				bVar1 = UnityEngine_Object.op_Equality(this,null);
				if (!bVar1) {
					if ((*(undefined1 *)((long)&(this._NPic)._data._data508 + 2) == '\0') && (bVar1 = SunsetCourt_NetPlayer.get_HiddenFromMe(this), !bVar1)) {
						UVar18 = SunsetCourt_NetPlayer.get_HeadPosition(this);
						if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						fVar15 = UVar18.x - fVar14;
						fVar16 = UVar18.z - from.z;
						fVar15 = SQRT(fVar15 * fVar15 + fVar16 * fVar16);
						if (fVar15 <= fVar17) {
							fVar17 = fVar15;
						}
					}
				}
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_b0, 0x0);
			if (cStack_a0 != '\0') goto LAB_0294873c;
			if (*(int *)&SunsetCourt_OneOnOne_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (*(int *)&SunsetCourt_OneOnOne_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar3 = SunsetCourt_OneOnOne_TypeInfo.interfaceOffsets[2].interfaceType;
			if ((!bVar2) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
				func_0x02615088();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
			if (!bVar2) {
				return fVar17;
			}
			if (*(int *)&SunsetCourt_OneOnOne_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar3 = SunsetCourt_OneOnOne_TypeInfo.interfaceOffsets[2].interfaceType;
			if ((pIVar3 != null) && (pSVar4 = SunsetCourt_OneOnOne.get_PracticeBots(pIVar3), pSVar4 != null)) {
				pSVar9 = pSVar4.klass;
				uVar12 = (ulong)*(ushort *)&pSVar9.field_0x126;
				if (uVar12 != 0) {
					piVar13 = (int *)(*(long *)&pSVar9.field_0x90 + 8);
					do {
						if (*(System_Collections_Generic_IEnumerable_Transform__c **)(piVar13 + -2) == System_Collections_Generic_IEnumerable<Transform>_TypeInfo) {
							ppMVar5 = &pSVar9.vtable[(long)*piVar13 + -1].method;
							goto LAB_029484b8;
						}
						uVar12 = uVar12 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar12 != 0);
				}
				ppMVar5 = (MethodInfo **) func_0x0265150c(pSVar4,System_Collections_Generic_IEnumerable<Transform>_TypeInfo,0);
		LAB_029484b8:
				pSVar6 = (*(code *)*ppMVar5)(pSVar4,ppMVar5[1]);
				auStack_b0 = (undefined1  [8])auStack_98;
				pSStack_a8 = 0x0;
				cStack_a0 = '\0';
				do {
					auStack_98._0_8_ = pSVar6;
					pIVar10 = pSVar6.image;
					uVar12 = (ulong)*(ushort *)(pIVar10 + 0x126);
					if (uVar12 != 0) {
						piVar13 = (int *)(*(long *)(pIVar10 + 0x90) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar13 + -2) == System_Collections_IEnumerator_TypeInfo) {
								pIVar10 = pIVar10 + (long)*piVar13 * 0x10 + 0x130;
								goto LAB_0294853c;
							}
							uVar12 = uVar12 - 1;
							piVar13 = piVar13 + 4;
						} while (uVar12 != 0);
					}
					pIVar10 = (Il2CppImage *)func_0x0265150c(pSVar6,System_Collections_IEnumerator_TypeInfo,0);
		LAB_0294853c:
					uVar12 = (**(code **)pIVar10)(pSVar6,*(undefined8 *)(pIVar10 + 8));
					uVar8 = auStack_98._0_8_;
					if ((uVar12 & 1) == 0) {
						pSVar6 = *(System_Collections_Generic_List_T__c **)auStack_b0;
						if (pSVar6 == null) goto LAB_02948700;
						pSVar11 = pSVar6.image;
						uVar12 = (ulong)*(ushort *)&pSVar11.field_0x126;
						if (uVar12 == 0) goto LAB_029486d8;
						piVar13 = (int *)(*(long *)&pSVar11.field_0x90 + 8);
						goto LAB_029486c0;
					}
					pIVar10 = *(Il2CppImage **)auStack_98._0_8_;
					uVar12 = (ulong)*(ushort *)(pIVar10 + 0x126);
					if (uVar12 != 0) {
						piVar13 = (int *)(*(long *)(pIVar10 + 0x90) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_Transform__c **)(piVar13 + -2) == System_Collections_Generic_IEnumerator<Transform>_TypeInfo) {
								pIVar10 = pIVar10 + (long)*piVar13 * 0x10 + 0x130;
								goto LAB_029485a0;
							}
							uVar12 = uVar12 - 1;
							piVar13 = piVar13 + 4;
						} while (uVar12 != 0);
					}
					pIVar10 = (Il2CppImage *) func_0x0265150c(auStack_98._0_8_, System_Collections_Generic_IEnumerator<Transform>_TypeInfo,0);
		LAB_029485a0:
					__this_00 =  (**(code **)pIVar10)(uVar8,*(undefined8 *)(pIVar10 + 8));
					UVar18 = UnityEngine_Transform.get_position(__this_00);
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					fVar15 = UVar18.x - fVar14;
					fVar16 = UVar18.z - from.z;
					fVar15 = SQRT(fVar15 * fVar15 + fVar16 * fVar16);
					pSVar6 = auStack_98._0_8_;
					if (fVar15 <= fVar17) {
						fVar17 = fVar15;
					}
				} while( true );
			}
		}
		ThrowNullReferenceException();
		while( true ) {
			uVar12 = uVar12 - 1;
			piVar13 = piVar13 + 4;
			if (uVar12 == 0) break;
		LAB_029486c0:
			if (*(System_IDisposable_c **)(piVar13 + -2) == System_IDisposable_TypeInfo) {
				pbVar7 = &pSVar11.typeHierarchyDepth + (long)*piVar13 * 0x10;
				goto LAB_029486f4;
			}
		}
		LAB_029486d8:
		pbVar7 = (byte *)func_0x0265150c(pSVar6,System_IDisposable_TypeInfo,0);
		LAB_029486f4:
		(**(code **)pbVar7)(pSVar6,(((System_Collections_Generic_List_T__VTable *)(pbVar7 + 8))._0_Equals).methodPtr);
		LAB_02948700:
		if (pSStack_a8 != null) {
			uVar8 = func_0x0261545c();
			func_0x022edda4(auStack_b0);
			FUN_02708c2c(uVar8);
		}
		if (cStack_a0 == '\0') {
			return fVar17;
		}
		LAB_0294873c:
		FUN_0264fc44();
	}

	private static string Release(float arc, out Color col, out float meter)
	{
		System_String_o **ppSVar1;
		System_String_o **ppSVar2;
		Il2CppClass *pIVar3;
		undefined8 uVar4;
		float fVar5;
		float fVar6;

		fVar5 = (arc + -20.0) / 60.0;
		fVar6 = 0.0;
		if ((0.0 <= fVar5) && (fVar6 = fVar5, 1.0 < fVar5)) {
			fVar6 = 1.0;
		}
		*meter = fVar6;
		fVar6 = ABS(arc + -50.0);
		if (fVar6 <= 3.5) {
			if (*(int *)&SunsetCourt_ShotTracker_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			uVar4 = *(undefined8 *)&SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets.offset;
			pIVar3 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets.interfaceType;
			ppSVar1 = &"EXCELLENT RELEASE";
		}
		else {
			if (fVar6 <= 8.0) {
				uVar4 = 0x3f8000003eb4b4b5;
				pIVar3 = 0x3f70f0f13f20a0a1;
				ppSVar2 = &"SLIGHTLY LATE";
				ppSVar1 = &"SLIGHTLY EARLY";
			}
			else if (fVar6 <= 15.0) {
				if (*(int *)&SunsetCourt_ShotTracker_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				ppSVar2 = &"LATE";
				uVar4 = *(undefined8 *)&SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets[4].offset;
				pIVar3 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets[4].interfaceType;
				ppSVar1 = &"EARLY";
			}
			else {
				if (*(int *)&SunsetCourt_ShotTracker_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				ppSVar2 = &"VERY LATE";
				uVar4 = *(undefined8 *)&SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets[5].offset;
				pIVar3 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets[5].interfaceType;
				ppSVar1 = &"VERY EARLY";
			}
			if (0.0 <= arc + -50.0) {
				ppSVar1 = ppSVar2;
			}
		}
		col.b = (float)(int)uVar4;
		col.a = (float)(int)((ulong)uVar4 >> 0x20);
		*(Il2CppClass **)col = pIVar3;
		return *ppSVar1;
	}

	private static string Coverage(float d)
	{
		System_String_o **ppSVar1;

		if (d <= 3.0) {
			if (d <= 1.8) {
				if (d <= 1.1) {
					if (d <= 0.6) {
						ppSVar1 = &"SMOTHERED";
					}
					else {
						ppSVar1 = &"HEAVILY CONTESTED";
					}
				}
				else {
					ppSVar1 = &"LIGHTLY CONTESTED";
				}
			}
			else {
				ppSVar1 = &"OPEN";
			}
		}
		else {
			ppSVar1 = &"WIDE OPEN";
		}
		return *ppSVar1;
	}

	private void FixedUpdate()
	{
		bool bVar1;
		bool bVar2;
		SunsetCourt_ShotTracker_Shot_o *s;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Rigidbody_o *__this_00;
		MethodInfo *in_x3;
		int index;
		SunsetCourt_Basketball_o *x;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;

		if (this.shots != null) {
			index = this.shots._size;
			if (-1 < index + -1) {
				bVar1 = false;
				do {
					if (this.shots == null) goto LAB_02948d4c;
					index = index + -1;
					s =  System_Collections_Generic_List<__Canon>.get_Item(this.shots,index, 0x0);
					if (s == null) goto LAB_02948d4c;
					x = s.ball;
					if (!bVar1) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar1 = true;
					}
					bVar2 = UnityEngine_Object.op_Equality(x,null);
					if (bVar2) {
						if (this.shots == null) goto LAB_02948d4c;
						System_Collections_Generic_List<__Canon>.RemoveAt(this.shots,index, 0x0);
					}
					else {
						if ((s.ball == null) || (pUVar3 = UnityEngine_Component.get_transform(s.ball), pUVar3 == null)) goto LAB_02948d4c;
						UVar13 = UnityEngine_Transform.get_position(pUVar3);
						if ((s.rim == null) || (pUVar3 = UnityEngine_Component.get_transform(s.rim), pUVar3 == null)) goto LAB_02948d4c;
						UVar14 = UnityEngine_Transform.get_position(pUVar3);
						fVar12 = s.minDist;
						if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						fVar11 = UVar13.x - UVar14.x;
						fVar10 = UVar13.y - UVar14.y;
						fVar9 = UVar13.z - UVar14.z;
						fVar4 = SQRT(fVar9 * fVar9 + fVar11 * fVar11 + fVar10 * fVar10);
						if (fVar4 <= fVar12) {
							fVar12 = fVar4;
						}
						s.minDist = fVar12;
						if ((s.crossed == false) && (fVar10 < 0.0)) {
							if ((s.ball == null) || (__this_00 = s.ball.rb, __this_00 == null)) goto LAB_02948d4c;
							UVar13 = UnityEngine_Rigidbody.get_linearVelocity(__this_00);
							if ((UVar13.y < 0.0) && (fVar12 = UnityEngine_Time.get_time(), 0.15 < fVar12 - s.time)) {
								fVar12 = (s.right).x;
								fVar4 = (s.right).y;
								fVar5 = (s.right).z;
								fVar6 = (s.fwd).x;
								fVar7 = (s.fwd).y;
								fVar8 = (s.fwd).z;
								s.crossed = true;
								(s.crossOff).x = fVar9 * fVar5 + fVar11 * fVar12 + fVar10 * fVar4;
								(s.crossOff).y = fVar9 * fVar8 + fVar11 * fVar6 + fVar10 * fVar7;
							}
						}
						if (s.ball == null) goto LAB_02948d4c;
						if ((((s.ball._State_k__BackingField == 2) && (fVar12 = UnityEngine_Time.get_time(), 0.3 < fVar12 - s.time)) || (fVar12 = UnityEngine_Time.get_time(), 5.0 < fVar12 - s.time)) || (fVar10 < -2.2)) {
							SunsetCourt_ShotTracker.Resolve(this,s,false,in_x3);
						}
					}
				} while (0 < index);
			}
			return;
		}
		LAB_02948d4c:
		ThrowNullReferenceException();
	}

	private void OnImpact(Basketball b, SurfaceKind kind, Vector3 point, float speed)
	{
		int iVar1;
		uint uVar2;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		MethodInfo *pMVar6;
		System_Collections_Generic_List_T__o *__this_00;
		System_String_o *pSVar7;
		System_String_o *pSVar8;
		SunsetCourt_ShotTracker_Shot_o *s;
		UnityEngine_Transform_o *pUVar9;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		System_String_o **ppSVar10;
		System_Object_array *pSVar11;
		Il2CppClass *pIVar12;
		long lVar13;
		System_String_o **ppSVar14;
		Il2CppRuntimeInterfaceOffsetPair *pIVar15;
		System_Action_bool__o *pSVar16;
		System_String_o *pSVar17;
		float fVar18;
		double dVar19;
		undefined4 uVar20;
		double dVar21;
		UnityEngine_Vector3_o rim;
		UnityEngine_Vector3_o UVar22;
		undefined8 uStack_b8;
		Il2CppClass *pIStack_b0;
		undefined8 uStack_a8;
		Il2CppClass *pIStack_a0;
		float fStack_98;
		float fStack_94;
		double dStack_88;

		uVar20 = (undefined4)((ulong)point._4_8_ >> 0x20);
		s = SunsetCourt_ShotTracker.Find(this,b,(ulong)(uint)kind);
		if ((s == null) || (6 < (uint)kind)) {
			return;
		}
		if ((1 << (ulong)(kind & 0x1f) & 99U) == 0) {
			if (kind == 2) {
				fVar18 = UnityEngine_Time.get_time();
				if (0.06 < fVar18 - s.lastRimHit) {
					s.rimHits = s.rimHits + 1;
				}
				fVar18 = UnityEngine_Time.get_time();
				s.lastRimHit = fVar18;
				return;
			}
			if (kind != 3) {
				return;
			}
			if ((s.board == false) && (s.rimHits == 0)) {
				s.boardFirst = true;
			}
			s.board = true;
			return;
		}
		UVar22 = UnityEngine_Transform.get_position(pUVar9);
		fVar18 = UVar22.y + -1.5;
		if (fVar18 <= point.y) {
			return;
		}
		pIStack_b0 = 0x0;
		uStack_a8._0_4_ = 0.0;
		uStack_a8._4_4_ = 0.0;
		uStack_b8 = 0;
		if (this.shots == null) goto LAB_02949844;
		System_Collections_Generic_List<__Canon>.Remove(this.shots,s, Method_System_Collections_Generic_List<ShotTracker_Shot>_Remove__);
		bVar4 = SunsetCourt_ShotTracker.get_HeatCheck(this,method_00);
		pMVar6 = (ulong)bVar4;
		if (*(int *)&SunsetCourt_ShotTracker_TypeInfo.field_0xdc == 0) {
			pMVar6 = func_0x02615088(SunsetCourt_ShotTracker_TypeInfo);
		}
		bVar5 = SunsetCourt_ShotTracker.get_InGame(pMVar6);
		if (bVar5) {
			if (s == null) goto LAB_02949844;
			if (s.dunk != false) goto LAB_02948f80;
			bVar3 = 1.9 <= s.distance;
		}
		else {
		LAB_02948f80:
			bVar3 = false;
		}
		pMVar6 = extraout_x1;
		if ((bVar3) || (bVar5 = SunsetCourt_ShotTracker.get_InGame((ulong)bVar5), pMVar6 = extraout_x1_00, !bVar5)) {
			this._Streak_k__BackingField = 0;
		}
		if (s == null) goto LAB_02949844;
		iVar1 = s.rimHits;
		if (iVar1 == 0) {
			if (s.board != false) {
				if (0.3 <= s.minDist) {
		LAB_029490d0:
					pIVar15 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
					ppSVar10 = &"MISS";
					ppSVar14 = &"OFF THE GLASS";
					goto LAB_029490e8;
				}
		LAB_0294908c:
				pIVar15 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
				ppSVar10 = &"CLOSE";
				ppSVar14 = &"JUST OFF THE RIM";
				goto LAB_029490a4;
			}
			ppSVar10 = &"AIRBALL";
			ppSVar14 = &"MISSED EVERYTHING";
			pIVar15 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets + 6;
		}
		else if ((iVar1 < 2) || (0.2 <= s.minDist)) {
			if (s.minDist < 0.3) goto LAB_0294908c;
			if (iVar1 < 1) goto LAB_029490d0;
			pIVar15 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
			ppSVar10 = &"BRICK";
			ppSVar14 = &"OFF THE RIM";
		LAB_029490e8:
			pIVar15 = pIVar15 + 5;
		}
		else {
			pIVar15 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
			ppSVar10 = &"IN & OUT";
			ppSVar14 = &"ROLLED OUT";
		LAB_029490a4:
			pIVar15 = pIVar15 + 4;
		}
		fStack_98 = (float)pIVar15.offset;
		fStack_94 = *(float *)&pIVar15.field_0xc;
		pIStack_a0 = pIVar15.interfaceType;
		pSVar17 = *ppSVar10;
		pSVar8 = *ppSVar14;
		pSVar7 = SunsetCourt_ShotTracker.Direction(s,pMVar6);
		if (pSVar7 != null) {
			pSVar8 = System_String.Concat(pSVar8,"  ·  ",pSVar7);
		}
		__this_00 =  func_0x02615454(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(__this_00,Method_System_Collections_Generic_List<string>__ctor__);
		pMVar6 = Method_System_Collections_Generic_List<string>_Add__;
		if (s.dunk == false) {
			fVar18 = s.distance;
			pIVar12 = SunsetCourt_MiniCourt_TypeInfo.interfaceOffsets.interfaceType;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pIVar12,null);
			if (bVar5) {
				if (s.rim == null) goto LAB_02949844;
				UVar22 = s.release;
				pIVar12 = SunsetCourt_MiniCourt_TypeInfo.interfaceOffsets.interfaceType;
				pUVar9 = UnityEngine_Component.get_transform(s.rim);
				if ((pUVar9 == null) || (rim = UnityEngine_Transform.get_position(pUVar9), pIVar12 == null)) goto LAB_02949844;
				bVar5 = SunsetCourt_MiniCourt.BeyondArc(pIVar12,UVar22,rim);
			}
			else {
				bVar5 = this.threePointDistance <= s.distance;
			}
			pSVar7 = "3PT";
			pMVar6 = Method_System_Collections_Generic_List<string>_Add__;
			if (s.dunk == false) {
				if (bVar5 != false) {
					if (__this_00 == null) goto LAB_02949844;
					pSVar11 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar11 == null) goto LAB_02949844;
					uVar2 = __this_00._size;
					if (uVar2 < (uint)pSVar11.Length) {
						__this_00._size = uVar2 + 1;
						if ((uint)pSVar11.Length <= uVar2) goto LAB_02949848;
						pSVar11[(int)uVar2] = pSVar7;
						func_0x02614f88();
					}
					else {
						System_Collections_Generic_List<__Canon>.AddWithResize(__this_00,pSVar7, *(MethodInfo_35D41F4 **)(*(long *)(pMVar6 + 0x38) + 0x58));
					}
				}
				fVar18 = fVar18 * 3.281;
				dVar21 = (double)fVar18;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				dVar19 = (double)func_0x05c33aa0(dVar21,&dStack_88);
				if (0.0 <= fVar18) {
					if (dVar19 == 0.5) {
						dVar21 = 1.0;
						goto LAB_02949608;
					}
					dVar19 = (double)(long)(dVar21 + 0.5);
				}
				else if (dVar19 == -0.5) {
					dVar21 = -1.0;
		LAB_02949608:
					dVar19 = dStack_88;
					if (((long)dStack_88 & 1U) != 0) {
						dVar19 = dStack_88 + dVar21;
					}
				}
				else {
					dVar19 = (double)(long)(dVar21 + -0.5);
				}
				uStack_b8 = CONCAT44(uStack_b8._4_4_,(int)dVar19);
				pSVar7 = System_Int32.ToString((int)&uStack_b8);
				pSVar7 = System_String.Concat(pSVar7," FT");
				pMVar6 = Method_System_Collections_Generic_List<string>_Add__;
				if (__this_00 == null) goto LAB_02949844;
				pSVar11 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar11 == null) goto LAB_02949844;
				uVar2 = __this_00._size;
				if (uVar2 < (uint)pSVar11.Length) {
					__this_00._size = uVar2 + 1;
					if ((uint)pSVar11.Length <= uVar2) goto LAB_02949848;
					pSVar11[(int)uVar2] = pSVar7;
					func_0x02614f88();
				}
				else {
					System_Collections_Generic_List<__Canon>.AddWithResize(__this_00,pSVar7, *(MethodInfo_35D41F4 **)(*(long *)(pMVar6 + 0x38) + 0x58));
				}
				fVar18 = s.arc;
				dVar21 = (double)fVar18;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				dVar19 = (double)func_0x05c33aa0(dVar21,&dStack_88);
				if (0.0 <= fVar18) {
					if (dVar19 == 0.5) {
						dVar21 = 1.0;
						goto LAB_02949748;
					}
					dStack_88 = (double)(long)(dVar21 + 0.5);
				}
				else if (dVar19 == -0.5) {
					dVar21 = -1.0;
		LAB_02949748:
					if (((long)dStack_88 & 1U) != 0) {
						dStack_88 = dStack_88 + dVar21;
					}
				}
				else {
					dStack_88 = (double)(long)(dVar21 + -0.5);
				}
				uStack_b8 = CONCAT44(uStack_b8._4_4_,(int)dStack_88);
				pSVar7 = System_Int32.ToString((int)&uStack_b8);
				pSVar7 = System_String.Concat(pSVar7,"°");
				pMVar6 = Method_System_Collections_Generic_List<string>_Add__;
				pSVar11 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar11 == null) goto LAB_02949844;
				uVar2 = __this_00._size;
				if (uVar2 < (uint)pSVar11.Length) {
					__this_00._size = uVar2 + 1;
					if ((uint)pSVar11.Length <= uVar2) goto LAB_02949848;
					pSVar11[(int)uVar2] = pSVar7;
					func_0x02614f88();
					pMVar6 = Method_System_Collections_Generic_List<string>_Add__;
				}
				else {
					System_Collections_Generic_List<__Canon>.AddWithResize(__this_00,pSVar7, *(MethodInfo_35D41F4 **)(*(long *)(pMVar6 + 0x38) + 0x58));
					pMVar6 = Method_System_Collections_Generic_List<string>_Add__;
				}
			}
		}
		Method_System_Collections_Generic_List<string>_Add__ = pMVar6;
		if (pSVar8 != null) {
			if (__this_00 != null) {
				pSVar11 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar11 != null) {
					uVar2 = __this_00._size;
					if (uVar2 < (uint)pSVar11.Length) {
						__this_00._size = uVar2 + 1;
						if ((uint)pSVar11.Length <= uVar2) {
		LAB_02949848:
							ThrowIndexOutOfRangeException();
						}
						pSVar11[(int)uVar2] = pSVar8;
						func_0x02614f88(pSVar11.m_Items + (int)uVar2,pSVar8);
					}
					else {
						System_Collections_Generic_List<__Canon>.AddWithResize(__this_00,pSVar8, *(MethodInfo_35D41F4 **)(*(long *)(pMVar6 + 0x38) + 0x58));
					}
					goto LAB_0294938c;
				}
			}
		LAB_02949844:
			ThrowNullReferenceException();
		}
		LAB_0294938c:
		method_03 = 0x0;
		pSVar7 = System_String.Join("  ·  ", __this_00);
		uStack_a8._0_4_ = fStack_98;
		uStack_a8._4_4_ = fStack_94;
		pIStack_b0 = pIStack_a0;
		uStack_b8._4_4_ = 0xbf800000;
		pMVar6 = extraout_x1_01;
		if (s.dunk == false) {
			SunsetCourt_ShotTracker.Release(s.arc,&pIStack_b0,(float *)((long)&uStack_b8 + 4),method_03);
			pMVar6 = extraout_x1_02;
		}
		bVar5 = SunsetCourt_ShotTracker.get_HeatCheck(this,pMVar6);
		if (bVar5) {
			if (this.heatCheckStreak < this._Streak_k__BackingField) {
				uStack_b8._0_4_ = this._Streak_k__BackingField;
				pSVar8 = System_Int32.ToString((int)&uStack_b8);
				System_String.Concat("HEAT CHECK  ×",pSVar8);
			}
		}
		else {
			SunsetCourt_ShotTracker.get_InGame((ulong)bVar5);
		}
		this._LastResult_k__BackingField = pSVar17;
		func_0x02614f88(&this._LastResult_k__BackingField,pSVar17);
		this._LastDetail_k__BackingField = pSVar7;
		func_0x02614f88(&this._LastDetail_k__BackingField,pSVar7);
		pIVar15 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
		pIVar12 = pIVar15[7].interfaceType;
		pMVar6 = extraout_x1_03;
		if (pIVar12 != null) {
			(*(code *)pIVar12.namespaze) (pIVar12.element_class,0,0,this._Streak_k__BackingField, *(undefined8 *)&(pIVar12.byval_arg).bits);
			pIVar15 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
			pMVar6 = extraout_x1_04;
		}
		lVar13 = *(long *)&pIVar15[7].offset;
		if (lVar13 != 0) {
			(**(code **)(lVar13 + 0x18)) (s.arc,s.distance,*(undefined8 *)(lVar13 + 0x40),0,s.dunk, *(undefined8 *)(lVar13 + 0x28));
			pMVar6 = extraout_x1_05;
		}
		bVar5 = SunsetCourt_ShotTracker.get_HeatCheck(this,pMVar6);
		if (bVar4 != bVar5) {
			bVar4 = SunsetCourt_ShotTracker.get_HeatCheck(this,method_01);
			pSVar16 = this.HeatChanged;
			this.heatShown = bVar4;
			if (pSVar16 != null) {
				bVar4 = SunsetCourt_ShotTracker.get_HeatCheck(this,method_02);
				(*(code *)pSVar16.invoke_impl)(pSVar16.method_code,bVar4,pSVar16.method);
			}
		}
		return;
	}

	private void OnScored(HoopRim rim, Basketball b)
	{
		uint uVar1;
		UnityEngine_Vector3_o p;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		MethodInfo *pMVar5;
		System_Collections_Generic_List_T__o *__this_00;
		UnityEngine_Transform_o *__this_01;
		System_String_o *pSVar6;
		SunsetCourt_ShotTracker_Shot_o *item;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		SunsetCourt_Basketball_o *method_04;
		char cVar7;
		Il2CppRuntimeInterfaceOffsetPair *pIVar8;
		System_Object_array *pSVar9;
		Il2CppClass *pIVar10;
		long lVar11;
		undefined4 uVar12;
		System_String_o **ppSVar13;
		System_String_o **ppSVar14;
		System_Action_bool__o *pSVar15;
		SunsetCourt_VRHand_o *x;
		System_String_o *pSVar16;
		System_String_o *pSVar17;
		double dVar18;
		double dVar19;
		float fVar20;
		UnityEngine_Vector3_o rim_00;
		undefined8 uStack_b8;
		Il2CppClass *pIStack_b0;
		undefined8 uStack_a8;
		Il2CppClass *pIStack_a0;
		float fStack_98;
		float fStack_94;
		double dStack_88;

		method_04 = b;
		item = SunsetCourt_ShotTracker.Find(this,b,method_04);
		if (item == null) {
			x = b._Hand_k__BackingField;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if ((!bVar2) && (((bVar2 = UnityEngine_Object.op_Inequality(b._LastHand_k__BackingField, 0x0), !bVar2 || (b._State_k__BackingField == 2)) || (fVar20 = UnityEngine_Time.get_time(), 0.6 <= fVar20 - b._ReleasedAt_k__BackingField)))) {
				return;
			}
			SunsetCourt_ShotTracker.BeginDunk(this,b,rim,method);
			item = SunsetCourt_ShotTracker.Find(this,b,rim);
			if (item == null) {
				return;
			}
		}
		pIStack_b0 = 0x0;
		uStack_a8._0_4_ = 0.0;
		uStack_a8._4_4_ = 0.0;
		uStack_b8 = 0;
		if (this.shots == null) goto LAB_02949844;
		System_Collections_Generic_List<__Canon>.Remove(this.shots,item, Method_System_Collections_Generic_List<ShotTracker_Shot>_Remove__);
		bVar2 = SunsetCourt_ShotTracker.get_HeatCheck(this,method_00);
		pMVar5 = (ulong)bVar2;
		if (*(int *)&SunsetCourt_ShotTracker_TypeInfo.field_0xdc == 0) {
			pMVar5 = func_0x02615088(SunsetCourt_ShotTracker_TypeInfo);
		}
		bVar3 = SunsetCourt_ShotTracker.get_InGame(pMVar5);
		if (bVar3) {
			if (item == null) goto LAB_02949844;
			if (item.dunk != false) goto LAB_02948f80;
			bVar3 = 1.9 <= item.distance;
		}
		else {
		LAB_02948f80:
			bVar3 = false;
		}
		if (bVar3) {
			uStack_b8 = CONCAT44(uStack_b8._4_4_,this._Streak_k__BackingField);
			this._Streak_k__BackingField = this._Streak_k__BackingField + 1;
		}
		if (item == null) goto LAB_02949844;
		if (item.dunk == false) {
			if (item.rimHits == 0) {
				if (item.board != false) {
					if (item.boardFirst == false) {
						cVar7 = '\x01';
						goto LAB_02949808;
					}
					goto LAB_02949100;
				}
				ppSVar13 = &"SWISH";
				pIVar8 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
				ppSVar14 = &"NOTHING BUT NET";
				fStack_98 = (float)pIVar8.offset;
				fStack_94 = *(float *)&pIVar8.field_0xc;
				pIStack_a0 = pIVar8.interfaceType;
				goto LAB_029491b0;
			}
			if (item.boardFirst != false) {
		LAB_02949100:
				ppSVar13 = &"BANK SHOT";
				pIVar8 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
				ppSVar14 = &"OFF THE GLASS";
				fStack_98 = (float)pIVar8[2].offset;
				fStack_94 = *(float *)&pIVar8[2].field_0xc;
				pIStack_a0 = pIVar8[2].interfaceType;
				goto LAB_029491b0;
			}
			if (1 < item.rimHits) {
				ppSVar13 = &"ROLLED IN";
				pIVar8 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
				ppSVar14 = &"SHOOTER'S ROLL";
				fStack_98 = (float)pIVar8[1].offset;
				fStack_94 = *(float *)&pIVar8[1].field_0xc;
				pIStack_a0 = pIVar8[1].interfaceType;
				goto LAB_029491b0;
			}
			cVar7 = item.board;
		LAB_02949808:
			pIVar8 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
			fStack_98 = (float)pIVar8[1].offset;
			fStack_94 = *(float *)&pIVar8[1].field_0xc;
			pIStack_a0 = pIVar8[1].interfaceType;
			ppSVar13 = &"IN OFF THE RIM";
			if (cVar7 != '\0') {
				ppSVar13 = &"OFF THE GLASS AND IN";
			}
			pSVar17 = *ppSVar13;
			pSVar16 = "MAKE";
		}
		else {
			ppSVar13 = &"DUNK";
			pIVar8 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
			ppSVar14 = &"SLAM";
			fStack_98 = (float)pIVar8[3].offset;
			fStack_94 = *(float *)&pIVar8[3].field_0xc;
			pIStack_a0 = pIVar8[3].interfaceType;
		LAB_029491b0:
			pSVar17 = *ppSVar14;
			pSVar16 = *ppSVar13;
		}
		__this_00 =  func_0x02615454(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(__this_00,Method_System_Collections_Generic_List<string>__ctor__);
		if (item.dunk == false) {
			fVar20 = item.distance;
			pIVar10 = SunsetCourt_MiniCourt_TypeInfo.interfaceOffsets.interfaceType;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pIVar10,null);
			if (bVar3) {
				if (item.rim == null) goto LAB_02949844;
				p = item.release;
				pIVar10 = SunsetCourt_MiniCourt_TypeInfo.interfaceOffsets.interfaceType;
				__this_01 = UnityEngine_Component.get_transform(item.rim);
				if ((__this_01 == null) || (rim_00 = UnityEngine_Transform.get_position(__this_01), pIVar10 == null)) goto LAB_02949844;
				bVar3 = SunsetCourt_MiniCourt.BeyondArc(pIVar10,p,rim_00);
			}
			else {
				bVar3 = this.threePointDistance <= item.distance;
			}
			pSVar6 = "3PT";
			pMVar5 = Method_System_Collections_Generic_List<string>_Add__;
			if (item.dunk == false) {
				if (bVar3 != false) {
					if (__this_00 == null) goto LAB_02949844;
					pSVar9 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar9 == null) goto LAB_02949844;
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar9.Length) {
						__this_00._size = uVar1 + 1;
						if ((uint)pSVar9.Length <= uVar1) goto LAB_02949848;
						pSVar9[(int)uVar1] = pSVar6;
						func_0x02614f88();
					}
					else {
						System_Collections_Generic_List<__Canon>.AddWithResize(__this_00,pSVar6, *(MethodInfo_35D41F4 **)(*(long *)(pMVar5 + 0x38) + 0x58));
					}
				}
				fVar20 = fVar20 * 3.281;
				dVar19 = (double)fVar20;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				dVar18 = (double)func_0x05c33aa0(dVar19,&dStack_88);
				if (0.0 <= fVar20) {
					if (dVar18 == 0.5) {
						dVar19 = 1.0;
						goto LAB_02949608;
					}
					dVar18 = (double)(long)(dVar19 + 0.5);
				}
				else if (dVar18 == -0.5) {
					dVar19 = -1.0;
		LAB_02949608:
					dVar18 = dStack_88;
					if (((long)dStack_88 & 1U) != 0) {
						dVar18 = dStack_88 + dVar19;
					}
				}
				else {
					dVar18 = (double)(long)(dVar19 + -0.5);
				}
				uStack_b8 = CONCAT44(uStack_b8._4_4_,(int)dVar18);
				pSVar6 = System_Int32.ToString((int)&uStack_b8);
				pSVar6 = System_String.Concat(pSVar6," FT");
				pMVar5 = Method_System_Collections_Generic_List<string>_Add__;
				if (__this_00 == null) goto LAB_02949844;
				pSVar9 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar9 == null) goto LAB_02949844;
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pSVar9.Length) {
					__this_00._size = uVar1 + 1;
					if ((uint)pSVar9.Length <= uVar1) goto LAB_02949848;
					pSVar9[(int)uVar1] = pSVar6;
					func_0x02614f88();
				}
				else {
					System_Collections_Generic_List<__Canon>.AddWithResize(__this_00,pSVar6, *(MethodInfo_35D41F4 **)(*(long *)(pMVar5 + 0x38) + 0x58));
				}
				fVar20 = item.arc;
				dVar19 = (double)fVar20;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				dVar18 = (double)func_0x05c33aa0(dVar19,&dStack_88);
				if (0.0 <= fVar20) {
					if (dVar18 == 0.5) {
						dVar19 = 1.0;
						goto LAB_02949748;
					}
					dStack_88 = (double)(long)(dVar19 + 0.5);
				}
				else if (dVar18 == -0.5) {
					dVar19 = -1.0;
		LAB_02949748:
					if (((long)dStack_88 & 1U) != 0) {
						dStack_88 = dStack_88 + dVar19;
					}
				}
				else {
					dStack_88 = (double)(long)(dVar19 + -0.5);
				}
				uStack_b8 = CONCAT44(uStack_b8._4_4_,(int)dStack_88);
				pSVar6 = System_Int32.ToString((int)&uStack_b8);
				pSVar6 = System_String.Concat(pSVar6,"°");
				pMVar5 = Method_System_Collections_Generic_List<string>_Add__;
				pSVar9 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar9 == null) goto LAB_02949844;
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pSVar9.Length) {
					__this_00._size = uVar1 + 1;
					if ((uint)pSVar9.Length <= uVar1) goto LAB_02949848;
					pSVar9[(int)uVar1] = pSVar6;
					func_0x02614f88();
					pMVar5 = Method_System_Collections_Generic_List<string>_Add__;
				}
				else {
					System_Collections_Generic_List<__Canon>.AddWithResize(__this_00,pSVar6, *(MethodInfo_35D41F4 **)(*(long *)(pMVar5 + 0x38) + 0x58));
					pMVar5 = Method_System_Collections_Generic_List<string>_Add__;
				}
			}
		}
		else {
			bVar3 = false;
			pMVar5 = Method_System_Collections_Generic_List<string>_Add__;
		}
		Method_System_Collections_Generic_List<string>_Add__ = pMVar5;
		if (pSVar17 != null) {
			if (__this_00 != null) {
				pSVar9 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar9 != null) {
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar9.Length) {
						__this_00._size = uVar1 + 1;
						if ((uint)pSVar9.Length <= uVar1) {
		LAB_02949848:
							ThrowIndexOutOfRangeException();
						}
						pSVar9[(int)uVar1] = pSVar17;
						func_0x02614f88(pSVar9.m_Items + (int)uVar1,pSVar17);
					}
					else {
						System_Collections_Generic_List<__Canon>.AddWithResize(__this_00,pSVar17, *(MethodInfo_35D41F4 **)(*(long *)(pMVar5 + 0x38) + 0x58));
					}
					goto LAB_0294938c;
				}
			}
		LAB_02949844:
			ThrowNullReferenceException();
		}
		LAB_0294938c:
		method_03 = 0x0;
		pSVar17 = System_String.Join("  ·  ", __this_00);
		uStack_a8._0_4_ = fStack_98;
		uStack_a8._4_4_ = fStack_94;
		pIStack_b0 = pIStack_a0;
		uStack_b8._4_4_ = 0xbf800000;
		pMVar5 = extraout_x1;
		if (item.dunk == false) {
			SunsetCourt_ShotTracker.Release(item.arc,&pIStack_b0,(float *)((long)&uStack_b8 + 4), method_03);
			pMVar5 = extraout_x1_00;
		}
		bVar4 = SunsetCourt_ShotTracker.get_HeatCheck(this,pMVar5);
		if (bVar4) {
			if (this.heatCheckStreak < this._Streak_k__BackingField) {
				uStack_b8._0_4_ = this._Streak_k__BackingField;
				pSVar6 = System_Int32.ToString((int)&uStack_b8);
				System_String.Concat("HEAT CHECK  ×",pSVar6);
			}
		}
		else {
			SunsetCourt_ShotTracker.get_InGame((ulong)bVar4);
		}
		this._LastResult_k__BackingField = pSVar16;
		func_0x02614f88(&this._LastResult_k__BackingField,pSVar16);
		this._LastDetail_k__BackingField = pSVar17;
		func_0x02614f88(&this._LastDetail_k__BackingField,pSVar17);
		pIVar8 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
		pIVar10 = pIVar8[7].interfaceType;
		pMVar5 = extraout_x1_01;
		if (pIVar10 != null) {
			uVar12 = 2;
			if (bVar3 != false) {
				uVar12 = 3;
			}
			(*(code *)pIVar10.namespaze) (pIVar10.element_class,1,uVar12,this._Streak_k__BackingField, *(undefined8 *)&(pIVar10.byval_arg).bits);
			pIVar8 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
			pMVar5 = extraout_x1_02;
		}
		lVar11 = *(long *)&pIVar8[7].offset;
		if (lVar11 != 0) {
			(**(code **)(lVar11 + 0x18)) (item.arc,item.distance,*(undefined8 *)(lVar11 + 0x40),1,item.dunk, *(undefined8 *)(lVar11 + 0x28));
			pMVar5 = extraout_x1_03;
		}
		bVar3 = SunsetCourt_ShotTracker.get_HeatCheck(this,pMVar5);
		if (bVar2 != bVar3) {
			bVar2 = SunsetCourt_ShotTracker.get_HeatCheck(this,method_01);
			pSVar15 = this.HeatChanged;
			this.heatShown = bVar2;
			if (pSVar15 != null) {
				bVar2 = SunsetCourt_ShotTracker.get_HeatCheck(this,method_02);
				(*(code *)pSVar15.invoke_impl)(pSVar15.method_code,bVar2,pSVar15.method);
			}
		}
		return;
	}

	private ShotTracker.Shot Find(Basketball b)
	{
		bool bVar1;
		bool bVar2;
		System_Collections_Generic_List_ShotTracker_Shot__o *pSVar3;
		System___Canon_o *pSVar4;
		SunsetCourt_ShotTracker_Shot_array *pSVar5;
		uint index;
		UnityEngine_Object_o *x;

		pSVar3 = this.shots;
		if (pSVar3 != null) {
			index = 0;
			bVar1 = false;
			do {
				if (pSVar3._size <= (int)index) {
					return 0x0;
				}
				pSVar4 = System_Collections_Generic_List<__Canon>.get_Item(pSVar3,index, 0x0);
				if (pSVar4 == null) break;
				x = *(UnityEngine_Object_o **)&pSVar4.field_0x10;
				if (!bVar1) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar1 = true;
				}
				bVar2 = UnityEngine_Object.op_Equality(x,b);
				if (bVar2) {
					pSVar3 = this.shots;
					if (pSVar3 != null) {
						if ((uint)pSVar3._size <= index) {
							FUN_048c6b38(0,index,0);
						}
						pSVar5 = pSVar3._items;
						if (pSVar5 != null) {
							if (index < (uint)pSVar5.Length) {
								return pSVar5[(int)index];
							}
							ThrowIndexOutOfRangeException();
						}
						ThrowNullReferenceException();
					}
					break;
				}
				pSVar3 = this.shots;
				index = index + 1;
			} while (pSVar3 != null);
		}
		ThrowNullReferenceException();
	}

	private void Resolve(ShotTracker.Shot s, bool made)
	{
		int iVar1;
		uint uVar2;
		UnityEngine_Vector3_o p;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		MethodInfo *pMVar6;
		System_Collections_Generic_List_T__o *__this_00;
		UnityEngine_Transform_o *__this_01;
		System_String_o *pSVar7;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		char cVar8;
		Il2CppRuntimeInterfaceOffsetPair *pIVar9;
		System_Object_array *pSVar10;
		Il2CppClass *pIVar11;
		long lVar12;
		undefined4 uVar13;
		System_String_o **ppSVar14;
		System_String_o **ppSVar15;
		System_Action_bool__o *pSVar16;
		System_String_o *pSVar17;
		System_String_o *pSVar18;
		double dVar19;
		double dVar20;
		float fVar21;
		UnityEngine_Vector3_o rim;
		undefined8 uStack_b8;
		Il2CppClass *pIStack_b0;
		undefined8 uStack_a8;
		Il2CppClass *pIStack_a0;
		float fStack_98;
		float fStack_94;
		double dStack_88;

		pIStack_b0 = 0x0;
		uStack_a8._0_4_ = 0.0;
		uStack_a8._4_4_ = 0.0;
		uStack_b8 = 0;
		if (this.shots == null) goto LAB_02949844;
		System_Collections_Generic_List<__Canon>.Remove(this.shots,s, Method_System_Collections_Generic_List<ShotTracker_Shot>_Remove__);
		bVar3 = SunsetCourt_ShotTracker.get_HeatCheck(this,method_00);
		pMVar6 = (ulong)bVar3;
		if (*(int *)&SunsetCourt_ShotTracker_TypeInfo.field_0xdc == 0) {
			pMVar6 = func_0x02615088(SunsetCourt_ShotTracker_TypeInfo);
		}
		bVar4 = SunsetCourt_ShotTracker.get_InGame(pMVar6);
		if (bVar4) {
			if (s == null) goto LAB_02949844;
			if (s.dunk != false) goto LAB_02948f80;
			bVar5 = 1.9 <= s.distance;
		}
		else {
		LAB_02948f80:
			bVar5 = false;
		}
		if (made) {
			if (bVar5) {
				uStack_b8 = CONCAT44(uStack_b8._4_4_,this._Streak_k__BackingField);
				this._Streak_k__BackingField = this._Streak_k__BackingField + 1;
			}
			if (s == null) goto LAB_02949844;
			if (s.dunk == false) {
				if (s.rimHits == 0) {
					if (s.board != false) {
						if (s.boardFirst == false) {
							cVar8 = '\x01';
							goto LAB_02949808;
						}
						goto LAB_02949100;
					}
					ppSVar14 = &"SWISH";
					pIVar9 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
					ppSVar15 = &"NOTHING BUT NET";
					fStack_98 = (float)pIVar9.offset;
					fStack_94 = *(float *)&pIVar9.field_0xc;
					pIStack_a0 = pIVar9.interfaceType;
				}
				else {
					if (s.boardFirst == false) {
						if (1 < s.rimHits) {
							ppSVar14 = &"ROLLED IN";
							pIVar9 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
							ppSVar15 = &"SHOOTER'S ROLL";
							fStack_98 = (float)pIVar9[1].offset;
							fStack_94 = *(float *)&pIVar9[1].field_0xc;
							pIStack_a0 = pIVar9[1].interfaceType;
							goto LAB_029491b0;
						}
						cVar8 = s.board;
		LAB_02949808:
						pIVar9 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
						fStack_98 = (float)pIVar9[1].offset;
						fStack_94 = *(float *)&pIVar9[1].field_0xc;
						pIStack_a0 = pIVar9[1].interfaceType;
						ppSVar14 = &"IN OFF THE RIM";
						if (cVar8 != '\0') {
							ppSVar14 = &"OFF THE GLASS AND IN";
						}
						pSVar18 = *ppSVar14;
						pSVar17 = "MAKE";
						goto LAB_029491bc;
					}
		LAB_02949100:
					ppSVar14 = &"BANK SHOT";
					pIVar9 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
					ppSVar15 = &"OFF THE GLASS";
					fStack_98 = (float)pIVar9[2].offset;
					fStack_94 = *(float *)&pIVar9[2].field_0xc;
					pIStack_a0 = pIVar9[2].interfaceType;
				}
			}
			else {
				ppSVar14 = &"DUNK";
				pIVar9 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
				ppSVar15 = &"SLAM";
				fStack_98 = (float)pIVar9[3].offset;
				fStack_94 = *(float *)&pIVar9[3].field_0xc;
				pIStack_a0 = pIVar9[3].interfaceType;
			}
		LAB_029491b0:
			pSVar18 = *ppSVar15;
			pSVar17 = *ppSVar14;
		}
		else {
			pMVar6 = extraout_x1;
			if ((bVar5) || (bVar4 = SunsetCourt_ShotTracker.get_InGame((ulong)bVar4), pMVar6 = extraout_x1_00, !bVar4)) {
				this._Streak_k__BackingField = 0;
			}
			if (s == null) goto LAB_02949844;
			iVar1 = s.rimHits;
			if (iVar1 == 0) {
				if (s.board != false) {
					if (0.3 <= s.minDist) {
		LAB_029490d0:
						pIVar9 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
						ppSVar14 = &"MISS";
						ppSVar15 = &"OFF THE GLASS";
						goto LAB_029490e8;
					}
		LAB_0294908c:
					pIVar9 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
					ppSVar14 = &"CLOSE";
					ppSVar15 = &"JUST OFF THE RIM";
					goto LAB_029490a4;
				}
				ppSVar14 = &"AIRBALL";
				ppSVar15 = &"MISSED EVERYTHING";
				pIVar9 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets + 6;
			}
			else if ((iVar1 < 2) || (0.2 <= s.minDist)) {
				if (s.minDist < 0.3) goto LAB_0294908c;
				if (iVar1 < 1) goto LAB_029490d0;
				pIVar9 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
				ppSVar14 = &"BRICK";
				ppSVar15 = &"OFF THE RIM";
		LAB_029490e8:
				pIVar9 = pIVar9 + 5;
			}
			else {
				pIVar9 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
				ppSVar14 = &"IN & OUT";
				ppSVar15 = &"ROLLED OUT";
		LAB_029490a4:
				pIVar9 = pIVar9 + 4;
			}
			fStack_98 = (float)pIVar9.offset;
			fStack_94 = *(float *)&pIVar9.field_0xc;
			pIStack_a0 = pIVar9.interfaceType;
			pSVar17 = *ppSVar14;
			pSVar18 = *ppSVar15;
			pSVar7 = SunsetCourt_ShotTracker.Direction(s,pMVar6);
			if (pSVar7 != null) {
				pSVar18 = System_String.Concat(pSVar18,"  ·  ",pSVar7);
			}
		}
		LAB_029491bc:
		__this_00 =  func_0x02615454(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(__this_00,Method_System_Collections_Generic_List<string>__ctor__);
		if (s.dunk == false) {
			fVar21 = s.distance;
			pIVar11 = SunsetCourt_MiniCourt_TypeInfo.interfaceOffsets.interfaceType;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pIVar11,null);
			if (bVar4) {
				if (s.rim == null) goto LAB_02949844;
				p = s.release;
				pIVar11 = SunsetCourt_MiniCourt_TypeInfo.interfaceOffsets.interfaceType;
				__this_01 = UnityEngine_Component.get_transform(s.rim);
				if ((__this_01 == null) || (rim = UnityEngine_Transform.get_position(__this_01), pIVar11 == null)) goto LAB_02949844;
				bVar4 = SunsetCourt_MiniCourt.BeyondArc(pIVar11,p,rim);
			}
			else {
				bVar4 = this.threePointDistance <= s.distance;
			}
			pSVar7 = "3PT";
			pMVar6 = Method_System_Collections_Generic_List<string>_Add__;
			if (s.dunk == false) {
				if (bVar4 != false) {
					if (__this_00 == null) goto LAB_02949844;
					pSVar10 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar10 == null) goto LAB_02949844;
					uVar2 = __this_00._size;
					if (uVar2 < (uint)pSVar10.Length) {
						__this_00._size = uVar2 + 1;
						if ((uint)pSVar10.Length <= uVar2) goto LAB_02949848;
						pSVar10[(int)uVar2] = pSVar7;
						func_0x02614f88();
					}
					else {
						System_Collections_Generic_List<__Canon>.AddWithResize(__this_00,pSVar7, *(MethodInfo_35D41F4 **)(*(long *)(pMVar6 + 0x38) + 0x58));
					}
				}
				fVar21 = fVar21 * 3.281;
				dVar20 = (double)fVar21;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				dVar19 = (double)func_0x05c33aa0(dVar20,&dStack_88);
				if (0.0 <= fVar21) {
					if (dVar19 == 0.5) {
						dVar20 = 1.0;
						goto LAB_02949608;
					}
					dVar19 = (double)(long)(dVar20 + 0.5);
				}
				else if (dVar19 == -0.5) {
					dVar20 = -1.0;
		LAB_02949608:
					dVar19 = dStack_88;
					if (((long)dStack_88 & 1U) != 0) {
						dVar19 = dStack_88 + dVar20;
					}
				}
				else {
					dVar19 = (double)(long)(dVar20 + -0.5);
				}
				uStack_b8 = CONCAT44(uStack_b8._4_4_,(int)dVar19);
				pSVar7 = System_Int32.ToString((int)&uStack_b8);
				pSVar7 = System_String.Concat(pSVar7," FT");
				pMVar6 = Method_System_Collections_Generic_List<string>_Add__;
				if (__this_00 == null) goto LAB_02949844;
				pSVar10 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar10 == null) goto LAB_02949844;
				uVar2 = __this_00._size;
				if (uVar2 < (uint)pSVar10.Length) {
					__this_00._size = uVar2 + 1;
					if ((uint)pSVar10.Length <= uVar2) goto LAB_02949848;
					pSVar10[(int)uVar2] = pSVar7;
					func_0x02614f88();
				}
				else {
					System_Collections_Generic_List<__Canon>.AddWithResize(__this_00,pSVar7, *(MethodInfo_35D41F4 **)(*(long *)(pMVar6 + 0x38) + 0x58));
				}
				fVar21 = s.arc;
				dVar20 = (double)fVar21;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				dVar19 = (double)func_0x05c33aa0(dVar20,&dStack_88);
				if (0.0 <= fVar21) {
					if (dVar19 == 0.5) {
						dVar20 = 1.0;
						goto LAB_02949748;
					}
					dStack_88 = (double)(long)(dVar20 + 0.5);
				}
				else if (dVar19 == -0.5) {
					dVar20 = -1.0;
		LAB_02949748:
					if (((long)dStack_88 & 1U) != 0) {
						dStack_88 = dStack_88 + dVar20;
					}
				}
				else {
					dStack_88 = (double)(long)(dVar20 + -0.5);
				}
				uStack_b8 = CONCAT44(uStack_b8._4_4_,(int)dStack_88);
				pSVar7 = System_Int32.ToString((int)&uStack_b8);
				pSVar7 = System_String.Concat(pSVar7,"°");
				pMVar6 = Method_System_Collections_Generic_List<string>_Add__;
				pSVar10 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar10 == null) goto LAB_02949844;
				uVar2 = __this_00._size;
				if (uVar2 < (uint)pSVar10.Length) {
					__this_00._size = uVar2 + 1;
					if ((uint)pSVar10.Length <= uVar2) goto LAB_02949848;
					pSVar10[(int)uVar2] = pSVar7;
					func_0x02614f88();
					pMVar6 = Method_System_Collections_Generic_List<string>_Add__;
				}
				else {
					System_Collections_Generic_List<__Canon>.AddWithResize(__this_00,pSVar7, *(MethodInfo_35D41F4 **)(*(long *)(pMVar6 + 0x38) + 0x58));
					pMVar6 = Method_System_Collections_Generic_List<string>_Add__;
				}
			}
		}
		else {
			bVar4 = false;
			pMVar6 = Method_System_Collections_Generic_List<string>_Add__;
		}
		Method_System_Collections_Generic_List<string>_Add__ = pMVar6;
		if (pSVar18 == null) {
		LAB_0294938c:
			method_03 = 0x0;
			pSVar7 = System_String.Join("  ·  ", __this_00);
			uStack_a8._0_4_ = fStack_98;
			uStack_a8._4_4_ = fStack_94;
			pIStack_b0 = pIStack_a0;
			uStack_b8._4_4_ = 0xbf800000;
			pMVar6 = extraout_x1_01;
			if (s.dunk == false) {
				SunsetCourt_ShotTracker.Release(s.arc,&pIStack_b0,(float *)((long)&uStack_b8 + 4),method_03);
				pMVar6 = extraout_x1_02;
			}
			bVar5 = SunsetCourt_ShotTracker.get_HeatCheck(this,pMVar6);
			if (bVar5) {
				if (this.heatCheckStreak < this._Streak_k__BackingField) {
					uStack_b8._0_4_ = this._Streak_k__BackingField;
					pSVar18 = System_Int32.ToString((int)&uStack_b8);
					System_String.Concat("HEAT CHECK  ×",pSVar18);
				}
			}
			else {
				SunsetCourt_ShotTracker.get_InGame((ulong)bVar5);
			}
			this._LastResult_k__BackingField = pSVar17;
			func_0x02614f88(&this._LastResult_k__BackingField,pSVar17);
			this._LastDetail_k__BackingField = pSVar7;
			func_0x02614f88(&this._LastDetail_k__BackingField,pSVar7);
			pIVar9 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
			pIVar11 = pIVar9[7].interfaceType;
			pMVar6 = extraout_x1_03;
			if (pIVar11 != null) {
				uVar13 = 2;
				if (bVar4 != false) {
					uVar13 = 3;
				}
				if (!made) {
					uVar13 = 0;
				}
				(*(code *)pIVar11.namespaze) (pIVar11.element_class,made,uVar13,this._Streak_k__BackingField, *(undefined8 *)&(pIVar11.byval_arg).bits);
				pIVar9 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
				pMVar6 = extraout_x1_04;
			}
			lVar12 = *(long *)&pIVar9[7].offset;
			if (lVar12 != 0) {
				(**(code **)(lVar12 + 0x18)) (s.arc,s.distance,*(undefined8 *)(lVar12 + 0x40),made,s.dunk, *(undefined8 *)(lVar12 + 0x28));
				pMVar6 = extraout_x1_05;
			}
			bVar4 = SunsetCourt_ShotTracker.get_HeatCheck(this,pMVar6);
			if (bVar3 != bVar4) {
				bVar3 = SunsetCourt_ShotTracker.get_HeatCheck(this,method_01);
				pSVar16 = this.HeatChanged;
				this.heatShown = bVar3;
				if (pSVar16 != null) {
					bVar3 = SunsetCourt_ShotTracker.get_HeatCheck(this,method_02);
					(*(code *)pSVar16.invoke_impl)(pSVar16.method_code,bVar3,pSVar16.method);
				}
			}
			return;
		}
		if (__this_00 != null) {
			pSVar10 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar10 != null) {
				uVar2 = __this_00._size;
				if (uVar2 < (uint)pSVar10.Length) {
					__this_00._size = uVar2 + 1;
					if ((uint)pSVar10.Length <= uVar2) {
		LAB_02949848:
						ThrowIndexOutOfRangeException();
					}
					pSVar10[(int)uVar2] = pSVar18;
					func_0x02614f88(pSVar10.m_Items + (int)uVar2,pSVar18);
				}
				else {
					System_Collections_Generic_List<__Canon>.AddWithResize(__this_00,pSVar18, *(MethodInfo_35D41F4 **)(*(long *)(pMVar6 + 0x38) + 0x58));
				}
				goto LAB_0294938c;
			}
		}
		LAB_02949844:
		ThrowNullReferenceException();
	}

	private static string Aim(ShotTracker.Shot s)
	{
		System_String_o *str0;
		System_String_o **ppSVar1;
		System_String_o *pSVar2;
		double dVar3;
		float fVar4;
		double dVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		undefined1 auVar9 [16];
		int iStack_4c;
		double dStack_48;

		auVar9._8_8_ = method;
		auVar9._0_8_ = s;
		if (s == null) {
			ThrowNullReferenceException(auVar9._0_8_,auVar9._8_8_);
		}
		if (s.dunk != false) {
			ppSVar1 = &"SLAM";
		LAB_02949cf4:
			return *ppSVar1;
		}
		if (s.crossed == false) {
			if ((s.rimHits == 0) && (s.board == false)) {
				ppSVar1 = &"SHORT";
			}
			else {
				ppSVar1 = &"OFF";
			}
			goto LAB_02949cf4;
		}
		fVar4 = (s.crossOff).x;
		fVar6 = (s.crossOff).y;
		fVar7 = fVar6;
		fVar8 = fVar4;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (SQRT(fVar8 * fVar8 + fVar7 * fVar7) < 0.04) {
			ppSVar1 = &"DEAD CENTER";
			goto LAB_02949cf4;
		}
		fVar7 = ABS(fVar4);
		fVar8 = ABS(fVar6);
		if (fVar8 <= fVar7) {
			if (fVar4 <= 0.0) {
				ppSVar1 = &"LEFT";
			}
			else {
				ppSVar1 = &"RIGHT";
			}
		}
		else {
			fVar7 = fVar8;
			if (fVar6 <= 0.0) {
				ppSVar1 = &"SHORT";
			}
			else {
				ppSVar1 = &"LONG";
			}
		}
		pSVar2 = *ppSVar1;
		dVar5 = (double)(fVar7 * 39.37);
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		dVar3 = (double)func_0x05c33aa0(dVar5,&dStack_48);
		if (0.0 <= fVar7 * 39.37) {
			if (dVar3 != 0.5) {
				dStack_48 = (double)(long)(dVar5 + 0.5);
				goto LAB_02949ea4;
			}
			dVar5 = 1.0;
		}
		else {
			if (dVar3 != -0.5) {
				dStack_48 = (double)(long)(dVar5 + -0.5);
				goto LAB_02949ea4;
			}
			dVar5 = -1.0;
		}
		if (((long)dStack_48 & 1U) != 0) {
			dStack_48 = dStack_48 + dVar5;
		}
		LAB_02949ea4:
		iStack_4c = (int)dStack_48;
		if (iStack_4c < 2) {
			iStack_4c = 1;
		}
		str0 = System_Int32.ToString((int)&iStack_4c);
		pSVar2 = System_String.Concat(str0,"\" ",pSVar2);
		return pSVar2;
	}

	private static string Grade(ShotTracker.Shot s, bool made, out Color col)
	{
		bool bVar1;
		bool bVar2;
		System_String_o **ppSVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		Il2CppClass *pIVar7;
		undefined8 uVar8;
		float fVar9;
		UnityEngine_Vector2_o UVar10;

		fVar4 = (s.distance + -1.5) / 6.0;
		fVar9 = 0.0;
		if ((0.0 <= fVar4) && (fVar9 = 7.0, fVar4 <= 1.0)) {
			fVar9 = fVar4 * 7.0;
		}
		fVar4 = s.arc;
		if (s.crossed == false) {
			fVar5 = 72.0;
		}
		else {
			UVar10 = s.crossOff;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar5 = UVar10.x;
			fVar6 = UVar10.y;
			fVar5 = SQRT(fVar5 * fVar5 + fVar6 * fVar6) * 160.0;
		}
		fVar6 = 6.0;
		if (!made) {
			fVar6 = 0.0;
		}
		fVar6 = fVar6 + ((ABS(fVar4 - (54.0 - fVar9)) * -1.5 + 100.0) - fVar5) + (float)s.rimHits * -4.0;
		if (0.0 <= fVar6) {
			bVar1 = false;
			bVar2 = false;
			if (fVar6 <= 100.0) {
				bVar1 = false;
				bVar2 = true;
				if (!NAN(fVar6)) {
					bVar1 = fVar6 < 94.0;
					bVar2 = false;
				}
			}
			if (bVar1 == bVar2) {
				if (*(int *)&SunsetCourt_ShotTracker_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				uVar8 = *(undefined8 *)&SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets.offset;
				pIVar7 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets.interfaceType;
				ppSVar3 = &"A+";
				goto LAB_0294a1d4;
			}
			if (87.0 <= fVar6) {
				if (*(int *)&SunsetCourt_ShotTracker_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				uVar8 = *(undefined8 *)&SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets.offset;
				pIVar7 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets.interfaceType;
				ppSVar3 = &"A";
				goto LAB_0294a1d4;
			}
			if (80.0 <= fVar6) {
				uVar8 = 0x3f8000003eb4b4b5;
				pIVar7 = 0x3f70f0f13f20a0a1;
				ppSVar3 = &"B+";
				goto LAB_0294a1d4;
			}
			if (72.0 <= fVar6) {
				uVar8 = 0x3f8000003eb4b4b5;
				pIVar7 = 0x3f70f0f13f20a0a1;
				ppSVar3 = &"B";
				goto LAB_0294a1d4;
			}
			if (62.0 <= fVar6) {
				if (*(int *)&SunsetCourt_ShotTracker_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				uVar8 = *(undefined8 *)&SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets[4].offset;
				pIVar7 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets[4].interfaceType;
				ppSVar3 = &"C";
				goto LAB_0294a1d4;
			}
			if (50.0 <= fVar6) {
				if (*(int *)&SunsetCourt_ShotTracker_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				uVar8 = *(undefined8 *)&SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets[3].offset;
				pIVar7 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets[3].interfaceType;
				ppSVar3 = &"D";
				goto LAB_0294a1d4;
			}
		}
		if (*(int *)&SunsetCourt_ShotTracker_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		uVar8 = *(undefined8 *)&SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets[5].offset;
		pIVar7 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets[5].interfaceType;
		ppSVar3 = &"F";
		LAB_0294a1d4:
		col.b = (float)(int)uVar8;
		col.a = (float)(int)((ulong)uVar8 >> 0x20);
		*(Il2CppClass **)col = pIVar7;
		return *ppSVar3;
	}

	private static string Direction(ShotTracker.Shot s)
	{
		System_String_o **ppSVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		undefined1 auVar6 [16];

		auVar6._8_8_ = method;
		auVar6._0_8_ = s;
		if (s != null) {
			if (s.crossed == false) {
				if (s.rimHits == 0) {
					if (s.board == false) {
						return "SHORT";
					}
					return 0x0;
				}
			}
			else {
				fVar2 = (s.crossOff).x;
				fVar3 = (s.crossOff).y;
				fVar4 = ABS(fVar2);
				fVar5 = ABS(fVar3);
				if ((0.1 <= fVar4) || (0.1 <= fVar5)) {
					if (fVar4 <= fVar5) {
						if (fVar3 <= 0.0) {
							ppSVar1 = &"SHORT";
						}
						else {
							ppSVar1 = &"LONG";
						}
					}
					else if (fVar2 <= 0.0) {
						ppSVar1 = &"LEFT";
					}
					else {
						ppSVar1 = &"RIGHT";
					}
					return *ppSVar1;
				}
			}
			return 0x0;
		}
		ThrowNullReferenceException(auVar6._0_8_,auVar6._8_8_);
	}

	public void .ctor()
	{
		System_Collections_Generic_List_ShotTracker_Shot__c *pSVar1;
		System_Collections_Generic_List_ShotTracker_Shot__o *__this_00;
		MethodInfo *extraout_x1;

		pSVar1 = System_Collections_Generic_List<ShotTracker_Shot>_TypeInfo;
		this.heatCheckStreak = 3;
		this.threePointDistance = 6.6;
		__this_00 = func_0x02615454(pSVar1,method);
		System_Collections_Generic_List<__Canon>.ctor(__this_00, Method_System_Collections_Generic_List<ShotTracker_Shot>__ctor__);
		this.shots = __this_00;
		func_0x02614f88(&this.shots,__this_00);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		SunsetCourt_ShotTracker_c *pSVar1;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;

		pIVar2 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
		*(undefined8 *)&pIVar2.offset = 0x3f8000003f0a8a8b;
		pIVar2.interfaceType = 0x3f8000003e74f4f5;
		pSVar1 = SunsetCourt_ShotTracker_TypeInfo;
		pIVar2 = SunsetCourt_ShotTracker_TypeInfo.interfaceOffsets;
		*(undefined8 *)&pIVar2[1].offset = 0x3f8000003f7afafb;
		pIVar2[1].interfaceType = 0x3f77f7f83f75f5f6;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[2].offset = 0x3f8000003f800000;
		pIVar2[2].interfaceType = 0x3f48c8c93eb2b2b3;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[3].offset = 0x3f8000003e60e0e1;
		pIVar2[3].interfaceType = 0x3f0c8c8d3f800000;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[4].offset = 0x3f8000003e808081;
		pIVar2[4].interfaceType = 0x3f4dcdce3f800000;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[5].offset = 0x3f8000003e9a9a9b;
		pIVar2[5].interfaceType = 0x3e9a9a9b3f800000;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[6].offset = 0x3f8000003edcdcdd;
		pIVar2[6].interfaceType = 0x3e38b8b93f800000;
		return;
	}
}

