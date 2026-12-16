// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public class BoardShake : MonoBehaviour // TypeDefIndex: 1980
{
	// Fields
	public Transform[] parts; // 0x20
	[Tooltip("Where the board pivots on the arms, in this hoop's space (x across, y up from the ring, z toward the board).")]
	public Vector3 pivotLocal; // 0x28
	public float hz; // 0x34
	[Range(0.01, 0.5)]
	public float dampingRatio; // 0x38
	[Tooltip("Largest shake (degrees).")]
	public float maxDeg; // 0x3C
	[Tooltip("Shake speed (deg/s) per m/s of ball impact.")]
	public float perImpact; // 0x40
	public RimFlex flex; // 0x48
	private Vector3[] restPos; // 0x50
	private Quaternion[] restRot; // 0x58
	private float pitch; // 0x60
	private float pitchVel; // 0x64
	private float yaw; // 0x68
	private float yawVel; // 0x6C
	private bool moving; // 0x70

	// Methods

	private void Start()
	{
		System_Action_float__o *pSVar1;
		uint uVar2;
		System_Action_float__c *pSVar3;
		bool bVar4;
		bool bVar5;
		System_Delegate_o *pSVar6;
		System_Action_float__o *pSVar7;
		UnityEngine_Vector3_array *pUVar8;
		UnityEngine_Quaternion_array *pUVar9;
		System_Action_float__o *__this_00;
		UnityEngine_Transform_array *pUVar10;
		System_Action_float__o **ppSVar11;
		UnityEngine_Transform_array **ppUVar12;
		SunsetCourt_RimFlex_o *pSVar13;
		System_Action_float__o *a;
		UnityEngine_Vector3_array **ppUVar14;
		UnityEngine_Quaternion_array **ppUVar15;
		UnityEngine_Transform_o *x;
		long lVar16;
		long lVar17;
		ulong uVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Quaternion_o UVar20;

		ppUVar12 = &this.parts;
		pUVar10 = *ppUVar12;
		if (pUVar10 == null) {
			pUVar10 = func_0x02614ff8(UnityEngine_Transform___TypeInfo,0);
			*ppUVar12 = pUVar10;
			func_0x02614f88(ppUVar12,pUVar10);
			pUVar10 = *ppUVar12;
			if (pUVar10 == null) goto LAB_029e6ccc;
		}
		pUVar8 =  func_0x02614ff8(UnityEngine_Vector3_.TypeInfo,(int)pUVar10.Length);
		ppUVar14 = &this.restPos;
		*ppUVar14 = pUVar8;
		func_0x02614f88(ppUVar14,pUVar8);
		if (this.parts != null) {
			pUVar9 =  func_0x02614ff8(UnityEngine_Quaternion_.TypeInfo,(int)this.parts.Length);
			ppUVar15 = &this.restRot;
			*ppUVar15 = pUVar9;
			func_0x02614f88(ppUVar15,pUVar9);
			pUVar10 = this.parts;
			if (pUVar10 != null) {
				lVar16 = 0;
				lVar17 = 0;
				uVar18 = 0;
				bVar5 = false;
				do {
					uVar2 = (uint)pUVar10.Length;
					if ((long)(int)uVar2 <= (long)uVar18) {
						pSVar13 = this.flex;
						if (!bVar5) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
						}
						bVar5 = UnityEngine_Object.op_Inequality(pSVar13,null);
						if (!bVar5) {
							return;
						}
						pSVar13 = this.flex;
						__this_00 = func_0x02615454(System_Action<float>_TypeInfo);
						System_Action<float>.ctor(__this_00,this, (longlong)Method_SunsetCourt_BoardShake_OnOpened__,null);
						if (pSVar13 != null) {
							ppSVar11 = &pSVar13.Opened;
							a = *ppSVar11;
							do {
								pSVar6 = System_Delegate.Combine(a,__this_00);
								pSVar3 = System_Action<float>_TypeInfo;
								if (pSVar6 == null) {
									lVar17 = 0;
								}
								else {
									lVar17 = func_0x0261508c(pSVar6,System_Action<float>_TypeInfo);
									if (lVar17 == 0) {
										FUN_026156ac(pSVar6,pSVar3);
									}
								}
								pSVar7 = func_0x02708750(a,lVar17,ppSVar11);
								DataMemoryBarrier(2,3);
								pSVar1 = a;
								if (pSVar7 != a) {
									pSVar1 = pSVar7;
								}
								func_0x026166d0(ppSVar11);
								bVar5 = pSVar1 != a;
								a = pSVar1;
							} while (bVar5);
							return;
						}
						break;
					}
					if (uVar2 <= uVar18) goto LAB_029e6d74;
					x = pUVar10[uVar18];
					if (!bVar5) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar5 = true;
					}
					bVar4 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar4) {
						pUVar10 = *ppUVar12;
						if (pUVar10 == null) break;
						if ((uint)pUVar10.Length <= uVar18) {
		LAB_029e6d74:
							ThrowIndexOutOfRangeException();
						}
						if (pUVar10[uVar18] == null) break;
						pUVar8 = *ppUVar14;
						UVar19 = UnityEngine_Transform.get_localPosition(pUVar10[uVar18]);
						if (pUVar8 == null) break;
						if ((uint)pUVar8.Length <= uVar18) goto LAB_029e6d74;
						*(float *)((long)&pUVar8[0].x + lVar17) = UVar19.x;
						*(float *)((long)&pUVar8[0].y + lVar17) = UVar19.y;
						*(float *)((long)&pUVar8[0].z + lVar17) = UVar19.z;
						pUVar10 = *ppUVar12;
						if (pUVar10 == null) break;
						if ((uint)pUVar10.Length <= uVar18) goto LAB_029e6d74;
						if (pUVar10[uVar18] == null) break;
						pUVar9 = *ppUVar15;
						UVar20 = UnityEngine_Transform.get_localRotation(pUVar10[uVar18]);
						if (pUVar9 == null) break;
						if ((uint)pUVar9.Length <= uVar18) goto LAB_029e6d74;
						*(float *)((long)&pUVar9[0].x + lVar16) = UVar20.x;
						*(float *)((long)&pUVar9[0].y + lVar16) = UVar20.y;
						*(float *)((long)&pUVar9[0].z + lVar16) = UVar20.z;
						*(float *)((long)&pUVar9[0].w + lVar16) = UVar20.w;
					}
					pUVar10 = *ppUVar12;
					uVar18 = uVar18 + 1;
					lVar17 = lVar17 + 0xc;
					lVar16 = lVar16 + 0x10;
				} while (pUVar10 != null);
			}
		}
		LAB_029e6ccc:
		ThrowNullReferenceException();
	}

	private void OnEnable()
	{
		Il2CppClass *pIVar1;
		System_Action_Basketball__SurfaceKind__Vector3__float__c *pSVar2;
		bool bVar3;
		System_Delegate_o *pSVar4;
		long lVar5;
		Il2CppClass *pIVar6;
		System_Delegate_o *b;
		MethodInfo *extraout_x1;
		Il2CppClass *a;
		Il2CppRuntimeInterfaceOffsetPair *pIVar7;

		b =  func_0x02615454(System_Action<Basketball,_SurfaceKind,_Vector3,_float>_TypeInfo,method);
		System_Action<__Canon,___Il2CppInt32Enum,_Vector3,_float>.ctor(b,this, (longlong)Method_SunsetCourt_BoardShake_OnImpact__,null);
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		a = SunsetCourt_Basketball_TypeInfo.interfaceOffsets[3].interfaceType;
		do {
			pSVar4 = System_Delegate.Combine(a,b);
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

	private void OnDisable()
	{
		Il2CppClass *pIVar1;
		System_Action_Basketball__SurfaceKind__Vector3__float__c *pSVar2;
		bool bVar3;
		System_Delegate_o *pSVar4;
		long lVar5;
		Il2CppClass *pIVar6;
		System_Delegate_o *value;
		MethodInfo *extraout_x1;
		Il2CppClass *source;
		Il2CppRuntimeInterfaceOffsetPair *pIVar7;

		value =  func_0x02615454(System_Action<Basketball,_SurfaceKind,_Vector3,_float>_TypeInfo,method);
		System_Action<__Canon,___Il2CppInt32Enum,_Vector3,_float>.ctor(value,this, (longlong)Method_SunsetCourt_BoardShake_OnImpact__,null);
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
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

	private void OnDestroy()
	{
		System_Action_float__o *pSVar1;
		System_Action_float__c *pSVar2;
		bool bVar3;
		System_Delegate_o *pSVar4;
		long lVar5;
		System_Action_float__o *pSVar6;
		System_Action_float__o *__this_00;
		MethodInfo *extraout_x1;
		System_Action_float__o **ppSVar7;
		SunsetCourt_RimFlex_o *pSVar8;
		System_Action_float__o *source;

		pSVar8 = this.flex;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pSVar8,null);
		if (bVar3) {
			pSVar8 = this.flex;
			__this_00 = func_0x02615454(System_Action<float>_TypeInfo);
			System_Action<float>.ctor(__this_00,this,(longlong)Method_SunsetCourt_BoardShake_OnOpened__, 0x0);
			ppSVar7 = &pSVar8.Opened;
			source = *ppSVar7;
			do {
				pSVar4 = System_Delegate.Remove(source,__this_00);
				pSVar2 = System_Action<float>_TypeInfo;
				if (pSVar4 == null) {
					lVar5 = 0;
				}
				else {
					lVar5 = func_0x0261508c(pSVar4,System_Action<float>_TypeInfo);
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
		return;
	}

	private void OnImpact(Basketball b, SurfaceKind kind, Vector3 point, float speed)
	{
		UnityEngine_Transform_o *__this_00;
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;

		if ((1.0 <= speed && (uint)kind < 0xf) && (1 << (ulong)(kind & 0x1f) & 0x700cU) != 0) {
			__this_00 = UnityEngine_Component.get_transform(this);
			UVar5 = UnityEngine_Transform.InverseTransformPoint(__this_00,point);
			fVar2 = UVar5.y;
			fVar1 = UVar5.x;
			if (UVar5.z * UVar5.z + fVar1 * fVar1 + fVar2 * fVar2 <= 2.5600002) {
				fVar3 = 0.45;
				if (kind != 2) {
					fVar3 = 1.0;
				}
				fVar4 = (fVar2 - (this.pivotLocal).y) + 0.4;
				fVar3 = fVar3 * this.perImpact * speed;
				fVar2 = 0.2;
				if ((0.2 <= fVar4) && (fVar2 = fVar4, 1.2 < fVar4)) {
					fVar2 = 1.2;
				}
				this.pitchVel = this.pitchVel + fVar3 * fVar2;
				fVar2 = -0.9;
				if ((-0.9 <= fVar1) && (fVar2 = fVar1, 0.9 < fVar1)) {
					fVar2 = 0.9;
				}
				this.moving = true;
				this.yawVel = this.yawVel + fVar3 * fVar2 * 0.6;
			}
		}
		return;
	}

	private void OnOpened(float degPerSec)
	{
		float fVar1;
		float fVar2;

		fVar2 = degPerSec * 0.05;
		fVar1 = 2.0;
		if ((2.0 <= fVar2) && (fVar1 = fVar2, 14.0 < fVar2)) {
			fVar1 = 14.0;
		}
		this.moving = true;
		this.pitchVel = this.pitchVel - fVar1;
		return;
	}

	private void Update()
	{
		UnityEngine_Quaternion_o *pUVar1;
		float *x;
		uint uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined1 auVar7 [16];
		undefined1 auVar8 [16];
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		bool bVar12;
		bool bVar13;
		UnityEngine_Transform_o *x_00;
		UnityEngine_Transform_o *y;
		UnityEngine_Transform_array *pUVar14;
		UnityEngine_Vector3_array *pUVar15;
		UnityEngine_Quaternion_array *pUVar16;
		UnityEngine_Transform_o *__this_00;
		long lVar17;
		ulong uVar18;
		float fVar19;
		undefined1 auVar20 [16];
		float fVar21;
		float fVar22;
		float fVar23;
		undefined1 auVar24 [16];
		undefined1 auVar25 [16];
		undefined1 auVar26 [16];
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		undefined1 auVar32 [16];
		UnityEngine_Vector3_o UVar33;
		UnityEngine_Vector3_o localPosition;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o localRotation;
		UnityEngine_Vector3_o UStack_70;

		if (((this.moving == false) || (this.restPos == null)) || (fVar19 = UnityEngine_Time.get_deltaTime(), fVar19 <= 0.0)) {
			return;
		}
		fVar30 = this.dampingRatio;
		fVar28 = (this.hz + this.hz) * 3.1415927;
		if (*(int *)&SunsetCourt_RimFlex_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		SunsetCourt_RimFlex.Step(&this.pitch,&this.pitchVel,fVar28,fVar30,fVar19);
		x = &this.yaw;
		SunsetCourt_RimFlex.Step(x,&this.yawVel,fVar28 * 1.3,this.dampingRatio,fVar19);
		fVar30 = this.maxDeg;
		fVar21 = this.pitch;
		fVar19 = -fVar30;
		fVar28 = fVar19;
		if ((fVar19 <= fVar21) && (fVar28 = fVar21, fVar30 < fVar21)) {
			fVar28 = fVar30;
		}
		fVar21 = *x;
		this.pitch = fVar28;
		if ((fVar19 <= fVar21) && (fVar19 = fVar21, fVar30 < fVar21)) {
			fVar19 = fVar30;
		}
		*x = fVar19;
		if ((((ABS(fVar28) < 0.0005) && (ABS(fVar19) < 0.0005)) && (ABS(this.pitchVel) < 0.01)) && (ABS(this.yawVel) < 0.01)) {
			fVar28 = 0.0;
			fVar19 = 0.0;
			this.pitch = 0.0;
			this.pitchVel = 0.0;
			this.yaw = 0.0;
			this.yawVel = 0.0;
			this.moving = false;
		}
		UStack_70.z = 0.0;
		UStack_70.x = fVar28 * 0.017453292;
		UStack_70.y = fVar19 * 0.017453292;
		rotation = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_70);
		fVar21 = rotation.w;
		fVar30 = rotation.z;
		fVar28 = rotation.y;
		fVar19 = rotation.x;
		pUVar14 = this.parts;
		if (pUVar14 != null) {
			lVar17 = 0;
			uVar18 = 0;
			bVar12 = false;
			auVar20._4_4_ = fVar28;
			auVar20._0_4_ = fVar30;
			auVar20._8_4_ = fVar30;
			auVar20._12_4_ = fVar19;
			auVar20 = NEON_rev64(auVar20,4);
			do {
				uVar2 = (uint)pUVar14.Length;
				if ((long)(int)uVar2 <= (long)uVar18) {
					return;
				}
				if (uVar2 <= uVar18) goto LAB_029e74d4;
				__this_00 = pUVar14[uVar18];
				if (!bVar12) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar12 = true;
				}
				bVar13 = UnityEngine_Object.op_Equality(__this_00,null);
				if (!bVar13) {
					if (__this_00 == null) break;
					x_00 = UnityEngine_Transform.get_parent(__this_00);
					y = UnityEngine_Component.get_transform(this);
					bVar13 = UnityEngine_Object.op_Inequality(x_00,y);
					if (!bVar13) {
						pUVar15 = this.restPos;
						if (pUVar15 == null) break;
						if ((uint)pUVar15.Length <= uVar18) {
		LAB_029e74d4:
							ThrowIndexOutOfRangeException();
						}
						fVar27 = (this.pivotLocal).x;
						fVar29 = (this.pivotLocal).y;
						fVar31 = (this.pivotLocal).z;
						UVar33.x = *(float *)((long)&pUVar15[0].x + lVar17) - fVar27;
						UVar33.y = *(float *)((long)&pUVar15[0].y + lVar17) - fVar29;
						UVar33.z = *(float *)((long)&pUVar15[0].z + lVar17) - fVar31;
						UVar33 = UnityEngine_Quaternion.op_Multiply(rotation,UVar33);
						pUVar16 = this.restRot;
						if (pUVar16 == null) break;
						if ((uint)pUVar16.Length <= uVar18) goto LAB_029e74d4;
						localPosition.x = fVar27 + UVar33.x;
						localPosition.y = fVar29 + UVar33.y;
						pUVar1 = pUVar16.m_Items + uVar18;
						uVar5 = pUVar16[uVar18].z;
						uVar6 = pUVar16[uVar18].w;
						uVar3 = pUVar1.x;
						uVar4 = pUVar1.y;
						uVar9 = pUVar1.x;
						uVar10 = pUVar1.y;
						uVar11 = pUVar1.z;
						auVar25._8_4_ = uVar11;
						auVar25._4_4_ = uVar10;
						auVar25._0_4_ = uVar9;
						localPosition.z = fVar31 + UVar33.z;
						fVar22 = (float)uVar4 * fVar21;
						fVar23 = (float)uVar6 * fVar21;
						auVar26._4_4_ = fVar22;
						auVar26._0_4_ = (float)uVar3 * fVar21;
						auVar26._8_4_ = (float)uVar5 * fVar21;
						auVar26._12_4_ = fVar23;
						auVar8._4_4_ = fVar22;
						auVar8._0_4_ = (float)uVar3 * fVar21;
						auVar8._8_4_ = (float)uVar5 * fVar21;
						auVar8._12_4_ = fVar23;
						auVar26 = NEON_ext(auVar26,auVar8,4,1);
						fVar27 = fVar19 * (float)uVar4;
						fVar29 = fVar28 * (float)uVar5;
						fVar31 = fVar28 * (float)uVar4;
						auVar24._4_4_ = uVar6;
						auVar24._0_4_ = uVar6;
						auVar24._8_4_ = uVar6;
						auVar24._12_4_ = uVar6;
						auVar25._12_4_ = uVar6;
						auVar25 = NEON_ext(auVar24,auVar25,4,1);
						auVar32._4_4_ = fVar27;
						auVar32._0_4_ = fVar30 * (float)uVar3;
						auVar32._8_4_ = fVar29;
						auVar32._12_4_ = fVar31;
						auVar7._4_4_ = fVar27;
						auVar7._0_4_ = fVar30 * (float)uVar3;
						auVar7._8_4_ = fVar29;
						auVar7._12_4_ = fVar31;
						auVar32 = NEON_ext(auVar32,auVar7,0xc,1);
						localRotation.z = (auVar26._4_4_ + fVar30 * auVar25._0_4_ + fVar27) - auVar20._0_4_ * (float)uVar3;
						localRotation.y = (fVar22 + fVar28 * auVar25._8_4_ + auVar32._4_4_) - auVar20._8_4_ * (float)uVar5;
						localRotation.x = (auVar26._12_4_ + fVar19 * auVar25._4_4_ + fVar29) - auVar20._4_4_ * (float)uVar4;
						localRotation.w = ((fVar23 - fVar19 * auVar25._12_4_) - fVar31) - auVar20._12_4_ * (float)uVar5;
						UnityEngine_Transform.SetLocalPositionAndRotation(__this_00,localPosition,localRotation);
					}
				}
				pUVar14 = this.parts;
				uVar18 = uVar18 + 1;
				lVar17 = lVar17 + 0xc;
			} while (pUVar14 != null);
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		*(undefined8 *)&(this.pivotLocal).z = 0x40d000003ef0a3d7;
		(this.pivotLocal).x = 0.0;
		(this.pivotLocal).y = 0.2;
		this.dampingRatio = 0.075;
		this.maxDeg = 0.35;
		this.perImpact = 1.1;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}
}

