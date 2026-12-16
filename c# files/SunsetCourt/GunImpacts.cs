// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class GunImpacts.<>c // TypeDefIndex: 2143
{
	// Fields
	public static readonly GunImpacts.<>c <>9; // 0x0
	public static Predicate<Transform> <>9__8_0; // 0x8

	// Methods

	private static void .cctor()
	{
		Il2CppClass *this;

		this = func_0x02615454(SunsetCourt_GunImpacts_<>c_TypeInfo);
		System_Object.ctor(this);
		SunsetCourt_GunImpacts_<>c_TypeInfo.interfaceOffsets.interfaceType = this;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)SunsetCourt_GunImpacts_<>c_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_GunImpacts_<>c_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	public void .ctor()
	{
		return;
	}

	internal bool <Place>b__8_0(Transform h)
	{
		bool bVar1;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (h == null) {
			bVar1 = true;
		}
		else {
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = h.m_CachedPtr == 0;
		}
		return bVar1;
	}
}

// Namespace: SunsetCourt
public static class GunImpacts // TypeDefIndex: 2144
{
	// Fields
	private const int Max = 40;
	private static readonly List<Transform> holes; // 0x0
	private static int next; // 0x8
	private static Material holeMat; // 0x10
	private static Mesh quad; // 0x18
	private static ParticleSystem dust; // 0x20
	private static ParticleSystem chips; // 0x28
	private static float soundAfter; // 0x30

	// Methods

