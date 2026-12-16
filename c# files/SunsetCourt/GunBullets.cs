// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public static class GunBullets // TypeDefIndex: 2142
{
	// Fields
	private const float Range = 300;
	private static VRPlayerRig rig; // 0x0

	// Methods

	public static void Fire(Vector3 o, Vector3 d, BlasterSpec spec, CourtworkAvatar shooter, bool tracer)
	{
		UnityEngine_Vector3_o pos;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o n;
		undefined8 uVar1;
		undefined8 uVar2;
		float fVar3;
		float fVar4;
		bool bVar5;
		bool bVar6;
		SunsetCourt_GunFx_c *method_00;
		UnityEngine_AudioClip_o *clip;
		MethodInfo *method_01;
		UnityEngine_Collider_o *c;
		SunsetCourt_GunTracer_c *method_02;
		SunsetCourt_CourtworkAvatar_o *extraout_x1;
		SunsetCourt_CourtworkAvatar_o *extraout_x1_00;
		SunsetCourt_CourtworkAvatar_o *pSVar7;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_06;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float max;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o from;
		UnityEngine_Vector3_o at;
		UnityEngine_Vector3_o dir;
		UnityEngine_Vector3_o normal;
		UnityEngine_Vector3_o to;
		SunsetCourt_GunWounds_Hit_o SStack_1a0;
		SunsetCourt_GunWounds_Hit_o SStack_170;
		UnityEngine_RaycastHit_o UStack_140;
		SunsetCourt_GunWounds_Hit_o SStack_110;
		SunsetCourt_GunWounds_Hit_o SStack_e0;
		UnityEngine_RaycastHit_o UStack_b0;

		fVar14 = d.z;
		fVar13 = d.y;
		fVar12 = d.x;
		pSVar7 = shooter;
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
		SStack_e0.point.x = 0.0;
		SStack_e0.point.y = 0.0;
		SStack_e0.avatar = 0x0;
		SStack_e0.normal.y = 0.0;
		SStack_e0.normal.z = 0.0;
		SStack_e0.point.z = 0.0;
		SStack_e0.normal.x = 0.0;
		SStack_e0.anchor = 0x0;
		SStack_e0.dist = 0.0;
		SStack_e0._36_4_ = 0;
		UStack_b0.m_Point.z = 0.0;
		UStack_b0.m_Normal.x = 0.0;
		UStack_b0.m_Point.x = 0.0;
		UStack_b0.m_Point.y = 0.0;
		UStack_b0.m_FaceID = 0;
		UStack_b0.m_Distance = 0.0;
		UStack_b0.m_Normal.y = 0.0;
		UStack_b0.m_Normal.z = 0.0;
		UStack_b0.m_Collider.m_rawData = 0;
		UStack_b0.m_UV.x = 0.0;
		UStack_b0.m_UV.y = 0.0;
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
			pSVar7 = extraout_x1_00;
		}
		bVar5 = SunsetCourt_GunBlood.World(o,d,300.0,&UStack_b0,pSVar7);
		max = UStack_b0.m_Distance;
		if (!bVar5) {
			max = 300.0;
		}
		if (*(int *)&SunsetCourt_GunWounds_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar6 = SunsetCourt_GunWounds.Trace(o,d,max,shooter,&SStack_e0,null);
		pSVar7 = SStack_e0.avatar;
		if (bVar6) {
			SStack_170.point.y = SStack_e0.point.y;
			SStack_170.point.x = SStack_e0.point.x;
			SStack_170.normal.x = SStack_e0.normal.x;
			SStack_170.point.z = SStack_e0.point.z;
			SStack_170.avatar = SStack_e0.avatar;
			SStack_170.normal.y = SStack_e0.normal.y;
			SStack_170.normal.z = SStack_e0.normal.z;
			SStack_170.anchor = SStack_e0.anchor;
			SStack_170.dist = SStack_e0.dist;
			SStack_170._36_4_ = SStack_e0._36_4_;
			SunsetCourt_GunWounds.Wound(&SStack_170,d,spec.wound,false);
			method_00 = SunsetCourt_GunFx_TypeInfo;
			if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			clip = SunsetCourt_GunFx.get_Thud(method_00);
			pos.y = SStack_e0.point.y;
			pos.x = SStack_e0.point.x;
			pos.z = SStack_e0.point.z;
			fVar8 = UnityEngine_Random.Range(0.9,1.1);
			SunsetCourt_GunFx.PlayAt(clip,pos,0.9,fVar8,60.0,method_03);
			SunsetCourt_GunBullets.Feel(pSVar7,1.0,0.22,method_04);
			origin.x = fVar12 * 0.8 + SStack_e0.point.x;
			origin.y = fVar13 * 0.8 + SStack_e0.point.y;
			dir.x = -fVar12;
			origin.z = fVar14 * 0.8 + SStack_e0.point.z;
			dir.y = -fVar13;
			dir.z = -fVar14;
			bVar6 = SunsetCourt_GunWounds.Trace(origin,dir,0.788,0x0,&SStack_110,pSVar7);
			if ((bVar6) && (fVar8 = SStack_110.point.x - SStack_e0.point.x, fVar10 = SStack_110.point.y - SStack_e0.point.y, 0.00062500004 < fVar8 * fVar8 + fVar10 * fVar10 + (SStack_110.point.z - SStack_e0.point.z) * (SStack_110.point.z - SStack_e0.point.z))) {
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
				SunsetCourt_GunWounds.Wound(&SStack_1a0,d,spec.wound * 1.8,true);
				from.x = fVar12 * 0.02 + SStack_110.point.x;
				from.y = fVar13 * 0.02 + SStack_110.point.y;
				from.z = fVar14 * 0.02 + SStack_110.point.z;
				bVar6 = SunsetCourt_GunBlood.World(from,d,3.5,&UStack_140,method_05);
				uVar1 = UStack_140.m_Point._0_8_;
				if (bVar6) {
					fVar11 = UStack_140.m_Distance / 3.5;
					fVar8 = UStack_140.m_Point.z;
					fVar10 = UStack_140.m_Normal.x;
					fVar3 = UStack_140.m_Normal.y;
					fVar4 = UStack_140.m_Normal.z;
					fVar9 = 0.0;
					if ((0.0 <= fVar11) && (fVar9 = fVar11, 1.0 < fVar11)) {
						fVar9 = 1.0;
					}
					fVar11 = UnityEngine_Random.Range(0.8,1.2);
					uVar2 = UStack_140.m_Point._0_8_;
					at.z = fVar8;
					UStack_140.m_Point.x = (float)uVar1;
					UStack_140.m_Point.y = SUB84(uVar1,4);
					at.x = UStack_140.m_Point.x;
					at.y = UStack_140.m_Point.y;
					normal.y = fVar3;
					normal.x = fVar10;
					normal.z = fVar4;
					UStack_140.m_Point._0_8_ = uVar2;
					SunsetCourt_GunBlood.Splat(at,normal,fVar11 * (fVar9 * 0.5 + 0.3),0.06,method_01);
				}
			}
		}
		if (bVar5) {
			p.z = UStack_b0.m_Point.z;
			p.x = UStack_b0.m_Point.x;
			p.y = UStack_b0.m_Point.y;
			n.y = UStack_b0.m_Normal.y;
			n.z = UStack_b0.m_Normal.z;
			n.x = UStack_b0.m_Normal.x;
			c = UnityEngine_RaycastHit.get_collider(&UStack_b0);
			method_06 = extraout_x1_01;
			if (*(int *)&SunsetCourt_GunImpacts_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_GunImpacts_TypeInfo);
				method_06 = extraout_x1_02;
			}
			SunsetCourt_GunImpacts.Place(p,n,c,method_06);
		}
		if (tracer) {
			method_02 = SunsetCourt_GunTracer_TypeInfo;
			if (*(int *)&SunsetCourt_GunTracer_TypeInfo.field_0xdc == 0) {
				method_02 = func_0x02615088();
			}
			to.y = o.y + fVar13 * max;
			to.x = o.x + fVar12 * max;
			to.z = o.z + fVar14 * max;
			SunsetCourt_GunTracer.Show(o,to,method_02);
		}
		return;
	}

	private static void Feel(CourtworkAvatar who, float amp, float dur)
	{
		bool bVar1;
		UnityEngine_Object_o *pUVar2;
		SunsetCourt_VRHand_o *this;
		long lVar3;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar4;
		float amplitude;

		pIVar4 = SunsetCourt_GunBullets_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pIVar4,null);
		if (bVar1) {
			pIVar4 =  UnityEngine_Object.FindAnyObjectByType<__Canon>( Method_UnityEngine_Object_FindAnyObjectByType<VRPlayerRig>__);
			SunsetCourt_GunBullets_TypeInfo.interfaceOffsets.interfaceType = pIVar4;
			func_0x02614f88(SunsetCourt_GunBullets_TypeInfo.interfaceOffsets,pIVar4);
		}
		bVar1 = UnityEngine_Object.op_Equality( SunsetCourt_GunBullets_TypeInfo.interfaceOffsets.interfaceType, 0x0);
		if ((bVar1) || (bVar1 = UnityEngine_Object.op_Equality(who,null), bVar1)) {
			return;
		}
		if (who != null) {
			pUVar2 =  UnityEngine_Component.GetComponent<__Canon>(who,  Method_UnityEngine_Component_GetComponent<VRPlayerRig>__);
			bVar1 = UnityEngine_Object.op_Inequality(pUVar2, SunsetCourt_GunBullets_TypeInfo.interfaceOffsets.interfaceType);
			if (bVar1) {
				return;
			}
			pIVar4 = SunsetCourt_GunBullets_TypeInfo.interfaceOffsets.interfaceType;
			if ((pIVar4 != null) && (this = *(SunsetCourt_VRHand_o **)&pIVar4.field_0x108, this != null)) {
				SunsetCourt_VRHand.Haptic(this,amp,dur);
				pIVar4 = SunsetCourt_GunBullets_TypeInfo.interfaceOffsets.interfaceType;
				if ((pIVar4 != null) && (lVar3 = *(long *)&pIVar4.field_0x110, lVar3 != 0)) {
					pUVar2 = *(UnityEngine_Object_o **)(lVar3 + 0x50);
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
					if (!bVar1) {
						return;
					}
					if ((*(char *)(*(long *)(lVar3 + 0x50) + 0x1a8) != '\0') && (bVar1 = UnityEngine_XR_InputDevice.get_isValid(&stack0xffffffffffffffd0), bVar1)) {
						amplitude = 0.0;
						if ((0.0 <= amp) && (amplitude = amp, 1.0 < amp)) {
							amplitude = 1.0;
						}
						UnityEngine_XR_InputDevice.SendHapticImpulse(&stack0xffffffffffffffd0,0,amplitude,dur);
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}
}

