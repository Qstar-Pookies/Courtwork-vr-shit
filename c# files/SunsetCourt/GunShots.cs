// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public static class GunShots // TypeDefIndex: 2481
{
	// Fields
	private static int variant; // 0x0
	private static int round; // 0x4

	// Methods

	public static void Shoot(Vector3 origin, Vector3 dir, BlasterSpec spec, OwnerGunView view, CourtworkAvatar shooterAvatar, bool mine)
	{
		int iVar1;
		uint uVar2;
		int iVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o n;
		undefined8 uVar5;
		undefined8 uVar6;
		float fVar7;
		float fVar8;
		bool bVar9;
		bool bVar10;
		bool bVar11;
		int iVar12;
		UnityEngine_AudioClip_o *pUVar13;
		SunsetCourt_GunFx_c *method_00;
		MethodInfo *method_01;
		UnityEngine_Collider_o *c;
		SunsetCourt_GunTracer_c *method_02;
		UnityEngine_Object_o *target;
		System_Collections_Generic_List_T__o *pSVar14;
		System_Object_array *r;
		UnityEngine_GameObject_o *pUVar15;
		MethodInfo *method_03;
		SunsetCourt_CourtworkAvatar_o *extraout_x1;
		SunsetCourt_CourtworkAvatar_o *extraout_x1_00;
		SunsetCourt_CourtworkAvatar_o *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar16;
		void *pvVar17;
		System_Object_array *pSVar18;
		Il2CppClass *pIVar19;
		UnityEngine_Transform_o *pUVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o origin_00;
		UnityEngine_Vector3_o from;
		UnityEngine_Vector3_o at;
		UnityEngine_Vector3_o dir_00;
		UnityEngine_Vector3_o normal;
		UnityEngine_Vector3_o to;
		SunsetCourt_GunWounds_Hit_o SStack_1a0;
		SunsetCourt_GunWounds_Hit_o SStack_170;
		UnityEngine_RaycastHit_o UStack_140;
		SunsetCourt_GunWounds_Hit_o SStack_110;
		undefined1 auStack_e0 [40];
		undefined1 auStack_b8 [12];
		int iStack_ac;
		float fStack_a8;
		float fStack_a4;
		undefined1 auStack_a0 [16];
		System_Object_array *pSStack_90;
		undefined8 uStack_88;

		fVar27 = dir.z;
		fVar26 = dir.y;
		fVar24 = dir.x;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar9 = UnityEngine_Object.op_Inequality(view,null);
		if (bVar9) {
			if (view == null) goto LAB_028dddec;
			SunsetCourt_OwnerGunView.Fire(view,method_03);
		}
		if (spec == null) {
		LAB_028dddec:
			ThrowNullReferenceException();
		}
		if (spec.rocket == false) {
			iVar1 = *(int *)&SunsetCourt_GunShots_TypeInfo.interfaceOffsets.interfaceType;
			iVar12 = UnityEngine_Random.Range(1,3);
			*(int *)&SunsetCourt_GunShots_TypeInfo.interfaceOffsets.interfaceType = (iVar12 + iVar1) % 3;
			if (spec.id == 0) {
				iVar1 = *(int *)&SunsetCourt_GunShots_TypeInfo.interfaceOffsets.interfaceType;
				if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pUVar13 = SunsetCourt_GunFx.Shot(iVar1);
			}
			else if (spec.id == 2) {
				if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pUVar13 = SunsetCourt_GunFx.get_Crack();
			}
			else {
				iVar1 = *(int *)&SunsetCourt_GunShots_TypeInfo.interfaceOffsets.interfaceType;
				if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pUVar13 = SunsetCourt_GunFx.Rifle(iVar1);
			}
			fVar28 = spec.pitch;
			fVar21 = 1.0;
			if (!mine) {
				fVar21 = 0.95;
			}
			fVar22 = UnityEngine_Random.Range(0.96,1.04);
			SunsetCourt_GunFx.PlayAt(pUVar13,origin,fVar21,fVar28 * fVar22,200.0);
			*(int *)((long)&SunsetCourt_GunShots_TypeInfo.interfaceOffsets.interfaceType + 4) = *(int *)((long)&SunsetCourt_GunShots_TypeInfo.interfaceOffsets.interfaceType + 4) + 1;
			iVar1 = spec.tracerEvery;
			if (iVar1 < 1) {
				bVar9 = false;
			}
			else {
				iVar12 = *(int *)((long)&SunsetCourt_GunShots_TypeInfo.interfaceOffsets.interfaceType + 4);
				iVar3 = 0;
				if (iVar1 != 0) {
					iVar3 = iVar12 / iVar1;
				}
				bVar9 = iVar12 == iVar3 * iVar1;
			}
			method_04 = shooterAvatar;
			UStack_140.m_Collider.m_rawData = 0;
			UStack_140.m_UV.x = 0.0;
			UStack_140.m_UV.y = 0.0;
			SStack_110.point.x = 0.0;
			SStack_110.point.y = 0.0;
			SStack_110.avatar = 0x0;
			SStack_110.normal.y = 0.0;
			SStack_110.normal.z = 0.0;
			SStack_110.point.z = 0.0;
			SStack_110.normal.x = 0.0;
			SStack_110.anchor = 0x0;
			SStack_110.dist = 0.0;
			SStack_110._36_4_ = 0;
			auStack_e0._8_4_ = 0.0;
			auStack_e0._12_4_ = 0.0;
			auStack_e0._0_8_ = 0x0;
			auStack_e0._24_4_ = 0.0;
			auStack_e0._28_4_ = 0.0;
			auStack_e0._16_4_ = 0.0;
			auStack_e0._20_4_ = 0.0;
			auStack_b8._0_8_ = 0x0;
			auStack_e0._32_8_ = 0;
			fStack_a8 = 0.0;
			fStack_a4 = 0.0;
			auStack_b8._8_4_ = 0.0;
			iStack_ac = 0;
			auStack_a0._8_8_ = (void *)0x0;
			auStack_a0._0_8_ = 0x0;
			uStack_88._0_4_ = 0;
			uStack_88._4_4_ = 0;
			pSStack_90 = 0x0;
			UStack_140.m_Point.z = 0.0;
			UStack_140.m_Normal.x = 0.0;
			UStack_140.m_Point.x = 0.0;
			UStack_140.m_Point.y = 0.0;
			UStack_140.m_FaceID = 0;
			UStack_140.m_Distance = 0.0;
			UStack_140.m_Normal.y = 0.0;
			UStack_140.m_Normal.z = 0.0;
			if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				method_04 = extraout_x1_00;
			}
			bVar10 = SunsetCourt_GunBlood.World(origin,dir,300.0,(auStack_b8 + 8), method_04);
			fVar21 = (float)auStack_a0._12_4_;
			if (!bVar10) {
				fVar21 = 300.0;
			}
			if (*(int *)&SunsetCourt_GunWounds_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar11 = SunsetCourt_GunWounds.Trace(origin,dir,fVar21,shooterAvatar,auStack_e0, 0x0);
			uVar5 = auStack_e0._0_8_;
			if (bVar11) {
				SStack_170.point.y = (float)auStack_e0._12_4_;
				SStack_170.point.x = (float)auStack_e0._8_4_;
				SStack_170.normal.x = (float)auStack_e0._20_4_;
				SStack_170.point.z = (float)auStack_e0._16_4_;
				SStack_170.avatar = auStack_e0._0_8_;
				SStack_170.normal.y = (float)auStack_e0._24_4_;
				SStack_170.normal.z = (float)auStack_e0._28_4_;
				SStack_170.anchor = auStack_b8._0_8_;
				SStack_170._32_8_ = auStack_e0._32_8_;
				SunsetCourt_GunWounds.Wound(&SStack_170,dir,spec.wound,false);
				method_00 = SunsetCourt_GunFx_TypeInfo;
				if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
					method_00 = func_0x02615088();
				}
				pUVar13 = SunsetCourt_GunFx.get_Thud(method_00);
				UVar4.y = (float)auStack_e0._12_4_;
				UVar4.x = (float)auStack_e0._8_4_;
				UVar4.z = (float)auStack_e0._16_4_;
				fVar28 = UnityEngine_Random.Range(0.9,1.1);
				SunsetCourt_GunFx.PlayAt(pUVar13,UVar4,0.9,fVar28,60.0,method_05);
				SunsetCourt_GunBullets.Feel(uVar5,1.0,0.22,method_06);
				origin_00.x = fVar24 * 0.8 + (float)auStack_e0._8_4_;
				origin_00.y = fVar26 * 0.8 + (float)auStack_e0._12_4_;
				dir_00.x = -fVar24;
				origin_00.z = fVar27 * 0.8 + (float)auStack_e0._16_4_;
				dir_00.y = -fVar26;
				dir_00.z = -fVar27;
				bVar11 = SunsetCourt_GunWounds.Trace(origin_00,dir_00,0.788,0x0,&SStack_110, uVar5);
				if ((bVar11) && (fVar28 = SStack_110.point.x - (float)auStack_e0._8_4_, fVar22 = SStack_110.point.y - (float)auStack_e0._12_4_, 0.00062500004 < fVar28 * fVar28 + fVar22 * fVar22 + (SStack_110.point.z - (float)auStack_e0._16_4_) * (SStack_110.point.z - (float)auStack_e0._16_4_))) {
					SStack_1a0.point.x = SStack_110.point.x;
					SStack_1a0.point.y = SStack_110.point.y;
					SStack_1a0.avatar = SStack_110.avatar;
					SStack_1a0.normal.y = SStack_110.normal.y;
					SStack_1a0.normal.z = SStack_110.normal.z;
					SStack_1a0.point.z = SStack_110.point.z;
					SStack_1a0.normal.x = SStack_110.normal.x;
					SStack_1a0.anchor = SStack_110.anchor;
					SStack_1a0.dist = SStack_110.dist;
					SStack_1a0._36_4_ = SStack_110._36_4_;
					SunsetCourt_GunWounds.Wound(&SStack_1a0,dir,spec.wound * 1.8,true);
					from.x = fVar24 * 0.02 + SStack_110.point.x;
					from.y = fVar26 * 0.02 + SStack_110.point.y;
					from.z = fVar27 * 0.02 + SStack_110.point.z;
					bVar11 = SunsetCourt_GunBlood.World(from,dir,3.5,&UStack_140,method_07);
					uVar5 = UStack_140.m_Point._0_8_;
					if (bVar11) {
						fVar25 = UStack_140.m_Distance / 3.5;
						fVar28 = UStack_140.m_Point.z;
						fVar22 = UStack_140.m_Normal.x;
						fVar7 = UStack_140.m_Normal.y;
						fVar8 = UStack_140.m_Normal.z;
						fVar23 = 0.0;
						if ((0.0 <= fVar25) && (fVar23 = fVar25, 1.0 < fVar25)) {
							fVar23 = 1.0;
						}
						fVar25 = UnityEngine_Random.Range(0.8,1.2);
						uVar6 = UStack_140.m_Point._0_8_;
						at.z = fVar28;
						UStack_140.m_Point.x = (float)uVar5;
						UStack_140.m_Point.y = SUB84(uVar5,4);
						at.x = UStack_140.m_Point.x;
						at.y = UStack_140.m_Point.y;
						normal.y = fVar7;
						normal.x = fVar22;
						normal.z = fVar8;
						UStack_140.m_Point._0_8_ = uVar6;
						SunsetCourt_GunBlood.Splat(at,normal,fVar25 * (fVar23 * 0.5 + 0.3),0.06,method_01);
					}
				}
			}
			if (bVar10) {
				p.y = (float)iStack_ac;
				p.x = (float)auStack_b8._8_4_;
				p.z = fStack_a8;
				n.y = (float)auStack_a0._0_4_;
				n.z = (float)auStack_a0._4_4_;
				n.x = fStack_a4;
				c = UnityEngine_RaycastHit.get_collider((auStack_b8 + 8));
				pMVar16 = extraout_x1_01;
				if (*(int *)&SunsetCourt_GunImpacts_TypeInfo.field_0xdc == 0) {
					func_0x02615088(SunsetCourt_GunImpacts_TypeInfo);
					pMVar16 = extraout_x1_02;
				}
				SunsetCourt_GunImpacts.Place(p,n,c,pMVar16);
			}
			if (bVar9 != false) {
				method_02 = SunsetCourt_GunTracer_TypeInfo;
				if (*(int *)&SunsetCourt_GunTracer_TypeInfo.field_0xdc == 0) {
					method_02 = func_0x02615088();
				}
				to.y = origin.y + fVar26 * fVar21;
				to.x = origin.x + fVar24 * fVar21;
				to.z = origin.z + fVar27 * fVar21;
				SunsetCourt_GunTracer.Show(origin,to,method_02);
			}
			return;
		}
		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pUVar13 = SunsetCourt_GunFx.get_Launch();
		fVar21 = UnityEngine_Random.Range(0.97,1.03);
		SunsetCourt_GunFx.PlayAt(pUVar13,origin,1.0,fVar21,220.0);
		fVar21 = spec.speed;
		if (*(int *)&SunsetCourt_GunRockets_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_GunRockets_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar19 = SunsetCourt_GunRockets_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar9 = UnityEngine_Object.op_Equality(pIVar19,null);
		if (bVar9) {
			target = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(target,"GunRockets");
			UnityEngine_Object.DontDestroyOnLoad(target);
			if (target == null) goto LAB_02ab3430;
			pIVar19 =  UnityEngine_GameObject.AddComponent<__Canon>(target,  Method_UnityEngine_GameObject_AddComponent<GunRockets>__);
			SunsetCourt_GunRockets_TypeInfo.interfaceOffsets.interfaceType = pIVar19;
			func_0x02614f88(SunsetCourt_GunRockets_TypeInfo.interfaceOffsets,pIVar19);
		}
		pIVar19 = SunsetCourt_GunRockets_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar19 == null) {
		LAB_02ab3430:
			ThrowNullReferenceException();
		}
		pSVar14 = (pIVar19.byval_arg).data;
		auStack_a0._0_8_ = 0x0;
		auStack_a0._8_8_ = (void *)0x0;
		pSStack_90 = 0x0;
		if (pSVar14 == null) goto LAB_02ab3768;
		System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_b8,pSVar14, 0x0);
		auStack_a0._8_8_ = CONCAT44(iStack_ac,auStack_b8._8_4_);
		pSStack_90 = CONCAT44(fStack_a4,fStack_a8);
		auStack_b8._8_4_ = 0.0;
		iStack_ac = 0;
		auStack_a0._0_8_ = auStack_b8._0_8_;
		fStack_a8 = (float)((uint)fStack_a8 & 0xffffff00);
		auStack_b8._0_8_ = auStack_a0;
		do {
			bVar9 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_a0, 0x0);
			if (!bVar9) {
				r = 0x0;
				break;
			}
			r = pSStack_90;
		} while (*(bool *)(pSStack_90.m_Items + 8) != false);
		System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_b8._0_8_, 0x0);
		if (fStack_a8._0_1_ != '\0') {
			FUN_0264fc44();
		}
		if (r == null) {
			pvVar17 = (pIVar19.byval_arg).data;
			if (pvVar17 == (void *)0x0) goto LAB_02ab3768;
			if (5 < *(int *)((long)pvVar17 + 0x18)) {
				return;
			}
			r = func_0x02615454(SunsetCourt_GunRockets_Rocket_TypeInfo);
			System_Object.ctor(r);
			pMVar16 = Method_System_Collections_Generic_List<GunRockets_Rocket>_Add__;
			pSVar14 = (pIVar19.byval_arg).data;
			if (pSVar14 == null) goto LAB_02ab3768;
			pSVar18 = pSVar14._items;
			pSVar14._version = pSVar14._version + 1;
			if (pSVar18 == null) goto LAB_02ab3768;
			uVar2 = pSVar14._size;
			if (uVar2 < (uint)pSVar18.Length) {
				pSVar14._size = uVar2 + 1;
				pSVar18[(int)uVar2] = r;
				func_0x02614f88(pSVar18.m_Items + (int)uVar2,r);
			}
			else {
				System_Collections_Generic_List<__Canon>.AddWithResize(pSVar14,r, *(MethodInfo_35D41F4 **)(*(long *)(pMVar16 + 0x38) + 0x58));
			}
			if (r == null) goto LAB_02ab3768;
		}
		pUVar20 = r.bounds;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pMVar16 = 0x0;
		bVar9 = UnityEngine_Object.op_Equality(pUVar20,null);
		if (bVar9) {
			SunsetCourt_GunRockets.Build(pIVar19,r,pMVar16);
		}
		((r.m_Items + 2)).x = origin.x + fVar24 * 0.1;
		*(float *)((long)r.m_Items + 0x14) = origin.y + fVar26 * 0.1;
		*(float *)(r.m_Items + 3) = origin.z + fVar27 * 0.1;
		(((long)r.m_Items + 0x1c)).x = fVar24 * fVar21;
		*(float *)(r.m_Items + 4) = fVar26 * fVar21;
		*(float *)((long)r.m_Items + 0x24) = fVar27 * fVar21;
		fVar24 = UnityEngine_Time.get_time();
		r[7] = shooterAvatar;
		*(float *)(r.m_Items + 5) = fVar24;
		*(undefined8 *)((long)r.m_Items + 0x2c) = 0;
		func_0x02614f88(r.m_Items + 7,shooterAvatar);
		pUVar20 = r.bounds;
		*(bool *)(r.m_Items + 8) = true;
		if ((pUVar20 != null) && (pUVar15 = UnityEngine_Component.get_gameObject(pUVar20), pUVar15 != null)) {
			UnityEngine_GameObject.SetActive(pUVar15,true);
			if ((r.Length != null) && (pUVar15 = UnityEngine_Component.get_gameObject(r.Length), pUVar15 != null)) {
				UnityEngine_GameObject.SetActive(pUVar15,false);
				if (r[0] != null) {
					UnityEngine_Behaviour.set_enabled(r[0],false);
					auStack_b8._0_8_ = dir._0_8_;
					pUVar20 = r.bounds;
					UVar4 = *(r.m_Items + 2);
					auStack_b8._8_4_ = fVar27;
					rotation = UnityEngine_Quaternion.Internal_LookRotation(auStack_b8, &stack0xffffffffffffff80);
					if (pUVar20 != null) {
						UnityEngine_Transform.SetPositionAndRotation(pUVar20,UVar4,rotation);
						return;
					}
				}
			}
		}
		LAB_02ab3768:
		ThrowNullReferenceException();
	}
}

