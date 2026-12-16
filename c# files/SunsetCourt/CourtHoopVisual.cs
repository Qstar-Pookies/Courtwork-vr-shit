// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
internal static class CourtHoopVisual // TypeDefIndex: 1991
{
	// Fields
	private static GameObject source; // 0x0
	internal static readonly Vector3 HingeHoop; // 0x8
	private const int RimPieces = 40;

	// Methods

	private static void FitGlass(BoxCollider glass, Transform board)
	{
		int iVar1;
		bool bVar2;
		UnityEngine_Object_o *exists;
		UnityEngine_Mesh_o *this;
		UnityEngine_Transform_o *__this_00;
		float fVar3;
		float fVar4;
		uint uVar5;
		float fVar6;
		ulong uVar7;
		undefined8 uVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Bounds_o UStack_90;
		UnityEngine_MeshFilter_o *pUStack_78;

		pUStack_78 = 0x0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Implicit(glass);
		if ((bVar2) && (bVar2 = UnityEngine_Object.op_Implicit(board), bVar2)) {
			if (board == null) {
		LAB_029f3dc8:
				ThrowNullReferenceException();
			}
			bVar2 = UnityEngine_Component.TryGetComponent<__Canon>(board,(System___Canon_o **)&pUStack_78,  Method_UnityEngine_Component_TryGetComponent<MeshFilter>__);
			if (bVar2) {
				if (pUStack_78 == null) goto LAB_029f3dc8;
				exists =  UnityEngine_MeshFilter.get_sharedMesh(pUStack_78);
				bVar2 = UnityEngine_Object.op_Implicit(exists);
				if (bVar2) {
					if (((pUStack_78 == null) || (this = UnityEngine_MeshFilter.get_sharedMesh(pUStack_78), this == null)) || (UnityEngine_Mesh.get_bounds(&UStack_90,this), glass == null)) goto LAB_029f3dc8;
					__this_00 = UnityEngine_Component.get_transform(glass);
					fVar3 = 3.4028235e+38;
					fVar4 = -3.4028235e+38;
					uVar5 = 0;
					fVar10 = fVar4;
					fVar11 = fVar3;
					do {
						iVar1 = 1;
						if (uVar5 < 4) {
							iVar1 = -1;
						}
						uVar7 = CONCAT44(uVar5,uVar5) & 0x200000001;
						UVar12.z = UStack_90.m_Center.z + UStack_90.m_Extents.z * (float)iVar1;
						uVar8 = NEON_scvtf(CONCAT44(-(uint)((int)(uVar7 >> 0x20) == 0),-(uint)((int)uVar7 == 0)) | 0x100000001,4);
						UVar12.x = UStack_90.m_Center.x + UStack_90.m_Extents.x * (float)uVar8;
						UVar12.y = UStack_90.m_Center.y + UStack_90.m_Extents.y * (float)((ulong)uVar8 >> 0x20);
						UVar12 = UnityEngine_Transform.TransformPoint(board,UVar12);
						if (__this_00 == null) goto LAB_029f3dc8;
						UVar12 = UnityEngine_Transform.InverseTransformPoint(__this_00,UVar12);
						fVar9 = UVar12.y;
						fVar6 = UVar12.x;
						uVar5 = uVar5 + 1;
						if (fVar6 <= fVar11) {
							fVar11 = fVar6;
						}
						if (fVar9 <= fVar3) {
							fVar3 = fVar9;
						}
						if (fVar10 <= fVar6) {
							fVar10 = fVar6;
						}
						if (fVar4 <= fVar9) {
							fVar4 = fVar9;
						}
					} while (uVar5 != 8);
					if ((0.5 <= fVar10 - fVar11) && (0.3 <= fVar4 - fVar3)) {
						UVar12 = UnityEngine_BoxCollider.get_center(glass);
						value.z = UVar12.z;
						UVar12 = UnityEngine_BoxCollider.get_size(glass);
						value_00.z = UVar12.z;
						value.x = (fVar11 + fVar10) * 0.5;
						value.y = (fVar3 + fVar4) * 0.5;
						UnityEngine_BoxCollider.set_center(glass,value);
						value_00.y = fVar4 - fVar3;
						value_00.x = fVar10 - fVar11;
						UnityEngine_BoxCollider.set_size(glass,value_00);
					}
				}
			}
		}
		return;
	}

