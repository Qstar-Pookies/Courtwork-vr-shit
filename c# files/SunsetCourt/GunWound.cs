// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public sealed class GunWound : MonoBehaviour // TypeDefIndex: 2162
{
	// Fields
	private const float BleedEnd = 4.2;
	private const float Hole = 0.0105;
	private const float Lip = 0.0026;
	private float size; // 0x20
	private bool exitWound; // 0x24
	[CompilerGenerated]
	private CourtworkAvatar <Who>k__BackingField; // 0x28
	private Transform anchor; // 0x30
	private Vector3 lp; // 0x38
	private Quaternion lr; // 0x44
	private Vector3 n; // 0x54
	private Vector3 down; // 0x60
	private float age; // 0x6C
	private float pulse; // 0x70
	private float drip; // 0x74
	private Transform lipT; // 0x78
	private Transform diskT; // 0x80
	private MeshRenderer halo; // 0x88
	private MeshRenderer[] runR; // 0x90
	private Mesh[] runM; // 0x98
	private Vector3[][] runP; // 0xA0
	private Vector3[][] runW; // 0xA8
	private float[] runLen; // 0xB0
	private ParticleSystem blood; // 0xB8
	private ParticleSystem stain; // 0xC0
	private MaterialPropertyBlock haloBlock; // 0xC8
	private static Material haloMat; // 0x0
	private static Material runMat; // 0x8
	private static Material lipMat; // 0x10
	private static Material diskMat; // 0x18
	private static Material dropMat; // 0x20
	private static Material stainMat; // 0x28
	private static Material mistMat; // 0x30
	private static Mesh lipMesh; // 0x38
	private static Mesh diskMesh; // 0x40
	private static readonly int BaseColor; // 0x48

	// Properties
	public CourtworkAvatar Who { get; set; }

	// Methods

	[CompilerGenerated]
	public CourtworkAvatar get_Who()
	{
		return this._Who_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Who(CourtworkAvatar value)
	{
		SunsetCourt_CourtworkAvatar_o **ppSVar1;

		ppSVar1 = &this._Who_k__BackingField;
		*ppSVar1 = value;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)ppSVar1 >> 0xc & 0x3f), ((ulong)ppSVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	public void Init(GunWounds.Hit h, Vector3 shotDir, float size = 1, bool exit = False)
	{
		UnityEngine_Vector3_o *pUVar1;
		int iVar2;
		int item;
		undefined1 auVar3 [16];
		Il2CppClass *pIVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined1 auVar7 [16];
		undefined4 uVar8;
		undefined4 uVar9;
		undefined1 auVar10 [16];
		undefined1 auVar11 [16];
		UnityEngine_Mathf_c *pUVar12;
		UnityEngine_Vector3_c *pUVar13;
		bool bVar14;
		SunsetCourt_GunWound_c *method_00;
		SunsetCourt_GunWounds_c *method_01;
		UnityEngine_Vector3_array *value;
		UnityEngine_Vector2_array *value_00;
		System_Collections_Generic_List_int__o *__this_00;
		UnityEngine_Object_o *pUVar15;
		UnityEngine_MeshRenderer_o *pUVar16;
		UnityEngine_MaterialPropertyBlock_o *__this_01;
		UnityEngine_ParticleSystem_o *pUVar17;
		System___Canon_o *__this_02;
		SunsetCourt_GunWound_o *__this_03;
		ulong uVar18;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *pMVar19;
		UnityEngine_Mesh_o *m;
		MethodInfo *in_x4;
		MethodInfo *in_x5;
		char cVar20;
		Il2CppRuntimeInterfaceOffsetPair *pIVar21;
		System_Int32_array *pSVar22;
		int iVar23;
		UnityEngine_Transform_o *pUVar24;
		float *pfVar25;
		float *pfVar26;
		UnityEngine_Transform_o **ppUVar27;
		UnityEngine_Transform_o **ppUVar28;
		UnityEngine_ParticleSystem_o **ppUVar29;
		uint uVar30;
		UnityEngine_ParticleSystem_o **ppUVar31;
		uint uVar32;
		float *pfVar33;
		float *pfVar34;
		long lVar35;
		int iVar36;
		long lVar37;
		int iVar38;
		long lVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		undefined4 extraout_var;
		undefined4 extraout_var_00;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		undefined4 uVar47;
		float fVar48;
		float fVar49;
		undefined4 uVar50;
		undefined4 uVar51;
		undefined4 uVar52;
		undefined4 uVar53;
		undefined4 uVar54;
		undefined4 uVar55;
		undefined4 uVar56;
		undefined4 uVar57;
		undefined4 uVar58;
		float fVar59;
		float fVar60;
		undefined4 uVar61;
		float fVar64;
		undefined4 uVar65;
		undefined1 auVar62 [16];
		undefined1 auVar63 [16];
		undefined1 auVar66 [16];
		undefined1 auVar67 [16];
		float fVar68;
		undefined8 uVar69;
		undefined4 uVar70;
		float fVar71;
		undefined4 uVar72;
		undefined4 uVar73;
		undefined4 uVar74;
		float fVar75;
		Il2CppClass *pIVar76;
		UnityEngine_Vector3_o UVar77;
		UnityEngine_Vector3_o UVar78;
		UnityEngine_Vector3_o UVar79;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o UVar80;
		UnityEngine_Vector3_o point;
		undefined1 auStack_2b0 [152];
		UnityEngine_AnimationCurve_o *pUStack_218;
		UnityEngine_AnimationCurve_o *pUStack_210;
		float fStack_208;
		float fStack_204;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_200;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_1e0;
		undefined1 auStack_1c0 [12];
		undefined4 uStack_1b4;
		UnityEngine_AnimationCurve_o *pUStack_1b0;
		float fStack_1a8;
		float fStack_1a4;
		Il2CppClass *pIStack_1a0;
		UnityEngine_AnimationCurve_o *pUStack_198;
		UnityEngine_AnimationCurve_o *pUStack_190;
		float fStack_188;
		float fStack_184;
		undefined1 auStack_180 [12];
		float fStack_174;
		UnityEngine_AnimationCurve_o *pUStack_170;
		float fStack_168;
		float fStack_164;
		undefined1 auStack_160 [144];
		UnityEngine_Vector3_o UStack_d0;
		UnityEngine_Vector3_o UStack_c0;
		UnityEngine_ParticleSystem_SubEmittersModule_o UStack_b0;
		UnityEngine_ParticleSystem_CollisionModule_o UStack_a8;

		UStack_a8.m_ParticleSystem = 0x0;
		UStack_b0.m_ParticleSystem = 0x0;
		UStack_c0.z = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		UStack_d0.z = 0.0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		func_0x05c33a50(auStack_160,0,0x90);
		this.size = size;
		this.exitWound = exit;
		this._Who_k__BackingField = h.avatar;
		func_0x02614f88();
		ppUVar27 = &h.anchor;
		pUVar24 = *ppUVar27;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar14 = UnityEngine_Object.op_Inequality(pUVar24,null);
		if (!bVar14) {
			if (h.avatar == null) goto LAB_02abc42c;
			ppUVar27 = &h.avatar.model;
		}
		ppUVar28 = &this.anchor;
		*ppUVar28 = *ppUVar27;
		func_0x02614f88(ppUVar28);
		fVar68 = (h.normal).x;
		uVar70 = (h.normal).y;
		uVar73 = (h.normal).z;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pUVar13 = UnityEngine_Vector3_TypeInfo;
		fVar68 = SQRT(fVar68 * fVar68 + (float)uVar70 * (float)uVar70 + (float)uVar73 * (float)uVar73);
		if (fVar68 <= 1e-05) {
			pIVar76 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
			fVar68 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
		}
		else {
			uVar47 = (h.normal).x;
			uVar54 = (h.normal).y;
			pIVar76 = CONCAT44((float)uVar54 / fVar68,(float)uVar47 / fVar68);
			fVar68 = (h.normal).z / fVar68;
		}
		fVar46 = SUB84(pIVar76,0);
		fVar41 = (float)((ulong)pIVar76 >> 0x20);
		*(Il2CppClass **)&this.n = pIVar76;
		(this.n).z = fVar68;
		pIVar21 = pUVar13.interfaceOffsets;
		uVar69 = *(undefined8 *)&pIVar21[1].offset;
		fVar71 = *(float *)&pIVar21[2].interfaceType;
		fVar40 = fVar68 * fVar68 + fVar46 * fVar46 + fVar41 * fVar41;
		fVar43 = *(float *)&UnityEngine_Mathf_TypeInfo.interfaceOffsets.interfaceType;
		if (fVar43 <= fVar40) {
			fVar60 = (float)((ulong)uVar69 >> 0x20);
			fVar48 = (fVar68 * fVar71 + fVar46 * (float)uVar69 + fVar41 * fVar60) / fVar40;
			uVar69 = CONCAT44(fVar60 - fVar41 * fVar48,(float)uVar69 - fVar46 * fVar48);
			fVar71 = fVar71 - fVar68 * fVar48;
		}
		fVar48 = (float)((ulong)uVar69 >> 0x20);
		if ((float)uVar69 * (float)uVar69 + fVar48 * fVar48 + fVar71 * fVar71 < 0.05) {
			uVar69 = *(undefined8 *)&pIVar21[4].offset;
			fVar71 = *(float *)&pIVar21[5].interfaceType;
			if (fVar43 <= fVar40) {
				fVar43 = (float)((ulong)uVar69 >> 0x20);
				fVar40 = (fVar68 * fVar71 + fVar46 * (float)uVar69 + fVar41 * fVar43) / fVar40;
				uVar69 = CONCAT44(fVar43 - fVar41 * fVar40,(float)uVar69 - fVar46 * fVar40);
				fVar71 = fVar71 - fVar68 * fVar40;
			}
		}
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar43 = (float)uVar69;
		fVar46 = (float)((ulong)uVar69 >> 0x20);
		fVar40 = SQRT(fVar43 * fVar43 + fVar46 * fVar46 + fVar71 * fVar71);
		if (fVar40 <= 1e-05) {
			pIVar4 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
			fVar41 = SUB84(pIVar4,0);
			fVar48 = (float)((ulong)pIVar4 >> 0x20);
			auStack_1c0._8_4_ = UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
		}
		else {
			auStack_1c0._8_4_ = fVar71 / fVar40;
			fVar41 = fVar43 / fVar40;
			fVar48 = fVar46 / fVar40;
		}
		pMVar19 = 0x0;
		auStack_1c0._4_4_ = fVar48;
		auStack_1c0._0_4_ = fVar41;
		auStack_180._0_8_ = pIVar76;
		auStack_180._8_4_ = fVar68;
		rotation = UnityEngine_Quaternion.Internal_LookRotation(auStack_180,auStack_1c0);
		fVar60 = rotation.w;
		fVar48 = rotation.z;
		fVar41 = rotation.y;
		fVar68 = rotation.x;
		pUVar24 = UnityEngine_Component.get_transform(this);
		if (pUVar24 != null) {
			UnityEngine_Transform.SetPositionAndRotation(pUVar24,h.point,rotation);
			if (*ppUVar28 != null) {
				UVar77 = UnityEngine_Transform.InverseTransformPoint(*ppUVar28,h.point);
				pUVar24 = this.anchor;
				(this.lp).x = UVar77.x;
				(this.lp).y = UVar77.y;
				(this.lp).z = UVar77.z;
				if (pUVar24 != null) {
					UVar80 = UnityEngine_Transform.get_rotation(pUVar24);
					fStack_174 = UVar80.w;
					auStack_180._8_4_ = UVar80.z;
					auStack_180._0_8_ = UVar80._0_8_;
					UVar80 = UnityEngine_Quaternion.Internal_Inverse(auStack_180);
					pUVar13 = UnityEngine_Vector3_TypeInfo;
					pUVar12 = UnityEngine_Mathf_TypeInfo;
					fVar59 = UVar80.w;
					fVar44 = UVar80.y;
					fVar75 = UVar80.x;
					auVar66._4_4_ = fVar60;
					auVar66._0_4_ = fVar60;
					auVar66._8_4_ = fVar60;
					auVar66._12_4_ = fVar60;
					auVar62._4_4_ = fVar60;
					auVar62._0_4_ = fVar68;
					auVar62._8_4_ = extraout_var;
					auVar62._12_4_ = extraout_var_00;
					auVar66 = NEON_ext(auVar66,auVar62,4,1);
					auVar10._4_4_ = fVar60;
					auVar10._0_4_ = fVar68;
					auVar10._8_4_ = fVar48;
					auVar10._12_4_ = extraout_var_00;
					auVar11._4_4_ = fVar60;
					auVar11._0_4_ = fVar68;
					auVar11._8_4_ = fVar48;
					auVar11._12_4_ = extraout_var_00;
					auVar62 = NEON_ext(auVar10,auVar11,4,1);
					fVar64 = auVar62._4_4_;
					uVar69 = UVar80._4_8_;
					auVar63._8_4_ = fVar75;
					auVar63._0_8_ = uVar69;
					auVar63._12_4_ = fVar44;
					auVar67._8_4_ = fVar75;
					auVar67._0_8_ = uVar69;
					auVar67._12_4_ = fVar44;
					auVar63 = NEON_ext(auVar63,auVar67,0xc,1);
					auVar3._8_4_ = fVar75;
					auVar3._0_8_ = uVar69;
					auVar3._12_4_ = fVar44;
					auVar63 = NEON_ext(auVar63,auVar3,8,1);
					auVar7._4_4_ = fVar41;
					auVar7._0_4_ = fVar64;
					auVar7._8_4_ = fVar64;
					auVar7._12_4_ = auVar62._12_4_;
					auVar67 = NEON_rev64(auVar7,4);
					fVar45 = (this.n).x;
					fVar42 = (this.n).y;
					fVar49 = (this.n).z;
					(this.lr).z = (fVar48 * fVar59 + auVar66._8_4_ * UVar80.z + fVar41 * fVar75) - auVar67._8_4_ * auVar63._8_4_;
					(this.lr).w = ((fVar60 * fVar59 - auVar66._12_4_ * fVar75) - fVar41 * fVar44) - auVar67._12_4_ * auVar63._12_4_;
					(this.lr).x = (fVar68 * fVar59 + auVar66._0_4_ * fVar75 + fVar64 * fVar44) - auVar67._0_4_ * auVar63._0_4_;
					(this.lr).y = (fVar60 * fVar44 + fVar41 * fVar59 + auVar62._12_4_ * UVar80.z) - auVar67._4_4_ * auVar63._4_4_;
					fVar68 = fVar49 * fVar49 + fVar45 * fVar45 + fVar42 * fVar42;
					pIVar21 = pUVar13.interfaceOffsets;
					fVar41 = *(float *)((long)&pIVar21[2].interfaceType + 4);
					fVar64 = (float)pIVar21[2].offset;
					fVar75 = *(float *)&pIVar21[2].field_0xc;
					if (*(float *)&pUVar12.interfaceOffsets.interfaceType <= fVar68) {
						fVar68 = (fVar75 * fVar49 + fVar41 * fVar45 + fVar64 * fVar42) / fVar68;
						fVar41 = fVar41 - fVar45 * fVar68;
						fVar64 = fVar64 - fVar42 * fVar68;
						fVar75 = fVar75 - fVar49 * fVar68;
					}
					uVar18 = (ulong)(uint)fVar41;
					(this.down).x = fVar41;
					(this.down).y = fVar64;
					(this.down).z = fVar75;
					cVar20 = cRam000000000639d598;
					if (fVar41 * fVar41 + fVar64 * fVar64 + fVar75 * fVar75 < 0.04) {
						if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						cVar20 = cRam000000000639d598;
						if (fVar40 <= 1e-05) {
							pIVar76 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
							fVar43 = SUB84(pIVar76,0);
							fVar46 = (float)((ulong)pIVar76 >> 0x20);
							fVar71 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
						}
						else {
							fVar43 = fVar43 / fVar40;
							fVar46 = fVar46 / fVar40;
							fVar71 = fVar71 / fVar40;
						}
						fVar64 = -fVar46;
						uVar18 = CONCAT44(fVar64,-fVar43);
						fVar75 = -fVar71;
						(this.down).x = -fVar43;
						(this.down).y = fVar64;
						(this.down).z = fVar75;
					}
					fVar68 = (float)uVar18;
					if (cVar20 == '\0') {
						func_0x02614fd4(&System_Math_TypeInfo);
						fVar68 = (this.down).x;
						fVar64 = (this.down).y;
						fVar75 = (this.down).z;
						cRam000000000639d598 = '\x01';
					}
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					method_00 = SunsetCourt_GunWound_TypeInfo;
					fVar68 = SQRT(fVar68 * fVar68 + fVar64 * fVar64 + fVar75 * fVar75);
					if (fVar68 <= 1e-05) {
						fVar40 = 0.0;
						fVar71 = 0.0;
						fVar68 = 0.0;
					}
					else {
						uVar50 = (this.down).x;
						uVar55 = (this.down).y;
						fVar40 = (float)uVar50 / fVar68;
						fVar71 = (float)uVar55 / fVar68;
						fVar68 = (this.down).z / fVar68;
					}
					(this.down).x = fVar40;
					(this.down).y = fVar71;
					(this.down).z = fVar68;
					if (*(int *)&method_00.field_0xdc == 0) {
						method_00 = func_0x02615088();
					}
					SunsetCourt_GunWound.EnsureAssets(method_00);
					UVar77 = h.point;
					method_01 = SunsetCourt_GunWounds_TypeInfo;
					if (*(int *)&SunsetCourt_GunWounds_TypeInfo.field_0xdc == 0) {
						method_01 = func_0x02615088();
					}
					SunsetCourt_GunWounds.GatherSurface(UVar77,0.34,method_01);
					UVar77 = h.point;
					if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					SunsetCourt_GunBlood.PoolUnder(UVar77,size * 0.1 + 0.16,4.2);
					auStack_180._0_8_ = rotation._0_8_;
					auStack_180._8_4_ = fVar48;
					fStack_174 = fVar60;
					UVar80 = UnityEngine_Quaternion.Internal_Inverse(auStack_180);
					UVar77 = UnityEngine_Quaternion.op_Multiply(rotation,* &UnityEngine_Vector3_TypeInfo.interfaceOffsets[3].field_0xc);
					UVar78 = UnityEngine_Quaternion.op_Multiply(rotation,* &UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset);
					fVar68 = ((size + -1.0) * 0.7 + 1.0) * 0.04;
					value = func_0x02614ff8(UnityEngine_Vector3___TypeInfo,0x31);
					pfVar25 = &value[0].z;
					value_00 = func_0x02614ff8(UnityEngine_Vector2___TypeInfo,0x31);
					pfVar33 = &value_00[0].y;
					__this_00 =  func_0x02615454(System_Collections_Generic_List<int>_TypeInfo);
					System_Collections_Generic_List<int>.ctor(__this_00, Method_System_Collections_Generic_List<int>__ctor__);
					lVar35 = 0;
					lVar37 = 0;
					do {
						lVar39 = 0;
						fVar71 = (float)(int)lVar37 / 6.0;
						fVar40 = fVar71 + -0.5;
						fVar40 = fVar68 * (fVar40 + fVar40);
						pfVar26 = pfVar25;
						pfVar34 = pfVar33;
						do {
							uVar51 = (h.point).x;
							uVar56 = (h.point).y;
							fVar43 = (this.n).z;
							fVar75 = (float)(int)lVar39 / 6.0;
							fVar46 = fVar75 + -0.5;
							fVar46 = fVar68 * (fVar46 + fVar46);
							pUVar1 = &this.n;
							fVar60 = pUVar1.x;
							fVar64 = pUVar1.y;
							fVar41 = UVar78.x * fVar40 + UVar77.x * fVar46 + (float)uVar51;
							fVar48 = UVar78.y * fVar40 + UVar77.y * fVar46 + (float)uVar56;
							fVar46 = UVar78.z * fVar40 + UVar77.z * fVar46 + (h.point).z;
							UVar79.y = fVar48;
							UVar79.x = fVar41;
							UVar79.z = fVar46;
							bVar14 = SunsetCourt_GunWounds.Project(UVar79,*pUVar1,&UStack_c0,&UStack_d0,pMVar19);
							if (bVar14) {
								fVar60 = UStack_d0.x;
								fVar64 = UStack_d0.y;
								fVar43 = UStack_d0.z;
								fVar46 = UStack_c0.z;
								fVar41 = UStack_c0.x;
								fVar48 = UStack_c0.y;
							}
							uVar52 = (h.point).x;
							uVar57 = (h.point).y;
							point.x = (fVar60 * 0.0011 + fVar41) - (float)uVar52;
							point.z = (fVar43 * 0.0011 + fVar46) - (h.point).z;
							point.y = (fVar64 * 0.0011 + fVar48) - (float)uVar57;
							UVar79 = UnityEngine_Quaternion.op_Multiply(UVar80,point);
							if (value == null) goto LAB_02abc42c;
							if ((ulong)(uint)value.Length <= (ulong)(lVar35 + lVar39)) goto LAB_02abc430;
							((pfVar26 + -2)).x = UVar79.x;
							pfVar26[-1] = UVar79.y;
							*pfVar26 = UVar79.z;
							if (value_00 == null) goto LAB_02abc42c;
							if ((ulong)(uint)value_00.Length <= (ulong)(lVar35 + lVar39)) goto LAB_02abc430;
							lVar39 = lVar39 + 1;
							((pfVar34 + -1)).x = fVar75;
							*pfVar34 = fVar71;
							pfVar26 = pfVar26 + 3;
							pfVar34 = pfVar34 + 2;
						} while (lVar39 != 7);
						lVar37 = lVar37 + 1;
						lVar35 = lVar35 + 7;
						pfVar25 = pfVar25 + 0x15;
						pfVar33 = pfVar33 + 0xe;
					} while (lVar37 != 7);
					if (__this_00 != null) {
						iVar38 = 0;
						iVar23 = 0;
						do {
							iVar36 = 0;
							do {
								pMVar19 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar22 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pSVar22 == null) goto LAB_02abc42c;
								uVar32 = __this_00._size;
								if (uVar32 < (uint)pSVar22.Length) {
									__this_00._size = uVar32 + 1;
									if ((uint)pSVar22.Length <= uVar32) {
		LAB_02abc430:
										ThrowIndexOutOfRangeException();
									}
									pSVar22[(int)uVar32] = iVar38 + iVar36;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar38 + iVar36, *(MethodInfo_34DA930 **)(*(long *)(pMVar19 + 0x38) + 0x58));
								}
								pMVar19 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar22 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pSVar22 == null) goto LAB_02abc42c;
								uVar32 = __this_00._size;
								iVar2 = iVar38 + iVar36 + 7;
								if (uVar32 < (uint)pSVar22.Length) {
									__this_00._size = uVar32 + 1;
									if ((uint)pSVar22.Length <= uVar32) goto LAB_02abc430;
									pSVar22[(int)uVar32] = iVar2;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar2, *(MethodInfo_34DA930 **)(*(long *)(pMVar19 + 0x38) + 0x58));
								}
								pMVar19 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar22 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pSVar22 == null) goto LAB_02abc42c;
								uVar32 = __this_00._size;
								item = iVar38 + iVar36 + 1;
								if (uVar32 < (uint)pSVar22.Length) {
									__this_00._size = uVar32 + 1;
									if ((uint)pSVar22.Length <= uVar32) goto LAB_02abc430;
									pSVar22[(int)uVar32] = item;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_00,item,*(MethodInfo_34DA930 **)(*(long *)(pMVar19 + 0x38) + 0x58));
								}
								pMVar19 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar22 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pSVar22 == null) goto LAB_02abc42c;
								uVar32 = __this_00._size;
								if (uVar32 < (uint)pSVar22.Length) {
									__this_00._size = uVar32 + 1;
									if ((uint)pSVar22.Length <= uVar32) goto LAB_02abc430;
									pSVar22[(int)uVar32] = item;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_00,item,*(MethodInfo_34DA930 **)(*(long *)(pMVar19 + 0x38) + 0x58));
								}
								pMVar19 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar22 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pSVar22 == null) goto LAB_02abc42c;
								uVar32 = __this_00._size;
								if (uVar32 < (uint)pSVar22.Length) {
									__this_00._size = uVar32 + 1;
									if ((uint)pSVar22.Length <= uVar32) goto LAB_02abc430;
									pSVar22[(int)uVar32] = iVar2;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar2, *(MethodInfo_34DA930 **)(*(long *)(pMVar19 + 0x38) + 0x58));
								}
								pMVar19 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar22 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pSVar22 == null) goto LAB_02abc42c;
								uVar32 = __this_00._size;
								iVar2 = iVar38 + iVar36 + 8;
								if (uVar32 < (uint)pSVar22.Length) {
									__this_00._size = uVar32 + 1;
									if ((uint)pSVar22.Length <= uVar32) goto LAB_02abc430;
									pSVar22[(int)uVar32] = iVar2;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar2, *(MethodInfo_34DA930 **)(*(long *)(pMVar19 + 0x38) + 0x58));
								}
								iVar36 = iVar36 + 1;
							} while (iVar36 != 6);
							iVar23 = iVar23 + 1;
							iVar38 = iVar38 + 7;
						} while (iVar23 != 6);
						pUVar15 = func_0x02615454(UnityEngine_Mesh_TypeInfo);
						UnityEngine_Mesh.ctor(pUVar15);
						if (pUVar15 != null) {
							UnityEngine_Object.set_name(pUVar15,"WoundHalo");
							UnityEngine_Mesh.set_vertices(pUVar15,value);
							UnityEngine_Mesh.set_uv(pUVar15,value_00);
							UnityEngine_Mesh.SetTriangles(pUVar15,__this_00,0);
							UnityEngine_Mesh.RecalculateBounds(pUVar15);
							pUVar16 = SunsetCourt_GunWound.MakeRenderer(this,"Halo",pUVar15,  SunsetCourt_GunWound_TypeInfo.interfaceOffsets.interfaceType, in_x4);
							this.halo = pUVar16;
							func_0x02614f88();
							__this_01 =  func_0x02615454(UnityEngine_MaterialPropertyBlock_TypeInfo);
							UnityEngine_MaterialPropertyBlock.ctor(__this_01);
							this.haloBlock = __this_01;
							func_0x02614f88(&this.haloBlock,__this_01);
							pUVar24 = SunsetCourt_GunWound.MakePart(this,"Hole",  SunsetCourt_GunWound_TypeInfo.interfaceOffsets[4].interfaceType, *(UnityEngine_Material_o **) &SunsetCourt_GunWound_TypeInfo.interfaceOffsets[1].offset, (UnityEngine_Vector3_o)(ZEXT412(0x3a6bedfa) << 0x40),in_x4);
							this.diskT = pUVar24;
							func_0x02614f88();
							m = *(UnityEngine_Mesh_o **)&SunsetCourt_GunWound_TypeInfo.interfaceOffsets[3].offset;
							pUVar24 = SunsetCourt_GunWound.MakePart(this,"Lip",m,  SunsetCourt_GunWound_TypeInfo.interfaceOffsets[1].interfaceType, (UnityEngine_Vector3_o)(ZEXT412(0x3a1d4952) << 0x40),in_x4);
							this.lipT = pUVar24;
							func_0x02614f88();
							SunsetCourt_GunWound.BuildRunnel(this,0,h.point,rotation,UVar80,-0.006,-7.0,m);
							SunsetCourt_GunWound.BuildRunnel(this,1,h.point,rotation,UVar80,0.007,9.0,m);
							pUVar17 = SunsetCourt_GunWound.MakeParticles(this,"Blood",  SunsetCourt_GunWound_TypeInfo.interfaceOffsets[2].interfaceType, 0xa0,1.0,1,in_x5);
							ppUVar29 = &this.blood;
							*ppUVar29 = pUVar17;
							func_0x02614f88(ppUVar29,pUVar17);
							if ((*ppUVar29 != null) && (__this_02 = UnityEngine_Component.GetComponent<__Canon>(*ppUVar29,  Method_UnityEngine_Component_GetComponent<ParticleSystemRenderer>__), __this_02 != null)) {
								UnityEngine_ParticleSystemRenderer.set_lengthScale(__this_02,2.2);
								UnityEngine_ParticleSystemRenderer.set_velocityScale(__this_02,0.05);
								pUVar17 = SunsetCourt_GunWound.MakeStain(__this_03,h.point,method_02);
								ppUVar31 = &this.stain;
								*ppUVar31 = pUVar17;
								func_0x02614f88(ppUVar31,pUVar17);
								if (this.blood != null) {
									UStack_a8 = UnityEngine_ParticleSystem.get_collision(this.blood);
									UnityEngine_ParticleSystem_CollisionModule.set_enabled(&UStack_a8,true);
									UnityEngine_ParticleSystem_CollisionModule.set_type(&UStack_a8,0);
									UnityEngine_ParticleSystem_CollisionModule.set_mode(&UStack_a8,0);
									UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(auStack_180,0.0);
									pUStack_198 = CONCAT44(fStack_174,auStack_180._8_4_);
									pIStack_1a0 = auStack_180._0_8_;
									fStack_188 = fStack_168;
									fStack_184 = fStack_164;
									pUStack_190 = pUStack_170;
									UnityEngine_ParticleSystem_CollisionModule.set_bounce(&UStack_a8,&pIStack_1a0);
									UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(auStack_1c0,1.0);
									UStack_1e0.m_CurveMin = CONCAT44(uStack_1b4,auStack_1c0._8_4_);
									UStack_1e0.m_Mode = auStack_1c0._0_4_;
									UStack_1e0.m_CurveMultiplier = (float)auStack_1c0._4_4_;
									UStack_1e0.m_ConstantMin = fStack_1a8;
									UStack_1e0.m_ConstantMax = fStack_1a4;
									UStack_1e0.m_CurveMax = pUStack_1b0;
									UnityEngine_ParticleSystem_CollisionModule.set_dampen(&UStack_a8,&UStack_1e0);
									UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_200,1.0);
									pUStack_218 = UStack_200.m_CurveMin;
									auStack_2b0._144_4_ = UStack_200.m_Mode;
									auStack_2b0._148_4_ = UStack_200.m_CurveMultiplier;
									fStack_208 = UStack_200.m_ConstantMin;
									fStack_204 = UStack_200.m_ConstantMax;
									pUStack_210 = UStack_200.m_CurveMax;
									UnityEngine_ParticleSystem_CollisionModule.set_lifetimeLoss(&UStack_a8, (auStack_2b0 + 0x90));
									UnityEngine_ParticleSystem_CollisionModule.set_quality(&UStack_a8,0);
									if ((*ppUVar31 != null) && (pUVar24 = UnityEngine_Component.get_transform(*ppUVar31), pUVar24 != null)) {
										pUVar24 = UnityEngine_Transform.Find(pUVar24,"Floor");
										UnityEngine_ParticleSystem_CollisionModule.SetPlane(&UStack_a8,0,pUVar24);
										if (*ppUVar29 != null) {
											UStack_b0 = UnityEngine_ParticleSystem.get_subEmitters(*ppUVar29);
											UnityEngine_ParticleSystem_SubEmittersModule.set_enabled(&UStack_b0,true);
											pMVar19 = 0x0;
											UnityEngine_ParticleSystem_SubEmittersModule.AddSubEmitter(&UStack_b0,this.stain,1,0);
											if (this.exitWound == false) {
												SunsetCourt_GunWound.Burst(this,shotDir,0x1a,1.2,4.2,true,pMVar19);
											}
											else {
												iVar23 = 0x2e;
												do {
													UVar77 = UnityEngine_Random.get_insideUnitSphere();
													if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
														func_0x02615088();
													}
													fVar68 = shotDir.x + UVar77.x * 0.4;
													fVar40 = shotDir.y + UVar77.y * 0.4;
													fVar71 = shotDir.z + UVar77.z * 0.4;
													fVar43 = SQRT(fVar71 * fVar71 + fVar68 * fVar68 + fVar40 * fVar40);
													if (fVar43 <= 1e-05) {
														pIVar21 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
														fVar68 = *(float *)&pIVar21.interfaceType;
														fVar40 = *(float *)((long)&pIVar21.interfaceType + 4);
														fVar71 = (float)pIVar21.offset;
													}
													else {
														fVar68 = fVar68 / fVar43;
														fVar40 = fVar40 / fVar43;
														fVar71 = fVar71 / fVar43;
													}
													uVar8 = (this.n).x;
													uVar9 = (this.n).y;
													fVar43 = (this.n).z;
													uVar61 = (h.point).x;
													uVar65 = (h.point).y;
													fVar48 = (h.point).z;
													UVar77.y = (float)uVar65 + (float)uVar9 * 0.004;
													UVar77.x = (float)uVar61 + (float)uVar8 * 0.004;
													fVar46 = UnityEngine_Random.Range(2.0,7.0);
													fVar41 = UnityEngine_Random.Range(0.007,0.018);
													UVar77.z = fVar48 + fVar43 * 0.004;
													UVar78.y = fVar40 * fVar46;
													UVar78.x = fVar68 * fVar46;
													UVar78.z = fVar71 * fVar46;
													SunsetCourt_GunWound.Drop(this,UVar77,UVar78,fVar41,method_03);
													iVar23 = iVar23 + -1;
												} while (iVar23 != 0);
											}
											pUVar17 = SunsetCourt_GunWound.MakeParticles(this,"Mist",  SunsetCourt_GunWound_TypeInfo.interfaceOffsets[3]. interfaceType,0x10,-0.02,0,in_x5);
											uVar32 = 0;
											while( true ) {
												func_0x05c33a50(auStack_160,0,0x90);
												uVar5 = (this.n).x;
												uVar6 = (this.n).y;
												uVar53 = (h.point).x;
												uVar58 = (h.point).y;
												value_01.x = (float)uVar53 + (float)uVar5 * 0.01;
												value_01.z = (h.point).z + (this.n).z * 0.01;
												value_01.y = (float)uVar58 + (float)uVar6 * 0.01;
												UnityEngine_ParticleSystem_EmitParams.set_position(auStack_160,value_01);
												fVar40 = (this.n).z;
												uVar72 = (this.n).x;
												uVar74 = (this.n).y;
												fVar68 = UnityEngine_Random.Range(0.25,0.9);
												UVar77 = UnityEngine_Random.get_insideUnitSphere();
												value_02.x = (float)uVar72 * fVar68 + UVar77.x * 0.3;
												value_02.z = fVar40 * fVar68 + UVar77.z * 0.3;
												value_02.y = (float)uVar74 * fVar68 + UVar77.y * 0.3;
												UnityEngine_ParticleSystem_EmitParams.set_velocity(auStack_160,value_02);
												fVar68 = UnityEngine_Random.Range(0.04,0.075);
												UnityEngine_ParticleSystem_EmitParams.set_startSize(auStack_160,fVar68);
												fVar68 = UnityEngine_Random.Range(0.35,0.6);
												UnityEngine_ParticleSystem_EmitParams.set_startLifetime(auStack_160,fVar68);
												UnityEngine_Random.Range(0.2,0.34);
												uVar18 = func_0x02793148(0x3f0ccccd,0x3cf5c28f,0x3d23d70a,0);
												UnityEngine_ParticleSystem_EmitParams.set_startColor(auStack_160, (UnityEngine_Color32_o)(uVar18 & 0xffffffff));
												fVar68 = UnityEngine_Random.Range(0.0,360.0);
												UnityEngine_ParticleSystem_EmitParams.set_rotation(auStack_160,fVar68);
												if (pUVar17 == null) break;
												func_0x05c33a00(auStack_2b0,auStack_160,0x90);
												UnityEngine_ParticleSystem.Emit(pUVar17,auStack_2b0,1);
												uVar32 = uVar32 + 1;
												uVar30 = 9;
												if (this.exitWound != false) {
													uVar30 = 0x10;
												}
												if (uVar30 <= uVar32) {
													pUVar15 =  UnityEngine_Component.get_gameObject(pUVar17);
													UnityEngine_Object.Destroy(pUVar15,1.2);
													return;
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02abc42c:
		ThrowNullReferenceException();
	}

	private static void EnsureAssets() { /* the decompiler could not read this method */ }

	private static Mesh Torus(float R, float r, int seg, int tube)
	{
		int iVar1;
		int item;
		uint uVar2;
		bool bVar3;
		MethodInfo *pMVar4;
		float fVar5;
		float fVar6;
		System_Collections_Generic_List_Vector3__o *this;
		System_Collections_Generic_List_Vector3__o *__this_00;
		System_Collections_Generic_List_int__o *__this_01;
		UnityEngine_Object_o *__this_02;
		UnityEngine_Vector3_array *pUVar7;
		System_Int32_array *pSVar8;
		int iVar9;
		int iVar10;
		int iVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		undefined8 uVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector3_o item_00;
		UnityEngine_Vector3_o item_01;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;
		float fStack_a4;

		this =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(this,Method_System_Collections_Generic_List<Vector3>__ctor__);
		__this_00 =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(__this_00,Method_System_Collections_Generic_List<Vector3>__ctor__);
		__this_01 =  func_0x02615454(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(__this_01,Method_System_Collections_Generic_List<int>__ctor__);
		if (-1 < seg) {
			iVar9 = 0;
			bVar3 = false;
			do {
				fVar12 = ((float)iVar9 / (float)seg) * 3.1415927;
				fVar12 = fVar12 + fVar12;
				func_0x05c33a10(fVar12,&fStack_a4,&fStack_a8);
				fVar6 = fStack_a4;
				fVar5 = fStack_a8;
				if (!bVar3) {
					if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar3 = true;
				}
				fVar12 = SunsetCourt_GunFx.Noise(fVar12 * 1.8 + 2.0,3.0,0xc);
				if (-1 < tube) {
					fVar12 = (fVar12 + -0.5) * 0.18 + 1.0;
					if (this == null) goto LAB_02abf4dc;
					iVar10 = 0;
					do {
						fVar13 = ((float)iVar10 / (float)tube) * 3.1415927;
						func_0x05c33a10(fVar13 + fVar13,&fStack_ac,&fStack_b0);
						pMVar4 = Method_System_Collections_Generic_List<Vector3>_Add__;
						pUVar7 = this._items;
						fVar13 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[5].interfaceType;
						uVar15 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[4].offset;
						this._version = this._version + 1;
						if (pUVar7 == null) goto LAB_02abf4dc;
						uVar2 = this._size;
						fVar14 = fVar5 * fStack_b0 + (float)uVar15 * fStack_ac;
						fVar16 = fVar6 * fStack_b0 + (float)((ulong)uVar15 >> 0x20) * fStack_ac;
						item_01.y = fVar16;
						item_01.x = fVar14;
						fVar17 = fStack_b0 * 0.0 + fStack_ac * fVar13;
						item_00.x = fVar5 * R * fVar12 + fVar14 * r * fVar12 + 0.0;
						fVar13 = fVar6 * R * fVar12 + fVar16 * r * fVar12 + 0.0;
						item_00.z = R * 0.0 * fVar12 + fVar12 * fVar17 * r + fVar17 * r * -0.2;
						if (uVar2 < (uint)pUVar7.Length) {
							this._size = uVar2 + 1;
							if ((uint)pUVar7.Length <= uVar2) goto LAB_02abf4e0;
							pUVar7[(int)uVar2].x = item_00.x;
							pUVar7[(int)uVar2].y = fVar13;
							pUVar7[(int)uVar2].z = item_00.z;
						}
						else {
							item_00.y = fVar13;
							System_Collections_Generic_List<Vector3>.AddWithResize(this,item_00,*(MethodInfo_35C4B08 **)(*(long *)(pMVar4 + 0x38) + 0x58));
						}
						pMVar4 = Method_System_Collections_Generic_List<Vector3>_Add__;
						if (__this_00 == null) goto LAB_02abf4dc;
						pUVar7 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pUVar7 == null) goto LAB_02abf4dc;
						uVar2 = __this_00._size;
						if (uVar2 < (uint)pUVar7.Length) {
							__this_00._size = uVar2 + 1;
							if ((uint)pUVar7.Length <= uVar2) goto LAB_02abf4e0;
							pUVar7[(int)uVar2].x = fVar14;
							pUVar7[(int)uVar2].y = fVar16;
							pUVar7[(int)uVar2].z = fVar17;
						}
						else {
							item_01.z = fVar17;
							System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item_01,*(MethodInfo_35C4B08 **)(*(long *)(pMVar4 + 0x38) + 0x58));
						}
						iVar10 = iVar10 + 1;
					} while (iVar10 <= tube);
				}
				iVar9 = iVar9 + 1;
			} while (iVar9 <= seg);
			if (seg != 0) {
				iVar10 = 0;
				iVar9 = 0;
				do {
					if (0 < tube) {
						if (__this_01 == null) goto LAB_02abf4dc;
						iVar11 = 0;
						do {
							pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar8 = __this_01._items;
							__this_01._version = __this_01._version + 1;
							if (pSVar8 == null) goto LAB_02abf4dc;
							uVar2 = __this_01._size;
							if (uVar2 < (uint)pSVar8.Length) {
								__this_01._size = uVar2 + 1;
								if ((uint)pSVar8.Length <= uVar2) {
		LAB_02abf4e0:
									ThrowIndexOutOfRangeException();
								}
								pSVar8[(int)uVar2] = iVar10 + iVar11;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar10 + iVar11, *(MethodInfo_34DA930 **)(*(long *)(pMVar4 + 0x38) + 0x58));
							}
							pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar8 = __this_01._items;
							__this_01._version = __this_01._version + 1;
							if (pSVar8 == null) goto LAB_02abf4dc;
							uVar2 = __this_01._size;
							iVar1 = tube + iVar10 + iVar11 + 1;
							if (uVar2 < (uint)pSVar8.Length) {
								__this_01._size = uVar2 + 1;
								if ((uint)pSVar8.Length <= uVar2) goto LAB_02abf4e0;
								pSVar8[(int)uVar2] = iVar1;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar1,*(MethodInfo_34DA930 **)(*(long *)(pMVar4 + 0x38) + 0x58));
							}
							pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar8 = __this_01._items;
							__this_01._version = __this_01._version + 1;
							if (pSVar8 == null) goto LAB_02abf4dc;
							uVar2 = __this_01._size;
							item = iVar10 + iVar11 + 1;
							if (uVar2 < (uint)pSVar8.Length) {
								__this_01._size = uVar2 + 1;
								if ((uint)pSVar8.Length <= uVar2) goto LAB_02abf4e0;
								pSVar8[(int)uVar2] = item;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_01,item,*(MethodInfo_34DA930 **)(*(long *)(pMVar4 + 0x38) + 0x58));
							}
							pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar8 = __this_01._items;
							__this_01._version = __this_01._version + 1;
							if (pSVar8 == null) goto LAB_02abf4dc;
							uVar2 = __this_01._size;
							if (uVar2 < (uint)pSVar8.Length) {
								__this_01._size = uVar2 + 1;
								if ((uint)pSVar8.Length <= uVar2) goto LAB_02abf4e0;
								pSVar8[(int)uVar2] = item;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_01,item,*(MethodInfo_34DA930 **)(*(long *)(pMVar4 + 0x38) + 0x58));
							}
							pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar8 = __this_01._items;
							__this_01._version = __this_01._version + 1;
							if (pSVar8 == null) goto LAB_02abf4dc;
							uVar2 = __this_01._size;
							if (uVar2 < (uint)pSVar8.Length) {
								__this_01._size = uVar2 + 1;
								if ((uint)pSVar8.Length <= uVar2) goto LAB_02abf4e0;
								pSVar8[(int)uVar2] = iVar1;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar1,*(MethodInfo_34DA930 **)(*(long *)(pMVar4 + 0x38) + 0x58));
							}
							pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar8 = __this_01._items;
							__this_01._version = __this_01._version + 1;
							if (pSVar8 == null) goto LAB_02abf4dc;
							uVar2 = __this_01._size;
							iVar1 = tube + iVar10 + iVar11 + 2;
							if (uVar2 < (uint)pSVar8.Length) {
								__this_01._size = uVar2 + 1;
								if ((uint)pSVar8.Length <= uVar2) goto LAB_02abf4e0;
								pSVar8[(int)uVar2] = iVar1;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar1,*(MethodInfo_34DA930 **)(*(long *)(pMVar4 + 0x38) + 0x58));
							}
							iVar11 = iVar11 + 1;
						} while (tube != iVar11);
					}
					iVar9 = iVar9 + 1;
					iVar10 = iVar10 + tube + 1;
				} while (iVar9 != seg);
			}
		}
		__this_02 = func_0x02615454(UnityEngine_Mesh_TypeInfo);
		UnityEngine_Mesh.ctor(__this_02);
		if (__this_02 != null) {
			UnityEngine_Object.set_name(__this_02,"WoundLip");
			UnityEngine_Mesh.SetVertices(__this_02,this);
			UnityEngine_Mesh.SetNormals(__this_02,__this_00);
			UnityEngine_Mesh.SetTriangles(__this_02,__this_01,0);
			UnityEngine_Mesh.RecalculateBounds(__this_02);
			return __this_02;
		}
		LAB_02abf4dc:
		ThrowNullReferenceException();
	}

	private static Mesh Disk(float r, int seg)
	{
		uint uVar1;
		bool bVar2;
		MethodInfo *pMVar3;
		System_Collections_Generic_List_Vector3__o *this;
		System_Collections_Generic_List_Vector3__o *__this_00;
		System_Collections_Generic_List_int__o *__this_01;
		UnityEngine_Object_o *__this_02;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_array *pUVar4;
		System_Int32_array *pSVar5;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;
		int iVar7;
		int item;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;
		float fStack_58;
		float fStack_54;

		this =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo,method);
		System_Collections_Generic_List<Vector3>.ctor(this,Method_System_Collections_Generic_List<Vector3>__ctor__);
		pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
		if (this != null) {
			pIVar6 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			pUVar4 = this._items;
			fVar8 = *(float *)&pIVar6.interfaceType;
			fVar9 = *(float *)((long)&pIVar6.interfaceType + 4);
			fVar10 = (float)pIVar6.offset;
			UVar11 = *pIVar6;
			this._version = this._version + 1;
			if (pUVar4 == null) goto LAB_02abfa70;
			uVar1 = this._size;
			if (uVar1 < (uint)pUVar4.Length) {
				this._size = uVar1 + 1;
				if ((uint)pUVar4.Length <= uVar1) goto LAB_02abfa74;
				pUVar4[(int)uVar1].x = fVar8;
				pUVar4[(int)uVar1].y = fVar9;
				pUVar4[(int)uVar1].z = fVar10;
			}
			else {
				System_Collections_Generic_List<Vector3>.AddWithResize(this,UVar11,*(MethodInfo_35C4B08 **)(*(long *)(pMVar3 + 0x38) + 0x58));
			}
			__this_00 =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo);
			System_Collections_Generic_List<Vector3>.ctor(__this_00, Method_System_Collections_Generic_List<Vector3>__ctor__);
			pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
			if (__this_00 != null) {
				pIVar6 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				pUVar4 = __this_00._items;
				fVar8 = (float)pIVar6[4].offset;
				fVar9 = *(float *)&pIVar6[4].field_0xc;
				fVar10 = *(float *)&pIVar6[5].interfaceType;
				UVar11 = *&pIVar6[4].offset;
				__this_00._version = __this_00._version + 1;
				if (pUVar4 != null) {
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pUVar4.Length) {
						__this_00._size = uVar1 + 1;
						if ((uint)pUVar4.Length <= uVar1) {
		LAB_02abfa74:
							ThrowIndexOutOfRangeException();
						}
						pUVar4[(int)uVar1].x = fVar8;
						pUVar4[(int)uVar1].y = fVar9;
						pUVar4[(int)uVar1].z = fVar10;
					}
					else {
						System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,UVar11,*(MethodInfo_35C4B08 **)(*(long *)(pMVar3 + 0x38) + 0x58));
					}
					__this_01 =  func_0x02615454(System_Collections_Generic_List<int>_TypeInfo);
					System_Collections_Generic_List<int>.ctor(__this_01, Method_System_Collections_Generic_List<int>__ctor__);
					if (0 < seg) {
						iVar7 = 0;
						bVar2 = false;
						do {
							if (!bVar2) {
								if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar2 = true;
							}
							fVar8 = ((float)iVar7 / (float)seg) * 3.1415927;
							fVar8 = fVar8 + fVar8;
							fVar9 = SunsetCourt_GunFx.Noise(fVar8 * 1.8 + 2.0,3.0,0xc);
							func_0x05c33a10(fVar8,&fStack_54,&fStack_58);
							pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
							pUVar4 = this._items;
							this._version = this._version + 1;
							if (pUVar4 == null) goto LAB_02abfa70;
							uVar1 = this._size;
							fVar8 = (fVar9 + -0.5) * 0.18 + 1.0;
							UVar11.x = fStack_58 * r * fVar8;
							UVar11.y = fStack_54 * r * fVar8;
							UVar11.z = r * 0.0 * fVar8;
							if (uVar1 < (uint)pUVar4.Length) {
								this._size = uVar1 + 1;
								if ((uint)pUVar4.Length <= uVar1) goto LAB_02abfa74;
								pUVar4[(int)uVar1].x = UVar11.x;
								pUVar4[(int)uVar1].y = UVar11.y;
								pUVar4[(int)uVar1].z = UVar11.z;
							}
							else {
								System_Collections_Generic_List<Vector3>.AddWithResize(this,UVar11,*(MethodInfo_35C4B08 **)(*(long *)(pMVar3 + 0x38) + 0x58));
							}
							pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
							pIVar6 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
							pUVar4 = __this_00._items;
							fVar8 = (float)pIVar6[4].offset;
							fVar9 = *(float *)&pIVar6[4].field_0xc;
							fVar10 = *(float *)&pIVar6[5].interfaceType;
							UVar11 = *&pIVar6[4].offset;
							__this_00._version = __this_00._version + 1;
							if (pUVar4 == null) goto LAB_02abfa70;
							uVar1 = __this_00._size;
							if (uVar1 < (uint)pUVar4.Length) {
								__this_00._size = uVar1 + 1;
								if ((uint)pUVar4.Length <= uVar1) goto LAB_02abfa74;
								pUVar4[(int)uVar1].x = fVar8;
								pUVar4[(int)uVar1].y = fVar9;
								pUVar4[(int)uVar1].z = fVar10;
							}
							else {
								System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,UVar11,*(MethodInfo_35C4B08 **)(*(long *)(pMVar3 + 0x38) + 0x58));
							}
							iVar7 = iVar7 + 1;
						} while (seg != iVar7);
						if (0 < seg) {
							if (__this_01 == null) goto LAB_02abfa70;
							iVar7 = 1;
							do {
								pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar5 = __this_01._items;
								__this_01._version = __this_01._version + 1;
								if (pSVar5 == null) goto LAB_02abfa70;
								uVar1 = __this_01._size;
								if (uVar1 < (uint)pSVar5.Length) {
									__this_01._size = uVar1 + 1;
									if ((uint)pSVar5.Length <= uVar1) goto LAB_02abfa74;
									pSVar5[(int)uVar1] = 0;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_01,0,*(MethodInfo_34DA930 **)(*(long *)(pMVar3 + 0x38) + 0x58));
								}
								pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar5 = __this_01._items;
								item = 1;
								if (iVar7 != seg) {
									item = iVar7 + 1;
								}
								__this_01._version = __this_01._version + 1;
								if (pSVar5 == null) goto LAB_02abfa70;
								uVar1 = __this_01._size;
								if (uVar1 < (uint)pSVar5.Length) {
									__this_01._size = uVar1 + 1;
									if ((uint)pSVar5.Length <= uVar1) goto LAB_02abfa74;
									pSVar5[(int)uVar1] = item;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_01,item,*(MethodInfo_34DA930 **)(*(long *)(pMVar3 + 0x38) + 0x58));
								}
								pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar5 = __this_01._items;
								__this_01._version = __this_01._version + 1;
								if (pSVar5 == null) goto LAB_02abfa70;
								uVar1 = __this_01._size;
								if (uVar1 < (uint)pSVar5.Length) {
									__this_01._size = uVar1 + 1;
									if ((uint)pSVar5.Length <= uVar1) goto LAB_02abfa74;
									pSVar5[(int)uVar1] = iVar7;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar7,*(MethodInfo_34DA930 **)(*(long *)(pMVar3 + 0x38) + 0x58));
								}
								iVar7 = iVar7 + 1;
							} while (iVar7 - seg != 1);
						}
					}
					__this_02 = func_0x02615454(UnityEngine_Mesh_TypeInfo);
					UnityEngine_Mesh.ctor(__this_02);
					if (__this_02 != null) {
						UnityEngine_Object.set_name(__this_02,"WoundHole");
						UnityEngine_Mesh.SetVertices(__this_02,this);
						UnityEngine_Mesh.SetNormals(__this_02,__this_00);
						UnityEngine_Mesh.SetTriangles(__this_02,__this_01,0);
						UnityEngine_Mesh.RecalculateBounds(__this_02);
						return __this_02;
					}
				}
			}
		}
		LAB_02abfa70:
		ThrowNullReferenceException();
	}

	private MeshRenderer MakeRenderer(string name, Mesh m, Material mat)
	{
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		UnityEngine_MeshFilter_o *__this_02;
		UnityEngine_Renderer_o *__this_03;

		__this_00 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,name);
		if (__this_00 != null) {
			__this_01 = UnityEngine_GameObject.get_transform(__this_00);
			parent = UnityEngine_Component.get_transform(this);
			if (__this_01 != null) {
				UnityEngine_Transform.SetParent(__this_01,parent,false);
				__this_02 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
				if (__this_02 != null) {
					UnityEngine_MeshFilter.set_sharedMesh(__this_02,m);
					__this_03 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
					if (__this_03 != null) {
						UnityEngine_Renderer.set_sharedMaterial(__this_03,mat);
						UnityEngine_Renderer.set_shadowCastingMode(__this_03,0);
						UnityEngine_Renderer.set_receiveShadows(__this_03,false);
						UnityEngine_Renderer.set_lightProbeUsage(__this_03,0);
						UnityEngine_Renderer.set_reflectionProbeUsage(__this_03,0);
						return __this_03;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private Transform MakePart(string name, Mesh m, Material mat, Vector3 at)
	{
		MethodInfo *pMVar1;
		UnityEngine_MeshRenderer_o *__this_00;
		UnityEngine_Transform_o *pUVar2;
		ulong uVar3;
		long *plVar4;
		long lVar5;
		undefined8 uVar6;

		__this_00 = SunsetCourt_GunWound.MakeRenderer(this,name,m,mat,method);
		UnityEngine_Transform.set_localPosition(pUVar2,at);
		UnityEngine_Renderer.set_shadowCastingMode(__this_00,0);
		if (__this_00 != null) {
			lVar5 = __this_00.m_CachedPtr;
			if (lVar5 == 0) {
				FUN_05931ee8(__this_00,0);
			}
			if (pcRam00000000063b9b50 == (code *)0x0) {
				pcRam00000000063b9b50 = (code *)func_0x02614fa0(&UNK_01132033 /* constant table: int[] {1953066581, 1735279993, 778399337, 1886220099} */);
			}
			uVar3 = (*pcRam00000000063b9b50)(lVar5);
			pMVar1 = Method_UnityEngine_Object_MarshalledUnityObject_Unmarshal<Transform>__;
			if (*(long *)(Method_UnityEngine_Object_MarshalledUnityObject_Unmarshal<Transform>__ + 0x38) == 0) {
				func_0x02650e78(Method_UnityEngine_Object_MarshalledUnityObject_Unmarshal<Transform>__);
			}
			if (uVar3 != 0) {
				if ((uVar3 & 1) == 0) {
					plVar4 = (long *)FUN_048f03d4();
					lVar5 = *plVar4;
				}
				else {
					lVar5 = FUN_047be584(uVar3,0);
				}
				if (lVar5 != 0) {
					uVar6 = **(undefined8 **)(pMVar1 + 0x38);
					pUVar2 = func_0x0261508c(lVar5,uVar6);
					if (pUVar2 != null) {
						return pUVar2;
					}
					FUN_026156ac(lVar5,uVar6);
				}
			}
			return 0x0;
		}
		ThrowNullReferenceException();
	}

	private void BuildRunnel(int k, Vector3 start, Quaternion rot, Quaternion inv, float side, float angle)
	{
		int item;
		undefined8 *puVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		UnityEngine_Vector3_o item_00;
		ulonglong uVar5;
		MethodInfo *pMVar6;
		bool bVar7;
		System_Collections_Generic_List_Vector3__o *__this_00;
		System_Collections_Generic_List_Vector3__o *__this_01;
		UnityEngine_Vector2_array *value;
		System_Collections_Generic_List_int__o *__this_02;
		UnityEngine_Object_o *__this_03;
		UnityEngine_Color32_array *value_00;
		System_String_o *pSVar8;
		UnityEngine_MeshRenderer_o *pUVar9;
		uint index;
		MethodInfo *in_x4;
		UnityEngine_Vector3_array *pUVar10;
		Il2CppRuntimeInterfaceOffsetPair *pIVar11;
		System_Int32_array *pSVar12;
		UnityEngine_Mesh_array *pUVar13;
		System_Single_array *pSVar14;
		int iVar15;
		UnityEngine_Vector3_array *pUVar16;
		long lVar17;
		UnityEngine_Vector3_array_array *pUVar18;
		long lVar19;
		UnityEngine_MeshRenderer_array *pUVar20;
		long lVar21;
		UnityEngine_Vector3_array *pUVar22;
		ulong uVar23;
		ulong uVar24;
		int iVar25;
		uint index_00;
		ulong uVar26;
		ulong uVar27;
		float fVar28;
		undefined8 uVar29;
		undefined8 uVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		UnityEngine_Vector3_o UVar38;
		UnityEngine_Vector3_o item_01;
		UnityEngine_Vector3_o UVar39;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o item_02;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o n;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o point_00;
		UnityEngine_Vector3_o point_01;
		float fStack_138;
		float fStack_134;
		float fStack_130;
		Il2CppClass *pIStack_108;
		float fStack_100;
		UnityEngine_Vector3_o UStack_fc;
		UnityEngine_Vector3_o UStack_f0;
		UnityEngine_Vector3_o UStack_e0;
		UnityEngine_Vector3_o UStack_d0;
		UnityEngine_Vector3_o UStack_c0;
		uint uStack_b4;
		UnityEngine_Vector3_o UStack_b0;

		uStack_b4 = k;
		UStack_c0.z = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		UStack_d0.z = 0.0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		UStack_e0.z = 0.0;
		UStack_e0.x = 0.0;
		UStack_e0.y = 0.0;
		UStack_f0.z = 0.0;
		UStack_f0.x = 0.0;
		UStack_f0.y = 0.0;
		__this_00 =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(__this_00,Method_System_Collections_Generic_List<Vector3>__ctor__);
		__this_01 =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(__this_01,Method_System_Collections_Generic_List<Vector3>__ctor__);
		UVar38 = UnityEngine_Quaternion.op_Multiply(rot,* &UnityEngine_Vector3_TypeInfo.interfaceOffsets[3].field_0xc);
		fVar32 = (this.n).z;
		fVar37 = (this.n).x;
		fVar31 = (this.n).y;
		UVar39 = this.n;
		fStack_130 = start.x + UVar38.x * side;
		fStack_138 = start.y + UVar38.y * side;
		fStack_134 = start.z + UVar38.z * side;
		if (*(int *)&SunsetCourt_GunWounds_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UVar38.y = fStack_138;
		UVar38.x = fStack_130;
		UVar38.z = fStack_134;
		bVar7 = SunsetCourt_GunWounds.Project(UVar38,UVar39,&UStack_c0,&UStack_d0,method);
		pMVar6 = Method_System_Collections_Generic_List<Vector3>_Add__;
		if (bVar7) {
			fStack_130 = UStack_c0.x;
			fStack_138 = UStack_c0.y;
			fStack_134 = UStack_c0.z;
			fVar31 = UStack_d0.y;
			fVar32 = UStack_d0.z;
			fVar37 = UStack_d0.x;
		}
		if (__this_00 != null) {
			pUVar10 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pUVar10 == null) goto LAB_02abdf0c;
			uVar3 = __this_00._size;
			if (uVar3 < (uint)pUVar10.Length) {
				__this_00._size = uVar3 + 1;
				if ((uint)pUVar10.Length <= uVar3) goto LAB_02abdf10;
				pUVar10[(int)uVar3].x = fStack_130;
				pUVar10[(int)uVar3].y = fStack_138;
				pUVar10[(int)uVar3].z = fStack_134;
			}
			else {
				UVar39.y = fStack_138;
				UVar39.x = fStack_130;
				UVar39.z = fStack_134;
				System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,UVar39,*(MethodInfo_35C4B08 **)(*(long *)(pMVar6 + 0x38) + 0x58));
			}
			pMVar6 = Method_System_Collections_Generic_List<Vector3>_Add__;
			if (__this_01 == null) goto LAB_02abdf0c;
			pUVar10 = __this_01._items;
			__this_01._version = __this_01._version + 1;
			if (pUVar10 == null) goto LAB_02abdf0c;
			uVar3 = __this_01._size;
			if (uVar3 < (uint)pUVar10.Length) {
				__this_01._size = uVar3 + 1;
				if ((uint)pUVar10.Length <= uVar3) goto LAB_02abdf10;
				pUVar10[(int)uVar3].x = fVar37;
				pUVar10[(int)uVar3].y = fVar31;
				pUVar10[(int)uVar3].z = fVar32;
			}
			else {
				item_01.y = fVar31;
				item_01.x = fVar37;
				item_01.z = fVar32;
				System_Collections_Generic_List<Vector3>.AddWithResize(__this_01,item_01,*(MethodInfo_35C4B08 **)(*(long *)(pMVar6 + 0x38) + 0x58));
			}
			UStack_b0.z = (this.n).z;
			UStack_b0.x = (this.n).x;
			UStack_b0.y = (this.n).y;
			rotation = UnityEngine_Quaternion.Internal_AngleAxis(angle,&UStack_b0);
			iVar25 = 0;
			while( true ) {
				fVar34 = fVar32 * fVar32 + fVar31 * fVar31 + fVar37 * fVar37;
				pIVar11 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				fVar33 = *(float *)((long)&pIVar11[2].interfaceType + 4);
				fVar35 = (float)pIVar11[2].offset;
				fVar36 = *(float *)&pIVar11[2].field_0xc;
				if (*(float *)&UnityEngine_Mathf_TypeInfo.interfaceOffsets.interfaceType <= fVar34) {
					fVar28 = (fVar32 * fVar36 + fVar37 * fVar33 + fVar31 * fVar35) / fVar34;
					fVar33 = fVar33 - fVar37 * fVar28;
					fVar35 = fVar35 - fVar31 * fVar28;
					fVar36 = fVar36 - fVar32 * fVar28;
				}
				fVar28 = fVar33 * fVar33 + fVar35 * fVar35 + fVar36 * fVar36;
				if (fVar28 < 0.05) break;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar28 = SQRT(fVar28);
				if (fVar28 <= 1e-05) {
					pIVar11 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
					fVar33 = *(float *)&pIVar11.interfaceType;
					fVar35 = *(float *)((long)&pIVar11.interfaceType + 4);
					fVar36 = (float)pIVar11.offset;
				}
				else {
					fVar33 = fVar33 / fVar28;
					fVar35 = fVar35 / fVar28;
					fVar36 = fVar36 / fVar28;
				}
				point.y = fVar35;
				point.x = fVar33;
				point.z = fVar36;
				UVar39 = UnityEngine_Quaternion.op_Multiply(rotation,point);
				fVar36 = UVar39.z;
				fVar35 = UVar39.y;
				fVar33 = UVar39.x;
				if (*(float *)&UnityEngine_Mathf_TypeInfo.interfaceOffsets.interfaceType <= fVar34) {
					fVar34 = (fVar32 * fVar36 + fVar37 * fVar33 + fVar31 * fVar35) / fVar34;
					fVar33 = fVar33 - fVar37 * fVar34;
					fVar35 = fVar35 - fVar31 * fVar34;
					fVar36 = fVar36 - fVar32 * fVar34;
				}
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar34 = SQRT(fVar33 * fVar33 + fVar35 * fVar35 + fVar36 * fVar36);
				if (fVar34 <= 1e-05) {
					pIVar11 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
					fVar33 = *(float *)&pIVar11.interfaceType;
					fVar35 = *(float *)((long)&pIVar11.interfaceType + 4);
					fVar36 = (float)pIVar11.offset;
				}
				else {
					fVar33 = fVar33 / fVar34;
					fVar35 = fVar35 / fVar34;
					fVar36 = fVar36 / fVar34;
				}
				p.x = fStack_130 + fVar33 * 0.015;
				p.y = fStack_138 + fVar35 * 0.015;
				p.z = fStack_134 + fVar36 * 0.015;
				n.y = fVar31;
				n.x = fVar37;
				n.z = fVar32;
				bVar7 = SunsetCourt_GunWounds.Project(p,n,&UStack_e0,&UStack_f0,method);
				fStack_134 = UStack_e0.z;
				fVar32 = UStack_f0.z;
				fVar31 = UStack_f0.y;
				fVar37 = UStack_f0.x;
				pMVar6 = Method_System_Collections_Generic_List<Vector3>_Add__;
				if ((!bVar7) || (item_00.y = UStack_f0.y, item_00.x = UStack_f0.x, item_00.z = UStack_f0.z, UStack_f0.z * (this.n).z + UStack_f0.x * (this.n).x + UStack_f0.y * (this.n).y < 0.15)) break;
				fStack_130 = UStack_e0.x;
				fStack_138 = UStack_e0.y;
				pUVar10 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pUVar10 == null) goto LAB_02abdf0c;
				uVar3 = __this_00._size;
				item_02.x = UStack_f0.x * 0.0016 + UStack_e0.x;
				item_02.y = UStack_f0.y * 0.0016 + UStack_e0.y;
				item_02.z = UStack_f0.z * 0.0016 + UStack_e0.z;
				if (uVar3 < (uint)pUVar10.Length) {
					__this_00._size = uVar3 + 1;
					if ((uint)pUVar10.Length <= uVar3) goto LAB_02abdf10;
					pUVar10[(int)uVar3].x = item_02.x;
					pUVar10[(int)uVar3].y = item_02.y;
					pUVar10[(int)uVar3].z = item_02.z;
				}
				else {
					System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item_02,*(MethodInfo_35C4B08 **)(*(long *)(pMVar6 + 0x38) + 0x58));
				}
				pMVar6 = Method_System_Collections_Generic_List<Vector3>_Add__;
				pUVar10 = __this_01._items;
				__this_01._version = __this_01._version + 1;
				if (pUVar10 == null) goto LAB_02abdf0c;
				uVar3 = __this_01._size;
				if (uVar3 < (uint)pUVar10.Length) {
					__this_01._size = uVar3 + 1;
					if ((uint)pUVar10.Length <= uVar3) goto LAB_02abdf10;
					pUVar10[(int)uVar3].x = fVar37;
					pUVar10[(int)uVar3].y = fVar31;
					pUVar10[(int)uVar3].z = fVar32;
				}
				else {
					System_Collections_Generic_List<Vector3>.AddWithResize(__this_01,item_00,*(MethodInfo_35C4B08 **)(*(long *)(pMVar6 + 0x38) + 0x58));
				}
				if (iVar25 == 0) {
					UVar39 = System_Collections_Generic_List<Vector3>.get_Item(__this_00,0,null);
					UVar38 = System_Collections_Generic_List<Vector3>.get_Item(__this_01,0,null);
					method = 0x0;
					value_01.x = UVar39.x + UVar38.x * 0.0016;
					value_01.y = UVar39.y + UVar38.y * 0.0016;
					value_01.z = UVar39.z + UVar38.z * 0.0016;
					System_Collections_Generic_List<Vector3>.set_Item(__this_00,0,value_01,null);
				}
				iVar25 = iVar25 + -1;
				if (iVar25 == -0xf) break;
			}
			uVar4 = uStack_b4;
			uVar3 = __this_00._size;
			uVar23 = (ulong)uVar3;
			pUVar18 = this.runP;
			lVar21 = (long)(int)uStack_b4;
			pUVar10 = func_0x02614ff8(UnityEngine_Vector3___TypeInfo,uVar23);
			if (pUVar18 != null) {
				if ((uint)pUVar18.Length <= uVar4) {
		LAB_02abdf10:
					ThrowIndexOutOfRangeException();
				}
				pUVar18[lVar21] = pUVar10;
				func_0x02614f88();
				uVar4 = uStack_b4;
				pUVar18 = this.runW;
				lVar21 = (long)(int)uStack_b4;
				pUVar10 = func_0x02614ff8(UnityEngine_Vector3___TypeInfo,uVar23);
				if (pUVar18 != null) {
					if ((uint)pUVar18.Length <= uVar4) goto LAB_02abdf10;
					pUVar18[lVar21] = pUVar10;
					func_0x02614f88();
					iVar25 = uVar3 << 1;
					pUVar10 =  func_0x02614ff8(UnityEngine_Vector3___TypeInfo,iVar25);
					value = func_0x02614ff8(UnityEngine_Vector2___TypeInfo,iVar25);
					__this_02 =  func_0x02615454(System_Collections_Generic_List<int>_TypeInfo);
					System_Collections_Generic_List<int>.ctor(__this_02, Method_System_Collections_Generic_List<int>__ctor__);
					uVar4 = uVar3 - 1;
					uVar24 = (ulong)uVar4;
					if (0 < (int)uVar3) {
						uVar2 = uVar4;
						if ((int)uVar4 < 2) {
							uVar2 = 1;
						}
						lVar21 = 0;
						lVar19 = 0;
						uVar26 = 0;
						uVar27 = 1;
						do {
							index_00 = (uint)uVar26;
							if (uVar26 < uVar24) {
								UVar39 = System_Collections_Generic_List<Vector3>.get_Item(__this_00,index_00 + 1,null);
								fVar32 = UVar39.z;
								fVar31 = UVar39.y;
								fVar37 = UVar39.x;
								index = index_00;
							}
							else {
								UVar39 = System_Collections_Generic_List<Vector3>.get_Item(__this_00,index_00,null);
								fVar32 = UVar39.z;
								fVar31 = UVar39.y;
								fVar37 = UVar39.x;
								index = index_00 - 1 & ((int)(index_00 - 1) >> 0x1f ^ 0xffffffffU);
							}
							UVar39 = System_Collections_Generic_List<Vector3>.get_Item(__this_00,index,null);
							fVar37 = fVar37 - UVar39.x;
							fVar31 = fVar31 - UVar39.y;
							fVar32 = fVar32 - UVar39.z;
							if (fVar37 * fVar37 + fVar31 * fVar31 + fVar32 * fVar32 < 1e-08) {
								fVar37 = (this.down).x;
								fVar31 = (this.down).y;
								fVar32 = (this.down).z;
							}
							UVar39 = System_Collections_Generic_List<Vector3>.get_Item(__this_01,index_00,null);
							if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							fVar34 = SQRT(fVar37 * fVar37 + fVar31 * fVar31 + fVar32 * fVar32);
							if (fVar34 <= 1e-05) {
								pIVar11 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
								fVar37 = *(float *)&pIVar11.interfaceType;
								fVar31 = *(float *)((long)&pIVar11.interfaceType + 4);
								fVar32 = (float)pIVar11.offset;
							}
							else {
								fVar37 = fVar37 / fVar34;
								fVar31 = fVar31 / fVar34;
								fVar32 = fVar32 / fVar34;
							}
							if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							fVar34 = UVar39.y * fVar32 - UVar39.z * fVar31;
							fVar32 = UVar39.z * fVar37 - UVar39.x * fVar32;
							fVar37 = UVar39.x * fVar31 - UVar39.y * fVar37;
							fVar31 = SQRT(fVar37 * fVar37 + fVar34 * fVar34 + fVar32 * fVar32);
							if (fVar31 <= 1e-05) {
								pIVar11 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
								fVar34 = *(float *)&pIVar11.interfaceType;
								fVar32 = *(float *)((long)&pIVar11.interfaceType + 4);
								fVar37 = (float)pIVar11.offset;
							}
							else {
								fVar34 = fVar34 / fVar31;
								fVar32 = fVar32 / fVar31;
								fVar37 = fVar37 / fVar31;
							}
							fVar33 = (float)(int)index_00 / (float)(int)uVar2;
							fVar31 = 0.0;
							if ((0.0 <= fVar33) && (fVar31 = fVar33, 1.0 < fVar33)) {
								fVar31 = 1.0;
							}
							pUVar18 = this.runP;
							fVar35 = 1.0;
							if (uStack_b4 != 0) {
								fVar35 = 0.82;
							}
							if (pUVar18 == null) goto LAB_02abdf0c;
							if ((uint)pUVar18.Length <= uStack_b4) goto LAB_02abdf10;
							pUVar22 = pUVar18[(int)uStack_b4];
							UVar39 = System_Collections_Generic_List<Vector3>.get_Item(__this_00,index_00,null);
							point_00.x = UVar39.x - start.x;
							point_00.y = UVar39.y - start.y;
							point_00.z = UVar39.z - start.z;
							UVar39 = UnityEngine_Quaternion.op_Multiply(inv,point_00);
							if (pUVar22 == null) goto LAB_02abdf0c;
							if ((uint)pUVar22.Length <= uVar26) goto LAB_02abdf10;
							*(float *)((long)&pUVar22[0].x + lVar21) = UVar39.x;
							*(float *)((long)&pUVar22[0].y + lVar21) = UVar39.y;
							*(float *)((long)&pUVar22[0].z + lVar21) = UVar39.z;
							pUVar18 = this.runW;
							if (pUVar18 == null) goto LAB_02abdf0c;
							if ((uint)pUVar18.Length <= uStack_b4) goto LAB_02abdf10;
							pUVar22 = pUVar18[(int)uStack_b4];
							point_01.y = fVar32;
							point_01.x = fVar34;
							point_01.z = fVar37;
							UVar39 = UnityEngine_Quaternion.op_Multiply(inv,point_01);
							if (pUVar22 == null) goto LAB_02abdf0c;
							if ((uint)pUVar22.Length <= uVar26) goto LAB_02abdf10;
							fVar35 = (fVar31 * -0.0029000002 + 0.0062) * fVar35;
							*(float *)((long)&pUVar22[0].x + lVar21) = fVar35 * UVar39.x;
							*(float *)((long)&pUVar22[0].y + lVar21) = fVar35 * UVar39.y;
							*(float *)((long)&pUVar22[0].z + lVar21) = fVar35 * UVar39.z;
							pUVar18 = this.runP;
							if (pUVar18 == null) goto LAB_02abdf0c;
							if ((uint)pUVar18.Length <= uStack_b4) goto LAB_02abdf10;
							pUVar22 = pUVar18[(int)uStack_b4];
							if (pUVar22 == null) goto LAB_02abdf0c;
							if ((uint)pUVar22.Length <= uVar26) goto LAB_02abdf10;
							pUVar18 = this.runW;
							if (pUVar18 == null) goto LAB_02abdf0c;
							if ((uint)pUVar18.Length <= uStack_b4) goto LAB_02abdf10;
							pUVar16 = pUVar18[(int)uStack_b4];
							if (pUVar16 == null) goto LAB_02abdf0c;
							if ((uint)pUVar16.Length <= uVar26) goto LAB_02abdf10;
							if (pUVar10 == null) goto LAB_02abdf0c;
							if ((ulong)(uint)pUVar10.Length <= uVar27 - 1) goto LAB_02abdf10;
							uVar29 = *(undefined8 *)((long)&pUVar22[0].x + lVar21);
							uVar30 = *(undefined8 *)((long)&pUVar16[0].x + lVar21);
							fVar37 = *(float *)((long)&pUVar22[0].z + lVar21);
							fVar31 = *(float *)((long)&pUVar16[0].z + lVar21);
							iVar15 = (int)((ulong)lVar19 >> 0x20);
							pUVar10[iVar15].x = (float)uVar29 - (float)uVar30;
							pUVar10[iVar15].y = (float)((ulong)uVar29 >> 0x20) - (float)((ulong)uVar30 >> 0x20);
							pUVar10[iVar15].z = fVar37 - fVar31;
							pUVar18 = this.runP;
							if (pUVar18 == null) goto LAB_02abdf0c;
							if ((uint)pUVar18.Length <= uStack_b4) goto LAB_02abdf10;
							pUVar22 = pUVar18[(int)uStack_b4];
							if (pUVar22 == null) goto LAB_02abdf0c;
							if ((uint)pUVar22.Length <= uVar26) goto LAB_02abdf10;
							pUVar18 = this.runW;
							if (pUVar18 == null) goto LAB_02abdf0c;
							if ((uint)pUVar18.Length <= uStack_b4) goto LAB_02abdf10;
							pUVar16 = pUVar18[(int)uStack_b4];
							if (pUVar16 == null) goto LAB_02abdf0c;
							if (((uint)pUVar16.Length <= uVar26) || ((uint)pUVar10.Length <= uVar27)) goto LAB_02abdf10;
							uVar29 = *(undefined8 *)((long)&pUVar22[0].x + lVar21);
							uVar30 = *(undefined8 *)((long)&pUVar16[0].x + lVar21);
							fVar37 = *(float *)((long)&pUVar22[0].z + lVar21);
							fVar31 = *(float *)((long)&pUVar16[0].z + lVar21);
							lVar17 = lVar19 + 0x100000000 >> 0x20;
							iVar15 = (int)((ulong)(lVar19 + 0x100000000) >> 0x20);
							pUVar10[iVar15].x = (float)uVar29 + (float)uVar30;
							pUVar10[iVar15].y = (float)((ulong)uVar29 >> 0x20) + (float)((ulong)uVar30 >> 0x20);
							pUVar10[iVar15].z = fVar37 + fVar31;
							if (value == null) goto LAB_02abdf0c;
							if ((ulong)(uint)value.Length <= uVar27 - 1) goto LAB_02abdf10;
							value[lVar19 >> 0x20].x = 0.0;
							uVar5 = value.Length;
							value[lVar19 >> 0x20].y = 1.0 - fVar33;
							if ((uint)uVar5 <= uVar27) goto LAB_02abdf10;
							lVar21 = lVar21 + 0xc;
							lVar19 = lVar19 + 0x200000000;
							uVar27 = uVar27 + 2;
							uVar26 = uVar26 + 1;
							value[lVar17].y = 1.0 - fVar33;
							value[lVar17].x = 1.0;
						} while (uVar23 * 0xc != lVar21);
					}
					if (0 < (int)uVar4) {
						if (__this_02 == null) goto LAB_02abdf0c;
						iVar15 = 1;
						do {
							pMVar6 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar12 = __this_02._items;
							__this_02._version = __this_02._version + 1;
							if (pSVar12 == null) goto LAB_02abdf0c;
							uVar4 = __this_02._size;
							if (uVar4 < (uint)pSVar12.Length) {
								__this_02._size = uVar4 + 1;
								if ((uint)pSVar12.Length <= uVar4) goto LAB_02abdf10;
								pSVar12[(int)uVar4] = iVar15 + -1;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_02,iVar15 + -1, *(MethodInfo_34DA930 **)(*(long *)(pMVar6 + 0x38) + 0x58));
							}
							pMVar6 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar12 = __this_02._items;
							__this_02._version = __this_02._version + 1;
							if (pSVar12 == null) goto LAB_02abdf0c;
							uVar4 = __this_02._size;
							item = iVar15 + 1;
							if (uVar4 < (uint)pSVar12.Length) {
								__this_02._size = uVar4 + 1;
								if ((uint)pSVar12.Length <= uVar4) goto LAB_02abdf10;
								pSVar12[(int)uVar4] = item;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_02,item,*(MethodInfo_34DA930 **)(*(long *)(pMVar6 + 0x38) + 0x58));
							}
							pMVar6 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar12 = __this_02._items;
							__this_02._version = __this_02._version + 1;
							if (pSVar12 == null) goto LAB_02abdf0c;
							uVar4 = __this_02._size;
							if (uVar4 < (uint)pSVar12.Length) {
								__this_02._size = uVar4 + 1;
								if ((uint)pSVar12.Length <= uVar4) goto LAB_02abdf10;
								pSVar12[(int)uVar4] = iVar15;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_02,iVar15,*(MethodInfo_34DA930 **)(*(long *)(pMVar6 + 0x38) + 0x58));
							}
							pMVar6 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar12 = __this_02._items;
							__this_02._version = __this_02._version + 1;
							if (pSVar12 == null) goto LAB_02abdf0c;
							uVar4 = __this_02._size;
							if (uVar4 < (uint)pSVar12.Length) {
								__this_02._size = uVar4 + 1;
								if ((uint)pSVar12.Length <= uVar4) goto LAB_02abdf10;
								pSVar12[(int)uVar4] = iVar15;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_02,iVar15,*(MethodInfo_34DA930 **)(*(long *)(pMVar6 + 0x38) + 0x58));
							}
							pMVar6 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar12 = __this_02._items;
							__this_02._version = __this_02._version + 1;
							if (pSVar12 == null) goto LAB_02abdf0c;
							uVar4 = __this_02._size;
							if (uVar4 < (uint)pSVar12.Length) {
								__this_02._size = uVar4 + 1;
								if ((uint)pSVar12.Length <= uVar4) goto LAB_02abdf10;
								pSVar12[(int)uVar4] = item;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_02,item,*(MethodInfo_34DA930 **)(*(long *)(pMVar6 + 0x38) + 0x58));
							}
							pMVar6 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar12 = __this_02._items;
							__this_02._version = __this_02._version + 1;
							if (pSVar12 == null) goto LAB_02abdf0c;
							uVar4 = __this_02._size;
							if (uVar4 < (uint)pSVar12.Length) {
								__this_02._size = uVar4 + 1;
								if ((uint)pSVar12.Length <= uVar4) goto LAB_02abdf10;
								pSVar12[(int)uVar4] = iVar15 + 2;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_02,iVar15 + 2, *(MethodInfo_34DA930 **)(*(long *)(pMVar6 + 0x38) + 0x58));
							}
							uVar4 = (int)uVar24 - 1;
							uVar24 = (ulong)uVar4;
							iVar15 = iVar15 + 2;
						} while (uVar4 != 0);
					}
					__this_03 = func_0x02615454(UnityEngine_Mesh_TypeInfo);
					UnityEngine_Mesh.ctor(__this_03);
					if (__this_03 != null) {
						UnityEngine_Object.set_name(__this_03,"WoundRun");
						UnityEngine_Mesh.set_vertices(__this_03,pUVar10);
						UnityEngine_Mesh.set_uv(__this_03,value);
						UnityEngine_Mesh.SetTriangles(__this_03,__this_02,0);
						value_00 =  func_0x02614ff8(UnityEngine_Color32___TypeInfo,iVar25);
						UnityEngine_Mesh.set_colors32(__this_03,value_00);
						pIVar11 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						UStack_fc.x = (float)*(undefined8 *)&pIVar11.field_0xc * 0.6 * 0.5;
						UStack_fc.y = (float)((ulong)*(undefined8 *)&pIVar11.field_0xc >> 0x20) * 0.6 * 0.5;
						UStack_fc.z = *(float *)((long)&pIVar11[1].interfaceType + 4) * 0.6 * 0.5;
						pIStack_108 = pIVar11.interfaceType;
						fStack_100 = (float)pIVar11.offset;
						UnityEngine_Mesh.set_bounds(__this_03,&pIStack_108);
						UnityEngine_Mesh.MarkDynamic(__this_03);
						pUVar13 = this.runM;
						if (pUVar13 != null) {
							if ((uint)pUVar13.Length <= uStack_b4) goto LAB_02abdf10;
							pUVar13[(int)uStack_b4] = __this_03;
							func_0x02614f88(pUVar13.m_Items + (int)uStack_b4,__this_03);
							uVar4 = uStack_b4;
							pUVar20 = this.runR;
							lVar21 = (long)(int)uStack_b4;
							pSVar8 = System_Int32.ToString((int)&uStack_b4);
							pSVar8 = System_String.Concat("Run",pSVar8);
							if (*(int *)&SunsetCourt_GunWound_TypeInfo.field_0xdc == 0) {
								func_0x02615088(SunsetCourt_GunWound_TypeInfo);
							}
							pUVar9 = SunsetCourt_GunWound.MakeRenderer(this,pSVar8,__this_03, *(UnityEngine_Material_o **) &SunsetCourt_GunWound_TypeInfo.interfaceOffsets.offset,in_x4);
							if (pUVar20 != null) {
								if ((uint)pUVar20.Length <= uVar4) goto LAB_02abdf10;
								pUVar20[lVar21] = pUVar9;
								func_0x02614f88(pUVar20.m_Items + lVar21,pUVar9);
								fVar37 = 0.0;
								if (1 < (int)uVar3) {
									lVar21 = 0x20;
									uVar24 = 1;
									do {
										pUVar18 = this.runP;
										if (pUVar18 == null) goto LAB_02abdf0c;
										if ((uint)pUVar18.Length <= uStack_b4) goto LAB_02abdf10;
										pUVar10 = pUVar18[(int)uStack_b4];
										if (pUVar10 == null) goto LAB_02abdf0c;
										if ((uint)pUVar10.Length <= uVar24) goto LAB_02abdf10;
										puVar1 = (undefined8 *)((long)pUVar10.m_Items + lVar21 + -0x20);
										fVar31 = *(float *)((long)puVar1 + 0x14);
										uVar29 = *(undefined8 *)((long)puVar1 + 0xc);
										uVar30 = *puVar1;
										fVar32 = *(float *)(puVar1 + 1);
										if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										fVar34 = (float)uVar29 - (float)uVar30;
										fVar33 = (float)((ulong)uVar29 >> 0x20) - (float)((ulong)uVar30 >> 0x20);
										fVar31 = fVar31 - fVar32;
										uVar24 = uVar24 + 1;
										lVar21 = lVar21 + 0xc;
										fVar37 = fVar37 + SQRT(fVar34 * fVar34 + fVar33 * fVar33 + fVar31 * fVar31);
									} while (uVar23 != uVar24);
								}
								pSVar14 = this.runLen;
								if (pSVar14 != null) {
									if ((uint)pSVar14.Length <= uStack_b4) goto LAB_02abdf10;
									pSVar14[(int)uStack_b4] = fVar37;
									if (1 < (int)uVar3) {
										return;
									}
									pUVar20 = this.runR;
									if (pUVar20 != null) {
										if ((uint)pUVar20.Length <= uStack_b4) goto LAB_02abdf10;
										if (pUVar20[(int)uStack_b4] != null) {
											UnityEngine_Renderer.set_enabled(pUVar20[(int)uStack_b4],false);
											return;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02abdf0c:
		ThrowNullReferenceException();
	}

	private ParticleSystem MakeParticles(string name, Material mat, int max, float gravity, ParticleSystemRenderMode mode)
	{
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		UnityEngine_ParticleSystem_o *__this_02;
		UnityEngine_Renderer_o *__this_03;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_170;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_150;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_130;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_110;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_f0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_d0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_b0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_88;
		UnityEngine_ParticleSystem_ShapeModule_o UStack_68;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_60;
		UnityEngine_ParticleSystem_MainModule_o UStack_58;

		__this_00 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,name);
		if (__this_00 != null) {
			__this_01 = UnityEngine_GameObject.get_transform(__this_00);
			parent = UnityEngine_Component.get_transform(this);
			if (__this_01 != null) {
				UnityEngine_Transform.SetParent(__this_01,parent,false);
				__this_02 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<ParticleSystem>__);
				if (__this_02 != null) {
					UnityEngine_ParticleSystem.Stop(__this_02,true,0);
					UStack_58 = UnityEngine_ParticleSystem.get_main(__this_02);
					UnityEngine_ParticleSystem_MainModule.set_playOnAwake(&UStack_58,false);
					UnityEngine_ParticleSystem_MainModule.set_loop(&UStack_58,true);
					UnityEngine_ParticleSystem_MainModule.set_duration(&UStack_58,6.0);
					UnityEngine_ParticleSystem_MainModule.set_simulationSpace(&UStack_58,1);
					UnityEngine_ParticleSystem_MainModule.set_maxParticles(&UStack_58,max);
					UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_88,gravity);
					UStack_b0.m_CurveMin = UStack_88.m_CurveMin;
					UStack_b0.m_Mode = UStack_88.m_Mode;
					UStack_b0.m_CurveMultiplier = UStack_88.m_CurveMultiplier;
					UStack_b0.m_ConstantMin = UStack_88.m_ConstantMin;
					UStack_b0.m_ConstantMax = UStack_88.m_ConstantMax;
					UStack_b0.m_CurveMax = UStack_88.m_CurveMax;
					UnityEngine_ParticleSystem_MainModule.set_gravityModifier(&UStack_58,&UStack_b0);
					UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_d0,1.0);
					UStack_f0.m_CurveMin = UStack_d0.m_CurveMin;
					UStack_f0.m_Mode = UStack_d0.m_Mode;
					UStack_f0.m_CurveMultiplier = UStack_d0.m_CurveMultiplier;
					UStack_f0.m_ConstantMin = UStack_d0.m_ConstantMin;
					UStack_f0.m_ConstantMax = UStack_d0.m_ConstantMax;
					UStack_f0.m_CurveMax = UStack_d0.m_CurveMax;
					UnityEngine_ParticleSystem_MainModule.set_startLifetime(&UStack_58,&UStack_f0);
					UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_110,0.0);
					UStack_130.m_CurveMin = UStack_110.m_CurveMin;
					UStack_130.m_Mode = UStack_110.m_Mode;
					UStack_130.m_CurveMultiplier = UStack_110.m_CurveMultiplier;
					UStack_130.m_ConstantMin = UStack_110.m_ConstantMin;
					UStack_130.m_ConstantMax = UStack_110.m_ConstantMax;
					UStack_130.m_CurveMax = UStack_110.m_CurveMax;
					UnityEngine_ParticleSystem_MainModule.set_startSpeed(&UStack_58,&UStack_130);
					UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_150,0.01);
					UStack_170.m_CurveMin = UStack_150.m_CurveMin;
					UStack_170.m_Mode = UStack_150.m_Mode;
					UStack_170.m_CurveMultiplier = UStack_150.m_CurveMultiplier;
					UStack_170.m_ConstantMin = UStack_150.m_ConstantMin;
					UStack_170.m_ConstantMax = UStack_150.m_ConstantMax;
					UStack_170.m_CurveMax = UStack_150.m_CurveMax;
					UnityEngine_ParticleSystem_MainModule.set_startSize(&UStack_58,&UStack_170);
					UStack_60 = UnityEngine_ParticleSystem.get_emission(__this_02);
					UnityEngine_ParticleSystem_EmissionModule.set_enabled(&UStack_60,false);
					UStack_68 = UnityEngine_ParticleSystem.get_shape(__this_02);
					UnityEngine_ParticleSystem_ShapeModule.set_enabled(&UStack_68,false);
					__this_03 =  UnityEngine_GameObject.GetComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_GetComponent<ParticleSystemRenderer>__);
					if (__this_03 != null) {
						UnityEngine_Renderer.set_sharedMaterial(__this_03,mat);
						UnityEngine_ParticleSystemRenderer.set_renderMode(__this_03,mode);
						UnityEngine_Renderer.set_shadowCastingMode(__this_03,0);
						UnityEngine_Renderer.set_receiveShadows(__this_03,false);
						UnityEngine_ParticleSystem.Play(__this_02);
						return __this_02;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private ParticleSystem MakeStain(Vector3 at)
	{
		UnityEngine_Vector3_o direction;
		bool bVar1;
		int variant;
		UnityEngine_Object_o *obj;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_ParticleSystem_o *__this_01;
		UnityEngine_ParticleSystem_Burst_array *bursts;
		UnityEngine_Gradient_o *__this_02;
		UnityEngine_GradientColorKey_array *colorKeys;
		UnityEngine_GradientAlphaKey_array *alphaKeys;
		UnityEngine_Renderer_o *__this_03;
		UnityEngine_Texture_o *tex;
		UnityEngine_Material_o *value;
		MethodInfo *extraout_x1;
		float fVar4;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Color_o min;
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		UnityEngine_Color_o max;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_3d0;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_390;
		UnityEngine_GradientAlphaKey_o UStack_358;
		UnityEngine_GradientAlphaKey_o UStack_350;
		UnityEngine_GradientAlphaKey_o UStack_348;
		UnityEngine_GradientColorKey_o UStack_340;
		UnityEngine_GradientColorKey_o UStack_328;
		UnityEngine_ParticleSystem_Burst_o UStack_310;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_2d0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_2b0;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_290;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_250;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_210;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_1f0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_1d0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_1b0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_190;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_170;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_150;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_130;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_110;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_e8;
		UnityEngine_ParticleSystem_ColorOverLifetimeModule_o UStack_c8;
		UnityEngine_ParticleSystem_ShapeModule_o UStack_c0;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_b8;
		UnityEngine_RaycastHit_o UStack_b0;
		UnityEngine_ParticleSystem_MainModule_o UStack_78;

		value_00.z = at.z;
		value_00.x = at.x;
		UStack_78.m_ParticleSystem = 0x0;
		UStack_b8.m_ParticleSystem = 0x0;
		UStack_b0.m_FaceID = 0;
		UStack_b0.m_Distance = 0.0;
		UStack_b0.m_Normal.y = 0.0;
		UStack_b0.m_Normal.z = 0.0;
		UStack_b0.m_Collider.m_rawData = 0;
		UStack_b0.m_UV.x = 0.0;
		UStack_b0.m_UV.y = 0.0;
		UStack_b0.m_Point.z = 0.0;
		UStack_b0.m_Normal.x = 0.0;
		UStack_b0.m_Point.x = 0.0;
		UStack_b0.m_Point.y = 0.0;
		direction = * ((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType + 4);
		UStack_c0.m_ParticleSystem = 0x0;
		UStack_c8.m_ParticleSystem = 0x0;
		if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Physics_TypeInfo,method);
		}
		bVar1 = UnityEngine_Physics.Raycast(at,direction,&UStack_b0,4.0,-5,1);
		fVar4 = UStack_b0.m_Point.y;
		if (!bVar1) {
			fVar4 = at.y + -4.0;
		}
		obj = func_0x02615454(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(obj,"BloodStain");
		if (obj != null) {
			pUVar2 = UnityEngine_GameObject.get_transform(obj);
			if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_GunFx_TypeInfo);
			}
			pUVar3 = SunsetCourt_GunFx.get_Root();
			if (pUVar2 != null) {
				UnityEngine_Transform.SetParent(pUVar2,pUVar3,false);
				__this_00 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(__this_00,"Floor");
				if (__this_00 != null) {
					pUVar2 = UnityEngine_GameObject.get_transform(__this_00);
					pUVar3 = UnityEngine_GameObject.get_transform(obj);
					if (pUVar2 != null) {
						UnityEngine_Transform.SetParent(pUVar2,pUVar3,false);
						value_00.y = fVar4 + 0.004;
						UnityEngine_Transform.set_position(pUVar2,value_00);
						UnityEngine_Transform.set_rotation(pUVar2,* UnityEngine_Quaternion_TypeInfo.interfaceOffsets);
						__this_01 =  UnityEngine_GameObject.AddComponent<__Canon>(obj,  Method_UnityEngine_GameObject_AddComponent<ParticleSystem>__);
						if (__this_01 != null) {
							UnityEngine_ParticleSystem.Stop(__this_01,true,0);
							UStack_78 = UnityEngine_ParticleSystem.get_main(__this_01);
							UnityEngine_ParticleSystem_MainModule.set_playOnAwake(&UStack_78,false);
							UnityEngine_ParticleSystem_MainModule.set_loop(&UStack_78,false);
							UnityEngine_ParticleSystem_MainModule.set_duration(&UStack_78,0.5);
							UnityEngine_ParticleSystem_MainModule.set_simulationSpace(&UStack_78,1);
							UnityEngine_ParticleSystem_MainModule.set_maxParticles(&UStack_78,0x8c);
							UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_e8,0.0);
							UStack_110.m_CurveMin = UStack_e8.m_CurveMin;
							UStack_110.m_Mode = UStack_e8.m_Mode;
							UStack_110.m_CurveMultiplier = UStack_e8.m_CurveMultiplier;
							UStack_110.m_ConstantMin = UStack_e8.m_ConstantMin;
							UStack_110.m_ConstantMax = UStack_e8.m_ConstantMax;
							UStack_110.m_CurveMax = UStack_e8.m_CurveMax;
							UnityEngine_ParticleSystem_MainModule.set_gravityModifier(&UStack_78,&UStack_110);
							UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_130,22.0);
							UStack_150.m_CurveMin = UStack_130.m_CurveMin;
							UStack_150.m_Mode = UStack_130.m_Mode;
							UStack_150.m_CurveMultiplier = UStack_130.m_CurveMultiplier;
							UStack_150.m_ConstantMin = UStack_130.m_ConstantMin;
							UStack_150.m_ConstantMax = UStack_130.m_ConstantMax;
							UStack_150.m_CurveMax = UStack_130.m_CurveMax;
							UnityEngine_ParticleSystem_MainModule.set_startLifetime(&UStack_78,&UStack_150);
							UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_170,0.0);
							UStack_190.m_CurveMin = UStack_170.m_CurveMin;
							UStack_190.m_Mode = UStack_170.m_Mode;
							UStack_190.m_CurveMultiplier = UStack_170.m_CurveMultiplier;
							UStack_190.m_ConstantMin = UStack_170.m_ConstantMin;
							UStack_190.m_ConstantMax = UStack_170.m_ConstantMax;
							UStack_190.m_CurveMax = UStack_170.m_CurveMax;
							UnityEngine_ParticleSystem_MainModule.set_startSpeed(&UStack_78,&UStack_190);
							UStack_1b0.m_CurveMin = 0x0;
							UStack_1b0.m_Mode = 0;
							UStack_1b0.m_CurveMultiplier = 0.0;
							UStack_1b0.m_ConstantMin = 0.0;
							UStack_1b0.m_ConstantMax = 0.0;
							UStack_1b0.m_CurveMax = 0x0;
							UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_1b0,0.035,0.095);
							UStack_1d0.m_CurveMin = UStack_1b0.m_CurveMin;
							UStack_1d0.m_Mode = UStack_1b0.m_Mode;
							UStack_1d0.m_CurveMultiplier = UStack_1b0.m_CurveMultiplier;
							UStack_1d0.m_ConstantMin = UStack_1b0.m_ConstantMin;
							UStack_1d0.m_ConstantMax = UStack_1b0.m_ConstantMax;
							UStack_1d0.m_CurveMax = UStack_1b0.m_CurveMax;
							UnityEngine_ParticleSystem_MainModule.set_startSize(&UStack_78,&UStack_1d0);
							UStack_1f0.m_CurveMin = 0x0;
							UStack_1f0.m_Mode = 0;
							UStack_1f0.m_CurveMultiplier = 0.0;
							UStack_1f0.m_ConstantMin = 0.0;
							UStack_1f0.m_ConstantMax = 0.0;
							UStack_1f0.m_CurveMax = 0x0;
							UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_1f0,0.0,6.2831855);
							UStack_210.m_CurveMin = UStack_1f0.m_CurveMin;
							UStack_210.m_Mode = UStack_1f0.m_Mode;
							UStack_210.m_CurveMultiplier = UStack_1f0.m_CurveMultiplier;
							UStack_210.m_ConstantMin = UStack_1f0.m_ConstantMin;
							UStack_210.m_ConstantMax = UStack_1f0.m_ConstantMax;
							UStack_210.m_CurveMax = UStack_1f0.m_CurveMax;
							UnityEngine_ParticleSystem_MainModule.set_startRotation(&UStack_78,&UStack_210);
							UStack_250.m_ColorMin.r = 0.0;
							UStack_250.m_ColorMin.g = 0.0;
							UStack_250.m_GradientMax = 0x0;
							UStack_250.m_ColorMax.r = 0.0;
							UStack_250.m_ColorMax.g = 0.0;
							UStack_250.m_ColorMin.b = 0.0;
							UStack_250.m_ColorMin.a = 0.0;
							UStack_250.m_GradientMin = 0x0;
							UStack_250.m_Mode = 0;
							UStack_250._4_4_ = 0;
							UStack_250.m_ColorMax.b = 0.0;
							UStack_250.m_ColorMax.a = 0.0;
							min.b = 0.03;
							min.a = 0.95;
							min.r = 0.5;
							min.g = 0.02;
							max.b = 0.02;
							max.a = 0.95;
							max.r = 0.3;
							max.g = 0.01;
							UnityEngine_ParticleSystem_MinMaxGradient.ctor(&UStack_250,min,max);
							UStack_290.m_GradientMin = UStack_250.m_GradientMin;
							UStack_290.m_Mode = UStack_250.m_Mode;
							UStack_290._4_4_ = UStack_250._4_4_;
							UStack_290.m_ColorMin.r = UStack_250.m_ColorMin.r;
							UStack_290.m_ColorMin.g = UStack_250.m_ColorMin.g;
							UStack_290.m_GradientMax = UStack_250.m_GradientMax;
							UStack_290.m_ColorMax.r = UStack_250.m_ColorMax.r;
							UStack_290.m_ColorMax.g = UStack_250.m_ColorMax.g;
							UStack_290.m_ColorMin.b = UStack_250.m_ColorMin.b;
							UStack_290.m_ColorMin.a = UStack_250.m_ColorMin.a;
							UStack_290.m_ColorMax.b = UStack_250.m_ColorMax.b;
							UStack_290.m_ColorMax.a = UStack_250.m_ColorMax.a;
							UnityEngine_ParticleSystem_MainModule.set_startColor(&UStack_78,&UStack_290);
							UStack_b8 = UnityEngine_ParticleSystem.get_emission(__this_01);
							UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_2b0,0.0);
							UStack_2d0.m_CurveMin = UStack_2b0.m_CurveMin;
							UStack_2d0.m_Mode = UStack_2b0.m_Mode;
							UStack_2d0.m_CurveMultiplier = UStack_2b0.m_CurveMultiplier;
							UStack_2d0.m_ConstantMin = UStack_2b0.m_ConstantMin;
							UStack_2d0.m_ConstantMax = UStack_2b0.m_ConstantMax;
							UStack_2d0.m_CurveMax = UStack_2b0.m_CurveMax;
							UnityEngine_ParticleSystem_EmissionModule.set_rateOverTime(&UStack_b8,&UStack_2d0);
							bursts =  func_0x02614ff8(UnityEngine_ParticleSystem_Burst___TypeInfo,1);
							UStack_310.m_InvProbability = 0.0;
							UStack_310._52_4_ = 0;
							UStack_310.m_Count.m_CurveMax = 0;
							UStack_310.m_Count.m_CurveMin = 0;
							UStack_310.m_RepeatCount = 0;
							UStack_310.m_RepeatInterval = 0.0;
							UStack_310.m_Count.m_ConstantMin = 0.0;
							UStack_310.m_Count.m_ConstantMax = 0.0;
							UStack_310.m_Count.m_Mode = 0;
							UStack_310.m_Count.m_CurveMultiplier = 0.0;
							UStack_310.m_Time = 0.0;
							UStack_310._4_4_ = 0;
							UnityEngine_ParticleSystem_Burst.ctor(&UStack_310,0.0,1);
							if (bursts != null) {
								if (*(int *)(bursts + 0x18) != 0) {
									*(undefined8 *)(bursts + 0x50) = UStack_310._48_8_;
									*(undefined8 *)(bursts + 0x48) = UStack_310._40_8_;
									*(undefined8 *)(bursts + 0x40) = UStack_310.m_Count._24_8_;
									*(undefined8 *)(bursts + 0x28) = UStack_310.m_Count._0_8_;
									*(undefined8 *)(bursts + 0x20) = UStack_310._0_8_;
									*(longlong *)(bursts + 0x38) = UStack_310.m_Count.m_CurveMax;
									*(longlong *)(bursts + 0x30) = UStack_310.m_Count.m_CurveMin;
									UnityEngine_ParticleSystem_EmissionModule.SetBursts(&UStack_b8,bursts);
									UStack_c0 = UnityEngine_ParticleSystem.get_shape(__this_01);
									UnityEngine_ParticleSystem_ShapeModule.set_enabled(&UStack_c0,false);
									UStack_c8 = UnityEngine_ParticleSystem.get_colorOverLifetime(__this_01);
									UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_enabled(&UStack_c8,true);
									__this_02 = func_0x02615454(UnityEngine_Gradient_TypeInfo);
									UnityEngine_Gradient.ctor(__this_02);
									colorKeys =  func_0x02614ff8(UnityEngine_GradientColorKey___TypeInfo,2);
									UStack_328.color.r = 0.0;
									UStack_328.color.g = 0.0;
									UStack_328.color.b = 0.0;
									UStack_328.color.a = 0.0;
									UStack_328.time = 0.0;
									col.b = 1.0;
									col.a = 1.0;
									col.r = 1.0;
									col.g = 1.0;
									UnityEngine_GradientColorKey.ctor(&UStack_328,col,0.0);
									if (colorKeys == null) goto LAB_02abe9cc;
									if (*(int *)(colorKeys + 0x18) != 0) {
										*(float *)(colorKeys + 0x30) = UStack_328.time;
										*(undefined8 *)(colorKeys + 0x28) = UStack_328.color._8_8_;
										*(undefined8 *)(colorKeys + 0x20) = UStack_328.color._0_8_;
										UStack_340.color.r = 0.0;
										UStack_340.color.g = 0.0;
										UStack_340.color.b = 0.0;
										UStack_340.color.a = 0.0;
										UStack_340.time = 0.0;
										col_00.b = 0.5;
										col_00.a = 1.0;
										col_00.r = 0.6;
										col_00.g = 0.5;
										UnityEngine_GradientColorKey.ctor(&UStack_340,col_00,1.0);
										if ((*(uint *)(colorKeys + 0x18) & 0xfffffffe) != 0) {
											*(float *)(colorKeys + 0x44) = UStack_340.time;
											*(undefined8 *)(colorKeys + 0x3c) = UStack_340.color._8_8_;
											*(undefined8 *)(colorKeys + 0x34) = UStack_340.color._0_8_;
											alphaKeys =  func_0x02614ff8(UnityEngine_GradientAlphaKey___TypeInfo,3);
											UStack_348.alpha = 0.0;
											UStack_348.time = 0.0;
											UnityEngine_GradientAlphaKey.ctor(&UStack_348,1.0,0.0);
											if (alphaKeys == null) goto LAB_02abe9cc;
											if (*(int *)(alphaKeys + 0x18) != 0) {
												*(alphaKeys + 0x20) = UStack_348;
												UStack_350.alpha = 0.0;
												UStack_350.time = 0.0;
												UnityEngine_GradientAlphaKey.ctor(&UStack_350,1.0,0.85);
												if ((*(uint *)(alphaKeys + 0x18) & 0xfffffffe) != 0) {
													*(alphaKeys + 0x28) = UStack_350;
													UStack_358.alpha = 0.0;
													UStack_358.time = 0.0;
													UnityEngine_GradientAlphaKey.ctor(&UStack_358,0.0,1.0);
													if (2 < *(uint *)(alphaKeys + 0x18)) {
														*(alphaKeys + 0x30) = UStack_358;
														if (__this_02 != null) {
															UnityEngine_Gradient.SetKeys(__this_02,colorKeys,alphaKeys);
															UnityEngine_ParticleSystem_MinMaxGradient.op_Implicit(&UStack_390,__this_02);
															UStack_3d0.m_GradientMin = UStack_390.m_GradientMin;
															UStack_3d0.m_Mode = UStack_390.m_Mode;
															UStack_3d0._4_4_ = UStack_390._4_4_;
															UStack_3d0.m_ColorMin.r = UStack_390.m_ColorMin.r;
															UStack_3d0.m_ColorMin.g = UStack_390.m_ColorMin.g;
															UStack_3d0.m_GradientMax = UStack_390.m_GradientMax;
															UStack_3d0.m_ColorMax.r = UStack_390.m_ColorMax.r;
															UStack_3d0.m_ColorMax.g = UStack_390.m_ColorMax.g;
															UStack_3d0.m_ColorMin.b = UStack_390.m_ColorMin.b;
															UStack_3d0.m_ColorMin.a = UStack_390.m_ColorMin.a;
															UStack_3d0.m_ColorMax.b = UStack_390.m_ColorMax.b;
															UStack_3d0.m_ColorMax.a = UStack_390.m_ColorMax.a;
															UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_color(&UStack_c8,&UStack_3d0);
															__this_03 =  UnityEngine_GameObject.GetComponent<__Canon>(obj, 

																										Method_UnityEngine_GameObject_GetComponent<ParticleSystemRenderer>__);
															variant = UnityEngine_Random.Range(0,3);
															tex =  SunsetCourt_GunFx.Stain(variant);
															value = SunsetCourt_GunFx.Mat(tex,false,true,0xbae);
															if (__this_03 != null) {
																UnityEngine_Renderer.set_sharedMaterial(__this_03,value);
																UnityEngine_ParticleSystemRenderer.set_renderMode(__this_03,2);
																UnityEngine_Renderer.set_shadowCastingMode(__this_03,0);
																UnityEngine_Renderer.set_receiveShadows(__this_03,false);
																if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
																	func_0x02615088();
																}
																UnityEngine_Object.Destroy(obj,30.0);
																return __this_01;
															}
														}
														goto LAB_02abe9cc;
													}
												}
											}
										}
									}
								}
								ThrowIndexOutOfRangeException();
							}
						}
					}
				}
			}
		}
		LAB_02abe9cc:
		ThrowNullReferenceException();
	}

	private void Burst(Vector3 shotDir, int count, float minSpeed, float maxSpeed, bool blowback)
	{
		UnityEngine_Transform_o *__this_00;
		MethodInfo *method_00;
		Il2CppRuntimeInterfaceOffsetPair *pIVar1;
		float fVar2;
		float size;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o at;
		UnityEngine_Vector3_o UStack_98;
		UnityEngine_Vector3_o UStack_8c;

		if (0 < count) {
			do {
				fVar6 = (this.n).x;
				fVar8 = (this.n).y;
				fVar7 = (this.n).z;
				if (blowback) {
					fVar2 = UnityEngine_Random.Range(0.2,0.6);
					UStack_98.x = -shotDir.x;
					UStack_98.y = -shotDir.y;
					UStack_98.z = -shotDir.z;
					UStack_8c.x = fVar6;
					UStack_8c.y = fVar8;
					UStack_8c.z = fVar7;
					UVar9 = UnityEngine_Vector3.Internal_Slerp(&UStack_8c,&UStack_98,fVar2);
					fVar7 = UVar9.z;
					fVar8 = UVar9.y;
					fVar6 = UVar9.x;
				}
				UVar9 = UnityEngine_Random.get_insideUnitSphere();
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar6 = fVar6 + UVar9.x * 0.45;
				fVar8 = fVar8 + UVar9.y * 0.45;
				fVar7 = fVar7 + UVar9.z * 0.45;
				fVar2 = SQRT(fVar7 * fVar7 + fVar6 * fVar6 + fVar8 * fVar8);
				if (fVar2 <= 1e-05) {
					pIVar1 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
					fVar6 = *(float *)&pIVar1.interfaceType;
					fVar8 = *(float *)((long)&pIVar1.interfaceType + 4);
					fVar7 = (float)pIVar1.offset;
				}
				else {
					fVar6 = fVar6 / fVar2;
					fVar8 = fVar8 / fVar2;
					fVar7 = fVar7 / fVar2;
				}
				__this_00 = UnityEngine_Component.get_transform(this);
				UVar9 = UnityEngine_Transform.get_position(__this_00);
				fVar3 = (this.n).x;
				fVar4 = (this.n).y;
				fVar5 = (this.n).z;
				fVar2 = UnityEngine_Random.Range(minSpeed,maxSpeed);
				size = UnityEngine_Random.Range(0.006,0.014);
				at.y = UVar9.y + fVar4 * 0.004;
				at.x = UVar9.x + fVar3 * 0.004;
				at.z = UVar9.z + fVar5 * 0.004;
				UVar9.y = fVar8 * fVar2;
				UVar9.x = fVar6 * fVar2;
				UVar9.z = fVar7 * fVar2;
				SunsetCourt_GunWound.Drop(this,at,UVar9,size,method_00);
				count = count + -1;
			} while (count != 0);
		}
		return;
	}

	private void Drop(Vector3 at, Vector3 v, float size)
	{
		bool bVar1;
		ulong uVar2;
		MethodInfo *extraout_x1;
		UnityEngine_ParticleSystem_o *pUVar3;
		float fVar4;
		float fVar5;
		UnityEngine_ParticleSystem_EmitParams_o UStack_180;

		pUVar3 = this.blood;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
		if (!bVar1) {
			func_0x05c33a50(&UStack_180.m_StartLifetimeSet,0,0x90);
			UnityEngine_ParticleSystem_EmitParams.set_position(&UStack_180.m_StartLifetimeSet,at);
			UnityEngine_ParticleSystem_EmitParams.set_velocity(&UStack_180.m_StartLifetimeSet,v);
			UnityEngine_ParticleSystem_EmitParams.set_startSize(&UStack_180.m_StartLifetimeSet,size);
			UnityEngine_ParticleSystem_EmitParams.set_startLifetime(&UStack_180.m_StartLifetimeSet,1.6);
			fVar4 = UnityEngine_Random.get_value();
			fVar5 = 0.0;
			if ((0.0 <= fVar4) && (fVar5 = fVar4, 1.0 < fVar4)) {
				fVar5 = 1.0;
			}
			uVar2 = func_0x02793148(fVar5 * -0.22999999 + 0.5,fVar5 * -0.011999999 + 0.02, fVar5 * -0.015 + 0.03,fVar5 * 0.0 + 1.0,0);
			UnityEngine_ParticleSystem_EmitParams.set_startColor(&UStack_180.m_StartLifetimeSet, (UnityEngine_Color32_o)(uVar2 & 0xffffffff));
			pUVar3 = this.blood;
			func_0x05c33a00(&UStack_180,&UStack_180.m_StartLifetimeSet,0x90);
			UnityEngine_ParticleSystem.Emit(pUVar3,&UStack_180,1);
		}
		return;
	}

	private void LateUpdate()
	{
		long lVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		char cVar5;
		undefined8 uVar6;
		undefined8 uVar7;
		bool bVar8;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Color32_array *value;
		Il2CppClass *__this_01;
		UnityEngine_Object_o *obj;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		uint uVar9;
		UnityEngine_Mesh_array *pUVar10;
		UnityEngine_MeshRenderer_array *pUVar11;
		UnityEngine_Vector3_array_array *pUVar12;
		ulong uVar13;
		UnityEngine_Vector3_array *pUVar14;
		long lVar15;
		ulong uVar16;
		int iVar17;
		UnityEngine_ParticleSystem_o *pUVar18;
		UnityEngine_Transform_o *pUVar19;
		UnityEngine_MaterialPropertyBlock_o *__this_02;
		ulong uVar20;
		ulong uVar21;
		float fVar22;
		float fVar23;
		double dVar24;
		float fVar25;
		float fVar26;
		undefined8 uVar27;
		float fVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		undefined4 uVar34;
		undefined4 uVar35;
		double dVar36;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o UVar37;
		UnityEngine_Vector3_o at;
		UnityEngine_Vector3_o UVar38;
		UnityEngine_Quaternion_o UVar39;
		UnityEngine_Color_o value_02;
		UnityEngine_Vector3_o v;
		undefined1 auStack_180 [136];
		float fStack_f8;
		float fStack_f4;
		float fStack_f0;
		float fStack_ec;
		float fStack_e8;
		float fStack_e4;
		float fStack_e0;
		float fStack_dc;
		float fStack_d8;
		float fStack_d4;
		float fStack_d0;
		float fStack_cc;
		undefined8 uStack_c8;
		undefined1 auStack_c0 [24];
		double dStack_a8;

		pUVar19 = this.anchor;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar8 = UnityEngine_Object.op_Equality(pUVar19,null);
		if (!bVar8) {
			if ((this.anchor == null) || (__this_00 = UnityEngine_Component.get_gameObject(this.anchor), __this_00 == null)) goto LAB_02ac05d0;
			bVar8 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
			if (bVar8) {
				pUVar19 = UnityEngine_Component.get_transform(this);
				if (this.anchor == null) goto LAB_02ac05d0;
				UVar37 = UnityEngine_Transform.TransformPoint(this.anchor,this.lp);
				if (this.anchor == null) goto LAB_02ac05d0;
				UVar39 = UnityEngine_Transform.get_rotation(this.anchor);
				fVar26 = UVar39.w;
				fVar25 = UVar39.z;
				fVar23 = UVar39.y;
				fVar22 = UVar39.x;
				if (pUVar19 == null) goto LAB_02ac05d0;
				fVar28 = (this.lr).x;
				fVar33 = (this.lr).y;
				fVar32 = (this.lr).z;
				fVar31 = (this.lr).w;
				UVar39.w = ((fVar26 * fVar31 - fVar22 * fVar28) - fVar23 * fVar33) - fVar25 * fVar32;
				UVar39.z = (fVar22 * fVar33 + fVar25 * fVar31 + fVar26 * fVar32) - fVar23 * fVar28;
				UVar39.y = (fVar25 * fVar28 + fVar23 * fVar31 + fVar26 * fVar33) - fVar22 * fVar32;
				UVar39.x = (fVar22 * fVar31 + fVar26 * fVar28 + fVar23 * fVar32) - fVar25 * fVar33;
				UnityEngine_Transform.SetPositionAndRotation(pUVar19,UVar37,UVar39);
				fVar22 = UnityEngine_Time.get_deltaTime();
				fVar23 = fVar22 + this.age;
				this.age = fVar23;
				if (5.0 <= fVar23) goto LAB_02ac0374;
				fVar25 = (fVar23 + -3.2) / 1.8;
				fVar23 = 0.0;
				if ((0.0 <= fVar25) && (fVar23 = 1.0, fVar25 <= 1.0)) {
					fVar23 = fVar25;
				}
				fVar25 = fVar23 * fVar23 * 3.0 - fVar23 * fVar23 * (fVar23 + fVar23);
				fVar25 = fVar25 + (1.0 - fVar25) * 0.0;
				fVar26 = fVar25 * -0.96 + 1.0;
				fVar23 = 0.02;
				if (0.02 <= fVar26) {
					fVar23 = fVar26;
				}
				fVar26 = 0.0;
				if ((0.0 <= fVar25) && (fVar26 = fVar25, 1.0 < fVar25)) {
					fVar26 = 1.0;
				}
				if (this.lipT == null) goto LAB_02ac05d0;
				auStack_180._120_4_ = 0.02;
				UVar37.x = this.size * fVar23;
				UVar37.z = fVar26 * -0.9 + 1.0;
				UVar37.y = UVar37.x;
				UnityEngine_Transform.set_localScale(this.lipT,UVar37);
				if (this.diskT == null) goto LAB_02ac05d0;
				UVar38.x = fVar23 * this.size;
				UVar38.y = UVar38.x;
				UVar38.z = 1.0;
				UnityEngine_Transform.set_localScale(this.diskT,UVar38);
				fVar26 = this.age;
				fVar28 = fVar26 / 0.12;
				fVar23 = 0.0;
				if ((0.0 <= fVar28) && (fVar23 = fVar28, 1.0 < fVar28)) {
					fVar23 = 1.0;
				}
				__this_02 = this.haloBlock;
				if (*(int *)&SunsetCourt_GunWound_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					fVar26 = this.age;
				}
				fVar26 = fVar26 / 5.0;
				fVar28 = 0.0;
				if ((0.0 <= fVar26) && (fVar28 = fVar26, 1.0 < fVar26)) {
					fVar28 = 1.0;
				}
				if (__this_02 == null) goto LAB_02ac05d0;
				fVar23 = (1.0 - fVar25) * fVar23;
				value_02.a = fVar23 * (fVar28 * -0.14999998 + 1.0);
				value_02.b = 1.0;
				value_02.r = 1.0;
				value_02.g = 1.0;
				UnityEngine_MaterialPropertyBlock.SetColor(__this_02,SunsetCourt_GunWound_TypeInfo.interfaceOffsets[4].offset,value_02);
				if (this.halo == null) goto LAB_02ac05d0;
				UnityEngine_Renderer.SetPropertyBlock(this.halo,this.haloBlock);
				fVar25 = (float)func_0x05c33a20(this.age / -1.5);
				fVar25 = 1.0 - fVar25;
				fVar26 = 0.82;
				auStack_c0._0_4_ = 1.05;
				fStack_d8 = 0.78;
				uVar21 = 0;
				fStack_d4 = 0.55;
				fStack_d0 = 4.2;
				fStack_f4 = 0.82;
				fStack_e8 = 0.28;
				fStack_e4 = -4.2;
				fStack_ec = 0.3;
				fStack_f8 = 0.003;
				auStack_180._132_4_ = 0.03;
				auStack_180._128_4_ = 0.009;
				auStack_180._124_4_ = 0.015;
				fStack_f0 = fVar25;
				do {
					pUVar10 = this.runM;
					if (pUVar10 == null) goto LAB_02ac05d0;
					if ((uint)pUVar10.Length <= uVar21) goto LAB_02ac05cc;
					bVar8 = UnityEngine_Object.op_Equality(pUVar10[uVar21], 0x0);
					if (!bVar8) {
						pUVar11 = this.runR;
						if (pUVar11 == null) goto LAB_02ac05d0;
						if ((uint)pUVar11.Length <= uVar21) goto LAB_02ac05cc;
						if (pUVar11[uVar21] == null) goto LAB_02ac05d0;
						bVar8 = UnityEngine_Renderer.get_enabled(pUVar11[uVar21]);
						if (bVar8) {
							fVar28 = fVar26;
							if (uVar21 == 0) {
								fVar28 = 1.0;
							}
							fVar28 = fVar25 * fVar28;
							fVar31 = 0.0;
							if ((0.0 <= fVar28) && (fVar31 = fVar28, 1.0 < fVar28)) {
								fVar31 = 1.0;
							}
							pUVar12 = this.runP;
							if (pUVar12 == null) goto LAB_02ac05d0;
							if ((uint)pUVar12.Length <= uVar21) goto LAB_02ac05cc;
							if (pUVar12[uVar21] == null) goto LAB_02ac05d0;
							uVar20 = pUVar12[uVar21].Length;
							iVar17 = (int)uVar20;
							value =  func_0x02614ff8(UnityEngine_Color32___TypeInfo,iVar17 << 1);
							fVar32 = this.age / 5.0;
							fVar28 = 0.0;
							if ((0.0 <= fVar32) && (fVar28 = 1.0, fVar32 <= 1.0)) {
								fVar28 = fVar32;
							}
							uVar4 = iVar17 - 1;
							fVar31 = fVar31 * (float)auStack_c0._0_4_;
							if (0 < iVar17) {
								lVar15 = 0;
								if (iVar17 < 3) {
									iVar17 = 2;
								}
								uVar13 = 0;
								uVar2 = (int)(fVar28 * -87.0 + 255.0) & 0xff;
								uVar9 = (int)((float)uVar2 * fStack_d8) & 0xff;
								uVar16 = 0xffffffffffffffff;
								do {
									fVar32 = (fVar31 - (float)(int)uVar13 / (float)(iVar17 + -1)) / 0.12;
									fVar28 = 0.0;
									if ((0.0 <= fVar32) && (fVar28 = fVar32, 1.0 < fVar32)) {
										fVar28 = 1.0;
									}
									if (value == null) goto LAB_02ac05d0;
									if ((ulong)(uint)value.Length <= uVar16 + 1) goto LAB_02ac05cc;
									uVar16 = uVar16 + 2;
									uVar3 = uVar9 << 0x10 | (int)(fVar23 * fVar28 * 0.97 * 255.0) << 0x18 | uVar9 << 8 | uVar2;
									*(uint *)((long)&value[0].rgba + (lVar15 >> 0x1e)) = uVar3;
									if ((uint)value.Length <= uVar16) goto LAB_02ac05cc;
									lVar1 = lVar15 + 0x100000000;
									uVar13 = uVar13 + 1;
									lVar15 = lVar15 + 0x200000000;
									*(uint *)((long)&value[0].rgba + (lVar1 >> 0x1e)) = uVar3;
								} while ((uVar20 & 0xffffffff) != uVar13);
							}
							pUVar10 = this.runM;
							if (pUVar10 == null) goto LAB_02ac05d0;
							if ((uint)pUVar10.Length <= uVar21) goto LAB_02ac05cc;
							if (pUVar10[uVar21] == null) goto LAB_02ac05d0;
							UnityEngine_Mesh.set_colors32(pUVar10[uVar21],value);
							if ((((uVar21 != 0) || (fVar31 <= fStack_d4)) || (fStack_d0 <= this.age)) || (fVar28 = this.drip - fVar22, this.drip = fVar28, 0.0 < fVar28)) goto LAB_02ac0298;
							fVar26 = UnityEngine_Random.Range(fStack_e8,0.5);
							cVar5 = cRam000000000639d65a;
							fVar28 = this.age / fStack_e4 + 1.0;
							fVar25 = fStack_ec;
							if (fStack_ec <= fVar28) {
								fVar25 = fVar28;
							}
							this.drip = fVar26 / fVar25;
							if (cVar5 == '\0') {
								func_0x02614fd4(&System_Math_TypeInfo);
								cRam000000000639d65a = '\x01';
							}
							if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							dVar36 = (double)(fVar31 * (float)(int)uVar4);
							dVar24 = (double)func_0x05c33aa0(dVar36,&dStack_a8);
							if (0.0 <= fVar31 * (float)(int)uVar4) {
								if (dVar24 == 0.5) {
									dVar24 = 1.0;
									goto LAB_02ac01a8;
								}
								dVar36 = (double)(long)(dVar36 + 0.5);
							}
							else if (dVar24 == -0.5) {
								dVar24 = -1.0;
		LAB_02ac01a8:
								dVar36 = dStack_a8;
								if (((long)dStack_a8 & 1U) != 0) {
									dVar36 = dStack_a8 + dVar24;
								}
							}
							else {
								dVar36 = (double)(long)(dVar36 + -0.5);
							}
							uVar9 = (uint)dVar36;
							uVar2 = uVar9;
							if ((int)uVar4 <= (int)uVar9) {
								uVar2 = uVar4;
							}
							uVar4 = 0;
							if (-1 < (int)uVar9) {
								uVar4 = uVar2;
							}
							pUVar19 = UnityEngine_Component.get_transform(this);
							pUVar12 = this.runP;
							if (pUVar12 == null) goto LAB_02ac05d0;
							if ((int)pUVar12.Length == 0) {
		LAB_02ac05cc:
								ThrowIndexOutOfRangeException();
							}
							pUVar14 = pUVar12[0];
							if (pUVar14 == null) goto LAB_02ac05d0;
							if ((uint)pUVar14.Length <= uVar4) goto LAB_02ac05cc;
							if (pUVar19 == null) goto LAB_02ac05d0;
							UVar37 = UnityEngine_Transform.TransformPoint(pUVar19,pUVar14[(int)uVar4]);
							fStack_dc = (this.n).x;
							fVar26 = (this.n).y;
							fStack_e0 = (this.n).z;
							fVar28 = fStack_dc * fStack_f8;
							fVar31 = fVar26 * fStack_f8;
							fStack_dc = fStack_dc * (float)auStack_180._132_4_;
							fVar32 = fStack_e0 * fStack_f8;
							fVar26 = fVar26 * (float)auStack_180._132_4_;
							fStack_e0 = fStack_e0 * (float)auStack_180._132_4_;
							fVar25 = UnityEngine_Random.Range((float)auStack_180._128_4_,(float)auStack_180._124_4_);
							at.y = UVar37.y + fVar31;
							at.x = UVar37.x + fVar28;
							at.z = UVar37.z + fVar32;
							v.y = fVar26;
							v.x = fStack_dc;
							v.z = fStack_e0;
							SunsetCourt_GunWound.Drop(this,at,v,fVar25,method_00);
							fVar25 = fStack_f0;
							fVar26 = fStack_f4;
						}
					}
		LAB_02ac0298:
					uVar21 = uVar21 + 1;
				} while (uVar21 != 2);
				if (fStack_d0 <= this.age) {
					return;
				}
				fVar23 = this.pulse - fVar22;
				this.pulse = fVar23;
				fVar25 = this.age / fStack_e4 + 1.0;
				if (fVar23 <= 0.0) {
					fVar23 = UnityEngine_Random.Range(0.52,0.62);
					cVar5 = cRam000000000639d65a;
					this.pulse = fVar23;
					fVar23 = 1.0;
					if (fVar25 * fVar25 <= 1.0) {
						fVar23 = fVar25 * fVar25;
					}
					fVar23 = fVar23 * 6.0 + 2.0;
					if (cVar5 == '\0') {
						func_0x02614fd4(&System_Math_TypeInfo);
						cRam000000000639d65a = '\x01';
					}
					dVar24 = (double)fVar23;
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					dVar36 = (double)func_0x05c33aa0(dVar24,&dStack_a8);
					if (0.0 <= fVar23) {
						if (dVar36 == 0.5) {
							dVar24 = 1.0;
							goto LAB_02ac03bc;
						}
						dStack_a8 = (double)(long)(dVar24 + 0.5);
					}
					else if (dVar36 == -0.5) {
						dVar24 = -1.0;
		LAB_02ac03bc:
						if (((long)dStack_a8 & 1U) != 0) {
							dStack_a8 = dStack_a8 + dVar24;
						}
					}
					else {
						dStack_a8 = (double)(long)(dVar24 + -0.5);
					}
					SunsetCourt_GunWound.Burst(this,*UnityEngine_Vector3_TypeInfo.interfaceOffsets, (int)dStack_a8,fVar25 * 0.9 + 0.35,fVar25 * 1.9 + 0.8,false,in_x3);
				}
				fVar23 = UnityEngine_Random.get_value();
				if (fVar22 * (fVar25 * 26.0 + 6.0) * this.size <= fVar23) {
					return;
				}
				pUVar19 = UnityEngine_Component.get_transform(this);
				if (pUVar19 != null) {
					UVar37 = UnityEngine_Transform.get_position(pUVar19);
					fVar26 = (this.n).z;
					uVar29 = (this.n).x;
					uVar30 = (this.n).y;
					UVar38 = UnityEngine_Random.get_insideUnitSphere();
					fVar28 = (this.n).z;
					uVar34 = (this.n).x;
					uVar35 = (this.n).y;
					auStack_c0._0_4_ = UVar37.x + (float)uVar29 * 0.004 + UVar38.x * 0.004;
					auStack_c0._4_4_ = UVar37.y + (float)uVar30 * 0.004 + UVar38.y * 0.004;
					auStack_c0._8_4_ = 0.0;
					auStack_c0._12_4_ = 0.0;
					fVar22 = UnityEngine_Random.Range(0.04,0.2);
					uVar27 = *(undefined8 *) ((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType + 4);
					fVar25 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].field_0xc * (float)auStack_180._120_4_;
					fStack_d0 = (float)uVar34 * fVar22 + (float)uVar27 * 0.02;
					fStack_cc = (float)uVar35 * fVar22 + (float)((ulong)uVar27 >> 0x20) * 0.02;
					uStack_c8._0_4_ = 0.0;
					uStack_c8._4_4_ = 0.0;
					fVar23 = UnityEngine_Random.Range(0.005,0.011);
					uVar6 = auStack_c0._0_8_;
					uVar27 = _fStack_d0;
					pUVar18 = this.blood;
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar8 = UnityEngine_Object.op_Equality(pUVar18,null);
					if (!bVar8) {
						func_0x05c33a50(&fStack_f0,0,0x90);
						uVar7 = auStack_c0._0_8_;
						value_00.z = UVar37.z + fVar26 * 0.004 + UVar38.z * 0.004;
						auStack_c0._0_4_ = (undefined4)uVar6;
						auStack_c0._4_4_ = SUB84(uVar6,4);
						value_00.x = (float)auStack_c0._0_4_;
						value_00.y = (float)auStack_c0._4_4_;
						auStack_c0._0_8_ = uVar7;
						UnityEngine_ParticleSystem_EmitParams.set_position(&fStack_f0,value_00);
						uVar6 = _fStack_d0;
						value_01.z = fVar28 * fVar22 + fVar25;
						fStack_d0 = (float)uVar27;
						fStack_cc = SUB84(uVar27,4);
						value_01.x = fStack_d0;
						value_01.y = fStack_cc;
						_fStack_d0 = uVar6;
						UnityEngine_ParticleSystem_EmitParams.set_velocity(&fStack_f0,value_01);
						UnityEngine_ParticleSystem_EmitParams.set_startSize(&fStack_f0,fVar23);
						UnityEngine_ParticleSystem_EmitParams.set_startLifetime(&fStack_f0,1.6);
						fVar23 = UnityEngine_Random.get_value();
						fVar22 = 0.0;
						if ((0.0 <= fVar23) && (fVar22 = fVar23, 1.0 < fVar23)) {
							fVar22 = 1.0;
						}
						uVar21 = func_0x02793148(fVar22 * -0.22999999 + 0.5,fVar22 * -0.011999999 + 0.02, fVar22 * -0.015 + 0.03,fVar22 * 0.0 + 1.0,0);
						UnityEngine_ParticleSystem_EmitParams.set_startColor(&fStack_f0, (UnityEngine_Color32_o)(uVar21 & 0xffffffff));
						pUVar18 = this.blood;
						func_0x05c33a00(auStack_180,&fStack_f0,0x90);
						UnityEngine_ParticleSystem.Emit(pUVar18,auStack_180,1);
					}
					return;
				}
		LAB_02ac05d0:
				ThrowNullReferenceException();
			}
		}
		LAB_02ac0374:
		if (*(int *)&SunsetCourt_GunWounds_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		__this_01 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[7].interfaceType;
		if (__this_01 == null) {
		LAB_02ac06d4:
			ThrowNullReferenceException();
		}
		System_Collections_Generic_List<__Canon>.Remove(__this_01,this, Method_System_Collections_Generic_List<GunWound>_Remove__);
		pUVar18 = this.blood;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar8 = UnityEngine_Object.op_Inequality(pUVar18,null);
		if (bVar8) {
			if (this.blood == null) goto LAB_02ac06d4;
			UnityEngine_ParticleSystem.get_emission(this.blood);
			UnityEngine_ParticleSystem_EmissionModule.set_enabled(&stack0xffffffffffffffd8,false);
		}
		obj =  UnityEngine_Component.get_gameObject(this);
		UnityEngine_Object.Destroy(obj);
		return;
	}

	public void Again(Vector3 shotDir, bool exit)
	{
		UnityEngine_Transform_o *pUVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;
		int iVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o from;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o v;
		float fStack_90;
		float fStack_8c;
		float fStack_88;
		float fStack_84;

		fStack_88 = shotDir.z;
		fStack_8c = shotDir.y;
		fStack_90 = shotDir.x;
		fVar6 = (float)NEON_fminnm(this.age,0x3df5c28f);
		fVar4 = (float)NEON_fminnm(this.size * 1.12,0x40266666);
		this.age = fVar6;
		this.size = fVar4;
		if (exit) {
			iVar3 = 0xe;
			fVar4 = 0.007;
			do {
				pUVar1 = UnityEngine_Component.get_transform(this);
				if (pUVar1 == null) goto LAB_02abb00c;
				UVar13 = UnityEngine_Transform.get_position(pUVar1);
				fStack_84 = UVar13.z;
				fVar6 = (this.n).x;
				fVar11 = (this.n).y;
				fVar12 = (this.n).z;
				UVar14 = UnityEngine_Random.get_insideUnitSphere();
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar5 = fStack_90 + UVar14.x * 0.4;
				fVar7 = fStack_8c + UVar14.y * 0.4;
				fVar8 = fStack_88 + UVar14.z * 0.4;
				fVar9 = SQRT(fVar8 * fVar8 + fVar5 * fVar5 + fVar7 * fVar7);
				if (fVar9 <= 1e-05) {
					pIVar2 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
					fVar5 = *(float *)&pIVar2.interfaceType;
					fVar7 = *(float *)((long)&pIVar2.interfaceType + 4);
					fVar8 = (float)pIVar2.offset;
				}
				else {
					fVar5 = fVar5 / fVar9;
					fVar7 = fVar7 / fVar9;
					fVar8 = fVar8 / fVar9;
				}
				fVar10 = fStack_84 + fVar12 * 0.004;
				fVar12 = UnityEngine_Random.Range(2.0,6.0);
				fVar9 = UnityEngine_Random.Range(fVar4,0.016);
				UVar14.y = UVar13.y + fVar11 * 0.004;
				UVar14.x = UVar13.x + fVar6 * 0.004;
				UVar14.z = fVar10;
				v.y = fVar7 * fVar12;
				v.x = fVar5 * fVar12;
				v.z = fVar8 * fVar12;
				SunsetCourt_GunWound.Drop(this,UVar14,v,fVar9,method_01);
				iVar3 = iVar3 + -1;
			} while (iVar3 != 0);
		}
		else {
			UVar13.y = fStack_8c;
			UVar13.x = fStack_90;
			UVar13.z = fStack_88;
			SunsetCourt_GunWound.Burst(this,UVar13,10,1.2,4.0,true,in_x3);
		}
		pUVar1 = UnityEngine_Component.get_transform(this);
		if (pUVar1 != null) {
			UVar13 = UnityEngine_Transform.get_position(pUVar1);
			if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fStack_88 = 0.0;
			fStack_84 = 0.0;
			fStack_90 = 0.0;
			fStack_8c = 0.0;
			fVar4 = UnityEngine_Random.Range(-0.06,0.06);
			fVar6 = UnityEngine_Random.Range(-0.06,0.06);
			UVar14 = * ((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType + 4);
			method_00 = extraout_x1;
			if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				method_00 = extraout_x1_00;
			}
			from.y = UVar13.y + 0.0;
			from.x = UVar13.x + fVar4;
			from.z = UVar13.z + fVar6;
			SunsetCourt_GunBlood.World(from,UVar14,3.0,&fStack_90,method_00);
			return;
		}
		LAB_02abb00c:
		ThrowNullReferenceException();
	}

	private void Kill()
	{
		bool bVar1;
		Il2CppClass *__this_00;
		UnityEngine_Object_o *obj;
		MethodInfo *extraout_x1;
		UnityEngine_ParticleSystem_o *x;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_28;

		UStack_28.m_ParticleSystem = 0x0;
		if (*(int *)&SunsetCourt_GunWounds_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GunWounds_TypeInfo,method);
		}
		__this_00 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[7].interfaceType;
		if (__this_00 != null) {
			System_Collections_Generic_List<__Canon>.Remove(__this_00,this, Method_System_Collections_Generic_List<GunWound>_Remove__);
			x = this.blood;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (this.blood == null) goto LAB_02ac06d4;
				UStack_28 = UnityEngine_ParticleSystem.get_emission(this.blood);
				UnityEngine_ParticleSystem_EmissionModule.set_enabled(&UStack_28,false);
			}
			obj =  UnityEngine_Component.get_gameObject(this);
			UnityEngine_Object.Destroy(obj);
			return;
		}
		LAB_02ac06d4:
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		int index;
		Il2CppClass *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo_35D55F4 *method_00;

		if (*(int *)&SunsetCourt_GunWounds_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GunWounds_TypeInfo,method);
		}
		__this_00 = SunsetCourt_GunWounds_TypeInfo.interfaceOffsets[7].interfaceType;
		if (__this_00 != null) {
			method_00 = 0x0;
			index = FUN_0332e630(__this_00.name,this,0,*(undefined4 *)&__this_00.namespaze, *(undefined8 *) (*(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<GunWound>_Remove__ + 0x38) + 0xa8) + 0x38) + 0x110));
			if (-1 < index) {
				System_Collections_Generic_List<__Canon>.RemoveAt(__this_00,index,method_00);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		Il2CppClass *pIVar1;
		UnityEngine_MeshRenderer_array *pUVar2;
		UnityEngine_Mesh_array *pUVar3;
		UnityEngine_Vector3_array_array *pUVar4;
		System_Single_array *pSVar5;

		pIVar1 = UnityEngine_MeshRenderer___TypeInfo;
		this.size = 1.0;
		pUVar2 = func_0x02614ff8(pIVar1,2);
		this.runR = pUVar2;
		func_0x02614f88();
		pUVar3 = func_0x02614ff8(UnityEngine_Mesh___TypeInfo,2);
		this.runM = pUVar3;
		func_0x02614f88();
		pUVar4 = func_0x02614ff8(UnityEngine_Vector3_____TypeInfo,2);
		this.runP = pUVar4;
		func_0x02614f88();
		pUVar4 = func_0x02614ff8(UnityEngine_Vector3_____TypeInfo,2);
		this.runW = pUVar4;
		func_0x02614f88();
		pSVar5 = func_0x02614ff8(float___TypeInfo,2);
		this.runLen = pSVar5;
		func_0x02614f88();
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_BaseColor");
		SunsetCourt_GunWound_TypeInfo.interfaceOffsets[4].offset = iVar1;
		return;
	}
}

