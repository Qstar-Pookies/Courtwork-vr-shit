// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct GunWounds.Hit // TypeDefIndex: 2160
{
	// Fields
	public CourtworkAvatar avatar; // 0x0
	public Vector3 point; // 0x8
	public Vector3 normal; // 0x14
	public float dist; // 0x20
	public Transform anchor; // 0x28
}

// Namespace: SunsetCourt
public static class GunWounds // TypeDefIndex: 2161
{
	// Fields
	public const float HealTime = 5;
	private static readonly List<CourtworkAvatar> cand; // 0x0
	private static readonly List<SkinnedMeshRenderer> smrs; // 0x8
	private static readonly List<MeshFilter> mfs; // 0x10
	private static List<Vector3> wv; // 0x18
	private static List<Vector3> surfV; // 0x20
	private static List<int> idx; // 0x28
	private static List<int> surfI; // 0x30
	private static readonly List<int> sub; // 0x38
	private static readonly Dictionary<Mesh, BoneWeight[]> weights; // 0x40
	private static Mesh bake; // 0x48
	private static VRPlayerRig localRig; // 0x50
	public static CourtworkAvatar TestTarget; // 0x58
	private static readonly int[] surfIndexScratch; // 0x60
	private static readonly List<int> near; // 0x68
	public static readonly List<GunWound> Live; // 0x70

	// Methods