	internal static bool Fit(Transform stand, Transform rim, Vector3 ringCentre, out Vector3 hinge)
	{
		uint uVar1;
		SunsetCourt_HoopNet_o *net;
		bool bVar2;
		bool bVar3;
		int value;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Mesh_o *ropeMesh;
		UnityEngine_Material_o *material;
		SunsetCourt_RopeNetSkin_o *x;
		Il2CppClass *pIVar7;
		UnityEngine_Transform_o *pUVar8;
		System___Canon_array *pSVar9;
		UnityEngine_GameObject_o *pUVar10;
		UnityEngine_GameObject_o *this;
		UnityEngine_Object_o *pUVar11;
		UnityEngine_PhysicsMaterial_o *value_00;
		UnityEngine_Object_c *pUVar12;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar13;
		UnityEngine_Component_o *__this_00;
		uint uVar14;
		undefined1 auVar15 [16];
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Matrix4x4_o UStack_130;
		UnityEngine_Matrix4x4_o UStack_f0;
		System___Canon_o *pSStack_b0;
		System___Canon_o *pSStack_a8;
		System___Canon_o *pSStack_a0;
		System___Canon_o *pSStack_98;
		UnityEngine_Renderer_o *pUStack_90;
		UnityEngine_MeshFilter_o *pUStack_88;
		SunsetCourt_HoopNet_o *pSStack_78;

		hinge.x = 0.0;
		hinge.y = 0.0;
		hinge.z = 0.0;
		pSStack_78 = 0x0;
		pUStack_90 = 0x0;
		pUStack_88 = 0x0;
		pSStack_a0 = 0x0;
		pSStack_98 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_a8 = 0x0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Implicit(stand);
		if (!bVar2) {
			return false;
		}
		bVar2 = UnityEngine_Object.op_Implicit(rim);
		if (!bVar2) {
			return false;
		}
		if (stand == null) goto LAB_029f4768;
		pUVar4 = UnityEngine_Transform.Find(stand,"Courtwork hoop");
		bVar2 = UnityEngine_Object.op_Implicit(pUVar4);
		if (bVar2) {
			if (pUVar4 == null) goto LAB_029f4768;
		}
		else {
			pUVar4 = UnityEngine_Transform.Find(stand,"Structure");
			bVar3 = UnityEngine_Object.op_Implicit(pUVar4);
			if (!bVar3) {
				return false;
			}
			if (*(int *)&SunsetCourt_CourtHoopVisual_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar3 = UnityEngine_Object.op_Implicit( SunsetCourt_CourtHoopVisual_TypeInfo.interfaceOffsets.interfaceType);
			if (!bVar3) {
				pIVar7 =  UnityEngine_Resources.Load<__Canon>("CourtHoopAssembly", Method_UnityEngine_Resources_Load<GameObject>__);
				SunsetCourt_CourtHoopVisual_TypeInfo.interfaceOffsets.interfaceType = pIVar7;
				func_0x02614f88(SunsetCourt_CourtHoopVisual_TypeInfo.interfaceOffsets,pIVar7);
			}
			bVar3 = UnityEngine_Object.op_Implicit( SunsetCourt_CourtHoopVisual_TypeInfo.interfaceOffsets.interfaceType);
			if (!bVar3) {
				return false;
			}
			pIVar7 = SunsetCourt_CourtHoopVisual_TypeInfo.interfaceOffsets.interfaceType;
			if ((pIVar7 == null) || (pUVar4 = UnityEngine_GameObject.get_transform(pIVar7), pUVar4 == null)) goto LAB_029f4768;
			pUVar4 = UnityEngine_Transform.Find(pUVar4,"RimAssembly");
			bVar3 = UnityEngine_Object.op_Implicit(pUVar4);
			if (!bVar3) {
				return false;
			}
			pUVar10 =  UnityEngine_Object.Instantiate<__Canon>( SunsetCourt_CourtHoopVisual_TypeInfo.interfaceOffsets.interfaceType,stand,false, Method_UnityEngine_Object_Instantiate<GameObject>__);
			if ((pUVar10 == null) || (pUVar4 = UnityEngine_GameObject.get_transform(pUVar10), pUVar4 == null)) goto LAB_029f4768;
			UnityEngine_Object.set_name(pUVar4,"Courtwork hoop");
			UVar16 = UnityEngine_Transform.InverseTransformPoint(stand,ringCentre);
			UnityEngine_Transform.set_localPosition(pUVar4,UVar16);
			UnityEngine_Transform.set_localRotation(pUVar4,*UnityEngine_Quaternion_TypeInfo.interfaceOffsets);
		}
		pMVar13 = 0x0;
		pUVar5 = UnityEngine_Transform.Find(pUVar4,"RimAssembly");
		bVar3 = UnityEngine_Object.op_Implicit(pUVar5);
		if (!bVar3) {
			if (rim != null) {
				pUVar5 = UnityEngine_Transform.Find(rim,"RimAssembly");
				pMVar13 = 0x0;
				bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
				if (bVar3) {
					if ((bVar2) && (*(int *)&SunsetCourt_CourtHoopVisual_TypeInfo.field_0xdc == 0)) {
						func_0x02615088();
					}
					SunsetCourt_CourtHoopVisual.SetHinge(pUVar4,hinge,pMVar13);
					return true;
				}
				return false;
			}
			goto LAB_029f4768;
		}
		if ((bVar2) && (*(int *)&SunsetCourt_CourtHoopVisual_TypeInfo.field_0xdc == 0)) {
			func_0x02615088();
		}
		SunsetCourt_CourtHoopVisual.SetHinge(pUVar4,hinge,pMVar13);
		if (pUVar5 == null) goto LAB_029f4768;
		UnityEngine_Transform.SetParent(pUVar5,rim,true);
		pUVar5 = UnityEngine_Transform.Find(pUVar4,"RopeNet");
		pUVar6 = UnityEngine_Transform.Find(stand,"Net");
		pSStack_78 = 0x0;
		bVar2 = UnityEngine_Object.op_Implicit(pUVar6);
		if (bVar2) {
			if (pUVar6 == null) goto LAB_029f4768;
			UnityEngine_Component.TryGetComponent<__Canon>(pUVar6,(System___Canon_o **)&pSStack_78, Method_UnityEngine_Component_TryGetComponent<HoopNet>__);
		}
		bVar2 = UnityEngine_Object.op_Implicit(pUVar5);
		if (bVar2) {
			if (pUVar5 == null) goto LAB_029f4768;
			bVar2 = UnityEngine_Component.TryGetComponent<__Canon>(pUVar5,(System___Canon_o **)&pUStack_88,  Method_UnityEngine_Component_TryGetComponent<MeshFilter>__);
			if ((bVar2) && (bVar2 = UnityEngine_Component.TryGetComponent<__Canon>(pUVar5,(System___Canon_o **)&pUStack_90,  Method_UnityEngine_Component_TryGetComponent<MeshRenderer>__), bVar2)) {
				bVar2 = UnityEngine_Object.op_Inequality(pSStack_78,null);
				if (bVar2) {
					if (pSStack_78 == null) goto LAB_029f4768;
					bVar2 = UnityEngine_Behaviour.get_enabled(pSStack_78);
					if (bVar2) {
						if (pSStack_78 == null) goto LAB_029f4768;
						bVar2 = SunsetCourt_HoopNet.get_UsesChain(pSStack_78);
						net = pSStack_78;
						if (!bVar2) {
							if (pUStack_88 == null) goto LAB_029f4768;
							ropeMesh = UnityEngine_MeshFilter.get_sharedMesh(pUStack_88);
							UnityEngine_Transform.get_localToWorldMatrix(&UStack_f0,pUVar5);
							if (pUStack_90 == null) goto LAB_029f4768;
							material = UnityEngine_Renderer.get_sharedMaterial(pUStack_90);
							UStack_130.m20 = UStack_f0.m20;
							UStack_130.m30 = UStack_f0.m30;
							UStack_130.m00 = UStack_f0.m00;
							UStack_130.m10 = UStack_f0.m10;
							UStack_130.m21 = UStack_f0.m21;
							UStack_130.m31 = UStack_f0.m31;
							UStack_130.m01 = UStack_f0.m01;
							UStack_130.m11 = UStack_f0.m11;
							UStack_130.m22 = UStack_f0.m22;
							UStack_130.m32 = UStack_f0.m32;
							UStack_130.m02 = UStack_f0.m02;
							UStack_130.m12 = UStack_f0.m12;
							UStack_130.m23 = UStack_f0.m23;
							UStack_130.m33 = UStack_f0.m33;
							UStack_130.m03 = UStack_f0.m03;
							UStack_130.m13 = UStack_f0.m13;
							x = SunsetCourt_RopeNetSkin.Attach(net,ropeMesh,&UStack_130,material);
							bVar2 = UnityEngine_Object.op_Inequality(x,null);
							if (!bVar2) goto LAB_029f43b0;
						}
						if (pUStack_90 == null) goto LAB_029f4768;
						UnityEngine_Renderer.set_enabled(pUStack_90,false);
						goto LAB_029f43cc;
					}
				}
		LAB_029f43b0:
				UnityEngine_Transform.SetParent(pUVar5,rim,true);
				SunsetCourt_CourtHoopVisual.Hide(pUVar6,method_00);
			}
		}
		LAB_029f43cc:
		pUVar5 = UnityEngine_Transform.Find(stand,"Structure");
		SunsetCourt_CourtHoopVisual.Hide(pUVar5,method_01);
		pUVar5 = UnityEngine_Transform.Find(stand,"Glass");
		SunsetCourt_CourtHoopVisual.Hide(pUVar5,method_02);
		pUVar5 = UnityEngine_Transform.Find(stand,"BoardLights");
		SunsetCourt_CourtHoopVisual.Hide(pUVar5,method_03);
		if (rim == null) goto LAB_029f4768;
		pUVar5 = UnityEngine_Transform.Find(rim,"RimBracket");
		SunsetCourt_CourtHoopVisual.Hide(pUVar5,method_04);
		SunsetCourt_CourtHoopVisual.Hide(rim,method_05);
		bVar2 = UnityEngine_Component.TryGetComponent<__Canon>(stand,&pSStack_98,  Method_UnityEngine_Component_TryGetComponent<HoopLights>__);
		if (bVar2) {
			pUVar5 = UnityEngine_Transform.Find(pUVar4,"Backboard/Border");
			bVar2 = UnityEngine_Object.op_Implicit(pUVar5);
			if (bVar2) {
				if (pUVar5 == null) goto LAB_029f4768;
				bVar2 = UnityEngine_Component.TryGetComponent<__Canon>(pUVar5,&pSStack_a8,  Method_UnityEngine_Component_TryGetComponent<MeshRenderer>__);
				if (bVar2) {
					if (pSStack_98 == null) goto LAB_029f4768;
					pSStack_98[1].monitor = pSStack_a8;
					func_0x02614f88();
					if (pSStack_98 == null) goto LAB_029f4768;
					auVar15 = NEON_fmov(0x3f800000,4);
					*(undefined1 *)((long)&pSStack_98[3].klass + 4) = 1;
					*(undefined8 *)&pSStack_98[2].field_0x10 = 0x3f8000003df5c28f;
					pSStack_98[2].monitor = (void *)0x3ee666663f800000;
					pSStack_98[2].klass = auVar15._8_8_;
					*(long *)&pSStack_98[1].field_0x10 = auVar15._0_8_;
				}
			}
		}
		pUVar5 =  SunsetCourt_CourtHoopVisual.Child<__Canon>(stand,"BackboardCollider", Method_SunsetCourt_CourtHoopVisual_Child<Collider>__);
		pUVar6 =  SunsetCourt_CourtHoopVisual.Child<__Canon>(stand,"BoardPadCollider", Method_SunsetCourt_CourtHoopVisual_Child<Collider>__);
		pUVar8 = UnityEngine_Transform.Find(pUVar4,"PhysicsColliders");
		bVar2 = UnityEngine_Object.op_Implicit(pUVar8);
		pMVar13 = extraout_x1;
		if (bVar2) {
			if ((pUVar8 == null) || (pSVar9 = UnityEngine_Component.GetComponentsInChildren<__Canon>(pUVar8,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__), pSVar9 == null)) goto LAB_029f4768;
			uVar1 = (uint)pSVar9.Length;
			if (0 < (int)uVar1) {
				uVar14 = 0;
				do {
					__this_00 = pSVar9[(int)uVar14];
					if (__this_00 == null) goto LAB_029f4768;
					pUVar10 = UnityEngine_Component.get_gameObject(__this_00);
					bVar2 = UnityEngine_Object.op_Implicit(pUVar5);
					pUVar8 = stand;
					if ((((bVar2) && (pUVar8 = pUVar5, pUVar5 == null)) || (this = UnityEngine_Component.get_gameObject(pUVar8), this == null)) || (value = UnityEngine_GameObject.get_layer(this), pUVar10 == null)) goto LAB_029f4768;
					UnityEngine_GameObject.set_layer(pUVar10,value);
					bVar2 = UnityEngine_Component.TryGetComponent<__Canon>(__this_00,&pSStack_b0,  Method_UnityEngine_Component_TryGetComponent<BallSurface>__);
					if (bVar2) {
						if (pSStack_b0 == null) goto LAB_029f4768;
						pUVar8 = pUVar6;
						if (*(int *)&pSStack_b0[1].monitor != 0xd) goto LAB_029f4620;
					}
					else {
		LAB_029f4620:
						pUVar8 = pUVar5;
					}
					bVar2 = UnityEngine_Object.op_Implicit(pUVar8);
					if (bVar2) {
						if (pUVar8 == null) goto LAB_029f4768;
						pUVar11 =  UnityEngine_Collider.get_sharedMaterial(pUVar8);
						bVar2 = UnityEngine_Object.op_Implicit(pUVar11);
						if (bVar2) {
							value_00 = UnityEngine_Collider.get_sharedMaterial(pUVar8);
							UnityEngine_Collider.set_sharedMaterial(__this_00,value_00);
						}
					}
					uVar1 = (uint)pSVar9.Length;
					uVar14 = uVar14 + 1;
				} while ((int)uVar14 < (int)uVar1);
			}
			bVar2 = UnityEngine_Object.op_Implicit(pUVar6);
			pMVar13 = extraout_x1_00;
			if (bVar2) {
				if (pUVar6 == null) goto LAB_029f4768;
				UnityEngine_Collider.set_enabled(pUVar6,false);
				pMVar13 = extraout_x1_01;
			}
		}
		SunsetCourt_CourtHoopVisual.RoundRim(rim,pMVar13);
		pUVar12 =  UnityEngine_Component.GetComponent<__Canon>(stand, Method_UnityEngine_Component_GetComponent<RimFlex>__);
		bVar2 = UnityEngine_Component.TryGetComponent<__Canon>(pUVar4,&pSStack_a0,  Method_UnityEngine_Component_TryGetComponent<BoardShake>__);
		if (bVar2) {
			if (pSStack_a0 == null) goto LAB_029f4768;
			pSStack_a0[3].klass = pUVar12;
			func_0x02614f88(pSStack_a0 + 3,pUVar12);
		}
		pUVar11 =  UnityEngine_Component.GetComponentInChildren<__Canon>(pUVar4,true,  Method_UnityEngine_Component_GetComponentInChildren<HoopAudio>__);
		bVar2 = UnityEngine_Object.op_Implicit(pUVar11);
		if (!bVar2) {
			return true;
		}
		if (pUVar11 != null) {
			pUVar11[1].monitor = rim;
			func_0x02614f88(&pUVar11[1].monitor,rim);
			UVar16 = UnityEngine_Transform.InverseTransformPoint(rim,ringCentre);
			pUVar11[3].klass = pUVar12;
			*(float *)&pUVar11[1].m_CachedPtr = UVar16.x;
			*(float *)((long)&pUVar11[1].m_CachedPtr + 4) = UVar16.y;
			*(float *)&pUVar11[2].klass = UVar16.z;
			func_0x02614f88(pUVar11 + 3,pUVar12);
			return true;
		}
		LAB_029f4768:
		ThrowNullReferenceException();
	}

	private static bool SetHinge(Transform assembly, out Vector3 hinge)
	{
		bool bVar1;
		UnityEngine_Transform_o *this;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;

		if (assembly != null) {
			this = UnityEngine_Transform.Find(assembly,"Hinge");
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Implicit(this);
			if (bVar1) {
				if (this == null) goto LAB_029f4864;
				UVar5 = UnityEngine_Transform.get_position(this);
				fVar4 = UVar5.z;
				fVar3 = UVar5.y;
				fVar2 = UVar5.x;
			}
			else {
				if (*(int *)&SunsetCourt_CourtHoopVisual_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				UVar5 = UnityEngine_Transform.TransformPoint(assembly,* &SunsetCourt_CourtHoopVisual_TypeInfo.interfaceOffsets.offset);
				fVar4 = UVar5.z;
				fVar3 = UVar5.y;
				fVar2 = UVar5.x;
			}
			hinge.x = fVar2;
			hinge.y = fVar3;
			hinge.z = fVar4;
			return true;
		}
		LAB_029f4864:
		ThrowNullReferenceException();
	}

	private static void RoundRim(Transform rim)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		bool bVar6;
		int iVar7;
		int value;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_Mesh_o *this;
		UnityEngine_GameObject_o *pUVar9;
		UnityEngine_GameObject_o *pUVar10;
		UnityEngine_Transform_o *pUVar11;
		UnityEngine_Collider_o *__this_00;
		UnityEngine_PhysicsMaterial_o *value_00;
		System___Canon_o *pSVar12;
		Il2CppRuntimeInterfaceOffsetPair *pIVar13;
		undefined4 uVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o localPosition;
		UnityEngine_Quaternion_o localRotation;
		float fStack_d8;
		float fStack_d4;
		UnityEngine_Bounds_o UStack_d0;
		UnityEngine_Object_o *pUStack_b8;
		UnityEngine_Vector3_o UStack_b0;
		UnityEngine_Collider_o *pUStack_58;

		pUStack_58 = 0x0;
		pUStack_b8 = 0x0;
		if (rim == null) {
		LAB_029f4e28:
			ThrowNullReferenceException();
		}
		bVar6 = UnityEngine_Component.TryGetComponent<__Canon>(rim,(System___Canon_o **)&pUStack_58,  Method_UnityEngine_Component_TryGetComponent<MeshCollider>__);
		if (bVar6) {
			if (pUStack_58 == null) goto LAB_029f4e28;
			bVar6 = UnityEngine_Collider.get_enabled(pUStack_58);
			if (bVar6) {
				if (pUStack_58 == null) goto LAB_029f4e28;
				x =  UnityEngine_MeshCollider.get_sharedMesh(pUStack_58);
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088(UnityEngine_Object_TypeInfo);
				}
				bVar6 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar6) {
					pUVar8 = UnityEngine_Transform.Find(rim,"RimColliders");
					bVar6 = UnityEngine_Object.op_Implicit(pUVar8);
					if (!bVar6) {
						UnityEngine_Component.TryGetComponent<__Canon>(rim,(System___Canon_o **)&pUStack_b8,  Method_UnityEngine_Component_TryGetComponent<BallSurface>__);
						if ((pUStack_58 != null) && (this = UnityEngine_MeshCollider.get_sharedMesh(pUStack_58), this != null)) {
							UnityEngine_Mesh.get_bounds(&UStack_d0,this);
							fVar5 = UStack_d0.m_Center.z;
							fVar4 = UStack_d0.m_Center.y;
							fVar3 = UStack_d0.m_Center.x;
							if (UStack_d0.m_Extents.x <= UStack_d0.m_Extents.z) {
								UStack_d0.m_Extents.x = UStack_d0.m_Extents.z;
							}
							if (UStack_d0.m_Extents.y < 0.004) {
								return;
							}
							if (0.03 < UStack_d0.m_Extents.y) {
								return;
							}
							fVar15 = UStack_d0.m_Extents.x - UStack_d0.m_Extents.y;
							if (fVar15 < 0.15) {
								return;
							}
							if (0.35 < fVar15) {
								return;
							}
							pUVar9 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(pUVar9,"RimColliders");
							if ((pUVar9 != null) && (pUVar8 = UnityEngine_GameObject.get_transform(pUVar9), pUVar8 != null)) {
								UnityEngine_Transform.SetParent(pUVar8,rim,false);
								pUVar9 = UnityEngine_Component.get_gameObject(pUVar8);
								pUVar10 = UnityEngine_Component.get_gameObject(rim);
								if ((pUVar10 != null) && (iVar7 = UnityEngine_GameObject.get_layer(pUVar10), pUVar9 != null)) {
									UnityEngine_GameObject.set_layer(pUVar9,iVar7);
									iVar7 = 0;
									fVar16 = fVar15 * 1.9969172 * 0.5;
									do {
										pUVar9 =  func_0x02615454(UnityEngine_GameObject_TypeInfo);
										UnityEngine_GameObject.ctor(pUVar9,"RimPiece");
										pUVar10 = UnityEngine_Component.get_gameObject(rim);
										if ((pUVar10 == null) || (value = UnityEngine_GameObject.get_layer(pUVar10), pUVar9 == null)) goto LAB_029f4e28;
										UnityEngine_GameObject.set_layer(pUVar9,value);
										pUVar11 = UnityEngine_GameObject.get_transform(pUVar9);
										if (pUVar11 == null) goto LAB_029f4e28;
										UnityEngine_Transform.SetParent(pUVar11,pUVar8,false);
										pUVar11 = UnityEngine_GameObject.get_transform(pUVar9);
										func_0x05c33a10((((float)iVar7 + 0.5 + (float)iVar7 + 0.5) * 3.1415927) / 40.0, &fStack_d4,&fStack_d8);
										fVar2 = fStack_d4;
										fVar1 = fStack_d8;
										UStack_d0.m_Center.y = 0.0;
										UStack_d0.m_Center.x = -fStack_d4;
										pIVar13 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
										UStack_d0.m_Center.z = fStack_d8;
										UStack_b0.x = (float)pIVar13[1].offset;
										UStack_b0.y = *(float *)&pIVar13[1].field_0xc;
										UStack_b0.z = *(float *)&pIVar13[2].interfaceType;
										localRotation = UnityEngine_Quaternion.Internal_LookRotation(&UStack_d0.m_Center,&UStack_b0);
										if (pUVar11 == null) goto LAB_029f4e28;
										localPosition.z = fVar5 + fVar16 * fVar2;
										localPosition.x = fVar3 + fVar16 * fVar1;
										localPosition.y = fVar4 + 0.0;
										UnityEngine_Transform.SetLocalPositionAndRotation(pUVar11,localPosition,localRotation);
										__this_00 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar9, Method_UnityEngine_GameObject_AddComponent<CapsuleCollider>__);
										if (__this_00 == null) goto LAB_029f4e28;
										UnityEngine_CapsuleCollider.set_direction(__this_00,2);
										UnityEngine_CapsuleCollider.set_radius(__this_00,UStack_d0.m_Extents.y);
										UnityEngine_CapsuleCollider.set_height(__this_00, UStack_d0.m_Extents.y + UStack_d0.m_Extents.y + (fVar15 + fVar15) * 0.0784591 + 0.003);
										if (pUStack_58 == null) goto LAB_029f4e28;
										value_00 = UnityEngine_Collider.get_sharedMaterial(pUStack_58);
										UnityEngine_Collider.set_sharedMaterial(__this_00,value_00);
										pSVar12 = UnityEngine_GameObject.AddComponent<__Canon>(pUVar9, Method_UnityEngine_GameObject_AddComponent<BallSurface>__);
										bVar6 = UnityEngine_Object.op_Implicit(pUStack_b8);
										if (bVar6) {
											if (pUStack_b8 == null) goto LAB_029f4e28;
											uVar14 = *(undefined4 *)&pUStack_b8[1].monitor;
										}
										else {
											uVar14 = 2;
										}
										if (pSVar12 == null) goto LAB_029f4e28;
										*(undefined4 *)&pSVar12[1].monitor = uVar14;
										bVar6 = UnityEngine_Object.op_Implicit(pUStack_b8);
										uVar14 = 0x3f000000;
										if (bVar6) {
											if (pUStack_b8 == null) goto LAB_029f4e28;
											uVar14 = *(undefined4 *)((long)&pUStack_b8[1].monitor + 4);
										}
										iVar7 = iVar7 + 1;
										*(undefined4 *)((long)&pSVar12[1].monitor + 4) = uVar14;
									} while (iVar7 != 0x28);
									if (pUStack_58 != null) {
										UnityEngine_Collider.set_enabled(pUStack_58,false);
										return;
									}
								}
							}
						}
						goto LAB_029f4e28;
					}
				}
			}
		}
		return;
	}

	private static T Child<T>(Transform t, string name)
	{
		// compiled for CourtHoopVisual.Child<__Canon>
		bool bVar1;
		System_Type_o *pSVar2;
		System___Canon_o *item1;
		UnityEngine_Transform_o *exists;
		long lVar3;
		longlong *plVar4;
		System_RuntimeTypeHandle_o handle;
		System_ValueTuple___Canon____Canon__o SStack_30;

		if (*(long *)(method + 0x38) == 0) {
			func_0x02614fd4(&UnityEngine_Object_TypeInfo);
			if (*(long *)(method + 0x38) == 0) {
				func_0x02650e78(method);
			}
		}
		if (t != null) {
			exists = UnityEngine_Transform.Find(t,name);
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Implicit(exists);
			if (!bVar1) {
				return 0x0;
			}
			if (exists != null) {
				lVar3 = **(long **)(method + 0x38);
				plVar4 = *(longlong **)(lVar3 + 0x38);
				if (plVar4 == (longlong *)0x0) {
					func_0x02650e78(lVar3);
					plVar4 = *(longlong **)(lVar3 + 0x38);
				}
				SStack_30.Item1 = 0x0;
				SStack_30.Item2 = 0x0;
				handle.value = *plVar4;
				if (*(int *)&System_Type_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pSVar2 = System_Type.GetTypeFromHandle(handle);
				item1 = FUN_0590bbe4(exists,pSVar2,0);
				System_ValueTuple<__Canon,___Canon>.ctor(&SStack_30,item1,0x0,null);
				return SStack_30.Item1;
			}
		}
		ThrowNullReferenceException();
	}

	private static void Hide(Transform t)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Renderer_o *pUStack_28;

		pUStack_28 = 0x0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Implicit(t);
		if (bVar1) {
			if (t == null) {
		LAB_029f4914:
				ThrowNullReferenceException();
			}
			bVar1 = UnityEngine_Component.TryGetComponent<__Canon>(t,(System___Canon_o **)&pUStack_28,  Method_UnityEngine_Component_TryGetComponent<MeshRenderer>__);
			if (bVar1) {
				if (pUStack_28 == null) goto LAB_029f4914;
				UnityEngine_Renderer.set_enabled(pUStack_28,false);
			}
		}
		return;
	}

	private static void .cctor()
	{
		Il2CppRuntimeInterfaceOffsetPair *pIVar1;

		pIVar1 = SunsetCourt_CourtHoopVisual_TypeInfo.interfaceOffsets;
		*(undefined8 *)&pIVar1.offset = 0xbc75c28f00000000;
		*(undefined4 *)&pIVar1[1].interfaceType = 0x3e8624dd;
		return;
	}
}

