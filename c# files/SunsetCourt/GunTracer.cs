// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public sealed class GunTracer : MonoBehaviour // TypeDefIndex: 2145
{
	// Fields
	private static readonly List<GunTracer> pool; // 0x0
	private static Material mat; // 0x8
	private LineRenderer line; // 0x20
	private Vector3 a; // 0x28
	private Vector3 b; // 0x34
	private float t; // 0x40
	private float len; // 0x44
	private const float Speed = 212.5;

	// Methods

	public static void Show(Vector3 from, Vector3 to)
	{
		uint uVar1;
		SunsetCourt_GunTracer_c *pSVar2;
		MethodInfo *pMVar3;
		char cVar4;
		bool bVar5;
		bool bVar6;
		Il2CppClass *pIVar7;
		UnityEngine_GameObject_o *pUVar8;
		UnityEngine_Transform_o *this;
		UnityEngine_Transform_o *pUVar9;
		System_Object_array *__this_00;
		UnityEngine_LineRenderer_o *pUVar10;
		UnityEngine_Texture_o *tex;
		UnityEngine_Material_o *pUVar11;
		MethodInfo *method_00;
		MethodInfo *in_x4;
		char *pcVar12;
		UnityEngine_LineRenderer_o **ppUVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Color_o value;
		UnityEngine_Color_o value_00;
		undefined1 auStack_98 [8];
		void *pvStack_90;
		char cStack_88;
		undefined7 uStack_87;
		System_Collections_Generic_List_T__c *pSStack_80;
		void *pvStack_78;
		System_Object_array *pSStack_70;

		pSStack_80 = 0x0;
		pvStack_78 = (void *)0x0;
		pSStack_70 = 0x0;
		if (*(int *)&SunsetCourt_GunTracer_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar7 = SunsetCourt_GunTracer_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar7 == null) goto LAB_02aa4d30;
		System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_98, pIVar7,null);
		pSStack_70 = CONCAT71(uStack_87,cStack_88);
		bVar6 = false;
		cStack_88 = '\0';
		pvStack_78 = pvStack_90;
		pSStack_80 = auStack_98;
		pvStack_90 = (void *)0x0;
		auStack_98 = (undefined1  [8])&stack0xffffffffffffff80;
		do {
			do {
				bVar5 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(&stack0xffffffffffffff80,null);
				__this_00 = pSStack_70;
				if (!bVar5) {
					__this_00 = 0x0;
					goto LAB_02aa49a8;
				}
				if (!bVar6) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar6 = true;
				}
				bVar5 = UnityEngine_Object.op_Inequality(__this_00,null);
			} while (!bVar5);
			pUVar8 = UnityEngine_Component.get_gameObject(__this_00);
			bVar5 = UnityEngine_GameObject.get_activeSelf(pUVar8);
		} while (bVar5);
		LAB_02aa49a8:
		System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_98,null);
		if (cStack_88 != '\0') {
			FUN_0264fc44();
		}
		if ((!bVar6) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
			func_0x02615088();
		}
		bVar6 = UnityEngine_Object.op_Equality(__this_00,null);
		if (bVar6) {
			pIVar7 = SunsetCourt_GunTracer_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar7 == null) goto LAB_02aa4d30;
			if (0xf < *(int *)&pIVar7.namespaze) {
				return;
			}
			pUVar8 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar8,"Tracer");
			if (pUVar8 == null) goto LAB_02aa4d30;
			this = UnityEngine_GameObject.get_transform(pUVar8);
			pUVar9 = this;
			if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
				pUVar9 = func_0x02615088(SunsetCourt_GunFx_TypeInfo);
			}
			pUVar9 = SunsetCourt_GunFx.get_Root(pUVar9);
			if (this == null) goto LAB_02aa4d30;
			UnityEngine_Transform.SetParent(this,pUVar9,false);
			__this_00 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar8, Method_UnityEngine_GameObject_AddComponent<GunTracer>__);
			pUVar10 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar8, Method_UnityEngine_GameObject_AddComponent<LineRenderer>__);
			if (__this_00 == null) goto LAB_02aa4d30;
			ppUVar13 = (UnityEngine_LineRenderer_o **)__this_00.m_Items;
			*ppUVar13 = pUVar10;
			func_0x02614f88(ppUVar13,pUVar10);
			bVar6 = UnityEngine_Object.op_Equality(*(UnityEngine_Object_o **) &SunsetCourt_GunTracer_TypeInfo.interfaceOffsets.offset, 0x0);
			if (bVar6) {
				tex = SunsetCourt_GunFx.get_Spark(0x1);
				pUVar11 = SunsetCourt_GunFx.Mat(tex,true,true,0xbc3,in_x4);
				pSVar2 = SunsetCourt_GunTracer_TypeInfo;
				*(UnityEngine_Material_o **)&SunsetCourt_GunTracer_TypeInfo.interfaceOffsets.offset = pUVar11;
				func_0x02614f88(&pSVar2.interfaceOffsets.offset,pUVar11);
			}
			if (*ppUVar13 == null) goto LAB_02aa4d30;
			UnityEngine_Renderer.set_sharedMaterial(*ppUVar13, *(UnityEngine_Material_o **)&SunsetCourt_GunTracer_TypeInfo.interfaceOffsets.offset);
			if (*ppUVar13 == null) goto LAB_02aa4d30;
			UnityEngine_LineRenderer.set_positionCount(*ppUVar13,2);
			if (*ppUVar13 == null) goto LAB_02aa4d30;
			UnityEngine_LineRenderer.set_useWorldSpace(*ppUVar13,true);
			if (*ppUVar13 == null) goto LAB_02aa4d30;
			UnityEngine_LineRenderer.set_startWidth(*ppUVar13,0.022);
			if (*ppUVar13 == null) goto LAB_02aa4d30;
			UnityEngine_LineRenderer.set_endWidth(*ppUVar13,0.008);
			if (*ppUVar13 == null) goto LAB_02aa4d30;
			value.b = 0.2;
			value.a = 1.0;
			value.r = 1.0;
			value.g = 0.45;
			UnityEngine_LineRenderer.set_startColor(*ppUVar13,value);
			if (*ppUVar13 == null) goto LAB_02aa4d30;
			value_00.b = 0.6;
			value_00.a = 1.0;
			value_00.r = 1.0;
			value_00.g = 0.85;
			UnityEngine_LineRenderer.set_endColor(*ppUVar13,value_00);
			if (*ppUVar13 == null) goto LAB_02aa4d30;
			UnityEngine_Renderer.set_shadowCastingMode(*ppUVar13,0);
			if (*ppUVar13 == null) goto LAB_02aa4d30;
			UnityEngine_Renderer.set_receiveShadows(*ppUVar13,false);
			pMVar3 = Method_System_Collections_Generic_List<GunTracer>_Add__;
			pIVar7 = SunsetCourt_GunTracer_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar7 == null) goto LAB_02aa4d30;
			pcVar12 = pIVar7.name;
			*(int *)((long)&pIVar7.namespaze + 4) = *(int *)((long)&pIVar7.namespaze + 4) + 1;
			if (pcVar12 == (char *)0x0) goto LAB_02aa4d30;
			uVar1 = *(uint *)&pIVar7.namespaze;
			if (uVar1 < *(uint *)(pcVar12 + 0x18)) {
				*(uint *)&pIVar7.namespaze = uVar1 + 1;
				*(System_Object_array **)(pcVar12 + (long)(int)uVar1 * 8 + 0x20) = __this_00;
				func_0x02614f88(pcVar12 + (long)(int)uVar1 * 8 + 0x20,__this_00);
			}
			else {
				System_Collections_Generic_List<__Canon>.AddWithResize(pIVar7,__this_00, *(MethodInfo_35D41F4 **)(*(long *)(pMVar3 + 0x38) + 0x58));
			}
		}
		else if (__this_00 == null) goto LAB_02aa4d30;
		((__this_00.m_Items + 1)).x = from.x;
		*(float *)((long)__this_00.m_Items + 0xc) = from.y;
		cVar4 = cRam000000000639d59f;
		*(float *)(__this_00.m_Items + 2) = from.z;
		(((long)__this_00.m_Items + 0x14)).x = to.x;
		*(float *)(__this_00.m_Items + 3) = to.y;
		*(float *)((long)__this_00.m_Items + 0x1c) = to.z;
		*(float *)(__this_00.m_Items + 4) = 0.0;
		if (cVar4 == '\0') {
			func_0x02614fd4(&System_Math_TypeInfo);
			cRam000000000639d59f = '\x01';
		}
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar14 = from.x - to.x;
		fVar15 = from.y - to.y;
		fVar16 = from.z - to.z;
		*(float *)((long)__this_00.m_Items + 0x24) = SQRT(fVar16 * fVar16 + fVar14 * fVar14 + fVar15 * fVar15);
		pUVar8 = UnityEngine_Component.get_gameObject(__this_00);
		if (pUVar8 != null) {
			UnityEngine_GameObject.SetActive(pUVar8,true);
			SunsetCourt_GunTracer.Step(__this_00,0.0,method_00);
			return;
		}
		LAB_02aa4d30:
		ThrowNullReferenceException();
	}

	private void Update()
	{
		UnityEngine_GameObject_o *pUVar1;
		UnityEngine_LineRenderer_o *pUVar2;
		long lVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined8 uVar15;
		UnityEngine_Vector3_o position;
		undefined8 uStack_30;
		undefined8 uStack_28;

		fVar5 = UnityEngine_Time.get_deltaTime();
		fVar6 = this.len;
		fVar5 = this.t + fVar5;
		this.t = fVar5;
		fVar4 = fVar5 * 212.5 + 0.4;
		fVar5 = fVar6;
		if (fVar4 <= fVar6) {
			fVar5 = fVar4;
		}
		fVar4 = 0.0;
		if (0.0 <= fVar5 + -1.6) {
			fVar4 = fVar5 + -1.6;
		}
		if (fVar6 + -0.01 <= fVar4) {
			pUVar1 = UnityEngine_Component.get_gameObject(this);
			if (pUVar1 != null) {
				if (pUVar1 == null) {
					ThrowNullReferenceException(0,0,0);
				}
				lVar3 = pUVar1.m_CachedPtr;
				if (lVar3 == 0) {
					FUN_05931ee8(pUVar1,0);
				}
				if (pcRam00000000063b9c08 == (code *)0x0) {
					pcRam00000000063b9c08 = (code *)func_0x02614fa0(&UNK_0119c57f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				(*pcRam00000000063b9c08)(lVar3,0);
				return;
			}
		}
		else {
			if (fVar6 <= 0.0001) {
				uVar15 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[4].offset;
				fVar6 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[5].interfaceType;
			}
			else {
				uVar9 = (this.b).x;
				uVar11 = (this.b).y;
				uVar13 = (this.a).x;
				uVar14 = (this.a).y;
				uVar15 = CONCAT44(((float)uVar11 - (float)uVar14) / fVar6, ((float)uVar9 - (float)uVar13) / fVar6);
				fVar6 = ((this.b).z - (this.a).z) / fVar6;
			}
			uStack_28 = 0;
			uStack_30 = (ulong)(uint)fVar5;
			if (this.line != null) {
				fVar5 = (float)((ulong)uVar15 >> 0x20);
				uVar10 = (this.a).x;
				uVar12 = (this.a).y;
				position.x = (float)uVar15 * fVar4 + (float)uVar10;
				position.z = fVar4 * fVar6 + (this.a).z;
				position.y = fVar5 * fVar4 + (float)uVar12;
				UnityEngine_LineRenderer.SetPosition(this.line,0,position);
				pUVar2 = this.line;
				if (pUVar2 != null) {
					uVar7 = (this.a).x;
					uVar8 = (this.a).y;
					fVar4 = (float)uStack_30;
					uStack_30 = CONCAT44((float)uVar15 * fVar4 + (float)uVar7,fVar4);
					uStack_28 = CONCAT44(fVar4 * fVar6 + (this.a).z,fVar5 * fVar4 + (float)uVar8);
					if (pUVar2 == null) {
						ThrowNullReferenceException(0,1,0);
					}
					lVar3 = pUVar2.m_CachedPtr;
					if (lVar3 == 0) {
						FUN_05931ee8(pUVar2,0);
					}
					if (pcRam00000000063b8ba0 == (code *)0x0) {
						pcRam00000000063b8ba0 = (code *)func_0x02614fa0(&UNK_0114c04f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701734732} */);
					}
					(*pcRam00000000063b8ba0)(lVar3,1,(long)&uStack_30 + 4);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Step(float dt)
	{
		UnityEngine_GameObject_o *pUVar1;
		UnityEngine_LineRenderer_o *pUVar2;
		long lVar3;
		float fVar4;
		float fVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		float fVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined8 uVar15;
		UnityEngine_Vector3_o position;
		undefined8 uStack_30;
		undefined8 uStack_28;

		fVar5 = this.len;
		fVar8 = this.t + dt;
		this.t = fVar8;
		fVar4 = fVar8 * 212.5 + 0.4;
		fVar8 = fVar5;
		if (fVar4 <= fVar5) {
			fVar8 = fVar4;
		}
		fVar4 = 0.0;
		if (0.0 <= fVar8 + -1.6) {
			fVar4 = fVar8 + -1.6;
		}
		if (fVar5 + -0.01 <= fVar4) {
			pUVar1 = UnityEngine_Component.get_gameObject(this);
			if (pUVar1 != null) {
				if (pUVar1 == null) {
					ThrowNullReferenceException(0,0,0);
				}
				lVar3 = pUVar1.m_CachedPtr;
				if (lVar3 == 0) {
					FUN_05931ee8(pUVar1,0);
				}
				if (pcRam00000000063b9c08 == (code *)0x0) {
					pcRam00000000063b9c08 = (code *)func_0x02614fa0(&UNK_0119c57f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				(*pcRam00000000063b9c08)(lVar3,0);
				return;
			}
		}
		else {
			if (fVar5 <= 0.0001) {
				uVar15 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[4].offset;
				fVar5 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[5].interfaceType;
			}
			else {
				uVar9 = (this.b).x;
				uVar11 = (this.b).y;
				uVar13 = (this.a).x;
				uVar14 = (this.a).y;
				uVar15 = CONCAT44(((float)uVar11 - (float)uVar14) / fVar5, ((float)uVar9 - (float)uVar13) / fVar5);
				fVar5 = ((this.b).z - (this.a).z) / fVar5;
			}
			uStack_28 = 0;
			uStack_30 = (ulong)(uint)fVar8;
			if (this.line != null) {
				fVar8 = (float)((ulong)uVar15 >> 0x20);
				uVar10 = (this.a).x;
				uVar12 = (this.a).y;
				position.x = (float)uVar15 * fVar4 + (float)uVar10;
				position.z = fVar4 * fVar5 + (this.a).z;
				position.y = fVar8 * fVar4 + (float)uVar12;
				UnityEngine_LineRenderer.SetPosition(this.line,0,position);
				pUVar2 = this.line;
				if (pUVar2 != null) {
					uVar6 = (this.a).x;
					uVar7 = (this.a).y;
					fVar4 = (float)uStack_30;
					uStack_30 = CONCAT44((float)uVar15 * fVar4 + (float)uVar6,fVar4);
					uStack_28 = CONCAT44(fVar4 * fVar5 + (this.a).z,fVar8 * fVar4 + (float)uVar7);
					if (pUVar2 == null) {
						ThrowNullReferenceException(0,1,0);
					}
					lVar3 = pUVar2.m_CachedPtr;
					if (lVar3 == 0) {
						FUN_05931ee8(pUVar2,0);
					}
					if (pcRam00000000063b8ba0 == (code *)0x0) {
						pcRam00000000063b8ba0 = (code *)func_0x02614fa0(&UNK_0114c04f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701734732} */);
					}
					(*pcRam00000000063b8ba0)(lVar3,1,(long)&uStack_30 + 4);
					return;
				}
			}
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
		Il2CppClass *this;

		this = func_0x02615454(System_Collections_Generic_List<GunTracer>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(this, Method_System_Collections_Generic_List<GunTracer>__ctor__);
		SunsetCourt_GunTracer_TypeInfo.interfaceOffsets.interfaceType = this;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)SunsetCourt_GunTracer_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_GunTracer_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}
}

