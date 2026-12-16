// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public static class GunExplosion // TypeDefIndex: 2158
{
	// Fields
	public const float GibRadius = 3;
	public const float FragRadius = 7;
	private static ParticleSystem fire; // 0x0
	private static ParticleSystem smoke; // 0x8
	private static ParticleSystem sparks; // 0x10
	private static ParticleSystem dust; // 0x18
	private static readonly List<CourtworkAvatar> near; // 0x20
	private static VRPlayerRig rig; // 0x28

	// Methods

	public static void At(Vector3 p, Vector3 n, CourtworkAvatar shooter)
	{
		uint length;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;
		UnityEngine_Vector3_o at;
		bool bVar1;
		Il2CppObject *a;
		bool bVar2;
		bool bVar3;
		SunsetCourt_GunExplosion_c *pSVar4;
		UnityEngine_AudioClip_o *clip;
		MethodInfo *method_00;
		System___Canon_o *pSVar5;
		UnityEngine_Transform_o *this;
		SunsetCourt_VRHand_o *pSVar6;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		SunsetCourt_CourtworkAvatar_o *method_06;
		MethodInfo *in_x3;
		Il2CppRuntimeInterfaceOffsetPair *pIVar7;
		long lVar8;
		Il2CppClass *pIVar9;
		UnityEngine_ParticleSystem_o *pUVar10;
		int iVar11;
		UnityEngine_Object_o *x;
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
		undefined8 uVar26;
		float fVar27;
		float fVar28;
		UnityEngine_Vector3_o UVar29;
		UnityEngine_Vector3_o UVar30;
		UnityEngine_Vector3_o at_00;
		UnityEngine_Vector3_o at_01;
		UnityEngine_Vector3_o from;
		UnityEngine_Vector3_o at_02;
		UnityEngine_Vector3_o from_00;
		UnityEngine_Vector3_o shotDir;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Color_o c_03;
		UnityEngine_Vector3_o v;
		UnityEngine_Vector3_o v_00;
		UnityEngine_Vector3_o v_01;
		UnityEngine_Vector3_o normal;
		UnityEngine_Vector3_o v_02;
		UnityEngine_Vector3_o dir;
		UnityEngine_Vector3_o dir_00;
		float fStack_230;
		undefined1 auStack_1d0 [40];
		UnityEngine_Transform_o *pUStack_1a8;
		System_Collections_Generic_List_Enumerator_T__o SStack_1a0;
		float fStack_188;
		float fStack_184;
		float fStack_180;
		undefined4 uStack_17c;
		UnityEngine_Transform_o *pUStack_178;
		System_Collections_Generic_List_Enumerator_T__o *pSStack_168;
		undefined8 uStack_160;
		char cStack_158;
		undefined1 auStack_150 [16];
		SunsetCourt_CourtworkAvatar_o *pSStack_140;
		undefined8 uStack_138;
		undefined8 uStack_130;
		UnityEngine_Transform_o *pUStack_128;
		UnityEngine_RaycastHit_o UStack_120;
		System_Collections_Generic_List_Enumerator_T__o SStack_f0;
		UnityEngine_RaycastHit_o UStack_d0;

		fVar24 = n.z;
		fVar23 = n.y;
		fVar22 = n.x;
		fVar21 = p.z;
		fVar20 = p.y;
		fVar19 = p.x;
		SStack_f0._list = 0x0;
		SStack_f0._index = 0;
		SStack_f0._version = 0;
		SStack_f0._current = 0x0;
		UStack_d0.m_Point.z = 0.0;
		UStack_d0.m_Normal.x = 0.0;
		UStack_d0.m_Point.x = 0.0;
		UStack_d0.m_Point.y = 0.0;
		pUStack_128 = 0x0;
		uStack_130._0_4_ = 0.0;
		uStack_130._4_4_ = 0;
		UStack_120.m_Point.z = 0.0;
		UStack_120.m_Normal.x = 0.0;
		UStack_120.m_Point.x = 0.0;
		UStack_120.m_Point.y = 0.0;
		UStack_120.m_FaceID = 0;
		UStack_120.m_Distance = 0.0;
		UStack_120.m_Normal.y = 0.0;
		UStack_120.m_Normal.z = 0.0;
		UStack_120.m_Collider.m_rawData = 0;
		UStack_120.m_UV.x = 0.0;
		UStack_120.m_UV.y = 0.0;
		UStack_d0.m_FaceID = 0;
		UStack_d0.m_Distance = 0.0;
		UStack_d0.m_Normal.y = 0.0;
		UStack_d0.m_Normal.z = 0.0;
		UStack_d0.m_Collider.m_rawData = 0;
		UStack_d0.m_UV.x = 0.0;
		UStack_d0.m_UV.y = 0.0;
		auStack_150._8_8_ = 0;
		auStack_150._0_8_ = 0x0;
		uStack_138._0_4_ = 0.0;
		uStack_138._4_4_ = 0.0;
		pSStack_140 = 0x0;
		pSVar4 = SunsetCourt_GunExplosion_TypeInfo;
		if (*(int *)&SunsetCourt_GunExplosion_TypeInfo.field_0xdc == 0) {
			pSVar4 = func_0x02615088(SunsetCourt_GunExplosion_TypeInfo,method);
		}
		SunsetCourt_GunExplosion.Ensure(pSVar4);
		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		clip = SunsetCourt_GunFx.get_Boom();
		fVar12 = UnityEngine_Random.Range(0.95,1.04);
		SunsetCourt_GunFx.PlayAt(clip,p,1.0,fVar12,400.0);
		UVar29.x = fVar19 + fVar22 * 0.4;
		UVar29.y = fVar20 + fVar23 * 0.4;
		UVar29.z = fVar21 + fVar24 * 0.4;
		c_03.b = 0.42;
		c_03.a = 1.0;
		c_03.r = 1.0;
		c_03.g = 0.72;
		SunsetCourt_GunFlash.At(UVar29,c_03,28.0,18.0,0.4,method_00);
		iVar11 = 0x22;
		fVar25 = fVar19 + fVar22 * 0.3;
		fVar27 = fVar20 + fVar23 * 0.3;
		fVar12 = fVar21 + fVar24 * 0.3;
		do {
			pIVar9 = SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets.interfaceType;
			UVar29 = UnityEngine_Random.get_insideUnitSphere();
			UVar30 = UnityEngine_Random.get_insideUnitSphere();
			fVar13 = UnityEngine_Random.Range(0.7,1.7);
			fVar14 = UnityEngine_Random.Range(0.35,0.8);
			c.b = 1.0;
			c.r = 1.0;
			c.g = 1.0;
			c.a = 1.0;
			at_00.y = fVar27 + UVar29.y * 0.4;
			at_00.x = fVar25 + UVar29.x * 0.4;
			at_00.z = fVar12 + UVar29.z * 0.4;
			v.y = fVar23 * 2.5 + UVar30.y * 5.0;
			v.x = fVar22 * 2.5 + UVar30.x * 5.0;
			v.z = fVar24 * 2.5 + UVar30.z * 5.0;
			SunsetCourt_GunExplosion.Emit(pIVar9,at_00,v,fVar13,fVar14,c,method_01);
			iVar11 = iVar11 + -1;
		} while (iVar11 != 0);
		iVar11 = 0x2c;
		fStack_230 = 0.6;
		do {
			fVar13 = UnityEngine_Random.Range(0.08,0.2);
			pUVar10 = *(UnityEngine_ParticleSystem_o **) &SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets.offset;
			UVar29 = UnityEngine_Random.get_insideUnitSphere();
			UVar30 = UnityEngine_Random.get_insideUnitSphere();
			fVar28 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType;
			uVar26 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
			fVar14 = UnityEngine_Random.Range(0.6,2.0);
			v_00.y = fVar23 * 0.8 + UVar30.y * 2.6 + (float)((ulong)uVar26 >> 0x20) * fVar14;
			v_00.x = fVar22 * 0.8 + UVar30.x * 2.6 + (float)uVar26 * fVar14;
			fVar15 = UnityEngine_Random.Range(0.9,2.2);
			fVar16 = UnityEngine_Random.Range(3.0,7.0);
			fVar17 = UnityEngine_Random.Range(0.75,0.95);
			c_00.g = fVar13 * 0.95;
			c_00.r = fVar13;
			c_00.b = fVar13 * 0.9;
			c_00.a = fVar17;
			at_01.y = fVar27 + UVar29.y * 0.7;
			at_01.x = fVar25 + UVar29.x * 0.7;
			at_01.z = fVar12 + UVar29.z * 0.7;
			v_00.z = fVar24 * 0.8 + UVar30.z * 2.6 + fVar28 * fVar14;
			SunsetCourt_GunExplosion.Emit(pUVar10,at_01,v_00,fVar15,fVar16,c_00,method_02);
			iVar11 = iVar11 + -1;
		} while (iVar11 != 0);
		iVar11 = 0x5a;
		do {
			pIVar9 = SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[1].interfaceType;
			UVar29 = UnityEngine_Random.get_insideUnitSphere();
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar13 = fVar22 * 0.4 + UVar29.x;
			fVar14 = fVar23 * 0.4 + UVar29.y;
			fVar15 = fVar24 * 0.4 + UVar29.z;
			fVar16 = SQRT(fVar15 * fVar15 + fVar13 * fVar13 + fVar14 * fVar14);
			if (fVar16 <= 1e-05) {
				pIVar7 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				fVar13 = *(float *)&pIVar7.interfaceType;
				fVar14 = *(float *)((long)&pIVar7.interfaceType + 4);
				fVar15 = (float)pIVar7.offset;
			}
			else {
				fVar13 = fVar13 / fVar16;
				fVar14 = fVar14 / fVar16;
				fVar15 = fVar15 / fVar16;
			}
			fVar16 = UnityEngine_Random.Range(8.0,28.0);
			fVar17 = UnityEngine_Random.Range(0.02,0.045);
			fVar28 = UnityEngine_Random.Range(0.3,1.1);
			fVar18 = UnityEngine_Random.Range(0.55,0.85);
			c_01.g = fVar18;
			c_01.r = 1.0;
			c_01.b = 0.3;
			c_01.a = 1.0;
			UVar30.y = fVar27;
			UVar30.x = fVar25;
			UVar30.z = fVar12;
			v_01.y = fVar14 * fVar16;
			v_01.x = fVar13 * fVar16;
			v_01.z = fVar15 * fVar16;
			SunsetCourt_GunExplosion.Emit(pIVar9,UVar30,v_01,fVar17,fVar28,c_01,method_03);
			iVar11 = iVar11 + -1;
		} while (iVar11 != 0);
		pIVar7 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
		fVar12 = (float)pIVar7[1].offset;
		fVar25 = *(float *)&pIVar7[1].field_0xc;
		fVar27 = *(float *)&pIVar7[2].interfaceType;
		UVar29 = *((long)&pIVar7[2].interfaceType + 4);
		if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		from.y = fVar20 + fVar25 * 0.5;
		from.x = fVar19 + fVar12 * 0.5;
		from.z = fVar21 + fVar27 * 0.5;
		bVar2 = SunsetCourt_GunBlood.World(from,UVar29,2.5,&UStack_d0);
		fVar12 = UStack_d0.m_Normal.x;
		if ((!bVar2) || (fVar25 = UStack_d0.m_Normal.y, UStack_d0.m_Normal.y <= 0.6)) {
			fVar12 = ABS(fVar23);
			if (fVar12 <= 1.0) {
				fVar12 = 1.0;
			}
			fVar27 = *(float *)((long)&UnityEngine_Mathf_TypeInfo.interfaceOffsets.interfaceType + 4);
			fVar25 = fVar12 * 1e-06;
			if (fVar12 * 1e-06 <= fVar27) {
				fVar25 = fVar27;
			}
			if (fVar25 <= ABS(1.0 - fVar23)) {
				fVar12 = UnityEngine_Random.Range(2.0,2.8);
				SunsetCourt_GunBlood.Scorch(p,n,fVar12);
			}
		}
		else {
			fVar27 = UStack_d0.m_Normal.z;
			at.z = UStack_d0.m_Point.z;
			at.x = UStack_d0.m_Point.x;
			at.y = UStack_d0.m_Point.y;
			fVar13 = UnityEngine_Random.Range(2.6,3.4);
			normal.y = fVar25;
			normal.x = fVar12;
			normal.z = fVar27;
			SunsetCourt_GunBlood.Scorch(at,normal,fVar13);
			iVar11 = 0;
			do {
				fVar12 = UnityEngine_Random.Range(-6.0,6.0);
				SStack_1a0._8_8_ = SStack_1a0._8_8_ & 0xffffffff00000000;
				SStack_1a0._list =  ((ulong)(uint)(((float)iVar11 * 13.846154 + fVar12) * 0.017453292) << 0x20);
				rotation = UnityEngine_Quaternion.Internal_FromEulerRad(&SStack_1a0);
				UVar29 = UnityEngine_Quaternion.op_Multiply(rotation,* &UnityEngine_Vector3_TypeInfo.interfaceOffsets[4].offset);
				uVar26 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
				fVar15 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType;
				fVar14 = UVar29.z * 0.4 + UStack_d0.m_Point.z;
				pUVar10 = *(UnityEngine_ParticleSystem_o **) &SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[1].offset;
				at_02.x = UVar29.x * 0.4 + UStack_d0.m_Point.x + (float)uVar26 * 0.15;
				at_02.y = UVar29.y * 0.4 + UStack_d0.m_Point.y + (float)((ulong)uVar26 >> 0x20) * 0.15;
				fVar12 = UnityEngine_Random.Range(4.0,9.0);
				pIVar7 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				fVar16 = (float)pIVar7[1].offset;
				fVar17 = *(float *)&pIVar7[1].field_0xc;
				fVar28 = *(float *)&pIVar7[2].interfaceType;
				fVar25 = UnityEngine_Random.Range(0.2,1.2);
				fVar27 = UnityEngine_Random.Range(0.5,1.1);
				fVar13 = UnityEngine_Random.Range(1.4,2.8);
				c_02.b = 0.44;
				c_02.r = 0.55;
				c_02.g = 0.5;
				c_02.a = 0.55;
				at_02.z = fVar14 + fVar15 * 0.15;
				v_02.y = UVar29.y * fVar12 + fVar17 * fVar25;
				v_02.x = UVar29.x * fVar12 + fVar16 * fVar25;
				v_02.z = UVar29.z * fVar12 + fVar28 * fVar25;
				SunsetCourt_GunExplosion.Emit(pUVar10,at_02,v_02,fVar27,fVar13,c_02,method_04);
				iVar11 = iVar11 + 1;
			} while (iVar11 != 0x1a);
		}
		pSVar4 = SunsetCourt_GunExplosion_TypeInfo;
		pIVar9 = SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[2].interfaceType;
		if (pIVar9 != null) {
			length = *(uint *)&pIVar9.namespaze;
			method_05 = (ulong)length;
			iVar11 = *(int *)((long)&pIVar9.namespaze + 4);
			*(undefined4 *)&pIVar9.namespaze = 0;
			*(int *)((long)&pIVar9.namespaze + 4) = iVar11 + 1;
			if (0 < (int)length) {
				in_x3 = 0x0;
				System_Array.Clear(pIVar9.name,0,length);
				pSVar4 = SunsetCourt_GunExplosion_TypeInfo;
			}
			pIVar9 = pSVar4.interfaceOffsets[2].interfaceType;
			if (*(int *)&SunsetCourt_GunWounds_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			SunsetCourt_GunWounds.Candidates(0x0, pIVar9,method_05);
			pIVar9 = SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[2].interfaceType;
			if (pIVar9 != null) {
				System_Collections_Generic_List<__Canon>.GetEnumerator(&SStack_1a0,pIVar9, 0x0);
				bVar2 = false;
				SStack_f0._index = SStack_1a0._index;
				SStack_f0._version = SStack_1a0._version;
				SStack_f0._list = SStack_1a0._list;
				SStack_f0._current = SStack_1a0._current;
				bVar1 = false;
				pSStack_168 = &SStack_f0;
				from_00.x = fVar19 + fVar22 * 0.05;
				uStack_160 = 0;
				cStack_158 = '\0';
				while (bVar3 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(&SStack_f0,null), a = SStack_f0._current, bVar3) {
					if (!bVar2) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar2 = true;
					}
					bVar3 = UnityEngine_Object.op_Equality(a,null);
					if (!bVar3) {
						bVar3 = UnityEngine_Object.op_Equality(*(UnityEngine_Transform_o **)((long)a + 0x270), 0x0);
						if (!bVar3) {
							if (!bVar1) {
								if (*(int *)&SunsetCourt_GunGibs_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar1 = true;
							}
							bVar3 = SunsetCourt_GunGibs.IsDown(a);
							if (!bVar3) {
								fVar22 = fStack_230;
								if (0.6 <= *(float *)((long)a + 0x338)) {
									fVar22 = *(float *)((long)a + 0x338);
								}
								if (*(UnityEngine_Transform_o **)((long)a + 0x270) == null)
								{
									ThrowNullReferenceException();
								}
								UVar29 = UnityEngine_Transform.get_position(*(UnityEngine_Transform_o **)((long)a + 0x270));
								pIVar7 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
								fVar12 = (float)pIVar7[1].offset;
								fVar25 = *(float *)&pIVar7[1].field_0xc;
								fVar27 = *(float *)&pIVar7[2].interfaceType;
								if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								fVar13 = fVar22 * 1.1;
								fVar14 = (UVar29.x + fVar13 * fVar12) - fVar19;
								fVar15 = (UVar29.y + fVar13 * fVar25) - fVar20;
								fVar27 = (UVar29.z + fVar13 * fVar27) - fVar21;
								fVar13 = SQRT(fVar14 * fVar14 + fVar15 * fVar15 + fVar27 * fVar27);
								fVar25 = fVar13 + fVar22 * -0.25;
								fVar12 = 0.0;
								if (0.0 <= fVar25) {
									fVar12 = fVar25;
								}
								if (fVar12 <= 7.0) {
									if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									if (fVar13 <= 1e-05) {
										pIVar7 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
										fVar14 = *(float *)&pIVar7.interfaceType;
										fVar15 = *(float *)((long)&pIVar7.interfaceType + 4);
										fVar27 = (float)pIVar7.offset;
									}
									else {
										fVar14 = fVar14 / fVar13;
										fVar15 = fVar15 / fVar13;
										fVar27 = fVar27 / fVar13;
									}
									if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									fVar25 = 0.0;
									if (0.0 <= fVar13 + -0.3) {
										fVar25 = fVar13 + -0.3;
									}
									from_00.y = fVar20 + fVar23 * 0.05;
									from_00.z = fVar21 + fVar24 * 0.05;
									dir.y = fVar15;
									dir.x = fVar14;
									dir.z = fVar27;
									bVar3 = SunsetCourt_GunBlood.World(from_00,dir,fVar25,&UStack_120);
									if (!bVar3) {
										if (fVar12 <= 3.0) {
											SunsetCourt_GunGibs.Explode(a,p);
										}
										else {
											if (4.5 <= fVar12) {
												if (6.0 <= fVar12) {
													iVar11 = 1;
												}
												else {
													iVar11 = 2;
												}
											}
											else {
												iVar11 = 3;
											}
											do {
												UVar29 = UnityEngine_Transform.get_position(*(UnityEngine_Transform_o **)((long)a + 0x270));
												pIVar7 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
												fVar25 = (float)pIVar7[1].offset;
												fVar27 = *(float *)&pIVar7[1].field_0xc;
												fVar13 = *(float *)&pIVar7[2].interfaceType;
												fVar12 = UnityEngine_Random.Range(0.3,1.6);
												UVar30 = UnityEngine_Random.get_insideUnitSphere();
												if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
													func_0x02615088();
												}
												fVar12 = fVar22 * fVar12;
												fVar25 = (UVar29.x + fVar25 * fVar12 + UVar30.x * 0.12) - fVar19;
												fVar27 = (UVar29.y + fVar27 * fVar12 + UVar30.y * 0.12) - fVar20;
												fVar12 = (UVar29.z + fVar13 * fVar12 + UVar30.z * 0.12) - fVar21;
												fVar13 = SQRT(fVar12 * fVar12 + fVar25 * fVar25 + fVar27 * fVar27);
												if (fVar13 <= 1e-05) {
													pIVar7 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
													fVar14 = *(float *)&pIVar7.interfaceType;
													fVar15 = *(float *)((long)&pIVar7.interfaceType + 4);
													fVar16 = (float)pIVar7.offset;
												}
												else {
													fVar14 = fVar25 / fVar13;
													fVar15 = fVar27 / fVar13;
													fVar16 = fVar12 / fVar13;
												}
												if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
													func_0x02615088();
												}
												dir_00.y = fVar15;
												dir_00.x = fVar14;
												dir_00.z = fVar16;
												method_06 = a;
												bVar3 = SunsetCourt_GunWounds.Trace(p,dir_00,fVar13 + 0.5,0x0, auStack_150, a,in_x3);
												if (bVar3) {
													pUStack_178 = pUStack_128;
													fStack_180 = (float)uStack_130;
													uStack_17c = uStack_130._4_4_;
													SStack_1a0._index = auStack_150._8_4_;
													SStack_1a0._version = auStack_150._12_4_;
													SStack_1a0._list = auStack_150._0_8_;
													fStack_188 = (float)uStack_138;
													fStack_184 = uStack_138._4_4_;
													SStack_1a0._current = pSStack_140;
													if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
														func_0x02615088();
													}
													if (fVar13 <= 1e-05) {
														pIVar7 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
														fVar25 = *(float *)&pIVar7.interfaceType;
														fVar27 = *(float *)((long)&pIVar7.interfaceType + 4);
														fVar12 = (float)pIVar7.offset;
													}
													else {
														fVar25 = fVar25 / fVar13;
														fVar27 = fVar27 / fVar13;
														fVar12 = fVar12 / fVar13;
													}
													pUStack_1a8 = pUStack_178;
													auStack_1d0._32_8_ = _fStack_180;
													auStack_1d0._8_4_ = SStack_1a0._index;
													auStack_1d0._12_4_ = SStack_1a0._version;
													auStack_1d0._0_8_ = SStack_1a0._list;
													auStack_1d0._24_4_ = fStack_188;
													auStack_1d0._28_4_ = fStack_184;
													auStack_1d0._16_8_ = SStack_1a0._current;
													shotDir.y = fVar27;
													shotDir.x = fVar25;
													shotDir.z = fVar12;
													SunsetCourt_GunWounds.Wound(auStack_1d0,shotDir,1.4,false, method_06);
												}
												iVar11 = iVar11 + -1;
											} while (iVar11 != 0);
										}
									}
								}
							}
						}
					}
				}
				System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(pSStack_168,null);
				if (cStack_158 != '\0') {
					FUN_0264fc44();
				}
				x = *(UnityEngine_Object_o **)&SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[2].offset;
				if ((!bVar2) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
					func_0x02615088();
				}
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if (bVar2) {
					pSVar5 = UnityEngine_Object.FindAnyObjectByType<__Canon>( Method_UnityEngine_Object_FindAnyObjectByType<VRPlayerRig>__);
					pSVar4 = SunsetCourt_GunExplosion_TypeInfo;
					*(System___Canon_o **)&SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[2].offset = pSVar5;
					func_0x02614f88(&pSVar4.interfaceOffsets[2].offset,pSVar5);
				}
				bVar2 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **) &SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[2].offset, 0x0);
				if (!bVar2) {
					return;
				}
				lVar8 = *(long *)&SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[2].offset;
				if (lVar8 != 0) {
					bVar2 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **)(lVar8 + 0x100),null);
					if (!bVar2) {
						return;
					}
					lVar8 = *(long *)&SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[2].offset;
					if ((lVar8 != 0) && (this = *(UnityEngine_Transform_o **)(lVar8 + 0x100), this != null)) {
						UVar29 = UnityEngine_Transform.get_position(this);
						if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						fVar21 = UVar29.z - fVar21;
						fVar19 = UVar29.x - fVar19;
						fVar20 = UVar29.y - fVar20;
						fVar19 = SQRT(fVar21 * fVar21 + fVar19 * fVar19 + fVar20 * fVar20) / -25.0 + 1.0;
						if (fVar19 < 0.0) {
							return;
						}
						fVar20 = 1.0;
						if ((fVar19 <= 1.0) && (fVar20 = fVar19, fVar19 <= 0.0)) {
							return;
						}
						lVar8 = *(long *)&SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[2].offset;
						if ((lVar8 != 0) && (pSVar6 = *(SunsetCourt_VRHand_o **)(lVar8 + 0x108), pSVar6 != null)) {
							fVar19 = fVar20 * 0.35 + 0.05;
							SunsetCourt_VRHand.Haptic(pSVar6,fVar20,fVar19);
							lVar8 = *(long *)&SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[2].offset;
							if ((lVar8 != 0) && (pSVar6 = *(SunsetCourt_VRHand_o **)(lVar8 + 0x110), pSVar6 != null)) {
								SunsetCourt_VRHand.Haptic(pSVar6,fVar20,fVar19);
								return;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static void Emit(ParticleSystem ps, Vector3 at, Vector3 v, float size, float life, Color c)
	{
		ulong uVar1;
		float value;
		UnityEngine_ParticleSystem_EmitParams_o UStack_180;

		func_0x05c33a50(&UStack_180.m_StartLifetimeSet,0,0x90);
		UnityEngine_ParticleSystem_EmitParams.set_position(&UStack_180.m_StartLifetimeSet,at);
		UnityEngine_ParticleSystem_EmitParams.set_velocity(&UStack_180.m_StartLifetimeSet,v);
		UnityEngine_ParticleSystem_EmitParams.set_startSize(&UStack_180.m_StartLifetimeSet,size);
		UnityEngine_ParticleSystem_EmitParams.set_startLifetime(&UStack_180.m_StartLifetimeSet,life);
		uVar1 = func_0x02793148(c.r,c.g,c.b,c.a,0);
		UnityEngine_ParticleSystem_EmitParams.set_startColor(&UStack_180.m_StartLifetimeSet, (UnityEngine_Color32_o)(uVar1 & 0xffffffff));
		value = UnityEngine_Random.Range(0.0,360.0);
		UnityEngine_ParticleSystem_EmitParams.set_rotation(&UStack_180.m_StartLifetimeSet,value);
		if (ps != null) {
			func_0x05c33a00(&UStack_180,&UStack_180.m_StartLifetimeSet,0x90);
			UnityEngine_ParticleSystem.Emit(ps,&UStack_180,1);
			return;
		}
		ThrowNullReferenceException();
	}

	private static void Ensure()
	{
		SunsetCourt_GunExplosion_c *pSVar1;
		bool bVar2;
		UnityEngine_Texture_o *pUVar3;
		UnityEngine_Material_o *pUVar4;
		UnityEngine_Keyframe_array *pUVar5;
		UnityEngine_AnimationCurve_o *pUVar6;
		UnityEngine_Gradient_o *pUVar7;
		UnityEngine_GradientColorKey_array *pUVar8;
		UnityEngine_GradientAlphaKey_array *pUVar9;
		UnityEngine_ParticleSystem_o *pUVar10;
		System___Canon_o *this;
		Il2CppClass *pIVar11;
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		UnityEngine_Color_o col_01;
		UnityEngine_Color_o col_02;
		UnityEngine_Color_o col_03;
		UnityEngine_Color_o col_04;
		UnityEngine_Color_o col_05;
		UnityEngine_Color_o col_06;
		UnityEngine_Color_o col_07;
		UnityEngine_Color_o col_08;
		UnityEngine_Color_o col_09;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_6a0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_680;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_660;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_620;
		UnityEngine_GradientAlphaKey_o UStack_5e8;
		UnityEngine_GradientAlphaKey_o UStack_5e0;
		UnityEngine_GradientAlphaKey_o UStack_5d8;
		UnityEngine_GradientColorKey_o UStack_5d0;
		UnityEngine_GradientColorKey_o UStack_5b8;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_5a0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_580;
		UnityEngine_Keyframe_o UStack_560;
		UnityEngine_Keyframe_o UStack_540;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_520;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_4e0;
		UnityEngine_GradientAlphaKey_o UStack_4a8;
		UnityEngine_GradientAlphaKey_o UStack_4a0;
		UnityEngine_GradientAlphaKey_o UStack_498;
		UnityEngine_GradientColorKey_o UStack_490;
		UnityEngine_GradientColorKey_o UStack_478;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_460;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_440;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_420;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_3e0;
		UnityEngine_GradientAlphaKey_o UStack_3a8;
		UnityEngine_GradientAlphaKey_o UStack_3a0;
		UnityEngine_GradientAlphaKey_o UStack_398;
		UnityEngine_GradientAlphaKey_o UStack_390;
		UnityEngine_GradientColorKey_o UStack_388;
		UnityEngine_GradientColorKey_o UStack_370;
		UnityEngine_GradientColorKey_o UStack_358;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_340;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_320;
		UnityEngine_Keyframe_o UStack_300;
		UnityEngine_Keyframe_o UStack_2e0;
		UnityEngine_Keyframe_o UStack_2c0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_2a0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_280;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_260;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_220;
		UnityEngine_GradientAlphaKey_o UStack_1e8;
		UnityEngine_GradientAlphaKey_o UStack_1e0;
		UnityEngine_GradientAlphaKey_o UStack_1d8;
		UnityEngine_GradientColorKey_o UStack_1d0;
		UnityEngine_GradientColorKey_o UStack_1b8;
		UnityEngine_GradientColorKey_o UStack_1a0;
		UnityEngine_GradientColorKey_o UStack_188;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_170;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_150;
		UnityEngine_Keyframe_o UStack_130;
		UnityEngine_Keyframe_o UStack_110;
		UnityEngine_Keyframe_o UStack_f0;
		UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule_o UStack_d0;
		UnityEngine_ParticleSystem_ColorOverLifetimeModule_o UStack_c8;
		UnityEngine_ParticleSystem_SizeOverLifetimeModule_o UStack_c0;
		UnityEngine_ParticleSystem_ColorOverLifetimeModule_o UStack_b8;
		UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule_o UStack_b0;
		UnityEngine_ParticleSystem_ColorOverLifetimeModule_o UStack_a8;
		UnityEngine_ParticleSystem_SizeOverLifetimeModule_o UStack_a0;
		UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule_o UStack_98;
		UnityEngine_ParticleSystem_ColorOverLifetimeModule_o UStack_90;
		UnityEngine_ParticleSystem_SizeOverLifetimeModule_o UStack_88;

		UStack_88.m_ParticleSystem = 0x0;
		UStack_90.m_ParticleSystem = 0x0;
		UStack_98.m_ParticleSystem = 0x0;
		UStack_a0.m_ParticleSystem = 0x0;
		UStack_a8.m_ParticleSystem = 0x0;
		UStack_b0.m_ParticleSystem = 0x0;
		UStack_b8.m_ParticleSystem = 0x0;
		UStack_c0.m_ParticleSystem = 0x0;
		UStack_c8.m_ParticleSystem = 0x0;
		UStack_d0.m_ParticleSystem = 0x0;
		if (*(int *)&SunsetCourt_GunExplosion_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar11 = SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pIVar11,null);
		if (bVar2) {
			return;
		}
		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pUVar3 = SunsetCourt_GunFx.get_Fire();
		pUVar4 = SunsetCourt_GunFx.Mat(pUVar3,true,true,0xbc5);
		pIVar11 =  SunsetCourt_GunPS.Make("BlastFire",pUVar4,0x78,-0.1,0,null);
		SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets.interfaceType = pIVar11;
		func_0x02614f88(SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets,pIVar11);
		pIVar11 = SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar11 != null) {
			UStack_88 = UnityEngine_ParticleSystem.get_sizeOverLifetime(pIVar11);
			UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_enabled(&UStack_88,true);
			pUVar5 = func_0x02614ff8(UnityEngine_Keyframe___TypeInfo,3);
			UStack_f0.m_InTangent = 0.0;
			UStack_f0.m_OutTangent = 0.0;
			UStack_f0.m_Time = 0.0;
			UStack_f0.m_Value = 0.0;
			UStack_f0.m_OutWeight = 0.0;
			UStack_f0.m_WeightedMode = 0;
			UStack_f0.m_InWeight = 0.0;
			UnityEngine_Keyframe.ctor(&UStack_f0,0.0,0.5);
			if (pUVar5 != null) {
				if (*(int *)(pUVar5 + 0x18) != 0) {
					*(float *)(pUVar5 + 0x38) = UStack_f0.m_OutWeight;
					*(undefined8 *)(pUVar5 + 0x28) = UStack_f0._8_8_;
					*(undefined8 *)(pUVar5 + 0x20) = UStack_f0._0_8_;
					*(undefined8 *)(pUVar5 + 0x30) = UStack_f0._16_8_;
					UStack_110.m_InTangent = 0.0;
					UStack_110.m_OutTangent = 0.0;
					UStack_110.m_Time = 0.0;
					UStack_110.m_Value = 0.0;
					UStack_110.m_OutWeight = 0.0;
					UStack_110.m_WeightedMode = 0;
					UStack_110.m_InWeight = 0.0;
					UnityEngine_Keyframe.ctor(&UStack_110,0.4,1.3);
					if ((*(uint *)(pUVar5 + 0x18) & 0xfffffffe) != 0) {
						*(float *)(pUVar5 + 0x54) = UStack_110.m_OutWeight;
						*(undefined8 *)(pUVar5 + 0x44) = UStack_110._8_8_;
						*(undefined8 *)(pUVar5 + 0x3c) = UStack_110._0_8_;
						*(undefined8 *)(pUVar5 + 0x4c) = UStack_110._16_8_;
						UStack_130.m_InTangent = 0.0;
						UStack_130.m_OutTangent = 0.0;
						UStack_130.m_Time = 0.0;
						UStack_130.m_Value = 0.0;
						UStack_130.m_OutWeight = 0.0;
						UStack_130.m_WeightedMode = 0;
						UStack_130.m_InWeight = 0.0;
						UnityEngine_Keyframe.ctor(&UStack_130,1.0,1.7);
						if (2 < *(uint *)(pUVar5 + 0x18)) {
							*(float *)(pUVar5 + 0x70) = UStack_130.m_OutWeight;
							*(undefined8 *)(pUVar5 + 0x68) = UStack_130._16_8_;
							*(undefined8 *)(pUVar5 + 0x60) = UStack_130._8_8_;
							*(undefined8 *)(pUVar5 + 0x58) = UStack_130._0_8_;
							pUVar6 =  func_0x02615454(UnityEngine_AnimationCurve_TypeInfo);
							UnityEngine_AnimationCurve.ctor(pUVar6,pUVar5);
							UStack_150.m_ConstantMin = 0.0;
							UStack_150.m_ConstantMax = 0.0;
							UStack_150.m_CurveMax = 0x0;
							UStack_150.m_CurveMin = 0x0;
							UStack_150.m_Mode = 0;
							UStack_150.m_CurveMultiplier = 0.0;
							UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_150,1.0,pUVar6);
							UStack_170.m_CurveMin = UStack_150.m_CurveMin;
							UStack_170.m_Mode = UStack_150.m_Mode;
							UStack_170.m_CurveMultiplier = UStack_150.m_CurveMultiplier;
							UStack_170.m_ConstantMin = UStack_150.m_ConstantMin;
							UStack_170.m_ConstantMax = UStack_150.m_ConstantMax;
							UStack_170.m_CurveMax = UStack_150.m_CurveMax;
							UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_size(&UStack_88,&UStack_170);
							pIVar11 = SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets.interfaceType;
							if (pIVar11 != null) {
								UStack_90 = UnityEngine_ParticleSystem.get_colorOverLifetime(pIVar11);
								UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_enabled(&UStack_90,true);
								pUVar7 = func_0x02615454(UnityEngine_Gradient_TypeInfo);
								UnityEngine_Gradient.ctor(pUVar7);
								pUVar8 =  func_0x02614ff8(UnityEngine_GradientColorKey___TypeInfo,4);
								UStack_188.color.b = 0.0;
								UStack_188.color.a = 0.0;
								UStack_188.color.r = 0.0;
								UStack_188.color.g = 0.0;
								UStack_188.time = 0.0;
								col.b = 0.85;
								col.a = 1.0;
								col.r = 1.0;
								col.g = 0.97;
								UnityEngine_GradientColorKey.ctor(&UStack_188,col,0.0);
								if (pUVar8 != null) {
									if (*(int *)(pUVar8 + 0x18) != 0) {
										*(float *)(pUVar8 + 0x30) = UStack_188.time;
										*(undefined8 *)(pUVar8 + 0x28) = UStack_188.color._8_8_;
										*(undefined8 *)(pUVar8 + 0x20) = UStack_188.color._0_8_;
										UStack_1a0.color.b = 0.0;
										UStack_1a0.color.a = 0.0;
										UStack_1a0.color.r = 0.0;
										UStack_1a0.color.g = 0.0;
										UStack_1a0.time = 0.0;
										col_00.b = 0.2;
										col_00.a = 1.0;
										col_00.r = 1.0;
										col_00.g = 0.62;
										UnityEngine_GradientColorKey.ctor(&UStack_1a0,col_00,0.25);
										if ((*(uint *)(pUVar8 + 0x18) & 0xfffffffe) != 0) {
											*(float *)(pUVar8 + 0x44) = UStack_1a0.time;
											*(undefined8 *)(pUVar8 + 0x3c) = UStack_1a0.color._8_8_;
											*(undefined8 *)(pUVar8 + 0x34) = UStack_1a0.color._0_8_;
											UStack_1b8.color.b = 0.0;
											UStack_1b8.color.a = 0.0;
											UStack_1b8.color.r = 0.0;
											UStack_1b8.color.g = 0.0;
											UStack_1b8.time = 0.0;
											col_01.b = 0.04;
											col_01.a = 1.0;
											col_01.r = 0.75;
											col_01.g = 0.18;
											UnityEngine_GradientColorKey.ctor(&UStack_1b8,col_01,0.7);
											if (2 < *(uint *)(pUVar8 + 0x18)) {
												*(float *)(pUVar8 + 0x58) = UStack_1b8.time;
												*(undefined8 *)(pUVar8 + 0x50) = UStack_1b8.color._8_8_;
												*(undefined8 *)(pUVar8 + 0x48) = UStack_1b8.color._0_8_;
												UStack_1d0.color.b = 0.0;
												UStack_1d0.color.a = 0.0;
												UStack_1d0.color.r = 0.0;
												UStack_1d0.color.g = 0.0;
												UStack_1d0.time = 0.0;
												col_02.b = 0.02;
												col_02.a = 1.0;
												col_02.r = 0.2;
												col_02.g = 0.05;
												UnityEngine_GradientColorKey.ctor(&UStack_1d0,col_02,1.0);
												if ((*(uint *)(pUVar8 + 0x18) & 0xfffffffc) != 0) {
													*(float *)(pUVar8 + 0x6c) = UStack_1d0.time;
													*(undefined8 *)(pUVar8 + 100) = UStack_1d0.color._8_8_;
													*(undefined8 *)(pUVar8 + 0x5c) = UStack_1d0.color._0_8_;
													pUVar9 =  func_0x02614ff8(UnityEngine_GradientAlphaKey___TypeInfo,3);
													UStack_1d8.alpha = 0.0;
													UStack_1d8.time = 0.0;
													UnityEngine_GradientAlphaKey.ctor(&UStack_1d8,1.0,0.0);
													if (pUVar9 == null) goto LAB_02ab86b0;
													if (*(int *)(pUVar9 + 0x18) != 0) {
														*(pUVar9 + 0x20) = UStack_1d8;
														UStack_1e0.alpha = 0.0;
														UStack_1e0.time = 0.0;
														UnityEngine_GradientAlphaKey.ctor(&UStack_1e0,0.9,0.4);
														if ((*(uint *)(pUVar9 + 0x18) & 0xfffffffe) != 0) {
															*(pUVar9 + 0x28) = UStack_1e0;
															UStack_1e8.alpha = 0.0;
															UStack_1e8.time = 0.0;
															UnityEngine_GradientAlphaKey.ctor(&UStack_1e8,0.0,1.0);
															if (2 < *(uint *)(pUVar9 + 0x18)) {
																*(pUVar9 + 0x30) = UStack_1e8;
																if (pUVar7 != null) {
																	UnityEngine_Gradient.SetKeys(pUVar7,pUVar8,pUVar9);
																	UnityEngine_ParticleSystem_MinMaxGradient.op_Implicit(&UStack_220,pUVar7);
																	UStack_260.m_GradientMin = UStack_220.m_GradientMin;
																	UStack_260.m_Mode = UStack_220.m_Mode;
																	UStack_260._4_4_ = UStack_220._4_4_;
																	UStack_260.m_ColorMin.r = UStack_220.m_ColorMin.r;
																	UStack_260.m_ColorMin.g = UStack_220.m_ColorMin.g;
																	UStack_260.m_GradientMax = UStack_220.m_GradientMax;
																	UStack_260.m_ColorMax.r = UStack_220.m_ColorMax.r;
																	UStack_260.m_ColorMax.g = UStack_220.m_ColorMax.g;
																	UStack_260.m_ColorMin.b = UStack_220.m_ColorMin.b;
																	UStack_260.m_ColorMin.a = UStack_220.m_ColorMin.a;
																	UStack_260.m_ColorMax.b = UStack_220.m_ColorMax.b;
																	UStack_260.m_ColorMax.a = UStack_220.m_ColorMax.a;
																	UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_color(&UStack_90,&UStack_260);
																	pIVar11 = SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets. interfaceType;
																	if (pIVar11 != null) {
																		UStack_98 = UnityEngine_ParticleSystem.get_limitVelocityOverLifetime(pIVar11);
																		UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule.set_enabled(&UStack_98,true);
																		UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule.set_dampen(&UStack_98,0.25);
																		UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_280,0.5);
																		UStack_2a0.m_CurveMin = UStack_280.m_CurveMin;
																		UStack_2a0.m_Mode = UStack_280.m_Mode;
																		UStack_2a0.m_CurveMultiplier = UStack_280.m_CurveMultiplier;
																		UStack_2a0.m_ConstantMin = UStack_280.m_ConstantMin;
																		UStack_2a0.m_ConstantMax = UStack_280.m_ConstantMax;
																		UStack_2a0.m_CurveMax = UStack_280.m_CurveMax;
																		UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule.set_limit(&UStack_98,&UStack_2a0);
																		pUVar3 =  SunsetCourt_GunFx.get_Smoke();
																		pUVar4 = SunsetCourt_GunFx.Mat(pUVar3,false,true,0xbbb);
																		pUVar10 = SunsetCourt_GunPS.Make("BlastSmoke",pUVar4,0xa0,-0.04,0, 0x0);
																		pSVar1 = SunsetCourt_GunExplosion_TypeInfo;
																		*(UnityEngine_ParticleSystem_o **) &SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets.offset = pUVar10;
																		func_0x02614f88(&pSVar1.interfaceOffsets.offset,pUVar10);
																		pUVar10 = *(UnityEngine_ParticleSystem_o **) &SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets. offset;
																		if (pUVar10 != null) {
																			UStack_a0 = UnityEngine_ParticleSystem.get_sizeOverLifetime(pUVar10);
																			UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_enabled(&UStack_a0,true);
																			pUVar5 =  func_0x02614ff8(UnityEngine_Keyframe___TypeInfo,3);
																			UStack_2c0.m_InTangent = 0.0;
																			UStack_2c0.m_OutTangent = 0.0;
																			UStack_2c0.m_Time = 0.0;
																			UStack_2c0.m_Value = 0.0;
																			UStack_2c0.m_OutWeight = 0.0;
																			UStack_2c0.m_WeightedMode = 0;
																			UStack_2c0.m_InWeight = 0.0;
																			UnityEngine_Keyframe.ctor(&UStack_2c0,0.0,0.5);
																			if (pUVar5 != null) {
																				if (*(int *)(pUVar5 + 0x18) != 0) {
																					*(float *)(pUVar5 + 0x38) = UStack_2c0.m_OutWeight;
																					*(undefined8 *)(pUVar5 + 0x28) = UStack_2c0._8_8_;
																					*(undefined8 *)(pUVar5 + 0x20) = UStack_2c0._0_8_;
																					*(undefined8 *)(pUVar5 + 0x30) = UStack_2c0._16_8_;
																					UStack_2e0.m_InTangent = 0.0;
																					UStack_2e0.m_OutTangent = 0.0;
																					UStack_2e0.m_Time = 0.0;
																					UStack_2e0.m_Value = 0.0;
																					UStack_2e0.m_OutWeight = 0.0;
																					UStack_2e0.m_WeightedMode = 0;
																					UStack_2e0.m_InWeight = 0.0;
																					UnityEngine_Keyframe.ctor(&UStack_2e0,0.25,1.2);
																					if ((*(uint *)(pUVar5 + 0x18) & 0xfffffffe) != 0) {
																						*(float *)(pUVar5 + 0x54) = UStack_2e0.m_OutWeight;
																						*(undefined8 *)(pUVar5 + 0x44) = UStack_2e0._8_8_;
																						*(undefined8 *)(pUVar5 + 0x3c) = UStack_2e0._0_8_;
																						*(undefined8 *)(pUVar5 + 0x4c) = UStack_2e0._16_8_;
																						UStack_300.m_InTangent = 0.0;
																						UStack_300.m_OutTangent = 0.0;
																						UStack_300.m_Time = 0.0;
																						UStack_300.m_Value = 0.0;
																						UStack_300.m_OutWeight = 0.0;
																						UStack_300.m_WeightedMode = 0;
																						UStack_300.m_InWeight = 0.0;
																						UnityEngine_Keyframe.ctor(&UStack_300,1.0,2.6);
																						if (2 < *(uint *)(pUVar5 + 0x18)) {
																							*(float *)(pUVar5 + 0x70) = UStack_300.m_OutWeight;
																							*(undefined8 *)(pUVar5 + 0x68) = UStack_300._16_8_;
																							*(undefined8 *)(pUVar5 + 0x60) = UStack_300._8_8_;
																							*(undefined8 *)(pUVar5 + 0x58) = UStack_300._0_8_;
																							pUVar6 =  func_0x02615454(UnityEngine_AnimationCurve_TypeInfo);
																							UnityEngine_AnimationCurve.ctor(pUVar6,pUVar5);
																							UStack_320.m_CurveMin = 0x0;
																							UStack_320.m_Mode = 0;
																							UStack_320.m_CurveMultiplier = 0.0;
																							UStack_320.m_ConstantMin = 0.0;
																							UStack_320.m_ConstantMax = 0.0;
																							UStack_320.m_CurveMax = 0x0;
																							UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_320,1.0,pUVar6);
																							UStack_340.m_CurveMin = UStack_320.m_CurveMin;
																							UStack_340.m_Mode = UStack_320.m_Mode;
																							UStack_340.m_CurveMultiplier = UStack_320.m_CurveMultiplier;
																							UStack_340.m_ConstantMin = UStack_320.m_ConstantMin;
																							UStack_340.m_ConstantMax = UStack_320.m_ConstantMax;
																							UStack_340.m_CurveMax = UStack_320.m_CurveMax;
																							UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_size(&UStack_a0,&UStack_340);
																							pUVar10 = *(UnityEngine_ParticleSystem_o **) &SunsetCourt_GunExplosion_TypeInfo. interfaceOffsets.offset;
																							if (pUVar10 != null) {
																								UStack_a8 = UnityEngine_ParticleSystem.get_colorOverLifetime(pUVar10);
																								UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_enabled(&UStack_a8,true);
																								pUVar7 =  func_0x02615454(UnityEngine_Gradient_TypeInfo);
																								UnityEngine_Gradient.ctor(pUVar7);
																								pUVar8 =  func_0x02614ff8(UnityEngine_GradientColorKey___TypeInfo,3);
																								UStack_358.color.b = 0.0;
																								UStack_358.color.a = 0.0;
																								UStack_358.color.r = 0.0;
																								UStack_358.color.g = 0.0;
																								UStack_358.time = 0.0;
																								col_03.b = 0.25;
																								col_03.a = 1.0;
																								col_03.r = 0.5;
																								col_03.g = 0.35;
																								UnityEngine_GradientColorKey.ctor(&UStack_358,col_03,0.0);
																								if (pUVar8 !=  0x0) {
																									if (*(int *)(pUVar8 + 0x18) != 0) {
																										*(float *)(pUVar8 + 0x30) = UStack_358.time;
																										*(undefined8 *)(pUVar8 + 0x28) = UStack_358.color._8_8_;
																										*(undefined8 *)(pUVar8 + 0x20) = UStack_358.color._0_8_;
																										UStack_370.color.b = 0.0;
																										UStack_370.color.a = 0.0;
																										UStack_370.color.r = 0.0;
																										UStack_370.color.g = 0.0;
																										UStack_370.time = 0.0;
																										col_04.b = 1.0;
																										col_04.a = 1.0;
																										col_04.r = 1.0;
																										col_04.g = 1.0;
																										UnityEngine_GradientColorKey.ctor(&UStack_370,col_04,0.15);
																										if ((*(uint *)(pUVar8 + 0x18) & 0xfffffffe) != 0)
																										{
																											*(undefined8 *)(pUVar8 + 0x3c) = UStack_370.color._8_8_;
																											*(undefined8 *)(pUVar8 + 0x34) = UStack_370.color._0_8_;
																											*(float *)(pUVar8 + 0x44) = UStack_370.time;
																											UStack_388.color.b = 0.0;
																											UStack_388.color.a = 0.0;
																											UStack_388.color.r = 0.0;
																											UStack_388.color.g = 0.0;
																											UStack_388.time = 0.0;
																											col_05.b = 1.0;
																											col_05.a = 1.0;
																											col_05.r = 1.0;
																											col_05.g = 1.0;
																											UnityEngine_GradientColorKey.ctor(&UStack_388,col_05,1.0);
																											if (2 < *(uint *)(pUVar8 + 0x18)) {
																												*(float *)(pUVar8 + 0x58) = UStack_388.time;
																												*(undefined8 *)(pUVar8 + 0x50) = UStack_388.color._8_8_;
																												*(undefined8 *)(pUVar8 + 0x48) = UStack_388.color._0_8_;
																												pUVar9 = func_0x02614ff8(UnityEngine_GradientAlphaKey___TypeInfo,4);
																										UStack_390.alpha = 0.0;
																										UStack_390.time = 0.0;
																										UnityEngine_GradientAlphaKey.ctor(&UStack_390,0.0,0.0);
																										if (pUVar9 == null) goto LAB_02ab86b0;
																										if (*(int *)(pUVar9 + 0x18) != 0) {
																											* (pUVar9 + 0x20) = UStack_390;
																											UStack_398.alpha = 0.0;
																											UStack_398.time = 0.0;
																											UnityEngine_GradientAlphaKey.ctor(&UStack_398,1.0,0.06);
																											if ((*(uint *)(pUVar9 + 0x18) & 0xfffffffe) != 0) {
																												* (pUVar9 + 0x28) = UStack_398;
																												UStack_3a0.alpha = 0.0;
																												UStack_3a0.time = 0.0;
																												UnityEngine_GradientAlphaKey.ctor(&UStack_3a0,0.7,0.5);
																												if (2 < *(uint *)(pUVar9 + 0x18)) {
																													* (pUVar9 + 0x30) = UStack_3a0;
																													UStack_3a8.alpha = 0.0;
																													UStack_3a8.time = 0.0;
																													UnityEngine_GradientAlphaKey.ctor(&UStack_3a8,0.0,1.0);
																													if ((*(uint *)(pUVar9 + 0x18) & 0xfffffffc) != 0) {
																														* (pUVar9 + 0x38) = UStack_3a8;
																														if (pUVar7 !=  0x0) {
																															UnityEngine_Gradient.SetKeys(pUVar7,pUVar8,pUVar9);

																										UnityEngine_ParticleSystem_MinMaxGradient.op_Implicit(&UStack_3e0,pUVar7);
																										UStack_420.m_GradientMin = UStack_3e0.m_GradientMin;
																										UStack_420.m_Mode = UStack_3e0.m_Mode;
																										UStack_420._4_4_ = UStack_3e0._4_4_;
																										UStack_420.m_ColorMin.r = UStack_3e0.m_ColorMin.r;
																										UStack_420.m_ColorMin.g = UStack_3e0.m_ColorMin.g;
																										UStack_420.m_GradientMax = UStack_3e0.m_GradientMax;
																										UStack_420.m_ColorMax.r = UStack_3e0.m_ColorMax.r;
																										UStack_420.m_ColorMax.g = UStack_3e0.m_ColorMax.g;
																										UStack_420.m_ColorMin.b = UStack_3e0.m_ColorMin.b;
																										UStack_420.m_ColorMin.a = UStack_3e0.m_ColorMin.a;
																										UStack_420.m_ColorMax.b = UStack_3e0.m_ColorMax.b;
																										UStack_420.m_ColorMax.a = UStack_3e0.m_ColorMax.a;
																										UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_color(&UStack_a8,&UStack_420);
																										pUVar10 = *(UnityEngine_ParticleSystem_o **) &SunsetCourt_GunExplosion_TypeInfo. interfaceOffsets.offset;
																										if (pUVar10 != null) {
																											UStack_b0 = UnityEngine_ParticleSystem.get_limitVelocityOverLifetime(pUVar10);
																										UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule.set_enabled(&UStack_b0,true);
																										UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule.set_dampen(&UStack_b0,0.12);
																										UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_440,0.6);
																										UStack_460.m_CurveMin = UStack_440.m_CurveMin;
																										UStack_460.m_Mode = UStack_440.m_Mode;
																										UStack_460.m_CurveMultiplier = UStack_440.m_CurveMultiplier;
																										UStack_460.m_ConstantMin = UStack_440.m_ConstantMin;
																										UStack_460.m_ConstantMax = UStack_440.m_ConstantMax;
																										UStack_460.m_CurveMax = UStack_440.m_CurveMax;
																										UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule.set_limit(&UStack_b0,&UStack_460);
																										pUVar3 =  SunsetCourt_GunFx.get_Spark();
																										pUVar4 = SunsetCourt_GunFx.Mat(pUVar3,true,true,0xbc6);
																										pIVar11 =  SunsetCourt_GunPS.Make("BlastSparks",pUVar4, 0xf0,1.0,1,  0x0);
																										pSVar1 = SunsetCourt_GunExplosion_TypeInfo;
																										SunsetCourt_GunExplosion_TypeInfo. interfaceOffsets[1].interfaceType = pIVar11;
																										func_0x02614f88(pSVar1.interfaceOffsets + 1, pIVar11);
																										pIVar11 = SunsetCourt_GunExplosion_TypeInfo. interfaceOffsets[1].interfaceType;
																										if ((pIVar11 != null) && (this = UnityEngine_Component.GetComponent<__Canon>(pIVar11, 

																										Method_UnityEngine_Component_GetComponent<ParticleSystemRenderer>__), this != null)) {

																										UnityEngine_ParticleSystemRenderer.set_lengthScale(this,1.0);
																										UnityEngine_ParticleSystemRenderer.set_velocityScale(this,0.03);
																										pIVar11 = SunsetCourt_GunExplosion_TypeInfo. interfaceOffsets[1].interfaceType;
																										if (pIVar11 != null) {
																											UStack_b8 = UnityEngine_ParticleSystem.get_colorOverLifetime(pIVar11);
																										UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_enabled(&UStack_b8,true);
																										pUVar7 =  func_0x02615454(UnityEngine_Gradient_TypeInfo);
																										UnityEngine_Gradient.ctor(pUVar7);
																										pUVar8 =  func_0x02614ff8(UnityEngine_GradientColorKey___TypeInfo,2);
																										UStack_478.color.b = 0.0;
																										UStack_478.color.a = 0.0;
																										UStack_478.color.r = 0.0;
																										UStack_478.color.g = 0.0;
																										UStack_478.time = 0.0;
																										col_06.b = 1.0;
																										col_06.a = 1.0;
																										col_06.r = 1.0;
																										col_06.g = 1.0;
																										UnityEngine_GradientColorKey.ctor(&UStack_478,col_06,0.0);
																										if (pUVar8 != null) {
																											if (*(int *)(pUVar8 + 0x18) != 0) {
																												*(undefined8 *)(pUVar8 + 0x28) = UStack_478.color._8_8_;
																												*(undefined8 *)(pUVar8 + 0x20) = UStack_478.color._0_8_;
																												*(float *)(pUVar8 + 0x30) = UStack_478.time;
																												UStack_490.color.b = 0.0;
																												UStack_490.color.a = 0.0;
																												UStack_490.color.r = 0.0;
																												UStack_490.color.g = 0.0;
																												UStack_490.time = 0.0;
																												col_07.b = 1.0;
																												col_07.a = 1.0;
																												col_07.r = 1.0;
																												col_07.g = 1.0;
																												UnityEngine_GradientColorKey.ctor(&UStack_490,col_07,1.0);
																												if ((*(uint *)(pUVar8 + 0x18) & 0xfffffffe) != 0) {
																													*(float *)(pUVar8 + 0x44) = UStack_490.time;
																													*(undefined8 *)(pUVar8 + 0x3c) = UStack_490.color._8_8_;
																													*(undefined8 *)(pUVar8 + 0x34) = UStack_490.color._0_8_;
																													pUVar9 = func_0x02614ff8(UnityEngine_GradientAlphaKey___TypeInfo,3);
																										UStack_498.alpha = 0.0;
																										UStack_498.time = 0.0;
																										UnityEngine_GradientAlphaKey.ctor(&UStack_498,1.0,0.0);
																										if (pUVar9 == null) goto LAB_02ab86b0;
																										if (*(int *)(pUVar9 + 0x18) != 0) {
																											* (pUVar9 + 0x20) = UStack_498;
																											UStack_4a0.alpha = 0.0;
																											UStack_4a0.time = 0.0;
																											UnityEngine_GradientAlphaKey.ctor(&UStack_4a0,1.0,0.6);
																											if ((*(uint *)(pUVar9 + 0x18) & 0xfffffffe) != 0) {
																												* (pUVar9 + 0x28) = UStack_4a0;
																												UStack_4a8.alpha = 0.0;
																												UStack_4a8.time = 0.0;
																												UnityEngine_GradientAlphaKey.ctor(&UStack_4a8,0.0,1.0);
																												if (2 < *(uint *)(pUVar9 + 0x18)) {
																													* (pUVar9 + 0x30) = UStack_4a8;
																													if (pUVar7 != null)
																													{
																														UnityEngine_Gradient.SetKeys(pUVar7,pUVar8,pUVar9);

																										UnityEngine_ParticleSystem_MinMaxGradient.op_Implicit(&UStack_4e0,pUVar7);
																										UStack_520.m_GradientMin = UStack_4e0.m_GradientMin;
																										UStack_520.m_Mode = UStack_4e0.m_Mode;
																										UStack_520._4_4_ = UStack_4e0._4_4_;
																										UStack_520.m_ColorMin.r = UStack_4e0.m_ColorMin.r;
																										UStack_520.m_ColorMin.g = UStack_4e0.m_ColorMin.g;
																										UStack_520.m_GradientMax = UStack_4e0.m_GradientMax;
																										UStack_520.m_ColorMax.r = UStack_4e0.m_ColorMax.r;
																										UStack_520.m_ColorMax.g = UStack_4e0.m_ColorMax.g;
																										UStack_520.m_ColorMin.b = UStack_4e0.m_ColorMin.b;
																										UStack_520.m_ColorMin.a = UStack_4e0.m_ColorMin.a;
																										UStack_520.m_ColorMax.b = UStack_4e0.m_ColorMax.b;
																										UStack_520.m_ColorMax.a = UStack_4e0.m_ColorMax.a;
																										UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_color(&UStack_b8,&UStack_520);
																										pUVar3 =  SunsetCourt_GunFx.get_Smoke();
																										pUVar4 = SunsetCourt_GunFx.Mat(pUVar3,false,true,0xbba);
																										pUVar10 = SunsetCourt_GunPS.Make("BlastDust",pUVar4, 0x50,0.05,0,  0x0);
																										pSVar1 = SunsetCourt_GunExplosion_TypeInfo;
																										*(UnityEngine_ParticleSystem_o **) &SunsetCourt_GunExplosion_TypeInfo. interfaceOffsets[1].offset = pUVar10;
																										func_0x02614f88(&pSVar1.interfaceOffsets[1]. offset,pUVar10);
																										pUVar10 = *(UnityEngine_ParticleSystem_o **) &SunsetCourt_GunExplosion_TypeInfo. interfaceOffsets[1].offset;
																										if (pUVar10 != null) {
																											UStack_c0 = UnityEngine_ParticleSystem.get_sizeOverLifetime(pUVar10);
																										UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_enabled(&UStack_c0,true);
																										pUVar5 =  func_0x02614ff8(UnityEngine_Keyframe___TypeInfo,2);
																										UStack_540.m_Time = 0.0;
																										UStack_540.m_Value = 0.0;
																										UStack_540.m_InTangent = 0.0;
																										UStack_540.m_OutTangent = 0.0;
																										UStack_540.m_OutWeight = 0.0;
																										UStack_540.m_WeightedMode = 0;
																										UStack_540.m_InWeight = 0.0;
																										UnityEngine_Keyframe.ctor(&UStack_540,0.0,0.6);
																										if (pUVar5 != null) {
																											if (*(int *)(pUVar5 + 0x18) != 0) {
																												*(float *)(pUVar5 + 0x38) = UStack_540.m_OutWeight;
																												*(undefined8 *)(pUVar5 + 0x28) = UStack_540._8_8_;
																												*(undefined8 *)(pUVar5 + 0x20) = UStack_540._0_8_;
																												*(undefined8 *)(pUVar5 + 0x30) = UStack_540._16_8_;
																												UStack_560.m_Time = 0.0;
																												UStack_560.m_Value = 0.0;
																												UStack_560.m_InTangent = 0.0;
																												UStack_560.m_OutTangent = 0.0;
																												UStack_560.m_OutWeight = 0.0;
																												UStack_560.m_WeightedMode = 0;
																												UStack_560.m_InWeight = 0.0;
																												UnityEngine_Keyframe.ctor(&UStack_560,1.0,2.2);
																												if ((*(uint *)(pUVar5 + 0x18) & 0xfffffffe) != 0) {
																													*(float *)(pUVar5 + 0x54) = UStack_560.m_OutWeight;
																													*(undefined8 *)(pUVar5 + 0x4c) = UStack_560._16_8_;
																													*(undefined8 *)(pUVar5 + 0x44) = UStack_560._8_8_;
																													*(undefined8 *)(pUVar5 + 0x3c) = UStack_560._0_8_;
																													pUVar6 =  func_0x02615454(UnityEngine_AnimationCurve_TypeInfo);
																										UnityEngine_AnimationCurve.ctor(pUVar6,pUVar5);
																										UStack_580.m_CurveMin = 0x0;
																										UStack_580.m_Mode = 0;
																										UStack_580.m_CurveMultiplier = 0.0;
																										UStack_580.m_ConstantMin = 0.0;
																										UStack_580.m_ConstantMax = 0.0;
																										UStack_580.m_CurveMax = 0x0;
																										UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_580,1.0,pUVar6);
																										UStack_5a0.m_CurveMin = UStack_580.m_CurveMin;
																										UStack_5a0.m_Mode = UStack_580.m_Mode;
																										UStack_5a0.m_CurveMultiplier = UStack_580.m_CurveMultiplier;
																										UStack_5a0.m_ConstantMin = UStack_580.m_ConstantMin;
																										UStack_5a0.m_ConstantMax = UStack_580.m_ConstantMax;
																										UStack_5a0.m_CurveMax = UStack_580.m_CurveMax;
																										UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_size(&UStack_c0,&UStack_5a0);
																										pUVar10 = *(UnityEngine_ParticleSystem_o **) &SunsetCourt_GunExplosion_TypeInfo. interfaceOffsets[1].offset;
																										if (pUVar10 != null) {
																											UStack_c8 = UnityEngine_ParticleSystem.get_colorOverLifetime(pUVar10);
																										UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_enabled(&UStack_c8,true);
																										pUVar7 =  func_0x02615454(UnityEngine_Gradient_TypeInfo);
																										UnityEngine_Gradient.ctor(pUVar7);
																										pUVar8 =  func_0x02614ff8(UnityEngine_GradientColorKey___TypeInfo,2);
																										UStack_5b8.color.r = 0.0;
																										UStack_5b8.color.g = 0.0;
																										UStack_5b8.color.b = 0.0;
																										UStack_5b8.color.a = 0.0;
																										UStack_5b8.time = 0.0;
																										col_08.b = 1.0;
																										col_08.a = 1.0;
																										col_08.r = 1.0;
																										col_08.g = 1.0;
																										UnityEngine_GradientColorKey.ctor(&UStack_5b8,col_08,0.0);
																										if (pUVar8 != null) {
																											if (*(int *)(pUVar8 + 0x18) != 0) {
																												*(undefined8 *)(pUVar8 + 0x28) = UStack_5b8.color._8_8_;
																												*(undefined8 *)(pUVar8 + 0x20) = UStack_5b8.color._0_8_;
																												*(float *)(pUVar8 + 0x30) = UStack_5b8.time;
																												UStack_5d0.color.r = 0.0;
																												UStack_5d0.color.g = 0.0;
																												UStack_5d0.color.b = 0.0;
																												UStack_5d0.color.a = 0.0;
																												UStack_5d0.time = 0.0;
																												col_09.b = 1.0;
																												col_09.a = 1.0;
																												col_09.r = 1.0;
																												col_09.g = 1.0;
																												UnityEngine_GradientColorKey.ctor(&UStack_5d0,col_09,1.0);
																												if ((*(uint *)(pUVar8 + 0x18) & 0xfffffffe) != 0) {
																													*(float *)(pUVar8 + 0x44) = UStack_5d0.time;
																													*(undefined8 *)(pUVar8 + 0x3c) = UStack_5d0.color._8_8_;
																													*(undefined8 *)(pUVar8 + 0x34) = UStack_5d0.color._0_8_;
																													pUVar9 = func_0x02614ff8(UnityEngine_GradientAlphaKey___TypeInfo,3);
																										UStack_5d8.alpha = 0.0;
																										UStack_5d8.time = 0.0;
																										UnityEngine_GradientAlphaKey.ctor(&UStack_5d8,0.0,0.0);
																										if (pUVar9 == null) goto LAB_02ab86b0;
																										if (*(int *)(pUVar9 + 0x18) != 0) {
																											* (pUVar9 + 0x20) = UStack_5d8;
																											UStack_5e0.alpha = 0.0;
																											UStack_5e0.time = 0.0;
																											UnityEngine_GradientAlphaKey.ctor(&UStack_5e0,1.0,0.1);
																											if ((*(uint *)(pUVar9 + 0x18) & 0xfffffffe) != 0) {
																												* (pUVar9 + 0x28) = UStack_5e0;
																												UStack_5e8.alpha = 0.0;
																												UStack_5e8.time = 0.0;
																												UnityEngine_GradientAlphaKey.ctor(&UStack_5e8,0.0,1.0);
																												if (2 < *(uint *)(pUVar9 + 0x18)) {
																													* (pUVar9 + 0x30) = UStack_5e8;
																													if (pUVar7 != null)
																													{
																														UnityEngine_Gradient.SetKeys(pUVar7,pUVar8,pUVar9);

																										UnityEngine_ParticleSystem_MinMaxGradient.op_Implicit(&UStack_620,pUVar7);
																										UStack_660.m_GradientMin = UStack_620.m_GradientMin;
																										UStack_660.m_Mode = UStack_620.m_Mode;
																										UStack_660._4_4_ = UStack_620._4_4_;
																										UStack_660.m_ColorMin.r = UStack_620.m_ColorMin.r;
																										UStack_660.m_ColorMin.g = UStack_620.m_ColorMin.g;
																										UStack_660.m_GradientMax = UStack_620.m_GradientMax;
																										UStack_660.m_ColorMax.r = UStack_620.m_ColorMax.r;
																										UStack_660.m_ColorMax.g = UStack_620.m_ColorMax.g;
																										UStack_660.m_ColorMin.b = UStack_620.m_ColorMin.b;
																										UStack_660.m_ColorMin.a = UStack_620.m_ColorMin.a;
																										UStack_660.m_ColorMax.b = UStack_620.m_ColorMax.b;
																										UStack_660.m_ColorMax.a = UStack_620.m_ColorMax.a;
																										UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_color(&UStack_c8,&UStack_660);
																										pUVar10 = *(UnityEngine_ParticleSystem_o **) &SunsetCourt_GunExplosion_TypeInfo. interfaceOffsets[1].offset;
																										if (pUVar10 != null) {
																											UStack_d0 = UnityEngine_ParticleSystem.get_limitVelocityOverLifetime(pUVar10);
																										UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule.set_enabled(&UStack_d0,true);
																										UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule.set_dampen(&UStack_d0,0.2);
																										UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_680,0.4);
																										UStack_6a0.m_CurveMin = UStack_680.m_CurveMin;
																										UStack_6a0.m_Mode = UStack_680.m_Mode;
																										UStack_6a0.m_CurveMultiplier = UStack_680.m_CurveMultiplier;
																										UStack_6a0.m_ConstantMin = UStack_680.m_ConstantMin;
																										UStack_6a0.m_ConstantMax = UStack_680.m_ConstantMax;
																										UStack_6a0.m_CurveMax = UStack_680.m_CurveMax;
																										UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule.set_limit(&UStack_d0,&UStack_6a0);
																										return;
																										}
																										}
																										goto LAB_02ab86b0;
																										}
																										}
																										}
																										}
																										}
																										goto LAB_02ab86ac;
																										}
																										}
																										goto LAB_02ab86b0;
																										}
																										}
																										goto LAB_02ab86ac;
																										}
																										}
																										}
																										goto LAB_02ab86b0;
																										}
																										}
																										}
																										}
																										}
																										goto LAB_02ab86ac;
																										}
																										}
																										}
																										}
																										}
																										goto LAB_02ab86b0;
																										}
																										}
																										}
																										}
																										}
																										}
																									}
																									goto LAB_02ab86ac;
																								}
																							}
																							goto LAB_02ab86b0;
																						}
																					}
																				}
																				goto LAB_02ab86ac;
																			}
																		}
																	}
																}
																goto LAB_02ab86b0;
															}
														}
													}
												}
											}
										}
									}
									goto LAB_02ab86ac;
								}
							}
							goto LAB_02ab86b0;
						}
					}
				}
		LAB_02ab86ac:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_02ab86b0:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		SunsetCourt_GunExplosion_c *pSVar1;
		Il2CppClass *this;

		this = func_0x02615454(System_Collections_Generic_List<CourtworkAvatar>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(this, Method_System_Collections_Generic_List<CourtworkAvatar>__ctor__);
		pSVar1 = SunsetCourt_GunExplosion_TypeInfo;
		SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[2].interfaceType = this;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)(pSVar1.interfaceOffsets + 2) >> 0xc & 0x3f), ((ulong)(pSVar1.interfaceOffsets + 2) >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}
}

