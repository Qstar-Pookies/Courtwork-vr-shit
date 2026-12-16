// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public static class GunBlood // TypeDefIndex: 2140
{
	// Fields
	private const int Max = 90;
	private static readonly List<GunDecal> live; // 0x0
	private static readonly RaycastHit[] hits; // 0x8
	private static Mesh quad; // 0x10
	private static Material poolMat; // 0x18
	private static Material splatMat; // 0x20
	private static Material scorchMat; // 0x28
	private static Material[] stainMats; // 0x30

	// Methods

	private static void Ensure()
	{
		SunsetCourt_GunBlood_c *pSVar1;
		bool bVar2;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_GunBlood_TypeInfo.interfaceOffsets[1].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
		if (bVar2) {
			return;
		}
		pIVar3 = func_0x02615454(UnityEngine_Mesh_TypeInfo);
		UnityEngine_Mesh.ctor(pIVar3);
		if (pIVar3 != null) {
			UnityEngine_Object.set_name(pIVar3,"DecalQuad");
			pSVar1 = SunsetCourt_GunBlood_TypeInfo;
			SunsetCourt_GunBlood_TypeInfo.interfaceOffsets[1].interfaceType = pIVar3;
			if (iRam00000000065d2fc8 != 0) {
				func_0x027089a0(1L << ((ulong)(pSVar1.interfaceOffsets + 1) >> 0xc & 0x3f), ((ulong)(pSVar1.interfaceOffsets + 1) >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public static bool World(Vector3 from, Vector3 dir, float max, out RaycastHit hit)
	{
		undefined8 *puVar1;
		bool bVar2;
		char cVar3;
		bool bVar4;
		uint uVar5;
		UnityEngine_Object_o *pUVar6;
		System_String_o *a;
		UnityEngine_Object_o *pUVar7;
		UnityEngine_Rigidbody_o *this;
		MethodInfo *extraout_x1;
		long lVar8;
		UnityEngine_RaycastHit_array *results;
		ulong uVar9;
		long lVar10;
		bool bVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Ray_o UStack_e8;
		UnityEngine_RaycastHit_o UStack_d0;

		fVar15 = dir.z;
		fVar14 = dir.y;
		fVar13 = dir.x;
		cVar3 = cRam000000000639d598;
		UStack_d0.m_FaceID = 0;
		UStack_d0.m_Distance = 0.0;
		UStack_d0.m_Normal.y = 0.0;
		UStack_d0.m_Normal.z = 0.0;
		UStack_d0.m_Collider.m_rawData = 0;
		UStack_d0.m_UV.x = 0.0;
		UStack_d0.m_UV.y = 0.0;
		UStack_d0.m_Point.z = 0.0;
		UStack_d0.m_Normal.x = 0.0;
		UStack_d0.m_Point.x = 0.0;
		UStack_d0.m_Point.y = 0.0;
		*(undefined8 *)&(hit.m_Point).z = 0;
		(hit.m_Point).x = 0.0;
		(hit.m_Point).y = 0.0;
		hit.m_FaceID = 0;
		hit.m_Distance = 0.0;
		(hit.m_Normal).y = 0.0;
		(hit.m_Normal).z = 0.0;
		(hit.m_Collider).m_rawData = 0;
		(hit.m_UV).x = 0.0;
		(hit.m_UV).y = 0.0;
		if (cVar3 == '\0') {
			func_0x02614fd4(&System_Math_TypeInfo,method);
			cRam000000000639d598 = '\x01';
		}
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar18 = 0.0;
		fVar16 = 0.0;
		fVar17 = 0.0;
		fVar12 = SQRT(fVar15 * fVar15 + fVar13 * fVar13 + fVar14 * fVar14);
		if (1e-05 < fVar12) {
			fVar18 = fVar13 / fVar12;
			fVar16 = fVar14 / fVar12;
			fVar17 = fVar15 / fVar12;
		}
		if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		results = *(UnityEngine_RaycastHit_array **) &SunsetCourt_GunBlood_TypeInfo.interfaceOffsets.offset;
		if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Physics_TypeInfo);
		}
		UStack_e8.m_Origin.x = from.x;
		UStack_e8.m_Origin.y = from.y;
		UStack_e8.m_Origin.z = from.z;
		UStack_e8.m_Direction.x = fVar18;
		UStack_e8.m_Direction.y = fVar16;
		UStack_e8.m_Direction.z = fVar17;
		uVar5 = UnityEngine_Physics.RaycastNonAlloc(&UStack_e8,results,max,-5,1);
		if ((int)uVar5 < 1) {
			bVar11 = false;
		}
		else {
			fVar13 = 3.4028235e+38;
			uVar9 = 0;
			bVar11 = false;
			bVar2 = false;
			lVar10 = 0x20;
			do {
				lVar8 = *(long *)&SunsetCourt_GunBlood_TypeInfo.interfaceOffsets.offset;
				if (lVar8 == 0) {
		LAB_02aa2004:
					ThrowNullReferenceException();
				}
				puVar1 = (undefined8 *)(lVar8 + lVar10);
				UStack_d0._8_8_ = puVar1[1];
				UStack_d0.m_Point._0_8_ = *puVar1;
				UStack_d0._24_8_ = puVar1[3];
				UStack_d0.m_Normal._4_8_ = puVar1[2];
				UStack_d0.m_Collider.m_rawData = puVar1[5];
				UStack_d0.m_UV = *(puVar1 + 4);
				if ((UStack_d0.m_Distance < fVar13) && (0.0 < UStack_d0.m_Distance)) {
					pUVar6 =  UnityEngine_RaycastHit.get_collider(&UStack_d0);
					if (pUVar6 == null) goto LAB_02aa2004;
					a = UnityEngine_Object.get_name(pUVar6);
					bVar4 = System_String.op_Equality(a,"OwnerGun");
					if (!bVar4) {
						pUVar7 =  UnityEngine_Collider.get_attachedRigidbody(pUVar6);
						if (!bVar2) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar2 = true;
						}
						bVar4 = UnityEngine_Object.op_Inequality(pUVar7,null);
						if (bVar4) {
							this = UnityEngine_Collider.get_attachedRigidbody(pUVar6);
							if (this == null) goto LAB_02aa2004;
							bVar4 = UnityEngine_Rigidbody.get_isKinematic(this);
							if (!bVar4) goto LAB_02aa1fb8;
						}
						pUVar7 =  UnityEngine_Component.GetComponentInParent<__Canon>(pUVar6,  Method_UnityEngine_Component_GetComponentInParent<VRPlayerRig>__);
						bVar4 = UnityEngine_Object.op_Inequality(pUVar7,null);
						if (!bVar4) {
							pUVar7 =  UnityEngine_Component.GetComponentInParent<__Canon>(pUVar6,  Method_UnityEngine_Component_GetComponentInParent<NetPlayer>__);
							bVar4 = UnityEngine_Object.op_Inequality(pUVar7,null);
							if (!bVar4) {
								pUVar6 =  UnityEngine_Component.GetComponentInParent<__Canon>(pUVar6,  Method_UnityEngine_Component_GetComponentInParent<GunGib>__);
								bVar4 = UnityEngine_Object.op_Inequality(pUVar6,null);
								if (!bVar4) {
									bVar11 = true;
									fVar13 = UStack_d0.m_Distance;
									*(undefined8 *)&(hit.m_Point).z = UStack_d0._8_8_;
									(hit.m_Point).x = UStack_d0.m_Point.x;
									(hit.m_Point).y = UStack_d0.m_Point.y;
									hit.m_FaceID = UStack_d0.m_FaceID;
									hit.m_Distance = UStack_d0.m_Distance;
									(hit.m_Normal).y = UStack_d0.m_Normal.y;
									(hit.m_Normal).z = UStack_d0.m_Normal.z;
									(hit.m_Collider).m_rawData = UStack_d0.m_Collider.m_rawData;
									hit.m_UV = UStack_d0.m_UV;
								}
							}
						}
					}
				}
		LAB_02aa1fb8:
				uVar9 = uVar9 + 1;
				lVar10 = lVar10 + 0x30;
			} while (uVar5 != uVar9);
		}
		return bVar11;
	}

	public static void PoolUnder(Vector3 at, float radius, float grow)
	{
		UnityEngine_Vector3_o UVar1;
		float fVar2;
		bool bVar3;
		uint uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Il2CppClass *pIVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o from;
		UnityEngine_Vector3_o normal;
		UnityEngine_RaycastHit_o UStack_90;

		UStack_90.m_FaceID = 0;
		UStack_90.m_Distance = 0.0;
		UStack_90.m_Normal.y = 0.0;
		UStack_90.m_Normal.z = 0.0;
		UStack_90.m_Collider.m_rawData = 0;
		UStack_90.m_UV.x = 0.0;
		UStack_90.m_UV.y = 0.0;
		UStack_90.m_Point.z = 0.0;
		UStack_90.m_Normal.x = 0.0;
		UStack_90.m_Point.x = 0.0;
		UStack_90.m_Point.y = 0.0;
		fVar6 = UnityEngine_Random.Range(-0.06,0.06);
		fVar7 = UnityEngine_Random.Range(-0.06,0.06);
		UVar1 = * ((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType + 4);
		method_00 = extraout_x1;
		if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_00;
		}
		from.y = at.y + 0.0;
		from.x = at.x + fVar6;
		from.z = at.z + fVar7;
		bVar3 = SunsetCourt_GunBlood.World(from,UVar1,3.0,&UStack_90,method_00);
		fVar6 = UStack_90.m_Normal.x;
		if ((bVar3) && (fVar7 = UStack_90.m_Normal.y, 0.6 <= UStack_90.m_Normal.y)) {
			fVar2 = UStack_90.m_Normal.z;
			SunsetCourt_GunBlood.Ensure(0x1);
			UVar1.z = UStack_90.m_Point.z;
			UVar1.x = UStack_90.m_Point.x;
			UVar1.y = UStack_90.m_Point.y;
			fVar8 = UnityEngine_Random.Range(0.8,1.2);
			pIVar5 = SunsetCourt_GunBlood_TypeInfo.interfaceOffsets[3].interfaceType;
			uVar4 = UnityEngine_Random.Range(0,3);
			normal.y = fVar7;
			normal.x = fVar6;
			normal.z = fVar2;
			SunsetCourt_GunBlood.Put(UVar1,normal,(radius + radius) * fVar8,(&(pIVar5.byval_arg).data)[(int)uVar4],grow, 26.0,method_01);
		}
		return;
	}

	public static void Splat(Vector3 at, Vector3 normal, float size, float grow = 0.06)
	{
		SunsetCourt_GunBlood_c *method_00;
		MethodInfo *method_01;

		method_00 = SunsetCourt_GunBlood_TypeInfo;
		if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		SunsetCourt_GunBlood.Ensure(method_00);
		SunsetCourt_GunBlood.Put(at,normal,size,  SunsetCourt_GunBlood_TypeInfo.interfaceOffsets[2].interfaceType,grow,26.0,method_01);
		return;
	}

	public static void Scorch(Vector3 at, Vector3 normal, float size)
	{
		SunsetCourt_GunBlood_c *method_00;
		MethodInfo *method_01;

		method_00 = SunsetCourt_GunBlood_TypeInfo;
		if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		SunsetCourt_GunBlood.Ensure(method_00);
		SunsetCourt_GunBlood.Put(at,normal,size, *(UnityEngine_Material_o **)&SunsetCourt_GunBlood_TypeInfo.interfaceOffsets[2].offset, 0.05,30.0,method_01);
		return;
	}

	private static void Put(Vector3 at, Vector3 normal, float size, Material mat, float grow, float life)
	{
		int iVar1;
		uint uVar2;
		bool bVar3;
		Il2CppClass *pIVar4;
		SunsetCourt_GunDecal_o *this;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar5;
		char *pcVar6;
		Il2CppRuntimeInterfaceOffsetPair *pIVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o UVar17;
		UnityEngine_Vector3_o UStack_8c;
		UnityEngine_Vector3_o UStack_80;

		if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GunBlood_TypeInfo,method);
		}
		pIVar4 = SunsetCourt_GunBlood_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar4 == null) goto LAB_02aa2538;
		if (*(int *)&pIVar4.namespaze < 0x5a) {
		LAB_02aa22e4:
			this = SunsetCourt_GunBlood.Make(pIVar4);
		}
		else {
			this =  System_Collections_Generic_List<__Canon>.get_Item(pIVar4,0,null);
			pIVar4 = SunsetCourt_GunBlood_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar4 == null) goto LAB_02aa2538;
			System_Collections_Generic_List<__Canon>.RemoveAt(pIVar4,0,null);
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar3 = UnityEngine_Object.op_Equality(this,null);
			pIVar4 = (ulong)bVar3;
			if (bVar3) goto LAB_02aa22e4;
		}
		pMVar5 = Method_System_Collections_Generic_List<GunDecal>_Add__;
		pIVar4 = SunsetCourt_GunBlood_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar4 != null) {
			pcVar6 = pIVar4.name;
			*(int *)((long)&pIVar4.namespaze + 4) = *(int *)((long)&pIVar4.namespaze + 4) + 1;
			if (pcVar6 != (char *)0x0) {
				uVar2 = *(uint *)&pIVar4.namespaze;
				if (uVar2 < *(uint *)(pcVar6 + 0x18)) {
					*(uint *)&pIVar4.namespaze = uVar2 + 1;
					*(SunsetCourt_GunDecal_o **)(pcVar6 + (long)(int)uVar2 * 8 + 0x20) = this;
					func_0x02614f88(pcVar6 + (long)(int)uVar2 * 8 + 0x20,this);
				}
				else {
					System_Collections_Generic_List<__Canon>.AddWithResize(pIVar4,this, *(MethodInfo_35D41F4 **)(*(long *)(pMVar5 + 0x38) + 0x58));
				}
				pIVar4 = SunsetCourt_GunBlood_TypeInfo.interfaceOffsets.interfaceType;
				if (pIVar4 != null) {
					if (this != null) {
						iVar1 = *(int *)&pIVar4.namespaze;
						__this_00 = UnityEngine_Component.get_transform(this);
						pMVar5 = 0x0;
						pIVar7 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						UStack_80.x = (float)pIVar7[1].offset;
						UStack_80.y = *(float *)&pIVar7[1].field_0xc;
						UStack_80.z = *(float *)&pIVar7[2].interfaceType;
						UStack_8c.x = normal.x;
						UStack_8c.y = normal.y;
						UStack_8c.z = normal.z;
						UVar17 = UnityEngine_Quaternion.Internal_FromToRotation(&UStack_80,&UStack_8c);
						fVar14 = UVar17.w;
						fVar12 = UVar17.z;
						fVar10 = UVar17.y;
						fVar8 = UVar17.x;
						fVar9 = UnityEngine_Random.Range(0.0,360.0);
						UStack_80.z = 0.0;
						UStack_80._0_8_ = (ulong)(uint)(fVar9 * 0.017453292) << 0x20;
						UVar17 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_80);
						fVar15 = UVar17.w;
						fVar13 = UVar17.z;
						fVar11 = UVar17.y;
						fVar9 = UVar17.x;
						if (__this_00 != null) {
							fVar16 = (float)(iVar1 % 0x28) * 4e-05 + 0.002;
							UVar17.z = (fVar8 * fVar11 + fVar14 * fVar13 + fVar12 * fVar15) - fVar10 * fVar9;
							UVar17.w = ((fVar14 * fVar15 - fVar8 * fVar9) - fVar10 * fVar11) - fVar12 * fVar13;
							UVar17.y = (fVar12 * fVar9 + fVar14 * fVar11 + fVar10 * fVar15) - fVar8 * fVar13;
							UVar17.x = (fVar10 * fVar13 + fVar14 * fVar9 + fVar8 * fVar15) - fVar12 * fVar11;
							position.z = at.z + normal.z * fVar16;
							position.y = at.y + normal.y * fVar16;
							position.x = at.x + normal.x * fVar16;
							UnityEngine_Transform.SetPositionAndRotation(__this_00,position,UVar17);
							SunsetCourt_GunDecal.Begin(this,mat,size,grow,life,pMVar5);
							return;
						}
					}
				}
			}
		}
		LAB_02aa2538:
		ThrowNullReferenceException();
	}

	private static GunDecal Make()
	{
		MethodInfo *pMVar1;
		int iVar2;
		ulong uVar3;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_MeshFilter_o *__this_01;
		UnityEngine_Renderer_o *__this_02;
		System_Type_o *pSVar5;
		SunsetCourt_GunDecal_o *pSVar6;
		long lVar7;
		longlong *plVar8;
		SunsetCourt_GunDecal_c *pSVar9;
		long lVar10;
		System_RuntimeTypeHandle_o handle;
		long *plStack_28;

		this = func_0x02615454(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,"GunDecal");
		if (this != null) {
			__this_00 = UnityEngine_GameObject.get_transform(this);
			pUVar4 = __this_00;
			if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
				pUVar4 = func_0x02615088(SunsetCourt_GunFx_TypeInfo);
			}
			pUVar4 = SunsetCourt_GunFx.get_Root(pUVar4);
			if (__this_00 != null) {
				UnityEngine_Transform.SetParent(__this_00,pUVar4,false);
				__this_01 =  UnityEngine_GameObject.AddComponent<__Canon>(this, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
				if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
					func_0x02615088(SunsetCourt_GunBlood_TypeInfo);
				}
				if (__this_01 != null) {
					UnityEngine_MeshFilter.set_sharedMesh(__this_01,  SunsetCourt_GunBlood_TypeInfo.interfaceOffsets[1].interfaceType);
					__this_02 =  UnityEngine_GameObject.AddComponent<__Canon>(this, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
					if (__this_02 != null) {
						UnityEngine_Renderer.set_shadowCastingMode(__this_02,0);
						UnityEngine_Renderer.set_receiveShadows(__this_02,false);
						UnityEngine_Renderer.set_lightProbeUsage(__this_02,0);
						UnityEngine_Renderer.set_reflectionProbeUsage(__this_02,0);
						pMVar1 = Method_UnityEngine_GameObject_AddComponent<GunDecal>__;
						plVar8 = *(longlong **)(Method_UnityEngine_GameObject_AddComponent<GunDecal>__ + 0x38);
						if (plVar8 == (longlong *)0x0) {
							func_0x02650e78(Method_UnityEngine_GameObject_AddComponent<GunDecal>__);
							plVar8 = *(longlong **)(pMVar1 + 0x38);
						}
						handle.value = *plVar8;
						if (*(int *)&System_Type_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						pSVar5 = System_Type.GetTypeFromHandle(handle);
						pSVar6 = thunk_FUN_0590d624(this,pSVar5,0);
						lVar7 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
						if (pSVar6 != null) {
							pSVar9 = pSVar6.klass;
							uVar3 = func_0x0266fc04(lVar7,pSVar9);
							if ((uVar3 & 1) == 0) {
								if ((*(ushort *)&pSVar9.field_0x12d >> 0xc & 1) == 0) {
									pSVar6 = 0x0;
								}
								else {
									if ((((*(byte *)(lVar7 + 0x110) >> 5 & 1) != 0) && (*(long *)(lVar7 + 0x70) != 0)) && (lVar10 = *(long *)(*(long *)(lVar7 + 0x70) + 0x28), lVar10 != 0)) {
										plStack_28 = (long *)func_0x0266a700(pSVar6,lVar10);
										if (plStack_28 != (long *)0x0) {
											return pSVar6;
										}
										iVar2 = (*(code *)**(undefined8 **)pSVar6.m_CachedPtr) ((undefined8 *)pSVar6.m_CachedPtr,lVar10,&plStack_28);
										if (-1 < iVar2) {
											uVar3 = func_0x0266a790(pSVar6,lVar10,plStack_28);
											if ((uVar3 & 1) == 0) {
												(**(code **)(*plStack_28 + 0x10))();
												plStack_28 = (long *)func_0x0266a700(pSVar6,lVar10);
											}
											if (plStack_28 != (long *)0x0) {
												return pSVar6;
											}
										}
									}
									if (lRam00000000063c01a0 != lVar7) {
										pSVar6 = 0x0;
									}
								}
							}
						}
						return pSVar6;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	internal static void Gone(GunDecal d)
	{
		int index;
		Il2CppClass *this;
		MethodInfo *extraout_x1;
		MethodInfo_35D55F4 *method_00;

		if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GunBlood_TypeInfo,method);
		}
		this = SunsetCourt_GunBlood_TypeInfo.interfaceOffsets.interfaceType;
		if (this != null) {
			method_00 = 0x0;
			index = FUN_0332e630(this.name,d,0,*(undefined4 *)&this.namespaze, *(undefined8 *) (*(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<GunDecal>_Remove__ + 0x38) + 0xa8) + 0x38) + 0x110));
			if (-1 < index) {
				System_Collections_Generic_List<__Canon>.RemoveAt(this,index,method_00);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public static void Clear()
	{
		int length;
		int iVar1;
		bool bVar2;
		System_Object_array *x;
		bool bVar3;
		Il2CppClass *pIVar4;
		UnityEngine_Object_o *obj;
		undefined1 auStack_68 [8];
		void *pvStack_60;
		char cStack_58;
		undefined7 uStack_57;
		System_Collections_Generic_List_T__c *pSStack_50;
		void *pvStack_48;
		System_Object_array *pSStack_40;

		if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar4 = SunsetCourt_GunBlood_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar4 != null) {
			System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_68, pIVar4,null);
			pvStack_48 = pvStack_60;
			pSStack_40 = CONCAT71(uStack_57,cStack_58);
			bVar2 = false;
			pvStack_60 = (void *)0x0;
			pSStack_50 = auStack_68;
			cStack_58 = '\0';
			auStack_68 = (undefined1  [8])&stack0xffffffffffffffb0;
			while (bVar3 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext( &stack0xffffffffffffffb0,null), x = pSStack_40, bVar3) {
				if (!bVar2) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar2 = true;
				}
				bVar3 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar3) {
					obj =  UnityEngine_Component.get_gameObject(x);
					UnityEngine_Object.Destroy(obj);
				}
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_68, 0x0);
			if (cStack_58 != '\0') {
				FUN_0264fc44();
			}
			pIVar4 = SunsetCourt_GunBlood_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar4 != null) {
				length = *(int *)&pIVar4.namespaze;
				iVar1 = *(int *)((long)&pIVar4.namespaze + 4);
				*(undefined4 *)&pIVar4.namespaze = 0;
				*(int *)((long)&pIVar4.namespaze + 4) = iVar1 + 1;
				if (0 < length) {
					System_Array.Clear(pIVar4.name,0,length);
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		Il2CppClass *this;

		this = func_0x02615454(System_Collections_Generic_List<GunDecal>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(this, Method_System_Collections_Generic_List<GunDecal>__ctor__);
		SunsetCourt_GunBlood_TypeInfo.interfaceOffsets.interfaceType = this;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)SunsetCourt_GunBlood_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_GunBlood_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}
}

