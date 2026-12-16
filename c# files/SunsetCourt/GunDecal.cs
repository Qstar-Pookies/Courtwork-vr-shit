// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public sealed class GunDecal : MonoBehaviour // TypeDefIndex: 2141
{
	// Fields
	private MeshRenderer r; // 0x20
	private MaterialPropertyBlock block; // 0x28
	private float size; // 0x30
	private float grow; // 0x34
	private float life; // 0x38
	private float age; // 0x3C
	private static readonly int BaseColor; // 0x0

	// Methods

	public void Begin(Material m, float size, float grow, float life)
	{
		bool bVar1;
		UnityEngine_MeshRenderer_o *pUVar2;
		UnityEngine_MaterialPropertyBlock_o *pUVar3;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;
		long lVar5;
		longlong lVar6;
		UnityEngine_MeshRenderer_o **ppUVar7;
		UnityEngine_Object_o *x;
		UnityEngine_MaterialPropertyBlock_o **ppUVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o value;
		UnityEngine_Color_o value_00;

		ppUVar7 = &this.r;
		x = *ppUVar7;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			pUVar2 =  UnityEngine_Component.GetComponent<__Canon>(this,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
			this.r = pUVar2;
			func_0x02614f88(ppUVar7,pUVar2);
		}
		ppUVar8 = &this.block;
		if (*ppUVar8 == null) {
			pUVar3 =  func_0x02615454(UnityEngine_MaterialPropertyBlock_TypeInfo);
			UnityEngine_MaterialPropertyBlock.ctor(pUVar3);
			*ppUVar8 = pUVar3;
			func_0x02614f88(ppUVar8,pUVar3);
		}
		if (*ppUVar7 != null) {
			UnityEngine_Renderer.set_sharedMaterial(*ppUVar7,m);
			this.size = size;
			this.age = 0.0;
			fVar9 = 0.01;
			if (0.01 <= grow) {
				fVar9 = grow;
			}
			this.grow = fVar9;
			this.life = life;
			__this_00 = UnityEngine_Component.get_gameObject(this);
			if (__this_00 != null) {
				UnityEngine_GameObject.SetActive(__this_00,true);
				fVar10 = this.age / this.grow;
				fVar9 = 0.0;
				if ((0.0 <= fVar10) && (fVar9 = fVar10, 1.0 < fVar10)) {
					fVar9 = 1.0;
				}
				fVar10 = (float)func_0x05c33a90(1.0 - fVar9,0x400ccccd);
				fVar10 = 1.0 - fVar10;
				__this_01 = UnityEngine_Component.get_transform(this);
				fVar9 = 0.0;
				if ((0.0 <= fVar10) && (fVar9 = fVar10, 1.0 < fVar10)) {
					fVar9 = 1.0;
				}
				if (__this_01 != null) {
					pIVar4 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
					fVar9 = this.size * (fVar9 * 0.85 + 0.15);
					value.z = *(float *)((long)&pIVar4[1].interfaceType + 4) * fVar9;
					value.y = *(float *)&pIVar4[1].interfaceType * fVar9;
					value.x = *(float *)&pIVar4.field_0xc * fVar9;
					UnityEngine_Transform.set_localScale(__this_01,value);
					fVar10 = (this.life - this.age) / 3.0;
					fVar9 = 0.0;
					if ((0.0 <= fVar10) && (fVar9 = fVar10, 1.0 < fVar10)) {
						fVar9 = 1.0;
					}
					pUVar3 = this.block;
					if (*(int *)&SunsetCourt_GunDecal_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					if (pUVar3 != null) {
						value_00.a = fVar9;
						value_00.b = 1.0;
						value_00.r = 1.0;
						value_00.g = 1.0;
						UnityEngine_MaterialPropertyBlock.SetColor(pUVar3,*(int *)&SunsetCourt_GunDecal_TypeInfo.interfaceOffsets.interfaceType, value_00);
						pUVar2 = this.r;
						if (pUVar2 != null) {
							pUVar3 = this.block;
							if (pUVar2 == null) {
								ThrowNullReferenceException(0,pUVar3,0);
							}
							lVar5 = pUVar2.m_CachedPtr;
							if (lVar5 == 0) {
								FUN_05931ee8(pUVar2,0);
							}
							lVar6 = 0;
							if (pUVar3 != null) {
								lVar6 = pUVar3.m_Ptr;
							}
							if (pcRam00000000063b8c98 == (code *)0x0) {
								pcRam00000000063b8c98 = (code *)func_0x02614fa0(&UNK_01131bf5 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
							}
							(*pcRam00000000063b8c98)(lVar5,lVar6);
							return;
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_MeshRenderer_o *pUVar2;
		UnityEngine_GameObject_o *pUVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		undefined8 uVar4;
		undefined8 extraout_x1_01;
		undefined8 extraout_x1_02;
		Il2CppRuntimeInterfaceOffsetPair *pIVar5;
		long lVar6;
		UnityEngine_MaterialPropertyBlock_o *pUVar7;
		longlong lVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o value;
		UnityEngine_Color_o value_00;

		fVar10 = this.age;
		fVar9 = UnityEngine_Time.get_deltaTime();
		fVar10 = fVar10 + fVar9;
		this.age = fVar10;
		if (this.life <= fVar10) {
			method_00 = extraout_x1;
			if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				method_00 = extraout_x1_00;
			}
			SunsetCourt_GunBlood.Gone(this,method_00);
			pUVar3 = UnityEngine_Component.get_gameObject(this);
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			uVar4 = 0;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				uVar4 = extraout_x1_02;
			}
			lVar8 = 0;
			if (pUVar3 != null) {
				lVar8 = pUVar3.m_CachedPtr;
			}
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pcRam00000000063b9db8 == (code *)0x0) {
				pcRam00000000063b9db8 = (code *)func_0x02614fa0(&UNK_011474be /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			(*pcRam00000000063b9db8)(0,lVar8);
			return;
		}
		fVar9 = this.grow + 0.1;
		bVar1 = true;
		if ((fVar10 <= this.life + -3.0) && (bVar1 = false, !NAN(fVar10) && !NAN(fVar9))) {
			bVar1 = fVar10 < fVar9;
		}
		if (!bVar1) {
			return;
		}
		fVar10 = this.age / this.grow;
		fVar9 = 0.0;
		if ((0.0 <= fVar10) && (fVar9 = fVar10, 1.0 < fVar10)) {
			fVar9 = 1.0;
		}
		fVar10 = (float)func_0x05c33a90(1.0 - fVar9,0x400ccccd);
		fVar10 = 1.0 - fVar10;
		__this_00 = UnityEngine_Component.get_transform(this);
		fVar9 = 0.0;
		if ((0.0 <= fVar10) && (fVar9 = fVar10, 1.0 < fVar10)) {
			fVar9 = 1.0;
		}
		if (__this_00 != null) {
			pIVar5 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			fVar9 = this.size * (fVar9 * 0.85 + 0.15);
			value.z = *(float *)((long)&pIVar5[1].interfaceType + 4) * fVar9;
			value.y = *(float *)&pIVar5[1].interfaceType * fVar9;
			value.x = *(float *)&pIVar5.field_0xc * fVar9;
			UnityEngine_Transform.set_localScale(__this_00,value);
			fVar10 = (this.life - this.age) / 3.0;
			fVar9 = 0.0;
			if ((0.0 <= fVar10) && (fVar9 = fVar10, 1.0 < fVar10)) {
				fVar9 = 1.0;
			}
			pUVar7 = this.block;
			if (*(int *)&SunsetCourt_GunDecal_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pUVar7 != null) {
				value_00.a = fVar9;
				value_00.b = 1.0;
				value_00.r = 1.0;
				value_00.g = 1.0;
				UnityEngine_MaterialPropertyBlock.SetColor(pUVar7,*(int *)&SunsetCourt_GunDecal_TypeInfo.interfaceOffsets.interfaceType, value_00);
				pUVar2 = this.r;
				if (pUVar2 != null) {
					pUVar7 = this.block;
					if (pUVar2 == null) {
						ThrowNullReferenceException(0,pUVar7,0);
					}
					lVar6 = pUVar2.m_CachedPtr;
					if (lVar6 == 0) {
						FUN_05931ee8(pUVar2,0);
					}
					lVar8 = 0;
					if (pUVar7 != null) {
						lVar8 = pUVar7.m_Ptr;
					}
					if (pcRam00000000063b8c98 == (code *)0x0) {
						pcRam00000000063b8c98 = (code *)func_0x02614fa0(&UNK_01131bf5 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
					}
					(*pcRam00000000063b8c98)(lVar6,lVar8);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Apply()
	{
		UnityEngine_Transform_o *__this_00;
		UnityEngine_MeshRenderer_o *pUVar1;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;
		long lVar3;
		UnityEngine_MaterialPropertyBlock_o *pUVar4;
		longlong lVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o value;
		UnityEngine_Color_o value_00;
		undefined1 auVar8 [16];

		auVar8._8_8_ = method;
		auVar8._0_8_ = this;
		fVar7 = this.age / this.grow;
		fVar6 = 0.0;
		if ((0.0 <= fVar7) && (fVar6 = fVar7, 1.0 < fVar7)) {
			fVar6 = 1.0;
		}
		fVar7 = (float)func_0x05c33a90(1.0 - fVar6,0x400ccccd,auVar8._0_8_,auVar8._8_8_);
		fVar7 = 1.0 - fVar7;
		__this_00 = UnityEngine_Component.get_transform(this);
		fVar6 = 0.0;
		if ((0.0 <= fVar7) && (fVar6 = fVar7, 1.0 < fVar7)) {
			fVar6 = 1.0;
		}
		if (__this_00 != null) {
			pIVar2 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			fVar6 = this.size * (fVar6 * 0.85 + 0.15);
			value.z = *(float *)((long)&pIVar2[1].interfaceType + 4) * fVar6;
			value.y = *(float *)&pIVar2[1].interfaceType * fVar6;
			value.x = *(float *)&pIVar2.field_0xc * fVar6;
			UnityEngine_Transform.set_localScale(__this_00,value);
			fVar7 = (this.life - this.age) / 3.0;
			fVar6 = 0.0;
			if ((0.0 <= fVar7) && (fVar6 = fVar7, 1.0 < fVar7)) {
				fVar6 = 1.0;
			}
			pUVar4 = this.block;
			if (*(int *)&SunsetCourt_GunDecal_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pUVar4 != null) {
				value_00.a = fVar6;
				value_00.b = 1.0;
				value_00.r = 1.0;
				value_00.g = 1.0;
				UnityEngine_MaterialPropertyBlock.SetColor(pUVar4,*(int *)&SunsetCourt_GunDecal_TypeInfo.interfaceOffsets.interfaceType, value_00);
				pUVar1 = this.r;
				if (pUVar1 != null) {
					pUVar4 = this.block;
					if (pUVar1 == null) {
						ThrowNullReferenceException(0,pUVar4,0);
					}
					lVar3 = pUVar1.m_CachedPtr;
					if (lVar3 == 0) {
						FUN_05931ee8(pUVar1,0);
					}
					lVar5 = 0;
					if (pUVar4 != null) {
						lVar5 = pUVar4.m_Ptr;
					}
					if (pcRam00000000063b8c98 == (code *)0x0) {
						pcRam00000000063b8c98 = (code *)func_0x02614fa0(&UNK_01131bf5 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
					}
					(*pcRam00000000063b8c98)(lVar3,lVar5);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		int index;
		Il2CppClass *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo_35D55F4 *method_00;

		if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GunBlood_TypeInfo,method);
			method = extraout_x1_01;
		}
		if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GunBlood_TypeInfo,method);
		}
		__this_00 = SunsetCourt_GunBlood_TypeInfo.interfaceOffsets.interfaceType;
		if (__this_00 != null) {
			method_00 = 0x0;
			index = FUN_0332e630(__this_00.name,this,0,*(undefined4 *)&__this_00.namespaze, *(undefined8 *) (*(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<GunDecal>_Remove__ + 0x38) + 0xa8) + 0x38) + 0x110));
			if (-1 < index) {
				System_Collections_Generic_List<__Canon>.RemoveAt(__this_00,index,method_00);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_BaseColor");
		*(int *)&SunsetCourt_GunDecal_TypeInfo.interfaceOffsets.interfaceType = iVar1;
		return;
	}
}

