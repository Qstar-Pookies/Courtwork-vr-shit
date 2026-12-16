// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class GunRockets.Rocket // TypeDefIndex: 2156
{
	// Fields
	public Transform t; // 0x10
	public Transform flame; // 0x18
	public Light glow; // 0x20
	public AudioSource motor; // 0x28
	public Vector3 pos; // 0x30
	public Vector3 vel; // 0x3C
	public float born; // 0x48
	public float roll; // 0x4C
	public float trailLeft; // 0x50
	public CourtworkAvatar shooter; // 0x58
	public bool live; // 0x60

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: SunsetCourt
public sealed class GunRockets : MonoBehaviour // TypeDefIndex: 2157
{
	// Fields
	private const float Ignite = 0.12;
	private const float Thrust = 420;
	private const float MaxSpeed = 160;
	private const float Life = 4.5;
	private const float Radius = 0.045;
	private static GunRockets I; // 0x0
	private readonly List<GunRockets.Rocket> rockets; // 0x20
	private static readonly List<CourtworkAvatar> bodies; // 0x8
	private ParticleSystem trail; // 0x28
	private static Material flameMat; // 0x10

	// Properties
	public static int InFlight { get; }

	// Methods

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics()
	{
		if (*(int *)&SunsetCourt_GunRockets_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		SunsetCourt_GunRockets_TypeInfo.interfaceOffsets.interfaceType = 0x0;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)SunsetCourt_GunRockets_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_GunRockets_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	public static void Launch(Vector3 origin, Vector3 dir, float speed, CourtworkAvatar shooter)
	{
		uint uVar1;
		UnityEngine_Vector3_o position;
		bool bVar2;
		UnityEngine_Object_o *target;
		System_Collections_Generic_List_T__o *pSVar3;
		System_Object_array *r;
		UnityEngine_GameObject_o *pUVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar5;
		void *pvVar6;
		System_Object_array *pSVar7;
		Il2CppClass *pIVar8;
		UnityEngine_Transform_o *pUVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Quaternion_o rotation;
		undefined1 auStack_b8 [8];
		void *pvStack_b0;
		char cStack_a8;
		undefined7 uStack_a7;
		undefined1 auStack_a0 [40];
		undefined4 uStack_78;

		fVar11 = dir.z;
		if (*(int *)&SunsetCourt_GunRockets_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GunRockets_TypeInfo,method);
			method = extraout_x1_00;
		}
		pIVar8 = SunsetCourt_GunRockets_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pIVar8,null);
		if (bVar2) {
			target = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(target,"GunRockets");
			UnityEngine_Object.DontDestroyOnLoad(target);
			if (target == null) goto LAB_02ab3430;
			pIVar8 =  UnityEngine_GameObject.AddComponent<__Canon>(target,  Method_UnityEngine_GameObject_AddComponent<GunRockets>__);
			SunsetCourt_GunRockets_TypeInfo.interfaceOffsets.interfaceType = pIVar8;
			func_0x02614f88(SunsetCourt_GunRockets_TypeInfo.interfaceOffsets,pIVar8);
		}
		pIVar8 = SunsetCourt_GunRockets_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar8 == null) {
		LAB_02ab3430:
			ThrowNullReferenceException();
		}
		pSVar3 = (pIVar8.byval_arg).data;
		auStack_a0._0_8_ = 0x0;
		auStack_a0._8_8_ = (void *)0x0;
		auStack_a0._16_8_ = 0x0;
		if (pSVar3 == null) goto LAB_02ab3768;
		System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_b8,pSVar3, 0x0);
		auStack_a0._8_8_ = pvStack_b0;
		auStack_a0._16_8_ = CONCAT71(uStack_a7,cStack_a8);
		pvStack_b0 = (void *)0x0;
		auStack_a0._0_8_ = auStack_b8;
		cStack_a8 = '\0';
		auStack_b8 = (undefined1  [8])auStack_a0;
		do {
			bVar2 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_a0, 0x0);
			if (!bVar2) {
				r = 0x0;
				break;
			}
			r = auStack_a0._16_8_;
		} while (*(bool *)((UnityEngine_Light_o **)(auStack_a0._16_8_ + 0x20) + 8) != false);
		System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_b8,null);
		if (cStack_a8 != '\0') {
			FUN_0264fc44();
		}
		if (r == null) {
			pvVar6 = (pIVar8.byval_arg).data;
			if (pvVar6 == (void *)0x0) goto LAB_02ab3768;
			if (5 < *(int *)((long)pvVar6 + 0x18)) {
				return;
			}
			r = func_0x02615454(SunsetCourt_GunRockets_Rocket_TypeInfo);
			System_Object.ctor(r);
			pMVar5 = Method_System_Collections_Generic_List<GunRockets_Rocket>_Add__;
			pSVar3 = (pIVar8.byval_arg).data;
			if (pSVar3 == null) goto LAB_02ab3768;
			pSVar7 = pSVar3._items;
			pSVar3._version = pSVar3._version + 1;
			if (pSVar7 == null) goto LAB_02ab3768;
			uVar1 = pSVar3._size;
			if (uVar1 < (uint)pSVar7.Length) {
				pSVar3._size = uVar1 + 1;
				pSVar7[(int)uVar1] = r;
				func_0x02614f88(pSVar7.m_Items + (int)uVar1,r);
			}
			else {
				System_Collections_Generic_List<__Canon>.AddWithResize(pSVar3,r, *(MethodInfo_35D41F4 **)(*(long *)(pMVar5 + 0x38) + 0x58));
			}
			if (r == null) goto LAB_02ab3768;
		}
		pUVar9 = r.bounds;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pMVar5 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(pUVar9,null);
		if (bVar2) {
			SunsetCourt_GunRockets.Build(pIVar8,r,pMVar5);
		}
		((r.m_Items + 2)).x = origin.x + dir.x * 0.1;
		*(float *)((long)r.m_Items + 0x14) = origin.y + dir.y * 0.1;
		*(float *)(r.m_Items + 3) = origin.z + fVar11 * 0.1;
		(((long)r.m_Items + 0x1c)).x = dir.x * speed;
		*(float *)(r.m_Items + 4) = dir.y * speed;
		*(float *)((long)r.m_Items + 0x24) = fVar11 * speed;
		fVar10 = UnityEngine_Time.get_time();
		r[7] = shooter;
		*(float *)(r.m_Items + 5) = fVar10;
		*(undefined8 *)((long)r.m_Items + 0x2c) = 0;
		func_0x02614f88(r.m_Items + 7,shooter);
		pUVar9 = r.bounds;
		*(bool *)(r.m_Items + 8) = true;
		if ((pUVar9 != null) && (pUVar4 = UnityEngine_Component.get_gameObject(pUVar9), pUVar4 != null)) {
			UnityEngine_GameObject.SetActive(pUVar4,true);
			if ((r.Length != null) && (pUVar4 = UnityEngine_Component.get_gameObject(r.Length), pUVar4 != null)) {
				UnityEngine_GameObject.SetActive(pUVar4,false);
				if (r[0] != null) {
					UnityEngine_Behaviour.set_enabled(r[0],false);
					auStack_b8 = dir._0_8_;
					pUVar9 = r.bounds;
					pvStack_b0 = (void *)CONCAT44(pvStack_b0._4_4_,fVar11);
					position = *(r.m_Items + 2);
					auStack_a0._32_8_ = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
					uStack_78 = *(undefined4 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType;
					rotation = UnityEngine_Quaternion.Internal_LookRotation(auStack_b8, (auStack_a0 + 0x20));
					if (pUVar9 != null) {
						UnityEngine_Transform.SetPositionAndRotation(pUVar9,position,rotation);
						return;
					}
				}
			}
		}
		LAB_02ab3768:
		ThrowNullReferenceException();
	}

	public static int get_InFlight()
	{
		bool bVar1;
		System_Collections_Generic_List_T__o *this;
		int iVar2;
		Il2CppClass *pIVar3;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._list = 0x0;
		SStack_38._current = 0x0;
		if (*(int *)&SunsetCourt_GunRockets_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_GunRockets_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pIVar3,null);
		if (bVar1) {
			pIVar3 = SunsetCourt_GunRockets_TypeInfo.interfaceOffsets.interfaceType;
			System_Collections_Generic_List<__Canon>.GetEnumerator(&SStack_38,this,null);
			iVar2 = 0;
			while (bVar1 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(&SStack_38,null), bVar1) {
				iVar2 = iVar2 + (uint)*(byte *)&SStack_38._current[6].klass;
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(&SStack_38,null);
		}
		else {
			iVar2 = 0;
		}
		return iVar2;
	}

	private void Add(Vector3 origin, Vector3 dir, float speed, CourtworkAvatar shooter)
	{
		uint uVar1;
		UnityEngine_Vector3_o position;
		bool bVar2;
		System_Object_array *r;
		System_Collections_Generic_List_GunRockets_Rocket__o *__this_00;
		UnityEngine_GameObject_o *pUVar3;
		MethodInfo *pMVar4;
		SunsetCourt_GunRockets_Rocket_array *pSVar5;
		UnityEngine_Transform_o *pUVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Quaternion_o rotation;
		undefined1 auStack_b8 [8];
		void *pvStack_b0;
		char cStack_a8;
		undefined7 uStack_a7;
		undefined1 auStack_a0 [40];
		undefined4 uStack_78;

		fVar8 = dir.z;
		auStack_a0._0_8_ = 0x0;
		auStack_a0._8_8_ = (void *)0x0;
		auStack_a0._16_8_ = 0x0;
		if (this.rockets == null) goto LAB_02ab3768;
		System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_b8, this.rockets,null);
		auStack_a0._8_8_ = pvStack_b0;
		auStack_a0._16_8_ = CONCAT71(uStack_a7,cStack_a8);
		pvStack_b0 = (void *)0x0;
		auStack_a0._0_8_ = auStack_b8;
		cStack_a8 = '\0';
		auStack_b8 = (undefined1  [8])auStack_a0;
		do {
			bVar2 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_a0, 0x0);
			if (!bVar2) {
				r = 0x0;
				break;
			}
			r = auStack_a0._16_8_;
		} while (*(bool *)((UnityEngine_Light_o **)(auStack_a0._16_8_ + 0x20) + 8) != false);
		System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_b8,null);
		if (cStack_a8 != '\0') {
			FUN_0264fc44();
		}
		if (r == null) {
			if (this.rockets == null) goto LAB_02ab3768;
			if (5 < this.rockets._size) {
				return;
			}
			r = func_0x02615454(SunsetCourt_GunRockets_Rocket_TypeInfo);
			System_Object.ctor(r);
			pMVar4 = Method_System_Collections_Generic_List<GunRockets_Rocket>_Add__;
			__this_00 = this.rockets;
			if (__this_00 == null) goto LAB_02ab3768;
			pSVar5 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar5 == null) goto LAB_02ab3768;
			uVar1 = __this_00._size;
			if (uVar1 < (uint)pSVar5.Length) {
				__this_00._size = uVar1 + 1;
				pSVar5[(int)uVar1] = r;
				func_0x02614f88(pSVar5.m_Items + (int)uVar1,r);
			}
			else {
				System_Collections_Generic_List<__Canon>.AddWithResize(__this_00,r, *(MethodInfo_35D41F4 **)(*(long *)(pMVar4 + 0x38) + 0x58));
			}
			if (r == null) goto LAB_02ab3768;
		}
		pUVar6 = r.bounds;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pMVar4 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(pUVar6,null);
		if (bVar2) {
			SunsetCourt_GunRockets.Build(this,r,pMVar4);
		}
		((r.m_Items + 2)).x = origin.x + dir.x * 0.1;
		*(float *)((long)r.m_Items + 0x14) = origin.y + dir.y * 0.1;
		*(float *)(r.m_Items + 3) = origin.z + fVar8 * 0.1;
		(((long)r.m_Items + 0x1c)).x = dir.x * speed;
		*(float *)(r.m_Items + 4) = dir.y * speed;
		*(float *)((long)r.m_Items + 0x24) = fVar8 * speed;
		fVar7 = UnityEngine_Time.get_time();
		r[7] = shooter;
		*(float *)(r.m_Items + 5) = fVar7;
		*(undefined8 *)((long)r.m_Items + 0x2c) = 0;
		func_0x02614f88(r.m_Items + 7,shooter);
		pUVar6 = r.bounds;
		*(bool *)(r.m_Items + 8) = true;
		if ((pUVar6 != null) && (pUVar3 = UnityEngine_Component.get_gameObject(pUVar6), pUVar3 != null)) {
			UnityEngine_GameObject.SetActive(pUVar3,true);
			if ((r.Length != null) && (pUVar3 = UnityEngine_Component.get_gameObject(r.Length), pUVar3 != null)) {
				UnityEngine_GameObject.SetActive(pUVar3,false);
				if (r[0] != null) {
					UnityEngine_Behaviour.set_enabled(r[0],false);
					auStack_b8 = dir._0_8_;
					pUVar6 = r.bounds;
					pvStack_b0 = (void *)CONCAT44(pvStack_b0._4_4_,fVar8);
					position = *(r.m_Items + 2);
					auStack_a0._32_8_ = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
					uStack_78 = *(undefined4 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType;
					rotation = UnityEngine_Quaternion.Internal_LookRotation(auStack_b8, (auStack_a0 + 0x20));
					if (pUVar6 != null) {
						UnityEngine_Transform.SetPositionAndRotation(pUVar6,position,rotation);
						return;
					}
				}
			}
		}
		LAB_02ab3768:
		ThrowNullReferenceException();
	}

	private void Build(GunRockets.Rocket r)
	{
		uint uVar1;
		undefined1 auVar2 [12];
		SunsetCourt_GunRockets_c *pSVar3;
		int iVar4;
		bool bVar5;
		UnityEngine_GameObject_o *pUVar6;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		SunsetCourt_BlasterSpec_o *pSVar9;
		System_String_o *pSVar10;
		UnityEngine_Object_o *pUVar11;
		System___Canon_array *pSVar12;
		UnityEngine_Transform_o *pUVar13;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Mesh_o *pUVar14;
		UnityEngine_MeshFilter_o *__this_01;
		UnityEngine_Renderer_o *pUVar15;
		UnityEngine_Material_array *value;
		UnityEngine_Texture_o *pUVar16;
		Il2CppClass *pIVar17;
		UnityEngine_Light_o *__this_02;
		UnityEngine_AudioSource_o *__this_03;
		UnityEngine_AudioClip_o *value_00;
		UnityEngine_Material_o *m;
		UnityEngine_ParticleSystem_o *pUVar18;
		UnityEngine_Keyframe_array *keys;
		UnityEngine_AnimationCurve_o *__this_04;
		UnityEngine_Gradient_o *__this_05;
		UnityEngine_GradientColorKey_array *colorKeys;
		UnityEngine_GradientAlphaKey_array *alphaKeys;
		Il2CppRuntimeInterfaceOffsetPair *pIVar19;
		UnityEngine_ParticleSystem_o **ppUVar20;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		long lVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar27;
		float fVar28;
		undefined8 uVar26;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		UnityEngine_Vector3_o UVar35;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Quaternion_o UVar36;
		UnityEngine_Color_o value_03;
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		UnityEngine_Color_o col_01;
		undefined1 auStack_310 [16];
		UnityEngine_Gradient_o *pUStack_300;
		UnityEngine_Color_o UStack_2f8;
		UnityEngine_Color_o UStack_2e8;
		UnityEngine_GradientAlphaKey_o UStack_2d0;
		UnityEngine_GradientAlphaKey_o UStack_2c8;
		UnityEngine_GradientAlphaKey_o UStack_2c0;
		UnityEngine_GradientColorKey_o UStack_2b8;
		UnityEngine_GradientColorKey_o UStack_2a0;
		UnityEngine_GradientColorKey_o UStack_288;
		undefined1 auStack_270 [16];
		UnityEngine_AnimationCurve_o *pUStack_260;
		float fStack_258;
		float fStack_254;
		UnityEngine_Keyframe_o UStack_250;
		UnityEngine_Keyframe_o UStack_230;
		undefined1 auStack_210 [16];
		UnityEngine_AnimationCurve_o *pUStack_200;
		float fStack_1f8;
		float fStack_1f4;
		float fStack_1f0;
		float fStack_1ec;
		float fStack_1e8;
		float fStack_1e4;
		float fStack_1e0;
		float fStack_1dc;
		float fStack_1d8;
		float fStack_1d4;
		undefined1 auStack_1d0 [24];
		UnityEngine_Color_o UStack_1b8;
		UnityEngine_Color_o UStack_1a8;
		float fStack_198;
		float fStack_194;
		UnityEngine_Matrix4x4_o UStack_190;
		undefined1 auStack_150 [8];
		UnityEngine_AnimationCurve_o *pUStack_148;
		UnityEngine_AnimationCurve_o *pUStack_140;
		undefined8 uStack_138;
		float fStack_130;
		float fStack_12c;
		float fStack_128;
		float fStack_124;
		float fStack_120;
		float fStack_11c;
		float fStack_118;
		float fStack_114;
		undefined1 auStack_110 [24];
		UnityEngine_Color_o UStack_f8;
		UnityEngine_Color_o UStack_e8;
		float fStack_d8;
		float fStack_d4;
		UnityEngine_ParticleSystem_ColorOverLifetimeModule_o UStack_d0;
		UnityEngine_ParticleSystem_SizeOverLifetimeModule_o UStack_c8;
		UnityEngine_Matrix4x4_o UStack_c0;

		UStack_c8.m_ParticleSystem = 0x0;
		UStack_d0.m_ParticleSystem = 0x0;
		UStack_c0.m20 = 0.0;
		UStack_c0.m30 = 0.0;
		UStack_c0.m00 = 0.0;
		UStack_c0.m10 = 0.0;
		UStack_c0.m21 = 0.0;
		UStack_c0.m31 = 0.0;
		UStack_c0.m01 = 0.0;
		UStack_c0.m11 = 0.0;
		UStack_c0.m22 = 0.0;
		UStack_c0.m32 = 0.0;
		UStack_c0.m02 = 0.0;
		UStack_c0.m12 = 0.0;
		UStack_c0.m23 = 0.0;
		UStack_c0.m33 = 0.0;
		UStack_c0.m03 = 0.0;
		UStack_c0.m13 = 0.0;
		pUVar6 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar6,"Rocket");
		if (pUVar6 != null) {
			pUVar7 = UnityEngine_GameObject.get_transform(pUVar6);
			pUVar8 = UnityEngine_Component.get_transform(this);
			if (pUVar7 != null) {
				UnityEngine_Transform.SetParent(pUVar7,pUVar8,false);
				if (*(int *)&SunsetCourt_BlasterSpec_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pSVar9 = SunsetCourt_BlasterSpec.Of(3);
				if (pSVar9 != null) {
					pSVar10 = System_String.Concat("Blasters/",pSVar9.key,"View");
					pUVar11 =  UnityEngine_Resources.Load<__Canon>(pSVar10, Method_UnityEngine_Resources_Load<GameObject>__);
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088(UnityEngine_Object_TypeInfo);
					}
					bVar5 = UnityEngine_Object.op_Inequality(pUVar11,null);
					pUVar8 = 0x0;
					if (bVar5) {
						if ((pUVar11 == null) || (pSVar12 = UnityEngine_GameObject.GetComponentsInChildren<__Canon>(pUVar11,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Transform>__), pSVar12 == null)) goto LAB_02ab4940;
						uVar1 = (uint)pSVar12.Length;
						if (0 < (int)uVar1) {
							lVar21 = 0;
							do {
								if (uVar1 <= (uint)lVar21) goto LAB_02ab4944;
								pUVar8 = pSVar12[lVar21];
								if (pUVar8 == null) goto LAB_02ab4940;
								pSVar10 = UnityEngine_Object.get_name(pUVar8);
								bVar5 = System_String.op_Equality(pSVar10,"Rocket");
								if (bVar5) goto LAB_02ab3cb4;
								uVar1 = (uint)pSVar12.Length;
								lVar21 = lVar21 + 1;
							} while ((int)lVar21 < (int)uVar1);
						}
						pUVar8 = 0x0;
					}
		LAB_02ab3cb4:
					bVar5 = UnityEngine_Object.op_Inequality(pUVar8,null);
					x = 0x0;
					if (bVar5) {
						if (pUVar8 == null) goto LAB_02ab4940;
						x =  UnityEngine_Component.GetComponent<__Canon>(pUVar8,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
					}
					bVar5 = UnityEngine_Object.op_Inequality(pUVar8,null);
					x_00 = 0x0;
					if (bVar5) {
						if (pUVar8 == null) goto LAB_02ab4940;
						x_00 =  UnityEngine_Component.GetComponent<__Canon>(pUVar8,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
					}
					bVar5 = UnityEngine_Object.op_Inequality(x,null);
					fVar22 = 0.2;
					if ((bVar5) && (bVar5 = UnityEngine_Object.op_Inequality(x_00,null), bVar5)) {
						pUVar6 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
						UnityEngine_GameObject.ctor(pUVar6,"Mesh");
						if ((pUVar6 == null) || ((((pUVar13 = UnityEngine_GameObject.get_transform(pUVar6), pUVar13 == 0x0 || (UnityEngine_Transform.SetParent(pUVar13,pUVar7,false), pUVar11 == null)) || (__this_00 = UnityEngine_GameObject.get_transform(pUVar11), __this_00 == null)) || (UnityEngine_Transform.get_worldToLocalMatrix(auStack_110,__this_00), pUVar8 == null)))) goto LAB_02ab4940;
						UnityEngine_Transform.get_localToWorldMatrix(auStack_150,pUVar8);
						auStack_1d0._0_8_ = auStack_110._0_8_;
						UStack_1b8.r = UStack_f8.r;
						UStack_1b8.g = UStack_f8.g;
						auStack_1d0._16_8_ = auStack_110._16_8_;
						UStack_1a8.r = UStack_e8.r;
						UStack_1a8.g = UStack_e8.g;
						UStack_1b8.b = UStack_f8.b;
						UStack_1b8.a = UStack_f8.a;
						fStack_198 = fStack_d8;
						fStack_194 = fStack_d4;
						UStack_1a8.b = UStack_e8.b;
						UStack_1a8.a = UStack_e8.a;
						auStack_210._8_8_ = pUStack_148;
						auStack_210._0_8_ = auStack_150;
						fStack_1f8 = (float)uStack_138;
						fStack_1f4 = uStack_138._4_4_;
						pUStack_200 = pUStack_140;
						fStack_1e8 = fStack_128;
						fStack_1e4 = fStack_124;
						fStack_1f0 = fStack_130;
						fStack_1ec = fStack_12c;
						fStack_1d8 = fStack_118;
						fStack_1d4 = fStack_114;
						fStack_1e0 = fStack_120;
						fStack_1dc = fStack_11c;
						func_0x02793410(&UStack_190,auStack_1d0,auStack_210,0);
						UStack_c0.m31 = UStack_190.m31;
						UStack_c0.m21 = UStack_190.m21;
						UStack_c0.m20 = UStack_190.m20;
						UStack_c0.m30 = UStack_190.m30;
						UStack_c0.m00 = UStack_190.m00;
						UStack_c0.m10 = UStack_190.m10;
						UStack_c0.m01 = UStack_190.m01;
						UStack_c0.m11 = UStack_190.m11;
						UStack_c0.m22 = UStack_190.m22;
						UStack_c0.m32 = UStack_190.m32;
						UStack_c0.m02 = UStack_190.m02;
						UStack_c0.m12 = UStack_190.m12;
						UStack_c0.m23 = UStack_190.m23;
						UStack_c0.m33 = UStack_190.m33;
						UStack_c0.m03 = UStack_190.m03;
						UStack_c0.m13 = UStack_190.m13;
						if ((x == null) || (pUVar14 = UnityEngine_MeshFilter.get_sharedMesh(x), pUVar14 == null)) goto LAB_02ab4940;
						UnityEngine_Mesh.get_bounds(&UStack_230,pUVar14);
						fVar22 = UStack_c0.m00 * UStack_230.m_Time;
						fVar23 = UStack_c0.m10 * UStack_230.m_Time;
						fVar24 = UStack_c0.m01 * UStack_230.m_Value;
						fVar27 = UStack_c0.m11 * UStack_230.m_Value;
						fVar25 = UStack_c0.m02 * UStack_230.m_InTangent;
						fVar28 = UStack_c0.m12 * UStack_230.m_InTangent;
						fVar34 = UStack_c0.m23 + UStack_230.m_Time * UStack_c0.m20 + UStack_230.m_Value * UStack_c0.m21 + UStack_230.m_InTangent * UStack_c0.m22;
						fVar30 = UStack_c0.m03;
						fVar32 = UStack_c0.m13;
						UVar36 = UnityEngine_Matrix4x4.GetRotation(&UStack_c0);
						UnityEngine_Transform.set_localRotation(pUVar13,UVar36);
						UVar35 = UnityEngine_Matrix4x4.GetLossyScale(&UStack_c0);
						UnityEngine_Transform.set_localScale(pUVar13,UVar35);
						pIVar19 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						fVar29 = *(float *)&pIVar19.interfaceType;
						fVar31 = *(float *)((long)&pIVar19.interfaceType + 4);
						fVar33 = (float)pIVar19.offset;
						UVar35.x = (UStack_c0.m03 + UStack_c0.m00 * fVar29 + UStack_c0.m01 * fVar31 + UStack_c0.m02 * fVar33) - (fVar30 + fVar22 + fVar24 + fVar25);
						UVar35.z = (UStack_c0.m23 + fVar29 * UStack_c0.m20 + fVar31 * UStack_c0.m21 + fVar33 * UStack_c0.m22) - fVar34;
						UVar35.y = (UStack_c0.m13 + UStack_c0.m10 * fVar29 + UStack_c0.m11 * fVar31 + UStack_c0.m12 * fVar33) - (fVar32 + fVar23 + fVar27 + fVar28);
						UnityEngine_Transform.set_localPosition(pUVar13,UVar35);
						pUVar6 = UnityEngine_Component.get_gameObject(pUVar13);
						if (pUVar6 == null) goto LAB_02ab4940;
						__this_01 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar6, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
						pUVar14 = UnityEngine_MeshFilter.get_sharedMesh(x);
						if (__this_01 == null) goto LAB_02ab4940;
						UnityEngine_MeshFilter.set_sharedMesh(__this_01,pUVar14);
						pUVar6 = UnityEngine_Component.get_gameObject(pUVar13);
						if (((pUVar6 == null) || (pUVar15 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar6, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__), x_00 == null)) || (value = UnityEngine_Renderer.get_sharedMaterials(x_00), pUVar15 == null)) goto LAB_02ab4940;
						UnityEngine_Renderer.set_sharedMaterials(pUVar15,value);
						pUVar14 = UnityEngine_MeshFilter.get_sharedMesh(x);
						if (pUVar14 == null) goto LAB_02ab4940;
						UnityEngine_Mesh.get_bounds(&UStack_230,pUVar14);
						fVar23 = UStack_230.m_InWeight;
						iVar4 = UStack_230.m_WeightedMode;
						fVar22 = UStack_230.m_OutTangent;
						UVar35 = UnityEngine_Matrix4x4.GetLossyScale(&UStack_c0);
						fVar22 = fVar22 * UVar35.x;
						fVar24 = (float)iVar4 * UVar35.y;
						fVar23 = fVar23 * UVar35.z;
						if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						fVar23 = SQRT(fVar23 * fVar23 + fVar22 * fVar22 + fVar24 * fVar24) * 0.9;
						fVar22 = 0.12;
						if (0.12 <= fVar23) {
							fVar22 = fVar23;
						}
					}
					if (*(int *)&SunsetCourt_GunRockets_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar5 = UnityEngine_Object.op_Equality( SunsetCourt_GunRockets_TypeInfo.interfaceOffsets[1].interfaceType, 0x0);
					if (bVar5) {
						if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						pUVar16 = SunsetCourt_GunFx.get_Fire();
						pIVar17 = SunsetCourt_GunFx.Mat(pUVar16,true,true,0xbc4);
						pSVar3 = SunsetCourt_GunRockets_TypeInfo;
						SunsetCourt_GunRockets_TypeInfo.interfaceOffsets[1].interfaceType = pIVar17;
						func_0x02614f88(pSVar3.interfaceOffsets + 1,pIVar17);
					}
					pUVar6 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(pUVar6,"Flame");
					if ((pUVar6 != null) && (pUVar8 = UnityEngine_GameObject.get_transform(pUVar6), pUVar8 != null)) {
						UnityEngine_Transform.SetParent(pUVar8,pUVar7,false);
						auVar2._4_8_ = 0;
						auVar2._0_4_ = -fVar22;
						UnityEngine_Transform.set_localPosition(pUVar8,(UnityEngine_Vector3_o)(auVar2 << 0x40));
						pUVar6 = UnityEngine_GameObject.CreatePrimitive(5);
						if (pUVar6 != null) {
							pUVar11 =  UnityEngine_GameObject.GetComponent<__Canon>(pUVar6, Method_UnityEngine_GameObject_GetComponent<Collider>__);
							UnityEngine_Object.Destroy(pUVar11);
							pUVar13 = UnityEngine_GameObject.get_transform(pUVar6);
							if (pUVar13 != null) {
								UnityEngine_Transform.SetParent(pUVar13,pUVar8,false);
								pUVar13 = UnityEngine_GameObject.get_transform(pUVar6);
								if (pUVar13 != null) {
									uVar26 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets.field_0xc;
									value_01.x = (float)uVar26 * 0.22;
									value_01.z = *(float *)((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1]. interfaceType + 4) * 0.22;
									value_01.y = (float)((ulong)uVar26 >> 0x20) * 0.22;
									UnityEngine_Transform.set_localScale(pUVar13,value_01);
									pUVar15 =  UnityEngine_GameObject.GetComponent<__Canon>(pUVar6, Method_UnityEngine_GameObject_GetComponent<MeshRenderer>__);
									if (pUVar15 != null) {
										UnityEngine_Renderer.set_sharedMaterial(pUVar15, SunsetCourt_GunRockets_TypeInfo.interfaceOffsets[1]. interfaceType);
										pUVar15 =  UnityEngine_GameObject.GetComponent<__Canon>(pUVar6, Method_UnityEngine_GameObject_GetComponent<MeshRenderer>__);
										if (pUVar15 != null) {
											UnityEngine_Renderer.set_shadowCastingMode(pUVar15,0);
											pUVar6 =  UnityEngine_Object.Instantiate<__Canon>(pUVar6,pUVar8,  Method_UnityEngine_Object_Instantiate<GameObject>__);
											if (pUVar6 != null) {
												pUVar13 = UnityEngine_GameObject.get_transform(pUVar6);
												auStack_110._8_4_ = 0.0;
												auStack_110._0_4_ = 0.0;
												auStack_110._4_4_ = 1.5707964;
												UVar36 = UnityEngine_Quaternion.Internal_FromEulerRad(auStack_110);
												if (pUVar13 != null) {
													UnityEngine_Transform.set_localRotation(pUVar13,UVar36);
													pUVar13 = UnityEngine_GameObject.get_transform(pUVar6);
													if (pUVar13 != null) {
														UnityEngine_Transform.set_localPosition(pUVar13,(UnityEngine_Vector3_o)(ZEXT412(0xbdf5c28f) << 0x40));
														pUVar13 = UnityEngine_GameObject.get_transform(pUVar6);
														if (pUVar13 != null) {
															value_02.z = 1.0;
															value_02.x = 0.09;
															value_02.y = 0.32;
															UnityEngine_Transform.set_localScale(pUVar13,value_02);
															pUVar6 =  UnityEngine_Object.Instantiate<__Canon>(pUVar6,pUVar8,  Method_UnityEngine_Object_Instantiate<GameObject>__);
															if (pUVar6 != null) {
																pUVar13 = UnityEngine_GameObject.get_transform(pUVar6);
																auStack_110._8_4_ = 0.0;
																auStack_110._0_4_ = 1.5707964;
																auStack_110._4_4_ = 1.5707964;
																UVar36 = UnityEngine_Quaternion.Internal_FromEulerRad(auStack_110);
																if (pUVar13 != null) {
																	UnityEngine_Transform.set_localRotation(pUVar13,UVar36);
																	pUVar6 =  func_0x02615454(UnityEngine_GameObject_TypeInfo);
																	UnityEngine_GameObject.ctor(pUVar6,"Glow");
																	if ((pUVar6 != null) && (pUVar13 = UnityEngine_GameObject.get_transform(pUVar6), pUVar13 != null)) {
																		UnityEngine_Transform.SetParent(pUVar13,pUVar8,false);
																		__this_02 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar6,

																										Method_UnityEngine_GameObject_AddComponent<Light>__);
																		if (__this_02 != null) {
																			UnityEngine_Light.set_type(__this_02,2);
																			value_03.b = 0.3;
																			value_03.a = 1.0;
																			value_03.r = 1.0;
																			value_03.g = 0.62;
																			UnityEngine_Light.set_color(__this_02,value_03);
																			UnityEngine_Light.set_range(__this_02,7.0);
																			UnityEngine_Light.set_intensity(__this_02,5.0);
																			UnityEngine_Light.set_shadows(__this_02,0);
																			pUVar6 = UnityEngine_Component.get_gameObject(pUVar7);
																			if (pUVar6 != null) {
																				__this_03 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar6,

																										Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
																				if ((!bVar5) && (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0)) {
																					func_0x02615088();
																				}
																				value_00 = SunsetCourt_GunFx.get_Motor();
																				if (__this_03 != null) {
																					UnityEngine_AudioSource.set_clip(__this_03,value_00);
																					UnityEngine_AudioSource.set_loop(__this_03,true);
																					UnityEngine_AudioSource.set_playOnAwake(__this_03,false);
																					UnityEngine_AudioSource.set_spatialBlend(__this_03,1.0);
																					UnityEngine_AudioSource.set_rolloffMode(__this_03,0);
																					UnityEngine_AudioSource.set_minDistance(__this_03,3.0);
																					UnityEngine_AudioSource.set_maxDistance(__this_03,160.0);
																					UnityEngine_AudioSource.set_dopplerLevel(__this_03,0.6);
																					if (r != null) {
																						r.t = pUVar7;
																						func_0x02614f88(&r.t,pUVar7);
																						r.flame = pUVar8;
																						func_0x02614f88(&r.flame,pUVar8);
																						r.glow = __this_02;
																						func_0x02614f88(&r.glow,__this_02);
																						r.motor = __this_03;
																						func_0x02614f88(&r.motor,__this_03);
																						ppUVar20 = &this.trail;
																						bVar5 = UnityEngine_Object.op_Equality(*ppUVar20, 0x0);
																						if (!bVar5) {
																							return;
																						}
																						pUVar16 =  SunsetCourt_GunFx.get_Smoke();
																						m = SunsetCourt_GunFx.Mat(pUVar16,false,true,0xbbc);
																						pUVar7 = UnityEngine_Component.get_transform(this);
																						pUVar18 = SunsetCourt_GunPS.Make("RocketTrail",m,900,-0.015,0, pUVar7);
																						this.trail = pUVar18;
																						func_0x02614f88(ppUVar20,pUVar18);
																						if (this.trail != null)
																						{
																							UStack_c8 = UnityEngine_ParticleSystem.get_sizeOverLifetime(this.trail);
																							UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_enabled(&UStack_c8,true);
																							keys =  func_0x02614ff8(UnityEngine_Keyframe___TypeInfo,3);
																							UStack_190.m00 = 0.0;
																							UStack_190.m10 = 0.0;
																							UStack_190.m20 = 0.0;
																							UStack_190.m30 = 0.0;
																							UStack_190.m21 = 0.0;
																							UStack_190.m01 = 0.0;
																							UStack_190.m11 = 0.0;
																							UnityEngine_Keyframe.ctor(&UStack_190,0.0,0.3);
																							if (keys != null) {
																								if (*(int *)(keys + 0x18) != 0) {
																									*(undefined8 *)(keys + 0x28) = UStack_190._8_8_;
																									*(undefined8 *)(keys + 0x20) = UStack_190._0_8_;
																									*(float *)(keys + 0x38) = UStack_190.m21;
																									*(undefined8 *)(keys + 0x30) = UStack_190._16_8_;
																									UStack_230.m_Time = 0.0;
																									UStack_230.m_Value = 0.0;
																									UStack_230.m_InTangent = 0.0;
																									UStack_230.m_OutTangent = 0.0;
																									UStack_230.m_OutWeight = 0.0;
																									UStack_230.m_WeightedMode = 0;
																									UStack_230.m_InWeight = 0.0;
																									UnityEngine_Keyframe.ctor(&UStack_230,0.3,1.0);
																									if ((*(uint *)(keys + 0x18) & 0xfffffffe) != 0) {
																										*(float *)(keys + 0x54) = UStack_230.m_OutWeight;
																										*(ulong *)(keys + 0x44) = CONCAT44(UStack_230.m_OutTangent, UStack_230.m_InTangent);
																										*(undefined8 *)(keys + 0x3c) = UStack_230._0_8_;
																										*(ulong *)(keys + 0x4c) = CONCAT44(UStack_230.m_InWeight, UStack_230.m_WeightedMode);
																										UStack_250.m_Time = 0.0;
																										UStack_250.m_Value = 0.0;
																										UStack_250.m_InTangent = 0.0;
																										UStack_250.m_OutTangent = 0.0;
																										UStack_250.m_OutWeight = 0.0;
																										UStack_250.m_WeightedMode = 0;
																										UStack_250.m_InWeight = 0.0;
																										UnityEngine_Keyframe.ctor(&UStack_250,1.0,2.4);
																										if (2 < *(uint *)(keys + 0x18)) {
																											*(float *)(keys + 0x70) = UStack_250.m_OutWeight;
																											*(undefined8 *)(keys + 0x68) = UStack_250._16_8_;
																											*(undefined8 *)(keys + 0x60) = UStack_250._8_8_;
																											*(undefined8 *)(keys + 0x58) = UStack_250._0_8_;
																											__this_04 =  func_0x02615454(UnityEngine_AnimationCurve_TypeInfo);
																										UnityEngine_AnimationCurve.ctor(__this_04,keys);
																										pUStack_148 = 0x0;
																										auStack_150._0_4_ = 0.0;
																										auStack_150._4_4_ = 0.0;
																										uStack_138._0_4_ = 0.0;
																										uStack_138._4_4_ = 0.0;
																										pUStack_140 = 0x0;
																										UnityEngine_ParticleSystem_MinMaxCurve.ctor( auStack_150,1.0,__this_04);
																										auStack_270._8_8_ = pUStack_148;
																										auStack_270._0_8_ = auStack_150;
																										fStack_258 = (float)uStack_138;
																										fStack_254 = uStack_138._4_4_;
																										pUStack_260 = pUStack_140;
																										UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_size(&UStack_c8,  auStack_270);
																										if (*ppUVar20 != null) {
																											UStack_d0 = UnityEngine_ParticleSystem.get_colorOverLifetime(*ppUVar20);
																										UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_enabled(&UStack_d0,true);
																										__this_05 =  func_0x02615454(UnityEngine_Gradient_TypeInfo);
																										UnityEngine_Gradient.ctor(__this_05);
																										colorKeys =  func_0x02614ff8(UnityEngine_GradientColorKey___TypeInfo,3);
																										UStack_288.color.r = 0.0;
																										UStack_288.color.g = 0.0;
																										UStack_288.color.b = 0.0;
																										UStack_288.color.a = 0.0;
																										UStack_288.time = 0.0;
																										col.b = 0.55;
																										col.a = 1.0;
																										col.r = 1.0;
																										col.g = 0.8;
																										UnityEngine_GradientColorKey.ctor(&UStack_288,col,0.0);
																										if (colorKeys != null) {
																											if (*(int *)(colorKeys + 0x18) != 0) {
																												*(float *)(colorKeys + 0x30) = UStack_288.time;
																												*(undefined8 *)(colorKeys + 0x28) = UStack_288.color._8_8_;
																												*(undefined8 *)(colorKeys + 0x20) = UStack_288.color._0_8_;
																												UStack_2a0.color.r = 0.0;
																												UStack_2a0.color.g = 0.0;
																												UStack_2a0.color.b = 0.0;
																												UStack_2a0.color.a = 0.0;
																												UStack_2a0.time = 0.0;
																												col_00.b = 1.0;
																												col_00.a = 1.0;
																												col_00.r = 1.0;
																												col_00.g = 1.0;
																												UnityEngine_GradientColorKey.ctor(&UStack_2a0,col_00,0.06);
																												if ((*(uint *)(colorKeys + 0x18) & 0xfffffffe) != 0) {
																													*(float *)(colorKeys + 0x44) = UStack_2a0.time;
																													*(undefined8 *)(colorKeys + 0x3c) = UStack_2a0.color._8_8_;
																													*(undefined8 *)(colorKeys + 0x34) = UStack_2a0.color._0_8_;
																													UStack_2b8.color.r = 0.0;
																													UStack_2b8.color.g = 0.0;
																													UStack_2b8.color.b = 0.0;
																													UStack_2b8.color.a = 0.0;
																													UStack_2b8.time = 0.0;
																													col_01.b = 0.85;
																													col_01.a = 1.0;
																													col_01.r = 0.85;
																													col_01.g = 0.85;
																													UnityEngine_GradientColorKey.ctor(&UStack_2b8,col_01,1.0);
																													if (2 < *(uint *)(colorKeys + 0x18)) {
																														*(float *)(colorKeys + 0x58) = UStack_2b8.time;
																														*(undefined8 *)(colorKeys + 0x50) = UStack_2b8.color._8_8_;
																														*(undefined8 *)(colorKeys + 0x48) = UStack_2b8.color._0_8_;
																														alphaKeys =  func_0x02614ff8(UnityEngine_GradientAlphaKey___TypeInfo,3);
																										UStack_2c0.alpha = 0.0;
																										UStack_2c0.time = 0.0;
																										UnityEngine_GradientAlphaKey.ctor(&UStack_2c0,0.9,0.0);
																										if (alphaKeys == null) goto LAB_02ab4940;
																										if (*(int *)(alphaKeys + 0x18) != 0) {
																											* (alphaKeys + 0x20) = UStack_2c0;
																											UStack_2c8.alpha = 0.0;
																											UStack_2c8.time = 0.0;
																											UnityEngine_GradientAlphaKey.ctor(&UStack_2c8,0.75,0.2);
																											if ((*(uint *)(alphaKeys + 0x18) & 0xfffffffe) != 0) {
																												* (alphaKeys + 0x28) = UStack_2c8;
																												UStack_2d0.alpha = 0.0;
																												UStack_2d0.time = 0.0;
																												UnityEngine_GradientAlphaKey.ctor(&UStack_2d0,0.0,1.0);
																												if (2 < *(uint *)(alphaKeys + 0x18)) {
																													* (alphaKeys + 0x30) = UStack_2d0;
																													if (__this_05 != null) {
																														UnityEngine_Gradient.SetKeys(__this_05,colorKeys,alphaKeys);

																										UnityEngine_ParticleSystem_MinMaxGradient.op_Implicit( auStack_110,__this_05);
																										auStack_310._8_8_ = CONCAT44(auStack_110._12_4_,auStack_110._8_4_);
																										auStack_310._0_8_ = auStack_110._0_8_;
																										UStack_2f8.r = UStack_f8.r;
																										UStack_2f8.g = UStack_f8.g;
																										pUStack_300 =  auStack_110._16_8_;
																										UStack_2e8.r = UStack_e8.r;
																										UStack_2e8.g = UStack_e8.g;
																										UStack_2f8.b = UStack_f8.b;
																										UStack_2f8.a = UStack_f8.a;
																										UStack_2e8.b = UStack_e8.b;
																										UStack_2e8.a = UStack_e8.a;
																										UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_color(&UStack_d0,  auStack_310);
																										return;
																										}
																										goto LAB_02ab4940;
																										}
																										}
																										}
																										}
																										}
																										}
																										goto LAB_02ab4944;
																										}
																										}
																										goto LAB_02ab4940;
																										}
																									}
																								}
		LAB_02ab4944:
																								ThrowIndexOutOfRangeException();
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
		LAB_02ab4940:
		ThrowNullReferenceException();
	}

	private void Update()
	{
		uint length;
		bool bVar1;
		bool bVar2;
		SunsetCourt_GunRockets_c *pSVar3;
		MethodInfo *method_00;
		long lVar4;
		System_Collections_Generic_List_CourtworkAvatar__o *into;
		float now;
		float fVar5;
		undefined1 auStack_68 [8];
		void *pvStack_60;
		char cStack_58;
		undefined7 uStack_57;
		System_Collections_Generic_List_T__c *pSStack_50;
		void *pvStack_48;
		System_Object_array *pSStack_40;

		pSStack_50 = 0x0;
		pvStack_48 = (void *)0x0;
		pSStack_40 = 0x0;
		now = UnityEngine_Time.get_time();
		fVar5 = UnityEngine_Time.get_deltaTime();
		if (this.rockets != null) {
			fVar5 = (float)NEON_fminnm(fVar5,0x3d4ccccd);
			System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_68, this.rockets,null);
			pvStack_48 = pvStack_60;
			pSStack_40 = CONCAT71(uStack_57,cStack_58);
			bVar1 = false;
			pvStack_60 = (void *)0x0;
			pSStack_50 = auStack_68;
			cStack_58 = '\0';
			auStack_68 = (undefined1  [8])&stack0xffffffffffffffb0;
			while (bVar2 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext( &stack0xffffffffffffffb0,null), bVar2) {
				bVar1 = *(bool *)(pSStack_40.m_Items + 8) != false || bVar1;
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_68, 0x0);
			if (cStack_58 != '\0') {
		LAB_02ab4b44:
				FUN_0264fc44();
			}
			if (!bVar1) {
				return;
			}
			if (*(int *)&SunsetCourt_GunRockets_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pSVar3 = SunsetCourt_GunRockets_TypeInfo;
			lVar4 = *(long *)&SunsetCourt_GunRockets_TypeInfo.interfaceOffsets.offset;
			if (lVar4 != 0) {
				length = *(uint *)(lVar4 + 0x18);
				method_00 = (ulong)length;
				*(undefined4 *)(lVar4 + 0x18) = 0;
				*(int *)(lVar4 + 0x1c) = *(int *)(lVar4 + 0x1c) + 1;
				if (0 < (int)length) {
					System_Array.Clear(*(System_Array_o **)(lVar4 + 0x10),0,length);
					pSVar3 = SunsetCourt_GunRockets_TypeInfo;
				}
				into = *(System_Collections_Generic_List_CourtworkAvatar__o **) &pSVar3.interfaceOffsets.offset;
				if (*(int *)&SunsetCourt_GunWounds_TypeInfo.field_0xdc == 0) {
					func_0x02615088(SunsetCourt_GunWounds_TypeInfo);
				}
				SunsetCourt_GunWounds.Candidates(0x0,into,method_00);
				if (this.rockets != null) {
					System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_68, this.rockets,null);
					pvStack_48 = pvStack_60;
					pSStack_40 = CONCAT71(uStack_57,cStack_58);
					pvStack_60 = (void *)0x0;
					pSStack_50 = auStack_68;
					cStack_58 = '\0';
					auStack_68 = (undefined1  [8])&stack0xffffffffffffffb0;
					while (bVar1 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext( &stack0xffffffffffffffb0,null), bVar1) {
						if (*(bool *)(pSStack_40.m_Items + 8) != false) {
							SunsetCourt_GunRockets.Step(this,pSStack_40,now,fVar5,method_00);
						}
					}
					System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_68, 0x0);
					if (cStack_58 == '\0') {
						return;
					}
					goto LAB_02ab4b44;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Step(GunRockets.Rocket r, float now, float dt)
	{
		uint length;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;
		UnityEngine_Vector3_c *pUVar1;
		char cVar2;
		SunsetCourt_CourtworkAvatar_o *a;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		UnityEngine_GameObject_o *pUVar6;
		SunsetCourt_GunRockets_o *__this_00;
		ulong uVar7;
		SunsetCourt_GunExplosion_c *pSVar8;
		UnityEngine_AudioClip_o *clip;
		MethodInfo *method_00;
		System___Canon_o *pSVar9;
		SunsetCourt_VRHand_o *pSVar10;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		UnityEngine_Vector3_o *pUVar11;
		MethodInfo *method_05;
		SunsetCourt_CourtworkAvatar_o *method_06;
		MethodInfo *in_x3;
		Il2CppRuntimeInterfaceOffsetPair *pIVar12;
		long lVar13;
		UnityEngine_Light_o *__this_01;
		int iVar14;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *pUVar15;
		UnityEngine_AudioSource_o *__this_02;
		UnityEngine_ParticleSystem_o *pUVar16;
		float fVar17;
		Il2CppClass *pIVar18;
		float extraout_var;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		undefined8 uVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		undefined4 uVar33;
		float fVar34;
		undefined4 uVar36;
		undefined8 uVar35;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		UnityEngine_Vector3_o UVar41;
		UnityEngine_Vector3_o normal;
		UnityEngine_Vector3_o v;
		UnityEngine_Vector3_o v_00;
		UnityEngine_Vector3_o v_01;
		UnityEngine_Vector3_o normal_00;
		UnityEngine_Vector3_o v_02;
		UnityEngine_Vector3_o normal_01;
		UnityEngine_Vector3_o dir;
		UnityEngine_Vector3_o dir_00;
		UnityEngine_Vector3_o UVar42;
		UnityEngine_Vector3_o UVar43;
		UnityEngine_Vector3_o dir_01;
		UnityEngine_Vector3_o at;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o at_00;
		UnityEngine_Vector3_o at_01;
		UnityEngine_Vector3_o at_02;
		UnityEngine_Vector3_o from;
		UnityEngine_Vector3_o at_03;
		UnityEngine_Vector3_o from_00;
		UnityEngine_Vector3_o UVar44;
		UnityEngine_Vector3_o shotDir;
		UnityEngine_Quaternion_o UVar45;
		UnityEngine_Color_o c_03;
		float fStack_254;
		float fStack_230;
		float fStack_20c;
		float fStack_208;
		float fStack_204;
		undefined1 auStack_200 [48];
		undefined1 auStack_1d0 [24];
		UnityEngine_Vector3_o UStack_1b8;
		float fStack_1ac;
		UnityEngine_Transform_o *pUStack_1a8;
		System_Collections_Generic_List_Enumerator_T__o SStack_1a0;
		UnityEngine_Vector3_o UStack_188;
		float fStack_17c;
		UnityEngine_Transform_o *pUStack_178;
		undefined1 auStack_170 [16];
		undefined8 uStack_160;
		char cStack_158;
		undefined1 auStack_150 [16];
		SunsetCourt_CourtworkAvatar_o *pSStack_140;
		undefined1 auStack_138 [16];
		UnityEngine_Transform_o *pUStack_128;
		undefined1 auStack_120 [24];
		undefined8 uStack_108;
		UnityEngine_Vector2_o UStack_100;
		UnityEngine_EntityId_o UStack_f8;
		undefined1 auStack_f0 [16];
		undefined8 uStack_e0;
		float fStack_d8;
		UnityEngine_RaycastHit_o UStack_d0;
		UnityEngine_Vector3_o UStack_a0;
		undefined4 uStack_94;
		UnityEngine_Vector3_o UStack_90;
		undefined4 uStack_84;

		fStack_d8 = 0.0;
		uStack_e0 = 0x0;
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
		func_0x05c33a50(auStack_170,0,0x90);
		if (r == null) goto LAB_02ab5d50;
		fVar24 = r.born;
		pUVar15 = r.t;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar4 = UnityEngine_Object.op_Equality(pUVar15,null);
		if (bVar4) {
			r.live = false;
			return;
		}
		fVar24 = now - fVar24;
		if (4.5 <= fVar24) {
			pUVar11 = &r.pos;
			fVar24 = pUVar11.x;
			fVar25 = (r.pos).y;
			fVar17 = (r.pos).z;
			UVar43 = *pUVar11;
			UVar41 = *pUVar11;
			UVar44 = *pUVar11;
			UVar42 = *pUVar11;
			fVar28 = (r.vel).x;
			uVar33 = (r.vel).y;
			uVar36 = (r.vel).z;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar28 = SQRT(fVar28 * fVar28 + (float)uVar33 * (float)uVar33 + (float)uVar36 * (float)uVar36);
			if (fVar28 <= 1e-05) {
				pIVar18 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
				fVar28 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
			}
			else {
				uVar20 = (r.vel).x;
				uVar22 = (r.vel).y;
				pIVar18 = CONCAT44((float)uVar22 / fVar28,(float)uVar20 / fVar28);
				fVar28 = (r.vel).z / fVar28;
			}
			normal_01.x = -SUB84(pIVar18,0);
			fVar26 = -(float)((ulong)pIVar18 >> 0x20);
			normal_01.z = -fVar28;
			if (r != null) {
				r.live = false;
				if (r.motor != null) {
					UnityEngine_AudioSource.Stop(r.motor);
					if ((r.t != null) && (pUVar6 = UnityEngine_Component.get_gameObject(r.t), pUVar6 != null)) {
						UnityEngine_GameObject.SetActive(pUVar6,false);
						if (*(int *)&SunsetCourt_GunExplosion_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						auStack_f0._0_4_ = 0;
						auStack_f0[4] = 0;
						auStack_f0[5] = 0;
						auStack_f0[6] = 0;
						auStack_f0[7] = 0;
						auStack_f0._8_8_ = 0;
						uStack_e0 = 0x0;
						UStack_d0.m_Point.z = 0.0;
						UStack_d0.m_Normal.x = 0.0;
						UStack_d0.m_Point.x = 0.0;
						UStack_d0.m_Point.y = 0.0;
						pUStack_128 = 0x0;
						auStack_138._8_4_ = 0.0;
						auStack_138._12_4_ = 0.0;
						auStack_120._8_4_ = 0.0;
						auStack_120._12_4_ = 0.0;
						auStack_120._0_4_ = 0.0;
						auStack_120._4_4_ = 0.0;
						uStack_108._0_4_ = 0;
						uStack_108._4_4_ = 0.0;
						auStack_120._16_4_ = 0;
						auStack_120[0x14] = 0;
						auStack_120[0x15] = 0;
						auStack_120[0x16] = 0;
						auStack_120[0x17] = 0;
						UStack_f8.m_rawData = 0;
						UStack_100.x = 0.0;
						UStack_100.y = 0.0;
						UStack_d0.m_FaceID = 0;
						UStack_d0.m_Distance = 0.0;
						UStack_d0.m_Normal.y = 0.0;
						UStack_d0.m_Normal.z = 0.0;
						UStack_d0.m_Collider.m_rawData = 0;
						UStack_d0.m_UV.x = 0.0;
						UStack_d0.m_UV.y = 0.0;
						auStack_150._8_8_ = 0;
						auStack_150._0_4_ = 0;
						auStack_150[4] = 0;
						auStack_150[5] = 0;
						auStack_150[6] = 0;
						auStack_150[7] = 0;
						auStack_138._0_4_ = 0.0;
						auStack_138._4_4_ = 0.0;
						pSStack_140 = 0x0;
						pSVar8 = SunsetCourt_GunExplosion_TypeInfo;
						if (*(int *)&SunsetCourt_GunExplosion_TypeInfo.field_0xdc == 0) {
							pSVar8 = func_0x02615088();
						}
						SunsetCourt_GunExplosion.Ensure(pSVar8);
						if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						clip = SunsetCourt_GunFx.get_Boom();
						fVar28 = UnityEngine_Random.Range(0.95,1.04);
						SunsetCourt_GunFx.PlayAt(clip,UVar42,1.0,fVar28,400.0);
						UVar42.x = fVar24 + normal_01.x * 0.4;
						UVar42.y = fVar25 + fVar26 * 0.4;
						UVar42.z = fVar17 + normal_01.z * 0.4;
						c_03.b = 0.42;
						c_03.a = 1.0;
						c_03.r = 1.0;
						c_03.g = 0.72;
						SunsetCourt_GunFlash.At(UVar42,c_03,28.0,18.0,0.4,method_00);
						iVar14 = 0x22;
						fVar32 = fVar24 + normal_01.x * 0.3;
						fVar29 = fVar25 + fVar26 * 0.3;
						fVar28 = fVar17 + normal_01.z * 0.3;
						auStack_200._32_4_ = fVar32;
						auStack_200._16_4_ = fVar29;
						auStack_200._0_4_ = fVar28;
						do {
							pIVar18 = SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets.interfaceType;
							UVar42 = UnityEngine_Random.get_insideUnitSphere();
							fVar30 = fVar32 + UVar42.x * 0.4;
							fVar38 = fVar29 + UVar42.y * 0.4;
							fVar39 = fVar28 + UVar42.z * 0.4;
							UVar42 = UnityEngine_Random.get_insideUnitSphere();
							fVar34 = UnityEngine_Random.Range(0.7,1.7);
							fVar37 = UnityEngine_Random.Range(0.35,0.8);
							fVar29 = (float)auStack_200._16_4_;
							fVar32 = (float)auStack_200._32_4_;
							fVar28 = (float)auStack_200._0_4_;
							c.b = 1.0;
							c.r = 1.0;
							c.g = 1.0;
							c.a = 1.0;
							v.y = fVar26 * 2.5 + UVar42.y * 5.0;
							v.x = normal_01.x * 2.5 + UVar42.x * 5.0;
							v.z = normal_01.z * 2.5 + UVar42.z * 5.0;
							at_00.y = fVar38;
							at_00.x = fVar30;
							at_00.z = fVar39;
							SunsetCourt_GunExplosion.Emit(pIVar18,at_00,v,fVar34,fVar37,c,method_01);
							iVar14 = iVar14 + -1;
						} while (iVar14 != 0);
						iVar14 = 0x2c;
						fStack_230 = 0.6;
						do {
							fVar28 = UnityEngine_Random.Range(0.08,0.2);
							pUVar16 = *(UnityEngine_ParticleSystem_o **) &SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets.offset;
							UVar42 = UnityEngine_Random.get_insideUnitSphere();
							fVar39 = (float)auStack_200._32_4_ + UVar42.x * 0.7;
							fVar38 = (float)auStack_200._16_4_ + UVar42.y * 0.7;
							fVar29 = (float)auStack_200._0_4_ + UVar42.z * 0.7;
							UVar42 = UnityEngine_Random.get_insideUnitSphere();
							fVar40 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType;
							uVar35 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
							fVar32 = UnityEngine_Random.Range(0.6,2.0);
							v_00.y = fVar26 * 0.8 + UVar42.y * 2.6 + (float)((ulong)uVar35 >> 0x20) * fVar32;
							v_00.x = normal_01.x * 0.8 + UVar42.x * 2.6 + (float)uVar35 * fVar32;
							fVar34 = UnityEngine_Random.Range(0.9,2.2);
							fVar37 = UnityEngine_Random.Range(3.0,7.0);
							fVar30 = UnityEngine_Random.Range(0.75,0.95);
							c_00.g = fVar28 * 0.95;
							c_00.r = fVar28;
							c_00.b = fVar28 * 0.9;
							c_00.a = fVar30;
							v_00.z = normal_01.z * 0.8 + UVar42.z * 2.6 + fVar40 * fVar32;
							at_01.y = fVar38;
							at_01.x = fVar39;
							at_01.z = fVar29;
							SunsetCourt_GunExplosion.Emit(pUVar16,at_01,v_00,fVar34,fVar37,c_00,method_02);
							iVar14 = iVar14 + -1;
						} while (iVar14 != 0);
						iVar14 = 0x5a;
						do {
							pIVar18 = SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[1].interfaceType;
							UVar42 = UnityEngine_Random.get_insideUnitSphere();
							if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							fVar28 = normal_01.x * 0.4 + UVar42.x;
							fVar29 = fVar26 * 0.4 + UVar42.y;
							fVar32 = normal_01.z * 0.4 + UVar42.z;
							fVar34 = SQRT(fVar32 * fVar32 + fVar28 * fVar28 + fVar29 * fVar29);
							if (fVar34 <= 1e-05) {
								pIVar12 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
								fVar28 = *(float *)&pIVar12.interfaceType;
								fVar29 = *(float *)((long)&pIVar12.interfaceType + 4);
								fVar32 = (float)pIVar12.offset;
							}
							else {
								fVar28 = fVar28 / fVar34;
								fVar29 = fVar29 / fVar34;
								fVar32 = fVar32 / fVar34;
							}
							fVar34 = UnityEngine_Random.Range(8.0,28.0);
							fVar37 = UnityEngine_Random.Range(0.02,0.045);
							fVar30 = UnityEngine_Random.Range(0.3,1.1);
							fVar38 = UnityEngine_Random.Range(0.55,0.85);
							c_01.g = fVar38;
							c_01.r = 1.0;
							c_01.b = 0.3;
							c_01.a = 1.0;
							v_01.y = fVar29 * fVar34;
							v_01.x = fVar28 * fVar34;
							v_01.z = fVar32 * fVar34;
							at_02.y = (float)auStack_200._16_4_;
							at_02.x = (float)auStack_200._32_4_;
							at_02.z = (float)auStack_200._0_4_;
							SunsetCourt_GunExplosion.Emit(pIVar18,at_02,v_01,fVar37,fVar30,c_01, method_03);
							iVar14 = iVar14 + -1;
						} while (iVar14 != 0);
						pIVar12 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						fVar28 = (float)pIVar12[1].offset;
						fVar29 = *(float *)&pIVar12[1].field_0xc;
						fVar32 = *(float *)&pIVar12[2].interfaceType;
						UVar42 = *((long)&pIVar12[2].interfaceType + 4);
						if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						from.y = fVar25 + fVar29 * 0.5;
						from.x = fVar24 + fVar28 * 0.5;
						from.z = fVar17 + fVar32 * 0.5;
						bVar4 = SunsetCourt_GunBlood.World(from,UVar42,2.5,&UStack_d0);
						fVar28 = UStack_d0.m_Normal.x;
						if ((!bVar4) || (fVar29 = UStack_d0.m_Normal.y, UStack_d0.m_Normal.y <= 0.6)) {
							fVar28 = ABS(fVar26);
							if (fVar28 <= 1.0) {
								fVar28 = 1.0;
							}
							fVar32 = *(float *)((long)&UnityEngine_Mathf_TypeInfo.interfaceOffsets.interfaceType + 4);
							fVar29 = fVar28 * 1e-06;
							if (fVar28 * 1e-06 <= fVar32) {
								fVar29 = fVar32;
							}
							if (fVar29 <= ABS(1.0 - fVar26)) {
								fVar28 = UnityEngine_Random.Range(2.0,2.8);
								normal_01.y = fVar26;
								SunsetCourt_GunBlood.Scorch(UVar44,normal_01,fVar28);
							}
						}
						else {
							fVar32 = UStack_d0.m_Normal.z;
							UVar44.y = UStack_d0.m_Point.y;
							UVar44.x = UStack_d0.m_Point.x;
							UVar44.z = UStack_d0.m_Point.z;
							fVar34 = UnityEngine_Random.Range(2.6,3.4);
							normal_00.y = fVar29;
							normal_00.x = fVar28;
							normal_00.z = fVar32;
							SunsetCourt_GunBlood.Scorch(UVar44,normal_00,fVar34);
							iVar14 = 0;
							do {
								fVar28 = UnityEngine_Random.Range(-6.0,6.0);
								SStack_1a0._8_8_ = SStack_1a0._8_8_ & 0xffffffff00000000;
								fVar29 = 0.0;
								uVar35._0_4_ = 0.0;
								uVar35._4_4_ = 0.0;
								SStack_1a0._list =  ((ulong)(uint)(((float)iVar14 * 13.846154 + fVar28) * 0.017453292) << 0x20);
								UVar45 = UnityEngine_Quaternion.Internal_FromEulerRad(&SStack_1a0);
								UVar42 = UnityEngine_Quaternion.op_Multiply(UVar45,* &UnityEngine_Vector3_TypeInfo.interfaceOffsets[4].offset);
								auStack_200._16_4_ = UVar42.y;
								auStack_200._20_4_ = fVar29;
								auStack_200._0_4_ = UVar42.x;
								auStack_200._4_4_ = extraout_var;
								uVar23 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
								fVar39 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType;
								fVar37 = UVar42.z * 0.4 + UStack_d0.m_Point.z;
								pUVar16 = *(UnityEngine_ParticleSystem_o **) &SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[1].offset;
								auStack_200._32_4_ = (float)auStack_200._0_4_ * 0.4 + UStack_d0.m_Point.x + (float)uVar23 * 0.15;
								auStack_200._36_4_ = (float)auStack_200._16_4_ * 0.4 + UStack_d0.m_Point.y + (float)((ulong)uVar23 >> 0x20) * 0.15;
								auStack_200._40_4_ = 0.0;
								auStack_200._44_4_ = 0.0;
								auStack_200._24_8_ = uVar35;
								fVar28 = UnityEngine_Random.Range(4.0,9.0);
								fVar38 = (float)auStack_200._0_8_;
								fVar30 = (float)auStack_200._16_8_;
								pIVar12 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
								fVar40 = (float)pIVar12[1].offset;
								fVar27 = *(float *)&pIVar12[1].field_0xc;
								fVar31 = *(float *)&pIVar12[2].interfaceType;
								fVar29 = UnityEngine_Random.Range(0.2,1.2);
								fVar32 = UnityEngine_Random.Range(0.5,1.1);
								fVar34 = UnityEngine_Random.Range(1.4,2.8);
								c_02.b = 0.44;
								c_02.r = 0.55;
								c_02.g = 0.5;
								c_02.a = 0.55;
								v_02.y = fVar30 * fVar28 + fVar27 * fVar29;
								v_02.x = fVar38 * fVar28 + fVar40 * fVar29;
								v_02.z = UVar42.z * fVar28 + fVar31 * fVar29;
								at_03.z = fVar37 + fVar39 * 0.15;
								at_03.x = (float)auStack_200._32_4_;
								at_03.y = (float)auStack_200._36_4_;
								SunsetCourt_GunExplosion.Emit(pUVar16,at_03,v_02,fVar32,fVar34,c_02,method_04);
								iVar14 = iVar14 + 1;
							} while (iVar14 != 0x1a);
						}
						pSVar8 = SunsetCourt_GunExplosion_TypeInfo;
						pIVar18 = SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[2].interfaceType;
						if (pIVar18 != null) {
							length = *(uint *)&pIVar18.namespaze;
							method_05 = (ulong)length;
							iVar14 = *(int *)((long)&pIVar18.namespaze + 4);
							*(undefined4 *)&pIVar18.namespaze = 0;
							*(int *)((long)&pIVar18.namespaze + 4) = iVar14 + 1;
							if (0 < (int)length) {
								in_x3 = 0x0;
								System_Array.Clear(pIVar18.name,0,length);
								pSVar8 = SunsetCourt_GunExplosion_TypeInfo;
							}
							pIVar18 = pSVar8.interfaceOffsets[2].interfaceType;
							if (*(int *)&SunsetCourt_GunWounds_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							SunsetCourt_GunWounds.Candidates(0x0, pIVar18,method_05);
							pIVar18 = SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[2].interfaceType;
							if (pIVar18 != null) {
								System_Collections_Generic_List<__Canon>.GetEnumerator(&SStack_1a0,pIVar18, 0x0);
								bVar4 = false;
								auStack_f0._8_4_ = SStack_1a0._index;
								auStack_f0._12_4_ = SStack_1a0._version;
								auStack_f0._0_8_ = SStack_1a0._list;
								uStack_e0 = SStack_1a0._current;
								bVar3 = false;
								auStack_170._8_8_ = auStack_f0;
								from_00.x = fVar24 + normal_01.x * 0.05;
								uStack_160._0_4_ = 0.0;
								uStack_160._4_4_ = 0.0;
								cStack_158 = '\0';
								auStack_200._32_4_ = 1.6;
								while (bVar5 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext( auStack_f0,null), a = uStack_e0, bVar5)
								{
									if (!bVar4) {
										if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										bVar4 = true;
									}
									bVar5 = UnityEngine_Object.op_Equality(a,null);
									if (!bVar5) {
										bVar5 = UnityEngine_Object.op_Equality(a.model,null);
										if (!bVar5) {
											if (!bVar3) {
												if (*(int *)&SunsetCourt_GunGibs_TypeInfo.field_0xdc == 0) {
													func_0x02615088();
												}
												bVar3 = true;
											}
											bVar5 = SunsetCourt_GunGibs.IsDown(a);
											if (!bVar5) {
												fVar28 = fStack_230;
												if (0.6 <= a.scale) {
													fVar28 = a.scale;
												}
												UVar42 = UnityEngine_Transform.get_position(a.model);
												pIVar12 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
												fVar29 = (float)pIVar12[1].offset;
												fVar32 = *(float *)&pIVar12[1].field_0xc;
												fVar34 = *(float *)&pIVar12[2].interfaceType;
												if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
													func_0x02615088();
												}
												fVar37 = fVar28 * 1.1;
												fVar30 = (UVar42.x + fVar37 * fVar29) - fVar24;
												fVar38 = (UVar42.y + fVar37 * fVar32) - fVar25;
												fVar34 = (UVar42.z + fVar37 * fVar34) - fVar17;
												fVar37 = SQRT(fVar30 * fVar30 + fVar38 * fVar38 + fVar34 * fVar34);
												fVar32 = fVar37 + fVar28 * -0.25;
												fVar29 = 0.0;
												if (0.0 <= fVar32) {
													fVar29 = fVar32;
												}
												if (fVar29 <= 7.0) {
													if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
														func_0x02615088();
													}
													if (fVar37 <= 1e-05) {
														pIVar12 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
														fVar30 = *(float *)&pIVar12.interfaceType;
														fVar38 = *(float *)((long)&pIVar12.interfaceType + 4);
														fVar34 = (float)pIVar12.offset;
													}
													else {
														fVar30 = fVar30 / fVar37;
														fVar38 = fVar38 / fVar37;
														fVar34 = fVar34 / fVar37;
													}
													if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
														func_0x02615088();
													}
													fVar32 = 0.0;
													if (0.0 <= fVar37 + -0.3) {
														fVar32 = fVar37 + -0.3;
													}
													dir.y = fVar38;
													dir.x = fVar30;
													dir.z = fVar34;
													from_00.y = fVar25 + fVar26 * 0.05;
													from_00.z = fVar17 + normal_01.z * 0.05;
													bVar5 = SunsetCourt_GunBlood.World(from_00,dir,fVar32, auStack_120);
													if (!bVar5) {
														if (fVar29 <= 3.0) {
															SunsetCourt_GunGibs.Explode(a,UVar41);
														}
														else {
															if (4.5 <= fVar29) {
																if (6.0 <= fVar29) {
																	iVar14 = 1;
																}
																else {
																	iVar14 = 2;
																}
															}
															else {
																iVar14 = 3;
															}
															do {
																UVar42 = UnityEngine_Transform.get_position(a.model);
																auStack_200._0_4_ = UVar42.x;
																auStack_200._16_4_ = UVar42.z;
																pIVar12 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
																fVar32 = (float)pIVar12[1].offset;
																fVar34 = *(float *)&pIVar12[1].field_0xc;
																fVar37 = *(float *)&pIVar12[2].interfaceType;
																fVar29 = UnityEngine_Random.Range(0.3,(float)auStack_200._32_4_);
																UVar44 = UnityEngine_Random.get_insideUnitSphere();
																if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
																	func_0x02615088();
																}
																fVar29 = fVar28 * fVar29;
																fVar32 = ((float)auStack_200._0_4_ + fVar32 * fVar29 + UVar44.x * 0.12) - fVar24;
																fVar34 = (UVar42.y + fVar34 * fVar29 + UVar44.y * 0.12) - fVar25;
																fVar29 = ((float)auStack_200._16_4_ + fVar37 * fVar29 + UVar44.z * 0.12) - fVar17;
																fVar37 = SQRT(fVar29 * fVar29 + fVar32 * fVar32 + fVar34 * fVar34);
																if (fVar37 <= 1e-05) {
																	pIVar12 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
																	fVar30 = *(float *)&pIVar12.interfaceType;
																	fVar38 = *(float *)((long)&pIVar12.interfaceType + 4);
																	fVar39 = (float)pIVar12.offset;
																}
																else {
																	fVar30 = fVar32 / fVar37;
																	fVar38 = fVar34 / fVar37;
																	fVar39 = fVar29 / fVar37;
																}
																if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
																	func_0x02615088();
																}
																dir_00.y = fVar38;
																dir_00.x = fVar30;
																dir_00.z = fVar39;
																method_06 = a;
																bVar5 = SunsetCourt_GunWounds.Trace(UVar43,dir_00,fVar37 + 0.5, 0x0, auStack_150,a,in_x3);
																if (bVar5) {
																	pUStack_178 = pUStack_128;
																	UStack_188.z = (float)auStack_138._8_4_;
																	fStack_17c = (float)auStack_138._12_4_;
																	SStack_1a0._index = auStack_150._8_4_;
																	SStack_1a0._version = auStack_150._12_4_;
																	SStack_1a0._list = auStack_150._0_8_;
																	UStack_188.x = (float)auStack_138._0_4_;
																	UStack_188.y = (float)auStack_138._4_4_;
																	SStack_1a0._current = pSStack_140;
																	if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
																		func_0x02615088();
																	}
																	if (fVar37 <= 1e-05) {
																		pIVar12 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
																		fVar32 = *(float *)&pIVar12.interfaceType;
																		fVar34 = *(float *)((long)&pIVar12.interfaceType + 4);
																		fVar29 = (float)pIVar12.offset;
																	}
																	else {
																		fVar32 = fVar32 / fVar37;
																		fVar34 = fVar34 / fVar37;
																		fVar29 = fVar29 / fVar37;
																	}
																	pUStack_1a8 = pUStack_178;
																	UStack_1b8.z = UStack_188.z;
																	fStack_1ac = fStack_17c;
																	auStack_1d0._8_4_ = SStack_1a0._index;
																	auStack_1d0._12_4_ = SStack_1a0._version;
																	auStack_1d0._0_8_ = SStack_1a0._list;
																	UStack_1b8.x = UStack_188.x;
																	UStack_1b8.y = UStack_188.y;
																	auStack_1d0._16_8_ = SStack_1a0._current;
																	shotDir.y = fVar34;
																	shotDir.x = fVar32;
																	shotDir.z = fVar29;
																	SunsetCourt_GunWounds.Wound(auStack_1d0,shotDir,1.4, false,method_06);
																}
																iVar14 = iVar14 + -1;
															} while (iVar14 != 0);
														}
													}
												}
											}
										}
									}
								}
								System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_170._8_8_, 0x0);
								if (cStack_158 != '\0') {
									FUN_0264fc44();
								}
								x = *(UnityEngine_Object_o **) &SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[2].offset;
								if ((!bVar4) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
									func_0x02615088();
								}
								bVar4 = UnityEngine_Object.op_Equality(x,null);
								if (bVar4) {
									pSVar9 = UnityEngine_Object.FindAnyObjectByType<__Canon>( Method_UnityEngine_Object_FindAnyObjectByType<VRPlayerRig>__);
									pSVar8 = SunsetCourt_GunExplosion_TypeInfo;
									*(System___Canon_o **)&SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[2].offset = pSVar9;
									func_0x02614f88(&pSVar8.interfaceOffsets[2].offset,pSVar9);
								}
								bVar4 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **) &SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[2].offset, 0x0);
								if (!bVar4) {
									return;
								}
								lVar13 = *(long *)&SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[2].offset;
								if (lVar13 != 0) {
									bVar4 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **)(lVar13 + 0x100), 0x0);
									if (!bVar4) {
										return;
									}
									lVar13 = *(long *)&SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[2].offset;
									if ((lVar13 != 0) && (pUVar15 = *(UnityEngine_Transform_o **)(lVar13 + 0x100), pUVar15 != null)) {
										UVar42 = UnityEngine_Transform.get_position(pUVar15);
										if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										fVar17 = UVar42.z - fVar17;
										fVar24 = UVar42.x - fVar24;
										fVar25 = UVar42.y - fVar25;
										fVar24 = SQRT(fVar17 * fVar17 + fVar24 * fVar24 + fVar25 * fVar25) / -25.0 + 1.0;
										if (fVar24 < 0.0) {
											return;
										}
										fVar25 = 1.0;
										if ((fVar24 <= 1.0) && (fVar25 = fVar24, fVar24 <= 0.0)) {
											return;
										}
										lVar13 = *(long *)&SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[2].offset;
										if ((lVar13 != 0) && (pSVar10 = *(SunsetCourt_VRHand_o **)(lVar13 + 0x108), pSVar10 != null)) {
											fVar24 = fVar25 * 0.35 + 0.05;
											SunsetCourt_VRHand.Haptic(pSVar10,fVar25,fVar24);
											lVar13 = *(long *)&SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[2].offset;
											if ((lVar13 != 0) && (pSVar10 = *(SunsetCourt_VRHand_o **)(lVar13 + 0x110), pSVar10 != null)) {
												SunsetCourt_VRHand.Haptic(pSVar10,fVar25,fVar24);
												return;
											}
										}
									}
								}
							}
						}
						ThrowNullReferenceException();
					}
				}
			}
			ThrowNullReferenceException();
		}
		bVar4 = fVar24 < 0.12;
		bVar3 = 4.3 <= fVar24;
		if (!bVar3 && !bVar4) {
			if ((r.flame == null) || (pUVar6 = UnityEngine_Component.get_gameObject(r.flame), pUVar6 == null)) goto LAB_02ab5d50;
			bVar5 = UnityEngine_GameObject.get_activeSelf(pUVar6);
			if (!bVar5) {
				if ((r.flame == null) || (pUVar6 = UnityEngine_Component.get_gameObject(r.flame), pUVar6 == null)) goto LAB_02ab5d50;
				UnityEngine_GameObject.SetActive(pUVar6,true);
				if (r.glow == null) goto LAB_02ab5d50;
				UnityEngine_Behaviour.set_enabled(r.glow,true);
				__this_02 = r.motor;
				if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (__this_02 == null) goto LAB_02ab5d50;
				fVar17 = *(float *)&SunsetCourt_Sfx_TypeInfo.interfaceOffsets[2].field_0xc;
				fVar25 = 0.2;
				if (0.2 <= fVar17) {
					fVar25 = fVar17;
				}
				UnityEngine_AudioSource.set_volume(__this_02,fVar25);
				if (r.motor == null) goto LAB_02ab5d50;
				UnityEngine_AudioSource.Play(r.motor);
			}
		}
		fVar25 = (r.vel).x;
		fVar17 = (r.vel).y;
		fVar28 = (r.vel).z;
		if (fVar25 * fVar25 + fVar17 * fVar17 + fVar28 * fVar28 <= 0.0001) {
			if (r.t == null) goto LAB_02ab5d50;
			UVar42 = UnityEngine_Transform.get_forward(r.t);
			fVar25 = UVar42.z;
			fStack_254 = UVar42.y;
			pIVar18 = (ulong)(uint)UVar42.x;
		}
		else {
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar25 = SQRT(fVar25 * fVar25 + fVar17 * fVar17 + fVar28 * fVar28);
			if (fVar25 <= 1e-05) {
				pIVar18 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
				fVar25 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
			}
			else {
				uVar19 = (r.vel).x;
				uVar21 = (r.vel).y;
				pIVar18 = CONCAT44((float)uVar21 / fVar25,(float)uVar19 / fVar25);
				fVar25 = (r.vel).z / fVar25;
			}
			fStack_254 = (float)((ulong)pIVar18 >> 0x20);
		}
		fVar17 = SUB84(pIVar18,0);
		if (bVar3 || bVar4) {
			fVar29 = (r.vel).x;
			fVar26 = (r.vel).y;
			fVar28 = (r.vel).z;
		}
		else {
			fVar34 = (r.vel).x;
			fVar37 = (r.vel).y;
			fVar32 = (r.vel).z;
			fVar28 = fVar32;
			fVar26 = fVar37;
			fVar29 = fVar34;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				fVar29 = (r.vel).x;
				fVar26 = (r.vel).y;
				fVar28 = (r.vel).z;
			}
			if (SQRT(fVar34 * fVar34 + fVar37 * fVar37 + fVar32 * fVar32) < 160.0) {
				fVar32 = dt * 420.0;
				fVar29 = fVar32 * fVar17 + fVar29;
				fVar26 = fVar32 * fStack_254 + fVar26;
				fVar28 = fVar32 * fVar25 + fVar28;
				(r.vel).x = fVar29;
				(r.vel).y = fVar26;
				(r.vel).z = fVar28;
			}
		}
		if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UVar42 = UnityEngine_Physics.get_gravity();
		cVar2 = cRam000000000639d598;
		fVar32 = dt * 0.25;
		fVar29 = fVar29 + fVar32 * UVar42.x;
		fVar26 = fVar26 + fVar32 * UVar42.y;
		fVar28 = fVar28 + fVar32 * UVar42.z;
		(r.vel).x = fVar29;
		(r.vel).y = fVar26;
		(r.vel).z = fVar28;
		if (cVar2 == '\0') {
			func_0x02614fd4(&System_Math_TypeInfo);
			cRam000000000639d598 = '\x01';
		}
		fVar29 = fVar29 * dt;
		fVar26 = fVar26 * dt;
		fVar28 = fVar28 * dt;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar34 = SQRT(fVar28 * fVar28 + fVar29 * fVar29 + fVar26 * fVar26);
		UVar42 = r.pos;
		fVar32 = 1e-05;
		if (1e-05 <= fVar34) {
			fVar32 = fVar34;
		}
		fVar37 = fVar29 / fVar32;
		fVar30 = fVar26 / fVar32;
		fVar32 = fVar28 / fVar32;
		if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UVar41.y = fVar30;
		UVar41.x = fVar37;
		UVar41.z = fVar32;
		bVar5 = SunsetCourt_GunBlood.World(UVar42,UVar41,fVar34 + 0.045,&UStack_d0);
		if (bVar5) {
			pUVar11 = &uStack_e0;
			UVar43.y = fVar30;
			UVar43.x = fVar37;
			UVar43.z = fVar32;
			bVar4 = SunsetCourt_GunRockets.BodyHit(0x1,r,UVar43,UStack_d0.m_Distance,pUVar11,in_x3);
			__this_00 = (ulong)bVar4;
			if (!bVar4) {
				fVar24 = UStack_d0.m_Point.x;
				fVar25 = UStack_d0.m_Point.y;
				fVar17 = UStack_d0.m_Point.z;
				fVar37 = UStack_d0.m_Normal.x;
				fVar30 = UStack_d0.m_Normal.y;
				fVar32 = UStack_d0.m_Normal.z;
				goto LAB_02ab5880;
			}
		}
		else {
			pUVar11 = &uStack_e0;
			dir_01.y = fVar30;
			dir_01.x = fVar37;
			dir_01.z = fVar32;
			bVar5 = SunsetCourt_GunRockets.BodyHit(0x0,r,dir_01,fVar34 + 0.045,pUVar11,in_x3);
			__this_00 = (ulong)bVar5;
			if (!bVar5) {
				fStack_204 = (r.pos).x;
				fStack_20c = (r.pos).y;
				fStack_208 = (r.pos).z;
				if (fVar24 < 0.12 || !bVar3 && !bVar4) {
					fVar24 = r.trailLeft - fVar34;
					r.trailLeft = fVar24;
					if (fVar24 <= 0.0) {
						fVar32 = 0.0001;
						if (0.0001 <= fVar34) {
							fVar32 = fVar34;
						}
						do {
							fVar34 = 0.0;
							fVar24 = fVar24 / fVar32 + 1.0;
							if ((fVar24 < 0.0) || (fVar34 = 1.0, 1.0 < fVar24)) {
								func_0x05c33a50(auStack_170,0,0x90);
							}
							else {
								func_0x05c33a50(auStack_170,0,0x90);
								fVar34 = 0.0;
								if ((0.0 <= fVar24) && (fVar34 = fVar24, 1.0 < fVar24)) {
									fVar34 = 1.0;
								}
							}
							UVar42 = UnityEngine_Random.get_insideUnitSphere();
							value.x = ((fStack_204 + ((fVar29 + fStack_204) - fStack_204) * fVar34) - fVar17 * 0.25) + UVar42.x * 0.03;
							value.y = ((fStack_20c + ((fVar26 + fStack_20c) - fStack_20c) * fVar34) - fStack_254 * 0.25) + UVar42.y * 0.03;
							value.z = ((fStack_208 + ((fVar28 + fStack_208) - fStack_208) * fVar34) - fVar25 * 0.25) + UVar42.z * 0.03;
							UnityEngine_ParticleSystem_EmitParams.set_position(auStack_170,value);
							UVar42 = UnityEngine_Random.get_insideUnitSphere();
							value_00.x = UVar42.x * 0.25;
							value_00.y = UVar42.y * 0.25;
							value_00.z = UVar42.z * 0.25;
							UnityEngine_ParticleSystem_EmitParams.set_velocity(auStack_170,value_00);
							fVar24 = UnityEngine_Random.Range(0.14,0.24);
							UnityEngine_ParticleSystem_EmitParams.set_startSize(auStack_170,fVar24);
							fVar24 = UnityEngine_Random.Range(2.4,4.0);
							UnityEngine_ParticleSystem_EmitParams.set_startLifetime(auStack_170,fVar24);
							fVar24 = UnityEngine_Random.Range(0.45,0.7);
							uVar7 = func_0x02793148(0x3f666666,0x3f63d70a,0x3f5eb852,fVar24,0);
							UnityEngine_ParticleSystem_EmitParams.set_startColor(auStack_170, (UnityEngine_Color32_o)(uVar7 & 0xffffffff));
							fVar24 = UnityEngine_Random.Range(0.0,360.0);
							UnityEngine_ParticleSystem_EmitParams.set_rotation(auStack_170,fVar24);
							pUVar16 = this.trail;
							if (pUVar16 == null) goto LAB_02ab5d50;
							func_0x05c33a00(auStack_200,auStack_170,0x90);
							UnityEngine_ParticleSystem.Emit(pUVar16,auStack_200,1);
							fVar24 = r.trailLeft + 0.18;
							r.trailLeft = fVar24;
						} while (fVar24 <= 0.0);
						fStack_204 = (r.pos).x;
						fStack_20c = (r.pos).y;
						fStack_208 = (r.pos).z;
					}
				}
				pUVar1 = UnityEngine_Vector3_TypeInfo;
				fVar24 = r.roll;
				pUVar15 = r.t;
				(r.pos).x = fVar29 + fStack_204;
				(r.pos).y = fVar26 + fStack_20c;
				(r.pos).z = fVar28 + fStack_208;
				r.roll = dt * 3600.0 + fVar24;
				pIVar12 = pUVar1.interfaceOffsets;
				UStack_90.y = fStack_254;
				UStack_90.x = fVar17;
				UStack_a0.x = (float)pIVar12[1].offset;
				UStack_a0.y = *(float *)&pIVar12[1].field_0xc;
				stack0xffffffffffffff68 = CONCAT44(uStack_94,*(undefined4 *)&pIVar12[2].interfaceType);
				UStack_90.z = fVar25;
				UVar45 = UnityEngine_Quaternion.Internal_LookRotation(&UStack_90,&UStack_a0);
				fVar30 = UVar45.w;
				fVar34 = UVar45.z;
				fVar17 = UVar45.y;
				fVar24 = UVar45.x;
				UStack_90.x = 0.0;
				UStack_90.y = 0.0;
				stack0xffffffffffffff78 = CONCAT44(uStack_84,r.roll * 0.017453292);
				UVar45 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_90);
				fVar38 = UVar45.w;
				fVar37 = UVar45.z;
				fVar32 = UVar45.y;
				fVar25 = UVar45.x;
				if (pUVar15 != null) {
					UVar45.w = ((fVar30 * fVar38 - fVar24 * fVar25) - fVar17 * fVar32) - fVar34 * fVar37;
					UVar45.z = (fVar24 * fVar32 + fVar30 * fVar37 + fVar34 * fVar38) - fVar17 * fVar25;
					UVar45.y = (fVar34 * fVar25 + fVar30 * fVar32 + fVar17 * fVar38) - fVar24 * fVar37;
					UVar45.x = (fVar17 * fVar37 + fVar30 * fVar25 + fVar24 * fVar38) - fVar34 * fVar32;
					position.y = fVar26 + fStack_20c;
					position.x = fVar29 + fStack_204;
					position.z = fVar28 + fStack_208;
					UnityEngine_Transform.SetPositionAndRotation(pUVar15,position,UVar45);
					pUVar15 = r.flame;
					pIVar12 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
					fVar25 = *(float *)&pIVar12.field_0xc;
					fVar17 = *(float *)&pIVar12[1].interfaceType;
					fVar28 = *(float *)((long)&pIVar12[1].interfaceType + 4);
					fVar24 = UnityEngine_Random.Range(0.85,1.2);
					if (pUVar15 != null) {
						value_01.z = fVar28 * fVar24;
						value_01.y = fVar17 * fVar24;
						value_01.x = fVar25 * fVar24;
						UnityEngine_Transform.set_localScale(pUVar15,value_01);
						__this_01 = r.glow;
						fVar24 = UnityEngine_Random.Range(4.0,6.0);
						if (__this_01 != null) {
							UnityEngine_Light.set_intensity(__this_01,fVar24);
							return;
						}
					}
				}
		LAB_02ab5d50:
				ThrowNullReferenceException();
			}
		}
		fVar37 = -fVar37;
		fVar30 = -fVar30;
		fVar32 = -fVar32;
		fVar24 = (float)uStack_e0;
		fVar25 = uStack_e0._4_4_;
		fVar17 = fStack_d8;
		LAB_02ab5880:
		normal.y = fVar30;
		normal.x = fVar37;
		normal.z = fVar32;
		at.y = fVar25;
		at.x = fVar24;
		at.z = fVar17;
		SunsetCourt_GunRockets.Blow(__this_00,r,at,normal,pUVar11);
		return;
	}

	private bool BodyHit(GunRockets.Rocket r, Vector3 dir, float max, out Vector3 point)
	{
		bool bVar1;
		System_Object_array *x;
		bool bVar2;
		System_Collections_Generic_List_T__o *__this_00;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;
		bool bVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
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
		UnityEngine_Vector3_o UVar23;
		undefined1 auStack_c8 [8];
		undefined8 uStack_c0;
		char cStack_b8;
		undefined7 uStack_b7;
		undefined1 auStack_b0 [8];
		void *pvStack_a8;
		System_Object_array *pSStack_a0;

		point.x = 0.0;
		point.y = 0.0;
		point.z = 0.0;
		auStack_b0 = (undefined1  [8])0x0;
		pvStack_a8 = (void *)0x0;
		pSStack_a0 = 0x0;
		if (*(int *)&SunsetCourt_GunRockets_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		__this_00 = *(System_Collections_Generic_List_T__o **) &SunsetCourt_GunRockets_TypeInfo.interfaceOffsets.offset;
		System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_c8,__this_00, 0x0);
		pvStack_a8 = uStack_c0;
		pSStack_a0 = CONCAT71(uStack_b7,cStack_b8);
		uStack_c0._0_4_ = 0;
		uStack_c0._4_4_ = 0;
		bVar4 = false;
		auStack_b0 = auStack_c8;
		bVar1 = false;
		cStack_b8 = '\0';
		fVar12 = max;
		auStack_c8 = (undefined1  [8])auStack_b0;
		do {
			do {
				do {
					do {
						do {
							bVar2 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_b0, 0x0);
							x = pSStack_a0;
							if (!bVar2) {
								System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_c8, 0x0);
								if (cStack_b8 == '\0') {
									return bVar4;
								}
								FUN_0264fc44();
							}
							if (!bVar1) {
								if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar1 = true;
							}
							bVar2 = UnityEngine_Object.op_Equality(x,null);
						} while (bVar2);
						bVar2 = UnityEngine_Object.op_Equality(x,r.shooter);
					} while (bVar2);
					bVar2 = UnityEngine_Object.op_Equality(x[0x4a],null);
				} while (bVar2);
				fVar15 = 0.5;
				if (0.5 <= *(float *)(x.m_Items + 99)) {
					fVar15 = *(float *)(x.m_Items + 99);
				}
				UVar23 = UnityEngine_Transform.get_position(x[0x4a]);
				fVar16 = UVar23.z;
				fVar6 = UVar23.y;
				fVar5 = UVar23.x;
				fVar7 = (r.pos).x;
				fVar8 = (r.pos).y;
				fVar9 = (r.pos).z;
				fVar10 = fVar5 - fVar7;
				fVar11 = fVar6 - fVar8;
				fVar13 = fVar16 - fVar9;
				fVar14 = fVar15 * 2.5 + max;
			} while ((fVar14 * fVar14 < fVar10 * fVar10 + fVar11 * fVar11 + fVar13 * fVar13) || (fVar12 < 0.0));
			pIVar3 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			fVar10 = fVar15 * 0.15;
			fVar14 = fVar15 * 1.75;
			fVar11 = fVar5 + fVar10 * (float)pIVar3[1].offset;
			fVar13 = fVar6 + fVar10 * *(float *)&pIVar3[1].field_0xc;
			fVar10 = fVar16 + fVar10 * *(float *)&pIVar3[2].interfaceType;
			fVar5 = (fVar5 + fVar14 * (float)pIVar3[1].offset) - fVar11;
			fVar6 = (fVar6 + fVar14 * *(float *)&pIVar3[1].field_0xc) - fVar13;
			fVar16 = (fVar16 + fVar14 * *(float *)&pIVar3[2].interfaceType) - fVar10;
			fVar14 = fVar15 * 0.22 + 0.045;
			fVar15 = 0.0;
			do {
				fVar18 = fVar7 + dir.x * fVar15;
				fVar19 = fVar8 + dir.y * fVar15;
				fVar17 = fVar9 + dir.z * fVar15;
				fVar21 = (fVar16 * (fVar17 - fVar10) + fVar5 * (fVar18 - fVar11) + fVar6 * (fVar19 - fVar13)) / (fVar5 * fVar5 + fVar6 * fVar6 + fVar16 * fVar16);
				fVar20 = 0.0;
				if ((0.0 <= fVar21) && (fVar20 = fVar21, 1.0 < fVar21)) {
					fVar20 = 1.0;
				}
				fVar21 = fVar18 - (fVar11 + fVar5 * fVar20);
				fVar22 = fVar19 - (fVar13 + fVar6 * fVar20);
				fVar20 = fVar17 - (fVar10 + fVar16 * fVar20);
				if (fVar20 * fVar20 + fVar21 * fVar21 + fVar22 * fVar22 <= fVar14 * fVar14) {
					point.x = fVar18;
					point.y = fVar19;
					bVar4 = true;
					point.z = fVar17;
					fVar12 = fVar15;
					break;
				}
				fVar15 = fVar15 + 0.05;
			} while (fVar15 <= fVar12);
		} while( true );
	}

	private void Blow(GunRockets.Rocket r, Vector3 at, Vector3 normal)
	{
		uint length;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;
		UnityEngine_Vector3_o at_00;
		bool bVar1;
		Il2CppObject *a;
		bool bVar2;
		bool bVar3;
		UnityEngine_GameObject_o *__this_00;
		SunsetCourt_GunExplosion_c *pSVar4;
		UnityEngine_AudioClip_o *clip;
		MethodInfo *method_00;
		System___Canon_o *pSVar5;
		UnityEngine_Transform_o *__this_01;
		SunsetCourt_VRHand_o *pSVar6;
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
		UnityEngine_Vector3_o at_01;
		UnityEngine_Vector3_o at_02;
		UnityEngine_Vector3_o from;
		UnityEngine_Vector3_o at_03;
		UnityEngine_Vector3_o from_00;
		UnityEngine_Vector3_o shotDir;
		UnityEngine_Vector3_o v;
		UnityEngine_Vector3_o v_00;
		UnityEngine_Vector3_o v_01;
		UnityEngine_Vector3_o normal_00;
		UnityEngine_Vector3_o v_02;
		UnityEngine_Vector3_o dir;
		UnityEngine_Vector3_o dir_00;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Color_o c_03;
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

		fVar24 = normal.z;
		fVar23 = normal.y;
		fVar22 = normal.x;
		fVar21 = at.z;
		fVar20 = at.y;
		fVar19 = at.x;
		if (r != null) {
			r.live = false;
			this = 0x0;
			if (r.motor != null) {
				UnityEngine_AudioSource.Stop(r.motor);
				this = 0x0;
				if (r.t != null) {
					__this_00 = UnityEngine_Component.get_gameObject(r.t);
					this = 0x0;
					if (__this_00 != null) {
						UnityEngine_GameObject.SetActive(__this_00,false);
						if (*(int *)&SunsetCourt_GunExplosion_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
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
							pSVar4 = func_0x02615088();
						}
						SunsetCourt_GunExplosion.Ensure(pSVar4);
						if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						clip = SunsetCourt_GunFx.get_Boom();
						fVar12 = UnityEngine_Random.Range(0.95,1.04);
						SunsetCourt_GunFx.PlayAt(clip,at,1.0,fVar12,400.0);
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
							at_01.y = fVar27 + UVar29.y * 0.4;
							at_01.x = fVar25 + UVar29.x * 0.4;
							at_01.z = fVar12 + UVar29.z * 0.4;
							v.y = fVar23 * 2.5 + UVar30.y * 5.0;
							v.x = fVar22 * 2.5 + UVar30.x * 5.0;
							v.z = fVar24 * 2.5 + UVar30.z * 5.0;
							SunsetCourt_GunExplosion.Emit(pIVar9,at_01,v,fVar13,fVar14,c,method_01);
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
							at_02.y = fVar27 + UVar29.y * 0.7;
							at_02.x = fVar25 + UVar29.x * 0.7;
							at_02.z = fVar12 + UVar29.z * 0.7;
							v_00.z = fVar24 * 0.8 + UVar30.z * 2.6 + fVar28 * fVar14;
							SunsetCourt_GunExplosion.Emit(pUVar10,at_02,v_00,fVar15,fVar16,c_00,method_02);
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
							SunsetCourt_GunExplosion.Emit(pIVar9,UVar30,v_01,fVar17,fVar28,c_01, method_03);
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
								SunsetCourt_GunBlood.Scorch(at,normal,fVar12);
							}
						}
						else {
							fVar27 = UStack_d0.m_Normal.z;
							at_00.z = UStack_d0.m_Point.z;
							at_00.x = UStack_d0.m_Point.x;
							at_00.y = UStack_d0.m_Point.y;
							fVar13 = UnityEngine_Random.Range(2.6,3.4);
							normal_00.y = fVar25;
							normal_00.x = fVar12;
							normal_00.z = fVar27;
							SunsetCourt_GunBlood.Scorch(at_00,normal_00,fVar13);
							iVar11 = 0;
							do {
								fVar12 = UnityEngine_Random.Range(-6.0,6.0);
								SStack_1a0._8_8_ = SStack_1a0._8_8_ & 0xffffffff00000000;
								SStack_1a0._list =  ((ulong)(uint)(((float)iVar11 * 13.846154 + fVar12) * 0.017453292) << 0x20);
								rotation = UnityEngine_Quaternion.Internal_FromEulerRad(&SStack_1a0);
								UVar29 = UnityEngine_Quaternion.op_Multiply(rotation,* &UnityEngine_Vector3_TypeInfo.interfaceOffsets[4]. offset);
								uVar26 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
								fVar15 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType;
								fVar14 = UVar29.z * 0.4 + UStack_d0.m_Point.z;
								pUVar10 = *(UnityEngine_ParticleSystem_o **) &SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[1].offset;
								at_03.x = UVar29.x * 0.4 + UStack_d0.m_Point.x + (float)uVar26 * 0.15;
								at_03.y = UVar29.y * 0.4 + UStack_d0.m_Point.y + (float)((ulong)uVar26 >> 0x20) * 0.15;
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
								at_03.z = fVar14 + fVar15 * 0.15;
								v_02.y = UVar29.y * fVar12 + fVar17 * fVar25;
								v_02.x = UVar29.x * fVar12 + fVar16 * fVar25;
								v_02.z = UVar29.z * fVar12 + fVar28 * fVar25;
								SunsetCourt_GunExplosion.Emit(pUVar10,at_03,v_02,fVar27,fVar13,c_02,method_04);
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
										bVar3 = UnityEngine_Object.op_Equality( *(UnityEngine_Transform_o **)((long)a + 0x270), 0x0);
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
															SunsetCourt_GunGibs.Explode(a,at);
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
																bVar3 = SunsetCourt_GunWounds.Trace(at,dir_00,fVar13 + 0.5, 0x0, auStack_150, a,in_x3);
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
																	SunsetCourt_GunWounds.Wound(auStack_1d0,shotDir,1.4, false,method_06);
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
								x = *(UnityEngine_Object_o **) &SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[2].offset;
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
									bVar2 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **)(lVar8 + 0x100), 0x0);
									if (!bVar2) {
										return;
									}
									lVar8 = *(long *)&SunsetCourt_GunExplosion_TypeInfo.interfaceOffsets[2].offset;
									if ((lVar8 != 0) && (__this_01 = *(UnityEngine_Transform_o **)(lVar8 + 0x100), __this_01 != null)) {
										UVar29 = UnityEngine_Transform.get_position(__this_01);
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
				}
			}
		}
		ThrowNullReferenceException(this);
	}

	public void .ctor()
	{
		System_Collections_Generic_List_GunRockets_Rocket__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02615454(System_Collections_Generic_List<GunRockets_Rocket>_TypeInfo,method);
		System_Collections_Generic_List<__Canon>.ctor(__this_00, Method_System_Collections_Generic_List<GunRockets_Rocket>__ctor__);
		this.rockets = __this_00;
		func_0x02614f88(&this.rockets,__this_00);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		int *piVar1;
		SunsetCourt_GunRockets_c *pSVar2;
		System_Collections_Generic_List_T__o *this;

		this =  func_0x02615454(System_Collections_Generic_List<CourtworkAvatar>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(this, Method_System_Collections_Generic_List<CourtworkAvatar>__ctor__);
		pSVar2 = SunsetCourt_GunRockets_TypeInfo;
		*(System_Collections_Generic_List_T__o **) &SunsetCourt_GunRockets_TypeInfo.interfaceOffsets.offset = this;
		piVar1 = &pSVar2.interfaceOffsets.offset;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)piVar1 >> 0xc & 0x3f), ((ulong)piVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}
}