	public static void Place(Vector3 p, Vector3 n, Collider c)
	{
		long lVar1;
		long lVar2;
		long lVar3;
		SunsetCourt_GunImpacts___c_c *pSVar4;
		MethodInfo *pMVar5;
		bool bVar6;
		SunsetCourt_GunImpacts_c *method_00;
		SunsetCourt_GunFx_c *pSVar7;
		UnityEngine_AudioClip_o *clip;
		UnityEngine_Object_o *x;
		UnityEngine_Rigidbody_o *this;
		Il2CppClass *pIVar8;
		UnityEngine_Transform_o *pUVar9;
		SunsetCourt_GunFx_c *__this_00;
		UnityEngine_MeshFilter_o *__this_01;
		UnityEngine_Renderer_o *__this_02;
		UnityEngine_GameObject_o *pUVar10;
		ulong uVar11;
		ulong uVar12;
		MethodInfo *method_01;
		Il2CppRuntimeInterfaceOffsetPair *pIVar13;
		char *pcVar14;
		UnityEngine_ParticleSystem_o *__this_03;
		int iVar15;
		System_Predicate_T__o *__this_04;
		uint uVar16;
		Il2CppClass *object;
		uint uVar17;
		ulong uVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar24;
		float fVar25;
		float fVar27;
		float fVar28;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o UVar34;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o value_03;
		UnityEngine_Quaternion_o UVar35;
		undefined1 auStack_24c [288];
		undefined1 auStack_12c [144];
		UnityEngine_Vector3_o UStack_9c;
		UnityEngine_Vector3_o UStack_90;
		float fVar23;
		float fVar26;
		float fVar29;

		fVar32 = n.z;
		fVar31 = n.y;
		fVar28 = n.x;
		fVar25 = p.z;
		fVar22 = p.y;
		fVar19 = p.x;
		func_0x05c33a50(auStack_12c,0,0x90);
		method_00 = SunsetCourt_GunImpacts_TypeInfo;
		if (*(int *)&SunsetCourt_GunImpacts_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		SunsetCourt_GunImpacts.Ensure(method_00);
		fVar20 = UnityEngine_Time.get_time();
		fVar33 = *(float *)&SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets[3].interfaceType;
		if (fVar33 <= fVar20) {
			fVar21 = UnityEngine_Time.get_time();
			pSVar7 = SunsetCourt_GunFx_TypeInfo;
			*(float *)&SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets[3].interfaceType = fVar21 + 0.05;
			if (*(int *)&pSVar7.field_0xdc == 0) {
				pSVar7 = func_0x02615088();
			}
			clip = SunsetCourt_GunFx.get_Tick(pSVar7);
			fVar21 = UnityEngine_Random.Range(0.9,1.15);
			SunsetCourt_GunFx.PlayAt(clip,p,0.7,fVar21,70.0,method_01);
		}
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar6 = UnityEngine_Object.op_Inequality(c,null);
		if (bVar6) {
			if (c == null) goto LAB_02aa482c;
			x = UnityEngine_Collider.get_attachedRigidbody(c);
			bVar6 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar6) goto LAB_02aa4024;
			this = UnityEngine_Collider.get_attachedRigidbody(c);
			if (this == null) goto LAB_02aa482c;
			bVar6 = UnityEngine_Rigidbody.get_isKinematic(this);
			if (bVar6) goto LAB_02aa4024;
		}
		else {
		LAB_02aa4024:
			pIVar8 = SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar8 == null) goto LAB_02aa482c;
			if (*(int *)&pIVar8.namespaze < 0x28) {
				pUVar10 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar10,"BulletHole");
				if (pUVar10 == null) goto LAB_02aa482c;
				__this_00 =  UnityEngine_GameObject.get_transform(pUVar10);
				pSVar7 = __this_00;
				if ((fVar20 < fVar33) && (pSVar7 = SunsetCourt_GunFx_TypeInfo, *(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0)) {
					pSVar7 = func_0x02615088();
				}
				pUVar9 = SunsetCourt_GunFx.get_Root(pSVar7);
				if (__this_00 == null) goto LAB_02aa482c;
				UnityEngine_Transform.SetParent(__this_00,pUVar9,false);
				__this_01 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar10, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
				if (__this_01 == null) goto LAB_02aa482c;
				UnityEngine_MeshFilter.set_sharedMesh(__this_01, *(UnityEngine_Mesh_o **) &SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets[1].offset);
				__this_02 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar10, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
				if (__this_02 == null) goto LAB_02aa482c;
				UnityEngine_Renderer.set_sharedMaterial(__this_02,  SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets[1].interfaceType);
				UnityEngine_Renderer.set_shadowCastingMode(__this_02,0);
				UnityEngine_Renderer.set_receiveShadows(__this_02,false);
				pUVar9 = UnityEngine_GameObject.get_transform(pUVar10);
				pMVar5 = Method_System_Collections_Generic_List<Transform>_Add__;
				pIVar8 = SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets.interfaceType;
				if (pIVar8 == null) goto LAB_02aa482c;
				pcVar14 = pIVar8.name;
				*(int *)((long)&pIVar8.namespaze + 4) = *(int *)((long)&pIVar8.namespaze + 4) + 1;
				if (pcVar14 == (char *)0x0) goto LAB_02aa482c;
				uVar16 = *(uint *)&pIVar8.namespaze;
				if (uVar16 < *(uint *)(pcVar14 + 0x18)) {
					*(uint *)&pIVar8.namespaze = uVar16 + 1;
					*(UnityEngine_Transform_o **)(pcVar14 + (long)(int)uVar16 * 8 + 0x20) = pUVar9;
					func_0x02614f88(pcVar14 + (long)(int)uVar16 * 8 + 0x20,pUVar9);
				}
				else {
					System_Collections_Generic_List<__Canon>.AddWithResize(pIVar8,pUVar9, *(MethodInfo_35D41F4 **)(*(long *)(pMVar5 + 0x38) + 0x58));
				}
			}
			else {
				pUVar9 =  System_Collections_Generic_List<__Canon>.get_Item(pIVar8, SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets.offset, 0x0);
				SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets.offset = (SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets.offset + 1) % 0x28;
				bVar6 = UnityEngine_Object.op_Equality(pUVar9,null);
				if (bVar6) {
					pIVar8 = SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets.interfaceType;
					if (*(int *)&SunsetCourt_GunImpacts_<>c_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					__this_04 = *(System_Predicate_T__o **) &SunsetCourt_GunImpacts_<>c_TypeInfo.interfaceOffsets.offset;
					if (__this_04 == null) {
						object = SunsetCourt_GunImpacts_<>c_TypeInfo.interfaceOffsets.interfaceType;
						__this_04 = func_0x02615454(System_Predicate<Transform>_TypeInfo);
						System_Predicate<__Canon>.ctor(__this_04,object, (longlong)Method_SunsetCourt_GunImpacts_<>c_<Place>b__8_0__, 0x0);
						pSVar4 = SunsetCourt_GunImpacts_<>c_TypeInfo;
						*(System_Predicate_T__o **)&SunsetCourt_GunImpacts_<>c_TypeInfo.interfaceOffsets.offset = __this_04;
						func_0x02614f88(&pSVar4.interfaceOffsets.offset,__this_04);
					}
					if (pIVar8 != null) {
						if (__this_04 == null) {
							FUN_048b80b4(8,0,0);
						}
						iVar15 = *(int *)&pIVar8.namespaze;
						if (iVar15 < 1) {
							uVar18 = 0;
						}
						else {
							uVar18 = 0;
							do {
								pcVar14 = pIVar8.name;
								if (pcVar14 == (char *)0x0) goto LAB_036d55ec;
								if (*(uint *)(pcVar14 + 0x18) <= uVar18) goto LAB_036d55f0;
								if (__this_04 == null) goto LAB_036d55ec;
								uVar11 = (**(code **)(__this_04 + 0x18)) (*(undefined8 *)(__this_04 + 0x40), *(undefined8 *)(pcVar14 + uVar18 * 8 + 0x20), *(undefined8 *)(__this_04 + 0x28));
								iVar15 = *(int *)&pIVar8.namespaze;
							} while (((uVar11 & 1) == 0) && (uVar18 = uVar18 + 1, (long)uVar18 < (long)iVar15));
						}
						if (iVar15 <= (int)uVar18) {
							return;
						}
						uVar11 = uVar18 & 0xffffffff;
						while( true ) {
							uVar18 = (ulong)((int)uVar18 + 1);
							do {
								uVar16 = (uint)uVar11;
								if (iVar15 <= (int)uVar18) {
									System_Array.Clear(pIVar8.name,uVar16,iVar15 - uVar16);
									iVar15 = *(int *)((long)&pIVar8.namespaze + 4);
									*(uint *)&pIVar8.namespaze = uVar16;
									*(int *)((long)&pIVar8.namespaze + 4) = iVar15 + 1;
									return;
								}
								uVar18 = (ulong)(int)uVar18;
								do {
									pcVar14 = pIVar8.name;
									if (pcVar14 == (char *)0x0) goto LAB_036d55ec;
									if (*(uint *)(pcVar14 + 0x18) <= (uint)uVar18) goto LAB_036d55f0;
									if (__this_04 == null) goto LAB_036d55ec;
									uVar12 = (**(code **)(__this_04 + 0x18)) (*(undefined8 *)(__this_04 + 0x40), *(undefined8 *)(pcVar14 + uVar18 * 8 + 0x20), *(undefined8 *)(__this_04 + 0x28));
									iVar15 = *(int *)&pIVar8.namespaze;
								} while (((uVar12 & 1) != 0) && (uVar18 = uVar18 + 1, (long)uVar18 < (long)iVar15));
								uVar17 = (uint)uVar18;
							} while (iVar15 <= (int)uVar17);
							pcVar14 = pIVar8.name;
							if (pcVar14 == (char *)0x0) break;
							if ((*(uint *)(pcVar14 + 0x18) <= uVar17) || (*(uint *)(pcVar14 + 0x18) <= uVar16)) {
		LAB_036d55f0:
								ThrowIndexOutOfRangeException();
							}
							uVar11 = (ulong)(uVar16 + 1);
							*(undefined8 *)(pcVar14 + (long)(int)uVar16 * 8 + 0x20) = *(undefined8 *)(pcVar14 + (long)(int)uVar17 * 8 + 0x20);
							func_0x02614f88();
							iVar15 = *(int *)&pIVar8.namespaze;
						}
		LAB_036d55ec:
						ThrowNullReferenceException();
					}
					goto LAB_02aa482c;
				}
			}
			fVar20 = UnityEngine_Random.Range(0.05,0.075);
			if (pUVar9 == null) goto LAB_02aa482c;
			UVar34.z = fVar25 + fVar32 * 0.003;
			UVar34.y = fVar22 + fVar31 * 0.003;
			UVar34.x = fVar19 + fVar28 * 0.003;
			UnityEngine_Transform.set_position(pUVar9,UVar34);
			fVar33 = ABS(fVar31);
			UStack_90.z = -fVar32;
			pIVar13 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			lVar1 = 0x50;
			if (fVar33 <= 0.9) {
				lVar1 = 0x20;
			}
			lVar2 = 0x48;
			if (fVar33 <= 0.9) {
				lVar2 = 0x18;
			}
			lVar3 = 0x4c;
			if (fVar33 <= 0.9) {
				lVar3 = 0x1c;
			}
			UStack_9c.z = *(float *)((long)&pIVar13.interfaceType + lVar1);
			UStack_9c.x = *(float *)((long)&pIVar13.interfaceType + lVar2);
			UStack_9c.y = *(float *)((long)&pIVar13.interfaceType + lVar3);
			UStack_90.y = -fVar31;
			UStack_90.x = -fVar28;
			UVar35 = UnityEngine_Quaternion.Internal_LookRotation(&UStack_90,&UStack_9c);
			fVar29 = UVar35.w;
			fVar26 = UVar35.z;
			fVar23 = UVar35.y;
			fVar33 = UVar35.x;
			UStack_90.z = UnityEngine_Random.Range(0.0,360.0);
			UStack_90.x = 0.0;
			UStack_90.y = 0.0;
			UStack_90.z = UStack_90.z * 0.017453292;
			UVar35 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_90);
			fVar30 = UVar35.w;
			fVar27 = UVar35.z;
			fVar24 = UVar35.y;
			fVar21 = UVar35.x;
			UVar35.x = (fVar23 * fVar27 + fVar29 * fVar21 + fVar33 * fVar30) - fVar26 * fVar24;
			UVar35.y = (fVar26 * fVar21 + fVar29 * fVar24 + fVar23 * fVar30) - fVar33 * fVar27;
			UVar35.z = (fVar33 * fVar24 + fVar29 * fVar27 + fVar26 * fVar30) - fVar23 * fVar21;
			UVar35.w = ((fVar29 * fVar30 - fVar33 * fVar21) - fVar23 * fVar24) - fVar26 * fVar27;
			UnityEngine_Transform.set_rotation(pUVar9,UVar35);
			pIVar13 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			value.z = fVar20 * *(float *)((long)&pIVar13[1].interfaceType + 4);
			value.x = fVar20 * *(float *)&pIVar13.field_0xc;
			value.y = fVar20 * *(float *)&pIVar13[1].interfaceType;
			UnityEngine_Transform.set_localScale(pUVar9,value);
			pUVar10 = UnityEngine_Component.get_gameObject(pUVar9);
			if (pUVar10 == null) goto LAB_02aa482c;
			UnityEngine_GameObject.SetActive(pUVar10,true);
		}
		iVar15 = 7;
		value_00.y = fVar22 + fVar31 * 0.01;
		do {
			func_0x05c33a50(auStack_12c,0,0x90);
			value_00.x = fVar19 + fVar28 * 0.01;
			value_00.z = fVar25 + fVar32 * 0.01;
			UnityEngine_ParticleSystem_EmitParams.set_position(auStack_12c,value_00);
			fVar20 = UnityEngine_Random.Range(0.4,1.6);
			UVar34 = UnityEngine_Random.get_insideUnitSphere();
			value_01.x = fVar28 * fVar20 + UVar34.x * 0.45;
			value_01.y = fVar31 * fVar20 + UVar34.y * 0.45;
			value_01.z = fVar32 * fVar20 + UVar34.z * 0.45;
			UnityEngine_ParticleSystem_EmitParams.set_velocity(auStack_12c,value_01);
			fVar20 = UnityEngine_Random.Range(0.05,0.1);
			UnityEngine_ParticleSystem_EmitParams.set_startSize(auStack_12c,fVar20);
			fVar20 = UnityEngine_Random.Range(0.45,0.9);
			UnityEngine_ParticleSystem_EmitParams.set_startLifetime(auStack_12c,fVar20);
			fVar20 = UnityEngine_Random.Range(0.16,0.3);
			uVar18 = func_0x02793148(0x3f3851ec,0x3f30a3d7,0x3f23d70a,fVar20,0);
			UnityEngine_ParticleSystem_EmitParams.set_startColor(auStack_12c, (UnityEngine_Color32_o)(uVar18 & 0xffffffff));
			fVar20 = UnityEngine_Random.Range(0.0,360.0);
			UnityEngine_ParticleSystem_EmitParams.set_rotation(auStack_12c,fVar20);
			pIVar8 = SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets[2].interfaceType;
			if (pIVar8 == null) goto LAB_02aa482c;
			func_0x05c33a00(auStack_24c + 0x90,auStack_12c,0x90);
			UnityEngine_ParticleSystem.Emit(pIVar8, (auStack_24c + 0x90),1);
			iVar15 = iVar15 + -1;
		} while (iVar15 != 0);
		iVar15 = 5;
		while( true ) {
			func_0x05c33a50(auStack_12c,0,0x90);
			value_02.y = fVar22 + fVar31 * 0.004;
			value_02.x = fVar19 + fVar28 * 0.004;
			value_02.z = fVar25 + fVar32 * 0.004;
			UnityEngine_ParticleSystem_EmitParams.set_position(auStack_12c,value_02);
			fVar20 = UnityEngine_Random.Range(1.5,4.0);
			UVar34 = UnityEngine_Random.get_insideUnitSphere();
			value_03.x = fVar28 * fVar20 + UVar34.x * 1.6;
			value_03.y = fVar31 * fVar20 + UVar34.y * 1.6;
			value_03.z = fVar32 * fVar20 + UVar34.z * 1.6;
			UnityEngine_ParticleSystem_EmitParams.set_velocity(auStack_12c,value_03);
			fVar20 = UnityEngine_Random.Range(0.004,0.009);
			UnityEngine_ParticleSystem_EmitParams.set_startSize(auStack_12c,fVar20);
			fVar20 = UnityEngine_Random.Range(0.4,0.8);
			UnityEngine_ParticleSystem_EmitParams.set_startLifetime(auStack_12c,fVar20);
			uVar18 = func_0x02793148(0x3ee66666,0x3ed70a3d,0x3ec28f5c,0x3f800000,0);
			UnityEngine_ParticleSystem_EmitParams.set_startColor(auStack_12c, (UnityEngine_Color32_o)(uVar18 & 0xffffffff));
			__this_03 = *(UnityEngine_ParticleSystem_o **) &SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets[2].offset;
			if (__this_03 == null) break;
			func_0x05c33a00(auStack_24c,auStack_12c,0x90);
			UnityEngine_ParticleSystem.Emit(__this_03,auStack_24c,1);
			iVar15 = iVar15 + -1;
			if (iVar15 == 0) {
				return;
			}
		}
		LAB_02aa482c:
		ThrowNullReferenceException();
	}

	private static void Ensure()
	{
		uint uVar1;
		SunsetCourt_GunImpacts_c *pSVar2;
		bool bVar3;
		UnityEngine_Object_o *this;
		UnityEngine_Vector3_array *value;
		UnityEngine_Vector2_array *value_00;
		System_Int32_array *value_01;
		SunsetCourt_GunFx_c *method_00;
		UnityEngine_Texture_o *pUVar4;
		MethodInfo *pMVar5;
		UnityEngine_Material_o *pUVar6;
		UnityEngine_ParticleSystem_o *pUVar7;
		UnityEngine_Component_o *__this_00;
		System___Canon_o *__this_01;
		UnityEngine_Keyframe_array *keys;
		UnityEngine_AnimationCurve_o *__this_02;
		UnityEngine_Gradient_o *__this_03;
		UnityEngine_GradientColorKey_array *colorKeys;
		UnityEngine_GradientAlphaKey_array *alphaKeys;
		undefined8 uVar8;
		MethodInfo *in_x4;
		MethodInfo *method_01;
		MethodInfo *in_x5;
		Il2CppClass *pIVar9;
		UnityEngine_Mesh_o *pUVar10;
		UnityEngine_Vector2_o UVar11;
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_180;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_140;
		UnityEngine_GradientAlphaKey_o UStack_108;
		UnityEngine_GradientAlphaKey_o UStack_100;
		UnityEngine_GradientAlphaKey_o UStack_f8;
		UnityEngine_GradientColorKey_o UStack_f0;
		UnityEngine_GradientColorKey_o UStack_d8;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_c0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_a0;
		UnityEngine_Keyframe_o UStack_80;
		UnityEngine_Keyframe_o UStack_60;
		UnityEngine_ParticleSystem_ColorOverLifetimeModule_o UStack_40;
		UnityEngine_ParticleSystem_SizeOverLifetimeModule_o UStack_38;

		UStack_40.m_ParticleSystem = 0x0;
		UStack_38.m_ParticleSystem = 0x0;
		if (*(int *)&SunsetCourt_GunImpacts_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar9 = SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets[1].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pIVar9,null);
		if ((bVar3) && (bVar3 = UnityEngine_Object.op_Inequality( SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets[2].interfaceType, 0x0), bVar3)) {
			return;
		}
		this = func_0x02615454(UnityEngine_Mesh_TypeInfo);
		UnityEngine_Mesh.ctor(this);
		if (this != null) {
			UnityEngine_Object.set_name(this,"GunHoleQuad");
			pSVar2 = SunsetCourt_GunImpacts_TypeInfo;
			*(UnityEngine_Object_o **)&SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets[1].offset = this;
			func_0x02614f88(&pSVar2.interfaceOffsets[1].offset,this);
			pUVar10 = *(UnityEngine_Mesh_o **)&SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets[1].offset;
			value = func_0x02614ff8(UnityEngine_Vector3___TypeInfo,4);
			if (value != null) {
				uVar1 = (uint)value.Length;
				if (uVar1 != 0) {
					value[0].z = 0.0;
					value[0].x = -0.5;
					value[0].y = -0.5;
					if (uVar1 != 1) {
						value[1].z = 0.0;
						value[1].x = 0.5;
						value[1].y = -0.5;
						if (2 < uVar1) {
							value[2].z = 0.0;
							value[2].x = -0.5;
							value[2].y = 0.5;
							if (uVar1 != 3) {
								value[3].z = 0.0;
								value[3].x = 0.5;
								value[3].y = 0.5;
								if (pUVar10 != null) {
									UnityEngine_Mesh.set_vertices(pUVar10,value);
									pUVar10 = *(UnityEngine_Mesh_o **) &SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets[1].offset;
									value_00 =  func_0x02614ff8(UnityEngine_Vector2___TypeInfo,4);
									if (value_00 != null) {
										uVar1 = (uint)value_00.Length;
										if ((((uVar1 == 0) || (value_00[0].x = 0.0, value_00[0].y = 0.0, uVar1 == 1)) || (value_00[1].x = 1.0, value_00[1].y = 0.0, uVar1 < 3)) || (value_00[2].x = 0.0, value_00[2].y = 1.0, uVar1 == 3)) goto LAB_02aa5574;
										UVar11 = (UnityEngine_Vector2_o)NEON_fmov(0x3f800000,4);
										value_00[3] = UVar11;
										if (pUVar10 != null) {
											UnityEngine_Mesh.set_uv(pUVar10,value_00);
											pUVar10 = *(UnityEngine_Mesh_o **) &SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets[1].offset;
											value_01 = func_0x02614ff8(int___TypeInfo,6);
											if (value_01 == null) {
												uVar8 = func_0x02615498(&UNK_0118a677 /* constant table: int[] {1634890337, 1699151993, 1751336308, 1718960751} */);
											}
											else {
												if (value_01.Length * (ulong)*(uint *)&((value_01.obj).klass).field_0xfc < 0x19) {
													func_0x05c33a00(value_01.m_Items,_DAT_06081c68);
													if (pUVar10 != null) {
														UnityEngine_Mesh.set_triangles(pUVar10,value_01);
														pUVar10 = *(UnityEngine_Mesh_o **) &SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets[1].offset;
														if (pUVar10 != null) {
															UnityEngine_Mesh.RecalculateBounds(pUVar10);
															method_00 = SunsetCourt_GunFx_TypeInfo;
															if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
																method_00 = func_0x02615088();
															}
															pUVar4 =  SunsetCourt_GunFx.get_Hole(method_00);
															pIVar9 =  SunsetCourt_GunFx.Mat(pUVar4,false,true,0xbb3,in_x4);
															pSVar2 = SunsetCourt_GunImpacts_TypeInfo;
															SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets[1].interfaceType = pIVar9;
															pMVar5 =  func_0x02614f88(pSVar2.interfaceOffsets + 1,pIVar9);
															pUVar4 = SunsetCourt_GunFx.get_Mist(pMVar5);
															pUVar6 = SunsetCourt_GunFx.Mat(pUVar4,false,true,0xbbd,in_x4);
															method_01 = 0x0;
															pIVar9 =  SunsetCourt_GunPS.Make("GunDust",pUVar6,0x78,0.2,0, 0x0,in_x5);
															pSVar2 = SunsetCourt_GunImpacts_TypeInfo;
															SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets[2].interfaceType = pIVar9;
															pMVar5 =  func_0x02614f88(pSVar2.interfaceOffsets + 2,pIVar9);
															pUVar4 = SunsetCourt_GunFx.get_Drop(pMVar5);
															pUVar6 = SunsetCourt_GunFx.Mat(pUVar4,false,true,0xbbe,method_01);
															pUVar7 = SunsetCourt_GunPS.Make("GunChips",pUVar6,0x50,1.0,1, 0x0,in_x5);
															pSVar2 = SunsetCourt_GunImpacts_TypeInfo;
															*(UnityEngine_ParticleSystem_o **) &SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets[2].offset = pUVar7;
															func_0x02614f88(&pSVar2.interfaceOffsets[2].offset,pUVar7);
															__this_00 = *(UnityEngine_Component_o **) &SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets[2]. offset;
															if ((__this_00 != null) && (__this_01 = UnityEngine_Component.GetComponent<__Canon>(__this_00, 

																										Method_UnityEngine_Component_GetComponent<ParticleSystemRenderer>__), __this_01 != null)) {
																UnityEngine_ParticleSystemRenderer.set_lengthScale(__this_01,1.8);
																UnityEngine_ParticleSystemRenderer.set_velocityScale(__this_01,0.04);
																pIVar9 = SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets[2]. interfaceType;
																if (pIVar9 != null) {
																	UStack_38 = UnityEngine_ParticleSystem.get_sizeOverLifetime(pIVar9);
																	UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_enabled(&UStack_38,true);
																	keys =  func_0x02614ff8(UnityEngine_Keyframe___TypeInfo,2);
																	UStack_60.m_Time = 0.0;
																	UStack_60.m_Value = 0.0;
																	UStack_60.m_InTangent = 0.0;
																	UStack_60.m_OutTangent = 0.0;
																	UStack_60.m_OutWeight = 0.0;
																	UStack_60.m_WeightedMode = 0;
																	UStack_60.m_InWeight = 0.0;
																	UnityEngine_Keyframe.ctor(&UStack_60,0.0,0.5);
																	if (keys != null) {
																		if (*(int *)(keys + 0x18) != 0) {
																			*(float *)(keys + 0x38) = UStack_60.m_OutWeight;
																			*(undefined8 *)(keys + 0x28) = UStack_60._8_8_;
																			*(undefined8 *)(keys + 0x20) = UStack_60._0_8_;
																			*(undefined8 *)(keys + 0x30) = UStack_60._16_8_;
																			UStack_80.m_Time = 0.0;
																			UStack_80.m_Value = 0.0;
																			UStack_80.m_InTangent = 0.0;
																			UStack_80.m_OutTangent = 0.0;
																			UStack_80.m_OutWeight = 0.0;
																			UStack_80.m_WeightedMode = 0;
																			UStack_80.m_InWeight = 0.0;
																			UnityEngine_Keyframe.ctor(&UStack_80,1.0,1.6);
																			if ((*(uint *)(keys + 0x18) & 0xfffffffe) != 0) {
																				*(float *)(keys + 0x54) = UStack_80.m_OutWeight;
																				*(undefined8 *)(keys + 0x4c) = UStack_80._16_8_;
																				*(undefined8 *)(keys + 0x44) = UStack_80._8_8_;
																				*(undefined8 *)(keys + 0x3c) = UStack_80._0_8_;
																				__this_02 =  func_0x02615454(UnityEngine_AnimationCurve_TypeInfo);
																				UnityEngine_AnimationCurve.ctor(__this_02,keys);
																				UStack_a0.m_CurveMin = 0x0;
																				UStack_a0.m_Mode = 0;
																				UStack_a0.m_CurveMultiplier = 0.0;
																				UStack_a0.m_ConstantMin = 0.0;
																				UStack_a0.m_ConstantMax = 0.0;
																				UStack_a0.m_CurveMax = 0x0;
																				UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_a0,1.0,__this_02);
																				UStack_c0.m_CurveMin = UStack_a0.m_CurveMin;
																				UStack_c0.m_Mode = UStack_a0.m_Mode;
																				UStack_c0.m_CurveMultiplier = UStack_a0.m_CurveMultiplier;
																				UStack_c0.m_ConstantMin = UStack_a0.m_ConstantMin;
																				UStack_c0.m_ConstantMax = UStack_a0.m_ConstantMax;
																				UStack_c0.m_CurveMax = UStack_a0.m_CurveMax;
																				UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_size(&UStack_38,&UStack_c0);
																				pIVar9 = SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets[2]. interfaceType;
																				if (pIVar9 != null) {
																					UStack_40 = UnityEngine_ParticleSystem.get_colorOverLifetime(pIVar9);
																					UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_enabled(&UStack_40,true);
																					__this_03 =  func_0x02615454(UnityEngine_Gradient_TypeInfo);
																					UnityEngine_Gradient.ctor(__this_03);
																					colorKeys =  func_0x02614ff8(UnityEngine_GradientColorKey___TypeInfo,2);
																					UStack_d8.color.r = 0.0;
																					UStack_d8.color.g = 0.0;
																					UStack_d8.color.b = 0.0;
																					UStack_d8.color.a = 0.0;
																					UStack_d8.time = 0.0;
																					col.b = 1.0;
																					col.a = 1.0;
																					col.r = 1.0;
																					col.g = 1.0;
																					UnityEngine_GradientColorKey.ctor(&UStack_d8,col,0.0);
																					if (colorKeys != null)
																					{
																						if (*(int *)(colorKeys + 0x18) != 0) {
																							*(undefined8 *)(colorKeys + 0x28) = UStack_d8.color._8_8_;
																							*(undefined8 *)(colorKeys + 0x20) = UStack_d8.color._0_8_;
																							*(float *)(colorKeys + 0x30) = UStack_d8.time;
																							UStack_f0.color.r = 0.0;
																							UStack_f0.color.g = 0.0;
																							UStack_f0.color.b = 0.0;
																							UStack_f0.color.a = 0.0;
																							UStack_f0.time = 0.0;
																							col_00.b = 1.0;
																							col_00.a = 1.0;
																							col_00.r = 1.0;
																							col_00.g = 1.0;
																							UnityEngine_GradientColorKey.ctor(&UStack_f0,col_00,1.0);
																							if ((*(uint *)(colorKeys + 0x18) & 0xfffffffe) != 0) {
																								*(float *)(colorKeys + 0x44) = UStack_f0.time;
																								*(undefined8 *)(colorKeys + 0x3c) = UStack_f0.color._8_8_;
																								*(undefined8 *)(colorKeys + 0x34) = UStack_f0.color._0_8_;
																								alphaKeys =  func_0x02614ff8(UnityEngine_GradientAlphaKey___TypeInfo,3);
																								UStack_f8.alpha = 0.0;
																								UStack_f8.time = 0.0;
																								UnityEngine_GradientAlphaKey.ctor(&UStack_f8,0.0,0.0);
																								if (alphaKeys == null) goto LAB_02aa5578;
																								if (*(int *)(alphaKeys + 0x18) != 0) {
																									* (alphaKeys + 0x20) = UStack_f8;
																									UStack_100.alpha = 0.0;
																									UStack_100.time = 0.0;
																									UnityEngine_GradientAlphaKey.ctor(&UStack_100,1.0,0.15);
																									if ((*(uint *)(alphaKeys + 0x18) & 0xfffffffe) != 0)
																									{
																										* (alphaKeys + 0x28) = UStack_100;
																										UStack_108.alpha = 0.0;
																										UStack_108.time = 0.0;
																										UnityEngine_GradientAlphaKey.ctor(&UStack_108,0.0,1.0);
																										if (2 < *(uint *)(alphaKeys + 0x18)) {
																											* (alphaKeys + 0x30) = UStack_108;
																											if (__this_03 != null)
																											{
																												UnityEngine_Gradient.SetKeys(__this_03,colorKeys,alphaKeys);

																										UnityEngine_ParticleSystem_MinMaxGradient.op_Implicit(&UStack_140,__this_03);
																										UStack_180.m_GradientMin = UStack_140.m_GradientMin;
																										UStack_180.m_Mode = UStack_140.m_Mode;
																										UStack_180._4_4_ = UStack_140._4_4_;
																										UStack_180.m_ColorMin.r = UStack_140.m_ColorMin.r;
																										UStack_180.m_ColorMin.g = UStack_140.m_ColorMin.g;
																										UStack_180.m_GradientMax = UStack_140.m_GradientMax;
																										UStack_180.m_ColorMax.r = UStack_140.m_ColorMax.r;
																										UStack_180.m_ColorMax.g = UStack_140.m_ColorMax.g;
																										UStack_180.m_ColorMin.b = UStack_140.m_ColorMin.b;
																										UStack_180.m_ColorMin.a = UStack_140.m_ColorMin.a;
																										UStack_180.m_ColorMax.b = UStack_140.m_ColorMax.b;
																										UStack_180.m_ColorMax.a = UStack_140.m_ColorMax.a;
																										UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_color(&UStack_40,&UStack_180);
																										return;
																										}
																										goto LAB_02aa5578;
																										}
																									}
																								}
																							}
																						}
																						goto LAB_02aa5574;
																					}
																				}
																				goto LAB_02aa5578;
																			}
																		}
																		goto LAB_02aa5574;
																	}
																}
															}
														}
													}
													goto LAB_02aa5578;
												}
												uVar8 = func_0x02615494(&UNK_011247a7 /* constant table: int[] {1818585446, 1634230116, 1701602414, 1851867904} */,&UNK_0111ef14 /* constant table: int[] {1818585414, 1869488228, 1634476148, 543516530} */);
											}
											FUN_02615078(uVar8,0);
										}
									}
								}
								goto LAB_02aa5578;
							}
						}
					}
				}
		LAB_02aa5574:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_02aa5578:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		Il2CppClass *this;

		this = func_0x02615454(System_Collections_Generic_List<Transform>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(this, Method_System_Collections_Generic_List<Transform>__ctor__);
		SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets.interfaceType = this;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_GunImpacts_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}
}