	public static void Candidates(CourtworkAvatar skip, List<CourtworkAvatar> into)
	{
		uint uVar1;
		int iVar2;
		SunsetCourt_GunWounds_c *pSVar3;
		MethodInfo *pMVar4;
		System_Object_array *this;
		bool bVar5;
		bool bVar6;
		Il2CppClass *pIVar7;
		SunsetCourt_CourtworkAvatar_array *pSVar8;
		long lVar9;
		int index;
		SunsetCourt_CourtworkAvatar_o *pSVar10;
		UnityEngine_Object_o *pUVar11;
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
		if (*(int *)&SunsetCourt_NetPlayer_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar7 = SunsetCourt_NetPlayer_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar7 == null) goto LAB_02ab518c;
		System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_98, pIVar7,null);
		pvStack_78 = pvStack_90;
		pSStack_70 = CONCAT71(uStack_87,cStack_88);
		bVar6 = false;
		pvStack_90 = (void *)0x0;
		pSStack_80 = auStack_98;
		cStack_88 = '\0';
		auStack_98 = (undefined1  [8])&stack0xffffffffffffff80;
		while (bVar5 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext( &stack0xffffffffffffff80,null), this = pSStack_70, bVar5) {
			if (!bVar6) {
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar6 = true;
			}
			bVar5 = UnityEngine_Object.op_Equality(this,null);
			if (!bVar5) {
				if (((*(char *)((long)this.m_Items + 0x122e) == '\0') && (*(char *)((long)this.m_Items + 0x122d) != '\0')) && (bVar5 = SunsetCourt_NetPlayer.get_HiddenFromMe(this), !bVar5)) {
					pSVar10 = this[0x4ad];
					bVar5 = UnityEngine_Object.op_Inequality(pSVar10,null);
					if (bVar5) {
						bVar5 = UnityEngine_Object.op_Inequality(pSVar10,skip);
						if (bVar5) {
							bVar5 = UnityEngine_Behaviour.get_isActiveAndEnabled(pSVar10);
							if (bVar5) {
								bVar5 = UnityEngine_Object.op_Inequality(pSVar10.model,null);
								if (bVar5) {
									bVar5 = System_Collections_Generic_List<__Canon>.Contains(into, pSVar10,  Method_System_Collections_Generic_List<CourtworkAvatar>_Contains__);
									pMVar4 = Method_System_Collections_Generic_List<CourtworkAvatar>_Add__;
									if (!bVar5) {
										pSVar8 = into._items;
										into._version = into._version + 1;
										uVar1 = into._size;
										if (uVar1 < (uint)pSVar8.Length) {
											into._size = uVar1 + 1;
											pSVar8[(int)uVar1] = pSVar10;
											func_0x02614f88(pSVar8.m_Items + (int)uVar1,pSVar10);
										}
										else {
											System_Collections_Generic_List<__Canon>.AddWithResize(into, pSVar10, *(MethodInfo_35D41F4 **)(*(long *)(pMVar4 + 0x38) + 0x58));
										}
									}
								}
							}
						}
					}
				}
			}
		}
		System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_98,null);
		if (cStack_88 != '\0') {
			FUN_0264fc44();
		}
		if (*(int *)&SunsetCourt_GunWounds_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pUVar11 = *(UnityEngine_Object_o **)&SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[5].offset;
		if (!bVar6) {
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
		}
		bVar6 = UnityEngine_Object.op_Inequality(pUVar11,null);
		if (bVar6) {
			bVar6 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[5].offset, skip);
			if (bVar6) {
				lVar9 = *(long *)&SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[5].offset;
				if (lVar9 == 0) goto LAB_02ab518c;
				bVar6 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **)(lVar9 + 0x270),null);
				if (bVar6) {
					if (into == null) goto LAB_02ab518c;
					bVar6 = System_Collections_Generic_List<__Canon>.Contains(into, *(System___Canon_o **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[5].offset,  Method_System_Collections_Generic_List<CourtworkAvatar>_Contains__);
					pMVar4 = Method_System_Collections_Generic_List<CourtworkAvatar>_Add__;
					if (!bVar6) {
						pSVar8 = into._items;
						pSVar10 = *(SunsetCourt_CourtworkAvatar_o **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[5].offset;
						into._version = into._version + 1;
						if (pSVar8 == null) goto LAB_02ab518c;
						uVar1 = into._size;
						if (uVar1 < (uint)pSVar8.Length) {
							into._size = uVar1 + 1;
							pSVar8[(int)uVar1] = pSVar10;
							func_0x02614f88();
						}
						else {
							System_Collections_Generic_List<__Canon>.AddWithResize(into,pSVar10, *(MethodInfo_35D41F4 **)(*(long *)(pMVar4 + 0x38) + 0x58));
						}
					}
				}
			}
		}
		bVar6 = UnityEngine_Object.op_Equality( SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[5].interfaceType, 0x0);
		if (bVar6) {
			pIVar7 =  UnityEngine_Object.FindAnyObjectByType<__Canon>( Method_UnityEngine_Object_FindAnyObjectByType<VRPlayerRig>__);
			pSVar3 = SunsetCourt_GunWounds_TypeInfo;
			SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[5].interfaceType = pIVar7;
			func_0x02614f88(pSVar3.interfaceOffsets + 5,pIVar7);
		}
		if (into == null) goto LAB_02ab518c;
		index = into._size;
		iVar2 = index + -1;
		if (-1 < iVar2) {
			bVar6 = false;
			do {
				index = index + -1;
				pSVar10 =  System_Collections_Generic_List<__Canon>.get_Item(into,index, 0x0);
				if (!bVar6) {
					if (*(int *)&SunsetCourt_GunGibs_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar6 = true;
				}
				bVar5 = SunsetCourt_GunGibs.IsDown(pSVar10);
				if (bVar5) {
					System_Collections_Generic_List<__Canon>.RemoveAt(into,index,null);
				}
			} while (0 < index);
		}
		bVar6 = UnityEngine_Object.op_Inequality( SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[5].interfaceType, 0x0);
		if (bVar6) {
			if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar6 = SunsetCourt_StaffMods.get_Invisible();
			if (!bVar6) {
				if (iVar2 < 0) {
					if (*(int *)&SunsetCourt_GunGibs_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
				}
				bVar6 = SunsetCourt_GunGibs.get_LocalDown();
				if (!bVar6) {
					pIVar7 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[5].interfaceType;
					if (pIVar7 == null) {
		LAB_02ab518c:
						ThrowNullReferenceException();
					}
					pUVar11 =  UnityEngine_Component.GetComponent<__Canon>(pIVar7,  Method_UnityEngine_Component_GetComponent<CourtworkAvatar>__);
					bVar6 = UnityEngine_Object.op_Inequality(pUVar11,null);
					if (bVar6) {
						bVar6 = UnityEngine_Object.op_Inequality(pUVar11,skip);
						if (bVar6) {
							if (pUVar11 == null) goto LAB_02ab518c;
							bVar6 = UnityEngine_Behaviour.get_isActiveAndEnabled(pUVar11);
							if (((bVar6) && (bVar6 = UnityEngine_Object.op_Inequality(pUVar11[0x1a].klass, 0x0), bVar6)) && (bVar6 = System_Collections_Generic_List<__Canon>.Contains(into, pUVar11,  Method_System_Collections_Generic_List<CourtworkAvatar>_Contains__), !bVar6)) {
								func_0x022edf0c(into,pUVar11, Method_System_Collections_Generic_List<CourtworkAvatar>_Add__);
							}
						}
					}
				}
			}
		}
		return;
	}

	public static CourtworkAvatar AvatarOf(ulong clientId)
	{
		bool bVar1;
		System_Object_array *x;
		bool bVar2;
		Il2CppClass *this;
		MethodInfo *extraout_x1;
		SunsetCourt_CourtworkAvatar_o *pSVar3;
		undefined1 auStack_68 [8];
		undefined8 uStack_60;
		char cStack_58;
		undefined7 uStack_57;
		undefined1 auStack_50 [16];
		System_Object_array *pSStack_40;

		if (*(int *)&SunsetCourt_NetPlayer_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_NetPlayer_TypeInfo,method);
		}
		this = SunsetCourt_NetPlayer_TypeInfo.interfaceOffsets.interfaceType;
		System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_68, this,null);
		auStack_50._8_8_ = uStack_60;
		pSStack_40 = CONCAT71(uStack_57,cStack_58);
		bVar1 = false;
		uStack_60._0_4_ = 0;
		uStack_60._4_4_ = 0;
		auStack_50._0_8_ = auStack_68;
		cStack_58 = '\0';
		auStack_68 = (undefined1  [8])auStack_50;
		do {
			do {
				bVar2 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_50, 0x0);
				x = pSStack_40;
				if (!bVar2) {
					pSVar3 = 0x0;
					goto LAB_02ab9c64;
				}
				if (!bVar1) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar1 = true;
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
			} while (!bVar2);
		} while ((x[0x246] != clientId) || (*(char *)((long)x.m_Items + 0x122e) != '\0'));
		pSVar3 = x[0x4ad];
		LAB_02ab9c64:
		System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_68,null);
		if (cStack_58 == '\0') {
			return pSVar3;
		}
		FUN_0264fc44();
	}

	public static bool Trace(Vector3 origin, Vector3 dir, float max, CourtworkAvatar skip, out GunWounds.Hit hit, CourtworkAvatar only)
	{
		uint length;
		bool bVar1;
		bool bVar2;
		char cVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		float fVar7;
		undefined8 uVar8;
		float fVar9;
		bool bVar10;
		int iVar11;
		int iVar12;
		SunsetCourt_GunWounds_c *pSVar13;
		SunsetCourt_CourtworkAvatar_o *x;
		System_Collections_Generic_List_T__o *this;
		UnityEngine_Renderer_o *__this_00;
		UnityEngine_Object_o *pUVar14;
		UnityEngine_Transform_o *pUVar15;
		UnityEngine_Mesh_o *pUVar16;
		System_Collections_Generic_List_int__o *pSVar17;
		UnityEngine_Component_o *__this_01;
		UnityEngine_Object_o *x_00;
		int tri;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Ray_o *ray;
		MethodInfo *in_x6;
		Il2CppClass *pIVar18;
		Il2CppRuntimeInterfaceOffsetPair *pIVar19;
		long lVar20;
		int iVar21;
		int iVar22;
		System_Collections_Generic_List_Vector3__o *pSVar23;
		float fVar24;
		float fVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		UnityEngine_Quaternion_o UVar40;
		UnityEngine_Vector3_o UVar41;
		UnityEngine_Vector3_o c;
		UnityEngine_Vector3_o value;
		UnityEngine_Ray_o UStack_1d0;
		UnityEngine_Ray_o UStack_1b8;
		UnityEngine_Ray_o UStack_1a0;
		UnityEngine_Ray_o UStack_188;
		UnityEngine_Ray_o UStack_170;
		undefined1 auStack_158 [12];
		int iStack_14c;
		float afStack_148 [2];
		undefined1 auStack_140 [40];
		undefined8 uStack_118;
		float afStack_110 [2];
		UnityEngine_Matrix4x4_o UStack_108;
		UnityEngine_Vector3_o UStack_c8;
		UnityEngine_Quaternion_o UStack_bc;
		UnityEngine_Vector3_o UStack_ac;

		fVar36 = dir.z;
		fVar35 = dir.y;
		fVar33 = dir.x;
		fVar31 = origin.z;
		fVar28 = origin.y;
		fVar30 = origin.x;
		cVar3 = cRam000000000639d598;
		uStack_118 = 0;
		afStack_110[0] = 0.0;
		afStack_110[1] = 0.0;
		auStack_140._32_8_ = 0;
		auStack_140._0_4_ = 0.0;
		auStack_140._4_4_ = 0.0;
		auStack_140._8_4_ = 0.0;
		auStack_140._12_4_ = 0.0;
		auStack_140._16_4_ = 0.0;
		auStack_140._20_4_ = 0.0;
		stack0xfffffffffffffeb0 = 0;
		afStack_148[0] = 0.0;
		afStack_148[1] = 0.0;
		auStack_158._0_4_ = 0.0;
		auStack_158._4_4_ = 0.0;
		(hit.normal).y = 0.0;
		(hit.normal).z = 0.0;
		*(undefined8 *)&(hit.point).z = 0;
		hit.anchor = 0x0;
		*(undefined8 *)&hit.dist = 0;
		(hit.point).x = 0.0;
		(hit.point).y = 0.0;
		hit.avatar = 0x0;
		hit.dist = max;
		if (cVar3 == '\0') {
			func_0x02614fd4(&System_Math_TypeInfo);
			cRam000000000639d598 = '\x01';
		}
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar37 = 0.0;
		fVar38 = 0.0;
		fVar39 = 0.0;
		fVar24 = SQRT(fVar36 * fVar36 + fVar33 * fVar33 + fVar35 * fVar35);
		if (1e-05 < fVar24) {
			fVar38 = fVar35 / fVar24;
			fVar37 = fVar33 / fVar24;
			fVar39 = fVar36 / fVar24;
		}
		if (*(int *)&SunsetCourt_GunWounds_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar13 = SunsetCourt_GunWounds_TypeInfo;
		pIVar18 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar18 != null) {
			length = *(uint *)&pIVar18.namespaze;
			method_01 = (ulong)length;
			iVar21 = *(int *)((long)&pIVar18.namespaze + 4);
			*(undefined4 *)&pIVar18.namespaze = 0;
			*(int *)((long)&pIVar18.namespaze + 4) = iVar21 + 1;
			if (0 < (int)length) {
				System_Array.Clear(pIVar18.name,0,length);
				pSVar13 = SunsetCourt_GunWounds_TypeInfo;
			}
			SunsetCourt_GunWounds.Candidates(skip, pSVar13.interfaceOffsets.interfaceType,method_01);
			pIVar18 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar18 != null) {
				bVar2 = false;
				iVar21 = 0;
				bVar1 = false;
				do {
					if (*(int *)&pIVar18.namespaze <= iVar21) {
						if (bVar2) {
							uVar26 = (hit.normal).x;
							uVar27 = (hit.normal).y;
							fVar30 = (hit.normal).z;
							if (0.0 < fVar36 * fVar30 + fVar33 * (float)uVar26 + fVar35 * (float)uVar27) {
								(hit.normal).x = -(float)uVar26;
								(hit.normal).y = -(float)uVar27;
								(hit.normal).z = -fVar30;
							}
						}
						return bVar2;
					}
					x =  System_Collections_Generic_List<__Canon>.get_Item(pIVar18,iVar21, 0x0);
					if (!bVar1) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar1 = true;
					}
					bVar10 = UnityEngine_Object.op_Inequality(only,null);
					if ((!bVar10) || (bVar10 = UnityEngine_Object.op_Inequality(x,only), !bVar10)) {
						if ((x == null) || (x.model == null)) break;
						fVar24 = 0.6;
						if (0.6 <= x.scale) {
							fVar24 = x.scale;
						}
						UVar41 = UnityEngine_Transform.get_position(x.model);
						fVar34 = fVar24 * 0.95;
						pIVar19 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						c.x = UVar41.x + fVar34 * (float)pIVar19[1].offset;
						c.y = UVar41.y + fVar34 * *(float *)&pIVar19[1].field_0xc;
						c.z = UVar41.z + fVar34 * *(float *)&pIVar19[2].interfaceType;
						UStack_170.m_Origin.x = fVar30;
						UStack_170.m_Origin.y = fVar28;
						UStack_170.m_Origin.z = fVar31;
						UStack_170.m_Direction.x = fVar37;
						UStack_170.m_Direction.y = fVar38;
						UStack_170.m_Direction.z = fVar39;
						bVar10 = SunsetCourt_GunWounds.RaySphere(&UStack_170,c,fVar24 * 1.2,hit.dist,method_00);
						if (bVar10) {
							if (x.model == null) break;
							UnityEngine_Component.GetComponentsInChildren<__Canon>(x.model,false, *(System_Collections_Generic_List_T__o **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets.offset,  Method_UnityEngine_Component_GetComponentsInChildren<SkinnedMeshRenderer>__);
							pIVar19 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets;
							this = *(System_Collections_Generic_List_T__o **)&pIVar19.offset;
							if (this == null) break;
							if (0 < this._size) {
								iVar22 = 0;
								do {
									__this_00 =  System_Collections_Generic_List<__Canon>.get_Item(this,iVar22,null);
									if (__this_00 == null) goto LAB_02ab95e8;
									bVar10 = UnityEngine_Renderer.get_enabled(__this_00);
									if (bVar10) {
										pUVar14 =  UnityEngine_SkinnedMeshRenderer.get_sharedMesh(__this_00);
										if (!bVar1) {
											if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											bVar1 = true;
										}
										bVar10 = UnityEngine_Object.op_Equality(pUVar14,null);
										if ((!bVar10) && (iVar11 = UnityEngine_Renderer.get_shadowCastingMode(__this_00), iVar11 != 3)) {
											UnityEngine_Renderer.get_bounds(&UStack_108,__this_00);
											auStack_140._12_4_ = UStack_108.m30;
											auStack_140._8_4_ = UStack_108.m20;
											auStack_140._0_4_ = UStack_108.m00;
											auStack_140._4_4_ = UStack_108.m10;
											auStack_140._16_4_ = UStack_108.m01;
											auStack_140._20_4_ = UStack_108.m11;
											UStack_188.m_Origin.x = fVar30;
											UStack_188.m_Origin.y = fVar28;
											UStack_188.m_Origin.z = fVar31;
											UStack_188.m_Direction.x = fVar37;
											UStack_188.m_Direction.y = fVar38;
											UStack_188.m_Direction.z = fVar39;
											bVar10 = UnityEngine_Bounds.IntersectRayAABB(&UStack_188,auStack_140, afStack_110 + 1);
											if ((bVar10) && (afStack_110[1] <= hit.dist)) {
												bVar10 = UnityEngine_Object.op_Equality(*(UnityEngine_Object_o **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[4]. offset,null);
												if (bVar10) {
													pUVar14 = func_0x02615454(UnityEngine_Mesh_TypeInfo);
													UnityEngine_Mesh.ctor(pUVar14);
													if (pUVar14 == null) goto LAB_02ab95e8;
													UnityEngine_Object.set_name(pUVar14,"GunBake");
													pSVar13 = SunsetCourt_GunWounds_TypeInfo;
													*(UnityEngine_Object_o **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[4].offset = pUVar14;
													func_0x02614f88(&pSVar13.interfaceOffsets[4].offset,pUVar14);
												}
												UnityEngine_SkinnedMeshRenderer.BakeMesh(__this_00, *(UnityEngine_Mesh_o **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[4].offset,true);
												pUVar15 = UnityEngine_Component.get_transform(__this_00);
												if (pUVar15 == null) goto LAB_02ab95e8;
												UVar41 = UnityEngine_Transform.get_position(pUVar15);
												pUVar15 = UnityEngine_Component.get_transform(__this_00);
												if (pUVar15 == null) goto LAB_02ab95e8;
												UVar40 = UnityEngine_Transform.get_rotation(pUVar15);
												UStack_bc.w = UVar40.w;
												UStack_bc.z = UVar40.z;
												UStack_bc.y = UVar40.y;
												UStack_bc.x = UVar40.x;
												UStack_c8._0_8_ = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets.field_0xc;
												UStack_c8.z = *(float *)((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets [1].interfaceType + 4);
												UStack_ac.x = UVar41.x;
												UStack_ac.y = UVar41.y;
												UStack_ac.z = UVar41.z;
												UnityEngine_Matrix4x4.Internal_TRS(&UStack_108,&UStack_ac,&UStack_bc,&UStack_c8);
												fVar9 = UStack_108.m23;
												uVar8 = UStack_108._48_8_;
												fVar7 = UStack_108.m22;
												uVar6 = UStack_108._32_8_;
												fVar34 = UStack_108.m21;
												uVar5 = UStack_108._16_8_;
												fVar24 = UStack_108.m20;
												uVar4 = UStack_108._0_8_;
												pUVar16 = *(UnityEngine_Mesh_o **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[4].offset;
												if (pUVar16 == null) goto LAB_02ab95e8;
												UnityEngine_Mesh.GetVertices(pUVar16,*(System_Collections_Generic_List_Vector3__o **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[1]. offset);
												pIVar19 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets;
												pSVar23 = *(System_Collections_Generic_List_Vector3__o **)&pIVar19[1].offset;
												if (pSVar23 == null) goto LAB_02ab95e8;
												if (0 < pSVar23._size) {
													iVar11 = 0;
													do {
														UVar41 = System_Collections_Generic_List<Vector3>.get_Item(pSVar23,iVar11,null);
														fVar32 = UVar41.z;
														fVar29 = UVar41.y;
														fVar25 = UVar41.x;
														UVar41.x = (float)uVar8 + (float)uVar6 * fVar32 + (float)uVar4 * fVar25 + (float)uVar5 * fVar29;
														UVar41.z = fVar9 + fVar7 * fVar32 + fVar24 * fVar25 + fVar34 * fVar29;
														UVar41.y = SUB84(uVar8,4) + SUB84(uVar6,4) * fVar32 + SUB84(uVar4,4) * fVar25 + SUB84(uVar5,4) * fVar29;
														System_Collections_Generic_List<Vector3>.set_Item(pSVar23,iVar11,UVar41,null);
														pIVar19 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets;
														pSVar23 = *(System_Collections_Generic_List_Vector3__o **) &pIVar19[1].offset;
														if (pSVar23 == null) goto LAB_02ab95e8;
														iVar11 = iVar11 + 1;
													} while (iVar11 < pSVar23._size);
												}
												pSVar13 = SunsetCourt_GunWounds_TypeInfo;
												lVar20 = *(long *)&pIVar19[2].offset;
												if (lVar20 == 0) goto LAB_02ab95e8;
												*(undefined4 *)(lVar20 + 0x18) = 0;
												*(int *)(lVar20 + 0x1c) = *(int *)(lVar20 + 0x1c) + 1;
												pUVar16 = *(UnityEngine_Mesh_o **)&pSVar13.interfaceOffsets[4].offset;
												if (pUVar16 == null) goto LAB_02ab95e8;
												iVar11 = 0;
												while( true ) {
													iVar12 = UnityEngine_Mesh.get_subMeshCount(pUVar16);
													pIVar19 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets;
													if (iVar12 <= iVar11) break;
													if (*(UnityEngine_Mesh_o **)&pIVar19[4].offset == null) goto LAB_02ab95e8;
													UnityEngine_Mesh.GetTriangles(*(UnityEngine_Mesh_o **)&pIVar19[4].offset, *(System_Collections_Generic_List_int__o **)&pIVar19[3].offset, iVar11);
													pSVar17 = *(System_Collections_Generic_List_int__o **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[2].offset;
													if (pSVar17 == null) goto LAB_02ab95e8;
													System_Collections_Generic_List<int>.AddRange(pSVar17,*(System_Collections_Generic_IEnumerable_T__o **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[3]. offset,  Method_System_Collections_Generic_List<int>_AddRange__);
													iVar11 = iVar11 + 1;
													pUVar16 = *(UnityEngine_Mesh_o **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[4].offset;
													if (pUVar16 == null) goto LAB_02ab95e8;
												}
												ray = &UStack_1a0;
												UStack_1a0.m_Origin.x = fVar30;
												UStack_1a0.m_Origin.y = fVar28;
												UStack_1a0.m_Origin.z = fVar31;
												UStack_1a0.m_Direction.x = fVar37;
												UStack_1a0.m_Direction.y = fVar38;
												UStack_1a0.m_Direction.z = fVar39;
												bVar10 = SunsetCourt_GunWounds.RayTris(*(System_Collections_Generic_List_Vector3__o **) &pIVar19[1].offset, *(System_Collections_Generic_List_int__o **) &pIVar19[2].offset,ray,hit.dist,afStack_110, (int *)((long)&uStack_118 + 4), (auStack_140 + 0x20),in_x6);
												if (bVar10) {
													hit.avatar = x;
													func_0x02614f88(hit,x);
													hit.dist = afStack_110[0];
													(hit.normal).x = (float)auStack_140._32_4_;
													(hit.normal).y = (float)auStack_140._36_4_;
													(hit.normal).z = (float)uStack_118;
													(hit.point).x = fVar30 + fVar37 * afStack_110[0];
													(hit.point).y = fVar28 + fVar38 * afStack_110[0];
													(hit.point).z = fVar31 + fVar39 * afStack_110[0];
													pUVar15 = SunsetCourt_GunWounds.AnchorOf(__this_00,tri, ray);
													hit.anchor = pUVar15;
													func_0x02614f88(&hit.anchor,pUVar15);
													pSVar13 = SunsetCourt_GunWounds_TypeInfo;
													pIVar19 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets;
													pIVar18 = pIVar19[2].interfaceType;
													pIVar19[2].interfaceType = *(Il2CppClass **)&pIVar19[1].offset;
													func_0x02614f88(pSVar13.interfaceOffsets + 2);
													pSVar13 = SunsetCourt_GunWounds_TypeInfo;
													*(Il2CppClass **)&SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[1].offset = pIVar18;
													func_0x02614f88(&pSVar13.interfaceOffsets[1].offset,pIVar18);
													pSVar13 = SunsetCourt_GunWounds_TypeInfo;
													pIVar19 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets;
													pIVar18 = pIVar19[3].interfaceType;
													pIVar19[3].interfaceType = *(Il2CppClass **)&pIVar19[2].offset;
													func_0x02614f88(pSVar13.interfaceOffsets + 3);
													pSVar13 = SunsetCourt_GunWounds_TypeInfo;
													*(Il2CppClass **)&SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[2].offset = pIVar18;
													func_0x02614f88(&pSVar13.interfaceOffsets[2].offset,pIVar18);
													bVar2 = true;
												}
											}
										}
									}
									pIVar19 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets;
									this = *(System_Collections_Generic_List_T__o **)&pIVar19.offset;
									if (this == null) goto LAB_02ab95e8;
									iVar22 = iVar22 + 1;
								} while (iVar22 < this._size);
							}
							if (x.model == null) break;
							UnityEngine_Component.GetComponentsInChildren<__Canon>(x.model,false, pIVar19[1].interfaceType,  Method_UnityEngine_Component_GetComponentsInChildren<MeshFilter>__);
							pIVar18 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[1].interfaceType;
							if (pIVar18 == null) break;
							iVar22 = 0;
							while (iVar22 < *(int *)&pIVar18.namespaze) {
								__this_01 =  System_Collections_Generic_List<__Canon>.get_Item(pIVar18,iVar22, 0x0);
								if (__this_01 == null) goto LAB_02ab95e8;
								pUVar14 =  UnityEngine_Component.GetComponent<__Canon>(__this_01,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
								if (!bVar1) {
									if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									bVar1 = true;
								}
								bVar10 = UnityEngine_Object.op_Equality(pUVar14,null);
								if (!bVar10) {
									if (pUVar14 == null) goto LAB_02ab95e8;
									bVar10 = UnityEngine_Renderer.get_enabled(pUVar14);
									if (bVar10) {
										x_00 =  UnityEngine_MeshFilter.get_sharedMesh(__this_01);
										bVar10 = UnityEngine_Object.op_Equality(x_00,null);
										if ((!bVar10) && (iVar11 = UnityEngine_Renderer.get_shadowCastingMode(pUVar14), iVar11 != 3)) {
											UnityEngine_Renderer.get_bounds(&UStack_108,pUVar14);
											auStack_140._12_4_ = UStack_108.m30;
											auStack_140._8_4_ = UStack_108.m20;
											auStack_140._0_4_ = UStack_108.m00;
											auStack_140._4_4_ = UStack_108.m10;
											auStack_140._16_4_ = UStack_108.m01;
											auStack_140._20_4_ = UStack_108.m11;
											UStack_1b8.m_Origin.x = fVar30;
											UStack_1b8.m_Origin.y = fVar28;
											UStack_1b8.m_Origin.z = fVar31;
											UStack_1b8.m_Direction.x = fVar37;
											UStack_1b8.m_Direction.y = fVar38;
											UStack_1b8.m_Direction.z = fVar39;
											bVar10 = UnityEngine_Bounds.IntersectRayAABB(&UStack_1b8,auStack_140, afStack_148 + 1);
											if ((bVar10) && (afStack_148[1] <= hit.dist)) {
												pUVar16 = UnityEngine_MeshFilter.get_sharedMesh(__this_01);
												if (pUVar16 == null) goto LAB_02ab95e8;
												bVar10 = UnityEngine_Mesh.get_isReadable(pUVar16);
												if (bVar10) {
													pUVar15 = UnityEngine_Component.get_transform(__this_01);
													if (pUVar15 == null) goto LAB_02ab95e8;
													UnityEngine_Transform.get_localToWorldMatrix(&UStack_108,pUVar15);
													fVar9 = UStack_108.m23;
													uVar8 = UStack_108._48_8_;
													fVar7 = UStack_108.m22;
													uVar6 = UStack_108._32_8_;
													fVar34 = UStack_108.m21;
													uVar5 = UStack_108._16_8_;
													fVar24 = UStack_108.m20;
													uVar4 = UStack_108._0_8_;
													UnityEngine_Mesh.GetVertices(pUVar16,*(System_Collections_Generic_List_Vector3__o **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[1]. offset);
													pIVar19 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets;
													pSVar23 = *(System_Collections_Generic_List_Vector3__o **)&pIVar19[1].offset;
													if (pSVar23 == null) goto LAB_02ab95e8;
													if (0 < pSVar23._size) {
														iVar11 = 0;
														do {
															UVar41 = System_Collections_Generic_List<Vector3>.get_Item(pSVar23,iVar11,null);
															fVar32 = UVar41.z;
															fVar29 = UVar41.y;
															fVar25 = UVar41.x;
															value.x = (float)uVar8 + (float)uVar6 * fVar32 + (float)uVar4 * fVar25 + (float)uVar5 * fVar29;
															value.z = fVar9 + fVar7 * fVar32 + fVar24 * fVar25 + fVar34 * fVar29;
															value.y = SUB84(uVar8,4) + SUB84(uVar6,4) * fVar32 + SUB84(uVar4,4) * fVar25 + SUB84(uVar5,4) * fVar29;
															System_Collections_Generic_List<Vector3>.set_Item(pSVar23,iVar11,value,null);
															pIVar19 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets;
															pSVar23 = *(System_Collections_Generic_List_Vector3__o **) &pIVar19[1].offset;
															if (pSVar23 == null) goto LAB_02ab95e8;
															iVar11 = iVar11 + 1;
														} while (iVar11 < pSVar23._size);
													}
													lVar20 = *(long *)&pIVar19[2].offset;
													if (lVar20 == 0) goto LAB_02ab95e8;
													*(undefined4 *)(lVar20 + 0x18) = 0;
													*(int *)(lVar20 + 0x1c) = *(int *)(lVar20 + 0x1c) + 1;
													iVar11 = UnityEngine_Mesh.get_subMeshCount(pUVar16);
													if (0 < iVar11) {
														iVar11 = 0;
														do {
															UnityEngine_Mesh.GetTriangles(pUVar16,*(System_Collections_Generic_List_int__o **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[3] .offset,iVar11);
															pSVar17 = *(System_Collections_Generic_List_int__o **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[2].offset;
															if (pSVar17 == null) goto LAB_02ab95e8;
															System_Collections_Generic_List<int>.AddRange(pSVar17,*(System_Collections_Generic_IEnumerable_T__o **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[3] .offset,  Method_System_Collections_Generic_List<int>_AddRange__);
															iVar11 = iVar11 + 1;
															iVar12 = UnityEngine_Mesh.get_subMeshCount(pUVar16);
														} while (iVar11 < iVar12);
													}
													UStack_1d0.m_Origin.x = fVar30;
													UStack_1d0.m_Origin.y = fVar28;
													UStack_1d0.m_Origin.z = fVar31;
													UStack_1d0.m_Direction.x = fVar37;
													UStack_1d0.m_Direction.y = fVar38;
													UStack_1d0.m_Direction.z = fVar39;
													bVar10 = SunsetCourt_GunWounds.RayTris(*(System_Collections_Generic_List_Vector3__o **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[1]. offset,*(System_Collections_Generic_List_int__o **) &SunsetCourt_GunWounds_TypeInfo. interfaceOffsets[2].offset,&UStack_1d0, hit.dist,afStack_148,&iStack_14c, auStack_158,in_x6);
													if (bVar10) {
														hit.avatar = x;
														func_0x02614f88(hit,x);
														hit.dist = afStack_148[0];
														(hit.normal).x = (float)auStack_158._0_4_;
														(hit.normal).y = (float)auStack_158._4_4_;
														(hit.normal).z = (float)auStack_158._8_4_;
														(hit.point).x = fVar30 + fVar37 * afStack_148[0];
														(hit.point).y = fVar28 + fVar38 * afStack_148[0];
														(hit.point).z = fVar31 + fVar39 * afStack_148[0];
														pUVar15 = UnityEngine_Component.get_transform(__this_01);
														hit.anchor = pUVar15;
														func_0x02614f88(&hit.anchor,pUVar15);
														pSVar13 = SunsetCourt_GunWounds_TypeInfo;
														pIVar19 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets;
														pIVar18 = pIVar19[2].interfaceType;
														pIVar19[2].interfaceType = *(Il2CppClass **)&pIVar19[1].offset;
														func_0x02614f88(pSVar13.interfaceOffsets + 2);
														pSVar13 = SunsetCourt_GunWounds_TypeInfo;
														*(Il2CppClass **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[1].offset = pIVar18;
														func_0x02614f88(&pSVar13.interfaceOffsets[1].offset,pIVar18);
														pSVar13 = SunsetCourt_GunWounds_TypeInfo;
														pIVar19 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets;
														pIVar18 = pIVar19[3].interfaceType;
														pIVar19[3].interfaceType = *(Il2CppClass **)&pIVar19[2].offset;
														func_0x02614f88(pSVar13.interfaceOffsets + 3);
														pSVar13 = SunsetCourt_GunWounds_TypeInfo;
														*(Il2CppClass **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[2].offset = pIVar18;
														func_0x02614f88(&pSVar13.interfaceOffsets[2].offset,pIVar18);
														bVar2 = true;
													}
												}
											}
										}
									}
								}
								iVar22 = iVar22 + 1;
								pIVar18 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[1].interfaceType;
								if (pIVar18 == null) goto LAB_02ab95e8;
							}
						}
					}
					iVar21 = iVar21 + 1;
					pIVar18 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets.interfaceType;
				} while (pIVar18 != null);
			}
		}
		LAB_02ab95e8:
		ThrowNullReferenceException();
	}

	private static bool RaySphere(Ray r, Vector3 c, float rad, float max)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;

		fVar1 = (r.m_Origin).x - c.x;
		fVar2 = (r.m_Origin).y - c.y;
		fVar4 = (r.m_Origin).z - c.z;
		fVar3 = (fVar1 * fVar1 + fVar2 * fVar2 + fVar4 * fVar4) - rad * rad;
		fVar1 = fVar4 * (r.m_Direction).z + fVar1 * (r.m_Direction).x + fVar2 * (r.m_Direction).y;
		if (((fVar3 <= 0.0) || (fVar1 <= 0.0)) && (fVar3 = fVar1 * fVar1 - fVar3, 0.0 <= fVar3)) {
			return -fVar1 - SQRT(fVar3) < max;
		}
		return false;
	}

	private static Transform AnchorOf(SkinnedMeshRenderer r, int tri)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		UnityEngine_Transform_array *pUVar4;
		UnityEngine_Mesh_o *this;
		Il2CppClass *pIVar5;
		ulong uVar6;
		long *plVar7;
		long lVar8;
		undefined8 uVar9;
		UnityEngine_Transform_o *pUVar10;
		uint uVar11;
		float fVar12;
		float fVar13;
		UnityEngine_BoneWeight_array *pUStack_38;

		pUStack_38 = 0x0;
		if (r == null) {
		LAB_02aba54c:
			ThrowNullReferenceException();
		}
		pUVar4 = UnityEngine_SkinnedMeshRenderer.get_bones(r);
		if ((pUVar4 == null) || (pUVar4.Length == 0)) {
			pUVar10 = UnityEngine_SkinnedMeshRenderer.get_rootBone(r);
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
			if (!bVar3) {
				lVar8 = r.m_CachedPtr;
				if (lVar8 == 0) {
					FUN_05931ee8(r,0);
				}
				if (pcRam00000000063b9b50 == (code *)0x0) {
					pcRam00000000063b9b50 = (code *)func_0x02614fa0(&UNK_01132033 /* constant table: int[] {1953066581, 1735279993, 778399337, 1886220099} */);
				}
				uVar6 = (*pcRam00000000063b9b50)(lVar8);
				pMVar2 = Method_UnityEngine_Object_MarshalledUnityObject_Unmarshal<Transform>__;
				if (*(long *)(Method_UnityEngine_Object_MarshalledUnityObject_Unmarshal<Transform>__ + 0x38) == 0) {
					func_0x02650e78(Method_UnityEngine_Object_MarshalledUnityObject_Unmarshal<Transform>__);
				}
				if (uVar6 != 0) {
					if ((uVar6 & 1) == 0) {
						plVar7 = (long *)FUN_048f03d4();
						lVar8 = *plVar7;
					}
					else {
						lVar8 = FUN_047be584(uVar6,0);
					}
					if (lVar8 != 0) {
						uVar9 = **(undefined8 **)(pMVar2 + 0x38);
						pUVar10 = func_0x0261508c(lVar8,uVar9);
						if (pUVar10 != null) {
							return pUVar10;
						}
						FUN_026156ac(lVar8,uVar9);
					}
				}
				return 0x0;
			}
			lVar8 = r.m_CachedPtr;
			if (lVar8 == 0) {
				FUN_05931ee8(r,0);
			}
			if (pcRam00000000063b90c0 == (code *)0x0) {
				pcRam00000000063b90c0 = (code *)func_0x02614fa0(&UNK_01131d4a /* constant table: int[] {1953066581, 1735279993, 778399337, 1852402515} */);
			}
			uVar6 = (*pcRam00000000063b90c0)(lVar8);
			pMVar2 = Method_UnityEngine_Object_MarshalledUnityObject_Unmarshal<Transform>__;
			if (*(long *)(Method_UnityEngine_Object_MarshalledUnityObject_Unmarshal<Transform>__ + 0x38) == 0) {
				func_0x02650e78(Method_UnityEngine_Object_MarshalledUnityObject_Unmarshal<Transform>__);
			}
			if (uVar6 != 0) {
				if ((uVar6 & 1) == 0) {
					plVar7 = (long *)FUN_048f03d4();
					lVar8 = *plVar7;
				}
				else {
					lVar8 = FUN_047be584(uVar6,0);
				}
				if (lVar8 != 0) {
					uVar9 = **(undefined8 **)(pMVar2 + 0x38);
					pUVar10 = func_0x0261508c(lVar8,uVar9);
					if (pUVar10 != null) {
						return pUVar10;
					}
					FUN_026156ac(lVar8,uVar9);
				}
			}
			return 0x0;
		}
		this = UnityEngine_SkinnedMeshRenderer.get_sharedMesh(r);
		if (*(int *)&SunsetCourt_GunWounds_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GunWounds_TypeInfo);
		}
		pIVar5 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[4].interfaceType;
		if (pIVar5 == null) goto LAB_02aba54c;
		bVar3 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue(pIVar5, this,(System___Canon_o **)&pUStack_38,  Method_System_Collections_Generic_Dictionary<Mesh,_BoneWeight[]>_TryGetValue__);
		if (!bVar3) {
			if (this == null) goto LAB_02aba54c;
			pIVar5 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[4].interfaceType;
			pUStack_38 = UnityEngine_Mesh.get_boneWeights(this);
			if (pIVar5 == null) goto LAB_02aba54c;
			System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(pIVar5, this,pUStack_38,  Method_System_Collections_Generic_Dictionary<Mesh,_BoneWeight[]>_set_Item__);
		}
		if ((pUStack_38 != null) && (pUStack_38.Length != 0)) {
			pIVar5 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[6].interfaceType;
			if (pIVar5 == null) goto LAB_02aba54c;
			fVar12 = -1.0;
			lVar8 = 0;
			uVar11 = 0;
			do {
				if ((ulong)*(uint *)&pIVar5.namespaze * 4 - lVar8 == 0) goto LAB_02aba548;
				uVar1 = *(uint *)((long)&(pIVar5.byval_arg).data + lVar8);
				if (((-1 < (int)uVar1) && ((int)uVar1 < (int)pUStack_38.Length)) && (fVar13 = pUStack_38[uVar1].m_Weight0, fVar12 < fVar13)) {
					uVar11 = pUStack_38[uVar1].m_BoneIndex0;
					fVar12 = fVar13;
				}
				lVar8 = lVar8 + 4;
			} while (lVar8 != 0xc);
			if ((-1 < (int)uVar11) && ((int)uVar11 < (int)pUVar4.Length)) {
				pUVar10 = pUVar4[uVar11];
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
				if (bVar3) {
					if (uVar11 < (uint)pUVar4.Length) {
						return pUVar4[uVar11];
					}
		LAB_02aba548:
					ThrowIndexOutOfRangeException();
				}
				pUVar10 = UnityEngine_SkinnedMeshRenderer.get_rootBone(r);
				goto LAB_02aba4d4;
			}
		}
		pUVar10 = UnityEngine_SkinnedMeshRenderer.get_rootBone(r);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		LAB_02aba4d4:
		bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if (bVar3) {
			pUVar10 = UnityEngine_SkinnedMeshRenderer.get_rootBone(r);
		}
		else {
			pUVar10 = UnityEngine_Component.get_transform(r);
		}
		return pUVar10;
	}

	private static bool RayTris(List<Vector3> v, List<int> tris, Ray ray, float max, out float tBest, out int triBest, out Vector3 nBest)
	{
		bool bVar1;
		undefined4 uVar2;
		char cVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		int iVar7;
		int iVar8;
		uint uVar9;
		Il2CppRuntimeInterfaceOffsetPair *pIVar10;
		int index;
		Il2CppClass *pIVar11;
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
		UnityEngine_Vector3_o UVar31;
		UnityEngine_Vector3_o UVar32;

		*tBest = max;
		*triBest = -1;
		pIVar10 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
		uVar2 = *(undefined4 *)&pIVar10[1].field_0xc;
		fVar14 = *(float *)&pIVar10[2].interfaceType;
		nBest.x = (float)pIVar10[1].offset;
		nBest.y = (float)uVar2;
		nBest.z = fVar14;
		if (tris != null) {
			if (2 < tris._size) {
				fVar15 = (ray.m_Origin).x;
				fVar14 = (ray.m_Origin).y;
				bVar1 = false;
				index = 2;
				fVar16 = (ray.m_Origin).z;
				fVar19 = (ray.m_Direction).x;
				fVar17 = (ray.m_Direction).y;
				fVar12 = (ray.m_Direction).z;
				do {
					iVar8 = index + -2;
					iVar7 = System_Collections_Generic_List<int>.get_Item(tris,iVar8,null);
					if (v == null) goto LAB_02aba274;
					UVar31 = System_Collections_Generic_List<Vector3>.get_Item(v,iVar7,null);
					fVar24 = UVar31.z;
					fVar23 = UVar31.y;
					fVar22 = UVar31.x;
					iVar7 = System_Collections_Generic_List<int>.get_Item(tris,index + -1,null);
					UVar31 = System_Collections_Generic_List<Vector3>.get_Item(v,iVar7,null);
					iVar7 = System_Collections_Generic_List<int>.get_Item(tris,index,null);
					UVar32 = System_Collections_Generic_List<Vector3>.get_Item(v,iVar7,null);
					fVar30 = UVar32.y - fVar23;
					fVar28 = UVar32.z - fVar24;
					fVar29 = UVar32.x - fVar22;
					fVar25 = UVar31.x - fVar22;
					fVar26 = UVar31.y - fVar23;
					fVar27 = UVar31.z - fVar24;
					fVar18 = fVar17 * fVar28 - fVar12 * fVar30;
					fVar20 = fVar12 * fVar29 - fVar19 * fVar28;
					fVar21 = fVar19 * fVar30 - fVar17 * fVar29;
					fVar13 = fVar27 * fVar21 + fVar25 * fVar18 + fVar26 * fVar20;
					if ((fVar13 <= -1e-09) || (1e-09 <= fVar13)) {
						fVar22 = fVar15 - fVar22;
						fVar23 = fVar14 - fVar23;
						fVar13 = 1.0 / fVar13;
						fVar24 = fVar16 - fVar24;
						fVar18 = (fVar24 * fVar21 + fVar22 * fVar18 + fVar23 * fVar20) * fVar13;
						bVar4 = false;
						bVar5 = false;
						bVar6 = false;
						if (0.0 <= fVar18) {
							bVar4 = false;
							bVar5 = false;
							bVar6 = true;
							if (!NAN(fVar18)) {
								bVar4 = fVar18 < 1.0;
								bVar5 = fVar18 == 1.0;
								bVar6 = false;
							}
						}
						if (bVar5 || bVar4 != bVar6) {
							fVar20 = fVar23 * fVar27 - fVar24 * fVar26;
							fVar24 = fVar24 * fVar25 - fVar22 * fVar27;
							fVar22 = fVar22 * fVar26 - fVar23 * fVar25;
							fVar23 = (fVar12 * fVar22 + fVar19 * fVar20 + fVar17 * fVar24) * fVar13;
							fVar18 = fVar18 + fVar23;
							bVar4 = false;
							bVar5 = false;
							bVar6 = false;
							if (0.0 <= fVar23) {
								bVar4 = false;
								bVar5 = false;
								bVar6 = true;
								if (!NAN(fVar18)) {
									bVar4 = fVar18 < 1.0;
									bVar5 = fVar18 == 1.0;
									bVar6 = false;
								}
							}
							if (((bVar5 || bVar4 != bVar6) && (fVar13 = (fVar28 * fVar22 + fVar29 * fVar20 + fVar30 * fVar24) * fVar13, 0.0001 < fVar13)) && (fVar13 < *tBest)) {
								*tBest = fVar13;
								cVar3 = cRam000000000639d598;
								*triBest = iVar8 / 3;
								if (cVar3 == '\0') {
									func_0x02614fd4(&System_Math_TypeInfo);
									cRam000000000639d598 = '\x01';
								}
								if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								fVar22 = fVar26 * fVar28 - fVar27 * fVar30;
								fVar13 = fVar27 * fVar29 - fVar25 * fVar28;
								fVar23 = fVar25 * fVar30 - fVar26 * fVar29;
								fVar18 = SQRT(fVar23 * fVar23 + fVar22 * fVar22 + fVar13 * fVar13);
								if (fVar18 <= 1e-05) {
									pIVar10 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
									fVar22 = *(float *)&pIVar10.interfaceType;
									fVar13 = *(float *)((long)&pIVar10.interfaceType + 4);
									fVar23 = (float)pIVar10.offset;
								}
								else {
									fVar22 = fVar22 / fVar18;
									fVar13 = fVar13 / fVar18;
									fVar23 = fVar23 / fVar18;
								}
								nBest.x = fVar22;
								nBest.y = fVar13;
								nBest.z = fVar23;
								if (!bVar1) {
									if (*(int *)&SunsetCourt_GunWounds_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									bVar1 = true;
								}
								pIVar11 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[6].interfaceType;
								iVar8 = System_Collections_Generic_List<int>.get_Item(tris,iVar8,null);
								if (pIVar11 == null) goto LAB_02aba274;
								if (*(int *)&pIVar11.namespaze == 0) {
		LAB_02aba278:
									ThrowIndexOutOfRangeException();
								}
								*(int *)&(pIVar11.byval_arg).data = iVar8;
								pIVar11 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[6].interfaceType;
								iVar8 = System_Collections_Generic_List<int>.get_Item(tris,index + -1,null);
								if (pIVar11 == null) goto LAB_02aba274;
								if (((ulong)pIVar11.namespaze & 0xfffffffe) == 0) goto LAB_02aba278;
								*(int *)((long)&(pIVar11.byval_arg).data + 4) = iVar8;
								pIVar11 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[6].interfaceType;
								uVar9 = System_Collections_Generic_List<int>.get_Item(tris,index,null);
								if (pIVar11 == null) goto LAB_02aba274;
								if (*(uint *)&pIVar11.namespaze < 3) goto LAB_02aba278;
								(pIVar11.byval_arg).bits = uVar9;
							}
						}
					}
					index = index + 3;
				} while (index < tris._size);
			}
			return (bool)((byte)~(byte)((uint)*triBest >> 0x18) >> 7);
		}
		LAB_02aba274:
		ThrowNullReferenceException();
	}

	public static void GatherSurface(Vector3 centre, float radius)
	{
		uint uVar1;
		SunsetCourt_GunWounds_c *pSVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		int iVar7;
		Il2CppClass *pIVar8;
		long lVar9;
		Il2CppRuntimeInterfaceOffsetPair *pIVar10;
		System_Int32_array *pSVar11;
		int index;
		Il2CppClass *pIVar12;
		System_Collections_Generic_List_int__o *pSVar13;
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
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Vector3_o UVar28;
		UnityEngine_Vector3_o UVar29;

		fVar18 = centre.z;
		fVar16 = centre.y;
		fVar14 = centre.x;
		if (*(int *)&SunsetCourt_GunWounds_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar2 = SunsetCourt_GunWounds_TypeInfo;
		lVar9 = *(long *)&SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[6].offset;
		if (lVar9 != 0) {
			*(undefined4 *)(lVar9 + 0x18) = 0;
			*(int *)(lVar9 + 0x1c) = *(int *)(lVar9 + 0x1c) + 1;
			pIVar10 = pSVar2.interfaceOffsets;
			pIVar8 = pIVar10[3].interfaceType;
			if (pIVar8 != null) {
				fVar25 = radius * radius;
				index = 0;
				do {
					iVar7 = index + 2;
					if (*(int *)&pIVar8.namespaze <= iVar7) {
						return;
					}
					pIVar12 = pIVar10[2].interfaceType;
					iVar6 = System_Collections_Generic_List<int>.get_Item(pIVar8,index, 0x0);
					if (pIVar12 == null) break;
					UVar27 = System_Collections_Generic_List<Vector3>.get_Item(pIVar12,iVar6, 0x0);
					pIVar8 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[3].interfaceType;
					if (pIVar8 == null) break;
					pIVar12 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[2].interfaceType;
					iVar6 = System_Collections_Generic_List<int>.get_Item(pIVar8,index + 1, 0x0);
					if (pIVar12 == null) break;
					UVar28 = System_Collections_Generic_List<Vector3>.get_Item(pIVar12,iVar6, 0x0);
					pIVar8 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[3].interfaceType;
					if (pIVar8 == null) break;
					pIVar12 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[2].interfaceType;
					iVar6 = System_Collections_Generic_List<int>.get_Item(pIVar8,iVar7, 0x0);
					if (pIVar12 == null) break;
					UVar29 = System_Collections_Generic_List<Vector3>.get_Item(pIVar12,iVar6, 0x0);
					fVar20 = UVar27.x - fVar14;
					fVar22 = UVar28.x - fVar14;
					fVar15 = UVar29.x - fVar14;
					fVar21 = UVar27.y - fVar16;
					fVar23 = UVar28.y - fVar16;
					fVar24 = UVar27.z - fVar18;
					fVar17 = UVar29.y - fVar16;
					fVar26 = UVar28.z - fVar18;
					fVar19 = UVar29.z - fVar18;
					fVar22 = fVar26 * fVar26 + fVar22 * fVar22 + fVar23 * fVar23;
					fVar15 = fVar19 * fVar19 + fVar15 * fVar15 + fVar17 * fVar17;
					bVar4 = true;
					if ((fVar25 <= fVar24 * fVar24 + fVar20 * fVar20 + fVar21 * fVar21) && (bVar4 = false, !NAN(fVar22) && !NAN(fVar25))) {
						bVar4 = fVar22 < fVar25;
					}
					bVar5 = true;
					if ((!bVar4) && (bVar5 = false, !NAN(fVar15) && !NAN(fVar25))) {
						bVar5 = fVar15 < fVar25;
					}
					if (bVar5) {
						pIVar8 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[3].interfaceType;
						if (pIVar8 == null) break;
						pSVar13 = *(System_Collections_Generic_List_int__o **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[6].offset;
						iVar6 = System_Collections_Generic_List<int>.get_Item(pIVar8,index, 0x0);
						pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
						if (pSVar13 == null) break;
						pSVar11 = pSVar13._items;
						pSVar13._version = pSVar13._version + 1;
						if (pSVar11 == null) break;
						uVar1 = pSVar13._size;
						if (uVar1 < (uint)pSVar11.Length) {
							pSVar13._size = uVar1 + 1;
							if ((uint)pSVar11.Length <= uVar1) goto LAB_02aba8dc;
							pSVar11[(int)uVar1] = iVar6;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(pSVar13,iVar6,*(MethodInfo_34DA930 **)(*(long *)(pMVar3 + 0x38) + 0x58));
						}
						pIVar8 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[3].interfaceType;
						if (pIVar8 == null) break;
						pSVar13 = *(System_Collections_Generic_List_int__o **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[6].offset;
						iVar6 = System_Collections_Generic_List<int>.get_Item(pIVar8,index + 1, 0x0);
						pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
						if (pSVar13 == null) break;
						pSVar11 = pSVar13._items;
						pSVar13._version = pSVar13._version + 1;
						if (pSVar11 == null) break;
						uVar1 = pSVar13._size;
						if (uVar1 < (uint)pSVar11.Length) {
							pSVar13._size = uVar1 + 1;
							if ((uint)pSVar11.Length <= uVar1) goto LAB_02aba8dc;
							pSVar11[(int)uVar1] = iVar6;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(pSVar13,iVar6,*(MethodInfo_34DA930 **)(*(long *)(pMVar3 + 0x38) + 0x58));
						}
						pIVar8 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[3].interfaceType;
						if (pIVar8 == null) break;
						pSVar13 = *(System_Collections_Generic_List_int__o **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[6].offset;
						iVar7 = System_Collections_Generic_List<int>.get_Item(pIVar8,iVar7, 0x0);
						pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
						if (pSVar13 == null) break;
						pSVar11 = pSVar13._items;
						pSVar13._version = pSVar13._version + 1;
						if (pSVar11 == null) break;
						uVar1 = pSVar13._size;
						if (uVar1 < (uint)pSVar11.Length) {
							pSVar13._size = uVar1 + 1;
							if ((uint)pSVar11.Length <= uVar1) {
		LAB_02aba8dc:
								ThrowIndexOutOfRangeException();
							}
							pSVar11[(int)uVar1] = iVar7;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(pSVar13,iVar7,*(MethodInfo_34DA930 **)(*(long *)(pMVar3 + 0x38) + 0x58));
						}
					}
					index = index + 3;
					pIVar10 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets;
					pIVar8 = pIVar10[3].interfaceType;
				} while (pIVar8 != null);
			}
		}
		ThrowNullReferenceException();
	}

	public static bool Project(Vector3 p, Vector3 n, out Vector3 sp, out Vector3 sn)
	{
		bool bVar1;
		char cVar2;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		System_Collections_Generic_List_int__o *pSVar7;
		Il2CppRuntimeInterfaceOffsetPair *pIVar8;
		int index;
		Il2CppClass *pIVar9;
		bool bVar10;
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
		UnityEngine_Vector3_o UVar30;
		UnityEngine_Vector3_o UVar31;
		float fStack_c8;

		fVar21 = n.z;
		fVar18 = n.y;
		fVar16 = n.x;
		sp.x = p.x;
		sp.y = p.y;
		sp.z = p.z;
		sn.x = fVar16;
		sn.y = fVar18;
		sn.z = fVar21;
		bVar1 = false;
		bVar10 = false;
		fVar19 = p.x + fVar16 * 0.05;
		fVar13 = p.y + fVar18 * 0.05;
		index = 2;
		fVar11 = p.z + fVar21 * 0.05;
		fStack_c8 = 0.12;
		while( true ) {
			if (!bVar1) {
				if (*(int *)&SunsetCourt_GunWounds_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar1 = true;
			}
			pSVar7 = *(System_Collections_Generic_List_int__o **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[6].offset;
			if (pSVar7 == null) break;
			if (pSVar7._size <= index) {
				return bVar10;
			}
			pIVar9 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[2].interfaceType;
			iVar6 = System_Collections_Generic_List<int>.get_Item(pSVar7,index + -2,null);
			if (pIVar9 == null) break;
			UVar30 = System_Collections_Generic_List<Vector3>.get_Item(pIVar9,iVar6, 0x0);
			fVar23 = UVar30.z;
			fVar22 = UVar30.y;
			fVar20 = UVar30.x;
			pSVar7 = *(System_Collections_Generic_List_int__o **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[6].offset;
			if (pSVar7 == null) break;
			pIVar9 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[2].interfaceType;
			iVar6 = System_Collections_Generic_List<int>.get_Item(pSVar7,index + -1,null);
			if (pIVar9 == null) break;
			UVar30 = System_Collections_Generic_List<Vector3>.get_Item(pIVar9,iVar6, 0x0);
			pSVar7 = *(System_Collections_Generic_List_int__o **) &SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[6].offset;
			if (pSVar7 == null) break;
			pIVar9 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[2].interfaceType;
			iVar6 = System_Collections_Generic_List<int>.get_Item(pSVar7,index,null);
			if (pIVar9 == null) break;
			UVar31 = System_Collections_Generic_List<Vector3>.get_Item(pIVar9,iVar6, 0x0);
			cVar2 = cRam000000000639d598;
			fVar29 = UVar31.y - fVar22;
			fVar24 = UVar31.z - fVar23;
			fVar26 = UVar31.x - fVar20;
			fVar27 = UVar30.x - fVar20;
			fVar28 = UVar30.y - fVar22;
			fVar25 = UVar30.z - fVar23;
			fVar14 = fVar21 * fVar29 - fVar18 * fVar24;
			fVar15 = fVar16 * fVar24 - fVar21 * fVar26;
			fVar17 = fVar18 * fVar26 - fVar16 * fVar29;
			fVar12 = fVar25 * fVar17 + fVar27 * fVar14 + fVar28 * fVar15;
			if ((fVar12 <= -1e-09) || (1e-09 <= fVar12)) {
				fVar20 = fVar19 - fVar20;
				fVar22 = fVar13 - fVar22;
				fVar12 = 1.0 / fVar12;
				fVar23 = fVar11 - fVar23;
				fVar14 = (fVar23 * fVar17 + fVar20 * fVar14 + fVar22 * fVar15) * fVar12;
				bVar3 = false;
				bVar4 = false;
				bVar5 = false;
				if (0.0 <= fVar14) {
					bVar3 = false;
					bVar4 = false;
					bVar5 = true;
					if (!NAN(fVar14)) {
						bVar3 = fVar14 < 1.0;
						bVar4 = fVar14 == 1.0;
						bVar5 = false;
					}
				}
				if (bVar4 || bVar3 != bVar5) {
					fVar15 = fVar22 * fVar25 - fVar23 * fVar28;
					fVar23 = fVar23 * fVar27 - fVar20 * fVar25;
					fVar20 = fVar20 * fVar28 - fVar22 * fVar27;
					fVar22 = ((fVar23 * -fVar18 - fVar16 * fVar15) - fVar21 * fVar20) * fVar12;
					fVar14 = fVar14 + fVar22;
					bVar3 = false;
					bVar4 = false;
					bVar5 = false;
					if (0.0 <= fVar22) {
						bVar3 = false;
						bVar4 = false;
						bVar5 = true;
						if (!NAN(fVar14)) {
							bVar3 = fVar14 < 1.0;
							bVar4 = fVar14 == 1.0;
							bVar5 = false;
						}
					}
					if (bVar4 || bVar3 != bVar5) {
						fVar12 = (fVar20 * fVar24 + fVar15 * fVar26 + fVar23 * fVar29) * fVar12;
						bVar3 = false;
						if ((0.0 < fVar12) && (bVar3 = false, !NAN(fVar12) && !NAN(fStack_c8))) {
							bVar3 = fVar12 < fStack_c8;
						}
						if (bVar3) {
							sp.x = fVar19 - fVar16 * fVar12;
							sp.y = fVar13 - fVar18 * fVar12;
							sp.z = fVar11 - fVar21 * fVar12;
							if (cVar2 == '\0') {
								func_0x02614fd4(&System_Math_TypeInfo);
								cRam000000000639d598 = '\x01';
							}
							if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							fVar20 = fVar28 * fVar24 - fVar25 * fVar29;
							fVar22 = fVar25 * fVar26 - fVar27 * fVar24;
							fVar23 = fVar27 * fVar29 - fVar28 * fVar26;
							fVar14 = SQRT(fVar23 * fVar23 + fVar20 * fVar20 + fVar22 * fVar22);
							if (fVar14 <= 1e-05) {
								pIVar8 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
								fVar20 = *(float *)&pIVar8.interfaceType;
								fVar22 = *(float *)((long)&pIVar8.interfaceType + 4);
								fVar23 = (float)pIVar8.offset;
							}
							else {
								fVar20 = fVar20 / fVar14;
								fVar22 = fVar22 / fVar14;
								fVar23 = fVar23 / fVar14;
							}
							sn.x = fVar20;
							sn.y = fVar22;
							sn.z = fVar23;
							if (fVar21 * fVar23 + fVar16 * fVar20 + fVar18 * fVar22 < 0.0) {
								sn.x = -fVar20;
								sn.y = -fVar22;
								sn.z = -fVar23;
							}
							bVar10 = true;
							fStack_c8 = fVar12;
						}
					}
				}
			}
			index = index + 3;
		}
		ThrowNullReferenceException();
	}

	public static void Wound(GunWounds.Hit h, Vector3 shotDir, float size = 1, bool exit = False)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		Il2CppClass *pIVar5;
		SunsetCourt_GunWound_o *pSVar6;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Object_o *pUVar8;
		UnityEngine_GameObject_o *this;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar9;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		Il2CppRuntimeInterfaceOffsetPair *pIVar10;
		char *pcVar11;
		int iVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		undefined8 unaff_d12;
		UnityEngine_Vector3_o from;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o v;
		SunsetCourt_CourtworkAvatar_o *pSStackY_c0;
		UnityEngine_Vector3_o UStackY_b8;
		undefined8 uStackY_a8;
		float fStack_90;
		float fStack_8c;
		float fStack_88;
		float fStack_84;

		fStack_90 = (float)unaff_d12;
		fStack_8c = (float)((ulong)unaff_d12 >> 0x20);
		bVar4 = false;
		bVar2 = false;
		iVar12 = 0;
		do {
			if (!bVar4) {
				if (*(int *)&SunsetCourt_GunWounds_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar4 = true;
			}
			pIVar5 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[7].interfaceType;
			if (pIVar5 == null) goto LAB_02ab99ec;
			if (*(int *)&pIVar5.namespaze <= iVar12) break;
			pSVar6 =  System_Collections_Generic_List<__Canon>.get_Item(pIVar5,iVar12, 0x0);
			if (!bVar2) {
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar2 = true;
			}
			bVar3 = UnityEngine_Object.op_Inequality(pSVar6,null);
			if (bVar3) {
				if (pSVar6 == null) goto LAB_02ab99ec;
				bVar3 = UnityEngine_Object.op_Equality(pSVar6._Who_k__BackingField, h.avatar);
				if (bVar3) {
					pUVar7 = UnityEngine_Component.get_transform(pSVar6);
					if (pUVar7 == null) goto LAB_02ab99ec;
					UVar21 = UnityEngine_Transform.get_position(pUVar7);
					fVar13 = UVar21.x - (h.point).x;
					fVar15 = UVar21.y - (h.point).y;
					fVar17 = UVar21.z - (h.point).z;
					if (fVar13 * fVar13 + fVar15 * fVar15 + fVar17 * fVar17 < 0.001225) goto SunsetCourt_GunWound__Again;
				}
			}
			iVar12 = iVar12 + 1;
		} while( true );
		while( true ) {
			pUVar8 =  System_Collections_Generic_List<__Canon>.get_Item(pIVar5,0,null);
			pIVar5 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[7].interfaceType;
			if (pIVar5 == null) break;
			System_Collections_Generic_List<__Canon>.RemoveAt(pIVar5,0,null);
			if (!bVar2) {
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar2 = true;
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar8,null);
			if (bVar4) {
				if (pUVar8 == null) break;
				pUVar8 =  UnityEngine_Component.get_gameObject(pUVar8);
				UnityEngine_Object.Destroy(pUVar8);
			}
			pIVar5 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[7].interfaceType;
			if (pIVar5 == null) break;
			if (*(int *)&pIVar5.namespaze < 0x12) {
				this = func_0x02615454(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(this,"GunWound");
				if (this != null) {
					pSVar6 =  UnityEngine_GameObject.AddComponent<__Canon>(this, Method_UnityEngine_GameObject_AddComponent<GunWound>__);
					pMVar9 = Method_System_Collections_Generic_List<GunWound>_Add__;
					pIVar5 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[7].interfaceType;
					if (pIVar5 != null) {
						pcVar11 = pIVar5.name;
						*(int *)((long)&pIVar5.namespaze + 4) = *(int *)((long)&pIVar5.namespaze + 4) + 1;
						if (pcVar11 != (char *)0x0) {
							uVar1 = *(uint *)&pIVar5.namespaze;
							if (uVar1 < *(uint *)(pcVar11 + 0x18)) {
								*(uint *)&pIVar5.namespaze = uVar1 + 1;
								*(SunsetCourt_GunWound_o **)(pcVar11 + (long)(int)uVar1 * 8 + 0x20) = pSVar6;
								func_0x02614f88(pcVar11 + (long)(int)uVar1 * 8 + 0x20,pSVar6);
							}
							else {
								System_Collections_Generic_List<__Canon>.AddWithResize(pIVar5,pSVar6, *(MethodInfo_35D41F4 **)(*(long *)(pMVar9 + 0x38) + 0x58));
							}
							if (pSVar6 != null) {
								UStackY_b8.x = (h.point).x;
								UStackY_b8.y = (h.point).y;
								pSStackY_c0 = h.avatar;
								uStackY_a8._0_4_ = (h.normal).y;
								uStackY_a8._4_4_ = (h.normal).z;
								register0x00005020 = *(undefined8 *)&(h.point).z;
								SunsetCourt_GunWound.Init(pSVar6,&pSStackY_c0,shotDir,size,exit,in_x3);
								return;
							}
						}
					}
				}
				break;
			}
		}
		LAB_02ab99ec:
		ThrowNullReferenceException();
		SunsetCourt_GunWound__Again:
		fStack_90 = shotDir.x;
		fStack_8c = shotDir.y;
		fStack_88 = shotDir.z;
		uStackY_a8._0_4_ = 0.12;
		fVar15 = (float)NEON_fminnm(pSVar6.age,0x3df5c28f);
		fVar13 = (float)NEON_fminnm(pSVar6.size * 1.12,0x40266666);
		pSVar6.age = fVar15;
		pSVar6.size = fVar13;
		if (exit) {
			iVar12 = 0xe;
			uStackY_a8._0_4_ = 0.12;
			uStackY_a8._4_4_ = 0.016;
			do {
				pUVar7 = UnityEngine_Component.get_transform(pSVar6);
				if (pUVar7 == null) goto LAB_02abb00c;
				UVar21 = UnityEngine_Transform.get_position(pUVar7);
				fStack_84 = UVar21.z;
				fVar13 = (pSVar6.n).x;
				fVar15 = (pSVar6.n).y;
				fVar17 = (pSVar6.n).z;
				UVar22 = UnityEngine_Random.get_insideUnitSphere();
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar14 = fStack_90 + UVar22.x * 0.4;
				fVar16 = fStack_8c + UVar22.y * 0.4;
				fVar18 = fStack_88 + UVar22.z * 0.4;
				fVar19 = SQRT(fVar18 * fVar18 + fVar14 * fVar14 + fVar16 * fVar16);
				if (fVar19 <= 1e-05) {
					pIVar10 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
					fVar14 = *(float *)&pIVar10.interfaceType;
					fVar16 = *(float *)((long)&pIVar10.interfaceType + 4);
					fVar18 = (float)pIVar10.offset;
				}
				else {
					fVar14 = fVar14 / fVar19;
					fVar16 = fVar16 / fVar19;
					fVar18 = fVar18 / fVar19;
				}
				fVar20 = fStack_84 + fVar17 * 0.004;
				fVar17 = UnityEngine_Random.Range(2.0,6.0);
				fVar19 = UnityEngine_Random.Range(0.007,uStackY_a8._4_4_);
				UVar22.y = UVar21.y + fVar15 * 0.004;
				UVar22.x = UVar21.x + fVar13 * 0.004;
				UVar22.z = fVar20;
				v.y = fVar16 * fVar17;
				v.x = fVar14 * fVar17;
				v.z = fVar18 * fVar17;
				SunsetCourt_GunWound.Drop(pSVar6,UVar22,v,fVar19,method_00);
				iVar12 = iVar12 + -1;
			} while (iVar12 != 0);
		}
		else {
			UVar21.y = fStack_8c;
			UVar21.x = fStack_90;
			UVar21.z = fStack_88;
			SunsetCourt_GunWound.Burst(pSVar6,UVar21,10,1.2,4.0,true,in_x3);
		}
		pUVar7 = UnityEngine_Component.get_transform(pSVar6);
		if (pUVar7 != null) {
			UVar21 = UnityEngine_Transform.get_position(pUVar7);
			if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fStack_88 = 0.0;
			fStack_84 = 0.0;
			fStack_90 = 0.0;
			fStack_8c = 0.0;
			fVar13 = UnityEngine_Random.Range(-0.06,0.06);
			fVar15 = UnityEngine_Random.Range(-0.06,0.06);
			UVar22 = * ((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType + 4);
			pMVar9 = extraout_x1;
			if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				pMVar9 = extraout_x1_00;
			}
			from.y = UVar21.y + 0.0;
			from.x = UVar21.x + fVar13;
			from.z = UVar21.z + fVar15;
			SunsetCourt_GunBlood.World(from,UVar22,3.0,&fStack_90,pMVar9);
			return;
		}
		LAB_02abb00c:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		Il2CppClass *this;

		this = func_0x02615454(System_Collections_Generic_List<CourtworkAvatar>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(this, Method_System_Collections_Generic_List<CourtworkAvatar>__ctor__);
		SunsetCourt_GunWounds_TypeInfo.interfaceOffsets.interfaceType = this;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)SunsetCourt_GunWounds_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_GunWounds_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}
}

