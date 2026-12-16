// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public sealed class GunGib : MonoBehaviour // TypeDefIndex: 2155
{
	// Fields
	private const float Life = 5;
	private const float FadeTime = 0.9;
	private float born; // 0x20
	private float bleed; // 0x24
	private float nextDrop; // 0x28
	private int splats; // 0x2C
	private Rigidbody rb; // 0x30
	private Mesh owned; // 0x38
	private Vector3 size; // 0x40

	// Methods

	public void Begin(float bleed, Mesh owned)
	{
		UnityEngine_Rigidbody_o *pUVar1;
		UnityEngine_Transform_o *__this_00;
		float fVar2;
		UnityEngine_Vector3_o UVar3;

		fVar2 = UnityEngine_Time.get_time();
		this.born = fVar2;
		this.bleed = bleed;
		this.owned = owned;
		func_0x02614f88(&this.owned,owned);
		pUVar1 =  UnityEngine_Component.GetComponent<__Canon>(this, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
		this.rb = pUVar1;
		func_0x02614f88();
		__this_00 = UnityEngine_Component.get_transform(this);
		if (__this_00 != null) {
			UVar3 = UnityEngine_Transform.get_localScale(__this_00);
			(this.size).x = UVar3.x;
			(this.size).y = UVar3.y;
			(this.size).z = UVar3.z;
			return;
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		UnityEngine_Object_c *pUVar1;
		bool bVar2;
		ulong uVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Rigidbody_o *pUVar5;
		UnityEngine_GameObject_o *pUVar6;
		undefined8 uVar7;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		Il2CppRuntimeInterfaceOffsetPair *pIVar8;
		Il2CppClass *pIVar9;
		longlong lVar10;
		UnityEngine_Object_o *pUVar11;
		long lVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_ParticleSystem_EmitParams_o UStack_180;

		fVar13 = UnityEngine_Time.get_time();
		fVar13 = fVar13 - this.born;
		if (5.0 <= fVar13) {
			pUVar6 = UnityEngine_Component.get_gameObject(this);
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			uVar7 = 0;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				uVar7 = extraout_x1_00;
			}
			lVar10 = 0;
			if (pUVar6 != null) {
				lVar10 = pUVar6.m_CachedPtr;
			}
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pcRam00000000063b9db8 == (code *)0x0) {
				pcRam00000000063b9db8 = (code *)func_0x02614fa0(&UNK_011474be /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			(*pcRam00000000063b9db8)(0,lVar10);
			return;
		}
		if (fVar13 <= 4.1) {
			if (3.5 <= fVar13) {
				return;
			}
			fVar14 = UnityEngine_Time.get_time();
			if (fVar14 < this.nextDrop) {
				return;
			}
			if (this.bleed <= 0.0) {
				return;
			}
			fVar13 = fVar13 / 3.5;
			fVar14 = 0.0;
			if ((0.0 <= fVar13) && (fVar14 = fVar13, 1.0 < fVar13)) {
				fVar14 = 1.0;
			}
			fVar16 = this.bleed * (fVar14 * -39.0 + 45.0);
			fVar14 = UnityEngine_Time.get_time();
			pUVar1 = UnityEngine_Object_TypeInfo;
			pUVar11 = this.rb;
			fVar13 = 1.0;
			if (1.0 <= fVar16) {
				fVar13 = fVar16;
			}
			this.nextDrop = fVar14 + 1.0 / fVar13;
			if (*(int *)&pUVar1.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar11,null);
			if (bVar2) {
				if (this.rb == null) goto LAB_02ab2edc;
				UVar18 = UnityEngine_Rigidbody.get_linearVelocity(this.rb);
				fVar13 = UVar18.x * 0.25;
				fVar14 = UVar18.y * 0.25;
				fVar16 = UVar18.z * 0.25;
			}
			else {
				pIVar8 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				fVar13 = *(float *)&pIVar8.interfaceType;
				fVar14 = *(float *)((long)&pIVar8.interfaceType + 4);
				fVar16 = (float)pIVar8.offset;
			}
			pUVar4 = UnityEngine_Component.get_transform(this);
			if (pUVar4 != null) {
				UVar18 = UnityEngine_Transform.get_position(pUVar4);
				UVar19 = UnityEngine_Random.get_insideUnitSphere();
				UVar20 = UnityEngine_Random.get_insideUnitSphere();
				fVar15 = UnityEngine_Random.Range(0.008,0.02);
				fVar17 = 0.5;
				if (0.5 <= this.bleed) {
					fVar17 = this.bleed;
				}
				if (*(int *)&SunsetCourt_GunGibs_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (*(int *)&SunsetCourt_GunGibs_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pIVar9 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[9].interfaceType;
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(pIVar9,null);
				if (!bVar2) {
					func_0x05c33a50(&UStack_180.m_StartLifetimeSet,0,0x90);
					value.y = UVar18.y + UVar19.y * 0.05;
					value.x = UVar18.x + UVar19.x * 0.05;
					value.z = UVar18.z + UVar19.z * 0.05;
					UnityEngine_ParticleSystem_EmitParams.set_position(&UStack_180.m_StartLifetimeSet,value);
					UVar18.y = fVar14 + UVar20.y * 0.6;
					UVar18.x = fVar13 + UVar20.x * 0.6;
					UVar18.z = fVar16 + UVar20.z * 0.6;
					UnityEngine_ParticleSystem_EmitParams.set_velocity(&UStack_180.m_StartLifetimeSet,UVar18);
					UnityEngine_ParticleSystem_EmitParams.set_startSize(&UStack_180.m_StartLifetimeSet, fVar15 * fVar17);
					UnityEngine_ParticleSystem_EmitParams.set_startLifetime(&UStack_180.m_StartLifetimeSet,1.4);
					fVar14 = UnityEngine_Random.get_value();
					fVar13 = 0.0;
					if ((0.0 <= fVar14) && (fVar13 = fVar14, 1.0 < fVar14)) {
						fVar13 = 1.0;
					}
					uVar3 = func_0x02793148(fVar13 * -0.22 + 0.5,fVar13 * -0.01 + 0.02,fVar13 * -0.015 + 0.03, fVar13 * 0.0 + 1.0,0);
					UnityEngine_ParticleSystem_EmitParams.set_startColor(&UStack_180.m_StartLifetimeSet, (UnityEngine_Color32_o)(uVar3 & 0xffffffff));
					pIVar9 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[9].interfaceType;
					func_0x05c33a00(&UStack_180,&UStack_180.m_StartLifetimeSet,0x90);
					UnityEngine_ParticleSystem.Emit(pIVar9,&UStack_180,1);
				}
				return;
			}
		}
		else {
			pUVar4 = UnityEngine_Component.get_transform(this);
			if (pUVar4 != null) {
				fVar13 = (5.0 - fVar13) / 0.9;
				UVar19.z = fVar13 * (this.size).z;
				UVar19.y = fVar13 * (this.size).y;
				UVar19.x = fVar13 * (this.size).x;
				UnityEngine_Transform.set_localScale(pUVar4,UVar19);
				pUVar11 = this.rb;
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar11,null);
				if (!bVar2) {
					return;
				}
				if (this.rb != null) {
					bVar2 = UnityEngine_Rigidbody.get_isKinematic(this.rb);
					if (bVar2) {
						return;
					}
					pUVar5 = this.rb;
					if (pUVar5 != null) {
						if (pUVar5 == null) {
							ThrowNullReferenceException(0,1,0);
						}
						lVar12 = pUVar5.m_CachedPtr;
						if (lVar12 != 0) {
							if (pcRam00000000063bc4e8 == (code *)0x0) {
								pcRam00000000063bc4e8 = (code *)func_0x02614fa0(&UNK_01152c9a /* constant table: int[] {1953066581, 1735279993, 778399337, 1768384850} */);
							}
							(*pcRam00000000063bc4e8)(lVar12,1);
							return;
						}
						FUN_05931ee8(pUVar5,0);
					}
				}
			}
		}
		LAB_02ab2edc:
		ThrowNullReferenceException();
	}

	private void OnCollisionEnter(Collision c)
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Collider_o *__this_00;
		UnityEngine_Object_o *x;
		UnityEngine_AudioClip_o *clip;
		float fVar3;
		float fVar4;
		float pitch;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_ContactPoint_o UStack_b0;
		float fStack_6c;
		float fStack_68;
		float fStack_64;

		fStack_64 = 0.0;
		if (this.splats < 3) {
			if (c == null) {
		LAB_02ab31b4:
				ThrowNullReferenceException();
			}
			iVar2 = UnityEngine_Collision.get_contactCount(c);
			if (iVar2 != 0) {
				UVar5 = UnityEngine_Collision.get_relativeVelocity(c);
				fStack_68 = UVar5.y;
				fStack_6c = UVar5.x;
				if (2.0 <= UVar5.z * UVar5.z + fStack_6c * fStack_6c + fStack_68 * fStack_68) {
					__this_00 = UnityEngine_Collision.get_collider(c);
					if (__this_00 == null) goto LAB_02ab31b4;
					x =  UnityEngine_Component.GetComponentInParent<__Canon>(__this_00,  Method_UnityEngine_Component_GetComponentInParent<GunGib>__);
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(x,null);
					if (!bVar1) {
						UnityEngine_Collision.GetContact(&UStack_b0,c,0);
						this.splats = this.splats + 1;
						fVar3 = UnityEngine_Random.Range(0.2,0.55);
						fVar4 = 0.4;
						if (0.4 <= this.bleed) {
							fVar4 = this.bleed;
						}
						if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						UVar5.y = UStack_b0.m_Normal.y;
						UVar5.x = UStack_b0.m_Normal.x;
						UVar5.z = UStack_b0.m_Normal.z;
						SunsetCourt_GunBlood.Splat(UStack_b0.m_Point,UVar5,fVar3 * fVar4,0.05);
						if (*(int *)&SunsetCourt_GunGibs_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar1 = SunsetCourt_GunGibs.SplatSoundNow();
						if (bVar1) {
							if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							clip = SunsetCourt_GunFx.get_SplatSound();
							UVar5 = UnityEngine_Collision.get_relativeVelocity(c);
							fStack_64 = UVar5.z;
							fStack_68 = UVar5.y;
							fStack_6c = UVar5.x;
							fVar4 = (float)func_0x02822268(&fStack_6c,0);
							fVar3 = fVar4 * 0.06 + 0.2;
							fVar4 = 0.0;
							if ((0.0 <= fVar3) && (fVar4 = fVar3, 1.0 < fVar3)) {
								fVar4 = 1.0;
							}
							fVar3 = 0.4;
							if (0.4 <= this.bleed) {
								fVar3 = this.bleed;
							}
							pitch = UnityEngine_Random.Range(0.85,1.15);
							SunsetCourt_GunFx.PlayAt(clip,UStack_b0.m_Point,fVar4 * fVar3,pitch,40.0);
						}
					}
				}
			}
		}
		return;
	}

	private void OnDestroy()
	{
		bool bVar1;
		UnityEngine_Mesh_o *pUVar2;
		MethodInfo *extraout_x1;
		undefined8 uVar3;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		longlong lVar4;
		UnityEngine_Object_o *x;

		x = this.owned;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pUVar2 = this.owned;
			uVar3 = 0;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				uVar3 = extraout_x1_01;
			}
			lVar4 = 0;
			if (pUVar2 != null) {
				lVar4 = pUVar2.m_CachedPtr;
			}
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pcRam00000000063b9db8 == (code *)0x0) {
				pcRam00000000063b9db8 = (code *)func_0x02614fa0(&UNK_011474be /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			(*pcRam00000000063b9db8)(0,lVar4);
			return;
		}
		return;
	}

	public void .ctor()
	{
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}
}

