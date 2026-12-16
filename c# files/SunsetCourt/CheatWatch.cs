// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public sealed class CheatWatch : MonoBehaviour // TypeDefIndex: 2292
{
	// Fields
	private static CheatWatch I; // 0x0
	[CompilerGenerated]
	private static float <LastBeat>k__BackingField; // 0x8
	private VRPlayerRig rig; // 0x20
	private float overSpeed; // 0x28
	private float extremeSpeed; // 0x2C
	private float airborne; // 0x30
	private float scaleTime; // 0x34
	private float watchFrom; // 0x38
	private float moveWatchFrom; // 0x3C
	private float nextFind; // 0x40
	private float nextTamper; // 0x44
	private float nextPrivAudit; // 0x48
	private float highAirTime; // 0x4C
	private float hangTime; // 0x50
	private float winStart; // 0x54
	private float winDist; // 0x58
	private int winFastStreak; // 0x5C
	private int tpCallCount; // 0x60
	private float tpCallWinStart; // 0x64
	private bool flaggedSpeed; // 0x68
	private bool flaggedAir; // 0x69
	private bool flaggedScore; // 0x6A
	private bool flaggedTp; // 0x6B
	private bool flaggedTamper; // 0x6C
	private bool flaggedPriv; // 0x6D
	private float allowedTeleportUntil; // 0x70
	private const float MaxGroundSpeed = 6.6;
	private const float ExtremeGroundSpeed = 10;
	private const float HoverTime = 3.2;
	private const float MaxAirTime = 8;
	private const float HoverDrop = 1.8;
	private const float AirDrop = 7.5;
	private const float AirTravel = 4;
	private const float AirStepTime = 0.5;
	private const float AirStepMin = 0.25;
	private const float Grace = 4.5;
	private const float TouchRange = 1.09;
	private const float TouchGrace = 0.5;
	private const float BadTeleportStep = 2.6;
	private bool haveFeelSnap; // 0x74
	private bool haveRigSnap; // 0x75
	private float baseSprint; // 0x78
	private float baseJog; // 0x7C
	private float baseWalk; // 0x80
	private float baseJump; // 0x84
	private float baseGravity; // 0x88
	private float baseThrowBoost; // 0x8C
	private float baseThrowStrength; // 0x90
	private float baseShotTouch; // 0x94
	private float baseRimHelp; // 0x98
	private float baseDunkRadius; // 0x9C
	private float baseDunkSteer; // 0xA0
	private float baseJumpGravScale; // 0xA4
	private float baseArcRise; // 0xA8
	private float baseArcHang; // 0xAC
	private float baseArcFall; // 0xB0
	private float baseBallDrag; // 0xB4
	private float baseBallMass; // 0xB8
	private float baseAccel; // 0xBC
	private float baseAirControl; // 0xC0
	private float baseAirDrift; // 0xC4
	private float baseRigSprint; // 0xC8
	private float baseRigWalk; // 0xCC
	private float baseRigJump; // 0xD0
	private float baseHandShotAssist; // 0xD4
	private float baseHandHeatAssist; // 0xD8
	private float baseHandThrowBoost; // 0xDC
	private const int ShotWindow = 32;
	private readonly float[] arcs; // 0xE0
	private int arcCount; // 0xE8
	private int arcNext; // 0xEC
	private int greenStreak; // 0xF0
	private int madeStreak; // 0xF4
	private int deepMakeStreak; // 0xF8
	private float madeMin; // 0xFC
	private float madeMax; // 0x100
	private const float PerfectArc = 50;
	private const int PinStreak = 14;
	private const float PinArc = 0.85;
	private const int SameStreak = 10;
	private const float SameSpread = 1.1;
	private const float TightArc = 2.5;
	private const float TightShare = 0.92;
	private const float MachineSpread = 0.65;
	private const int DeepMakeLimit = 16;
	private bool wasOnline; // 0x104
	private bool havePos; // 0x105
	private Vector3 lastPos; // 0x108
	private Vector3 airMark; // 0x114
	private float scaleQuiet; // 0x120
	private float touchedAt; // 0x124
	private float freeAir; // 0x128
	private float airPath; // 0x12C
	private float airStartY; // 0x130
	private float airMarkAt; // 0x134
	private int badTpCount; // 0x138
	private float badTpWindowStart; // 0x13C

	// Properties
	public static float LastBeat { get; set; }
	public static bool Alive { get; }
	private static bool MiniHoopRoom { get; }

	// Methods

	[CompilerGenerated]
	public static float get_LastBeat()
	{
		return (float)SunsetCourt_CheatWatch_TypeInfo.interfaceOffsets.offset;
	}

	[CompilerGenerated]
	private static void set_LastBeat(float value)
	{
		SunsetCourt_CheatWatch_TypeInfo.interfaceOffsets.offset = (int)value;
		return;
	}

	public static bool get_Alive()
	{
		bool bVar1;
		Il2CppClass *pIVar2;
		float fVar3;

		pIVar2 = SunsetCourt_CheatWatch_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pIVar2,null);
		if (bVar1) {
			pIVar2 = SunsetCourt_CheatWatch_TypeInfo.interfaceOffsets.interfaceType;
			bVar1 = UnityEngine_Behaviour.get_isActiveAndEnabled(pIVar2);
			if (bVar1) {
				fVar3 = UnityEngine_Time.get_unscaledTime();
				return fVar3 - (float)SunsetCourt_CheatWatch_TypeInfo.interfaceOffsets.offset < 5.0;
			}
		}
		return false;
	}

	public static void AllowTeleport()
	{
		SunsetCourt_CheatWatch_c *pSVar1;
		bool bVar2;
		Il2CppClass *pIVar3;
		float fVar4;
		float fVar5;

		pIVar3 = SunsetCourt_CheatWatch_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Equality(pIVar3,null);
		if (bVar2) {
			return;
		}
		fVar4 = UnityEngine_Time.get_unscaledTime();
		pSVar1 = SunsetCourt_CheatWatch_TypeInfo;
		pIVar3 = SunsetCourt_CheatWatch_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar3 != null) {
			*(float *)&pIVar3.field_0x70 = fVar4 + 0.45;
			pIVar3 = pSVar1.interfaceOffsets.interfaceType;
			if (pIVar3 != null) {
				*(undefined4 *)((long)&pIVar3.castClass + 4) = 0;
				*(undefined4 *)&(pIVar3.this_arg).data = 0;
				*(undefined8 *)&pIVar3.field_0x58 = 0;
				*(undefined8 *)&pIVar3.field_0x128 = 0;
				*(undefined8 *)&(pIVar3.byval_arg).bits = 0;
				fVar5 = UnityEngine_Time.get_unscaledTime();
				fVar4 = *(float *)&(pIVar3.this_arg).field_0xc;
				*(float *)&pIVar3.field_0x54 = fVar5;
				pIVar3.field_0x105 = 0;
				fVar5 = UnityEngine_Time.get_unscaledTime();
				if (fVar4 <= fVar5 + 0.45) {
					fVar4 = fVar5 + 0.45;
				}
				*(float *)&(pIVar3.this_arg).field_0xc = fVar4;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics()
	{
		SunsetCourt_CheatWatch_TypeInfo.interfaceOffsets.interfaceType = 0x0;
		func_0x02614f88(SunsetCourt_CheatWatch_TypeInfo.interfaceOffsets,0);
		SunsetCourt_CheatWatch_TypeInfo.interfaceOffsets.offset = 0;
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Boot()
	{
		bool bVar1;
		UnityEngine_Object_o *target;
		Il2CppClass *pIVar2;

		pIVar2 = SunsetCourt_CheatWatch_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pIVar2,null);
		if (bVar1) {
			return;
		}
		target = func_0x02615454(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"CheatWatch");
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pIVar2 =  UnityEngine_GameObject.AddComponent<__Canon>(target,  Method_UnityEngine_GameObject_AddComponent<CheatWatch>__);
			SunsetCourt_CheatWatch_TypeInfo.interfaceOffsets.interfaceType = pIVar2;
			if (iRam00000000065d2fc8 != 0) {
				func_0x027089a0(1L << ((ulong)SunsetCourt_CheatWatch_TypeInfo.interfaceOffsets >> 0xc & 0x3f),((ulong)SunsetCourt_CheatWatch_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	private void Awake()
	{
		System_Action_float__float__bool__bool__c *pSVar1;
		bool bVar2;
		System_Action_float__float__bool__bool__o *__this_00;
		UnityEngine_Events_UnityAction_Scene__LoadSceneMode__o *value;
		SunsetCourt_GameFeel_o *x;
		float fVar3;

		fVar3 = UnityEngine_Time.get_unscaledTime();
		pSVar1 = System_Action<float,_float,_bool,_bool>_TypeInfo;
		SunsetCourt_CheatWatch_TypeInfo.interfaceOffsets.offset = (int)fVar3;
		__this_00 = func_0x02615454(pSVar1);
		System_Action<float,_float,_bool,_bool>.ctor(__this_00,this,(longlong)Method_SunsetCourt_CheatWatch_OnShot__, 0x0);
		if (*(int *)&SunsetCourt_ShotTracker_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		SunsetCourt_ShotTracker.add_ShotGraded(__this_00);
		value =  func_0x02615454(UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo);
		UnityEngine_Events_UnityAction<Scene,___Il2CppInt32Enum>.ctor(value,this, (longlong)Method_SunsetCourt_CheatWatch_OnSceneLoaded__,null);
		if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UnityEngine_SceneManagement_SceneManager.add_sceneLoaded(value);
		x = SunsetCourt_GameFeel.get_I();
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar2) {
			this.haveFeelSnap = true;
			this.baseSprint = x.sprintSpeed;
			this.baseJog = x.jogSpeed;
			this.baseWalk = x.walkSpeed;
			this.baseJump = x.jumpHeight;
			this.baseGravity = x.gravity;
			this.baseJumpGravScale = x.jumpGravityScale;
			this.baseArcRise = x.arcRiseGravity;
			this.baseArcHang = x.arcHangGravity;
			this.baseArcFall = x.arcFallGravity;
			this.baseBallDrag = x.ballLinearDrag;
			this.baseBallMass = x.ballMass;
			this.baseThrowBoost = x.throwBoost;
			this.baseThrowStrength = x.throwStrength;
			this.baseShotTouch = x.shotTouch;
			this.baseRimHelp = x.rimHelp;
			this.baseDunkRadius = x.dunkRadius;
			this.baseDunkSteer = x.dunkSteer;
			this.baseAccel = x.acceleration;
			this.baseAirControl = x.airControl;
			this.baseAirDrift = x.airDriftSpeed;
		}
		return;
	}

	private void OnDestroy()
	{
		bool bVar1;
		System_Action_float__float__bool__bool__o *__this_00;
		UnityEngine_Events_UnityAction_Scene__LoadSceneMode__o *value;
		MethodInfo *extraout_x1;
		Il2CppClass *x;

		__this_00 =  func_0x02615454(System_Action<float,_float,_bool,_bool>_TypeInfo,method);
		System_Action<float,_float,_bool,_bool>.ctor(__this_00,this,(longlong)Method_SunsetCourt_CheatWatch_OnShot__, 0x0);
		if (*(int *)&SunsetCourt_ShotTracker_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		SunsetCourt_ShotTracker.remove_ShotGraded(__this_00);
		value =  func_0x02615454(UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo);
		UnityEngine_Events_UnityAction<Scene,___Il2CppInt32Enum>.ctor(value,this, (longlong)Method_SunsetCourt_CheatWatch_OnSceneLoaded__,null);
		if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UnityEngine_SceneManagement_SceneManager.remove_sceneLoaded(value);
		x = SunsetCourt_CheatWatch_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,this);
		if (bVar1) {
			SunsetCourt_CheatWatch_TypeInfo.interfaceOffsets.interfaceType = 0x0;
			if (iRam00000000065d2fc8 != 0) {
				func_0x027089a0(1L << ((ulong)SunsetCourt_CheatWatch_TypeInfo.interfaceOffsets >> 0xc & 0x3f),((ulong)SunsetCourt_CheatWatch_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
			}
			return;
		}
		return;
	}

	private void OnSceneLoaded(Scene s, LoadSceneMode mode)
	{
		SunsetCourt_CheatWatch.Quiet(this,4.5,s.m_Handle.m_Value.m_rawData);
		this.arcCount = 0;
		this.arcNext = 0;
		this.greenStreak = 0;
		this.madeStreak = 0;
		this.madeMax = 0.0;
		this.deepMakeStreak = 0;
		this.madeMin = 0.0;
		return;
	}

	private void SnapshotFeel()
	{
		bool bVar1;
		SunsetCourt_GameFeel_o *x;

		x = SunsetCourt_GameFeel.get_I();
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			this.haveFeelSnap = true;
			this.baseSprint = x.sprintSpeed;
			this.baseJog = x.jogSpeed;
			this.baseWalk = x.walkSpeed;
			this.baseJump = x.jumpHeight;
			this.baseGravity = x.gravity;
			this.baseJumpGravScale = x.jumpGravityScale;
			this.baseArcRise = x.arcRiseGravity;
			this.baseArcHang = x.arcHangGravity;
			this.baseArcFall = x.arcFallGravity;
			this.baseBallDrag = x.ballLinearDrag;
			this.baseBallMass = x.ballMass;
			this.baseThrowBoost = x.throwBoost;
			this.baseThrowStrength = x.throwStrength;
			this.baseShotTouch = x.shotTouch;
			this.baseRimHelp = x.rimHelp;
			this.baseDunkRadius = x.dunkRadius;
			this.baseDunkSteer = x.dunkSteer;
			this.baseAccel = x.acceleration;
			this.baseAirControl = x.airControl;
			this.baseAirDrift = x.airDriftSpeed;
		}
		return;
	}

	private void SnapshotRig(VRPlayerRig r)
	{
		long lVar1;
		bool bVar2;
		UnityEngine_Object_o *x;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Equality(r,null);
		if (!bVar2) {
			this.haveRigSnap = true;
			if (r == null) {
		LAB_028265b4:
				ThrowNullReferenceException();
			}
			this.baseRigSprint = r.sprintSpeed;
			this.baseRigWalk = r.walkSpeed;
			this.baseRigJump = r.jumpHeight;
			bVar2 = UnityEngine_Object.op_Inequality(r.rightHand,null);
			lVar1 = 0x110;
			if (!bVar2) {
				lVar1 = 0x108;
			}
			x = *(UnityEngine_Object_o **)((long)&r.klass + lVar1);
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				if (x == null) goto LAB_028265b4;
				this.baseHandShotAssist = *(float *)((long)&x[5].monitor + 4);
				this.baseHandHeatAssist = *(float *)&x[5].m_CachedPtr;
				this.baseHandThrowBoost = *(float *)&x[5].monitor;
			}
		}
		return;
	}

	private void CheckMemoryTamper()
	{
		int *piVar1;
		SunsetCourt_ModGuard_c *pSVar2;
		bool bVar3;
		SunsetCourt_GameFeel_o *pSVar4;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *method_00;
		System_String_o *sign;
		System_String_o *extraout_x1;
		System_String_o *extraout_x1_00;
		System_String_o *extraout_x1_01;
		System_String_o *extraout_x1_02;
		System_String_o *pSVar5;
		MethodInfo *method_01;
		System_String_o **ppSVar6;
		Il2CppRuntimeInterfaceOffsetPair *pIVar7;
		SunsetCourt_VRPlayerRig_o *pSVar8;
		SunsetCourt_VRPlayerRig_o **ppSVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;

		if (this.flaggedTamper != false) {
			return;
		}
		bVar3 = SunsetCourt_Staff.get_TrustedAlias();
		if (bVar3) {
			return;
		}
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = SunsetCourt_StaffMods.get_MovementOn();
		if (bVar3) {
			return;
		}
		if ((this.haveFeelSnap == false) && (SunsetCourt_CheatWatch.SnapshotFeel(this,method_00), this.haveFeelSnap == false)) {
			if (this.haveRigSnap != false) {
				pSVar8 = this.rig;
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
		LAB_02826aac:
				ppSVar9 = &this.rig;
				bVar3 = UnityEngine_Object.op_Inequality(pSVar8,null);
				if (bVar3) {
					pSVar8 = *ppSVar9;
					if (pSVar8 == null) goto LAB_02826dac;
					if (this.baseRigSprint + 0.35 < pSVar8.sprintSpeed) goto LAB_02826ae4;
					ppSVar6 = &"tamper:speed";
					if (((2.4 < pSVar8.walkSpeed) || (3.6 < pSVar8.sprintSpeed)) || (this.baseRigWalk + 0.35 < pSVar8.walkSpeed)) goto LAB_02826c7c;
					ppSVar6 = &"tamper:jump";
					if ((1.65 < pSVar8.jumpHeight) || (this.baseRigJump + 0.25 < pSVar8.jumpHeight)) goto LAB_02826c7c;
					__this_00 = UnityEngine_Component.get_transform(pSVar8);
					if (__this_00 == null) goto LAB_02826dac;
					UVar11 = UnityEngine_Transform.get_localScale(__this_00);
					ppSVar6 = &"tamper:scale";
					if (((1.35 < UVar11.x) || (UVar11.x < 0.7)) || ((UVar11.y < 0.7 || (((UVar11.z < 0.7 || (1.35 < UVar11.y)) || (1.35 < UVar11.z)))))) goto LAB_02826c7c;
					if (*ppSVar9 == null) goto LAB_02826dac;
					method_01 = 0x0;
					bVar3 = UnityEngine_Object.op_Inequality((*ppSVar9)._Controller_k__BackingField, 0x0);
					pSVar8 = *ppSVar9;
					if (bVar3) {
						if ((pSVar8 == null) || (pSVar8._Controller_k__BackingField == null)) goto LAB_02826dac;
						bVar3 = UnityEngine_Collider.get_enabled(pSVar8._Controller_k__BackingField);
						pSVar8 = *ppSVar9;
						if (bVar3) goto LAB_02826c14;
						if (pSVar8 == null) goto LAB_02826dac;
						bVar3 = SunsetCourt_VRPlayerRig.get_IsSeated(pSVar8);
						pSVar8 = *ppSVar9;
						if (bVar3) goto LAB_02826c14;
						if (pSVar8 == null) goto LAB_02826dac;
						if (0.6 < pSVar8._HorizontalSpeed_k__BackingField) {
							ppSVar6 = &"tamper:noclip";
							goto LAB_02826c7c;
						}
					}
					else {
		LAB_02826c14:
						if (pSVar8 == null) goto LAB_02826dac;
					}
					SunsetCourt_CheatWatch.CheckHandTamper(this,pSVar8.leftHand,method_01);
					if (this.rig == null) {
		LAB_02826dac:
						ThrowNullReferenceException();
					}
					SunsetCourt_CheatWatch.CheckHandTamper(this,this.rig.rightHand,method_01);
				}
			}
		LAB_02826c38:
			if (*(int *)&SunsetCourt_OwnerPowers_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar3 = SunsetCourt_OwnerPowers.get_AnyOn();
			if ((!bVar3) && (bVar3 = SunsetCourt_StaffMods.get_AnyOn(), !bVar3)) {
				bVar3 = SunsetCourt_StaffMods.get_MovementOn();
				if (!bVar3) {
					bVar3 = SunsetCourt_CheatWatch.get_MiniHoopRoom((ulong)bVar3);
					if (!bVar3) {
						if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						fVar10 = (float)func_0x0283ba84(0);
						if ((fVar10 < 0.09) || (fVar10 = (float)func_0x0283ba84(0), 0.15 < fVar10)) {
							ppSVar6 = &"tamper:ballsize";
							goto LAB_02826c7c;
						}
					}
					if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					UVar11 = UnityEngine_Physics.get_gravity();
					fVar10 = ABS(UVar11.y + 9.81);
					if (1.5 < fVar10) {
						ppSVar6 = &"tamper:gravity";
						goto LAB_02826c7c;
					}
					if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
						func_0x02615088(fVar10,0x3fc00000,UVar11.z);
					}
					fVar10 = SunsetCourt_PlayerProfile.get_ThrowPower();
					if ((fVar10 <= 2.15) && (fVar10 = SunsetCourt_PlayerProfile.get_FinishPower(), fVar10 <= 2.45))
					{
						return;
					}
					goto LAB_02826d7c;
				}
			}
			ppSVar6 = &"tamper:staff";
		}
		else {
			pSVar4 = SunsetCourt_GameFeel.get_I();
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(pSVar4,null);
			if (!bVar3) {
		LAB_02826a9c:
				if (this.haveRigSnap != false) {
					pSVar8 = this.rig;
					goto LAB_02826aac;
				}
				goto LAB_02826c38;
			}
			pSVar4 = SunsetCourt_GameFeel.get_I();
			if (pSVar4 == null) goto LAB_02826dac;
			if ((this.baseSprint + 0.35 < pSVar4.sprintSpeed) || (this.baseJog + 0.35 < pSVar4.jogSpeed)) {
		LAB_02826ae4:
				ppSVar6 = &"tamper:speed";
				goto LAB_02826c7c;
			}
			ppSVar6 = &"tamper:speed";
			if ((1.8 < pSVar4.walkSpeed) || ((((2.4 < pSVar4.jogSpeed || (3.6 < pSVar4.sprintSpeed)) || (this.baseWalk + 0.35 < pSVar4.walkSpeed)) || ((28.0 < pSVar4.acceleration || (this.baseAccel + 6.0 < pSVar4.acceleration)))))) goto LAB_02826c7c;
			ppSVar6 = &"tamper:speed";
			if ((0.45 < pSVar4.airControl) || (((this.baseAirControl + 0.25 < pSVar4.airControl || (3.0 < pSVar4.airDriftSpeed)) || (this.baseAirDrift + 1.0 < pSVar4.airDriftSpeed)))) goto LAB_02826c7c;
			if (this.baseJump + 0.25 < pSVar4.jumpHeight) {
		LAB_02826848:
				ppSVar6 = &"tamper:jump";
				goto LAB_02826c7c;
			}
			ppSVar6 = &"tamper:jump";
			if ((1.65 < pSVar4.jumpHeight) || (1.5 < ABS(pSVar4.gravity - this.baseGravity))) goto LAB_02826c7c;
			if (1.5 < ABS(pSVar4.gravity + 9.81)) goto LAB_02826848;
			ppSVar6 = &"tamper:jump";
			if (((((pSVar4.jumpGravityScale < 0.7) || (pSVar4.jumpGravityScale < this.baseJumpGravScale + -0.25)) || (pSVar4.arcRiseGravity < 8.0)) || ((pSVar4.arcRiseGravity < this.baseArcRise + -3.5 || (pSVar4.arcHangGravity < 2.5)))) || ((pSVar4.arcHangGravity < this.baseArcHang + -2.0 || ((pSVar4.arcFallGravity < 8.0 || (pSVar4.arcFallGravity < this.baseArcFall + -4.0)))))) goto LAB_02826c7c;
			if ((this.baseRimHelp + 0.15 < pSVar4.rimHelp) || ((this.baseShotTouch + 0.15 < pSVar4.shotTouch || (this.baseDunkSteer + 0.2 < pSVar4.dunkSteer)))) {
				ppSVar6 = &"tamper:autogreen";
				goto LAB_02826c7c;
			}
			ppSVar6 = &"tamper:autogreen";
			if ((((0.65 < pSVar4.dunkRadius) || (0.35 < pSVar4.dunkSteer)) || (0.25 < pSVar4.shotTouch)) || ((0.5 < pSVar4.rimHelp || (this.baseDunkRadius + 0.25 < pSVar4.dunkRadius)))) goto LAB_02826c7c;
			if (pSVar4.throwBoost <= this.baseThrowBoost + 0.3) {
				ppSVar6 = &"tamper:power";
				if (((1.55 < pSVar4.throwStrength) || (1.65 < pSVar4.throwBoost)) || (this.baseThrowStrength + 0.3 < pSVar4.throwStrength)) goto LAB_02826c7c;
				if (0.2 < ABS(pSVar4.ballLinearDrag - this.baseBallDrag)) {
					ppSVar6 = &"tamper:ball";
					goto LAB_02826c7c;
				}
				ppSVar6 = &"tamper:ball";
				if ((pSVar4.ballMass < 0.35) || (1.0 < pSVar4.ballMass)) goto LAB_02826c7c;
				goto LAB_02826a9c;
			}
		LAB_02826d7c:
			ppSVar6 = &"tamper:power";
		}
		LAB_02826c7c:
		sign = *ppSVar6;
		pSVar5 = sign;
		if (this.flaggedTamper == false) {
			this.flaggedTamper = true;
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				pSVar5 = extraout_x1_00;
			}
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				pSVar5 = extraout_x1_02;
			}
			SunsetCourt_ModGuard.ReportSign(sign,pSVar5);
			pSVar2 = SunsetCourt_ModGuard_TypeInfo;
			pIVar7 = SunsetCourt_ModGuard_TypeInfo.interfaceOffsets;
			if (*(int *)&pIVar7[5].field_0xc == 0) {
				*(undefined4 *)&pIVar7[5].field_0xc = 4;
				pIVar7 = pSVar2.interfaceOffsets;
			}
			*(undefined1 *)&pIVar7[8].interfaceType = 1;
			bVar3 = System_String.IsNullOrEmpty(sign);
			pSVar2 = SunsetCourt_ModGuard_TypeInfo;
			pSVar5 = "tamper:client";
			if (!bVar3) {
				pSVar5 = sign;
			}
			*(System_String_o **)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[8].offset = pSVar5;
			piVar1 = &pSVar2.interfaceOffsets[8].offset;
			if (iRam00000000065d2fc8 != 0) {
				func_0x027089a0(1L << ((ulong)piVar1 >> 0xc & 0x3f), ((ulong)piVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
			}
			return;
		}
		return;
	}

	private void CheckHandTamper(VRHand h)
	{
		int *piVar1;
		SunsetCourt_ModGuard_c *pSVar2;
		bool bVar3;
		System_String_o *extraout_x1;
		System_String_o *extraout_x1_00;
		System_String_o *sign;
		System_String_o *extraout_x1_01;
		System_String_o *extraout_x1_02;
		System_String_o *pSVar4;
		System_String_o **ppSVar5;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Equality(h,null);
		if ((bVar3) || (this.flaggedTamper != false)) {
			return;
		}
		if (h.shotAssist <= this.baseHandShotAssist + 0.15) {
			ppSVar5 = &"tamper:autogreen";
			if (((h.heatAssist <= 0.75) && (h.shotAssist <= 0.55)) && (h.heatAssist <= this.baseHandHeatAssist + 0.15)) {
				ppSVar5 = &"tamper:power";
				if ((h.throwBoost <= 1.65) && (h.throwBoost <= this.baseHandThrowBoost + 0.3)) {
					return;
				}
			}
		}
		else {
			ppSVar5 = &"tamper:autogreen";
		}
		sign = *ppSVar5;
		pSVar4 = sign;
		if (this.flaggedTamper == false) {
			this.flaggedTamper = true;
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				pSVar4 = extraout_x1_00;
			}
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				pSVar4 = extraout_x1_02;
			}
			SunsetCourt_ModGuard.ReportSign(sign,pSVar4);
			pSVar2 = SunsetCourt_ModGuard_TypeInfo;
			pIVar6 = SunsetCourt_ModGuard_TypeInfo.interfaceOffsets;
			if (*(int *)&pIVar6[5].field_0xc == 0) {
				*(undefined4 *)&pIVar6[5].field_0xc = 4;
				pIVar6 = pSVar2.interfaceOffsets;
			}
			*(undefined1 *)&pIVar6[8].interfaceType = 1;
			bVar3 = System_String.IsNullOrEmpty(sign);
			pSVar2 = SunsetCourt_ModGuard_TypeInfo;
			pSVar4 = "tamper:client";
			if (!bVar3) {
				pSVar4 = sign;
			}
			*(System_String_o **)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[8].offset = pSVar4;
			piVar1 = &pSVar2.interfaceOffsets[8].offset;
			if (iRam00000000065d2fc8 != 0) {
				func_0x027089a0(1L << ((ulong)piVar1 >> 0xc & 0x3f), ((ulong)piVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
			}
			return;
		}
		return;
	}

	private void CheckPrivilegeAndShopTamper()
	{
		int *piVar1;
		System_String_o *pSVar2;
		int iVar3;
		SunsetCourt_ModGuard_c *pSVar4;
		bool bVar5;
		System_String_o *sign;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;
		System_String_o **ppSVar7;

		if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_PrivilegeGuard_TypeInfo,method);
		}
		SunsetCourt_PrivilegeGuard.AuditClientState();
		if (*(int *)&SunsetCourt_ShopService_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar5 = SunsetCourt_ShopService.VerifyIntegrity();
		if ((bVar5) || (this.flaggedPriv != false)) {
			if (*(int *)&SunsetCourt_GameMenu_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar5 = SunsetCourt_GameMenu.HasUnauthorizedPrivilegedUI();
			if ((!bVar5) || (this.flaggedPriv != false)) {
				bVar5 = SunsetCourt_PrivilegeGuard.get_VerifiedStaffTag();
				if ((bVar5) || (bVar5 = SunsetCourt_OwnerGun.get_Exists(), !bVar5)) {
					bVar5 = SunsetCourt_PrivilegeGuard.get_VerifiedStaff();
					if (!bVar5) {
						if (*(int *)&SunsetCourt_OwnerPowers_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar5 = SunsetCourt_OwnerPowers.get_AnyOn();
						if (bVar5) {
							SunsetCourt_OwnerPowers.AllOff();
							if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
						}
						else {
							if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar5 = SunsetCourt_StaffMods.get_AnyOn();
							if ((!bVar5) && (bVar5 = SunsetCourt_StaffMods.get_MovementOn(), !bVar5)) {
								return;
							}
							SunsetCourt_OwnerPowers.AllOff();
						}
						SunsetCourt_StaffMods.AllOff();
						if (this.flaggedPriv == false) {
							this.flaggedPriv = true;
							iVar3 = *(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc;
							ppSVar7 = &"privilege-spoof";
							method_00 = extraout_x1_04;
							goto joined_r0x028271b8;
						}
					}
				}
				else {
					SunsetCourt_OwnerGun.Remove();
					if (this.flaggedPriv == false) {
						this.flaggedPriv = true;
						iVar3 = *(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc;
						ppSVar7 = &"staff-spoof";
						method_00 = extraout_x1_02;
						goto joined_r0x028271b8;
					}
				}
				return;
			}
			this.flaggedPriv = true;
			iVar3 = *(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc;
			ppSVar7 = &"menu-spoof";
			method_00 = extraout_x1_01;
		}
		else {
			this.flaggedPriv = true;
			iVar3 = *(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc;
			ppSVar7 = &"shop-tamper";
			method_00 = extraout_x1_00;
		}
		joined_r0x028271b8:
		if (iVar3 == 0) {
			func_0x02615088();
			method_00 = extraout_x1_03;
		}
		sign = *ppSVar7;
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_06;
		}
		SunsetCourt_ModGuard.ReportSign(sign,method_00);
		pSVar4 = SunsetCourt_ModGuard_TypeInfo;
		pIVar6 = SunsetCourt_ModGuard_TypeInfo.interfaceOffsets;
		if (*(int *)&pIVar6[5].field_0xc == 0) {
			*(undefined4 *)&pIVar6[5].field_0xc = 4;
			pIVar6 = pSVar4.interfaceOffsets;
		}
		*(undefined1 *)&pIVar6[8].interfaceType = 1;
		bVar5 = System_String.IsNullOrEmpty(sign);
		pSVar4 = SunsetCourt_ModGuard_TypeInfo;
		pSVar2 = "tamper:client";
		if (!bVar5) {
			pSVar2 = sign;
		}
		*(System_String_o **)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[8].offset = pSVar2;
		piVar1 = &pSVar4.interfaceOffsets[8].offset;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)piVar1 >> 0xc & 0x3f), ((ulong)piVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	private void TriggerTamper(string sign)
	{
		int *piVar1;
		SunsetCourt_ModGuard_c *pSVar2;
		bool bVar3;
		System_String_o *extraout_x1;
		System_String_o *extraout_x1_00;
		System_String_o *extraout_x1_01;
		System_String_o *extraout_x1_02;
		System_String_o *pSVar4;
		Il2CppRuntimeInterfaceOffsetPair *pIVar5;

		pSVar4 = sign;
		if (this.flaggedTamper != false) {
			return;
		}
		this.flaggedTamper = true;
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			pSVar4 = extraout_x1_00;
		}
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			pSVar4 = extraout_x1_02;
		}
		SunsetCourt_ModGuard.ReportSign(sign,pSVar4);
		pSVar2 = SunsetCourt_ModGuard_TypeInfo;
		pIVar5 = SunsetCourt_ModGuard_TypeInfo.interfaceOffsets;
		if (*(int *)&pIVar5[5].field_0xc == 0) {
			*(undefined4 *)&pIVar5[5].field_0xc = 4;
			pIVar5 = pSVar2.interfaceOffsets;
		}
		*(undefined1 *)&pIVar5[8].interfaceType = 1;
		bVar3 = System_String.IsNullOrEmpty(sign);
		pSVar2 = SunsetCourt_ModGuard_TypeInfo;
		pSVar4 = "tamper:client";
		if (!bVar3) {
			pSVar4 = sign;
		}
		*(System_String_o **)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[8].offset = pSVar4;
		piVar1 = &pSVar2.interfaceOffsets[8].offset;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)piVar1 >> 0xc & 0x3f), ((ulong)piVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	private void ResetShots()
	{
		this.arcCount = 0;
		this.arcNext = 0;
		this.greenStreak = 0;
		this.madeStreak = 0;
		this.madeMax = 0.0;
		this.deepMakeStreak = 0;
		this.madeMin = 0.0;
		return;
	}

	private static bool get_MiniHoopRoom()
	{
		bool bVar1;
		uint uVar2;
		long lVar3;
		Il2CppClass *x;

		x = SunsetCourt_MiniCourt_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			uVar2 = SunsetCourt_GameMaps.get_Current();
			if (-1 < (int)uVar2) {
				if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				lVar3 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
				if ((int)uVar2 < (int)*(uint *)(lVar3 + 0x18)) {
					if (uVar2 < *(uint *)(lVar3 + 0x18)) {
						return *(char *)(lVar3 + (ulong)uVar2 * 0x58 + 0x69) != '\0';
					}
					ThrowIndexOutOfRangeException();
				}
			}
			return false;
		}
		return true;
	}

	private void OnShot(float arc, float distance, bool made, bool dunk)
	{
		uint uVar1;
		int *piVar2;
		System_String_o *pSVar3;
		undefined8 *puVar4;
		uint uVar5;
		SunsetCourt_ModGuard_c *pSVar6;
		System_String_o *sign;
		bool bVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar8;
		Il2CppRuntimeInterfaceOffsetPair *pIVar9;
		System_Single_array *pSVar10;
		int iVar11;
		long lVar12;
		Il2CppClass *__this_00;
		float fVar13;
		float fVar14;
		float fVar15;
		undefined8 uVar16;
		float fVar17;
		float fVar18;
		undefined8 uVar19;
		float fVar20;

		if ((5.0 <= distance) && (!dunk)) {
			if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			__this_00 = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			pMVar8 = 0x0;
			bVar7 = UnityEngine_Object.op_Equality(__this_00,null);
			if (!bVar7) {
				if (__this_00 == null) goto LAB_02827794;
				bVar7 = SunsetCourt_NetSession.get_IsOnline(__this_00);
				if (bVar7) {
					bVar7 = SunsetCourt_CheatWatch.get_MiniHoopRoom(0x1);
					if (!bVar7) {
						if (*(int *)&SunsetCourt_OwnerPowers_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar7 = SunsetCourt_OwnerPowers.get_AutoGreen();
						if (!bVar7) {
							if (0xfe < ((uint)arc >> 0x17 & 0xff)) {
								return;
							}
							pSVar10 = this.arcs;
							if (pSVar10 != null) {
								if ((uint)pSVar10.Length <= (uint)this.arcNext) {
		LAB_02827790:
									ThrowIndexOutOfRangeException();
								}
								pSVar10[this.arcNext] = arc;
								iVar11 = this.arcCount;
								uVar1 = this.arcNext + 1;
								uVar5 = -uVar1;
								uVar1 = uVar1 & 0x1f;
								if (-1 < (int)uVar5) {
									uVar1 = -(uVar5 & 0x1f);
								}
								this.arcNext = uVar1;
								if ((0x1f < iVar11) || (this.arcCount = iVar11 + 1, iVar11 == 0x1f)) {
									pSVar10 = this.arcs;
									if (pSVar10 == null) goto LAB_02827794;
									fVar13 = 0.0;
									lVar12 = 0;
									iVar11 = 0;
									do {
										if ((pSVar10.Length & 0xffffffe0) == 0) goto LAB_02827790;
										fVar14 = *(float *)((long)pSVar10.m_Items + lVar12);
										lVar12 = lVar12 + 4;
										fVar13 = fVar13 + fVar14;
										if (ABS(fVar14 + -50.0) <= 2.5) {
											iVar11 = iVar11 + 1;
										}
									} while (lVar12 != 0x80);
									if (0x1d < iVar11) {
										lVar12 = 0;
										fVar13 = fVar13 * 0.03125;
										fVar14 = 0.0;
										do {
											puVar4 = (undefined8 *)((long)pSVar10.m_Items + lVar12);
											uVar19 = puVar4[1];
											uVar16 = *puVar4;
											lVar12 = lVar12 + 0x10;
											fVar15 = (float)uVar16 - fVar13;
											fVar17 = (float)((ulong)uVar16 >> 0x20) - fVar13;
											fVar18 = (float)uVar19 - fVar13;
											fVar20 = (float)((ulong)uVar19 >> 0x20) - fVar13;
											fVar14 = fVar14 + fVar15 * fVar15 + fVar17 * fVar17 + fVar18 * fVar18 + fVar20 * fVar20;
										} while (lVar12 != 0x80);
										if (SQRT(fVar14 / 31.0) <= 0.65) {
											SunsetCourt_CheatWatch.ReportAutoGreen(this,"perfect-release:machine",pMVar8);
										}
									}
								}
								if (ABS(arc + -50.0) <= 0.85) {
									iVar11 = this.greenStreak + 1;
									this.greenStreak = iVar11;
									if (0xd < iVar11) {
										SunsetCourt_CheatWatch.ReportAutoGreen(this,"perfect-release:pinned",pMVar8);
									}
								}
								else {
									this.greenStreak = 0;
								}
								if (!made) {
									this.madeStreak = 0;
									if (distance < 6.5) {
										return;
									}
									this.deepMakeStreak = 0;
									return;
								}
								if (this.madeStreak == 0) {
									this.madeMin = arc;
									this.madeMax = arc;
									this.madeStreak = 1;
								}
								else {
									fVar13 = this.madeMin;
									if (arc < this.madeMin) {
										this.madeMin = arc;
										fVar13 = arc;
									}
									fVar14 = this.madeMax;
									if (this.madeMax < arc) {
										this.madeMax = arc;
										fVar14 = arc;
									}
									iVar11 = this.madeStreak + 1;
									this.madeStreak = iVar11;
									if ((9 < iVar11) && (fVar14 - fVar13 <= 1.1)) {
										SunsetCourt_CheatWatch.ReportAutoGreen(this,"perfect-release:same",pMVar8);
									}
								}
								if (distance < 6.5) {
									return;
								}
								iVar11 = this.deepMakeStreak + 1;
								this.deepMakeStreak = iVar11;
								sign = "perfect-release:deep";
								if (iVar11 < 0x10) {
									return;
								}
								if ((this.flaggedScore == false) && (bVar7 = SunsetCourt_Staff.get_TrustedAlias(), !bVar7)) {
									this.flaggedScore = true;
									pMVar8 = extraout_x1_01;
									if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
										pMVar8 = extraout_x1_02;
									}
									if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
										pMVar8 = extraout_x1_00;
									}
									SunsetCourt_ModGuard.ReportSign(sign,pMVar8);
									pSVar6 = SunsetCourt_ModGuard_TypeInfo;
									pIVar9 = SunsetCourt_ModGuard_TypeInfo.interfaceOffsets;
									if (*(int *)&pIVar9[5].field_0xc == 0) {
										*(undefined4 *)&pIVar9[5].field_0xc = 4;
										pIVar9 = pSVar6.interfaceOffsets;
									}
									*(undefined1 *)&pIVar9[8].interfaceType = 1;
									bVar7 = System_String.IsNullOrEmpty(sign);
									pSVar6 = SunsetCourt_ModGuard_TypeInfo;
									pSVar3 = "tamper:client";
									if (!bVar7) {
										pSVar3 = sign;
									}
									*(System_String_o **)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[8].offset = pSVar3;
									piVar2 = &pSVar6.interfaceOffsets[8].offset;
									if (iRam00000000065d2fc8 != 0) {
										func_0x027089a0(1L << ((ulong)piVar2 >> 0xc & 0x3f), ((ulong)piVar2 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
									}
									return;
								}
								return;
							}
		LAB_02827794:
							ThrowNullReferenceException();
						}
					}
					this.arcCount = 0;
					this.arcNext = 0;
					this.greenStreak = 0;
					this.madeStreak = 0;
					this.madeMax = 0.0;
					this.deepMakeStreak = 0;
					this.madeMin = 0.0;
				}
			}
		}
		return;
	}

	private void ReportAutoGreen(string sign)
	{
		int *piVar1;
		System_String_o *pSVar2;
		SunsetCourt_ModGuard_c *pSVar3;
		bool bVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Il2CppRuntimeInterfaceOffsetPair *pIVar5;

		if ((this.flaggedScore == false) && (bVar4 = SunsetCourt_Staff.get_TrustedAlias(), !bVar4)) {
			this.flaggedScore = true;
			method_00 = extraout_x1_01;
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				method_00 = extraout_x1_02;
			}
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				method_00 = extraout_x1_00;
			}
			SunsetCourt_ModGuard.ReportSign(sign,method_00);
			pSVar3 = SunsetCourt_ModGuard_TypeInfo;
			pIVar5 = SunsetCourt_ModGuard_TypeInfo.interfaceOffsets;
			if (*(int *)&pIVar5[5].field_0xc == 0) {
				*(undefined4 *)&pIVar5[5].field_0xc = 4;
				pIVar5 = pSVar3.interfaceOffsets;
			}
			*(undefined1 *)&pIVar5[8].interfaceType = 1;
			bVar4 = System_String.IsNullOrEmpty(sign);
			pSVar3 = SunsetCourt_ModGuard_TypeInfo;
			pSVar2 = "tamper:client";
			if (!bVar4) {
				pSVar2 = sign;
			}
			*(System_String_o **)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[8].offset = pSVar2;
			piVar1 = &pSVar3.interfaceOffsets[8].offset;
			if (iRam00000000065d2fc8 != 0) {
				func_0x027089a0(1L << ((ulong)piVar1 >> 0xc & 0x3f), ((ulong)piVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
			}
			return;
		}
		return;
	}

	private void Quiet(float secs)
	{
		float fVar1;
		float fVar2;

		this.winDist = 0.0;
		this.winFastStreak = 0;
		this.overSpeed = 0.0;
		this.extremeSpeed = 0.0;
		this.airborne = 0.0;
		this.scaleTime = 0.0;
		this.highAirTime = 0.0;
		this.hangTime = 0.0;
		this.freeAir = 0.0;
		this.airPath = 0.0;
		fVar1 = UnityEngine_Time.get_unscaledTime();
		fVar2 = this.watchFrom;
		this.winStart = fVar1;
		this.havePos = false;
		fVar1 = UnityEngine_Time.get_unscaledTime();
		if (fVar2 <= fVar1 + secs) {
			fVar2 = fVar1 + secs;
		}
		fVar1 = this.moveWatchFrom;
		this.watchFrom = fVar2;
		fVar2 = UnityEngine_Time.get_unscaledTime();
		if (fVar1 <= fVar2 + secs) {
			fVar1 = fVar2 + secs;
		}
		this.moveWatchFrom = fVar1;
		return;
	}

	private void QuietMove(float secs)
	{
		float fVar1;
		float fVar2;

		this.highAirTime = 0.0;
		this.airborne = 0.0;
		this.winDist = 0.0;
		this.winFastStreak = 0;
		this.freeAir = 0.0;
		this.airPath = 0.0;
		this.overSpeed = 0.0;
		this.extremeSpeed = 0.0;
		fVar1 = UnityEngine_Time.get_unscaledTime();
		fVar2 = this.moveWatchFrom;
		this.winStart = fVar1;
		this.havePos = false;
		fVar1 = UnityEngine_Time.get_unscaledTime();
		if (fVar2 <= fVar1 + secs) {
			fVar2 = fVar1 + secs;
		}
		this.moveWatchFrom = fVar2;
		return;
	}

	private static bool NearAnyRim(Vector3 pos, float r)
	{
		bool bVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		UnityEngine_Component_o *this;
		UnityEngine_Transform_o *__this_00;
		Il2CppClass *__this_01;
		int index;
		bool bVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;

		if (*(int *)&JapanCourt_HoopRim_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		__this_01 = JapanCourt_HoopRim_TypeInfo.interfaceOffsets.interfaceType;
		if (__this_01 != null) {
			bVar3 = 0 < *(int *)&__this_01.namespaze;
			if (0 < *(int *)&__this_01.namespaze) {
				bVar1 = false;
				index = 0;
				do {
					x =  System_Collections_Generic_List<__Canon>.get_Item(__this_01,index, 0x0);
					if (!bVar1) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar1 = true;
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar2) {
						this =  System_Collections_Generic_List<__Canon>.get_Item(__this_01,index, 0x0);
						if ((this == null) || (__this_00 = UnityEngine_Component.get_transform(this), __this_00 == null)) goto LAB_0282798c;
						UVar7 = UnityEngine_Transform.get_position(__this_00);
						fVar4 = UVar7.x - pos.x;
						fVar5 = UVar7.y - pos.y;
						fVar6 = UVar7.z - pos.z;
						if (fVar6 * fVar6 + fVar4 * fVar4 + fVar5 * fVar5 < r * r) {
							return bVar3;
						}
					}
					index = index + 1;
					bVar3 = index < *(int *)&__this_01.namespaze;
				} while (index < *(int *)&__this_01.namespaze);
			}
			return bVar3;
		}
		LAB_0282798c:
		ThrowNullReferenceException();
	}

	private bool Touched()
	{
		bool bVar1;
		SunsetCourt_NetPlayer_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Il2CppClass *__this_01;
		int index;
		UnityEngine_Transform_o *pUVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Vector3_o UVar6;

		if (*(int *)&SunsetCourt_NetPlayer_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_NetPlayer_TypeInfo,method);
			method = extraout_x1_00;
		}
		__this_01 = SunsetCourt_NetPlayer_TypeInfo.interfaceOffsets.interfaceType;
		if (__this_01 == null) {
		LAB_02827b14:
			ThrowNullReferenceException();
		}
		if (1 < *(int *)&__this_01.namespaze) {
			if (this.rig == null) goto LAB_02827b14;
			pUVar2 = this.rig.head;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
			if (!bVar1) {
				if ((this.rig == null) || (pUVar2 = this.rig.head, pUVar2 == null)) goto LAB_02827b14;
				UVar5 = UnityEngine_Transform.get_position(pUVar2);
				if (0 < *(int *)&__this_01.namespaze) {
					index = 0;
					do {
						__this_00 =  System_Collections_Generic_List<__Canon>.get_Item(__this_01,index, 0x0);
						bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
						if (!bVar1) {
							if (__this_00 == null) goto LAB_02827b14;
							if (((*(char *)((long)&(__this_00._NPic)._data._data508 + 2) == '\0') && (*(char *)&__this_00.shownAt == '\0')) && (UVar6 = SunsetCourt_NetPlayer.get_HeadPosition(__this_00), fVar3 = UVar6.x - UVar5.x, fVar4 = UVar6.z - UVar5.z, fVar3 * fVar3 + fVar4 * fVar4 < 1.1881001)) {
								return true;
							}
						}
						index = index + 1;
					} while (index < *(int *)&__this_01.namespaze);
				}
			}
		}
		return false;
	}

	private void Update()
	{
		SunsetCourt_VRPlayerRig_c *pSVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		UnityEngine_Transform_o *pUVar7;
		SunsetCourt_Seat_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		System_String_o *extraout_x1_07;
		System_String_o *extraout_x1_08;
		System_String_o *extraout_x1_09;
		System_String_o *extraout_x1_10;
		System_String_o *extraout_x1_11;
		System_String_o *extraout_x1_12;
		System_String_o *extraout_x1_13;
		System_String_o *extraout_x1_14;
		System_String_o *pSVar8;
		System_String_o *extraout_x1_15;
		int iVar9;
		MethodInfo *pMVar10;
		MethodInfo *in_x3;
		Il2CppRuntimeInterfaceOffsetPair *pIVar11;
		SunsetCourt_VRPlayerRig_o **ppSVar12;
		UnityEngine_Object_o *x;
		SunsetCourt_VRPlayerRig_o *pSVar13;
		Il2CppClass *__this_01;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Vector3_o pos;
		UnityEngine_RaycastHit_o UStack_b0;
		undefined8 uStack_80;
		float fStack_78;
		float fVar21;

		fStack_78 = 0.0;
		uStack_80 = 0;
		UStack_b0.m_FaceID = 0;
		UStack_b0.m_Distance = 0.0;
		UStack_b0.m_Normal.y = 0.0;
		UStack_b0.m_Normal.z = 0.0;
		UStack_b0.m_Collider.m_rawData = 0;
		UStack_b0.m_UV.x = 0.0;
		UStack_b0.m_UV.y = 0.0;
		UStack_b0.m_Point.z = 0.0;
		UStack_b0.m_Normal.x = 0.0;
		UStack_b0.m_Point.x = 0.0;
		UStack_b0.m_Point.y = 0.0;
		fVar14 = UnityEngine_Time.get_unscaledTime();
		pMVar10 = extraout_x1;
		SunsetCourt_CheatWatch_TypeInfo.interfaceOffsets.offset = (int)fVar14;
		if (this.nextPrivAudit <= fVar14) {
			this.nextPrivAudit = fVar14 + 0.5;
			SunsetCourt_CheatWatch.CheckPrivilegeAndShopTamper(this,pMVar10);
		}
		ppSVar12 = &this.rig;
		pSVar13 = *ppSVar12;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Equality(pSVar13,null);
		pMVar10 = Method_UnityEngine_Object_FindAnyObjectByType<VRPlayerRig>__;
		if (bVar2) {
			if (fVar14 < this.nextFind) {
				return;
			}
			this.nextFind = fVar14 + 1.0;
			pSVar13 =  UnityEngine_Object.FindAnyObjectByType<__Canon>(pMVar10);
			this.rig = pSVar13;
			func_0x02614f88(ppSVar12,pSVar13);
			pMVar10 = 0x0;
			bVar2 = UnityEngine_Object.op_Equality(this.rig,null);
			if (bVar2) {
				return;
			}
			SunsetCourt_CheatWatch.SnapshotRig(this,this.rig,pMVar10);
			SunsetCourt_CheatWatch.Quiet(this,4.5,method_00);
		}
		fVar15 = UnityEngine_Time.get_unscaledDeltaTime();
		if ((fVar15 <= 0.0) || (0.5 < fVar15)) {
			this.havePos = false;
			return;
		}
		if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar9 = 0;
		__this_01 = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
		bVar2 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (!bVar2) {
		LAB_02827ed0:
			this.freeAir = 0.0;
			this.airPath = 0.0;
			this.wasOnline = false;
			this.havePos = false;
			this.overSpeed = 0.0;
			this.extremeSpeed = 0.0;
			this.airborne = 0.0;
			this.scaleTime = 0.0;
			return;
		}
		if (__this_01 == null) goto LAB_02828560;
		bVar2 = SunsetCourt_NetSession.get_IsOnline(__this_01);
		if (!bVar2) goto LAB_02827ed0;
		pMVar10 = method_01;
		if (this.wasOnline == false) {
			this.wasOnline = true;
			SunsetCourt_CheatWatch.Quiet(this,4.5,method_01);
			this.arcCount = 0;
			this.arcNext = 0;
			this.greenStreak = 0;
			this.madeStreak = 0;
			this.madeMax = 0.0;
			this.deepMakeStreak = 0;
			this.madeMin = 0.0;
			this.badTpCount = 0;
			pMVar10 = extraout_x1_01;
		}
		if (this.nextTamper <= fVar14) {
			this.nextTamper = fVar14 + 0.5;
			SunsetCourt_CheatWatch.CheckMemoryTamper(this,pMVar10);
		}
		if ((*ppSVar12 == null) || (pUVar7 = UnityEngine_Component.get_transform(*ppSVar12), pUVar7 == null)) goto LAB_02828560;
		UVar26 = UnityEngine_Transform.get_position(pUVar7);
		fVar21 = UVar26.z;
		fVar18 = UVar26.y;
		fVar16 = UVar26.x;
		if (this.havePos == false) {
			fVar23 = 0.0;
		}
		else {
			fVar22 = (this.lastPos).x;
			fVar24 = (this.lastPos).y;
			fVar25 = (this.lastPos).z;
			pMVar10 = extraout_x1_02;
			fVar22 = fVar16 - fVar22;
			fVar24 = fVar18 - fVar24;
			fVar25 = fVar21 - fVar25;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				pMVar10 = extraout_x1_04;
			}
			fVar22 = fVar22 * fVar22;
			fVar25 = fVar25 * fVar25;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				pMVar10 = extraout_x1_06;
			}
			fVar23 = SQRT(fVar22 + fVar25);
			if (2.6 < SQRT(fVar22 + fVar24 * fVar24 + fVar25)) {
				SunsetCourt_CheatWatch.QuietMove(this,0.45,pMVar10);
			}
		}
		(this.lastPos).x = fVar16;
		(this.lastPos).y = fVar18;
		(this.lastPos).z = fVar21;
		pSVar1 = SunsetCourt_VRPlayerRig_TypeInfo;
		this.havePos = true;
		if (*(int *)&pSVar1.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_VRPlayerRig_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(char *)&SunsetCourt_VRPlayerRig_TypeInfo.interfaceOffsets[3].interfaceType == '\0') {
		LAB_02827fa8:
			this.scaleTime = 0.0;
			this.scaleQuiet = fVar14 + 2.0;
		}
		else {
			if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar2 = UnityEngine_Application.get_isFocused();
			if ((!bVar2) || (fVar22 = UnityEngine_Time.get_timeScale(), fVar22 == 0.0)) goto LAB_02827fa8;
		}
		if (fVar14 < this.watchFrom) {
			return;
		}
		if ((fVar14 < this.scaleQuiet) || ((fVar22 = UnityEngine_Time.get_timeScale(), pSVar8 = extraout_x1_07, fVar22 <= 1.05 && (fVar22 = UnityEngine_Time.get_timeScale(), pSVar8 = extraout_x1_08, 0.9 <= fVar22)))) {
			this.scaleTime = 0.0;
		LAB_02828064:
			bVar2 = true;
		}
		else {
			fVar22 = fVar15 + this.scaleTime;
			this.scaleTime = fVar22;
			if (fVar22 <= 1.2) goto LAB_02828064;
			bVar2 = true;
			if (this.flaggedSpeed == false) {
				this.flaggedSpeed = true;
				if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					pSVar8 = extraout_x1_09;
				}
				SunsetCourt_ModGuard.ConfirmCheat("timescale",pSVar8,iVar9,in_x3);
				bVar2 = false;
			}
		}
		if (fVar14 < this.moveWatchFrom) {
			return;
		}
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = SunsetCourt_StaffMods.get_MovementOn();
		if (bVar3) {
			this.highAirTime = 0.0;
			this.airborne = 0.0;
			this.havePos = false;
			this.freeAir = 0.0;
			this.airPath = 0.0;
			this.overSpeed = 0.0;
			this.extremeSpeed = 0.0;
			this.highAirTime = 0.0;
			this.airborne = 0.0;
			this.winDist = 0.0;
			this.winFastStreak = 0;
			this.freeAir = 0.0;
			this.airPath = 0.0;
			this.overSpeed = 0.0;
			this.extremeSpeed = 0.0;
			fVar15 = UnityEngine_Time.get_unscaledTime();
			fVar14 = this.moveWatchFrom;
			this.winStart = fVar15;
			this.havePos = false;
			fVar15 = UnityEngine_Time.get_unscaledTime();
			if (fVar14 <= fVar15 + 1.5) {
				fVar14 = fVar15 + 1.5;
			}
			this.moveWatchFrom = fVar14;
			return;
		}
		if (*ppSVar12 == null) {
		LAB_02828560:
			ThrowNullReferenceException();
		}
		bVar3 = UnityEngine_Object.op_Inequality((*ppSVar12).head,null);
		if (bVar3) {
			if ((*ppSVar12 == null) || (pUVar7 = (*ppSVar12).head, pUVar7 == null)) goto LAB_02828560;
			UVar26 = UnityEngine_Transform.get_position(pUVar7);
			fVar24 = UVar26.z;
			fVar22 = UVar26.y;
			fVar25 = UVar26.x;
		}
		else {
			pIVar11 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			fVar25 = fVar16 + (float)pIVar11[1].offset * 1.6;
			fVar24 = fVar21 + *(float *)&pIVar11[2].interfaceType * 1.6;
			fVar22 = fVar18 + *(float *)&pIVar11[1].field_0xc * 1.6;
		}
		if (*ppSVar12 == null) goto LAB_02828560;
		bVar3 = SunsetCourt_VRPlayerRig.get_Hanging(*ppSVar12);
		fVar17 = 0.0;
		if (bVar3) {
			fVar17 = fVar15 + this.hangTime;
		}
		this.hangTime = fVar17;
		if (this.rig == null) goto LAB_02828560;
		bVar3 = SunsetCourt_VRPlayerRig.get_Hanging(this.rig);
		if ((bVar3) && (UVar26.y = fVar22, UVar26.x = fVar25, UVar26.z = fVar24, bVar3 = SunsetCourt_CheatWatch.NearAnyRim(UVar26,1.85,(ulong)bVar3), bVar3)) {
			bVar3 = this.hangTime <= 5.0;
		}
		else {
			bVar3 = false;
		}
		if (*ppSVar12 == null) goto LAB_02828560;
		bVar4 = SunsetCourt_VRPlayerRig.get_IsSeated(*ppSVar12);
		if (bVar4) {
			if (*ppSVar12 == null) goto LAB_02828560;
			bVar5 = UnityEngine_Object.op_Inequality((*ppSVar12)._SeatedOn_k__BackingField, 0x0);
			bVar4 = false;
			if ((fVar23 < 0.35) && (bVar5)) {
				if ((*ppSVar12 == null) || (pUVar7 = UnityEngine_Component.get_transform(*ppSVar12), pUVar7 == null)) goto LAB_02828560;
				UVar26 = UnityEngine_Transform.get_position(pUVar7);
				if (((*ppSVar12 == null) || (__this_00 = (*ppSVar12)._SeatedOn_k__BackingField, __this_00 == null)) || (pUVar7 = UnityEngine_Component.get_transform(__this_00), pUVar7 == null)) goto LAB_02828560;
				UVar27 = UnityEngine_Transform.get_position(pUVar7);
				fVar23 = UVar26.x - UVar27.x;
				fVar17 = UVar26.y - UVar27.y;
				fStack_78 = UVar26.z - UVar27.z;
				uStack_80 = CONCAT44(fVar17,fVar23);
				bVar4 = fStack_78 * fStack_78 + fVar23 * fVar23 + fVar17 * fVar17 < 4.84;
			}
		}
		else {
			bVar4 = false;
		}
		pSVar13 = *ppSVar12;
		if (pSVar13 == null) goto LAB_02828560;
		if (pSVar13._Grounded_k__BackingField != false) {
			bVar3 = true;
		}
		if (bVar4 || bVar3) {
			this.airborne = 0.0;
			this.freeAir = 0.0;
			this.airPath = 0.0;
			this.highAirTime = 0.0;
			return;
		}
		fVar23 = this.airborne;
		if (fVar23 <= 0.0) {
			(this.airMark).z = fVar21;
			this.airMarkAt = fVar14;
			this.freeAir = 0.0;
			this.airPath = 0.0;
			this.airStartY = fVar18;
			(this.airMark).x = fVar16;
			(this.airMark).y = fVar18;
		}
		iVar9 = 0;
		this.airborne = fVar15 + fVar23;
		x = pSVar13._Controller_k__BackingField;
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		pSVar8 = extraout_x1_10;
		if (bVar3) {
		LAB_0282833c:
			this.freeAir = fVar15 + this.freeAir;
		}
		else {
			if (x == null) goto LAB_02828560;
			iVar6 = UnityEngine_CharacterController.get_collisionFlags(x);
			pSVar8 = extraout_x1_11;
			if (iVar6 == 0) goto LAB_0282833c;
		}
		if (0.5 <= fVar14 - this.airMarkAt) {
			uVar19 = (this.airMark).x;
			uVar20 = (this.airMark).y;
			uStack_80 = CONCAT44(fVar18 - (float)uVar20,fVar16 - (float)uVar19);
			fStack_78 = fVar21 - (this.airMark).z;
			fVar23 = (float)func_0x02822268(&uStack_80,0);
			if ((0.25 <= fVar23) && (fVar23 < 2.6)) {
				this.airPath = fVar23 + this.airPath;
			}
			(this.airMark).z = fVar21;
			this.airMarkAt = fVar14;
			(this.airMark).x = fVar16;
			(this.airMark).y = fVar18;
			pSVar8 = extraout_x1_12;
		}
		if (4.0 <= this.airPath) {
			fVar18 = this.airStartY - fVar18;
			if (((fVar18 < 1.8) && (3.2 < this.freeAir)) || ((8.0 < this.freeAir && (fVar18 < 7.5))))
			{
				fVar15 = this.highAirTime - fVar15;
				fVar14 = 0.0;
				if (0.0 <= fVar15) {
					fVar14 = fVar15;
				}
				this.highAirTime = fVar14;
				goto LAB_02828520;
			}
		}
		UVar26 = * ((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType + 4);
		if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar9 = 1;
		in_x3 = 0x0;
		UVar27.y = fVar22;
		UVar27.x = fVar25;
		UVar27.z = fVar24;
		bVar3 = UnityEngine_Physics.Raycast(UVar27,UVar26,&UStack_b0,25.0,-1,1);
		if (!bVar3) {
			fVar15 = this.highAirTime - fVar15;
			fVar14 = 0.0;
			if (0.0 <= fVar15) {
				fVar14 = fVar15;
			}
			this.highAirTime = fVar14;
			return;
		}
		pSVar8 = extraout_x1_13;
		if ((fVar22 - UStack_b0.m_Point.y <= 3.6) || (pos.y = fVar22, pos.x = fVar25, pos.z = fVar24, bVar3 = SunsetCourt_CheatWatch.NearAnyRim(pos,1.85,(ulong)bVar3), pSVar8 = extraout_x1_14, bVar3)) {
			fVar15 = this.highAirTime - fVar15;
			fVar14 = 0.0;
			if (0.0 <= fVar15) {
				fVar14 = fVar15;
			}
		}
		else {
			fVar14 = fVar15 + this.highAirTime;
		}
		this.highAirTime = fVar14;
		if (fVar14 <= 3.0) {
			return;
		}
		LAB_02828520:
		if (this.flaggedAir == false) {
			this.flaggedAir = true;
			if ((bVar2) && (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0)) {
				func_0x02615088();
				pSVar8 = extraout_x1_15;
			}
			SunsetCourt_ModGuard.ConfirmCheat("fly",pSVar8,iVar9,in_x3);
		}
		return;
	}

	public void .ctor()
	{
		Il2CppClass *pIVar1;
		System_Single_array *pSVar2;

		pIVar1 = float___TypeInfo;
		this.allowedTeleportUntil = -10.0;
		pSVar2 = func_0x02614ff8(pIVar1,0x20);
		this.arcs = pSVar2;
		func_0x02614f88();
		this.touchedAt = -999.0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}
}

