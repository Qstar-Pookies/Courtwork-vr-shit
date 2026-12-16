// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum Basketball.BallState // TypeDefIndex: 1974
{
	// Fields
	public int value__; // 0x0
	public const Basketball.BallState Free = 0;
	public const Basketball.BallState Dribbling = 1;
	public const Basketball.BallState InHand = 2;
}

// Namespace: 
public struct Basketball.HandTrack // TypeDefIndex: 1975
{
	// Fields
	private Vector3 a; // 0x0
	private Vector3 b; // 0xC
	private float ta; // 0x18
	private float tb; // 0x1C
	private bool hasA; // 0x20
	private bool hasB; // 0x21

	// Properties
	public bool Ready { get; }

	// Methods

	public bool get_Ready()
	{
		return this.hasB;
	}

	public void Reset()
	{
		this.hasA = false;
		this.hasB = false;
		return;
	}

	public void Record(Vector3 p)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;

		fVar4 = UnityEngine_Time.get_time();
		fVar5 = this.tb;
		if ((this.hasB == false) || (0.0001 <= fVar4 - fVar5)) {
			fVar2 = (this.b).x;
			fVar3 = (this.b).y;
			fVar1 = (this.b).z;
			this.hasA = this.hasB;
			(this.b).x = p.x;
			(this.b).y = p.y;
			(this.a).x = fVar2;
			(this.a).y = fVar3;
			(this.a).z = fVar1;
			(this.b).z = p.z;
			this.ta = fVar5;
			this.tb = fVar4;
			this.hasB = true;
		}
		else {
			(this.b).x = p.x;
			(this.b).y = p.y;
			(this.b).z = p.z;
		}
		return;
	}

	public Vector3 Target()
	{
		float fVar1;
		undefined8 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;

		fVar7 = this.tb - this.ta;
		if ((0.1 < fVar7 || this.hasA == false) || (fVar7 < 0.0001)) {
			uVar2._0_4_ = (this.b).x;
			uVar2._4_4_ = (this.b).y;
			fVar7 = (this.b).z;
		}
		else {
			fVar1 = UnityEngine_Time.get_fixedTime();
			fVar7 = ((fVar1 - fVar7) - this.ta) / fVar7;
			fVar1 = 0.0;
			if ((0.0 <= fVar7) && (fVar1 = fVar7, 1.0 < fVar7)) {
				fVar1 = 1.0;
			}
			fVar7 = (this.a).z;
			uVar3 = (this.a).x;
			uVar4 = (this.a).y;
			uVar5 = (this.b).x;
			uVar6 = (this.b).y;
			fVar7 = fVar7 + fVar1 * ((this.b).z - fVar7);
			uVar2 = CONCAT44((float)uVar4 + ((float)uVar6 - (float)uVar4) * fVar1, (float)uVar3 + ((float)uVar5 - (float)uVar3) * fVar1);
		}
		UVar8.z = fVar7;
		UVar8.x = (float)(int)uVar2;
		UVar8.y = (float)(int)((ulong)uVar2 >> 0x20);
		return UVar8;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class Basketball.<RestoreRim>d__109 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1976
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float seconds; // 0x20
	public List<Collider> off; // 0x28
	public Basketball <>4__this; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		SunsetCourt_Basketball_o *pSVar1;
		int iVar2;
		bool bVar3;
		bool bVar4;
		System_Object_array *x;
		bool bVar5;
		Il2CppObject *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Collider_o *collider1;
		float seconds;
		undefined1 auStack_88 [8];
		undefined8 uStack_80;
		char cStack_78;
		undefined7 uStack_77;
		undefined1 auStack_70 [16];
		System_Object_array *pSStack_60;

		iVar2 = this.__1__state;
		if (iVar2 == 0) {
			seconds = this.seconds;
			this.__1__state = -1;
			__this_00 = func_0x02615454(UnityEngine_WaitForSeconds_TypeInfo,method);
			UnityEngine_WaitForSeconds.ctor(__this_00,seconds);
			this.__2__current = __this_00;
			func_0x02614f88(&this.__2__current,__this_00);
			this.__1__state = 1;
		}
		else if (iVar2 == 1) {
			pSVar1 = this.__4__this;
			this.__1__state = -1;
			System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_88, this.off,null);
			pSStack_60 = CONCAT71(uStack_77,cStack_78);
			bVar4 = false;
			auStack_70._8_8_ = uStack_80;
			auStack_70._0_8_ = auStack_88;
			bVar3 = false;
			uStack_80._0_4_ = 0;
			uStack_80._4_4_ = 0;
			cStack_78 = '\0';
			auStack_88 = (undefined1  [8])auStack_70;
			while (bVar5 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_70, 0x0), x = pSStack_60, bVar5) {
				if (!bVar3) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar3 = true;
				}
				bVar5 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar5) {
					bVar5 = UnityEngine_Object.op_Inequality(pSVar1.col,null);
					if (bVar5) {
						collider1 = pSVar1.col;
						if (!bVar4) {
							if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar4 = true;
						}
						UnityEngine_Physics.IgnoreCollision(collider1,x,false);
					}
				}
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_88, 0x0);
			if (cStack_78 != '\0') {
				FUN_0264fc44();
			}
		}
		return iVar2 == 0;
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02614fe8(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02615454();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02614fe8(& Method_SunsetCourt_Basketball_<RestoreRim>d__109_System_Collections_IEnumerator_Reset__);
		FUN_02615078(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: SunsetCourt
[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class Basketball : MonoBehaviour // TypeDefIndex: 1977
{
	// Fields
	public const float Size7Radius = 0.11925;
	[CompilerGenerated]
	private static float <Radius>k__BackingField; // 0x0
	[CompilerGenerated]
	private static float <MassOverride>k__BackingField; // 0x4
	public const float ShellK = 0.6666667;
	public static Func<Basketball, bool> MayGrab; // 0x8
	public static Func<Basketball, bool> NoTouch; // 0x10
	public static readonly List<Basketball> All; // 0x18
	public NetBall Net; // 0x20
	[Header("Aerodynamics (size 7 ball: 0.62 kg, 24 cm)")]
	public float dragCoefficient; // 0x28
	[Tooltip("1 = physically based spin lift, 0 = off.")]
	public float magnus; // 0x2C
	[Header("Dribble assist (unused: dribbles are pure physics)")]
	public float assistSpring; // 0x30
	public float assistDamping; // 0x34
	public float assistMaxAccel; // 0x38
	[CompilerGenerated]
	private Basketball.BallState <State>k__BackingField; // 0x3C
	[CompilerGenerated]
	private VRHand <Hand>k__BackingField; // 0x40
	[CompilerGenerated]
	private VRHand <LastHand>k__BackingField; // 0x48
	[CompilerGenerated]
	private VRHand <TargetHand>k__BackingField; // 0x50
	[CompilerGenerated]
	private bool <Bounced>k__BackingField; // 0x58
	[CompilerGenerated]
	private int <Bounces>k__BackingField; // 0x5C
	[CompilerGenerated]
	private float <ReleasedAt>k__BackingField; // 0x60
	[CompilerGenerated]
	private float <NoCatchUntil>k__BackingField; // 0x64
	[CompilerGenerated]
	private float <Restitution>k__BackingField; // 0x68
	[CompilerGenerated]
	private int <Skin>k__BackingField; // 0x6C
	[CompilerGenerated]
	private int <Look>k__BackingField; // 0x70
	private Renderer skinRenderer; // 0x78
	private Material classicMaterial; // 0x80
	private MeshFilter skinFilter; // 0x88
	private Mesh classicMesh; // 0x90
	private static Collider playerBody; // 0x20
	private Rigidbody rb; // 0x98
	private SphereCollider col; // 0xA0
	private Vector3 followOffset; // 0xA8
	private Quaternion relRot; // 0xB4
	[CompilerGenerated]
	private Vector3 <LaunchPos>k__BackingField; // 0xC4
	[CompilerGenerated]
	private bool <HasLaunch>k__BackingField; // 0xD0
	private static readonly Collider[] rimHits; // 0x28
	public const float SpinBoost = 1.6;
	private const float MagnusPerSpin = 0.625;
	private float RingR; // 0xD4
	private float preHitVy; // 0xD8
	private float rimAskedAt; // 0xDC
	private Vector3 rimAskedP; // 0xE0
	private Vector3 rimAnswerC; // 0xEC
	private bool rimAnswer; // 0xF8
	private Vector3 preV; // 0xFC
	private Vector3 preW; // 0x108
	public bool Legacy; // 0x114
	private float bouncedStep; // 0x118
	private float lastRimContact; // 0x11C
	private float lastRimStay; // 0x120
	private Collider stayCol; // 0x128
	private bool stayIsRim; // 0x130
	[CompilerGenerated]
	private static Action<Basketball, SurfaceKind, Vector3, float> Impact; // 0x30
	private float lastImpactSound; // 0x134

	// Properties
	public static float Radius { get; set; }
	public static float MassOverride { get; set; }
	public static float InertiaK { get; }
	public Basketball.BallState State { get; set; }
	public VRHand Hand { get; set; }
	public VRHand LastHand { get; set; }
	public VRHand TargetHand { get; set; }
	public bool Bounced { get; set; }
	public int Bounces { get; set; }
	public float ReleasedAt { get; set; }
	public float NoCatchUntil { get; set; }
	public float Restitution { get; set; }
	public Rigidbody Body { get; }
	public Collider Collider { get; }
	public int Skin { get; set; }
	public int Look { get; set; }
	public static Collider PlayerBody { get; set; }
	public Vector3 LaunchPos { get; set; }
	public bool HasLaunch { get; set; }
	public float QuadDrag { get; }
	private bool StillOnRim { get; }

	// Methods

	[CompilerGenerated]
	public static float get_Radius()
	{
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType;
	}

	[CompilerGenerated]
	private static void set_Radius(float value)
	{
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		*(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType = value;
		return;
	}

	[CompilerGenerated]
	public static float get_MassOverride()
	{
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return *(float *)((long)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType + 4);
	}

	[CompilerGenerated]
	private static void set_MassOverride(float value)
	{
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		*(float *)((long)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType + 4) = value;
		return;
	}

	public static void SetSize(float radius, float mass)
	{
		bool bVar1;
		char cVar2;
		System_Object_array *this;
		bool bVar3;
		System_Collections_Generic_List_T__o *__this_00;
		MethodInfo *method_00;
		undefined1 auStack_68 [8];
		undefined8 uStack_60;
		char cStack_58;
		undefined7 uStack_57;
		undefined1 auStack_50 [8];
		void *pvStack_48;
		System_Object_array *pSStack_40;

		auStack_50 = (undefined1  [8])0x0;
		pvStack_48 = (void *)0x0;
		pSStack_40 = 0x0;
		if (radius <= 0.05) {
			radius = 0.11925;
		}
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		cVar2 = cRam000000000639e462;
		*(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType = radius;
		if (cVar2 == '\0') {
			func_0x02614fd4(&SunsetCourt_Basketball_TypeInfo);
			cRam000000000639e462 = '\x01';
		}
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		*(float *)((long)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType + 4) = mass;
		__this_00 = *(System_Collections_Generic_List_T__o **) &SunsetCourt_Basketball_TypeInfo.interfaceOffsets[1].offset;
		if (__this_00 != null) {
			System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_68,__this_00, 0x0);
			pvStack_48 = uStack_60;
			pSStack_40 = CONCAT71(uStack_57,cStack_58);
			bVar1 = false;
			uStack_60._0_4_ = 0;
			uStack_60._4_4_ = 0;
			auStack_50 = auStack_68;
			cStack_58 = '\0';
			auStack_68 = (undefined1  [8])auStack_50;
			while( true ) {
				do {
					bVar3 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_50, 0x0);
					this = pSStack_40;
					if (!bVar3) {
						System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_68, 0x0);
						if (cStack_58 == '\0') {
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
					bVar3 = UnityEngine_Object.op_Inequality(this,null);
				} while (!bVar3);
				if (this == null) break;
				SunsetCourt_Basketball.ApplySize(this,method_00);
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private void ApplySize()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		SunsetCourt_GameFeel_o *pSVar3;
		MethodInfo *extraout_x1;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;
		float *pfVar5;
		long lVar6;
		UnityEngine_Object_o *x;
		UnityEngine_SphereCollider_o *__this_00;
		UnityEngine_Rigidbody_o *pUVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;

		x = this.col;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		__this_00 = this.col;
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (__this_00 == null) {
		LAB_029e09c8:
			ThrowNullReferenceException();
		}
		UnityEngine_SphereCollider.set_radius(__this_00,*(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType);
		pUVar2 = UnityEngine_Component.get_transform(this);
		if (pUVar2 == null) goto LAB_029e09c8;
		pUVar2 = UnityEngine_Transform.Find(pUVar2,"Model");
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			pIVar4 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			fVar9 = *(float *)&pIVar4.field_0xc;
			fVar10 = *(float *)&pIVar4[1].interfaceType;
			fVar11 = *(float *)((long)&pIVar4[1].interfaceType + 4);
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pUVar2 == null) goto LAB_029e09c8;
			fVar8 = *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType / 0.11925;
			value.z = fVar11 * fVar8;
			value.y = fVar10 * fVar8;
			value.x = fVar9 * fVar8;
			UnityEngine_Transform.set_localScale(pUVar2,value);
		}
		bVar1 = UnityEngine_Object.op_Inequality(this.rb,null);
		if (!bVar1) {
			return;
		}
		pUVar7 = this.rb;
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(float *)((long)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType + 4) <= 0.0) {
			pSVar3 = SunsetCourt_GameFeel.get_I();
			if (pSVar3 == null) goto LAB_029e09c8;
			pfVar5 = &pSVar3.ballMass;
		}
		else {
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pfVar5 = (float *)((long)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType + 4);
		}
		if (pUVar7 == null) goto LAB_029e09c8;
		UnityEngine_Rigidbody.set_mass(pUVar7,*pfVar5);
		pSVar3 = SunsetCourt_GameFeel.get_I();
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pSVar3,null);
		if (bVar1) {
			pSVar3 = SunsetCourt_GameFeel.get_I();
			if (pSVar3 == null) goto LAB_029e0bbc;
			if (pSVar3.ballSolidInertia != false) {
				pUVar7 = this.rb;
				if (pUVar7 != null) {
					if (pUVar7 == null) {
						ThrowNullReferenceException(0,0);
					}
					lVar6 = pUVar7.m_CachedPtr;
					if (lVar6 != 0) {
						if (pcRam00000000063bc590 == (code *)0x0) {
							pcRam00000000063bc590 = (code *)func_0x02614fa0(&UNK_01123840 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768384850} */);
						}
						(*pcRam00000000063bc590)(lVar6);
						return;
					}
					FUN_05931ee8(pUVar7,0);
				}
				goto LAB_029e0bbc;
			}
		}
		pUVar7 = this.rb;
		if (pUVar7 != null) {
			pIVar4 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			fVar10 = *(float *)&pIVar4.field_0xc;
			fVar11 = *(float *)&pIVar4[1].interfaceType;
			fVar8 = *(float *)((long)&pIVar4[1].interfaceType + 4);
			fVar9 = UnityEngine_Rigidbody.get_mass(pUVar7);
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				fVar12 = *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType;
			}
			else {
				fVar12 = *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType;
			}
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar9 = fVar9 * 0.6666667 * fVar12 * *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType;
			value_00.x = fVar10 * fVar9;
			value_00.y = fVar11 * fVar9;
			value_00.z = fVar8 * fVar9;
			UnityEngine_Rigidbody.set_inertiaTensor(pUVar7,value_00);
			pUVar7 = this.rb;
			if (pUVar7 != null) {
				if (pUVar7 == null) {
					ThrowNullReferenceException(0,0);
				}
				lVar6 = pUVar7.m_CachedPtr;
				if (lVar6 != 0) {
					if (pcRam00000000063bc508 == (code *)0x0) {
						pcRam00000000063bc508 = (code *)func_0x02614fa0(&UNK_011a7822 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768384850} */);
					}
					(*pcRam00000000063bc508)(lVar6,&stack0xffffffffffffffd0);
					return;
				}
				FUN_05931ee8(pUVar7,0);
			}
		}
		LAB_029e0bbc:
		ThrowNullReferenceException();
	}

	public static float get_InertiaK()
	{
		bool bVar1;
		SunsetCourt_GameFeel_o *pSVar2;
		float fVar3;

		pSVar2 = SunsetCourt_GameFeel.get_I();
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pSVar2,null);
		if (bVar1) {
			pSVar2 = SunsetCourt_GameFeel.get_I();
			fVar3 = *(float *)(&UNK_011089e8 /* constant table: float[] {0.4, 0.6666667, 0.12, 0.85} or int[] {1053609165, 1059760811, 1039516303, 1062836634} */ + (ulong)(pSVar2.ballSolidInertia == false) * 4);
		}
		else {
			fVar3 = 0.6666667;
		}
		return fVar3;
	}

	private void ShellInertia()
	{
		bool bVar1;
		SunsetCourt_GameFeel_o *pSVar2;
		UnityEngine_Rigidbody_o *pUVar3;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;
		long lVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o value;

		pSVar2 = SunsetCourt_GameFeel.get_I();
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pSVar2,null);
		if (bVar1) {
			pSVar2 = SunsetCourt_GameFeel.get_I();
			if (pSVar2 == null) goto LAB_029e0bbc;
			if (pSVar2.ballSolidInertia != false) {
				pUVar3 = this.rb;
				if (pUVar3 != null) {
					if (pUVar3 == null) {
						ThrowNullReferenceException(0,0);
					}
					lVar5 = pUVar3.m_CachedPtr;
					if (lVar5 == 0) {
						FUN_05931ee8(pUVar3,0);
					}
					if (pcRam00000000063bc590 == (code *)0x0) {
						pcRam00000000063bc590 = (code *)func_0x02614fa0(&UNK_01123840 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768384850} */);
					}
					(*pcRam00000000063bc590)(lVar5);
					return;
				}
				goto LAB_029e0bbc;
			}
		}
		pUVar3 = this.rb;
		if (pUVar3 != null) {
			pIVar4 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			fVar7 = *(float *)&pIVar4.field_0xc;
			fVar8 = *(float *)&pIVar4[1].interfaceType;
			fVar9 = *(float *)((long)&pIVar4[1].interfaceType + 4);
			fVar6 = UnityEngine_Rigidbody.get_mass(pUVar3);
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				fVar10 = *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType;
			}
			else {
				fVar10 = *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType;
			}
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar6 = fVar6 * 0.6666667 * fVar10 * *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType;
			value.x = fVar7 * fVar6;
			value.y = fVar8 * fVar6;
			value.z = fVar9 * fVar6;
			UnityEngine_Rigidbody.set_inertiaTensor(pUVar3,value);
			pUVar3 = this.rb;
			if (pUVar3 != null) {
				if (pUVar3 == null) {
					ThrowNullReferenceException(0,0);
				}
				lVar5 = pUVar3.m_CachedPtr;
				if (lVar5 == 0) {
					FUN_05931ee8(pUVar3,0);
				}
				if (pcRam00000000063bc508 == (code *)0x0) {
					pcRam00000000063bc508 = (code *)func_0x02614fa0(&UNK_011a7822 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768384850} */);
				}
				(*pcRam00000000063bc508)(lVar5,&stack0xffffffffffffffd0);
				return;
			}
		}
		LAB_029e0bbc:
		ThrowNullReferenceException();
	}

	public static bool Allowed(Basketball b)
	{
		undefined1 uVar1;
		MethodInfo *extraout_x1;
		long lVar2;

		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_Basketball_TypeInfo,method);
		}
		lVar2 = *(long *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.offset;
		if (lVar2 != 0) {
			uVar1 = (**(code **)(lVar2 + 0x18)) (*(undefined8 *)(lVar2 + 0x40),b,*(undefined8 *)(lVar2 + 0x28));
			return (bool)uVar1;
		}
		return true;
	}

	public static bool Untouchable(Basketball b)
	{
		undefined1 uVar1;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar2;

		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_Basketball_TypeInfo,method);
		}
		pIVar2 = SunsetCourt_Basketball_TypeInfo.interfaceOffsets[1].interfaceType;
		if (pIVar2 != null) {
			uVar1 = (*(code *)pIVar2.namespaze) (pIVar2.element_class,b,*(undefined8 *)&(pIVar2.byval_arg).bits);
			return (bool)uVar1;
		}
		return false;
	}

	[CompilerGenerated]
	public Basketball.BallState get_State()
	{
		return this._State_k__BackingField;
	}

	[CompilerGenerated]
	private void set_State(Basketball.BallState value)
	{
		this._State_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public VRHand get_Hand()
	{
		return this._Hand_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Hand(VRHand value)
	{
		SunsetCourt_VRHand_o **ppSVar1;

		ppSVar1 = &this._Hand_k__BackingField;
		*ppSVar1 = value;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)ppSVar1 >> 0xc & 0x3f), ((ulong)ppSVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	[CompilerGenerated]
	public VRHand get_LastHand()
	{
		return this._LastHand_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastHand(VRHand value)
	{
		SunsetCourt_VRHand_o **ppSVar1;

		ppSVar1 = &this._LastHand_k__BackingField;
		*ppSVar1 = value;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)ppSVar1 >> 0xc & 0x3f), ((ulong)ppSVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	[CompilerGenerated]
	public VRHand get_TargetHand()
	{
		return this._TargetHand_k__BackingField;
	}

	[CompilerGenerated]
	private void set_TargetHand(VRHand value)
	{
		SunsetCourt_VRHand_o **ppSVar1;

		ppSVar1 = &this._TargetHand_k__BackingField;
		*ppSVar1 = value;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)ppSVar1 >> 0xc & 0x3f), ((ulong)ppSVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	[CompilerGenerated]
	public bool get_Bounced()
	{
		return this._Bounced_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Bounced(bool value)
	{
		this._Bounced_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Bounces()
	{
		return this._Bounces_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Bounces(int value)
	{
		this._Bounces_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_ReleasedAt()
	{
		return this._ReleasedAt_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ReleasedAt(float value)
	{
		this._ReleasedAt_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_NoCatchUntil()
	{
		return this._NoCatchUntil_k__BackingField;
	}

	[CompilerGenerated]
	public void set_NoCatchUntil(float value)
	{
		this._NoCatchUntil_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_Restitution()
	{
		return this._Restitution_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Restitution(float value)
	{
		this._Restitution_k__BackingField = value;
		return;
	}

	public Rigidbody get_Body()
	{
		return this.rb;
	}

	public Collider get_Collider()
	{
		return this.col;
	}

	[CompilerGenerated]
	public int get_Skin()
	{
		return this._Skin_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Skin(int value)
	{
		this._Skin_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Look()
	{
		return this._Look_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Look(int value)
	{
		this._Look_k__BackingField = value;
		return;
	}

	public void SetSkin(int code)
	{
		int iVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		uint uVar5;
		UnityEngine_Renderer_o *pUVar6;
		UnityEngine_Material_o *pUVar7;
		UnityEngine_MeshFilter_o *pUVar8;
		UnityEngine_Mesh_o *pUVar9;
		MethodInfo *pMVar10;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *in_x3;
		MethodInfo *in_x5;
		UnityEngine_Object_o *pUVar11;
		UnityEngine_Renderer_o **ppUVar12;
		UnityEngine_MeshFilter_o **ppUVar13;
		UnityEngine_Material_o *pUStack_40;
		UnityEngine_Mesh_o *pUStack_38;

		pMVar10 = (ulong)(uint)code;
		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			pMVar10 = extraout_x1_00;
		}
		uVar5 = code & 0x1fU | ((uint)code >> 0x10 & 7) << 5;
		bVar2 = SunsetCourt_BallSkins.StreetOk(uVar5 - (0x1f < uVar5),pMVar10);
		if (bVar2) {
			if (*(int *)&SunsetCourt_RoleKit_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar2 = SunsetCourt_RoleKit.IsRoleBall(code);
			if (bVar2) goto LAB_029e0ef0;
			iVar3 = SunsetCourt_BallSkins.OnlineOf(code,method_00);
			if (iVar3 != 0) {
				code = 0;
			}
		}
		else {
			if (*(int *)&SunsetCourt_RoleKit_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
		LAB_029e0ef0:
			code = 0;
		}
		bVar2 = SunsetCourt_RoleKit.IsRoleBall(code);
		if (bVar2) {
			uVar5 = code & 0x1fff;
			if (uVar5 == this._Look_k__BackingField) {
				pUVar11 = this.skinRenderer;
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar11,null);
				if (bVar2) {
					return;
				}
			}
			iVar4 = 0;
		}
		else {
			uVar5 = code & 0x1fU | ((uint)code >> 0x10 & 7) << 5;
			iVar1 = uVar5 - (0x1f < uVar5);
			iVar4 = SunsetCourt_BallSkins.get_Count((ulong)bVar2);
			iVar3 = iVar1;
			if (iVar4 + -1 <= iVar1) {
				iVar3 = iVar4 + -1;
			}
			iVar4 = 0;
			if (-1 < iVar1) {
				iVar4 = iVar3;
			}
			iVar3 = SunsetCourt_BallSkins.OnlineOf(code,method_01);
			uVar5 = SunsetCourt_BallSkins.Code(iVar4,(uint)code >> 5 & 0xf,iVar3,in_x3);
			if (uVar5 == this._Look_k__BackingField) {
				pUVar11 = this.skinRenderer;
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar11,null);
				if (bVar2) {
					return;
				}
			}
		}
		pUStack_40 = 0x0;
		pUStack_38 = 0x0;
		ppUVar12 = &this.skinRenderer;
		pUVar11 = *ppUVar12;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar11,null);
		pMVar10 = extraout_x1_01;
		if (bVar2) {
			pUVar6 =  UnityEngine_Component.GetComponentInChildren<__Canon>(this,  Method_UnityEngine_Component_GetComponentInChildren<MeshRenderer>__);
			this.skinRenderer = pUVar6;
			func_0x02614f88(ppUVar12,pUVar6);
			bVar2 = UnityEngine_Object.op_Equality(this.skinRenderer,null);
			if (bVar2) {
				return;
			}
			if (*ppUVar12 == null) goto LAB_029e11e4;
			pUVar7 = UnityEngine_Renderer.get_sharedMaterial(*ppUVar12);
			this.classicMaterial = pUVar7;
			func_0x02614f88(&this.classicMaterial,pUVar7);
			if (this.skinRenderer == null) goto LAB_029e11e4;
			pUVar8 =  UnityEngine_Component.GetComponent<__Canon>(this.skinRenderer,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
			ppUVar13 = &this.skinFilter;
			*ppUVar13 = pUVar8;
			func_0x02614f88(ppUVar13,pUVar8);
			bVar2 = UnityEngine_Object.op_Inequality(*ppUVar13,null);
			pMVar10 = extraout_x1_02;
			if (bVar2) {
				if (*ppUVar13 == null) goto LAB_029e11e4;
				pUVar9 = UnityEngine_MeshFilter.get_sharedMesh(*ppUVar13);
				this.classicMesh = pUVar9;
				func_0x02614f88();
				pMVar10 = extraout_x1_03;
			}
		}
		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			pMVar10 = extraout_x1_04;
		}
		pUVar7 = SunsetCourt_BallSkins.Material(uVar5,pMVar10);
		SunsetCourt_BallSkins.LookFor(pUVar7,this.classicMesh,this.classicMaterial,&pUStack_38,&pUStack_40,in_x5);
		bVar2 = UnityEngine_Object.op_Inequality(this.skinFilter,null);
		if (bVar2) {
			if (this.skinFilter == null) goto LAB_029e11e4;
			UnityEngine_MeshFilter.set_sharedMesh(this.skinFilter,pUStack_38);
		}
		if (*ppUVar12 != null) {
			UnityEngine_Renderer.set_sharedMaterial(*ppUVar12,pUStack_40);
			this._Skin_k__BackingField = iVar4;
			this._Look_k__BackingField = uVar5;
			return;
		}
		LAB_029e11e4:
		ThrowNullReferenceException();
	}

	public void Redress()
	{
		int iVar1;
		int code;
		bool bVar2;
		UnityEngine_Renderer_o *pUVar3;
		UnityEngine_Material_o *pUVar4;
		UnityEngine_MeshFilter_o *pUVar5;
		UnityEngine_Mesh_o *pUVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_03;
		MethodInfo *in_x5;
		UnityEngine_Object_o *pUVar7;
		UnityEngine_Renderer_o **ppUVar8;
		UnityEngine_MeshFilter_o **ppUVar9;
		UnityEngine_Material_o *pUStack_40;
		UnityEngine_Mesh_o *apUStack_38 [2];

		pUVar7 = this.skinRenderer;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
		if (!bVar2) {
			return;
		}
		iVar1 = this._Skin_k__BackingField;
		code = this._Look_k__BackingField;
		pUStack_40 = 0x0;
		apUStack_38[0] = 0x0;
		ppUVar8 = &this.skinRenderer;
		pUVar7 = *ppUVar8;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar7,null);
		method_00 = extraout_x1_00;
		if (bVar2) {
			pUVar3 =  UnityEngine_Component.GetComponentInChildren<__Canon>(this,  Method_UnityEngine_Component_GetComponentInChildren<MeshRenderer>__);
			this.skinRenderer = pUVar3;
			func_0x02614f88(ppUVar8,pUVar3);
			bVar2 = UnityEngine_Object.op_Equality(this.skinRenderer,null);
			if (bVar2) {
				return;
			}
			if (*ppUVar8 == null) goto LAB_029e11e4;
			pUVar4 = UnityEngine_Renderer.get_sharedMaterial(*ppUVar8);
			this.classicMaterial = pUVar4;
			func_0x02614f88(&this.classicMaterial,pUVar4);
			if (this.skinRenderer == null) goto LAB_029e11e4;
			pUVar5 =  UnityEngine_Component.GetComponent<__Canon>(this.skinRenderer,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
			ppUVar9 = &this.skinFilter;
			*ppUVar9 = pUVar5;
			func_0x02614f88(ppUVar9,pUVar5);
			bVar2 = UnityEngine_Object.op_Inequality(*ppUVar9,null);
			method_00 = extraout_x1_01;
			if (bVar2) {
				if (*ppUVar9 == null) goto LAB_029e11e4;
				pUVar6 = UnityEngine_MeshFilter.get_sharedMesh(*ppUVar9);
				this.classicMesh = pUVar6;
				func_0x02614f88();
				method_00 = extraout_x1_02;
			}
		}
		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_03;
		}
		pUVar4 = SunsetCourt_BallSkins.Material(code,method_00);
		SunsetCourt_BallSkins.LookFor(pUVar4,this.classicMesh,this.classicMaterial,apUStack_38,&pUStack_40,in_x5);
		bVar2 = UnityEngine_Object.op_Inequality(this.skinFilter,null);
		if (bVar2) {
			if (this.skinFilter == null) goto LAB_029e11e4;
			UnityEngine_MeshFilter.set_sharedMesh(this.skinFilter,apUStack_38[0]);
		}
		if (*ppUVar8 != null) {
			UnityEngine_Renderer.set_sharedMaterial(*ppUVar8,pUStack_40);
			this._Skin_k__BackingField = iVar1;
			this._Look_k__BackingField = code;
			return;
		}
		LAB_029e11e4:
		ThrowNullReferenceException();
	}

	private void Dress(int code, int skin)
	{
		bool bVar1;
		UnityEngine_Renderer_o *pUVar2;
		UnityEngine_Material_o *pUVar3;
		UnityEngine_MeshFilter_o *pUVar4;
		UnityEngine_Mesh_o *pUVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		MethodInfo *in_x5;
		UnityEngine_Renderer_o **ppUVar6;
		UnityEngine_Object_o *x;
		UnityEngine_MeshFilter_o **ppUVar7;
		UnityEngine_Material_o *pUStack_40;
		UnityEngine_Mesh_o *pUStack_38;

		pUStack_40 = 0x0;
		pUStack_38 = 0x0;
		ppUVar6 = &this.skinRenderer;
		x = *ppUVar6;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		method_00 = extraout_x1;
		if (bVar1) {
			pUVar2 =  UnityEngine_Component.GetComponentInChildren<__Canon>(this,  Method_UnityEngine_Component_GetComponentInChildren<MeshRenderer>__);
			this.skinRenderer = pUVar2;
			func_0x02614f88(ppUVar6,pUVar2);
			bVar1 = UnityEngine_Object.op_Equality(this.skinRenderer,null);
			if (bVar1) {
				return;
			}
			if (*ppUVar6 == null) goto LAB_029e11e4;
			pUVar3 = UnityEngine_Renderer.get_sharedMaterial(*ppUVar6);
			this.classicMaterial = pUVar3;
			func_0x02614f88(&this.classicMaterial,pUVar3);
			if (this.skinRenderer == null) goto LAB_029e11e4;
			pUVar4 =  UnityEngine_Component.GetComponent<__Canon>(this.skinRenderer,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
			ppUVar7 = &this.skinFilter;
			*ppUVar7 = pUVar4;
			func_0x02614f88(ppUVar7,pUVar4);
			bVar1 = UnityEngine_Object.op_Inequality(*ppUVar7,null);
			method_00 = extraout_x1_00;
			if (bVar1) {
				if (*ppUVar7 == null) goto LAB_029e11e4;
				pUVar5 = UnityEngine_MeshFilter.get_sharedMesh(*ppUVar7);
				this.classicMesh = pUVar5;
				func_0x02614f88();
				method_00 = extraout_x1_01;
			}
		}
		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_02;
		}
		pUVar3 = SunsetCourt_BallSkins.Material(code,method_00);
		SunsetCourt_BallSkins.LookFor(pUVar3,this.classicMesh,this.classicMaterial,&pUStack_38,&pUStack_40,in_x5);
		bVar1 = UnityEngine_Object.op_Inequality(this.skinFilter,null);
		if (bVar1) {
			if (this.skinFilter == null) goto LAB_029e11e4;
			UnityEngine_MeshFilter.set_sharedMesh(this.skinFilter,pUStack_38);
		}
		if (*ppUVar6 != null) {
			UnityEngine_Renderer.set_sharedMaterial(*ppUVar6,pUStack_40);
			this._Skin_k__BackingField = skin;
			this._Look_k__BackingField = code;
			return;
		}
		LAB_029e11e4:
		ThrowNullReferenceException();
	}

	public static Collider get_PlayerBody()
	{
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return  SunsetCourt_Basketball_TypeInfo.interfaceOffsets[2].interfaceType;
	}

	public static void set_PlayerBody(Collider value)
	{
		SunsetCourt_Basketball_c *pSVar1;
		System_Object_array *pSVar2;
		bool bVar3;
		bool bVar4;
		System_Collections_Generic_List_T__o *this;
		MethodInfo *extraout_x1;
		UnityEngine_Collider_o *collider2;
		undefined1 auStack_68 [8];
		undefined8 uStack_60;
		char cStack_58;
		undefined7 uStack_57;
		undefined1 auStack_50 [16];
		System_Object_array *pSStack_40;

		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_Basketball_TypeInfo,method);
		}
		pSVar1 = SunsetCourt_Basketball_TypeInfo;
		SunsetCourt_Basketball_TypeInfo.interfaceOffsets[2].interfaceType = value;
		func_0x02614f88(pSVar1.interfaceOffsets + 2,value);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Equality(value,null);
		if (!bVar3) {
			this = *(System_Collections_Generic_List_T__o **) &SunsetCourt_Basketball_TypeInfo.interfaceOffsets[1].offset;
			System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_68,this, 0x0);
			auStack_50._8_8_ = uStack_60;
			pSStack_40 = CONCAT71(uStack_57,cStack_58);
			uStack_60._0_4_ = 0;
			uStack_60._4_4_ = 0;
			bVar3 = false;
			auStack_50._0_8_ = auStack_68;
			cStack_58 = '\0';
			auStack_68 = (undefined1  [8])auStack_50;
			while( true ) {
				bVar4 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_50, 0x0);
				pSVar2 = pSStack_40;
				if (!bVar4) break;
				bVar4 = UnityEngine_Object.op_Inequality(pSStack_40[0x10], 0x0);
				if (bVar4) {
					collider2 = pSVar2[0x10];
					if (!bVar3) {
						if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar3 = true;
					}
					UnityEngine_Physics.IgnoreCollision(value,collider2,true);
				}
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_68, 0x0);
			if (cStack_58 != '\0') {
				FUN_0264fc44();
			}
		}
		return;
	}

	private void Awake()
	{
		bool bVar1;
		UnityEngine_Renderer_o *pUVar2;
		UnityEngine_Material_o *pUVar3;
		UnityEngine_MeshFilter_o *pUVar4;
		UnityEngine_Mesh_o *pUVar5;
		UnityEngine_Rigidbody_o *pUVar6;
		UnityEngine_SphereCollider_o *pUVar7;
		SunsetCourt_GameFeel_o *__this_00;
		UnityEngine_Object_o *pUVar8;
		UnityEngine_PhysicsMaterial_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
		MethodInfo *in_x5;
		UnityEngine_SphereCollider_o **ppUVar9;
		UnityEngine_Rigidbody_o **ppUVar10;
		UnityEngine_Renderer_o **ppUVar11;
		UnityEngine_MeshFilter_o **ppUVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Material_o *pUStack_40;
		UnityEngine_Mesh_o *pUStack_38;

		pUVar6 =  UnityEngine_Component.GetComponent<__Canon>(this, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
		ppUVar10 = &this.rb;
		*ppUVar10 = pUVar6;
		func_0x02614f88(ppUVar10,pUVar6);
		pUVar7 =  UnityEngine_Component.GetComponent<__Canon>(this,  Method_UnityEngine_Component_GetComponent<SphereCollider>__);
		ppUVar9 = &this.col;
		*ppUVar9 = pUVar7;
		func_0x02614f88(ppUVar9,pUVar7);
		__this_00 = SunsetCourt_GameFeel.get_I();
		if (__this_00 == null) {
		LAB_029e15f8:
			ThrowNullReferenceException();
		}
		SunsetCourt_GameFeel.ApplyTo(__this_00,this,this.rb,this.col);
		SunsetCourt_Basketball.ApplySize(this,method_01);
		if (this.rb == null) goto LAB_029e15f8;
		UnityEngine_Rigidbody.set_solverIterations(this.rb,10);
		if (*ppUVar10 == null) goto LAB_029e15f8;
		UnityEngine_Rigidbody.set_solverVelocityIterations(*ppUVar10,4);
		if (*ppUVar9 == null) goto LAB_029e15f8;
		pUVar8 =  UnityEngine_Collider.get_sharedMaterial(*ppUVar9);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (bVar1) {
			if ((*ppUVar9 == null) || (__this_01 = UnityEngine_Collider.get_sharedMaterial(*ppUVar9), __this_01 == null)) goto LAB_029e15f8;
			fVar13 = UnityEngine_PhysicsMaterial.get_bounciness(__this_01);
			fVar14 = 0.3;
			if ((0.3 <= fVar13) && (fVar14 = fVar13, 0.95 < fVar13)) {
				fVar14 = 0.95;
			}
			this._Restitution_k__BackingField = fVar14;
		}
		bVar1 = UnityEngine_Object.op_Equality(this.skinRenderer,null);
		if (!bVar1) {
			return;
		}
		pUStack_40 = 0x0;
		pUStack_38 = 0x0;
		ppUVar11 = &this.skinRenderer;
		pUVar8 = *ppUVar11;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar8,null);
		method_00 = extraout_x1;
		if (bVar1) {
			pUVar2 =  UnityEngine_Component.GetComponentInChildren<__Canon>(this,  Method_UnityEngine_Component_GetComponentInChildren<MeshRenderer>__);
			this.skinRenderer = pUVar2;
			func_0x02614f88(ppUVar11,pUVar2);
			bVar1 = UnityEngine_Object.op_Equality(this.skinRenderer,null);
			if (bVar1) {
				return;
			}
			if (*ppUVar11 == null) goto LAB_029e11e4;
			pUVar3 = UnityEngine_Renderer.get_sharedMaterial(*ppUVar11);
			this.classicMaterial = pUVar3;
			func_0x02614f88(&this.classicMaterial,pUVar3);
			if (this.skinRenderer == null) goto LAB_029e11e4;
			pUVar4 =  UnityEngine_Component.GetComponent<__Canon>(this.skinRenderer,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
			ppUVar12 = &this.skinFilter;
			*ppUVar12 = pUVar4;
			func_0x02614f88(ppUVar12,pUVar4);
			bVar1 = UnityEngine_Object.op_Inequality(*ppUVar12,null);
			method_00 = extraout_x1_00;
			if (bVar1) {
				if (*ppUVar12 == null) goto LAB_029e11e4;
				pUVar5 = UnityEngine_MeshFilter.get_sharedMesh(*ppUVar12);
				this.classicMesh = pUVar5;
				func_0x02614f88();
				method_00 = extraout_x1_01;
			}
		}
		if (*(int *)&SunsetCourt_BallSkins_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_02;
		}
		pUVar3 = SunsetCourt_BallSkins.Material(0,method_00);
		SunsetCourt_BallSkins.LookFor(pUVar3,this.classicMesh,this.classicMaterial,&pUStack_38,&pUStack_40,in_x5);
		bVar1 = UnityEngine_Object.op_Inequality(this.skinFilter,null);
		if (bVar1) {
			if (this.skinFilter == null) goto LAB_029e11e4;
			UnityEngine_MeshFilter.set_sharedMesh(this.skinFilter,pUStack_38);
		}
		if (*ppUVar11 != null) {
			UnityEngine_Renderer.set_sharedMaterial(*ppUVar11,pUStack_40);
			this._Skin_k__BackingField = 0;
			this._Look_k__BackingField = 0;
			return;
		}
		LAB_029e11e4:
		ThrowNullReferenceException();
	}

	private void OnEnable()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Collections_Generic_List_T__o *__this_00;
		MethodInfo *extraout_x1;
		System_Object_array *pSVar4;
		UnityEngine_SphereCollider_o *pUVar5;
		Il2CppClass *pIVar6;
		char *pcVar7;
		long lVar8;

		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_Basketball_TypeInfo,method);
		}
		pMVar2 = Method_System_Collections_Generic_List<Basketball>_Add__;
		__this_00 = *(System_Collections_Generic_List_T__o **) &SunsetCourt_Basketball_TypeInfo.interfaceOffsets[1].offset;
		if (__this_00 != null) {
			pSVar4 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar4 != null) {
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pSVar4.Length) {
					__this_00._size = uVar1 + 1;
					pSVar4[(int)uVar1] = this;
					func_0x02614f88(pSVar4.m_Items + (int)uVar1,this);
				}
				else {
					System_Collections_Generic_List<__Canon>.AddWithResize(__this_00,this, *(MethodInfo_35D41F4 **)(*(long *)(pMVar2 + 0x38) + 0x58));
				}
				pIVar6 = SunsetCourt_Basketball_TypeInfo.interfaceOffsets[2].interfaceType;
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pIVar6,null);
				if (!bVar3) {
					return;
				}
				pUVar5 = this.col;
				pIVar6 = SunsetCourt_Basketball_TypeInfo.interfaceOffsets[2].interfaceType;
				if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (pIVar6 == null) {
					FUN_059c2a60(0,"collider1",0);
				}
				if (pUVar5 == null) {
					FUN_059c2a60(0,"collider2",0);
				}
				if (pIVar6 != null) {
					pcVar7 = pIVar6.name;
					if (pcVar7 == (char *)0x0) {
						FUN_05931e58(pIVar6,"collider1",0);
					}
					if (pUVar5 != null) {
						lVar8 = pUVar5.m_CachedPtr;
						if (lVar8 != 0) {
							if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							if (pcRam00000000063bc368 == (code *)0x0) {
								pcRam00000000063bc368 = (code *)func_0x02614fa0(&UNK_011a76c6 /* constant table: int[] {1953066581, 1735279993, 778399337, 1937336400} */);
							}
							(*pcRam00000000063bc368)(pcVar7,lVar8,1);
							return;
						}
						FUN_05931e58(pUVar5,"collider2",0);
					}
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDisable()
	{
		bool bVar1;
		SunsetCourt_Basketball_o **ppSVar2;
		System_Collections_Generic_List_T__o *__this_00;
		MethodInfo *extraout_x1;
		SunsetCourt_VRHand_o *pSVar3;
		SunsetCourt_Basketball_o *x;
		undefined8 unaff_x30;
		undefined8 auStack_30 [2];

		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_Basketball_TypeInfo,method);
		}
		__this_00 = *(System_Collections_Generic_List_T__o **) &SunsetCourt_Basketball_TypeInfo.interfaceOffsets[1].offset;
		if (__this_00 != null) {
			System_Collections_Generic_List<__Canon>.Remove(__this_00,this, Method_System_Collections_Generic_List<Basketball>_Remove__);
			pSVar3 = this._Hand_k__BackingField;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pSVar3,null);
			if (!bVar1) {
				return;
			}
			pSVar3 = this._Hand_k__BackingField;
			if (pSVar3 != null) {
				auStack_30[0] = unaff_x30;
				ppSVar2 = &pSVar3._Ball_k__BackingField;
				x = *ppSVar2;
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar1 = UnityEngine_Object.op_Equality(x,this);
				if (bVar1) {
					pSVar3.softHold = false;
					pSVar3._Ball_k__BackingField = 0x0;
					auStack_30[0] = 0x297daf0;
					register0x00000008 = (BADSPACEBASE *)auStack_30;
				}
				else {
					ppSVar2 = &pSVar3._Guiding_k__BackingField;
					bVar1 = UnityEngine_Object.op_Equality(*ppSVar2,this);
					if (!bVar1) {
						return;
					}
					*ppSVar2 = 0x0;
				}
				if (iRam00000000065d2fc8 != 0) {
					*(undefined8 *)((long)register0x00000008 + -0x10) = auStack_30[0];
					func_0x027089a0(1L << ((ulong)ppSVar2 >> 0xc & 0x3f), ((ulong)ppSVar2 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void AttachTo(VRHand hand)
	{
		undefined1 auVar1 [16];
		bool bVar2;
		UnityEngine_Transform_o *pUVar3;
		float fVar4;
		undefined4 uVar5;
		float fVar6;
		undefined4 extraout_var;
		undefined4 extraout_var_00;
		undefined4 extraout_var_01;
		undefined1 extraout_q0 [16];
		undefined1 auVar7 [16];
		undefined1 auVar11 [16];
		float fVar12;
		undefined1 auVar13 [16];
		undefined1 auVar14 [16];
		undefined1 auVar15 [16];
		float fVar18;
		undefined1 auVar19 [16];
		undefined1 auVar20 [16];
		undefined1 auVar23 [16];
		undefined1 auVar27 [16];
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		UnityEngine_Vector3_o UVar32;
		UnityEngine_Vector3_o UVar33;
		UnityEngine_Quaternion_o UVar34;
		UnityEngine_Quaternion_o UVar35;
		UnityEngine_Quaternion_o UStack_50;
		undefined1 auVar8 [16];
		undefined1 auVar9 [16];
		undefined1 auVar10 [16];
		undefined1 auVar16 [16];
		undefined1 auVar17 [16];
		undefined1 auVar24 [16];
		undefined1 auVar21 [16];
		undefined1 auVar25 [16];
		undefined1 auVar22 [16];
		undefined1 auVar26 [16];

		if (this.rb == null) goto LAB_029e1ac8;
		bVar2 = UnityEngine_Rigidbody.get_isKinematic(this.rb);
		if (!bVar2) {
			if (this.rb == null) goto LAB_029e1ac8;
			UnityEngine_Rigidbody.set_linearVelocity(this.rb,*UnityEngine_Vector3_TypeInfo.interfaceOffsets);
			if (this.rb == null) goto LAB_029e1ac8;
			UnityEngine_Rigidbody.set_angularVelocity(this.rb,*UnityEngine_Vector3_TypeInfo.interfaceOffsets);
		}
		if (this.rb != null) {
			UnityEngine_Rigidbody.set_isKinematic(this.rb,true);
			if (this.rb != null) {
				UnityEngine_Rigidbody.set_interpolation(this.rb,0);
				this._Hand_k__BackingField = hand;
				func_0x02614f88(&this._Hand_k__BackingField,hand);
				this._State_k__BackingField = 2;
				pUVar3 = UnityEngine_Component.get_transform(this);
				if (pUVar3 != null) {
					UVar32 = UnityEngine_Transform.get_position(pUVar3);
					if (hand != null) {
						UVar33 = SunsetCourt_VRHand.get_BallTarget(hand);
						fVar28 = UVar32.x - UVar33.x;
						fVar29 = UVar32.y - UVar33.y;
						fVar30 = UVar32.z - UVar33.z;
						fVar31 = fVar30 * fVar30 + fVar28 * fVar28 + fVar29 * fVar29;
						if (0.20249999 < fVar31) {
							if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							fVar31 = SQRT(fVar31);
							fVar28 = (fVar28 / fVar31) * 0.45;
							fVar29 = (fVar29 / fVar31) * 0.45;
							fVar30 = (fVar30 / fVar31) * 0.45;
						}
						(this.followOffset).x = fVar28;
						(this.followOffset).y = fVar29;
						(this.followOffset).z = fVar30;
						pUVar3 = UnityEngine_Component.get_transform(hand);
						if (pUVar3 != null) {
							UVar34 = UnityEngine_Transform.get_rotation(pUVar3);
							UStack_50.w = UVar34.w;
							UStack_50.z = UVar34.z;
							UStack_50.y = UVar34.y;
							UStack_50.x = UVar34.x;
							UVar34 = UnityEngine_Quaternion.Internal_Inverse(&UStack_50);
							fVar31 = UVar34.w;
							fVar30 = UVar34.z;
							fVar29 = UVar34.y;
							fVar28 = UVar34.x;
							pUVar3 = UnityEngine_Component.get_transform(this);
							if (pUVar3 != null) {
								UVar35 = UnityEngine_Transform.get_rotation(pUVar3);
								fVar18 = UVar35.w;
								fVar12 = UVar35.y;
								auVar7._4_12_ = extraout_q0._4_12_;
								auVar7._0_4_ = UVar35.x;
								auVar11._4_4_ = fVar29;
								auVar11._0_4_ = fVar18;
								auVar14._4_4_ = extraout_var;
								auVar14._0_4_ = fVar28;
								auVar14._8_4_ = extraout_var_00;
								auVar14._12_4_ = extraout_var_01;
								auVar27._4_12_ = auVar14._4_12_;
								auVar27._0_4_ = fVar18;
								auVar21._0_8_ = auVar27._0_8_;
								auVar21._8_4_ = fVar29;
								auVar21._12_4_ = extraout_var_01;
								auVar20._8_8_ = auVar21._8_8_;
								auVar20._4_4_ = auVar7._0_4_;
								auVar20._0_4_ = fVar18;
								uVar5 = extraout_q0._4_4_;
								auVar22._0_12_ = auVar20._0_12_;
								auVar22._12_4_ = uVar5;
								auVar23._4_12_ = auVar22._4_12_;
								auVar23._0_4_ = fVar18;
								auVar25._0_8_ = auVar23._0_8_;
								auVar25._8_4_ = auVar7._0_4_;
								auVar25._12_4_ = uVar5;
								auVar24._8_8_ = auVar25._8_8_;
								auVar24._4_4_ = fVar18;
								auVar24._0_4_ = fVar18;
								auVar26._0_12_ = auVar24._0_12_;
								auVar26._12_4_ = fVar29;
								auVar13._4_4_ = UVar35.z;
								auVar13._0_4_ = fVar30;
								auVar13._8_4_ = fVar29;
								auVar13._12_4_ = fVar28;
								auVar11._8_4_ = fVar30;
								auVar11._12_4_ = fVar28;
								auVar27 = NEON_ext(auVar11,auVar26,0xc,1);
								auVar14 = NEON_rev64(auVar13,4);
								auVar9._0_8_ = auVar7._0_8_;
								auVar9._8_4_ = uVar5;
								auVar9._12_4_ = extraout_q0._12_4_;
								fVar4 = auVar14._0_4_;
								auVar8._8_8_ = auVar9._8_8_;
								auVar8._4_4_ = fVar4;
								auVar8._0_4_ = auVar7._0_4_;
								fVar6 = auVar14._4_4_;
								auVar10._0_12_ = auVar8._0_12_;
								auVar10._12_4_ = fVar6;
								auVar16._12_4_ = auVar14._12_4_;
								auVar16._0_8_ = auVar14._0_8_;
								auVar16._8_4_ = fVar6;
								auVar15._8_8_ = auVar16._8_8_;
								auVar15._4_4_ = auVar7._0_4_;
								auVar15._0_4_ = fVar4;
								auVar17._0_12_ = auVar15._0_12_;
								auVar17._12_4_ = fVar4;
								auVar19._8_4_ = fVar12;
								auVar19._0_8_ = UVar34._4_8_;
								auVar19._12_4_ = fVar28;
								auVar1._8_4_ = fVar12;
								auVar1._0_8_ = UVar34._4_8_;
								auVar1._12_4_ = fVar28;
								auVar19 = NEON_ext(auVar19,auVar1,8,1);
								auVar11 = NEON_ext(auVar17,auVar10,8,1);
								(this.relRot).z = (UVar35.z * fVar31 + fVar30 * auVar27._8_4_ + auVar14._8_4_ * fVar12) - auVar19._8_4_ * auVar11._8_4_;
								(this.relRot).w = ((fVar18 * fVar31 - fVar28 * auVar27._12_4_) - auVar16._12_4_ * fVar12) - auVar19._12_4_ * auVar11._12_4_;
								(this.relRot).x = (auVar7._0_4_ * fVar31 + fVar18 * auVar27._0_4_ + fVar4 * fVar29) - auVar19._0_4_ * auVar11._0_4_;
								(this.relRot).y = (fVar12 * fVar31 + fVar29 * auVar27._4_4_ + fVar6 * auVar7._0_4_) - auVar19._4_4_ * auVar11._4_4_;
								return;
							}
						}
					}
				}
			}
		}
		LAB_029e1ac8:
		ThrowNullReferenceException();
	}

	public void Follow(float dt)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Rigidbody_o *pUVar3;
		MethodInfo *extraout_x1;
		long lVar4;
		SunsetCourt_VRHand_o *pSVar5;
		float fVar6;
		float fVar7;
		undefined4 uVar8;
		float fVar9;
		float fVar10;
		undefined4 uVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar20;

		pSVar5 = this._Hand_k__BackingField;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pSVar5,null);
		if (bVar1) {
			return;
		}
		fVar14 = (this.followOffset).z;
		fVar6 = (float)func_0x05c33a20(dt * -20.0);
		uVar8 = (this.followOffset).x;
		uVar11 = (this.followOffset).y;
		pSVar5 = this._Hand_k__BackingField;
		(this.followOffset).x = (float)uVar8 * fVar6;
		(this.followOffset).y = (float)uVar11 * fVar6;
		(this.followOffset).z = fVar6 * fVar14;
		if (pSVar5 != null) {
			UVar19 = SunsetCourt_VRHand.get_BallTarget(pSVar5);
			if (this._Hand_k__BackingField != null) {
				fVar9 = (this.followOffset).x;
				fVar6 = (this.followOffset).y;
				fVar14 = (this.followOffset).z;
				pUVar2 = UnityEngine_Component.get_transform(this._Hand_k__BackingField);
				if (pUVar2 != null) {
					UVar20 = UnityEngine_Transform.get_rotation(pUVar2);
					fVar13 = UVar20.w;
					fVar12 = UVar20.z;
					fVar10 = UVar20.y;
					fVar7 = UVar20.x;
					fVar15 = (this.relRot).x;
					fVar17 = (this.relRot).y;
					fVar16 = (this.relRot).z;
					fVar18 = (this.relRot).w;
					pUVar2 = UnityEngine_Component.get_transform(this);
					if (pUVar2 != null) {
						fVar6 = UVar19.y + fVar6;
						fVar9 = UVar19.x + fVar9;
						fVar14 = UVar19.z + fVar14;
						UVar19.y = fVar6;
						UVar19.x = fVar9;
						UVar19.z = fVar14;
						UVar20.y = (fVar12 * fVar15 + fVar13 * fVar17 + fVar10 * fVar18) - fVar7 * fVar16;
						UVar20.x = (fVar10 * fVar16 + fVar13 * fVar15 + fVar7 * fVar18) - fVar12 * fVar17;
						UVar20.w = ((fVar13 * fVar18 - fVar7 * fVar15) - fVar10 * fVar17) - fVar12 * fVar16;
						UVar20.z = (fVar7 * fVar17 + fVar13 * fVar16 + fVar12 * fVar18) - fVar10 * fVar15;
						UnityEngine_Transform.SetPositionAndRotation(pUVar2,UVar19,UVar20);
						if (this.rb != null) {
							value.y = fVar6;
							value.x = fVar9;
							value.z = fVar14;
							UnityEngine_Rigidbody.set_position(this.rb,value);
							pUVar3 = this.rb;
							if (pUVar3 != null) {
								if (pUVar3 == null) {
									ThrowNullReferenceException(0,0);
								}
								lVar4 = pUVar3.m_CachedPtr;
								if (lVar4 == 0) {
									FUN_05931ee8(pUVar3,0);
								}
								if (pcRam00000000063bc538 == (code *)0x0) {
									pcRam00000000063bc538 = (code *)func_0x02614fa0(&UNK_0115c7e7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768384850} */);
								}
								(*pcRam00000000063bc538)(lVar4,&stack0xffffffffffffffd0);
								return;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public Vector3 get_LaunchPos()
	{
		return this._LaunchPos_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LaunchPos(Vector3 value)
	{
		(this._LaunchPos_k__BackingField).x = value.x;
		(this._LaunchPos_k__BackingField).y = value.y;
		(this._LaunchPos_k__BackingField).z = value.z;
		return;
	}

	[CompilerGenerated]
	public bool get_HasLaunch()
	{
		return this._HasLaunch_k__BackingField;
	}

	[CompilerGenerated]
	private void set_HasLaunch(bool value)
	{
		this._HasLaunch_k__BackingField = value;
		return;
	}

	public void RecordLaunch(Vector3 pos)
	{
		(this._LaunchPos_k__BackingField).x = pos.x;
		(this._LaunchPos_k__BackingField).y = pos.y;
		(this._LaunchPos_k__BackingField).z = pos.z;
		this._HasLaunch_k__BackingField = true;
		return;
	}

	private void LateUpdate()
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		SunsetCourt_VRHand_o *x;
		UnityEngine_Vector3_o UVar2;

		x = this._Hand_k__BackingField;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if ((bVar1) || (this._State_k__BackingField == 2)) {
			__this_00 = UnityEngine_Component.get_transform(this);
			UVar2 = UnityEngine_Transform.get_position(__this_00);
			(this._LaunchPos_k__BackingField).x = UVar2.x;
			(this._LaunchPos_k__BackingField).y = UVar2.y;
			(this._LaunchPos_k__BackingField).z = UVar2.z;
			this._HasLaunch_k__BackingField = true;
		}
		return;
	}

	public void SetRemote(Basketball.BallState state)
	{
		bool bVar1;
		SunsetCourt_VRHand_o **ppSVar2;
		SunsetCourt_VRHand_o *x;
		undefined8 unaff_x30;

		ppSVar2 = &this._Hand_k__BackingField;
		x = *ppSVar2;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			*ppSVar2 = 0x0;
			unaff_x30 = 0x29e1e54;
			register0x00000008 = (BADSPACEBASE *)&stack0xffffffffffffffd0;
		code_r0x02614f88:
			if (iRam00000000065d2fc8 != 0) {
				*(undefined8 *)((long)register0x00000008 + -0x10) = unaff_x30;
				func_0x027089a0(1L << ((ulong)ppSVar2 >> 0xc & 0x3f), ((ulong)ppSVar2 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
			}
			return;
		}
		if (this.rb == null) goto LAB_029e1f0c;
		bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.rb);
		if (!bVar1) {
			if (this.rb == null) goto LAB_029e1f0c;
			UnityEngine_Rigidbody.set_linearVelocity(this.rb,*UnityEngine_Vector3_TypeInfo.interfaceOffsets);
			if (this.rb == null) goto LAB_029e1f0c;
			UnityEngine_Rigidbody.set_angularVelocity(this.rb,*UnityEngine_Vector3_TypeInfo.interfaceOffsets);
		}
		if (this.rb != null) {
			UnityEngine_Rigidbody.set_isKinematic(this.rb,true);
			if (this.rb != null) {
				UnityEngine_Rigidbody.set_interpolation(this.rb,0);
				ppSVar2 = &this._TargetHand_k__BackingField;
				*ppSVar2 = 0x0;
				this._State_k__BackingField = state;
				goto code_r0x02614f88;
			}
		}
		LAB_029e1f0c:
		ThrowNullReferenceException();
	}

	public void TakeOver(Vector3 velocity, Vector3 angularVelocity, Basketball.BallState state) { /* the decompiler could not read this method */ }

	public void ClearRim(HoopRim rim, float seconds)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		uint uVar4;
		UnityEngine_Transform_o *__this_00;
		System_Collections_IEnumerator_o *routine;
		MethodInfo *method_00;
		long lVar5;
		UnityEngine_Collider_array *pUVar6;
		System_Collections_Generic_List_Collider__o *off;
		UnityEngine_Object_o *x;
		ulong uVar7;
		float fVar8;
		UnityEngine_Vector3_o position;
		System___Canon_o *pSStack_88;

		pSStack_88 = 0x0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Equality(rim,null);
		if ((!bVar3) && (bVar3 = UnityEngine_Object.op_Equality(this.col,null), !bVar3)) {
			if ((rim == null) || (__this_00 = UnityEngine_Component.get_transform(rim), __this_00 == null)) {
		LAB_029e2300:
				ThrowNullReferenceException();
			}
			position = UnityEngine_Transform.get_position(__this_00);
			fVar8 = rim.radius;
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pUVar6 = *(UnityEngine_Collider_array **) &SunsetCourt_Basketball_TypeInfo.interfaceOffsets[2].offset;
			if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Physics_TypeInfo);
			}
			uVar4 = UnityEngine_Physics.OverlapSphereNonAlloc(position,fVar8 + 0.2,pUVar6,-1,1);
			if (0 < (int)uVar4) {
				uVar7 = 0;
				off = 0x0;
				do {
					lVar5 = *(long *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets[2].offset;
					if (lVar5 == 0) goto LAB_029e2300;
					if (*(uint *)(lVar5 + 0x18) <= uVar7) {
		LAB_029e2304:
						ThrowIndexOutOfRangeException();
					}
					method_00 = 0x0;
					x = *(UnityEngine_Object_o **)(lVar5 + uVar7 * 8 + 0x20);
					bVar3 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar3) {
						method_00 = 0x0;
						bVar3 = UnityEngine_Object.op_Equality(x,this.col);
						if (!bVar3) {
							if (x == null) goto LAB_029e2300;
							method_00 = Method_UnityEngine_Component_TryGetComponent<BallSurface>__;
							bVar3 = UnityEngine_Component.TryGetComponent<__Canon>(x,&pSStack_88,  Method_UnityEngine_Component_TryGetComponent<BallSurface>__);
							if (bVar3) {
								if (pSStack_88 == null) goto LAB_029e2300;
								if (*(int *)&pSStack_88[1].monitor == 2) {
									method_00 = 0x1;
									UnityEngine_Physics.IgnoreCollision(this.col,x,true);
									if (off == null) {
										off =  func_0x02615454(System_Collections_Generic_List<Collider>_TypeInfo);
										System_Collections_Generic_List<__Canon>.ctor(off,  Method_System_Collections_Generic_List<Collider>__ctor__);
										if (off == null) goto LAB_029e2300;
									}
									pMVar2 = Method_System_Collections_Generic_List<Collider>_Add__;
									pUVar6 = off._items;
									off._version = off._version + 1;
									if (pUVar6 == null) goto LAB_029e2300;
									uVar1 = off._size;
									if (uVar1 < (uint)pUVar6.Length) {
										off._size = uVar1 + 1;
										if ((uint)pUVar6.Length <= uVar1) goto LAB_029e2304;
										pUVar6[(int)uVar1] = x;
										func_0x02614f88(pUVar6.m_Items + (int)uVar1,x);
									}
									else {
										method_00 = *(MethodInfo **)(*(long *)(pMVar2 + 0x38) + 0x58);
										System_Collections_Generic_List<__Canon>.AddWithResize(off,x, method_00);
									}
								}
							}
						}
					}
					uVar7 = uVar7 + 1;
				} while (uVar4 != uVar7);
				if (off != null) {
					routine = SunsetCourt_Basketball.RestoreRim(this,off,seconds,method_00);
					UnityEngine_MonoBehaviour.StartCoroutine(this,routine);
				}
			}
		}
		return;
	}

	[IteratorStateMachine(typeof(Basketball.<RestoreRim>d__109))]
	private IEnumerator RestoreRim(List<Collider> off, float seconds)
	{
		SunsetCourt_Basketball__RestoreRim_d__109_o *__this_00;

		__this_00 =  func_0x02615454(SunsetCourt_Basketball_<RestoreRim>d__109_TypeInfo);
		SunsetCourt_Basketball_<RestoreRim>d__109.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x02614f88(&__this_00.__4__this,this);
			__this_00.off = off;
			func_0x02614f88(&__this_00.off,off);
			__this_00.seconds = seconds;
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	public void Release(Vector3 velocity, Vector3 angularVelocity, Basketball.BallState newState, VRHand from, VRHand target)
	{
		int iVar1;
		UnityEngine_Rigidbody_o *pUVar2;
		long lVar3;
		float fVar4;

		this._Hand_k__BackingField = 0x0;
		func_0x02614f88(&this._Hand_k__BackingField,0);
		iVar1 = 0;
		if (newState != 2) {
			iVar1 = newState;
		}
		this._LastHand_k__BackingField = from;
		this._State_k__BackingField = iVar1;
		func_0x02614f88(&this._LastHand_k__BackingField,from);
		this._TargetHand_k__BackingField = target;
		func_0x02614f88(&this._TargetHand_k__BackingField,target);
		this._Bounced_k__BackingField = false;
		this._Bounces_k__BackingField = 0;
		fVar4 = UnityEngine_Time.get_time();
		this._ReleasedAt_k__BackingField = fVar4;
		if (this.rb != null) {
			UnityEngine_Rigidbody.set_isKinematic(this.rb,false);
			if (this.rb != null) {
				UnityEngine_Rigidbody.set_interpolation(this.rb,1);
				if (this.rb != null) {
					UnityEngine_Rigidbody.set_linearVelocity(this.rb,velocity);
					pUVar2 = this.rb;
					if (pUVar2 != null) {
						if (pUVar2 == null) {
							ThrowNullReferenceException(0,0);
						}
						lVar3 = pUVar2.m_CachedPtr;
						if (lVar3 == 0) {
							FUN_05931ee8(pUVar2,0);
						}
						if (pcRam00000000063bc4a0 == (code *)0x0) {
							pcRam00000000063bc4a0 = (code *)func_0x02614fa0(&UNK_011b1d3f /* constant table: int[] {1953066581, 1735279993, 778399337, 1768384850} */);
						}
						(*pcRam00000000063bc4a0)(lVar3,&stack0xffffffffffffffd4);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static float DribbleSpeedFor(float drop, float e, float damping)
	{
		bool bVar1;
		float fVar2;
		SunsetCourt_Basketball_c *extraout_x0;
		SunsetCourt_Basketball_c *method_00;
		SunsetCourt_Basketball_c *extraout_x0_00;
		int iVar3;
		float fVar4;
		float fVar5;
		float e_00;
		float fVar6;
		float push;
		UnityEngine_Vector3_o UVar7;

		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UVar7 = UnityEngine_Physics.get_gravity();
		fVar5 = 0.0;
		bVar1 = false;
		iVar3 = 0x16;
		method_00 = extraout_x0;
		fVar6 = 16.0;
		e_00 = 0.05;
		if (0.05 <= e) {
			fVar6 = 16.0;
			e_00 = e;
		}
		do {
			if (!bVar1) {
				method_00 = SunsetCourt_Basketball_TypeInfo;
				if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
					method_00 = func_0x02615088();
				}
				bVar1 = true;
			}
			push = (fVar6 + fVar5) * 0.5;
			fVar4 = SunsetCourt_Basketball.DribbleReturn(push,drop,e_00,damping,0.0,-UVar7.y,method_00);
			fVar2 = push;
			if (drop <= fVar4) {
				fVar2 = fVar5;
				fVar6 = push;
			}
			fVar5 = fVar2;
			iVar3 = iVar3 + -1;
			method_00 = extraout_x0_00;
		} while (iVar3 != 0);
		return fVar6;
	}

	public static float DribbleSpeedFor(float drop, float e, float damping, float quad)
	{
		bool bVar1;
		float fVar2;
		SunsetCourt_Basketball_c *extraout_x0;
		SunsetCourt_Basketball_c *method_00;
		SunsetCourt_Basketball_c *extraout_x0_00;
		int iVar3;
		float fVar4;
		float fVar5;
		float e_00;
		float fVar6;
		float push;
		UnityEngine_Vector3_o UVar7;

		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UVar7 = UnityEngine_Physics.get_gravity();
		fVar5 = 0.0;
		bVar1 = false;
		iVar3 = 0x16;
		method_00 = extraout_x0;
		fVar6 = 16.0;
		e_00 = 0.05;
		if (0.05 <= e) {
			fVar6 = 16.0;
			e_00 = e;
		}
		do {
			if (!bVar1) {
				method_00 = SunsetCourt_Basketball_TypeInfo;
				if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
					method_00 = func_0x02615088();
				}
				bVar1 = true;
			}
			push = (fVar6 + fVar5) * 0.5;
			fVar4 = SunsetCourt_Basketball.DribbleReturn(push,drop,e_00,damping,quad,-UVar7.y,method_00);
			fVar2 = push;
			if (drop <= fVar4) {
				fVar2 = fVar5;
				fVar6 = push;
			}
			fVar5 = fVar2;
			iVar3 = iVar3 + -1;
			method_00 = extraout_x0_00;
		} while (iVar3 != 0);
		return fVar6;
	}

	public static float DribbleSpeedTo(float drop, float rise, float e, float damping, float quad)
	{
		bool bVar1;
		float fVar2;
		SunsetCourt_Basketball_c *extraout_x0;
		SunsetCourt_Basketball_c *method_00;
		SunsetCourt_Basketball_c *extraout_x0_00;
		int iVar3;
		float fVar4;
		float fVar5;
		float e_00;
		float fVar6;
		float push;
		UnityEngine_Vector3_o UVar7;

		if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UVar7 = UnityEngine_Physics.get_gravity();
		fVar5 = 0.0;
		bVar1 = false;
		iVar3 = 0x16;
		method_00 = extraout_x0;
		fVar6 = 16.0;
		e_00 = 0.05;
		if (0.05 <= e) {
			fVar6 = 16.0;
			e_00 = e;
		}
		do {
			if (!bVar1) {
				method_00 = SunsetCourt_Basketball_TypeInfo;
				if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
					method_00 = func_0x02615088();
				}
				bVar1 = true;
			}
			push = (fVar6 + fVar5) * 0.5;
			fVar4 = SunsetCourt_Basketball.DribbleReturn(push,drop,e_00,damping,quad,-UVar7.y,method_00);
			fVar2 = push;
			if (rise <= fVar4) {
				fVar2 = fVar5;
				fVar6 = push;
			}
			fVar5 = fVar2;
			iVar3 = iVar3 + -1;
			method_00 = extraout_x0_00;
		} while (iVar3 != 0);
		return fVar6;
	}

	public float DribbleSpeed(float drop)
	{
		bool bVar1;
		SunsetCourt_Basketball_c *extraout_x0;
		SunsetCourt_Basketball_c *method_00;
		SunsetCourt_Basketball_c *extraout_x0_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		UnityEngine_Object_o *x;
		int iVar2;
		float fVar3;
		float damping;
		float quad;
		float fVar4;
		float fVar5;
		float e;
		float fVar6;
		float push;
		UnityEngine_Vector3_o UVar7;

		fVar5 = this._Restitution_k__BackingField;
		x = this.rb;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		damping = 0.0;
		method_01 = extraout_x1_00;
		if (bVar1) {
			damping = UnityEngine_Rigidbody.get_linearDamping(this.rb);
			method_01 = extraout_x1_01;
		}
		quad = SunsetCourt_Basketball.get_QuadDrag(this,method_01);
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UVar7 = UnityEngine_Physics.get_gravity();
		fVar4 = 0.0;
		bVar1 = false;
		iVar2 = 0x16;
		method_00 = extraout_x0;
		fVar6 = 16.0;
		e = 0.05;
		if (0.05 <= fVar5) {
			fVar6 = 16.0;
			e = fVar5;
		}
		do {
			if (!bVar1) {
				method_00 = SunsetCourt_Basketball_TypeInfo;
				if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
					method_00 = func_0x02615088();
				}
				bVar1 = true;
			}
			push = (fVar6 + fVar4) * 0.5;
			fVar3 = SunsetCourt_Basketball.DribbleReturn(push,drop,e,damping,quad,-UVar7.y,method_00);
			fVar5 = push;
			if (drop <= fVar3) {
				fVar5 = fVar4;
				fVar6 = push;
			}
			fVar4 = fVar5;
			iVar2 = iVar2 + -1;
			method_00 = extraout_x0_00;
		} while (iVar2 != 0);
		return fVar6;
	}

	public float DribbleSpeed(float drop, float rise)
	{
		bool bVar1;
		SunsetCourt_Basketball_c *extraout_x0;
		SunsetCourt_Basketball_c *method_00;
		SunsetCourt_Basketball_c *extraout_x0_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		UnityEngine_Object_o *x;
		int iVar2;
		float fVar3;
		float damping;
		float quad;
		float fVar4;
		float fVar5;
		float e;
		float fVar6;
		float push;
		UnityEngine_Vector3_o UVar7;

		fVar5 = this._Restitution_k__BackingField;
		x = this.rb;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		damping = 0.0;
		method_01 = extraout_x1_00;
		if (bVar1) {
			damping = UnityEngine_Rigidbody.get_linearDamping(this.rb);
			method_01 = extraout_x1_01;
		}
		quad = SunsetCourt_Basketball.get_QuadDrag(this,method_01);
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UVar7 = UnityEngine_Physics.get_gravity();
		fVar4 = 0.0;
		bVar1 = false;
		iVar2 = 0x16;
		method_00 = extraout_x0;
		fVar6 = 16.0;
		e = 0.05;
		if (0.05 <= fVar5) {
			fVar6 = 16.0;
			e = fVar5;
		}
		do {
			if (!bVar1) {
				method_00 = SunsetCourt_Basketball_TypeInfo;
				if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
					method_00 = func_0x02615088();
				}
				bVar1 = true;
			}
			push = (fVar6 + fVar4) * 0.5;
			fVar3 = SunsetCourt_Basketball.DribbleReturn(push,drop,e,damping,quad,-UVar7.y,method_00);
			fVar5 = push;
			if (rise <= fVar3) {
				fVar5 = fVar4;
				fVar6 = push;
			}
			fVar4 = fVar5;
			iVar2 = iVar2 + -1;
			method_00 = extraout_x0_00;
		} while (iVar2 != 0);
		return fVar6;
	}

	public float get_QuadDrag()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		UnityEngine_Object_o *x;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;

		fVar3 = this.dragCoefficient;
		fVar2 = 0.0;
		if (0.0 < fVar3) {
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_Basketball_TypeInfo,method);
				method = extraout_x1_00;
			}
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_Basketball_TypeInfo,method);
				fVar4 = *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType;
				method = extraout_x1_02;
			}
			else {
				fVar4 = *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType;
			}
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_Basketball_TypeInfo,method);
			}
			x = this.rb;
			fVar5 = *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			fVar6 = 0.6;
			if (bVar1) {
				fVar6 = UnityEngine_Rigidbody.get_mass(this.rb);
			}
			fVar2 = 0.05;
			if (0.05 <= fVar6) {
				fVar2 = fVar6;
			}
			fVar2 = (fVar3 * 0.6 * 3.1415927 * fVar4 * fVar5) / fVar2;
		}
		return fVar2;
	}

	private static float DribbleReturn(float push, float drop, float e, float damping, float quad, float g)
	{
		uint uVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;

		fVar2 = UnityEngine_Time.get_fixedDeltaTime();
		if (fVar2 <= 0.0) {
			fVar2 = 0.013888889;
		}
		else {
			fVar2 = UnityEngine_Time.get_fixedDeltaTime();
		}
		fVar5 = -push;
		fVar3 = 1.0 - fVar2 * damping;
		fVar4 = 0.0;
		if (0.0 <= fVar3) {
			fVar4 = fVar3;
		}
		if (0.0 < drop) {
			uVar1 = 0;
			do {
				fVar5 = fVar4 * ((fVar5 - fVar2 * g) + fVar2 * fVar5 * fVar5 * quad);
				drop = drop + fVar2 * fVar5;
				if (0x7ce < uVar1) break;
				uVar1 = uVar1 + 1;
			} while (0.0 < drop);
		}
		fVar3 = -(fVar5 * e);
		if (0.0 < fVar3) {
			uVar1 = 0;
			do {
				fVar3 = fVar4 * ((fVar3 - fVar2 * g) - fVar2 * fVar3 * fVar3 * quad);
				drop = drop + fVar2 * fVar3;
				if (0x7ce < uVar1) {
					return drop;
				}
				uVar1 = uVar1 + 1;
			} while (0.0 < fVar3);
		}
		return drop;
	}

	public static Vector3 ShotSpin(Vector3 velocity)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		Il2CppClass *pIVar4;
		float fVar5;
		undefined8 uVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;

		fVar5 = velocity.z;
		fVar3 = velocity.y;
		fVar1 = velocity.x;
		fVar9 = fVar1 * fVar1 + fVar5 * fVar5;
		if ((fVar9 <= 0.04) || (fVar3 <= 0.0)) {
			fVar3 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
			uVar6 = *(undefined8 *) ((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType + 4);
		}
		else {
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar8 = SQRT(fVar5 * fVar5 + fVar1 * fVar1 + fVar3 * fVar3);
			fVar2 = fVar3 / fVar8 + 0.3;
			fVar3 = 0.0;
			if ((0.0 <= fVar2) && (fVar3 = fVar2, 1.0 < fVar2)) {
				fVar3 = 1.0;
			}
			uVar6 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
			fVar2 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar9 = SQRT(fVar9);
			if (fVar9 <= 1e-05) {
				pIVar4 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
				fVar5 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
			}
			else {
				fVar5 = fVar5 / fVar9;
				pIVar4 = CONCAT44(0.0 / fVar9,fVar1 / fVar9);
			}
			fVar1 = (float)uVar6;
			fVar9 = (float)((ulong)pIVar4 >> 0x20);
			fVar7 = (float)((ulong)uVar6 >> 0x20);
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar8 = (float)NEON_fminnm(fVar8 * 1.6,0x41600000);
			fVar8 = fVar8 * fVar3 * 1.6;
			fVar3 = fVar8 * -(fVar5 * fVar7 - fVar2 * fVar9);
			uVar6 = CONCAT44(-(fVar1 * fVar9 - fVar7 * SUB84(pIVar4,0)) * fVar8, -(fVar2 * SUB84(pIVar4,0) - fVar1 * fVar5) * fVar8);
		}
		UVar10.y = (undefined4)uVar6;
		UVar10.x = fVar3;
		UVar10.z = (float)((ulong)uVar6 >> 0x20);
		return UVar10;
	}

	public float SolveShotSpeed(Vector3 from, Vector3 target, float elevationRad)
	{
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		int iVar1;
		float fVar4;
		float d;
		undefined8 uVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o v;
		UnityEngine_Vector3_o v_00;
		UnityEngine_Vector3_o fwd;
		UnityEngine_Vector3_o fwd_00;
		float fStack_18;
		float fStack_14;
		float fVar2;
		float fVar3;

		fVar6 = target.x - from.x;
		fVar9 = target.z - from.z;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Math_TypeInfo,method);
		}
		d = SQRT(fVar6 * fVar6 + fVar9 * fVar9);
		fVar10 = -1.0;
		if (0.01 <= d) {
			fVar9 = fVar9 / d;
			fVar11 = target.y - from.y;
			fVar6 = fVar6 / d;
			fVar4 = 0.0 / d;
			fwd.y = fVar4;
			fwd.x = fVar6;
			func_0x05c33a10(elevationRad,&fStack_14,&fStack_18);
			fVar13 = 25.0;
			uVar5 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
			fVar7 = fVar6 * fStack_18 + (float)uVar5 * fStack_14;
			fVar8 = fVar4 * fStack_18 + (float)((ulong)uVar5 >> 0x20) * fStack_14;
			uVar5 = NEON_fmov(0x41c80000,4);
			fVar12 = fStack_18 * fVar9 + fStack_14 * *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType;
			v.x = fVar7 * (float)uVar5;
			v.z = fVar12 * 25.0;
			v.y = fVar8 * (float)((ulong)uVar5 >> 0x20);
			fwd.z = fVar9;
			fVar2 = SunsetCourt_Basketball.HeightAt(this,v,d,fwd,method_00);
			fVar10 = -1.0;
			if (fVar11 <= fVar2) {
				fVar10 = 1.0;
				iVar1 = 0x16;
				method_01 = extraout_x1_00;
				do {
					fVar14 = (fVar13 + fVar10) * 0.5;
					v_00.x = fVar7 * fVar14;
					v_00.y = fVar8 * fVar14;
					v_00.z = fVar12 * fVar14;
					fwd_00.y = fVar4;
					fwd_00.x = fVar6;
					fwd_00.z = fVar9;
					fVar3 = SunsetCourt_Basketball.HeightAt(this,v_00,d,fwd_00,method_01);
					fVar2 = fVar14;
					if (fVar11 <= fVar3) {
						fVar2 = fVar10;
						fVar13 = fVar14;
					}
					fVar10 = fVar2;
					iVar1 = iVar1 + -1;
					method_01 = extraout_x1_01;
				} while (iVar1 != 0);
				fVar10 = (fVar13 + fVar10) * 0.5;
			}
		}
		return fVar10;
	}

	private float HeightAt(Vector3 v, float d, Vector3 fwd)
	{
		bool bVar1;
		SunsetCourt_GameFeel_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;
		UnityEngine_Object_o *x;
		int iVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o UVar21;

		fVar16 = v.z;
		fVar15 = v.y;
		fVar17 = v.x;
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_Basketball_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_Basketball_TypeInfo,method);
			fVar12 = *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType;
			method = extraout_x1_02;
		}
		else {
			fVar12 = *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType;
		}
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_Basketball_TypeInfo,method);
		}
		fVar13 = *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType;
		fVar5 = UnityEngine_Time.get_fixedDeltaTime();
		x = this.rb;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.rb == null) goto LAB_029e32b8;
			fVar6 = UnityEngine_Rigidbody.get_mass(this.rb);
		}
		else {
			fVar6 = 0.62;
		}
		fVar7 = 0.01;
		if (0.01 <= fVar6) {
			fVar7 = fVar6;
		}
		pSVar2 = SunsetCourt_GameFeel.get_I();
		bVar1 = UnityEngine_Object.op_Inequality(pSVar2,null);
		pSVar2 = (ulong)bVar1;
		fVar6 = 0.0;
		if (bVar1) {
			pSVar2 = SunsetCourt_GameFeel.get_I();
			if (pSVar2 == null) {
		LAB_029e32b8:
				ThrowNullReferenceException();
			}
			fVar6 = pSVar2.ballLinearDrag;
		}
		fVar13 = fVar12 * 3.1415927 * fVar13;
		UVar20 = SunsetCourt_Basketball.ShotSpin(v,pSVar2);
		pIVar3 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
		fVar14 = *(float *)&pIVar3.interfaceType;
		fVar12 = *(float *)((long)&pIVar3.interfaceType + 4);
		fVar18 = (float)pIVar3.offset;
		if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar7 = 1.0 / fVar7;
		UVar21 = UnityEngine_Physics.get_gravity();
		iVar4 = 699;
		fVar8 = 1.0 - fVar5 * fVar6;
		fVar9 = 0.0;
		if (0.0 <= fVar8) {
			fVar9 = fVar8;
		}
		if (fVar6 <= 0.0) {
			fVar9 = 1.0;
		}
		while( true ) {
			fVar6 = this.dragCoefficient;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar11 = UVar20.z * fVar15;
			fVar10 = UVar20.x * fVar15;
			fVar19 = UVar20.y * fVar17;
			fVar6 = SQRT(fVar16 * fVar16 + fVar15 * fVar15 + fVar17 * fVar17) * fVar13 * fVar6 * -0.6;
			fVar8 = fVar13 * 0.6 * *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType * this.magnus * 0.625;
			fVar15 = (fVar15 + fVar5 * (UVar21.y + fVar7 * (fVar15 * fVar6 + (UVar20.z * fVar17 - UVar20.x * fVar16) * fVar8))) * fVar9;
			fVar17 = (fVar17 + fVar5 * (UVar21.x + fVar7 * (fVar17 * fVar6 + (UVar20.y * fVar16 - fVar11) * fVar8))) * fVar9;
			fVar16 = (fVar16 + fVar5 * (UVar21.z + fVar7 * (fVar16 * fVar6 + (fVar10 - fVar19) * fVar8))) * fVar9;
			fVar10 = fVar14 + fVar5 * fVar17;
			fVar8 = fVar12 + fVar5 * fVar15;
			fVar11 = fVar18 + fVar5 * fVar16;
			fVar6 = fwd.z * fVar11 + fwd.y * fVar8 + fwd.x * fVar10;
			if (d <= fVar6) break;
			bVar1 = iVar4 == 0;
			fVar12 = fVar8;
			fVar14 = fVar10;
			fVar18 = fVar11;
			iVar4 = iVar4 + -1;
			if (fVar8 < -30.0 || bVar1) {
				return -INFINITY;
			}
		}
		fVar17 = fwd.z * fVar18 + fwd.y * fVar12 + fwd.x * fVar14;
		fVar6 = fVar6 - fVar17;
		if (fVar6 <= 1e-05) {
			fVar6 = 1e-05;
		}
		fVar6 = (d - fVar17) / fVar6;
		fVar17 = 0.0;
		if ((0.0 <= fVar6) && (fVar17 = fVar6, 1.0 < fVar6)) {
			fVar17 = 1.0;
		}
		return fVar12 + (fVar8 - fVar12) * fVar17;
	}

	private void FixedUpdate()
	{
		bool bVar1;
		UnityEngine_Rigidbody_o *__this_00;
		MethodInfo *method_00;
		SunsetCourt_VRHand_o *__this_01;
		float fVar2;
		UnityEngine_Vector3_o UVar3;
		UnityEngine_Vector3_o UVar4;
		ulong uStack_40;
		float fStack_38;

		fStack_38 = 0.0;
		uStack_40 = 0;
		if (this.rb != null) {
			bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.rb);
			if (bVar1) {
				return;
			}
			if (this.rb != null) {
				UVar3 = UnityEngine_Rigidbody.get_linearVelocity(this.rb);
				__this_00 = this.rb;
				this.preHitVy = UVar3.y;
				(this.preV).x = UVar3.x;
				(this.preV).y = UVar3.y;
				(this.preV).z = UVar3.z;
				if (__this_00 != null) {
					UVar4 = UnityEngine_Rigidbody.get_angularVelocity(__this_00);
					(this.preW).x = UVar4.x;
					(this.preW).y = UVar4.y;
					(this.preW).z = UVar4.z;
					SunsetCourt_Basketball.AirAndRim(this,UVar3,method_00);
					if (this._State_k__BackingField != 1) {
						return;
					}
					__this_01 = this._TargetHand_k__BackingField;
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
					if (bVar1) {
						if (__this_01 == null) goto LAB_029e3480;
						UVar3 = SunsetCourt_VRHand.get_PalmPoint(__this_01);
						if (this.rb == null) goto LAB_029e3480;
						UVar4 = UnityEngine_Rigidbody.get_position(this.rb);
						fVar2 = UVar3.x - UVar4.x;
						fStack_38 = UVar3.z - UVar4.z;
					}
					else {
						fVar2 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
						fStack_38 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
					}
					uStack_40 = (ulong)(uint)fVar2;
					bVar1 = UnityEngine_Object.op_Equality(__this_01,null);
					if (!bVar1) {
						if (__this_01 == null) goto LAB_029e3480;
						bVar1 = UnityEngine_Behaviour.get_isActiveAndEnabled(__this_01);
						if ((((bVar1) && (this._Bounces_k__BackingField < 2)) && (fVar2 = UnityEngine_Time.get_time(), fVar2 - this._ReleasedAt_k__BackingField <= 1.6)) && (fVar2 = (float)func_0x02822268(&uStack_40,0), fVar2 <= 1.6)) {
							return;
						}
					}
					this._State_k__BackingField = 0;
					return;
				}
			}
		}
		LAB_029e3480:
		ThrowNullReferenceException();
	}

	private void AirAndRim(Vector3 v)
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		SunsetCourt_GameFeel_o *pSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *in_x2;
		long lVar5;
		UnityEngine_Rigidbody_o *pUVar6;
		undefined4 uVar7;
		undefined8 uVar8;
		undefined4 uVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o force;
		UnityEngine_Vector3_o force_00;
		UnityEngine_Vector3_o force_01;

		fVar11 = v.z;
		fVar10 = v.y;
		fVar12 = v.x;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method = extraout_x1_01;
		}
		fVar13 = SQRT(fVar11 * fVar11 + fVar12 * fVar12 + fVar10 * fVar10);
		if ((0.05 < fVar13) && ((0.0 < this.dragCoefficient || (0.0 < this.magnus)))) {
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				method = extraout_x1_02;
			}
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				fVar14 = *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType;
			}
			else {
				fVar14 = *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType;
			}
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (this.rb == null) goto LAB_029e3704;
			in_x2 = 0x0;
			fVar14 = fVar14 * 3.1415927 * *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType;
			fVar13 = fVar13 * fVar14 * this.dragCoefficient * -0.6;
			UVar16.z = fVar11 * fVar13;
			UVar16.y = fVar10 * fVar13;
			UVar16.x = fVar12 * fVar13;
			UnityEngine_Rigidbody.AddForce(this.rb,UVar16,0);
			if (0.0 < this.magnus) {
				pUVar6 = this.rb;
				if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (this.rb == null) {
		LAB_029e3704:
					ThrowNullReferenceException();
				}
				fVar13 = this.magnus;
				fVar15 = *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType;
				UVar16 = UnityEngine_Rigidbody.get_angularVelocity(this.rb);
				if (pUVar6 == null) goto LAB_029e3704;
				in_x2 = 0x0;
				fVar13 = fVar13 * fVar14 * 0.6 * fVar15 * 0.625;
				force.z = fVar13 * (fVar10 * UVar16.x - fVar12 * UVar16.y);
				force.y = fVar13 * (fVar12 * UVar16.z - fVar11 * UVar16.x);
				force.x = fVar13 * (fVar11 * UVar16.y - fVar10 * UVar16.z);
				UnityEngine_Rigidbody.AddForce(pUVar6,force,0);
			}
		}
		if (this.rb == null) {
		LAB_029e3a90:
			ThrowNullReferenceException();
		}
		UVar16 = UnityEngine_Rigidbody.get_position(this.rb);
		bVar3 = SunsetCourt_Basketball.RimNear(this,UVar16,&stack0xffffffffffffffa0,in_x2);
		if (bVar3) {
			if (this.rb == null) goto LAB_029e3a90;
			UVar16 = UnityEngine_Rigidbody.get_position(this.rb);
			fVar12 = UVar16.y - 0.0;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (-0.02 <= fVar12) {
				if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (fVar12 <= *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType + 0.08) {
					fVar13 = UVar16.x - 0.0;
					fVar11 = UVar16.z - 0.0;
					fVar10 = SQRT(fVar13 * fVar13 + fVar11 * fVar11);
					uVar7 = 0;
					fVar12 = this.RingR + 0.04;
					bVar3 = false;
					bVar1 = false;
					bVar2 = false;
					if (0.0001 <= fVar10) {
						bVar3 = false;
						bVar1 = false;
						bVar2 = true;
						if (!NAN(fVar10) && !NAN(fVar12)) {
							bVar3 = fVar10 < fVar12;
							bVar1 = fVar10 == fVar12;
							bVar2 = false;
						}
					}
					if (bVar1 || bVar3 != bVar2) {
						pSVar4 = SunsetCourt_GameFeel.get_I();
						if (pSVar4 != null) {
							fVar12 = pSVar4.rimHelp;
							uVar9 = 0;
							if ((0.0 < fVar12) && (fVar10 <= this.RingR + 0.01)) {
								if (this.rb == null) goto LAB_029e3a90;
								UVar16 = UnityEngine_Rigidbody.get_linearVelocity(this.rb);
								if (UVar16.z * UVar16.z + UVar16.x * UVar16.x + UVar16.y * UVar16.y < 6.25) {
									if (this.rb == null) goto LAB_029e3a90;
									uVar8 = NEON_fmov(0x3fc00000,4);
									force_00.x = (-fVar13 / fVar10) * (float)uVar8 * fVar12;
									force_00.z = (fVar11 / fVar10) * -1.5 * fVar12;
									force_00.y = (-0.0 / fVar10) * (float)((ulong)uVar8 >> 0x20) * fVar12;
									uVar9 = 0;
									UnityEngine_Rigidbody.AddForce(this.rb,force_00,5);
								}
							}
							if (this.rb != null) {
								UVar16 = UnityEngine_Rigidbody.get_linearVelocity(this.rb);
								if (0.0225 < UVar16.z * UVar16.z + UVar16.x * UVar16.x + UVar16.y * UVar16.y) {
									return;
								}
								fVar12 = fVar10 - (this.RingR + 0.008);
								if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
									uVar7 = 0;
									func_0x02615088();
								}
								UVar16 = UnityEngine_Physics.get_gravity();
								fVar14 = (float)func_0x0283ba84(UVar16.x,CONCAT44(uVar7,UVar16.y), CONCAT44(uVar9,UVar16.z),0);
								fVar15 = fVar12 / (fVar14 + 0.008);
								fVar14 = -1.0;
								if ((-1.0 <= fVar15) && (fVar14 = fVar15, 1.0 < fVar15)) {
									fVar14 = 1.0;
								}
								fVar14 = -(UVar16.y * fVar14);
								if ((ABS(fVar14) < 0.3) && (fVar14 = 0.3, fVar12 < 0.0)) {
									fVar14 = -0.3;
								}
								if (this.rb != null) {
									force_01.z = (fVar11 / fVar10) * fVar14;
									force_01.y = (0.0 / fVar10) * fVar14;
									force_01.x = (fVar13 / fVar10) * fVar14;
									UnityEngine_Rigidbody.AddForce(this.rb,force_01,5);
									pUVar6 = this.rb;
									if (pUVar6 != null) {
										if (pUVar6 == null) {
											ThrowNullReferenceException(0,0);
										}
										lVar5 = pUVar6.m_CachedPtr;
										if (lVar5 != 0) {
											if (pcRam00000000063bc588 == (code *)0x0) {
												pcRam00000000063bc588 = (code *)func_0x02614fa0(&UNK_011713d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768384850} */);
											}
											(*pcRam00000000063bc588)(lVar5);
											return;
										}
										FUN_05931ee8(pUVar6,0);
									}
								}
							}
						}
						goto LAB_029e3a90;
					}
				}
			}
		}
		return;
	}

	private bool RimNear(Vector3 p, out Vector3 centre)
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		JapanCourt_HoopRim_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Object_o *x;
		Il2CppClass *__this_02;
		int index;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;

		fVar7 = p.z;
		fVar6 = p.y;
		fVar4 = p.x;
		fVar10 = this.rimAskedAt;
		fVar5 = UnityEngine_Time.get_fixedTime();
		if (fVar10 == fVar5) {
			bVar1 = false;
		LAB_029e3b0c:
			fVar5 = fVar4 - (this.rimAskedP).x;
			fVar10 = fVar6 - (this.rimAskedP).y;
			fVar8 = fVar7 - (this.rimAskedP).z;
			if (fVar5 * fVar5 + fVar10 * fVar10 + fVar8 * fVar8 < 1e-08) {
				fVar4 = (this.rimAnswerC).x;
				fVar6 = (this.rimAnswerC).y;
				centre.z = (this.rimAnswerC).z;
				centre.x = fVar4;
				centre.y = fVar6;
				return this.rimAnswer != false;
			}
		}
		else if (0.0 <= this.rimAskedAt) {
			x = this.rb;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (this.rb == null) goto LAB_029e3d24;
				bVar2 = UnityEngine_Rigidbody.IsSleeping(this.rb);
				bVar1 = true;
				if (bVar2) goto LAB_029e3b0c;
			}
			else {
				bVar1 = true;
			}
		}
		else {
			bVar1 = false;
		}
		centre.z = 0.0;
		centre.x = 0.0;
		centre.y = 0.0;
		if (*(int *)&JapanCourt_HoopRim_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		__this_02 = JapanCourt_HoopRim_TypeInfo.interfaceOffsets.interfaceType;
		if (__this_02 != null) {
			if (*(int *)&__this_02.namespaze < 1) {
				bVar2 = false;
			}
			else {
				fVar5 = 0.25;
				index = 0;
				bVar2 = false;
				do {
					__this_00 =  System_Collections_Generic_List<__Canon>.get_Item(__this_02,index, 0x0);
					if (!bVar1) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar1 = true;
					}
					bVar3 = UnityEngine_Object.op_Equality(__this_00,null);
					if (!bVar3) {
						if ((__this_00 == null) || (__this_01 = UnityEngine_Component.get_transform(__this_00), __this_01 == null)) goto LAB_029e3d24;
						UVar11 = UnityEngine_Transform.get_position(__this_01);
						fVar10 = fVar4 - UVar11.x;
						fVar8 = fVar6 - UVar11.y;
						fVar9 = fVar7 - UVar11.z;
						fVar10 = fVar9 * fVar9 + fVar10 * fVar10 + fVar8 * fVar8;
						if (fVar10 < fVar5) {
							centre.x = UVar11.x;
							centre.y = UVar11.y;
							centre.z = UVar11.z;
							fVar5 = JapanCourt_HoopRim.get_InnerRadius(__this_00);
							bVar2 = true;
							this.RingR = fVar5;
							fVar5 = fVar10;
						}
					}
					index = index + 1;
				} while (index < *(int *)&__this_02.namespaze);
			}
			fVar5 = UnityEngine_Time.get_fixedTime();
			this.rimAskedAt = fVar5;
			(this.rimAskedP).x = fVar4;
			(this.rimAskedP).y = fVar6;
			(this.rimAskedP).z = fVar7;
			this.rimAnswer = bVar2;
			fVar6 = centre.y;
			fVar4 = centre.z;
			(this.rimAnswerC).x = centre.x;
			(this.rimAnswerC).y = fVar6;
			(this.rimAnswerC).z = fVar4;
			return bVar2;
		}
		LAB_029e3d24:
		ThrowNullReferenceException();
	}

	private bool Bounce(Vector3 n, float e, float mu, bool rim, bool hoop = True)
	{
		UnityEngine_Vector3_o value;
		SunsetCourt_GameFeel_o *__this_00;
		MethodInfo *method_00;
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Vector3_o UStack_8c;
		UnityEngine_Vector3_o UStack_80;

		method_00 = (ulong)hoop;
		fVar3 = this.bouncedStep;
		UStack_80.z = 0.0;
		UStack_80.x = 0.0;
		UStack_80.y = 0.0;
		fVar1 = UnityEngine_Time.get_fixedTime();
		if (fVar3 == fVar1) {
			if (this.rb == null) goto LAB_029e3fa0;
			UVar5 = UnityEngine_Rigidbody.get_linearVelocity(this.rb);
			fVar4 = UVar5.z;
			fVar3 = UVar5.y;
			fVar1 = UVar5.x;
			UStack_80.x = fVar1;
			UStack_80.y = fVar3;
			UStack_80.z = fVar4;
			if (this.rb == null) goto LAB_029e3fa0;
			UVar5 = UnityEngine_Rigidbody.get_angularVelocity(this.rb);
			UStack_8c.z = UVar5.z;
			UStack_8c.y = UVar5.y;
			UStack_8c.x = UVar5.x;
		}
		else {
			fVar1 = (this.preV).x;
			fVar3 = (this.preV).y;
			fVar4 = (this.preV).z;
			if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			UVar5 = UnityEngine_Physics.get_gravity();
			fVar2 = UnityEngine_Time.get_fixedDeltaTime();
			UStack_8c.x = (this.preW).x;
			fVar1 = fVar1 + UVar5.x * fVar2;
			fVar3 = fVar3 + UVar5.y * fVar2;
			UStack_8c.z = (this.preW).z;
			fVar4 = fVar4 + UVar5.z * fVar2;
			UStack_8c.y = (this.preW).y;
			UStack_80.x = fVar1;
			UStack_80.y = fVar3;
			UStack_80.z = fVar4;
		}
		fVar1 = n.z * fVar4 + n.x * fVar1 + n.y * fVar3;
		if (fVar1 <= -0.05) {
			if (hoop) {
				__this_00 = SunsetCourt_GameFeel.get_I();
				if (__this_00 == null) goto LAB_029e3fa0;
				method_00 = 0x0;
				e = SunsetCourt_GameFeel.HoopBounce(__this_00,rim,e,-fVar1);
			}
			UVar5 = *UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			SunsetCourt_Basketball.ApplyImpact(&UStack_80,&UStack_8c,n,UVar5,e,mu,method_00);
			if (this.rb != null) {
				UVar5.y = UStack_80.y;
				UVar5.x = UStack_80.x;
				UVar5.z = UStack_80.z;
				UnityEngine_Rigidbody.set_linearVelocity(this.rb,UVar5);
				if (this.rb != null) {
					value.y = UStack_8c.y;
					value.x = UStack_8c.x;
					value.z = UStack_8c.z;
					UnityEngine_Rigidbody.set_angularVelocity(this.rb,value);
					fVar3 = UnityEngine_Time.get_fixedTime();
					this.bouncedStep = fVar3;
					goto LAB_029e3f74;
				}
			}
		LAB_029e3fa0:
			ThrowNullReferenceException();
		}
		LAB_029e3f74:
		return fVar1 <= -0.05;
	}

	public static bool ApplyImpact(ref Vector3 v, ref Vector3 w, Vector3 n, Vector3 surfaceVel, float e, float mu)
	{
		char cVar1;
		SunsetCourt_Basketball_c *method_00;
		float fVar2;
		float fVar3;
		undefined4 uVar4;
		float fVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		float fVar8;
		float fVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined8 uVar12;
		undefined4 uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar18;
		Il2CppClass *pIVar17;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;

		fVar23 = n.z;
		fVar21 = n.y;
		fVar5 = n.x;
		uVar7 = v.x;
		uVar10 = v.y;
		fVar16 = (float)uVar7 - surfaceVel.x;
		fVar18 = (float)uVar10 - surfaceVel.y;
		fVar22 = v.z - surfaceVel.z;
		fVar8 = fVar23 * fVar22 + fVar5 * fVar16 + fVar21 * fVar18;
		if (fVar8 < 0.0) {
			method_00 = SunsetCourt_Basketball_TypeInfo;
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			fVar2 = SunsetCourt_Basketball.get_InertiaK(method_00);
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar3 = *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType;
			fVar19 = -fVar23 * fVar3;
			fVar20 = -fVar5 * fVar3;
			fVar3 = fVar3 * -fVar21;
			uVar4 = w.y;
			uVar6 = w.z;
			uVar12 = NEON_rev64(CONCAT44(fVar3 * (float)uVar6,fVar19 * w.x),4);
			fVar14 = (fVar16 - fVar5 * fVar8) + (fVar19 * (float)uVar4 - (float)uVar12);
			fVar18 = (fVar18 - fVar21 * fVar8) + (fVar20 * (float)uVar6 - (float)((ulong)uVar12 >> 0x20));
			fVar22 = (fVar22 - fVar23 * fVar8) + (w.x * fVar3 - fVar20 * (float)uVar4);
			fVar16 = fVar23 * fVar22 + fVar5 * fVar14 + fVar21 * fVar18;
			fVar14 = fVar14 - fVar5 * fVar16;
			fVar18 = fVar18 - fVar21 * fVar16;
			fVar22 = fVar22 - fVar23 * fVar16;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			cVar1 = cRam000000000639d599;
			fVar9 = SQRT(fVar22 * fVar22 + fVar14 * fVar14 + fVar18 * fVar18);
			fVar16 = -((e + 1.0) * fVar8);
			if (fVar9 <= 1e-05) {
				pIVar17 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
				fVar15 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
			}
			else {
				fVar15 = (fVar2 * fVar9) / (fVar2 + 1.0);
				if (fVar16 * mu <= fVar15) {
					fVar15 = fVar16 * mu;
				}
				pIVar17 = CONCAT44((-fVar18 / fVar9) * fVar15,(-fVar14 / fVar9) * fVar15);
				fVar15 = (-fVar22 / fVar9) * fVar15;
			}
			uVar11 = v.x;
			uVar13 = v.y;
			fVar18 = SUB84(pIVar17,0);
			fVar22 = (float)((ulong)pIVar17 >> 0x20);
			v.x = fVar5 * fVar16 + fVar18 + (float)uVar11;
			v.y = fVar21 * fVar16 + fVar22 + (float)uVar13;
			v.z = fVar23 * fVar16 + fVar15 + v.z;
			fVar5 = w.x;
			fVar21 = w.y;
			fVar23 = w.z;
			if (cVar1 == '\0') {
				func_0x02614fd4(&SunsetCourt_Basketball_TypeInfo);
				cRam000000000639d599 = '\x01';
			}
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				fVar16 = *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType;
			}
			else {
				fVar16 = *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType;
			}
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar16 = fVar2 * fVar16 * *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType;
			w.x = fVar5 + (fVar3 * fVar15 - fVar19 * fVar22) / fVar16;
			w.y = fVar21 + (fVar19 * fVar18 - fVar15 * fVar20) / fVar16;
			w.z = fVar23 + (fVar20 * fVar22 - fVar3 * fVar18) / fVar16;
		}
		return fVar8 < 0.0;
	}

	private void SoftHoop(SurfaceKind kind, Vector3 n)
	{
		bool bVar1;
		SunsetCourt_GameFeel_o *pSVar2;
		long lVar3;
		UnityEngine_Rigidbody_o *pUVar4;
		Il2CppClass *pIVar5;
		float fVar6;
		undefined4 uVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		float fStack_90;
		UnityEngine_Vector3_o UStack_80;

		UStack_80.z = 0.0;
		UStack_80.x = 0.0;
		UStack_80.y = 0.0;
		if (this.rb == null) goto LAB_029e48d4;
		UVar16 = UnityEngine_Rigidbody.get_linearVelocity(this.rb);
		fVar15 = UVar16.z;
		fVar14 = UVar16.y;
		fStack_90 = UVar16.x;
		if (this.Legacy != false) {
			pUVar4 = this.rb;
			if (pUVar4 == null) goto LAB_029e48d4;
			fVar12 = *(float *)(&UNK_01107de0 /* constant table: float[] {0.9, 0.82, 3.2, 0.72} or int[] {1063675494, 1062333317, 1078774989, 1060655596} */ + (ulong)(kind == 2) * 4);
			fVar8 = n.z * fVar15 + n.x * fStack_90 + n.y * fVar14;
			fVar13 = n.x * fVar8;
			fVar6 = n.z * fVar8;
			fVar8 = n.y * fVar8;
			fStack_90 = fVar13 + fVar12 * (fStack_90 - fVar13);
			fVar15 = fVar6 + fVar12 * (fVar15 - fVar6);
			fVar14 = fVar8 + fVar12 * (fVar14 - fVar8);
			UVar16 = UnityEngine_Rigidbody.get_angularVelocity(pUVar4);
			fVar6 = *(float *)(&UNK_01109868 /* constant table: float[] {0.8, 0.6, 0.2094395, 0} or int[] {1061997773, 1058642330, 1045854032, 0} */ + (ulong)(kind == 2) * 4);
			value.x = fVar6 * UVar16.x;
			value.y = fVar6 * UVar16.y;
			value.z = fVar6 * UVar16.z;
			UnityEngine_Rigidbody.set_angularVelocity(pUVar4,value);
		}
		if (kind == 2) {
			if (this.rb == null) goto LAB_029e48d4;
			UVar16 = UnityEngine_Rigidbody.get_position(this.rb);
			bVar1 = SunsetCourt_Basketball.RimNear(this,UVar16,&UStack_80,method);
			if (bVar1) {
				if (this.rb == null) goto LAB_029e48d4;
				UVar16 = UnityEngine_Rigidbody.get_position(this.rb);
				fVar12 = UStack_80.z;
				fVar6 = UStack_80.x;
				fVar8 = UStack_80.y;
				fVar6 = UVar16.x - fVar6;
				fVar12 = UVar16.z - fVar12;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar13 = SQRT(fVar6 * fVar6 + fVar12 * fVar12);
				fVar9 = this.RingR + 0.01;
				if ((fVar13 < fVar9) && (-0.12 < UVar16.y - fVar8)) {
					if (fVar13 <= 0.0001) {
						pIVar5 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
						fVar6 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
					}
					else {
						pIVar5 = CONCAT44(-0.0 / fVar13,-fVar6 / fVar13);
						fVar6 = -fVar12 / fVar13;
					}
					fVar12 = SUB84(pIVar5,0);
					fVar9 = (fVar9 - fVar13) / 0.05;
					fVar13 = (float)((ulong)pIVar5 >> 0x20);
					fVar11 = (fVar13 * -0.0 - fStack_90 * fVar12) - fVar15 * fVar6;
					fVar8 = 0.0;
					if ((0.0 <= fVar9) && (fVar8 = fVar9, 1.0 < fVar9)) {
						fVar8 = 1.0;
					}
					fVar10 = this.preHitVy;
					fVar9 = 0.0;
					if (0.0 < fVar11) {
						fVar11 = fVar11 * *(float *)(&UNK_011072c0 /* constant table: float[] {0.55, 0.85, 0.055, 0.009} or int[] {1057803469, 1062836634, 1029785518, 1007908028} */ + (ulong)(fVar10 < -0.3) * 4);
						fStack_90 = fStack_90 + fVar12 * fVar11;
						fVar9 = fVar13 * fVar11 + 0.0;
						fVar15 = fVar15 + fVar6 * fVar11;
					}
					fVar11 = 0.0;
					if ((0.0 <= fVar8) && (fVar11 = fVar8, 1.0 < fVar8)) {
						fVar11 = 1.0;
					}
					fVar8 = *(float *)(&UNK_01106d28 /* constant table: float[] {0.2, 0.4, 0.45, 0.3} or int[] {1045220556, 1053609165, 1055286886, 1050253722} */ + (ulong)(fVar10 < -0.3) * 4) * fVar11 + 0.15;
					fStack_90 = fStack_90 + fVar12 * fVar8;
					fVar9 = fVar9 + fVar13 * fVar8;
					fVar15 = fVar15 + fVar6 * fVar8;
					if (fVar10 < -0.3) {
						if ((2.5600002 < fVar15 * fVar15 + fStack_90 * fStack_90 + fVar9 * fVar9) && (*(int *)&System_Math_TypeInfo.field_0xdc == 0)) {
							func_0x02615088();
						}
						fVar15 = 0.3;
						uVar7 = 0x3eb33333;
					}
					else {
						if ((4.84 < fVar15 * fVar15 + fStack_90 * fStack_90 + fVar9 * fVar9) && (*(int *)&System_Math_TypeInfo.field_0xdc == 0)) {
							func_0x02615088();
						}
						fVar15 = 0.55;
						uVar7 = 0x3f4ccccd;
					}
					uVar7 = NEON_fminnm(fVar14 * fVar15,uVar7);
					NEON_fminnm(uVar7,0);
					pSVar2 = SunsetCourt_GameFeel.get_I();
					if (pSVar2 == null) goto LAB_029e48d4;
					fVar14 = pSVar2.rimHelp;
					pUVar4 = this.rb;
					if (pUVar4 == null) goto LAB_029e48d4;
					UVar16 = UnityEngine_Rigidbody.get_angularVelocity(pUVar4);
					fVar15 = 0.0;
					if ((0.0 <= fVar14) && (fVar15 = fVar14, 1.0 < fVar14)) {
						fVar15 = 1.0;
					}
					fVar14 = fVar15 * -0.39999998 + 1.0;
					value_00.x = UVar16.x * fVar14;
					value_00.y = UVar16.y * fVar14;
					value_00.z = UVar16.z * fVar14;
					UnityEngine_Rigidbody.set_angularVelocity(pUVar4,value_00);
				}
			}
		}
		pUVar4 = this.rb;
		if (pUVar4 != null) {
			if (pUVar4 == null) {
				ThrowNullReferenceException(0,0);
			}
			lVar3 = pUVar4.m_CachedPtr;
			if (lVar3 == 0) {
				FUN_05931ee8(pUVar4,0);
			}
			if (pcRam00000000063bc490 == (code *)0x0) {
				pcRam00000000063bc490 = (code *)func_0x02614fa0(&UNK_011762b0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768384850} */);
			}
			(*pcRam00000000063bc490)(lVar3,&stack0xffffffffffffffd4);
			return;
		}
		LAB_029e48d4:
		ThrowNullReferenceException();
	}

	private bool get_StillOnRim()
	{
		float fVar1;
		float fVar2;
		float fVar3;

		fVar1 = UnityEngine_Time.get_fixedTime();
		fVar3 = this.lastRimContact;
		fVar2 = UnityEngine_Time.get_fixedDeltaTime();
		return fVar1 - fVar3 <= fVar2 * 1.5;
	}

	private void OnCollisionStay(Collision c)
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		SunsetCourt_GameFeel_o *pSVar2;
		MethodInfo *method_00;
		UnityEngine_Object_o *y;
		float fVar3;
		float fVar4;
		float fVar5;
		undefined8 in_d1;
		undefined4 uVar7;
		undefined8 uVar6;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o force;
		System___Canon_o *pSStack_58;
		UnityEngine_Vector3_o UStack_50;

		uVar7 = (undefined4)((ulong)in_d1 >> 0x20);
		UStack_50.z = 0.0;
		pSStack_58 = 0x0;
		UStack_50.x = 0.0;
		UStack_50.y = 0.0;
		if (c != null) {
			x = UnityEngine_Collision.get_collider(c);
			y = this.stayCol;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			method_00 = 0x0;
			bVar1 = UnityEngine_Object.op_Inequality(x,y);
			if (bVar1) {
				this.stayCol = x;
				func_0x02614f88(&this.stayCol,x);
				if (x == null) goto LAB_029e4bf4;
				method_00 = Method_UnityEngine_Component_TryGetComponent<BallSurface>__;
				bVar1 = UnityEngine_Component.TryGetComponent<__Canon>(x,&pSStack_58,  Method_UnityEngine_Component_TryGetComponent<BallSurface>__);
				if (bVar1) {
					if (pSStack_58 == null) goto LAB_029e4bf4;
					bVar1 = *(int *)&pSStack_58[1].monitor == 2;
				}
				else {
					bVar1 = false;
				}
				this.stayIsRim = bVar1;
				if (!bVar1) {
					return;
				}
			}
			else if (this.stayIsRim == false) {
				return;
			}
			fVar3 = UnityEngine_Time.get_fixedTime();
			this.lastRimContact = fVar3;
			if (this.rb != null) {
				bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.rb);
				if ((bVar1) || (fVar9 = this.lastRimStay, fVar3 = UnityEngine_Time.get_fixedTime(), fVar9 == fVar3)) {
					return;
				}
				fVar3 = UnityEngine_Time.get_fixedTime();
				this.lastRimStay = fVar3;
				if (this.rb != null) {
					UVar10 = UnityEngine_Rigidbody.get_position(this.rb);
					bVar1 = SunsetCourt_Basketball.RimNear(this,UVar10,&UStack_50,method_00);
					if (!bVar1) {
						return;
					}
					if (this.rb != null) {
						UVar10 = UnityEngine_Rigidbody.get_position(this.rb);
						fVar9 = UStack_50.z;
						fVar3 = UStack_50.x;
						fVar3 = UVar10.x - fVar3;
						fVar9 = UVar10.z - fVar9;
						if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						fVar4 = SQRT(fVar3 * fVar3 + fVar9 * fVar9);
						bVar1 = false;
						if ((0.0001 < fVar4) && (bVar1 = false, !NAN(fVar4) && !NAN(this.RingR))) {
							bVar1 = fVar4 < this.RingR;
						}
						if (!bVar1) {
							return;
						}
						pSVar2 = SunsetCourt_GameFeel.get_I();
						if ((pSVar2 != null) && (this.rb != null)) {
							fVar9 = fVar9 / fVar4;
							uVar6 = NEON_fmov(0x40600000,4);
							fVar8 = pSVar2.rimHelp;
							UVar10.x = (-fVar3 / fVar4) * (float)uVar6 * fVar8;
							UVar10.z = fVar9 * -3.5 * fVar8;
							UVar10.y = (-0.0 / fVar4) * (float)((ulong)uVar6 >> 0x20) * fVar8;
							UnityEngine_Rigidbody.AddForce(this.rb,UVar10,5);
							if (this.rb != null) {
								UVar10 = UnityEngine_Rigidbody.get_linearVelocity(this.rb);
								if (this.rb != null) {
									fVar5 = fVar9 * UVar10.z + (fVar3 / fVar4) * UVar10.x + (0.0 / fVar4) * UVar10.y;
									force.z = fVar8 * (UVar10.z - fVar9 * fVar5) * -1.5;
									force.y = fVar8 * -0.0;
									force.x = fVar8 * (UVar10.x - (fVar3 / fVar4) * fVar5) * -1.5;
									UnityEngine_Rigidbody.AddForce(this.rb,force,5);
									return;
								}
							}
						}
					}
				}
			}
		}
		LAB_029e4bf4:
		ThrowNullReferenceException();
	}

	private void RimSettle()
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		SunsetCourt_GameFeel_o *pSVar4;
		UnityEngine_Rigidbody_o *pUVar5;
		MethodInfo *in_x2;
		long lVar6;
		float fVar7;
		float fVar8;
		undefined4 uVar9;
		undefined8 uVar10;
		undefined4 uVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o force;
		UnityEngine_Vector3_o UStack_60;

		UStack_60.z = 0.0;
		UStack_60.x = 0.0;
		UStack_60.y = 0.0;
		if (this.rb == null) {
		LAB_029e3a90:
			ThrowNullReferenceException();
		}
		UVar16 = UnityEngine_Rigidbody.get_position(this.rb);
		bVar3 = SunsetCourt_Basketball.RimNear(this,UVar16,&UStack_60,in_x2);
		if (bVar3) {
			if (this.rb == null) goto LAB_029e3a90;
			UVar16 = UnityEngine_Rigidbody.get_position(this.rb);
			fVar13 = UStack_60.z;
			fVar15 = UStack_60.x;
			fVar14 = UStack_60.y;
			fVar14 = UVar16.y - fVar14;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (-0.02 <= fVar14) {
				if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (fVar14 <= *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType + 0.08) {
					fVar15 = UVar16.x - fVar15;
					fVar13 = UVar16.z - fVar13;
					fVar12 = SQRT(fVar15 * fVar15 + fVar13 * fVar13);
					uVar9 = 0;
					fVar14 = this.RingR + 0.04;
					bVar3 = false;
					bVar1 = false;
					bVar2 = false;
					if (0.0001 <= fVar12) {
						bVar3 = false;
						bVar1 = false;
						bVar2 = true;
						if (!NAN(fVar12) && !NAN(fVar14)) {
							bVar3 = fVar12 < fVar14;
							bVar1 = fVar12 == fVar14;
							bVar2 = false;
						}
					}
					if (bVar1 || bVar3 != bVar2) {
						pSVar4 = SunsetCourt_GameFeel.get_I();
						if (pSVar4 != null) {
							fVar14 = pSVar4.rimHelp;
							uVar11 = 0;
							if ((0.0 < fVar14) && (fVar12 <= this.RingR + 0.01)) {
								if (this.rb == null) goto LAB_029e3a90;
								UVar16 = UnityEngine_Rigidbody.get_linearVelocity(this.rb);
								if (UVar16.z * UVar16.z + UVar16.x * UVar16.x + UVar16.y * UVar16.y < 6.25) {
									if (this.rb == null) goto LAB_029e3a90;
									uVar10 = NEON_fmov(0x3fc00000,4);
									UVar16.x = (-fVar15 / fVar12) * (float)uVar10 * fVar14;
									UVar16.z = (fVar13 / fVar12) * -1.5 * fVar14;
									UVar16.y = (-0.0 / fVar12) * (float)((ulong)uVar10 >> 0x20) * fVar14;
									uVar11 = 0;
									UnityEngine_Rigidbody.AddForce(this.rb,UVar16,5);
								}
							}
							if (this.rb != null) {
								UVar16 = UnityEngine_Rigidbody.get_linearVelocity(this.rb);
								if (0.0225 < UVar16.z * UVar16.z + UVar16.x * UVar16.x + UVar16.y * UVar16.y) {
									return;
								}
								fVar14 = fVar12 - (this.RingR + 0.008);
								if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
									uVar9 = 0;
									func_0x02615088();
								}
								UVar16 = UnityEngine_Physics.get_gravity();
								fVar7 = (float)func_0x0283ba84(UVar16.x,CONCAT44(uVar9,UVar16.y), CONCAT44(uVar11,UVar16.z),0);
								fVar8 = fVar14 / (fVar7 + 0.008);
								fVar7 = -1.0;
								if ((-1.0 <= fVar8) && (fVar7 = fVar8, 1.0 < fVar8)) {
									fVar7 = 1.0;
								}
								fVar7 = -(UVar16.y * fVar7);
								if ((ABS(fVar7) < 0.3) && (fVar7 = 0.3, fVar14 < 0.0)) {
									fVar7 = -0.3;
								}
								if (this.rb != null) {
									force.z = (fVar13 / fVar12) * fVar7;
									force.y = (0.0 / fVar12) * fVar7;
									force.x = (fVar15 / fVar12) * fVar7;
									UnityEngine_Rigidbody.AddForce(this.rb,force,5);
									pUVar5 = this.rb;
									if (pUVar5 != null) {
										if (pUVar5 == null) {
											ThrowNullReferenceException(0,0);
										}
										lVar6 = pUVar5.m_CachedPtr;
										if (lVar6 != 0) {
											if (pcRam00000000063bc588 == (code *)0x0) {
												pcRam00000000063bc588 = (code *)func_0x02614fa0(&UNK_011713d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768384850} */);
											}
											(*pcRam00000000063bc588)(lVar6);
											return;
										}
										FUN_05931ee8(pUVar5,0);
									}
								}
							}
						}
						goto LAB_029e3a90;
					}
				}
			}
		}
		return;
	}

	public static int HandSweep(Vector3 from, Vector3 to, float radius, float dt, Func<Basketball, bool> skip, ref Basketball lastHit, ref float lastHitAt, out float hardest, Func<Basketball, Vector3, Vector3, Vector3, bool> take)
	{
		UnityEngine_Vector3_o value;
		bool bVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		SunsetCourt_GameFeel_o *pSVar5;
		SunsetCourt_Basketball_o *this;
		ulong uVar6;
		MethodInfo *method_00;
		MethodInfo *method_01;
		System_Collections_Generic_List_T__o *__this_00;
		Il2CppRuntimeInterfaceOffsetPair *pIVar7;
		int iVar8;
		int index;
		UnityEngine_Rigidbody_o *pUVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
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
		UnityEngine_Vector3_o UVar34;
		UnityEngine_Vector3_o UVar35;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o UStack_c0;
		UnityEngine_Vector3_o UStack_b0;

		fVar21 = from.z;
		fVar18 = from.y;
		fVar10 = from.x;
		UStack_b0.z = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		UStack_c0.z = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		*hardest = 0.0;
		if (dt <= 0.0) {
			return 0;
		}
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar23 = *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType;
		pSVar5 = SunsetCourt_GameFeel.get_I();
		__this_00 = *(System_Collections_Generic_List_T__o **) &SunsetCourt_Basketball_TypeInfo.interfaceOffsets[1].offset;
		if (__this_00 != null) {
			iVar8 = 0;
			index = 0;
			bVar1 = false;
			fVar11 = to.x - fVar10;
			fVar19 = fVar11 / dt;
			fVar12 = to.y - fVar18;
			fVar13 = fVar12 / dt;
			fVar14 = to.z - fVar21;
			fVar22 = fVar14 / dt;
			fVar23 = fVar23 + radius;
			fVar15 = fVar23 + 0.002;
			do {
				if (__this_00._size <= index) {
					return iVar8;
				}
				this =  System_Collections_Generic_List<__Canon>.get_Item(__this_00,index,null);
				if (!bVar1) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar1 = true;
				}
				bVar4 = UnityEngine_Object.op_Equality(this,null);
				if (!bVar4) {
					if (this == null) break;
					bVar4 = UnityEngine_Object.op_Equality(this.rb,null);
					if (!bVar4) {
						if (this.rb == null) break;
						bVar4 = UnityEngine_Rigidbody.get_isKinematic(this.rb);
						if ((!bVar4) && (bVar4 = UnityEngine_Behaviour.get_isActiveAndEnabled(this), bVar4)) {
							method_01 = 0x0;
							bVar4 = UnityEngine_Object.op_Equality(this,*lastHit);
							if ((!bVar4) || (fVar16 = UnityEngine_Time.get_time(), 0.08 <= fVar16 - *lastHitAt)) {
								if (skip != null) {
									method_01 = skip.method;
									uVar6 = (*(code *)skip.invoke_impl)(skip.method_code,this);
									if ((uVar6 & 1) != 0) goto LAB_029e53f8;
								}
								if (this.rb == null) break;
								UVar34 = UnityEngine_Rigidbody.get_position(this.rb);
								if (this.rb == null) break;
								UVar35 = UnityEngine_Rigidbody.get_linearVelocity(this.rb);
								fVar32 = UVar35.z;
								fVar31 = UVar35.y;
								fVar25 = UVar35.x;
								fVar33 = fVar18 - UVar34.y;
								fVar30 = fVar10 - UVar34.x;
								fVar24 = fVar21 - UVar34.z;
								fVar20 = 0.0;
								fVar16 = (to.x - (UVar34.x + fVar25 * dt)) - fVar30;
								fVar27 = (to.y - (UVar34.y + fVar31 * dt)) - fVar33;
								fVar28 = (to.z - (UVar34.z + fVar32 * dt)) - fVar24;
								fVar17 = (fVar24 * fVar24 + fVar30 * fVar30 + fVar33 * fVar33) - fVar23 * fVar23;
								fVar29 = fVar28 * fVar28 + fVar16 * fVar16 + fVar27 * fVar27;
								if (fVar17 <= 0.0) {
		LAB_029e4f90:
									if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									fVar30 = fVar30 + fVar16 * fVar20;
									fVar33 = fVar33 + fVar27 * fVar20;
									fVar24 = fVar24 + fVar28 * fVar20;
									fVar17 = SQRT(fVar24 * fVar24 + fVar30 * fVar30 + fVar33 * fVar33);
									if (fVar17 <= 1e-05) {
										if (fVar29 <= 1e-10) {
											pIVar7 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
											fVar16 = (float)pIVar7[1].offset;
											fVar27 = *(float *)&pIVar7[1].field_0xc;
											fVar17 = *(float *)&pIVar7[2].interfaceType;
										}
										else {
											if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											fVar29 = SQRT(fVar29);
											if (fVar29 <= 1e-05) {
												pIVar7 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
												fVar16 = *(float *)&pIVar7.interfaceType;
												fVar27 = *(float *)((long)&pIVar7.interfaceType + 4);
												fVar17 = (float)pIVar7.offset;
											}
											else {
												fVar16 = fVar16 / fVar29;
												fVar27 = fVar27 / fVar29;
												fVar17 = fVar28 / fVar29;
											}
										}
									}
									else {
										fVar16 = -fVar30 / fVar17;
										fVar27 = -fVar33 / fVar17;
										fVar17 = -fVar24 / fVar17;
									}
									if (take != null) {
										method_01 = take.method;
										uVar6 = (*(code *)take.invoke_impl) (fVar16,fVar27,fVar17,fVar19,fVar13,fVar22,take.method_code, this);
										if ((uVar6 & 1) != 0) {
											*lastHit = this;
											func_0x02614f88(lastHit,this);
											fVar16 = UnityEngine_Time.get_time();
											iVar8 = iVar8 + 1;
											*lastHitAt = fVar16;
											goto LAB_029e53f8;
										}
									}
									UStack_b0.x = fVar25;
									UStack_b0.y = fVar31;
									UStack_b0.z = fVar32;
									if (this.rb == null) break;
									UVar34 = UnityEngine_Rigidbody.get_angularVelocity(this.rb);
									UStack_c0.z = UVar34.z;
									UStack_c0.y = UVar34.y;
									UStack_c0.x = UVar34.x;
									fVar25 = (fVar32 - fVar22) * fVar17 + (fVar25 - fVar19) * fVar16 + (fVar31 - fVar13) * fVar27;
									if (fVar25 <= -0.3) {
										if (pSVar5 == null) break;
										fVar24 = pSVar5.handBounce;
									}
									else {
										fVar24 = 0.0;
										if (pSVar5 == null) break;
									}
									UVar34.y = fVar27;
									UVar34.x = fVar16;
									UVar34.z = fVar17;
									UVar35.y = fVar13;
									UVar35.x = fVar19;
									UVar35.z = fVar22;
									bVar4 = SunsetCourt_Basketball.ApplyImpact(&UStack_b0,&UStack_c0,UVar34,UVar35,fVar24,pSVar5.handFriction, method_01);
									if (bVar4) {
										if (this.rb == null) break;
										fVar29 = fVar10 + fVar11 * fVar20;
										fVar33 = fVar21 + fVar14 * fVar20;
										fVar31 = fVar18 + fVar12 * fVar20;
										value_00.z = fVar33 + fVar15 * fVar17;
										value_00.y = fVar31 + fVar15 * fVar27;
										value_00.x = fVar29 + fVar15 * fVar16;
										UnityEngine_Rigidbody.set_position(this.rb,value_00);
										fVar24 = UStack_b0.y;
										if (this.rb == null) break;
										value.y = UStack_b0.y;
										value.x = UStack_b0.x;
										value.z = UStack_b0.z;
										UnityEngine_Rigidbody.set_linearVelocity(this.rb,value);
										fVar28 = UStack_c0.z;
										fVar30 = UStack_c0.y;
										fVar32 = UStack_c0.x;
										pUVar9 = this.rb;
										if (pUVar9 == null) break;
										fVar20 = UnityEngine_Rigidbody.get_maxAngularVelocity(pUVar9);
										fVar26 = fVar28 * fVar28 + fVar32 * fVar32 + fVar30 * fVar30;
										if (fVar20 * fVar20 < fVar26) {
											if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											fVar26 = SQRT(fVar26);
											fVar32 = (fVar32 / fVar26) * fVar20;
											fVar30 = (fVar30 / fVar26) * fVar20;
											fVar28 = (fVar28 / fVar26) * fVar20;
										}
										value_01.y = fVar30;
										value_01.x = fVar32;
										value_01.z = fVar28;
										UnityEngine_Rigidbody.set_angularVelocity(pUVar9,value_01);
										pUVar9 = this.rb;
										(this.preV).x = UStack_b0.x;
										(this.preV).y = UStack_b0.y;
										(this.preV).z = UStack_b0.z;
										if (pUVar9 == null) break;
										UVar34 = UnityEngine_Rigidbody.get_angularVelocity(pUVar9);
										(this.preW).x = UVar34.x;
										(this.preW).y = UVar34.y;
										fVar25 = ABS(fVar25);
										(this.preW).z = UVar34.z;
										this.preHitVy = fVar24;
										point.x = fVar29 + fVar16 * radius;
										point.y = fVar31 + fVar27 * radius;
										point.z = fVar33 + fVar17 * radius;
										SunsetCourt_Basketball.Touched(this,point,fVar25,method_00);
										*lastHit = this;
										func_0x02614f88(lastHit,this);
										fVar16 = UnityEngine_Time.get_time();
										iVar8 = iVar8 + 1;
										*lastHitAt = fVar16;
										fVar16 = *hardest;
										if (*hardest <= fVar25) {
											fVar16 = fVar25;
										}
										*hardest = fVar16;
									}
								}
								else if (1e-10 <= fVar29) {
									fVar20 = fVar24 * fVar28 + fVar30 * fVar16 + fVar33 * fVar27;
									fVar20 = fVar20 + fVar20;
									fVar17 = fVar20 * fVar20 + fVar17 * fVar29 * -4.0;
									if (0.0 <= fVar17) {
										fVar20 = (-fVar20 - SQRT(fVar17)) / (fVar29 + fVar29);
										bVar4 = false;
										bVar2 = false;
										bVar3 = false;
										if (0.0 <= fVar20) {
											bVar4 = false;
											bVar2 = false;
											bVar3 = true;
											if (!NAN(fVar20)) {
												bVar4 = fVar20 < 1.0;
												bVar2 = fVar20 == 1.0;
												bVar3 = false;
											}
										}
										if (bVar2 || bVar4 != bVar3) goto LAB_029e4f90;
									}
								}
							}
						}
					}
				}
		LAB_029e53f8:
				index = index + 1;
				__this_00 = *(System_Collections_Generic_List_T__o **) &SunsetCourt_Basketball_TypeInfo.interfaceOffsets[1].offset;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	public void Touched(Vector3 point, float speed)
	{
		SunsetCourt_Sfx_c *pSVar1;
		bool bVar2;
		Il2CppClass *pIVar3;
		SunsetCourt_NetBall_o *x;
		float fVar4;

		fVar4 = UnityEngine_Time.get_time();
		if (0.035 < fVar4 - this.lastImpactSound) {
			fVar4 = UnityEngine_Time.get_time();
			pSVar1 = SunsetCourt_Sfx_TypeInfo;
			this.lastImpactSound = fVar4;
			if (*(int *)&pSVar1.field_0xdc == 0) {
				func_0x02615088();
			}
			SunsetCourt_Sfx.BallImpact(7,point,speed);
		}
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_Basketball_TypeInfo.interfaceOffsets[3].interfaceType;
		if (pIVar3 != null) {
			(*(code *)pIVar3.namespaze) (point.x,point.y,point.z,speed,pIVar3.element_class,this,7, *(undefined8 *)&(pIVar3.byval_arg).bits);
		}
		x = this.Net;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			this.Net.sendTimer = 0.0;
		}
		return;
	}

	[CompilerGenerated]
	public static void add_Impact(Action<Basketball, SurfaceKind, Vector3, float> value)
	{
		Il2CppClass *pIVar1;
		System_Action_Basketball__SurfaceKind__Vector3__float__c *pSVar2;
		bool bVar3;
		System_Delegate_o *pSVar4;
		long lVar5;
		Il2CppClass *pIVar6;
		MethodInfo *extraout_x1;
		Il2CppClass *a;
		Il2CppRuntimeInterfaceOffsetPair *pIVar7;

		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_Basketball_TypeInfo,method);
		}
		a = SunsetCourt_Basketball_TypeInfo.interfaceOffsets[3].interfaceType;
		do {
			pSVar4 = System_Delegate.Combine(a,value);
			pSVar2 = System_Action<Basketball,_SurfaceKind,_Vector3,_float>_TypeInfo;
			if (pSVar4 == null) {
				lVar5 = 0;
			}
			else {
				lVar5 = func_0x0261508c(pSVar4,System_Action<Basketball,_SurfaceKind,_Vector3,_float>_TypeInfo);
				if (lVar5 == 0) {
					FUN_026156ac(pSVar4,pSVar2);
				}
			}
			pIVar7 = SunsetCourt_Basketball_TypeInfo.interfaceOffsets;
			pIVar6 = func_0x02708750(a,lVar5,pIVar7 + 3);
			DataMemoryBarrier(2,3);
			pIVar1 = a;
			if (pIVar6 != a) {
				pIVar1 = pIVar6;
			}
			func_0x026166d0(pIVar7 + 3);
			bVar3 = pIVar1 != a;
			a = pIVar1;
		} while (bVar3);
		return;
	}

	[CompilerGenerated]
	public static void remove_Impact(Action<Basketball, SurfaceKind, Vector3, float> value)
	{
		Il2CppClass *pIVar1;
		System_Action_Basketball__SurfaceKind__Vector3__float__c *pSVar2;
		bool bVar3;
		System_Delegate_o *pSVar4;
		long lVar5;
		Il2CppClass *pIVar6;
		MethodInfo *extraout_x1;
		Il2CppClass *source;
		Il2CppRuntimeInterfaceOffsetPair *pIVar7;

		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_Basketball_TypeInfo,method);
		}
		source = SunsetCourt_Basketball_TypeInfo.interfaceOffsets[3].interfaceType;
		do {
			pSVar4 = System_Delegate.Remove(source,value);
			pSVar2 = System_Action<Basketball,_SurfaceKind,_Vector3,_float>_TypeInfo;
			if (pSVar4 == null) {
				lVar5 = 0;
			}
			else {
				lVar5 = func_0x0261508c(pSVar4,System_Action<Basketball,_SurfaceKind,_Vector3,_float>_TypeInfo);
				if (lVar5 == 0) {
					FUN_026156ac(pSVar4,pSVar2);
				}
			}
			pIVar7 = SunsetCourt_Basketball_TypeInfo.interfaceOffsets;
			pIVar6 = func_0x02708750(source,lVar5,pIVar7 + 3);
			DataMemoryBarrier(2,3);
			pIVar1 = source;
			if (pIVar6 != source) {
				pIVar1 = pIVar6;
			}
			func_0x026166d0(pIVar7 + 3);
			bVar3 = pIVar1 != source;
			source = pIVar1;
		} while (bVar3);
		return;
	}

	private void OnCollisionEnter(Collision c)
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_Collider_o *pUVar5;
		SunsetCourt_GameFeel_o *pSVar6;
		UnityEngine_Object_o *pUVar7;
		UnityEngine_PhysicsMaterial_o *pUVar8;
		long lVar9;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		uint uVar10;
		long lVar11;
		Il2CppClass *pIVar12;
		float *pfVar13;
		uint kind;
		UnityEngine_Rigidbody_o *__this_00;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		UnityEngine_Vector3_o n;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o n_00;
		UnityEngine_Vector3_o pos;
		UnityEngine_ContactPoint_o UStack_b8;
		System___Canon_o *pSStack_78;

		pSStack_78 = 0x0;
		if (c == null) goto LAB_029e6058;
		iVar4 = UnityEngine_Collision.get_contactCount(c);
		if (iVar4 == 0) {
			return;
		}
		UnityEngine_Collision.GetContact(&UStack_b8,c,0);
		pUVar5 = UnityEngine_Collision.get_collider(c);
		if (pUVar5 == null) goto LAB_029e6058;
		method_00 = Method_UnityEngine_Component_TryGetComponent<BallSurface>__;
		bVar1 = UnityEngine_Component.TryGetComponent<__Canon>(pUVar5,&pSStack_78,  Method_UnityEngine_Component_TryGetComponent<BallSurface>__);
		if (bVar1) {
			if (pSStack_78 == null) goto LAB_029e6058;
			if (*(int *)&pSStack_78[1].monitor == 2) {
				fVar14 = UnityEngine_Time.get_fixedTime();
				fVar20 = this.lastRimContact;
				fVar15 = UnityEngine_Time.get_fixedDeltaTime();
				fVar16 = UnityEngine_Time.get_fixedTime();
				this.lastRimContact = fVar16;
				if (fVar14 - fVar20 <= fVar15 * 1.5) {
					return;
				}
			}
			if (UStack_b8.m_Normal.y <= 0.6) {
		LAB_029e58fc:
				bVar1 = 0.6 < UStack_b8.m_Normal.y;
				if (pSStack_78 == null) goto LAB_029e6058;
			}
			else {
				if (pSStack_78 == null) goto LAB_029e6058;
				bVar1 = true;
				if (*(int *)&pSStack_78[1].monitor != 7) {
					this._Bounced_k__BackingField = true;
					this._Bounces_k__BackingField = this._Bounces_k__BackingField + 1;
					goto LAB_029e58fc;
				}
			}
			kind = *(uint *)&pSStack_78[1].monitor;
			fVar14 = *(float *)((long)&pSStack_78[1].monitor + 4);
		}
		else {
			fVar14 = -1.0;
			if (UStack_b8.m_Normal.y <= 0.6) {
				bVar1 = false;
				kind = 0;
			}
			else {
				bVar1 = true;
				kind = 1;
				this._Bounced_k__BackingField = true;
				this._Bounces_k__BackingField = this._Bounces_k__BackingField + 1;
			}
		}
		if (this.Legacy == false) {
			if (this.rb == null) goto LAB_029e6058;
			bVar2 = UnityEngine_Rigidbody.get_isKinematic(this.rb);
			if ((bVar2) || ((kind & 0xfffffffe) != 2)) goto LAB_029e59b4;
			fVar15 = 0.5;
			if (kind != 2) {
				fVar15 = 0.56;
			}
			if (0.0 <= fVar14) {
				fVar15 = fVar14;
			}
			pSVar6 = SunsetCourt_GameFeel.get_I();
			if (kind == 2) {
				if (pSVar6 == null) goto LAB_029e6058;
				pfVar13 = &pSVar6.rimFriction;
			}
			else {
				if (pSVar6 == null) goto LAB_029e6058;
				pfVar13 = &pSVar6.glassFriction;
			}
			method_00 = 0x1;
			UVar22.y = UStack_b8.m_Normal.y;
			UVar22.x = UStack_b8.m_Normal.x;
			UVar22.z = UStack_b8.m_Normal.z;
			bVar2 = SunsetCourt_Basketball.Bounce(this,UVar22,fVar15,*pfVar13,kind == 2,true,in_x3);
		}
		else {
		LAB_029e59b4:
			bVar2 = false;
		}
		bVar3 = false;
		if (kind < 0xc) {
			bVar3 = bVar1;
		}
		if (bVar3) {
			uVar10 = 0x6bcU >> (ulong)(kind & 0x1f) & 1;
		}
		else {
			uVar10 = 1;
		}
		if (bVar2 == false) {
			if (this.Legacy == false) {
				if (this.rb == null) goto LAB_029e6058;
				bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.rb);
				if (uVar10 != 0 || bVar1) goto LAB_029e5afc;
				pSVar6 = SunsetCourt_GameFeel.get_I();
				if (pSVar6 == null) goto LAB_029e6058;
				if (pSVar6.realFloorBounce == false) goto LAB_029e5afc;
				fVar20 = (this.preV).x;
				fVar16 = (this.preV).y;
				fVar15 = (this.preV).z;
				if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				UVar22 = UnityEngine_Physics.get_gravity();
				fVar17 = UnityEngine_Time.get_fixedDeltaTime();
				fVar19 = 0.0;
				if ((UStack_b8.m_Normal.z * (fVar15 + UVar22.z * fVar17) + UStack_b8.m_Normal.x * (fVar20 + UVar22.x * fVar17) + UStack_b8.m_Normal.y * (fVar16 + UVar22.y * fVar17) <= -0.3) && (fVar19 = fVar14, fVar14 < 0.0)) {
					fVar19 = this._Restitution_k__BackingField;
				}
				pSVar6 = SunsetCourt_GameFeel.get_I();
				if (pSVar6 == null) goto LAB_029e6058;
				method_00 = 0x0;
				n.y = UStack_b8.m_Normal.y;
				n.x = UStack_b8.m_Normal.x;
				n.z = UStack_b8.m_Normal.z;
				bVar2 = SunsetCourt_Basketball.Bounce(this,n,fVar19,pSVar6.courtFriction,false,false,in_x3);
				bVar1 = true;
			}
			else {
		LAB_029e5afc:
				bVar1 = false;
				bVar2 = false;
			}
			if ((bVar2 == false) && (0.0 <= fVar14)) {
				if ((kind & 0xfffffffe) == 2) {
					pSVar6 = SunsetCourt_GameFeel.get_I();
					UVar22 = UnityEngine_Collision.get_relativeVelocity(c);
					if (pSVar6 == null) goto LAB_029e6058;
					method_00 = 0x0;
					fVar14 = SunsetCourt_GameFeel.HoopBounce(pSVar6,kind == 2,fVar14, ABS(UStack_b8.m_Normal.z * UVar22.z + UStack_b8.m_Normal.x * UVar22.x + UStack_b8.m_Normal.y * UVar22.y));
				}
				bVar2 = false;
			}
		}
		else {
			bVar1 = false;
			bVar2 = true;
		}
		if (0.0 <= fVar14) {
			if (this.rb == null) goto LAB_029e6058;
			bVar3 = UnityEngine_Rigidbody.get_isKinematic(this.rb);
			if (((bVar2 != false || bVar3) || (kind != 7)) || (this.Legacy != false)) {
				if (this.rb == null) goto LAB_029e6058;
				bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.rb);
				if ((bVar2 == false && !bVar1) && (kind != 7)) {
					pUVar5 = UnityEngine_Collision.get_collider(c);
					if (pUVar5 == null) goto LAB_029e6058;
					pUVar7 =  UnityEngine_Collider.get_sharedMaterial(pUVar5);
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088(UnityEngine_Object_TypeInfo);
					}
					method_00 = 0x0;
					bVar1 = UnityEngine_Object.op_Inequality(pUVar7,null);
					fVar15 = 0.0;
					if (bVar1) {
						pUVar5 = UnityEngine_Collision.get_collider(c);
						if ((pUVar5 == null) || (pUVar8 = UnityEngine_Collider.get_sharedMaterial(pUVar5), pUVar8 == null)) goto LAB_029e6058;
						fVar15 = UnityEngine_PhysicsMaterial.get_bounciness(pUVar8);
					}
					lVar9 = func_0x02614ff8(float___TypeInfo,3);
					if (lVar9 == 0) goto LAB_029e6058;
					uVar10 = (uint)*(ulong *)(lVar9 + 0x18);
					if (uVar10 == 0) goto LAB_029e605c;
					fVar16 = this._Restitution_k__BackingField;
					*(float *)(lVar9 + 0x20) = fVar16;
					if ((uVar10 == 1) || (*(float *)(lVar9 + 0x24) = fVar15, uVar10 < 3)) goto LAB_029e605c;
					*(undefined4 *)(lVar9 + 0x28) = 0x3d4ccccd;
					if (1 < (int)uVar10) {
						lVar11 = (*(ulong *)(lVar9 + 0x18) & 0xffffffff) - 1;
						pfVar13 = (float *)(lVar9 + 0x24);
						do {
							fVar15 = *pfVar13;
							if (*pfVar13 <= fVar16) {
								fVar15 = fVar16;
							}
							fVar16 = fVar15;
							lVar11 = lVar11 + -1;
							pfVar13 = pfVar13 + 1;
						} while (lVar11 != 0);
					}
					if (this.rb == null) goto LAB_029e6058;
					UVar22 = UnityEngine_Rigidbody.get_linearVelocity(this.rb);
					fVar17 = UVar22.z;
					fVar19 = UVar22.y;
					fVar15 = UVar22.x;
					fVar20 = UStack_b8.m_Normal.z * fVar17 + UStack_b8.m_Normal.x * fVar15 + UStack_b8.m_Normal.y * fVar19;
					if (0.0 < fVar20) {
						__this_00 = this.rb;
						if (__this_00 == null) goto LAB_029e6058;
						fVar18 = 1.0;
						if (fVar14 / fVar16 <= 1.0) {
							fVar18 = fVar14 / fVar16;
						}
						fVar20 = fVar18 * fVar20 - fVar20;
						goto LAB_029e5eb8;
					}
				}
			}
			else {
				pUVar5 = UnityEngine_Collision.get_collider(c);
				if (pUVar5 == null) goto LAB_029e6058;
				pUVar7 =  UnityEngine_Collider.get_sharedMaterial(pUVar5);
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088(UnityEngine_Object_TypeInfo);
				}
				method_00 = 0x0;
				bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
				fVar14 = 0.0;
				if (bVar2) {
					pUVar5 = UnityEngine_Collision.get_collider(c);
					if ((pUVar5 == null) || (pUVar8 = UnityEngine_Collider.get_sharedMaterial(pUVar5), pUVar8 == null)) goto LAB_029e6058;
					fVar14 = UnityEngine_PhysicsMaterial.get_bounciness(pUVar8);
				}
				lVar9 = func_0x02614ff8(float___TypeInfo,3);
				if (lVar9 == 0) goto LAB_029e6058;
				uVar10 = (uint)*(ulong *)(lVar9 + 0x18);
				if (uVar10 == 0) {
		LAB_029e605c:
					ThrowIndexOutOfRangeException();
				}
				fVar16 = this._Restitution_k__BackingField;
				*(float *)(lVar9 + 0x20) = fVar16;
				if ((uVar10 == 1) || (*(float *)(lVar9 + 0x24) = fVar14, uVar10 < 3)) goto LAB_029e605c;
				*(undefined4 *)(lVar9 + 0x28) = 0x3d4ccccd;
				if (1 < (int)uVar10) {
					lVar11 = (*(ulong *)(lVar9 + 0x18) & 0xffffffff) - 1;
					pfVar13 = (float *)(lVar9 + 0x24);
					do {
						fVar14 = *pfVar13;
						if (*pfVar13 <= fVar16) {
							fVar14 = fVar16;
						}
						fVar16 = fVar14;
						lVar11 = lVar11 + -1;
						pfVar13 = pfVar13 + 1;
					} while (lVar11 != 0);
				}
				if (this.rb == null) goto LAB_029e6058;
				UVar22 = UnityEngine_Rigidbody.get_linearVelocity(this.rb);
				fVar17 = UVar22.z;
				fVar19 = UVar22.y;
				fVar15 = UVar22.x;
				fVar20 = UStack_b8.m_Normal.z * fVar17 + UStack_b8.m_Normal.x * fVar15 + UStack_b8.m_Normal.y * fVar19;
				fVar14 = (fVar20 + fVar16 * (UStack_b8.m_Normal.z * (this.preV).z + UStack_b8.m_Normal.x * (this.preV).x + UStack_b8.m_Normal.y * (this.preV).y)) / (fVar16 + 1.0);
				if ((!bVar1) && (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0)) {
					func_0x02615088();
				}
				fVar18 = UnityEngine_Physics.get_bounceThreshold();
				fVar21 = fVar20 - fVar14;
				if (fVar16 * fVar18 < fVar21) {
					__this_00 = this.rb;
					pSVar6 = SunsetCourt_GameFeel.get_I();
					if ((pSVar6 == null) || (__this_00 == null)) goto LAB_029e6058;
					fVar20 = (fVar14 + fVar21 * (pSVar6.handBounce / fVar16)) - fVar20;
		LAB_029e5eb8:
					value.z = fVar17 + UStack_b8.m_Normal.z * fVar20;
					value.y = fVar19 + UStack_b8.m_Normal.y * fVar20;
					value.x = fVar15 + UStack_b8.m_Normal.x * fVar20;
					UnityEngine_Rigidbody.set_linearVelocity(__this_00,value);
				}
			}
		}
		if (this.rb != null) {
			bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.rb);
			if ((!bVar1) && ((kind & 0xfffffffe) == 2)) {
				n_00.y = UStack_b8.m_Normal.y;
				n_00.x = UStack_b8.m_Normal.x;
				n_00.z = UStack_b8.m_Normal.z;
				SunsetCourt_Basketball.SoftHoop(this,kind,n_00,method_00);
			}
			UVar22 = UnityEngine_Collision.get_relativeVelocity(c);
			fVar15 = ABS(UStack_b8.m_Normal.z * UVar22.z + UStack_b8.m_Normal.x * UVar22.x + UStack_b8.m_Normal.y * UVar22.y);
			fVar14 = UnityEngine_Time.get_time();
			if ((0.035 < fVar14 - this.lastImpactSound) || (kind == 2)) {
				fVar14 = UnityEngine_Time.get_time();
				this.lastImpactSound = fVar14;
				if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pos.y = UStack_b8.m_Point.y;
				pos.x = UStack_b8.m_Point.x;
				pos.z = UStack_b8.m_Point.z;
				SunsetCourt_Sfx.BallImpact(kind,pos,fVar15);
			}
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar12 = SunsetCourt_Basketball_TypeInfo.interfaceOffsets[3].interfaceType;
			if (pIVar12 != null) {
				(*(code *)pIVar12.namespaze) (UStack_b8.m_Point.x,UStack_b8.m_Point.y,UStack_b8.m_Point.z,fVar15, pIVar12.element_class,this,kind,*(undefined8 *)&(pIVar12.byval_arg).bits);
			}
			return;
		}
		LAB_029e6058:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		undefined4 uVar1;
		UnityEngine_Quaternion_c *pUVar2;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;
		Il2CppClass *pIVar4;
		undefined8 uVar5;

		this.assistMaxAccel = 14.0;
		this._Restitution_k__BackingField = 0.82;
		pUVar2 = UnityEngine_Quaternion_TypeInfo;
		this.assistSpring = 30.0;
		this.assistDamping = 8.0;
		this.dragCoefficient = 0.47;
		this.magnus = 1.0;
		pIVar3 = pUVar2.interfaceOffsets;
		uVar1 = *(undefined4 *)&pIVar3.field_0xc;
		pIVar4 = pIVar3.interfaceType;
		(this.relRot).z = (float)pIVar3.offset;
		(this.relRot).w = (float)uVar1;
		*(Il2CppClass **)&this.relRot = pIVar4;
		uVar5 = NEON_fmov(0xbf800000,4);
		this.RingR = 0.2286;
		this.rimAskedAt = -1.0;
		this.lastRimStay = -1.0;
		this.bouncedStep = (float)(int)uVar5;
		this.lastRimContact = (float)(int)((ulong)uVar5 >> 0x20);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		int *piVar1;
		SunsetCourt_Basketball_c *pSVar2;
		System_Collections_Generic_List_T__o *this;

		*(undefined4 *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType = 0x3df43958;
		*(undefined4 *)((long)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType + 4) = 0xbf800000;
		this =  func_0x02615454(System_Collections_Generic_List<Basketball>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(this,Method_System_Collections_Generic_List<Basketball>__ctor__);
		pSVar2 = SunsetCourt_Basketball_TypeInfo;
		*(System_Collections_Generic_List_T__o **) &SunsetCourt_Basketball_TypeInfo.interfaceOffsets[1].offset = this;
		piVar1 = &pSVar2.interfaceOffsets[1].offset;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)piVar1 >> 0xc & 0x3f), ((ulong)piVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}
}

