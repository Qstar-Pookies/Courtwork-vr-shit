// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class GunGibs.Piece // TypeDefIndex: 2150
{
	// Fields
	public readonly List<Vector3> v; // 0x10
	public readonly List<Vector3> n; // 0x18
	public readonly List<Vector2> uv; // 0x20
	public readonly List<Color32> col; // 0x28
	public readonly List<Material> mats; // 0x30
	public readonly List<List<int>> tris; // 0x38

	// Methods

	public List<int> TrisFor(Material m)
	{
		MethodInfo *pMVar1;
		uint uVar2;
		System_Collections_Generic_List_Material__o *__this_00;
		System_Collections_Generic_List_int__o *__this_01;
		UnityEngine_Material_array *pUVar3;
		System_Collections_Generic_List_int__array *pSVar4;
		System_Collections_Generic_List_List_int___o *pSVar5;

		if (this.mats == null) goto LAB_02ab27d8;
		uVar2 = System_Collections_Generic_List<__Canon>.IndexOf(this.mats,m,  Method_System_Collections_Generic_List<Material>_IndexOf__);
		pMVar1 = Method_System_Collections_Generic_List<Material>_Add__;
		if ((int)uVar2 < 0) {
			__this_00 = this.mats;
			if (__this_00 == null) goto LAB_02ab27d8;
			pUVar3 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pUVar3 == null) goto LAB_02ab27d8;
			uVar2 = __this_00._size;
			if (uVar2 < (uint)pUVar3.Length) {
				__this_00._size = uVar2 + 1;
				if ((uint)pUVar3.Length <= uVar2) goto LAB_02ab27dc;
				pUVar3[(int)uVar2] = m;
				func_0x02614f88(pUVar3.m_Items + (int)uVar2,m);
			}
			else {
				System_Collections_Generic_List<__Canon>.AddWithResize(__this_00,m, *(MethodInfo_35D41F4 **)(*(long *)(pMVar1 + 0x38) + 0x58));
			}
			pSVar5 = this.tris;
			__this_01 =  func_0x02615454(System_Collections_Generic_List<int>_TypeInfo);
			System_Collections_Generic_List<int>.ctor(__this_01,Method_System_Collections_Generic_List<int>__ctor__);
			pMVar1 = Method_System_Collections_Generic_List<List<int>>_Add__;
			if (pSVar5 == null) goto LAB_02ab27d8;
			pSVar4 = pSVar5._items;
			pSVar5._version = pSVar5._version + 1;
			if (pSVar4 == null) goto LAB_02ab27d8;
			uVar2 = pSVar5._size;
			if (uVar2 < (uint)pSVar4.Length) {
				pSVar5._size = uVar2 + 1;
				if ((uint)pSVar4.Length <= uVar2) {
		LAB_02ab27dc:
					ThrowIndexOutOfRangeException();
				}
				pSVar4[(int)uVar2] = __this_01;
				func_0x02614f88(pSVar4.m_Items + (int)uVar2,__this_01);
			}
			else {
				System_Collections_Generic_List<__Canon>.AddWithResize(pSVar5,__this_01, *(MethodInfo_35D41F4 **)(*(long *)(pMVar1 + 0x38) + 0x58));
			}
			if (this.mats == null) goto LAB_02ab27d8;
			uVar2 = this.mats._size - 1;
		}
		pSVar5 = this.tris;
		if (pSVar5 != null) {
			if ((uint)pSVar5._size <= uVar2) {
				FUN_048c6b38(0,uVar2,0);
			}
			pSVar4 = pSVar5._items;
			if (pSVar4 != null) {
				if (uVar2 < (uint)pSVar4.Length) {
					return pSVar4[(int)uVar2];
				}
				ThrowIndexOutOfRangeException();
			}
			ThrowNullReferenceException();
		}
		LAB_02ab27d8:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_Vector3__o *pSVar1;
		System_Collections_Generic_List_Vector2__o *__this_00;
		System_Collections_Generic_List_Color32__o *__this_01;
		System_Collections_Generic_List_Material__o *__this_02;
		System_Collections_Generic_List_List_int___o *__this_03;
		MethodInfo *extraout_x1;

		pSVar1 =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo,method);
		System_Collections_Generic_List<Vector3>.ctor(pSVar1,Method_System_Collections_Generic_List<Vector3>__ctor__);
		this.v = pSVar1;
		func_0x02614f88(&this.v,pSVar1);
		pSVar1 =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(pSVar1,Method_System_Collections_Generic_List<Vector3>__ctor__);
		this.n = pSVar1;
		func_0x02614f88(&this.n,pSVar1);
		__this_00 =  func_0x02615454(System_Collections_Generic_List<Vector2>_TypeInfo);
		System_Collections_Generic_List<Vector2>.ctor(__this_00,Method_System_Collections_Generic_List<Vector2>__ctor__);
		this.uv = __this_00;
		func_0x02614f88(&this.uv,__this_00);
		__this_01 =  func_0x02615454(System_Collections_Generic_List<Color32>_TypeInfo);
		System_Collections_Generic_List<Color32>.ctor(__this_01,Method_System_Collections_Generic_List<Color32>__ctor__);
		this.col = __this_01;
		func_0x02614f88(&this.col,__this_01);
		__this_02 =  func_0x02615454(System_Collections_Generic_List<Material>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(__this_02, Method_System_Collections_Generic_List<Material>__ctor__);
		this.mats = __this_02;
		func_0x02614f88(&this.mats,__this_02);
		__this_03 =  func_0x02615454(System_Collections_Generic_List<List<int>>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(__this_03, Method_System_Collections_Generic_List<List<int>>__ctor__);
		this.tris = __this_03;
		func_0x02614f88(&this.tris,__this_03);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GunGibs.<>c__DisplayClass27_0 // TypeDefIndex: 2151
{
	// Fields
	public int fixedGroup; // 0x10
	public BoneWeight[] bw; // 0x18
	public int[] groupOfBone; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}

	internal int <Cut>b__0(int v)
	{
		uint uVar1;
		uint uVar2;
		System_Int32_array *pSVar3;
		UnityEngine_BoneWeight_array *pUVar4;

		uVar2 = this.fixedGroup;
		if ((((int)uVar2 < 0) && (pUVar4 = this.bw, pUVar4 != null)) && (uVar1 = (uint)pUVar4.Length, v < (int)uVar1)) {
			if (uVar1 <= (uint)v) {
		LAB_02ab2a48:
				ThrowIndexOutOfRangeException();
			}
			pSVar3 = this.groupOfBone;
			uVar2 = (uint)pSVar3.Length;
			uVar1 = pUVar4[v].m_BoneIndex0;
			if ((int)uVar1 < (int)uVar2) {
				if (uVar2 <= uVar1) goto LAB_02ab2a48;
				uVar2 = pSVar3[(int)uVar1];
			}
			else {
				uVar2 = 2;
			}
		}
		else {
			uVar2 = uVar2 & ((int)uVar2 >> 0x1f ^ 0xffffffffU);
		}
		return uVar2;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GunGibs.<>c__DisplayClass27_1 // TypeDefIndex: 2152
{
	// Fields
	public int g; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal int <Cut>b__1(int v)
	{
		return this.g;
	}
}

// Namespace: SunsetCourt
public static class GunGibs // TypeDefIndex: 2153
{
	// Fields
	public const float DownTime = 5;
	private const int Groups = 16;
	private static readonly Dictionary<CourtworkAvatar, float> down; // 0x0
	private static readonly Dictionary<Renderer, bool> wasOff; // 0x8
	private static readonly List<CourtworkAvatar> scratch; // 0x10
	private static readonly List<Renderer> rs; // 0x18
	private static GibHost host; // 0x20
	private static VRPlayerRig localRig; // 0x28
	private static CourtworkAvatar localAvatar; // 0x30
	private static readonly float[] GroupMass; // 0x38
	private static readonly List<SkinnedMeshRenderer> smrs; // 0x40
	private static readonly List<MeshFilter> mfs; // 0x48
	private static readonly List<Vector3> bv; // 0x50
	private static readonly List<Vector3> bn; // 0x58
	private static readonly List<Vector2> buv; // 0x60
	private static readonly List<Color32> bcol; // 0x68
	private static readonly List<int> sub; // 0x70
	private static Mesh bake; // 0x78
	private static Mesh lump; // 0x80
	private static Mesh shard; // 0x88
	private static ParticleSystem spray; // 0x90
	private static ParticleSystem mist; // 0x98
	private static float splatSoundAfter; // 0xA0

	// Properties
	public static bool LocalDown { get; }

	// Methods

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics()
	{
		SunsetCourt_GunGibs_c *pSVar1;
		Il2CppClass *this;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;

		if (*(int *)&SunsetCourt_GunGibs_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		this = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.interfaceType;
		if (this != null) {
			System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear(this, 0x0);
			__this_00 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.offset;
			if (__this_00 != null) {
				System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear(__this_00,null);
				pSVar1 = SunsetCourt_GunGibs_TypeInfo;
				SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[2].interfaceType = 0x0;
				if (iRam00000000065d2fc8 != 0) {
					func_0x027089a0(1L << ((ulong)(pSVar1.interfaceOffsets + 2) >> 0xc & 0x3f), ((ulong)(pSVar1.interfaceOffsets + 2) >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public static bool IsDown(CourtworkAvatar a)
	{
		bool bVar1;
		int iVar2;
		Il2CppClass *pIVar3;
		MethodInfo *extraout_x1;
		float fVar4;
		float fStack_24;

		fStack_24 = 0.0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(a,null);
		if (bVar1) {
			if (*(int *)&SunsetCourt_GunGibs_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar3 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar3 == null) {
		LAB_02aacc3c:
				ThrowNullReferenceException();
			}
			iVar2 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.get_Count(pIVar3, 0x0);
			if (0 < iVar2) {
				pIVar3 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.interfaceType;
				if (pIVar3 == null) goto LAB_02aacc3c;
				bVar1 = System_Collections_Generic_Dictionary<__Canon,_float>.TryGetValue(pIVar3, a,&fStack_24,  Method_System_Collections_Generic_Dictionary<CourtworkAvatar,_float>_TryGetValue__);
				if (bVar1) {
					fVar4 = UnityEngine_Time.get_time();
					return fVar4 < fStack_24;
				}
			}
		}
		return false;
	}

	public static bool get_LocalDown()
	{
		SunsetCourt_GunGibs_c *pSVar1;
		bool bVar2;
		int iVar3;
		Il2CppClass *pIVar4;
		Il2CppClass *pIVar5;
		System___Canon_o *pSVar6;
		UnityEngine_Component_o *this;
		float fVar7;
		float fStack_24;

		if (*(int *)&SunsetCourt_GunGibs_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar5 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar5 == null) {
		LAB_02aacdbc:
			ThrowNullReferenceException();
		}
		iVar3 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.get_Count(pIVar5, 0x0);
		if (iVar3 == 0) {
			return false;
		}
		pIVar5 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[3].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Equality(pIVar5,null);
		if (bVar2) {
			bVar2 = UnityEngine_Object.op_Equality(*(UnityEngine_Object_o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[2].offset, 0x0);
			if (bVar2) {
				pSVar6 = UnityEngine_Object.FindAnyObjectByType<__Canon>( Method_UnityEngine_Object_FindAnyObjectByType<VRPlayerRig>__);
				pSVar1 = SunsetCourt_GunGibs_TypeInfo;
				*(System___Canon_o **)&SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[2].offset = pSVar6;
				func_0x02614f88(&pSVar1.interfaceOffsets[2].offset,pSVar6);
			}
			bVar2 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[2].offset, 0x0);
			if (bVar2) {
				this = *(UnityEngine_Component_o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[2].offset;
				if (this == null) goto LAB_02aacdbc;
				pIVar5 =  UnityEngine_Component.GetComponent<__Canon>(this, Method_UnityEngine_Component_GetComponent<CourtworkAvatar>__);
				pSVar1 = SunsetCourt_GunGibs_TypeInfo;
				SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[3].interfaceType = pIVar5;
				func_0x02614f88(pSVar1.interfaceOffsets + 3,pIVar5);
			}
		}
		pIVar5 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[3].interfaceType;
		fStack_24 = 0.0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pIVar5,null);
		if (bVar2) {
			if (*(int *)&SunsetCourt_GunGibs_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar4 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar4 == null) {
		LAB_02aacc3c:
				ThrowNullReferenceException();
			}
			iVar3 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.get_Count(pIVar4, 0x0);
			if (0 < iVar3) {
				pIVar4 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.interfaceType;
				if (pIVar4 == null) goto LAB_02aacc3c;
				bVar2 = System_Collections_Generic_Dictionary<__Canon,_float>.TryGetValue(pIVar4, pIVar5,&fStack_24,  Method_System_Collections_Generic_Dictionary<CourtworkAvatar,_float>_TryGetValue__);
				if (bVar2) {
					fVar7 = UnityEngine_Time.get_time();
					return fVar7 < fStack_24;
				}
			}
		}
		return false;
	}

	public static void Explode(CourtworkAvatar a, Vector3 blast)
	{
		SunsetCourt_GunGibs_c *pSVar1;
		bool bVar2;
		UnityEngine_Object_o *pUVar3;
		Il2CppClass *pIVar4;
		MethodInfo *method_00;
		MethodInfo *method_01;
		SunsetCourt_GunFx_c *method_02;
		UnityEngine_AudioClip_o *clip;
		System___Canon_o *pSVar5;
		SunsetCourt_VRHand_o *pSVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar7;
		MethodInfo *method_03;
		MethodInfo *method_04;
		Il2CppRuntimeInterfaceOffsetPair *pIVar8;
		long lVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o mid;
		UnityEngine_Vector3_o mid_00;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(a,null);
		if (!bVar2) {
			if (a == null) {
		LAB_02aad1f8:
				ThrowNullReferenceException();
			}
			bVar2 = UnityEngine_Object.op_Equality(a.model,null);
			if (!bVar2) {
				pMVar7 = extraout_x1_00;
				if (*(int *)&SunsetCourt_GunGibs_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					pMVar7 = extraout_x1_01;
				}
				bVar2 = SunsetCourt_GunGibs.IsDown(a,pMVar7);
				if (!bVar2) {
					bVar2 = UnityEngine_Object.op_Equality( SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[2].interfaceType, 0x0);
					if (bVar2) {
						pUVar3 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
						UnityEngine_GameObject.ctor(pUVar3,"GunGibs");
						UnityEngine_Object.DontDestroyOnLoad(pUVar3);
						if (pUVar3 == null) goto LAB_02aad1f8;
						pIVar4 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar3,  Method_UnityEngine_GameObject_AddComponent<GibHost>__);
						pSVar1 = SunsetCourt_GunGibs_TypeInfo;
						SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[2].interfaceType = pIVar4;
						func_0x02614f88(pSVar1.interfaceOffsets + 2,pIVar4);
					}
					if (a.model != null) {
						UVar14 = UnityEngine_Transform.get_position(a.model);
						pIVar8 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						fVar10 = 0.6;
						if (0.6 <= a.scale) {
							fVar10 = a.scale;
						}
						fVar13 = UVar14.z + fVar10 * *(float *)&pIVar8[2].interfaceType;
						fVar12 = UVar14.y + fVar10 * *(float *)&pIVar8[1].field_0xc;
						fVar11 = UVar14.x + fVar10 * (float)pIVar8[1].offset;
						SunsetCourt_GunGibs.Cut(a,blast,method_03);
						mid.y = fVar12;
						mid.x = fVar11;
						mid.z = fVar13;
						SunsetCourt_GunGibs.Meat(mid,blast,method_00);
						mid_00.y = fVar12;
						mid_00.x = fVar11;
						mid_00.z = fVar13;
						SunsetCourt_GunGibs.BloodEverywhere(UVar14,mid_00,fVar10,method_01);
						method_02 = SunsetCourt_GunFx_TypeInfo;
						if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
							method_02 = func_0x02615088();
						}
						clip = SunsetCourt_GunFx.get_SplatSound(method_02);
						UVar14.y = fVar12;
						UVar14.x = fVar11;
						UVar14.z = fVar13;
						SunsetCourt_GunFx.PlayAt(clip,UVar14,1.0,0.7,80.0,method_04);
						pIVar4 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.interfaceType;
						fVar10 = UnityEngine_Time.get_time();
						if (pIVar4 != null) {
							pMVar7 = Method_System_Collections_Generic_Dictionary<CourtworkAvatar,_float>_set_Item__;
							System_Collections_Generic_Dictionary<__Canon,_float>.set_Item(pIVar4, a,fVar10 + 5.0,  Method_System_Collections_Generic_Dictionary<CourtworkAvatar,_float>_set_Item__);
							SunsetCourt_GunGibs.Hide(a,true,pMVar7);
							bVar2 = UnityEngine_Object.op_Equality(*(UnityEngine_Object_o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[2].offset, 0x0);
							if (bVar2) {
								pSVar5 = UnityEngine_Object.FindAnyObjectByType<__Canon>( Method_UnityEngine_Object_FindAnyObjectByType<VRPlayerRig>__);
								pSVar1 = SunsetCourt_GunGibs_TypeInfo;
								*(System___Canon_o **)&SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[2].offset = pSVar5;
								func_0x02614f88(&pSVar1.interfaceOffsets[2].offset,pSVar5);
							}
							bVar2 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[2].offset, 0x0);
							if (!bVar2) {
								return;
							}
							pUVar3 =  UnityEngine_Component.GetComponent<__Canon>(a,  Method_UnityEngine_Component_GetComponent<VRPlayerRig>__);
							bVar2 = UnityEngine_Object.op_Equality(pUVar3,*(UnityEngine_Object_o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[2].offset);
							if (!bVar2) {
								return;
							}
							lVar9 = *(long *)&SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[2].offset;
							if ((lVar9 != 0) && (pSVar6 = *(SunsetCourt_VRHand_o **)(lVar9 + 0x108), pSVar6 != null)) {
								SunsetCourt_VRHand.Haptic(pSVar6,1.0,0.8);
								lVar9 = *(long *)&SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[2].offset;
								if ((lVar9 != 0) && (pSVar6 = *(SunsetCourt_VRHand_o **)(lVar9 + 0x110), pSVar6 != null)) {
									SunsetCourt_VRHand.Haptic(pSVar6,1.0,0.8);
									lVar9 = *(long *)&SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[2].offset;
									if ((lVar9 != 0) && (pSVar6 = *(SunsetCourt_VRHand_o **)(lVar9 + 0x108), pSVar6 != null)) {
										SunsetCourt_VRHand.ReleaseRim(pSVar6);
										lVar9 = *(long *)&SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[2].offset;
										if ((lVar9 != 0) && (lVar9 = *(long *)(lVar9 + 0x110), lVar9 != 0)) {
											pUVar3 = *(UnityEngine_Object_o **)(lVar9 + 400);
											if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											bVar2 = UnityEngine_Object.op_Equality(pUVar3,null);
											if (bVar2) {
												return;
											}
											SunsetCourt_RimFlex.Impulse(*(SunsetCourt_RimFlex_o **)(lVar9 + 400),-60.0);
											*(undefined8 *)(lVar9 + 400) = 0;
											func_0x02614f88(lVar9 + 400,0);
											pUVar3 = *(UnityEngine_Object_o **)(lVar9 + 0x50);
											if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
											if (!bVar2) {
												return;
											}
											if ((*(char *)(*(long *)(lVar9 + 0x50) + 0x1a8) != '\0') && (bVar2 = UnityEngine_XR_InputDevice.get_isValid(&stack0xffffffffffffffd0), bVar2)) {
												UnityEngine_XR_InputDevice.SendHapticImpulse(&stack0xffffffffffffffd0,0,0.3,0.05);
											}
											return;
										}
									}
								}
							}
						}
					}
					goto LAB_02aad1f8;
				}
			}
		}
		return;
	}

	private static void Hide(CourtworkAvatar a, bool hide)
	{
		System_Object_array *this;
		bool bVar1;
		System_Collections_Generic_List_T__o *__this_00;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar2;
		UnityEngine_Transform_o *__this_01;
		undefined1 auStack_88 [8];
		undefined8 uStack_80;
		char cStack_78;
		undefined7 uStack_77;
		undefined1 auStack_70 [8];
		void *pvStack_68;
		System_Object_array *pSStack_60;
		bool abStack_44 [4];

		auStack_70 = (undefined1  [8])0x0;
		pvStack_68 = (void *)0x0;
		pSStack_60 = 0x0;
		abStack_44[0] = false;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Equality(a,null);
		if (bVar1) {
			return;
		}
		if (a != null) {
			bVar1 = UnityEngine_Object.op_Equality(a.model,null);
			if (bVar1) {
				return;
			}
			__this_01 = a.model;
			if (*(int *)&SunsetCourt_GunGibs_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (__this_01 != null) {
				UnityEngine_Component.GetComponentsInChildren<__Canon>(__this_01,true, *(System_Collections_Generic_List_T__o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[1].offset,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__);
				__this_00 = *(System_Collections_Generic_List_T__o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[1].offset;
				if (__this_00 != null) {
					System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_88,__this_00, 0x0);
					pSStack_60 = CONCAT71(uStack_77,cStack_78);
					pvStack_68 = uStack_80;
					auStack_70 = auStack_88;
					uStack_80._0_4_ = 0;
					uStack_80._4_4_ = 0;
					cStack_78 = '\0';
					auStack_88 = (undefined1  [8])auStack_70;
					do {
						while( true ) {
							do {
								bVar1 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_70, 0x0);
								this = pSStack_60;
								if (!bVar1) {
									System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_88, 0x0);
									if (cStack_78 == '\0') {
										return;
									}
									FUN_0264fc44();
								}
								bVar1 = UnityEngine_Object.op_Equality(pSStack_60,null);
							} while (bVar1);
							pSVar2 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.offset;
							if (hide) break;
							bVar1 = System_Collections_Generic_Dictionary<__Canon,_bool>.TryGetValue(pSVar2,this,abStack_44,  Method_System_Collections_Generic_Dictionary<Renderer,_bool>_TryGetValue__);
							UnityEngine_Renderer.set_forceRenderingOff(this,bVar1 && abStack_44[0] != false);
							pSVar2 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.offset;
							System_Collections_Generic_Dictionary<__Canon,_bool>.Remove(pSVar2,this,  Method_System_Collections_Generic_Dictionary<Renderer,_bool>_Remove__);
						}
						bVar1 = System_Collections_Generic_Dictionary<__Canon,_bool>.ContainsKey(pSVar2,this,  Method_System_Collections_Generic_Dictionary<Renderer,_bool>_ContainsKey__);
						if (bVar1) {
						}
						else {
							pSVar2 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.offset;
							bVar1 = UnityEngine_Renderer.get_forceRenderingOff(this);
							System_Collections_Generic_Dictionary<__Canon,_bool>.set_Item(pSVar2,this,bVar1,  Method_System_Collections_Generic_Dictionary<Renderer,_bool>_set_Item__);
						}
						UnityEngine_Renderer.set_forceRenderingOff(this,true);
					} while( true );
				}
			}
		}
		ThrowNullReferenceException();
	}

	internal static void Tick()
	{
		int iVar1;
		uint uVar2;
		undefined8 uVar3;
		char cVar4;
		bool bVar5;
		bool bVar6;
		int iVar7;
		Il2CppClass *pIVar8;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar9;
		MethodInfo *pMVar10;
		SunsetCourt_GunGibs_c *pSVar11;
		char *pcVar12;
		float fVar13;
		float fVar14;
		undefined1 auStack_e8 [8];
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *pSStack_e0;
		char cStack_d8;
		undefined7 uStack_d7;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_d0;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *pSStack_c8;
		undefined1 auStack_c0 [32];
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *pSStack_a0;
		undefined1 auStack_90 [32];
		undefined1 auStack_70 [8];
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *pSStack_68;
		System_Int32_array *pSStack_60;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_58;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *pSStack_50;

		pSStack_50 = 0x0;
		auStack_90._0_8_ = 0x0;
		auStack_90._8_8_ = 0x0;
		auStack_90._16_8_ = 0x0;
		pSStack_a0 = 0x0;
		pSStack_58 = 0x0;
		pSStack_60 = 0x0;
		pSStack_68 = 0x0;
		auStack_70 = (undefined1  [8])0x0;
		auStack_c0._8_8_ = 0x0;
		auStack_c0._0_8_ = 0x0;
		auStack_c0._24_8_ = 0x0;
		auStack_c0._16_8_ = 0x0;
		if (*(int *)&SunsetCourt_GunGibs_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar8 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar8 != null) {
			iVar7 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.get_Count(pIVar8, 0x0);
			pSVar11 = SunsetCourt_GunGibs_TypeInfo;
			if (iVar7 == 0) {
				return;
			}
			pIVar8 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[1].interfaceType;
			if (pIVar8 != null) {
				iVar7 = *(int *)&pIVar8.namespaze;
				iVar1 = *(int *)((long)&pIVar8.namespaze + 4);
				*(undefined4 *)&pIVar8.namespaze = 0;
				*(int *)((long)&pIVar8.namespaze + 4) = iVar1 + 1;
				if (0 < iVar7) {
					System_Array.Clear(pIVar8.name,0,iVar7);
					pSVar11 = SunsetCourt_GunGibs_TypeInfo;
				}
				pIVar8 = pSVar11.interfaceOffsets.interfaceType;
				if (pIVar8 != null) {
					System_Collections_Generic_Dictionary<__Canon,_float>.GetEnumerator(auStack_e8, pIVar8, 0x0);
					pSStack_68 = pSStack_e0;
					pSStack_60 = CONCAT71(uStack_d7,cStack_d8);
					pSStack_e0 = 0x0;
					auStack_70 = auStack_e8;
					pSStack_58 = pSStack_d0;
					pSStack_50 = pSStack_c8;
					cStack_d8 = '\0';
					auStack_e8 = (undefined1  [8])auStack_70;
					while (bVar5 = System_Collections_Generic_Dictionary_Enumerator<__Canon,_float>.MoveNext(auStack_70,null), pMVar10 = Method_System_Collections_Generic_List<CourtworkAvatar>_Add__, bVar5) {
						pIVar8 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[1].interfaceType;
						if (pIVar8 == null) {
		LAB_02aaf8b4:
							ThrowNullReferenceException();
						}
						pcVar12 = pIVar8.name;
						*(int *)((long)&pIVar8.namespaze + 4) = *(int *)((long)&pIVar8.namespaze + 4) + 1;
						if (pcVar12 == (char *)0x0) goto LAB_02aaf8b4;
						uVar2 = *(uint *)&pIVar8.namespaze;
						if (uVar2 < *(uint *)(pcVar12 + 0x18)) {
							*(uint *)&pIVar8.namespaze = uVar2 + 1;
							*(System_Int32_array **)(pcVar12 + (long)(int)uVar2 * 8 + 0x20) = pSStack_60;
							func_0x02614f88();
						}
						else {
							System_Collections_Generic_List<__Canon>.AddWithResize(pIVar8,pSStack_60,*(MethodInfo_35D41F4 **)(*(long *)(pMVar10 + 0x38) + 0x58));
						}
					}
					System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose(auStack_e8, 0x0);
					if (cStack_d8 != '\0') {
		LAB_02aaf8d0:
						FUN_0264fc44();
					}
					pIVar8 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[1].interfaceType;
					if (pIVar8 != null) {
						System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_e8, pIVar8,null);
						auStack_90._16_8_ = CONCAT71(uStack_d7,cStack_d8);
						auStack_90._8_8_ = pSStack_e0;
						auStack_90._0_8_ = auStack_e8;
						bVar5 = false;
						pSStack_e0 = 0x0;
						cStack_d8 = '\0';
						auStack_e8 = (undefined1  [8])auStack_90;
						while (bVar6 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_90, 0x0), uVar3 = auStack_90._16_8_, bVar6) {
							if (!bVar5) {
								if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar5 = true;
							}
							bVar6 = UnityEngine_Object.op_Equality(uVar3,null);
							if (bVar6) {
								pIVar8 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.interfaceType;
								System_Collections_Generic_Dictionary<__Canon,_float>.Remove(pIVar8, uVar3,  Method_System_Collections_Generic_Dictionary<CourtworkAvatar,_float>_Remove__);
							}
							else {
								fVar13 = UnityEngine_Time.get_time();
								pIVar8 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.interfaceType;
								pMVar10 = Method_System_Collections_Generic_Dictionary<CourtworkAvatar,_float>_get_Item__;
								fVar14 = System_Collections_Generic_Dictionary<__Canon,_float>.get_Item(pIVar8, uVar3,  Method_System_Collections_Generic_Dictionary<CourtworkAvatar,_float>_get_Item__);
								if (fVar14 <= fVar13) {
									pIVar8 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.interfaceType;
									pMVar10 = Method_System_Collections_Generic_Dictionary<CourtworkAvatar,_float>_Remove__;
									System_Collections_Generic_Dictionary<__Canon,_float>.Remove(pIVar8, uVar3,  Method_System_Collections_Generic_Dictionary<CourtworkAvatar,_float>_Remove__);
									SunsetCourt_GunGibs.Hide(uVar3,false,pMVar10);
								}
								else {
									SunsetCourt_GunGibs.Hide(uVar3,true,pMVar10);
								}
							}
						}
						System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_e8, 0x0);
						if (cStack_d8 != '\0') goto LAB_02aaf8d0;
						pIVar8 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.interfaceType;
						if (pIVar8 != null) {
							iVar7 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.get_Count(pIVar8, 0x0);
							if (iVar7 != 0) {
								return;
							}
							pSVar9 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.offset;
							if (pSVar9 != null) {
								System_Collections_Generic_Dictionary<__Canon,_bool>.GetEnumerator( auStack_e8,pSVar9,null);
								auStack_c0._8_8_ = pSStack_e0;
								auStack_c0._16_8_ = CONCAT71(uStack_d7,cStack_d8);
								pSStack_e0 =  0x0;
								auStack_c0._0_8_ = auStack_e8;
								auStack_c0._24_8_ = pSStack_d0;
								pSStack_a0 = pSStack_c8;
								cStack_d8 = '\0';
								auStack_e8 = (undefined1  [8])auStack_c0;
								while (bVar6 = System_Collections_Generic_Dictionary_Enumerator<__Canon,_bool>.MoveNext(auStack_c0,null), uVar3 = auStack_c0._16_8_, bVar6) {
									cVar4 = auStack_c0[0x18];
									if (!bVar5) {
										if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										bVar5 = true;
									}
									bVar6 = UnityEngine_Object.op_Inequality(uVar3,null);
									if (bVar6) {
										UnityEngine_Renderer.set_forceRenderingOff(uVar3,cVar4 != '\0');
									}
								}
								System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose( auStack_e8,null);
								if (cStack_d8 != '\0') goto LAB_02aaf8d0;
								pSVar9 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.offset;
								if (pSVar9 != null) {
									System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear(pSVar9,null);
									return;
								}
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static int GroupOf(Transform t)
	{
		bool bVar1;
		bool bVar2;
		System_String_o *this;
		int iVar3;
		int iVar4;
		uint uVar5;

		uVar5 = 0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		do {
			bVar1 = UnityEngine_Object.op_Inequality(t,null);
			if (0xb < uVar5) {
				return 2;
			}
			if (!bVar1) {
				return 2;
			}
			bVar1 = System_String.StartsWith(this,"Left");
			bVar2 = System_String.StartsWith(this,"Right");
			if ((bVar1) || (bVar2)) {
				bVar2 = System_String.Contains(this,"UpperArm");
				if (bVar2) {
					iVar3 = 7;
					iVar4 = 4;
		LAB_02aafe38:
					if (!bVar1) {
						iVar4 = iVar3;
					}
					return iVar4;
				}
				bVar2 = System_String.Contains(this,"LowerArm");
				if (bVar2) {
					iVar3 = 8;
					iVar4 = 5;
					goto LAB_02aafe38;
				}
				bVar2 = System_String.Contains(this,"Hand");
				if (((bVar2) || (bVar2 = System_String.Contains(this,"Finger"), bVar2)) || (bVar2 = System_String.Contains(this,"Thumb"), bVar2)) {
					iVar3 = 9;
					iVar4 = 6;
					goto LAB_02aafe38;
				}
				bVar2 = System_String.Contains(this,"UpperLeg");
				if (bVar2) {
					iVar3 = 0xd;
					iVar4 = 10;
					goto LAB_02aafe38;
				}
				bVar2 = System_String.Contains(this,"LowerLeg");
				if (bVar2) {
					iVar3 = 0xe;
					iVar4 = 0xb;
					goto LAB_02aafe38;
				}
				bVar2 = System_String.Contains(this,"Foot");
				if (bVar2) {
					iVar3 = 0xf;
					iVar4 = 0xc;
					goto LAB_02aafe38;
				}
			}
			bVar1 = System_String.op_Equality(this,"Head");
			if ((bVar1) || (bVar1 = System_String.op_Equality(this,"Neck"), bVar1))
			{
				return 0;
			}
			bVar1 = System_String.op_Equality(this,"Chest");
			if (bVar1) {
				return 1;
			}
			bVar1 = System_String.op_Equality(this,"Spine");
			if (bVar1) {
				return 2;
			}
			bVar1 = System_String.op_Equality(this,"Hips");
			if ((bVar1) || (bVar1 = System_String.op_Equality(this,"PlayerCharacter"), bVar1))
			{
				return 3;
			}
			t = UnityEngine_Transform.get_parent(t);
			uVar5 = uVar5 + 1;
		} while( true );
	}

	private static void Cut(CourtworkAvatar a, Vector3 blast)
	{
		ulong uVar1;
		bool bVar2;
		SunsetCourt_GunGibs_c *pSVar3;
		Il2CppObject *this;
		undefined8 __this_00;
		bool bVar4;
		int iVar5;
		SunsetCourt_GunGibs_Piece_array *pieces;
		SunsetCourt_GunGibs_Piece_o *pSVar6;
		Il2CppClass *__this_01;
		SunsetCourt_GunGibs___c__DisplayClass27_0_o *__this_02;
		UnityEngine_Object_o *pUVar7;
		UnityEngine_Mesh_o *pUVar8;
		UnityEngine_Transform_array *pUVar9;
		UnityEngine_BoneWeight_array *pUVar10;
		System_Int32_array *pSVar11;
		UnityEngine_Material_array *pUVar12;
		System_Func_int__int__o *pSVar13;
		System_Collections_Generic_List_T__o *__this_03;
		SunsetCourt_GunGibs___c__DisplayClass27_1_o *__this_04;
		UnityEngine_Object_o *x;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		System_Collections_Generic_List_T__o *result;
		MethodInfo *in_x6;
		ulong uVar14;
		SunsetCourt_GunGibs_Piece_o **ppSVar15;
		UnityEngine_Transform_o *pUVar16;
		ulong uVar17;
		UnityEngine_Mesh_o *posMesh;
		System_Int32_array **ppSVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Quaternion_o UVar20;
		System_Collections_Generic_List_T__o *apSStack_290 [2];
		UnityEngine_Component_o *pUStack_280;
		undefined8 uStack_278;
		float fStack_270;
		float fStack_26c;
		undefined8 uStack_268;
		undefined8 uStack_260;
		float fStack_258;
		float fStack_254;
		System_Collections_Generic_List_T__o *apSStack_250 [2];
		UnityEngine_Component_o *pUStack_240;
		undefined8 uStack_238;
		float fStack_230;
		float fStack_22c;
		undefined8 uStack_228;
		undefined8 uStack_220;
		float fStack_218;
		float fStack_214;
		System_Collections_Generic_List_Enumerator_T__o aSStack_210 [3];
		System_Collections_Generic_List_Enumerator_T__o *pSStack_1c8;
		undefined8 uStack_1c0;
		char cStack_1b8;
		System_Collections_Generic_List_T__o *apSStack_1b0 [2];
		UnityEngine_Renderer_o *pUStack_1a0;
		float fStack_198;
		float fStack_194;
		float fStack_190;
		float fStack_18c;
		float fStack_188;
		float fStack_184;
		float fStack_180;
		float fStack_17c;
		float fStack_178;
		float fStack_174;
		System_Collections_Generic_List_Enumerator_T__o SStack_170;
		System_Collections_Generic_List_T__o *pSStack_150;
		undefined8 uStack_148;
		UnityEngine_Renderer_o *pUStack_140;
		undefined8 uStack_138;
		undefined8 uStack_130;
		undefined8 uStack_128;
		undefined8 uStack_120;
		undefined8 uStack_118;
		undefined1 auStack_110 [24];
		undefined1 auStack_f8 [64];
		UnityEngine_Vector3_o UStack_b8;
		UnityEngine_Quaternion_o UStack_ac;
		UnityEngine_Vector3_o UStack_9c;

		auStack_110._0_8_ = 0x0;
		auStack_110._8_4_ = 0.0;
		auStack_110._12_4_ = 0.0;
		auStack_110._16_8_ = 0x0;
		uStack_148._0_4_ = 0.0;
		uStack_148._4_4_ = 0.0;
		pSStack_150 = 0x0;
		uStack_138._0_4_ = 0.0;
		uStack_138._4_4_ = 0.0;
		pUStack_140 = 0x0;
		uStack_128._0_4_ = 0.0;
		uStack_128._4_4_ = 0.0;
		uStack_130._0_4_ = 0.0;
		uStack_130._4_4_ = 0.0;
		uStack_118._0_4_ = 0.0;
		uStack_118._4_4_ = 0.0;
		uStack_120._0_4_ = 0.0;
		uStack_120._4_4_ = 0.0;
		SStack_170._list = 0x0;
		SStack_170._index = 0;
		SStack_170._version = 0;
		SStack_170._current = 0x0;
		pieces =  func_0x02614ff8(SunsetCourt_GunGibs_Piece___TypeInfo,0x10);
		uVar14 = 0;
		ppSVar15 = pieces.m_Items;
		do {
			pSVar6 = func_0x02615454(SunsetCourt_GunGibs_Piece_TypeInfo);
			SunsetCourt_GunGibs_Piece.ctor(pSVar6);
			if (pieces == null) goto LAB_02aada6c;
			if ((uint)pieces.Length <= uVar14) goto LAB_02aada70;
			*ppSVar15 = pSVar6;
			func_0x02614f88(ppSVar15,pSVar6);
			uVar14 = uVar14 + 1;
			ppSVar15 = ppSVar15 + 1;
		} while (uVar14 != 0x10);
		if (a != null) {
			pUVar16 = a.model;
			if (*(int *)&SunsetCourt_GunGibs_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pUVar16 != null) {
				UnityEngine_Component.GetComponentsInChildren<__Canon>(pUVar16,false,  SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[4].interfaceType,  Method_UnityEngine_Component_GetComponentsInChildren<SkinnedMeshRenderer>__);
				__this_01 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[4].interfaceType;
				if (__this_01 != null) {
					System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_f8, __this_01,null);
					aSStack_210[0]._list = auStack_110;
					aSStack_210[0]._index = 0;
					aSStack_210[0]._version = 0;
					bVar2 = false;
					auStack_110._8_8_ = auStack_f8._8_8_;
					auStack_110._0_8_ = auStack_f8._0_8_;
					auStack_110._16_8_ = auStack_f8._16_8_;
					aSStack_210[0]._current = ((ulong)aSStack_210[0]._current & 0xffffffffffffff00);
					while (bVar4 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_110, 0x0), __this_00 = auStack_110._16_8_, bVar4)
					{
						__this_02 =  func_0x02615454(SunsetCourt_GunGibs_<>c__DisplayClass27_0_TypeInfo);
						SunsetCourt_GunGibs_<>c__DisplayClass27_0.ctor(__this_02);
						bVar4 = UnityEngine_Renderer.get_enabled(__this_00);
						if (bVar4) {
							pUVar7 =  UnityEngine_SkinnedMeshRenderer.get_sharedMesh(__this_00);
							if (!bVar2) {
								if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar2 = true;
							}
							bVar4 = UnityEngine_Object.op_Equality(pUVar7,null);
							if (((!bVar4) && (bVar4 = UnityEngine_Renderer.get_forceRenderingOff(__this_00), !bVar4)) && (iVar5 = UnityEngine_Renderer.get_shadowCastingMode(__this_00), iVar5 != 3)) {
								pUVar8 = UnityEngine_SkinnedMeshRenderer.get_sharedMesh(__this_00);
								pUVar9 = UnityEngine_SkinnedMeshRenderer.get_bones(__this_00);
								pUVar10 = UnityEngine_Mesh.get_boneWeights(pUVar8);
								__this_02.bw = pUVar10;
								func_0x02614f88();
								pSVar11 =  func_0x02614ff8(int_.TypeInfo,(int)pUVar9.Length);
								ppSVar18 = &__this_02.groupOfBone;
								*ppSVar18 = pSVar11;
								func_0x02614f88(ppSVar18);
								uVar14 = pUVar9.Length;
								if (0 < (int)uVar14) {
									uVar17 = 0;
									do {
										pSVar11 = *ppSVar18;
										bVar4 = UnityEngine_Object.op_Inequality(pUVar9[uVar17], 0x0);
										if (bVar4) {
											iVar5 = SunsetCourt_GunGibs.GroupOf(pUVar9[uVar17],method_00);
										}
										else {
											iVar5 = 2;
										}
										uVar1 = uVar17 + 1;
										pSVar11[uVar17] = iVar5;
										uVar14 = pUVar9.Length;
										uVar17 = uVar1;
									} while ((long)uVar1 < (long)(int)uVar14);
								}
								if (uVar14 == 0) {
									pUVar16 = UnityEngine_Component.get_transform(__this_00);
									iVar5 = SunsetCourt_GunGibs.GroupOf(pUVar16,method_01);
								}
								else {
									iVar5 = -1;
								}
								pSVar3 = SunsetCourt_GunGibs_TypeInfo;
								__this_02.fixedGroup = iVar5;
								bVar4 = UnityEngine_Object.op_Equality(*(UnityEngine_Object_o **)&pSVar3.interfaceOffsets[7].offset, 0x0);
								if (bVar4) {
									pUVar7 = func_0x02615454(UnityEngine_Mesh_TypeInfo);
									UnityEngine_Mesh.ctor(pUVar7);
									UnityEngine_Object.set_name(pUVar7,"GibBake");
									pSVar3 = SunsetCourt_GunGibs_TypeInfo;
									*(UnityEngine_Object_o **)&SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[7].offset = pUVar7;
									func_0x02614f88(&pSVar3.interfaceOffsets[7].offset,pUVar7);
								}
								UnityEngine_SkinnedMeshRenderer.BakeMesh(__this_00, *(UnityEngine_Mesh_o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[7].offset,true);
								pUVar16 = UnityEngine_Component.get_transform(__this_00);
								UVar19 = UnityEngine_Transform.get_position(pUVar16);
								pUVar16 = UnityEngine_Component.get_transform(__this_00);
								UVar20 = UnityEngine_Transform.get_rotation(pUVar16);
								UStack_ac.w = UVar20.w;
								UStack_ac.z = UVar20.z;
								UStack_ac.y = UVar20.y;
								UStack_ac.x = UVar20.x;
								UStack_b8._0_8_ = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets.field_0xc;
								UStack_b8.z = *(float *)((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1]. interfaceType + 4);
								UStack_9c.x = UVar19.x;
								UStack_9c.y = UVar19.y;
								UStack_9c.z = UVar19.z;
								UnityEngine_Matrix4x4.Internal_TRS(auStack_f8,&UStack_9c,&UStack_ac,&UStack_b8);
								uStack_148._0_4_ = (float)auStack_f8._8_4_;
								uStack_148._4_4_ = (float)auStack_f8._12_4_;
								pSStack_150 = auStack_f8._0_8_;
								uStack_138._0_4_ = (float)auStack_f8._24_4_;
								uStack_138._4_4_ = (float)auStack_f8._28_4_;
								pUStack_140 = auStack_f8._16_8_;
								posMesh = *(UnityEngine_Mesh_o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[7].offset;
								uStack_128._0_4_ = (float)auStack_f8._40_4_;
								uStack_128._4_4_ = (float)auStack_f8._44_4_;
								uStack_130._0_4_ = (float)auStack_f8._32_4_;
								uStack_130._4_4_ = (float)auStack_f8._36_4_;
								uStack_118._0_4_ = (float)auStack_f8._56_4_;
								uStack_118._4_4_ = (float)auStack_f8._60_4_;
								uStack_120._0_4_ = (float)auStack_f8._48_4_;
								uStack_120._4_4_ = (float)auStack_f8._52_4_;
								pUVar12 = UnityEngine_Renderer.get_sharedMaterials(__this_00);
								pSVar13 = func_0x02615454(System_Func<int,_int>_TypeInfo);
								System_Func<int,_int>.ctor(pSVar13,__this_02, (longlong)Method_SunsetCourt_GunGibs_<>c__DisplayClass27_0_<Cut>b__0__, 0x0);
								apSStack_1b0[1] = uStack_148;
								apSStack_1b0[0] = pSStack_150;
								fStack_198 = (float)uStack_138;
								fStack_194 = uStack_138._4_4_;
								pUStack_1a0 = pUStack_140;
								fStack_188 = (float)uStack_128;
								fStack_184 = uStack_128._4_4_;
								fStack_190 = (float)uStack_130;
								fStack_18c = uStack_130._4_4_;
								fStack_178 = (float)uStack_118;
								fStack_174 = uStack_118._4_4_;
								fStack_180 = (float)uStack_120;
								fStack_17c = uStack_120._4_4_;
								SunsetCourt_GunGibs.Add(pieces,posMesh,pUVar8,apSStack_1b0,pUVar12, pSVar13,in_x6);
							}
						}
					}
					System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(aSStack_210[0]._list, 0x0);
					if ((char)aSStack_210[0]._current != '\0') {
		LAB_02aada8c:
						FUN_0264fc44();
					}
					if (a.model != null) {
						result = *(System_Collections_Generic_List_T__o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[4].offset;
						UnityEngine_Component.GetComponentsInChildren<__Canon>(a.model,false,result,  Method_UnityEngine_Component_GetComponentsInChildren<MeshFilter>__);
						__this_03 = *(System_Collections_Generic_List_T__o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[4].offset;
						if (__this_03 != null) {
							System_Collections_Generic_List<__Canon>.GetEnumerator(aSStack_210,__this_03,null);
							pSStack_1c8 = &SStack_170;
							uStack_1c0 = 0;
							SStack_170._index = aSStack_210[0]._index;
							SStack_170._version = aSStack_210[0]._version;
							SStack_170._list = aSStack_210[0]._list;
							SStack_170._current = aSStack_210[0]._current;
							cStack_1b8 = '\0';
							while (bVar4 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(&SStack_170,null), this = SStack_170._current, bVar4) {
								__this_04 =  func_0x02615454(SunsetCourt_GunGibs_<>c__DisplayClass27_1_TypeInfo);
								SunsetCourt_GunGibs_<>c__DisplayClass27_1.ctor(__this_04);
								pUVar7 =  UnityEngine_Component.GetComponent<__Canon>(this,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
								if (!bVar2) {
									if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									bVar2 = true;
								}
								result = 0x0;
								bVar4 = UnityEngine_Object.op_Equality(pUVar7,null);
								if (!bVar4) {
									bVar4 = UnityEngine_Renderer.get_enabled(pUVar7);
									if ((bVar4) && (bVar4 = UnityEngine_Renderer.get_forceRenderingOff(pUVar7), !bVar4))
									{
										x =  UnityEngine_MeshFilter.get_sharedMesh(this);
										result = 0x0;
										bVar4 = UnityEngine_Object.op_Equality(x,null);
										if (!bVar4) {
											pUVar8 = UnityEngine_MeshFilter.get_sharedMesh(this);
											bVar4 = UnityEngine_Mesh.get_isReadable(pUVar8);
											if ((bVar4) && (iVar5 = UnityEngine_Renderer.get_shadowCastingMode(pUVar7), iVar5 != 3)) {
												pUVar16 = UnityEngine_Component.get_transform(this);
												iVar5 = SunsetCourt_GunGibs.GroupOf(pUVar16,method_02);
												__this_04.g = iVar5;
												pUVar8 = UnityEngine_MeshFilter.get_sharedMesh(this);
												result =  UnityEngine_MeshFilter.get_sharedMesh(this);
												pUVar16 = UnityEngine_Component.get_transform(this);
												UnityEngine_Transform.get_localToWorldMatrix(apSStack_250,pUVar16);
												aSStack_210[0]._8_8_ = apSStack_250[1];
												aSStack_210[0]._list = apSStack_250[0];
												aSStack_210[1]._list = uStack_238;
												aSStack_210[0]._current = pUStack_240;
												aSStack_210[1]._current = uStack_228;
												aSStack_210[1]._index = (int)fStack_230;
												aSStack_210[1]._version = (int)fStack_22c;
												aSStack_210[2]._index = (int)fStack_218;
												aSStack_210[2]._version = (int)fStack_214;
												aSStack_210[2]._list = uStack_220;
												pUVar12 = UnityEngine_Renderer.get_sharedMaterials(pUVar7);
												pSVar13 =  func_0x02615454(System_Func<int,_int>_TypeInfo);
												System_Func<int,_int>.ctor(pSVar13,__this_04, (longlong) Method_SunsetCourt_GunGibs_<>c__DisplayClass27_1_<Cut>b__1__, 0x0);
												apSStack_290[1] = aSStack_210[0]._8_8_;
												apSStack_290[0] = aSStack_210[0]._list;
												uStack_278 = aSStack_210[1]._list;
												pUStack_280 = aSStack_210[0]._current;
												uStack_268 = aSStack_210[1]._current;
												fStack_270 = (float)aSStack_210[1]._index;
												fStack_26c = (float)aSStack_210[1]._version;
												fStack_258 = (float)aSStack_210[2]._index;
												fStack_254 = (float)aSStack_210[2]._version;
												uStack_260 = aSStack_210[2]._list;
												SunsetCourt_GunGibs.Add(pieces,pUVar8,result, apSStack_290,pUVar12,pSVar13,in_x6);
											}
										}
									}
								}
							}
							System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(pSStack_1c8,null);
							if (cStack_1b8 == '\0') {
								uVar14 = 0;
								do {
									if ((uint)pieces.Length <= uVar14) {
		LAB_02aada70:
										ThrowIndexOutOfRangeException();
									}
									pSVar6 = pieces[uVar14];
									if ((pSVar6 == null) || (pSVar6.v == null)) goto LAB_02aada6c;
									if (2 < pSVar6.v._size) {
										SunsetCourt_GunGibs.Spawn(pSVar6,(int)uVar14,blast,result);
									}
									uVar14 = uVar14 + 1;
									if (uVar14 == 0x10) {
										return;
									}
								} while( true );
							}
							goto LAB_02aada8c;
						}
					}
				}
			}
		}
		LAB_02aada6c:
		ThrowNullReferenceException();
	}

	private static void Add(GunGibs.Piece[] pieces, Mesh posMesh, Mesh src, Matrix4x4 m, Material[] mats, Func<int, int> groupOfVertex)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		int iVar4;
		uint uVar5;
		bool bVar6;
		MethodInfo *pMVar7;
		bool bVar8;
		int iVar9;
		int iVar10;
		uint uVar11;
		int index;
		System_Collections_Generic_Dictionary_long__int__o *this;
		Il2CppClass *pIVar12;
		System_Collections_Generic_List_int__o *__this_00;
		System_Collections_Generic_List_Vector3__o *__this_01;
		System_Collections_Generic_List_Color32__o *__this_02;
		UnityEngine_Color32_o UVar13;
		uint uVar14;
		UnityEngine_Vector3_array *pUVar15;
		UnityEngine_Vector2_array *pUVar16;
		UnityEngine_Color32_array *pUVar17;
		System_Int32_array *pSVar18;
		Il2CppRuntimeInterfaceOffsetPair *pIVar19;
		System_Collections_Generic_List_Vector3__o *pSVar20;
		System_Collections_Generic_List_Vector2__o *__this_03;
		System_Collections_Generic_List_Color32__o *__this_04;
		SunsetCourt_GunGibs_Piece_o *__this_05;
		float fVar21;
		float fVar22;
		float fVar24;
		undefined4 uVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		undefined4 uVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		undefined4 uVar32;
		undefined4 uVar33;
		undefined4 uVar34;
		undefined4 uVar35;
		undefined4 uVar36;
		undefined4 uVar37;
		undefined4 uVar38;
		undefined4 uVar39;
		undefined4 uVar40;
		undefined4 uVar41;
		float fVar42;
		UnityEngine_Vector3_o UVar43;
		UnityEngine_Vector3_o item;
		UnityEngine_Vector2_o UVar44;
		uint uStack_fc;
		UnityEngine_Material_o *pUStack_e8;
		int iStack_94;
		float fVar23;

		iStack_94 = 0;
		if (*(int *)&SunsetCourt_GunGibs_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (posMesh != null) {
			UnityEngine_Mesh.GetVertices(posMesh, SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[5].interfaceType);
			UnityEngine_Mesh.GetNormals(posMesh,*(System_Collections_Generic_List_Vector3__o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[5].offset);
			if (src != null) {
				UnityEngine_Mesh.GetUVs(src,0, SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[6].interfaceType);
				UnityEngine_Mesh.GetColors(src,*(System_Collections_Generic_List_Color32__o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[6].offset);
				pIVar19 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets;
				if ((((*(long *)&pIVar19[5].offset != 0) && (pIVar19[5].interfaceType != null)) && (pIVar19[6].interfaceType != null)) && (*(long *)&pIVar19[6].offset != 0)) {
					iVar1 = *(int *)(*(long *)&pIVar19[5].offset + 0x18);
					iVar2 = *(int *)&(pIVar19[5].interfaceType).namespaze;
					iVar3 = *(int *)&(pIVar19[6].interfaceType).namespaze;
					iVar4 = *(int *)(*(long *)&pIVar19[6].offset + 0x18);
					this =  func_0x02615454(System_Collections_Generic_Dictionary<long,_int>_TypeInfo);
					System_Collections_Generic_Dictionary<long,_int>.ctor(this, Method_System_Collections_Generic_Dictionary<long,_int>__ctor__);
					iVar9 = UnityEngine_Mesh.get_subMeshCount(src);
					if (0 < iVar9) {
						uStack_fc = 0;
						bVar6 = false;
						do {
							if ((mats == null) || (mats.Length == 0)) {
								pUStack_e8 = 0x0;
							}
							else {
								uVar14 = (uint)mats.Length;
								uVar5 = uVar14 - 1;
								uVar11 = uStack_fc;
								if ((int)uVar5 <= (int)uStack_fc) {
									uVar11 = uVar5;
								}
								if (uVar14 <= uVar11) {
		LAB_02ab06b4:
									ThrowIndexOutOfRangeException();
								}
								pUStack_e8 = mats[(int)uVar11];
							}
							if (!bVar6) {
								if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar6 = true;
							}
							bVar8 = UnityEngine_Object.op_Equality(pUStack_e8,null);
							if (!bVar8) {
								UnityEngine_Mesh.GetTriangles(src, SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[7].interfaceType, uStack_fc);
								pIVar12 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[7].interfaceType;
								if (pIVar12 == null) goto LAB_02ab0680;
								iVar9 = 0;
								while (iVar9 + 2 < *(int *)&pIVar12.namespaze) {
									iVar10 = System_Collections_Generic_List<int>.get_Item(pIVar12,iVar9, 0x0);
									if ((groupOfVertex == null) || (uVar11 = (*(code *)groupOfVertex.invoke_impl) (groupOfVertex.method_code,iVar10,groupOfVertex.method), pieces == null)) goto LAB_02ab0680;
									if (0xf < uVar11) {
										uVar11 = 2;
									}
									if ((uint)pieces.Length <= uVar11) goto LAB_02ab06b4;
									__this_05 = pieces[uVar11];
									if (__this_05 == null) goto LAB_02ab0680;
									__this_00 = SunsetCourt_GunGibs_Piece.TrisFor(__this_05,pUStack_e8);
									iVar10 = 0;
									do {
										pIVar12 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[7].interfaceType;
										if ((pIVar12 == null) || (index = System_Collections_Generic_List<int>.get_Item(pIVar12, iVar9 + iVar10,null), this == null)) goto LAB_02ab0680;
										bVar8 = System_Collections_Generic_Dictionary<long,_int>.TryGetValue(this,CONCAT44(uVar11,index),&iStack_94,  Method_System_Collections_Generic_Dictionary<long,_int>_TryGetValue__);
										if (!bVar8) {
											pSVar20 = __this_05.v;
											if (pSVar20 == null) goto LAB_02ab0680;
											iStack_94 = pSVar20._size;
											pIVar12 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[5].interfaceType;
											if (pIVar12 == null) goto LAB_02ab0680;
											UVar43 = System_Collections_Generic_List<Vector3>.get_Item(pIVar12,index, 0x0);
											fVar23 = UVar43.z;
											fVar24 = UVar43.y;
											fVar22 = UVar43.x;
											uVar40 = m.m00;
											uVar41 = m.m10;
											uVar38 = m.m01;
											uVar39 = m.m11;
											uVar27 = m.m02;
											uVar28 = m.m12;
											uVar25 = m.m03;
											uVar26 = m.m13;
											fVar29 = m.m20;
											fVar42 = m.m21;
											fVar30 = m.m22;
											pUVar15 = pSVar20._items;
											fVar31 = m.m23;
											pSVar20._version = pSVar20._version + 1;
											if (pUVar15 == null) goto LAB_02ab0680;
											uVar5 = pSVar20._size;
											UVar43.x = (float)uVar25 + (float)uVar40 * fVar22 + (float)uVar38 * fVar24 + (float)uVar27 * fVar23;
											fVar21 = (float)uVar26 + (float)uVar41 * fVar22 + (float)uVar39 * fVar24 + (float)uVar28 * fVar23;
											UVar43.z = fVar31 + fVar22 * fVar29 + fVar24 * fVar42 + fVar23 * fVar30;
											if (uVar5 < (uint)pUVar15.Length) {
												pSVar20._size = uVar5 + 1;
												if ((uint)pUVar15.Length <= uVar5) goto LAB_02ab06b4;
												pUVar15[(int)uVar5].x = UVar43.x;
												pUVar15[(int)uVar5].y = fVar21;
												pUVar15[(int)uVar5].z = UVar43.z;
											}
											else {
												UVar43.y = fVar21;
												System_Collections_Generic_List<Vector3>.AddWithResize(pSVar20,UVar43, *(MethodInfo_35C4B08 **) (*(long *)(Method_System_Collections_Generic_List<Vector3>_Add__ + 0x38) + 0x58));
											}
											pSVar20 = __this_05.n;
											if (iVar1 == iVar2) {
												__this_01 = *(System_Collections_Generic_List_Vector3__o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[5].offset;
												if (__this_01 == null) goto LAB_02ab0680;
												UVar43 = System_Collections_Generic_List<Vector3>.get_Item(__this_01,index,null);
												fVar23 = UVar43.z;
												fVar24 = UVar43.y;
												fVar22 = UVar43.x;
												uVar36 = m.m00;
												uVar37 = m.m10;
												uVar34 = m.m01;
												uVar35 = m.m11;
												uVar32 = m.m02;
												uVar33 = m.m12;
												fVar30 = m.m20;
												fVar31 = m.m21;
												fVar29 = m.m22;
												if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
													func_0x02615088();
												}
												fVar42 = (float)uVar36 * fVar22 + (float)uVar34 * fVar24 + (float)uVar32 * fVar23;
												fVar21 = (float)uVar37 * fVar22 + (float)uVar35 * fVar24 + (float)uVar33 * fVar23;
												fVar22 = fVar22 * fVar30 + fVar24 * fVar31 + fVar23 * fVar29;
												fVar24 = SQRT(fVar42 * fVar42 + fVar21 * fVar21 + fVar22 * fVar22);
												pMVar7 = Method_System_Collections_Generic_List<Vector3>_Add__;
												if (1e-05 < fVar24) {
													fVar22 = fVar22 / fVar24;
													pIVar12 = CONCAT44(fVar21 / fVar24,fVar42 / fVar24);
												}
												else {
													pIVar12 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
													fVar22 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
												}
											}
											else {
												pIVar12 = *(Il2CppClass **) &UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
												fVar22 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2]. interfaceType;
												pMVar7 = Method_System_Collections_Generic_List<Vector3>_Add__;
											}
											Method_System_Collections_Generic_List<Vector3>_Add__ = pMVar7;
											if (pSVar20 == null) goto LAB_02ab0680;
											pUVar15 = pSVar20._items;
											pSVar20._version = pSVar20._version + 1;
											if (pUVar15 == null) goto LAB_02ab0680;
											uVar5 = pSVar20._size;
											if (uVar5 < (uint)pUVar15.Length) {
												pSVar20._size = uVar5 + 1;
												if ((uint)pUVar15.Length <= uVar5) goto LAB_02ab06b4;
												*(Il2CppClass **)(pUVar15.m_Items + (int)uVar5) = pIVar12;
												pUVar15[(int)uVar5].z = fVar22;
											}
											else {
												item.z = fVar22;
												item._0_8_ = pIVar12;
												System_Collections_Generic_List<Vector3>.AddWithResize(pSVar20,item, *(MethodInfo_35C4B08 **)(*(long *)(pMVar7 + 0x38) + 0x58));
											}
											__this_03 = __this_05.uv;
											if (iVar3 == iVar2) {
												pIVar12 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[6].interfaceType;
												if (pIVar12 == null) goto LAB_02ab0680;
												UVar44 = System_Collections_Generic_List<Vector2>.get_Item(pIVar12, index,null);
												fVar24 = UVar44.y;
												fVar22 = UVar44.x;
											}
											else {
												fVar22 = *(float *)&UnityEngine_Vector2_TypeInfo.interfaceOffsets. interfaceType;
												fVar24 = *(float *)((long)&UnityEngine_Vector2_TypeInfo.interfaceOffsets. interfaceType + 4);
											}
											pMVar7 = Method_System_Collections_Generic_List<Vector2>_Add__;
											if (__this_03 == null) goto LAB_02ab0680;
											pUVar16 = __this_03._items;
											__this_03._version = __this_03._version + 1;
											if (pUVar16 == null) goto LAB_02ab0680;
											uVar5 = __this_03._size;
											if (uVar5 < (uint)pUVar16.Length) {
												__this_03._size = uVar5 + 1;
												if ((uint)pUVar16.Length <= uVar5) goto LAB_02ab06b4;
												pUVar16[(int)uVar5].x = fVar22;
												pUVar16[(int)uVar5].y = fVar24;
											}
											else {
												UVar44.y = fVar24;
												UVar44.x = fVar22;
												System_Collections_Generic_List<Vector2>.AddWithResize(__this_03,UVar44, *(MethodInfo_35C28CC **)(*(long *)(pMVar7 + 0x38) + 0x58));
											}
											__this_04 = __this_05.col;
											if (iVar4 == iVar2) {
												__this_02 = *(System_Collections_Generic_List_Color32__o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[6].offset;
												if (__this_02 == null) goto LAB_02ab0680;
												UVar13 = System_Collections_Generic_List<Color32>.get_Item(__this_02,index,null);
											}
											else {
												UVar13.rgba = -1;
												UVar13.r = 0;
												UVar13.g = 0;
												UVar13.b = 0;
												UVar13.a = 0;
											}
											pMVar7 = Method_System_Collections_Generic_List<Color32>_Add__;
											if (__this_04 == null) goto LAB_02ab0680;
											pUVar17 = __this_04._items;
											__this_04._version = __this_04._version + 1;
											if (pUVar17 == null) goto LAB_02ab0680;
											uVar5 = __this_04._size;
											if (uVar5 < (uint)pUVar17.Length) {
												__this_04._size = uVar5 + 1;
												if ((uint)pUVar17.Length <= uVar5) goto LAB_02ab06b4;
												(&pUVar17[0].rgba)[(int)uVar5] = UVar13.rgba;
											}
											else {
												System_Collections_Generic_List<Color32>.AddWithResize(__this_04,(UnityEngine_Color32_o)((ulong)UVar13 & 0xffffffff), *(MethodInfo_34A4CD0 **)(*(long *)(pMVar7 + 0x38) + 0x58));
											}
											System_Collections_Generic_Dictionary<long,_int>.set_Item(this,CONCAT44(uVar11,index),iStack_94,  Method_System_Collections_Generic_Dictionary<long,_int>_set_Item__);
										}
										pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
										if (__this_00 == null) goto LAB_02ab0680;
										pSVar18 = __this_00._items;
										__this_00._version = __this_00._version + 1;
										if (pSVar18 == null) goto LAB_02ab0680;
										uVar5 = __this_00._size;
										if (uVar5 < (uint)pSVar18.Length) {
											__this_00._size = uVar5 + 1;
											if ((uint)pSVar18.Length <= uVar5) goto LAB_02ab06b4;
											pSVar18[(int)uVar5] = iStack_94;
										}
										else {
											System_Collections_Generic_List<int>.AddWithResize(__this_00,iStack_94, *(MethodInfo_34DA930 **)(*(long *)(pMVar7 + 0x38) + 0x58));
										}
										iVar10 = iVar10 + 1;
									} while (iVar10 != 3);
									iVar9 = iVar9 + 3;
									pIVar12 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[7].interfaceType;
									if (pIVar12 == null) goto LAB_02ab0680;
								}
							}
							uStack_fc = uStack_fc + 1;
							iVar9 = UnityEngine_Mesh.get_subMeshCount(src);
						} while ((int)uStack_fc < iVar9);
					}
					return;
				}
			}
		}
		LAB_02ab0680:
		ThrowNullReferenceException();
	}

	private static void Spawn(GunGibs.Piece p, int group, Vector3 blast)
	{
		int iVar1;
		uint uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		bool bVar5;
		int iVar6;
		System_Collections_Generic_List_Vector3__o *this;
		System_Collections_Generic_List_Vector3__o *__this_00;
		System_Collections_Generic_List_Vector2__o *__this_01;
		System_Collections_Generic_List_Color32__o *__this_02;
		UnityEngine_Color32_o UVar7;
		System_Collections_Generic_List_int__o *__this_03;
		UnityEngine_Object_o *__this_04;
		System_String_o *pSVar8;
		UnityEngine_Material_array *value;
		System_Collections_Generic_List_int__o *triangles;
		UnityEngine_Material_o *pUVar9;
		long lVar10;
		SunsetCourt_GunFx_c *method_00;
		UnityEngine_GameObject_o *__this_05;
		UnityEngine_Transform_o *pUVar11;
		UnityEngine_Transform_o *parent;
		UnityEngine_MeshFilter_o *__this_06;
		UnityEngine_Renderer_o *__this_07;
		UnityEngine_BoxCollider_o *__this_08;
		undefined8 uVar12;
		MethodInfo *pMVar13;
		UnityEngine_Vector3_array *pUVar14;
		UnityEngine_Vector2_array *pUVar15;
		UnityEngine_Color32_array *pUVar16;
		System_Int32_array *pSVar17;
		System_Collections_Generic_List_Material__o *pSVar18;
		ulong uVar19;
		int iVar20;
		long lVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		Il2CppClass *pIVar30;
		UnityEngine_Vector3_o UVar31;
		UnityEngine_Vector3_o UVar32;
		UnityEngine_Vector3_o item;
		UnityEngine_Vector3_o item_00;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector2_o UVar33;
		UnityEngine_Vector3_o at;
		undefined1 auStack_110 [20];
		float fStack_fc;
		uint uStack_f8;
		undefined4 uStack_f4;
		undefined1 auStack_f0 [32];
		undefined1 auStack_d0 [16];
		float fStack_c0;
		float fStack_bc;
		undefined8 uStack_b8;
		uint uStack_a4;

		uStack_a4 = group;
		auStack_f0._0_8_ = 0x0;
		auStack_f0._8_8_ = (void *)0x0;
		auStack_f0._16_8_ = 0x0;
		auStack_d0._8_8_ = (void *)0x0;
		auStack_d0._0_8_ = 0x0;
		uStack_b8._0_4_ = 0.0;
		uStack_b8._4_4_ = 0;
		fStack_c0 = 0.0;
		fStack_bc = 0.0;
		if ((p != null) && (p.v != null)) {
			pIVar30 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
			fVar29 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
			System_Collections_Generic_List<Vector3>.GetEnumerator(auStack_110,p.v, 0x0);
			auStack_d0._8_8_ = CONCAT44(auStack_110._12_4_,auStack_110._8_4_);
			fStack_c0 = (float)auStack_110._16_4_;
			fStack_bc = fStack_fc;
			auStack_110._8_4_ = 0.0;
			auStack_110._12_4_ = 0.0;
			auStack_110._16_4_ = auStack_110._16_4_ & 0xffffff00;
			auStack_d0._0_8_ = auStack_110._0_8_;
			uStack_b8._0_4_ = (float)uStack_f8;
			uStack_b8._4_4_ = uStack_f4;
			auStack_110._0_8_ = auStack_d0;
			while( true ) {
				bVar5 = System_Collections_Generic_List_Enumerator<Vector3>.MoveNext(auStack_d0, 0x0);
				fVar26 = (float)((ulong)pIVar30 >> 0x20);
				if (!bVar5) break;
				pIVar30 = CONCAT44(fVar26 + fStack_bc,SUB84(pIVar30,0) + fStack_c0);
				fVar29 = fVar29 + (float)uStack_b8;
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_110._0_8_, 0x0);
			if (auStack_110[0x10] != '\0') {
		LAB_02ab142c:
				FUN_0264fc44();
			}
			if (p.v != null) {
				iVar1 = p.v._size;
				fVar22 = (float)iVar1;
				fVar29 = fVar29 / fVar22;
				at.x = SUB84(pIVar30,0) / fVar22;
				fVar26 = fVar26 / fVar22;
				value_00.y = fVar26;
				value_00.x = at.x;
				this =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo);
				iVar20 = iVar1 << 1;
				System_Collections_Generic_List<Vector3>.ctor(this,iVar20, Method_System_Collections_Generic_List<Vector3>__ctor__);
				__this_00 =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo);
				System_Collections_Generic_List<Vector3>.ctor(__this_00,iVar20, Method_System_Collections_Generic_List<Vector3>__ctor__);
				__this_01 =  func_0x02615454(System_Collections_Generic_List<Vector2>_TypeInfo);
				System_Collections_Generic_List<Vector2>.ctor(__this_01,iVar20, Method_System_Collections_Generic_List<Vector2>__ctor__);
				__this_02 =  func_0x02615454(System_Collections_Generic_List<Color32>_TypeInfo);
				System_Collections_Generic_List<Color32>.ctor(__this_02,iVar20, Method_System_Collections_Generic_List<Color32>__ctor__);
				if (0 < iVar1) {
					iVar20 = 0;
					do {
						if (p.v == null) goto LAB_02ab1144;
						UVar31 = System_Collections_Generic_List<Vector3>.get_Item(p.v,iVar20,null);
						pMVar13 = Method_System_Collections_Generic_List<Vector3>_Add__;
						if (this == null) goto LAB_02ab1144;
						pUVar14 = this._items;
						this._version = this._version + 1;
						if (pUVar14 == null) goto LAB_02ab1144;
						UVar32.y = UVar31.y - fVar26;
						UVar32.z = UVar31.z - fVar29;
						uVar2 = this._size;
						UVar32.x = UVar31.x - at.x;
						if (uVar2 < (uint)pUVar14.Length) {
							this._size = uVar2 + 1;
							if ((uint)pUVar14.Length <= uVar2) goto LAB_02ab1418;
							pUVar14[(int)uVar2].x = UVar32.x;
							pUVar14[(int)uVar2].y = UVar32.y;
							pUVar14[(int)uVar2].z = UVar32.z;
						}
						else {
							System_Collections_Generic_List<Vector3>.AddWithResize(this,UVar32,*(MethodInfo_35C4B08 **)(*(long *)(pMVar13 + 0x38) + 0x58));
						}
						if (p.n == null) goto LAB_02ab1144;
						UVar31 = System_Collections_Generic_List<Vector3>.get_Item(p.n,iVar20,null);
						pMVar13 = Method_System_Collections_Generic_List<Vector3>_Add__;
						if (__this_00 == null) goto LAB_02ab1144;
						pUVar14 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pUVar14 == null) goto LAB_02ab1144;
						uVar2 = __this_00._size;
						if (uVar2 < (uint)pUVar14.Length) {
							__this_00._size = uVar2 + 1;
							if ((uint)pUVar14.Length <= uVar2) goto LAB_02ab1418;
							pUVar14[(int)uVar2].x = UVar31.x;
							pUVar14[(int)uVar2].y = UVar31.y;
							pUVar14[(int)uVar2].z = UVar31.z;
						}
						else {
							System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,UVar31,*(MethodInfo_35C4B08 **)(*(long *)(pMVar13 + 0x38) + 0x58));
						}
						if (p.uv == null) goto LAB_02ab1144;
						UVar33 = System_Collections_Generic_List<Vector2>.get_Item(p.uv,iVar20,null);
						pMVar13 = Method_System_Collections_Generic_List<Vector2>_Add__;
						if (__this_01 == null) goto LAB_02ab1144;
						pUVar15 = __this_01._items;
						__this_01._version = __this_01._version + 1;
						if (pUVar15 == null) goto LAB_02ab1144;
						uVar2 = __this_01._size;
						if (uVar2 < (uint)pUVar15.Length) {
							__this_01._size = uVar2 + 1;
							if ((uint)pUVar15.Length <= uVar2) goto LAB_02ab1418;
							pUVar15[(int)uVar2].x = UVar33.x;
							pUVar15[(int)uVar2].y = UVar33.y;
						}
						else {
							System_Collections_Generic_List<Vector2>.AddWithResize(__this_01,UVar33,*(MethodInfo_35C28CC **)(*(long *)(pMVar13 + 0x38) + 0x58));
						}
						if ((p.col == null) || (UVar7 = System_Collections_Generic_List<Color32>.get_Item(p.col,iVar20,null), pMVar13 = Method_System_Collections_Generic_List<Color32>_Add__, __this_02 == null)) goto LAB_02ab1144;
						pUVar16 = __this_02._items;
						__this_02._version = __this_02._version + 1;
						if (pUVar16 == null) goto LAB_02ab1144;
						uVar2 = __this_02._size;
						if (uVar2 < (uint)pUVar16.Length) {
							__this_02._size = uVar2 + 1;
							if ((uint)pUVar16.Length <= uVar2) goto LAB_02ab1418;
							(&pUVar16[0].rgba)[(int)uVar2] = UVar7.rgba;
						}
						else {
							System_Collections_Generic_List<Color32>.AddWithResize(__this_02,(UnityEngine_Color32_o)((ulong)UVar7 & 0xffffffff), *(MethodInfo_34A4CD0 **)(*(long *)(pMVar13 + 0x38) + 0x58));
						}
						iVar20 = iVar20 + 1;
					} while (iVar1 != iVar20);
					if (0 < iVar1) {
						iVar20 = 0;
						do {
							if (p.v == null) goto LAB_02ab1144;
							UVar31 = System_Collections_Generic_List<Vector3>.get_Item(p.v,iVar20,null);
							if (p.n == null) goto LAB_02ab1144;
							UVar32 = System_Collections_Generic_List<Vector3>.get_Item(p.n,iVar20,null);
							pMVar13 = Method_System_Collections_Generic_List<Vector3>_Add__;
							pUVar14 = this._items;
							this._version = this._version + 1;
							if (pUVar14 == null) goto LAB_02ab1144;
							uVar2 = this._size;
							item.x = (UVar31.x - at.x) + UVar32.x * -0.004;
							fVar22 = (UVar31.y - fVar26) + UVar32.y * -0.004;
							item.z = (UVar31.z - fVar29) - UVar32.z * 0.004;
							if (uVar2 < (uint)pUVar14.Length) {
								this._size = uVar2 + 1;
								if ((uint)pUVar14.Length <= uVar2) goto LAB_02ab1418;
								pUVar14[(int)uVar2].x = item.x;
								pUVar14[(int)uVar2].y = fVar22;
								pUVar14[(int)uVar2].z = item.z;
							}
							else {
								item.y = fVar22;
								System_Collections_Generic_List<Vector3>.AddWithResize(this,item,*(MethodInfo_35C4B08 **)(*(long *)(pMVar13 + 0x38) + 0x58));
							}
							if (p.n == null) goto LAB_02ab1144;
							UVar31 = System_Collections_Generic_List<Vector3>.get_Item(p.n,iVar20,null);
							pMVar13 = Method_System_Collections_Generic_List<Vector3>_Add__;
							pUVar14 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pUVar14 == null) goto LAB_02ab1144;
							item_00.x = -UVar31.x;
							item_00.y = -UVar31.y;
							uVar2 = __this_00._size;
							item_00.z = -UVar31.z;
							if (uVar2 < (uint)pUVar14.Length) {
								__this_00._size = uVar2 + 1;
								if ((uint)pUVar14.Length <= uVar2) goto LAB_02ab1418;
								pUVar14[(int)uVar2].x = item_00.x;
								pUVar14[(int)uVar2].y = item_00.y;
								pUVar14[(int)uVar2].z = item_00.z;
							}
							else {
								System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item_00, *(MethodInfo_35C4B08 **)(*(long *)(pMVar13 + 0x38) + 0x58));
							}
							if (p.uv == null) goto LAB_02ab1144;
							UVar33 = System_Collections_Generic_List<Vector2>.get_Item(p.uv,iVar20,null);
							pMVar13 = Method_System_Collections_Generic_List<Vector2>_Add__;
							pUVar15 = __this_01._items;
							__this_01._version = __this_01._version + 1;
							if (pUVar15 == null) goto LAB_02ab1144;
							uVar2 = __this_01._size;
							if (uVar2 < (uint)pUVar15.Length) {
								__this_01._size = uVar2 + 1;
								if ((uint)pUVar15.Length <= uVar2) goto LAB_02ab1418;
								pUVar15[(int)uVar2].x = UVar33.x;
								pUVar15[(int)uVar2].y = UVar33.y;
							}
							else {
								System_Collections_Generic_List<Vector2>.AddWithResize(__this_01,UVar33,*(MethodInfo_35C28CC **)(*(long *)(pMVar13 + 0x38) + 0x58));
							}
							pMVar13 = Method_System_Collections_Generic_List<Color32>_Add__;
							pUVar16 = __this_02._items;
							__this_02._version = __this_02._version + 1;
							if (pUVar16 == null) goto LAB_02ab1144;
							uVar2 = __this_02._size;
							if (uVar2 < (uint)pUVar16.Length) {
								__this_02._size = uVar2 + 1;
								if ((uint)pUVar16.Length <= uVar2) goto LAB_02ab1418;
								(&pUVar16[0].rgba)[(int)uVar2] = -1;
							}
							else {
								System_Collections_Generic_List<Color32>.AddWithResize(__this_02,(UnityEngine_Color32_o)0xffffffff, *(MethodInfo_34A4CD0 **)(*(long *)(pMVar13 + 0x38) + 0x58));
							}
							iVar20 = iVar20 + 1;
						} while (iVar1 != iVar20);
					}
				}
				__this_03 =  func_0x02615454(System_Collections_Generic_List<int>_TypeInfo);
				System_Collections_Generic_List<int>.ctor(__this_03,Method_System_Collections_Generic_List<int>__ctor__);
				if (p.tris != null) {
					System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_110, p.tris,null);
					auStack_f0._8_8_ = CONCAT44(auStack_110._12_4_,auStack_110._8_4_);
					auStack_f0._16_8_ = CONCAT44(fStack_fc,auStack_110._16_4_);
					auStack_110._8_4_ = 0.0;
					auStack_110._12_4_ = 0.0;
					auStack_f0._0_8_ = auStack_110._0_8_;
					auStack_110._16_4_ = auStack_110._16_4_ & 0xffffff00;
					auStack_110._0_8_ = auStack_f0;
					while (bVar5 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_f0, 0x0), uVar12 = auStack_f0._16_8_, bVar5) {
						if (2 < *(int *)(auStack_f0._16_8_ + 0x18)) {
							iVar20 = 2;
							do {
								iVar6 = System_Collections_Generic_List<int>.get_Item(uVar12,iVar20 + -2, 0x0);
								pMVar13 = Method_System_Collections_Generic_List<int>_Add__;
								if (__this_03 == null) {
		LAB_02ab1400:
									ThrowNullReferenceException();
								}
								pSVar17 = __this_03._items;
								__this_03._version = __this_03._version + 1;
								if (pSVar17 == null) goto LAB_02ab1400;
								uVar2 = __this_03._size;
								if (uVar2 < (uint)pSVar17.Length) {
									__this_03._size = uVar2 + 1;
									pSVar17[(int)uVar2] = iVar6 + iVar1;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_03,iVar6 + iVar1, *(MethodInfo_34DA930 **)(*(long *)(pMVar13 + 0x38) + 0x58));
								}
								iVar6 = System_Collections_Generic_List<int>.get_Item(uVar12,iVar20, 0x0);
								pMVar13 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar17 = __this_03._items;
								__this_03._version = __this_03._version + 1;
								uVar2 = __this_03._size;
								if (uVar2 < (uint)pSVar17.Length) {
									__this_03._size = uVar2 + 1;
									pSVar17[(int)uVar2] = iVar6 + iVar1;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_03,iVar6 + iVar1, *(MethodInfo_34DA930 **)(*(long *)(pMVar13 + 0x38) + 0x58));
								}
								iVar6 = System_Collections_Generic_List<int>.get_Item(uVar12,iVar20 + -1, 0x0);
								pMVar13 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar17 = __this_03._items;
								__this_03._version = __this_03._version + 1;
								uVar2 = __this_03._size;
								if (uVar2 < (uint)pSVar17.Length) {
									__this_03._size = uVar2 + 1;
									pSVar17[(int)uVar2] = iVar6 + iVar1;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_03,iVar6 + iVar1, *(MethodInfo_34DA930 **)(*(long *)(pMVar13 + 0x38) + 0x58));
								}
								iVar20 = iVar20 + 3;
							} while (iVar20 < *(int *)(uVar12 + 0x18));
						}
					}
					System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_110._0_8_, 0x0);
					if (auStack_110[0x10] != '\0') goto LAB_02ab142c;
					__this_04 = func_0x02615454(UnityEngine_Mesh_TypeInfo);
					UnityEngine_Mesh.ctor(__this_04);
					pSVar8 = System_Int32.ToString((int)&uStack_a4);
					pSVar8 = System_String.Concat("Gib",pSVar8);
					if ((__this_04 != null) && (UnityEngine_Object.set_name(__this_04,pSVar8), this != null)) {
						UnityEngine_Mesh.set_indexFormat(__this_04,(uint)(65000 < this._size));
						UnityEngine_Mesh.SetVertices(__this_04,this);
						UnityEngine_Mesh.SetNormals(__this_04,__this_00);
						UnityEngine_Mesh.SetUVs(__this_04,0,__this_01);
						UnityEngine_Mesh.SetColors(__this_04,__this_02);
						if (p.mats != null) {
							UnityEngine_Mesh.set_subMeshCount(__this_04,p.mats._size + 1);
							if (p.mats != null) {
								value =  func_0x02614ff8(UnityEngine_Material___TypeInfo,p.mats._size + 1);
								pSVar18 = p.mats;
								if (pSVar18 != null) {
									uVar19 = 0;
									lVar21 = 0x20;
									while ((long)uVar19 < (long)pSVar18._size) {
										if (p.tris == null) goto LAB_02ab1144;
										iVar1 = (int)uVar19;
										triangles =  System_Collections_Generic_List<__Canon>.get_Item(p.tris,iVar1, 0x0);
										UnityEngine_Mesh.SetTriangles(__this_04,triangles,iVar1);
										if ((p.mats == null) || (pUVar9 =  System_Collections_Generic_List<__Canon>.get_Item(p.mats,iVar1, 0x0), value == null)) goto LAB_02ab1144;
										if ((pUVar9 != null) && (lVar10 = func_0x0261508c(pUVar9,((value.obj).klass).element_class), lVar10 == 0)) goto LAB_02ab1420;
										if ((uint)value.Length <= uVar19) goto LAB_02ab1418;
										value[uVar19] = pUVar9;
										func_0x02614f88((long)value.m_Items + lVar21 + -0x20,pUVar9);
										pSVar18 = p.mats;
										uVar19 = uVar19 + 1;
										lVar21 = lVar21 + 8;
										if (pSVar18 == null) goto LAB_02ab1144;
									}
									UnityEngine_Mesh.SetTriangles(__this_04,__this_03,pSVar18._size);
									if (p.mats != null) {
										uVar2 = p.mats._size;
										method_00 = SunsetCourt_GunFx_TypeInfo;
										if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
											method_00 = func_0x02615088();
										}
										pUVar9 = SunsetCourt_GunFx.get_Flesh(method_00);
										if (value != null) {
											if ((pUVar9 != null) && (lVar21 = func_0x0261508c(pUVar9,((value.obj).klass).element_class), lVar21 == 0)) {
		LAB_02ab1420:
												uVar12 = func_0x0261549c();
												FUN_02615078(uVar12,0);
											}
											if ((uint)value.Length <= uVar2) goto LAB_02ab1418;
											value[(int)uVar2] = pUVar9;
											func_0x02614f88(value.m_Items + (int)uVar2,pUVar9);
											UnityEngine_Mesh.RecalculateBounds(__this_04);
											__this_05 =  func_0x02615454(UnityEngine_GameObject_TypeInfo);
											UnityEngine_GameObject.ctor(__this_05,"Gib");
											if (__this_05 != null) {
												pUVar11 = UnityEngine_GameObject.get_transform(__this_05);
												parent = SunsetCourt_GunFx.get_Root(pUVar11);
												if (pUVar11 != null) {
													UnityEngine_Transform.SetParent(pUVar11,parent,false);
													pUVar11 = UnityEngine_GameObject.get_transform(__this_05);
													if (pUVar11 != null) {
														value_00.z = fVar29;
														UnityEngine_Transform.set_position(pUVar11,value_00);
														__this_06 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_05,  Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
														if (__this_06 != null) {
															UnityEngine_MeshFilter.set_sharedMesh(__this_06,__this_04);
															__this_07 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_05, 

																										Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
															if (__this_07 != null) {
																UnityEngine_Renderer.set_sharedMaterials(__this_07,value);
																pMVar13 = 0x0;
																UnityEngine_Renderer.set_shadowCastingMode(__this_07,1);
																UnityEngine_Mesh.get_bounds(auStack_110, __this_04);
																uVar4 = auStack_110._16_4_;
																uVar3 = auStack_110._12_4_;
																UVar31.z = (float)auStack_110._8_4_;
																UVar31.x = (float)auStack_110._0_4_;
																UVar31.y = (float)auStack_110._4_4_;
																__this_08 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_05, 

																										Method_UnityEngine_GameObject_AddComponent<BoxCollider>__);
																if (__this_08 != null) {
																	UnityEngine_BoxCollider.set_center(__this_08,UVar31);
																	uVar12 = NEON_fmov(0x3f400000,4);
																	fVar23 = ((float)uVar3 + (float)uVar3) * (float)uVar12;
																	fVar24 = ((float)uVar4 + (float)uVar4) * (float)((ulong)uVar12 >> 0x20);
																	uVar19 = CONCAT44(fVar24,fVar23);
																	uVar12 = *(undefined8 *) &UnityEngine_Vector3_TypeInfo.interfaceOffsets.field_0xc;
																	fVar25 = (float)uVar12 * 0.05;
																	fVar27 = (float)((ulong)uVar12 >> 0x20) * 0.05;
																	fVar22 = (fStack_fc + fStack_fc) * 0.75;
																	fVar28 = *(float *)((long)&UnityEngine_Vector3_TypeInfo. interfaceOffsets[1].interfaceType + 4) * 0.05;
																	uVar19 = uVar19 ^ (uVar19 ^ CONCAT44(fVar27,fVar25)) & ~CONCAT44(-(uint)(fVar27 < fVar24), -(uint)(fVar25 < fVar23));
																	if (fVar22 <= fVar28) {
																		fVar22 = fVar28;
																	}
																	value_01.z = fVar22;
																	value_01.x = (float)(int)uVar19;
																	value_01.y = (float)(int)(uVar19 >> 0x20);
																	UnityEngine_BoxCollider.set_size(__this_08,value_01);
																	if (*(int *)&SunsetCourt_GunGibs_TypeInfo.field_0xdc == 0) {
																		func_0x02615088();
																	}
																	lVar21 = *(long *)&SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[3] .offset;
																	if (lVar21 != 0) {
																		if (uStack_a4 < *(uint *)(lVar21 + 0x18)) {
																			at.y = fVar26;
																			at.z = fVar29;
																			SunsetCourt_GunGibs.Throw(__this_05, *(float *)(lVar21 + (long)(int)uStack_a4 * 4 + 0x20), at,blast,1.0,__this_04,pMVar13);
																			return;
																		}
		LAB_02ab1418:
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
		LAB_02ab1144:
		ThrowNullReferenceException();
	}

	private static void Throw(GameObject go, float mass, Vector3 at, Vector3 blast, float bleed, Mesh owned)
	{
		UnityEngine_Rigidbody_o *this;
		UnityEngine_Component_o *__this_00;
		UnityEngine_Component_c *pUVar1;
		UnityEngine_Transform_o *__this_01;
		float fVar2;
		float fVar3;
		Il2CppClass *pIVar4;
		float fVar5;
		undefined8 uVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o value;

		if ((go != null) && (this =  UnityEngine_GameObject.AddComponent<__Canon>(go, Method_UnityEngine_GameObject_AddComponent<Rigidbody>__), this != null)) {
			UnityEngine_Rigidbody.set_mass(this,mass);
			UnityEngine_Rigidbody.set_linearDamping(this,0.15);
			UnityEngine_Rigidbody.set_angularDamping(this,0.4);
			UnityEngine_Rigidbody.set_interpolation(this,1);
			UnityEngine_Rigidbody.set_collisionDetectionMode(this,3);
			fVar7 = at.x - blast.x;
			fVar8 = at.y - blast.y;
			fVar3 = at.z - blast.z;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar5 = SQRT(fVar3 * fVar3 + fVar7 * fVar7 + fVar8 * fVar8);
			if (fVar5 <= 0.05) {
				UVar9 = UnityEngine_Random.get_onUnitSphere();
				fVar3 = UVar9.z;
				fVar8 = UVar9.y;
				fVar7 = UVar9.x;
			}
			else {
				fVar7 = fVar7 / fVar5;
				fVar3 = fVar3 / fVar5;
				fVar8 = fVar8 / fVar5;
			}
			UVar9 = UnityEngine_Random.get_insideUnitSphere();
			fVar7 = fVar7 + UVar9.x * 0.35;
			fVar8 = fVar8 + UVar9.y * 0.35;
			fVar3 = fVar3 + UVar9.z * 0.35;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar2 = SQRT(fVar3 * fVar3 + fVar7 * fVar7 + fVar8 * fVar8);
			if (fVar2 <= 1e-05) {
				pIVar4 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
				fVar3 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
			}
			else {
				pIVar4 = CONCAT44(fVar8 / fVar2,fVar7 / fVar2);
				fVar3 = fVar3 / fVar2;
			}
			fVar7 = 7.0;
			if (fVar5 / 3.0 <= 1.0) {
				fVar7 = (fVar5 / 3.0) * -13.0 + 20.0;
			}
			fVar5 = UnityEngine_Random.Range(0.7,1.15);
			fVar2 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType;
			uVar6 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
			fVar8 = 0.5;
			if (0.5 <= mass * 0.35) {
				fVar8 = mass * 0.35;
			}
			fVar7 = (fVar5 * fVar7) / SQRT(fVar8);
			fVar8 = UnityEngine_Random.Range(2.0,6.0);
			UVar9.x = SUB84(pIVar4,0) * fVar7 + (float)uVar6 * fVar8;
			UVar9.z = fVar3 * fVar7 + fVar2 * fVar8;
			UVar9.y = (float)((ulong)pIVar4 >> 0x20) * fVar7 + (float)((ulong)uVar6 >> 0x20) * fVar8;
			UnityEngine_Rigidbody.set_linearVelocity(this,UVar9);
			UVar9 = UnityEngine_Random.get_insideUnitSphere();
			fVar7 = UnityEngine_Random.Range(8.0,22.0);
			value.y = UVar9.y * fVar7;
			value.z = UVar9.z * fVar7;
			value.x = UVar9.x * fVar7;
			UnityEngine_Rigidbody.set_angularVelocity(this,value);
			__this_00 =  UnityEngine_GameObject.AddComponent<__Canon>(go, Method_UnityEngine_GameObject_AddComponent<GunGib>__);
			if (__this_00 != null) {
				fVar7 = UnityEngine_Time.get_time();
				*(float *)&__this_00[1].monitor = fVar7;
				*(float *)((long)&__this_00[1].monitor + 4) = bleed;
				__this_00[2].monitor = owned;
				func_0x02614f88(&__this_00[2].monitor,owned);
				pUVar1 =  UnityEngine_Component.GetComponent<__Canon>(__this_00,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
				__this_00[2].klass = pUVar1;
				func_0x02614f88();
				__this_01 = UnityEngine_Component.get_transform(__this_00);
				if (__this_01 != null) {
					UVar9 = UnityEngine_Transform.get_localScale(__this_01);
					*(float *)&__this_00[2].m_CachedPtr = UVar9.x;
					*(float *)((long)&__this_00[2].m_CachedPtr + 4) = UVar9.y;
					*(float *)&__this_00[3].klass = UVar9.z;
					return;
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	private static void Meat(Vector3 mid, Vector3 blast)
	{
		SunsetCourt_GunGibs_c *pSVar1;
		bool bVar2;
		UnityEngine_Mesh_o *pUVar3;
		UnityEngine_GameObject_o *pUVar4;
		SunsetCourt_GunFx_c *this;
		SunsetCourt_GunFx_c *method_00;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_MeshFilter_o *pUVar6;
		UnityEngine_Renderer_o *pUVar7;
		UnityEngine_Material_o *pUVar8;
		UnityEngine_SphereCollider_o *__this_00;
		UnityEngine_Transform_o *parent;
		UnityEngine_BoxCollider_o *__this_01;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar9;
		Il2CppClass *pIVar10;
		int iVar11;
		float fVar12;
		float fVar13;
		undefined8 uVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Quaternion_o UVar16;

		if (*(int *)&SunsetCourt_GunGibs_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar10 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[8].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(pIVar10,null);
		if (bVar2) {
			pIVar10 = SunsetCourt_GunGibs.Lumpy(1.0,7,method_01);
			pSVar1 = SunsetCourt_GunGibs_TypeInfo;
			SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[8].interfaceType = pIVar10;
			func_0x02614f88(pSVar1.interfaceOffsets + 8,pIVar10);
			pUVar3 = SunsetCourt_GunGibs.Lumpy(1.0,0xb,method_02);
			pSVar1 = SunsetCourt_GunGibs_TypeInfo;
			*(UnityEngine_Mesh_o **)&SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[8].offset = pUVar3;
			func_0x02614f88(&pSVar1.interfaceOffsets[8].offset,pUVar3);
		}
		bVar2 = false;
		iVar11 = 0x10;
		do {
			pUVar4 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar4,"Meat");
			if (pUVar4 == null) goto LAB_02aae30c;
			this = UnityEngine_GameObject.get_transform(pUVar4);
			method_00 = this;
			if (!bVar2) {
				method_00 = SunsetCourt_GunFx_TypeInfo;
				if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
					method_00 = func_0x02615088();
				}
				bVar2 = true;
			}
			pUVar5 = SunsetCourt_GunFx.get_Root(method_00);
			if (this == null) goto LAB_02aae30c;
			UnityEngine_Transform.SetParent(this,pUVar5,false);
			pUVar5 = UnityEngine_GameObject.get_transform(pUVar4);
			UVar15 = UnityEngine_Random.get_insideUnitSphere();
			if (pUVar5 == null) goto LAB_02aae30c;
			value.y = mid.y + UVar15.y * 0.35;
			value.z = mid.z + UVar15.z * 0.35;
			value.x = mid.x + UVar15.x * 0.35;
			UnityEngine_Transform.set_position(pUVar5,value);
			pUVar5 = UnityEngine_GameObject.get_transform(pUVar4);
			UVar16 = UnityEngine_Random.get_rotation();
			if (pUVar5 == null) goto LAB_02aae30c;
			UnityEngine_Transform.set_rotation(pUVar5,UVar16);
			UVar15.x = UnityEngine_Random.Range(0.03,0.08);
			pUVar5 = UnityEngine_GameObject.get_transform(pUVar4);
			fVar12 = UnityEngine_Random.Range(0.6,1.0);
			fVar13 = UnityEngine_Random.Range(0.7,1.3);
			if (pUVar5 == null) goto LAB_02aae30c;
			UVar15.z = UVar15.x * fVar13;
			UVar15.y = UVar15.x * fVar12;
			UnityEngine_Transform.set_localScale(pUVar5,UVar15);
			pUVar6 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar4, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
			if (pUVar6 == null) goto LAB_02aae30c;
			UnityEngine_MeshFilter.set_sharedMesh(pUVar6, SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[8].interfaceType);
			pUVar7 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar4, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
			pUVar8 = SunsetCourt_GunFx.get_Flesh(pUVar7);
			if (pUVar7 == null) goto LAB_02aae30c;
			pMVar9 = 0x0;
			UnityEngine_Renderer.set_sharedMaterial(pUVar7,pUVar8);
			__this_00 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar4, Method_UnityEngine_GameObject_AddComponent<SphereCollider>__);
			if (__this_00 == null) goto LAB_02aae30c;
			UnityEngine_SphereCollider.set_radius(__this_00,0.8);
			pUVar5 = UnityEngine_GameObject.get_transform(pUVar4);
			if (pUVar5 == null) goto LAB_02aae30c;
			UVar15 = UnityEngine_Transform.get_position(pUVar5);
			SunsetCourt_GunGibs.Throw(pUVar4,0.2,UVar15,blast,0.4,0x0,pMVar9);
			iVar11 = iVar11 + -1;
		} while (iVar11 != 0);
		iVar11 = 7;
		while( true ) {
			pUVar4 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar4,"Bone");
			if (pUVar4 == null) break;
			pUVar5 = UnityEngine_GameObject.get_transform(pUVar4);
			parent = SunsetCourt_GunFx.get_Root(pUVar5);
			if (pUVar5 == null) break;
			UnityEngine_Transform.SetParent(pUVar5,parent,false);
			pUVar5 = UnityEngine_GameObject.get_transform(pUVar4);
			UVar15 = UnityEngine_Random.get_insideUnitSphere();
			if (pUVar5 == null) break;
			value_00.y = mid.y + UVar15.y * 0.3;
			value_00.z = mid.z + UVar15.z * 0.3;
			value_00.x = mid.x + UVar15.x * 0.3;
			UnityEngine_Transform.set_position(pUVar5,value_00);
			pUVar5 = UnityEngine_GameObject.get_transform(pUVar4);
			UVar16 = UnityEngine_Random.get_rotation();
			if (pUVar5 == null) break;
			UnityEngine_Transform.set_rotation(pUVar5,UVar16);
			pUVar5 = UnityEngine_GameObject.get_transform(pUVar4);
			fVar12 = UnityEngine_Random.Range(0.04,0.1);
			if (pUVar5 == null) break;
			value_01.z = fVar12;
			value_01.x = 0.012;
			value_01.y = 0.012;
			UnityEngine_Transform.set_localScale(pUVar5,value_01);
			pUVar6 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar4, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
			if (pUVar6 == null) break;
			UnityEngine_MeshFilter.set_sharedMesh(pUVar6,*(UnityEngine_Mesh_o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[8].offset);
			pUVar7 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar4, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
			pUVar8 = SunsetCourt_GunFx.get_Bone(pUVar7);
			if (pUVar7 == null) break;
			pMVar9 = 0x0;
			UnityEngine_Renderer.set_sharedMaterial(pUVar7,pUVar8);
			__this_01 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar4, Method_UnityEngine_GameObject_AddComponent<BoxCollider>__);
			if (__this_01 == null) break;
			uVar14 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets.field_0xc;
			value_02.x = (float)uVar14 * 1.4;
			value_02.z = *(float *)((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].interfaceType + 4) * 1.4;
			value_02.y = (float)((ulong)uVar14 >> 0x20) * 1.4;
			UnityEngine_BoxCollider.set_size(__this_01,value_02);
			pUVar5 = UnityEngine_GameObject.get_transform(pUVar4);
			if (pUVar5 == null) break;
			UVar15 = UnityEngine_Transform.get_position(pUVar5);
			SunsetCourt_GunGibs.Throw(pUVar4,0.1,UVar15,blast,0.15,0x0,pMVar9);
			iVar11 = iVar11 + -1;
			if (iVar11 == 0) {
				return;
			}
		}
		LAB_02aae30c:
		ThrowNullReferenceException();
	}

	private static Mesh Lumpy(float r, int seed)
	{
		int iVar1;
		int iVar2;
		uint uVar3;
		bool bVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Object_o *this;
		System_Collections_Generic_List_Vector3__o *__this_00;
		System_Collections_Generic_List_int__o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar7;
		UnityEngine_Vector3_array *pUVar8;
		System_Int32_array *pSVar9;
		int iVar10;
		int iVar11;
		int iVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector3_o UVar18;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;
		float fStack_a4;

		this = func_0x02615454(UnityEngine_Mesh_TypeInfo,method);
		UnityEngine_Mesh.ctor(this);
		if (this != null) {
			UnityEngine_Object.set_name(this,"Lump");
			__this_00 =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo);
			System_Collections_Generic_List<Vector3>.ctor(__this_00, Method_System_Collections_Generic_List<Vector3>__ctor__);
			__this_01 =  func_0x02615454(System_Collections_Generic_List<int>_TypeInfo);
			System_Collections_Generic_List<int>.ctor(__this_01,Method_System_Collections_Generic_List<int>__ctor__);
			iVar10 = 0;
			bVar4 = false;
			do {
				func_0x05c33a10(((float)iVar10 / 7.0) * 3.1415927,&fStack_a4,&fStack_a8);
				fVar6 = fStack_a4;
				fVar5 = fStack_a8;
				iVar12 = 0;
				fVar17 = fStack_a8 * 1.3;
				fVar16 = fStack_a8 * r;
				while( true ) {
					fVar13 = ((float)iVar12 / 10.0) * 3.1415927;
					func_0x05c33a10(fVar13 + fVar13,&fStack_ac,&fStack_b0);
					fVar15 = fStack_ac;
					fVar13 = fStack_b0;
					pMVar7 = extraout_x1_00;
					if (!bVar4) {
						if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
							pMVar7 = extraout_x1_01;
						}
						bVar4 = true;
					}
					fVar13 = fVar6 * fVar13;
					fVar15 = fVar6 * fVar15;
					fVar14 = SunsetCourt_GunFx.Noise(fVar17 + fVar13 * 2.2 + 5.0,(fVar15 * 2.2 - fVar5) + 3.0,seed,pMVar7);
					pMVar7 = Method_System_Collections_Generic_List<Vector3>_Add__;
					if (iVar12 == 10) break;
					if (__this_00 == null) goto LAB_02ab1ed8;
					pUVar8 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pUVar8 == null) goto LAB_02ab1ed8;
					uVar3 = __this_00._size;
					fVar14 = fVar14 * 0.5 + 0.7;
					UVar18.x = fVar13 * r * fVar14;
					UVar18.y = fVar16 * fVar14;
					UVar18.z = fVar15 * r * fVar14;
					if (uVar3 < (uint)pUVar8.Length) {
						__this_00._size = uVar3 + 1;
						if ((uint)pUVar8.Length <= uVar3) goto LAB_02ab1edc;
						pUVar8[(int)uVar3].x = UVar18.x;
						pUVar8[(int)uVar3].y = UVar18.y;
						pUVar8[(int)uVar3].z = UVar18.z;
					}
					else {
						System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,UVar18,*(MethodInfo_35C4B08 **)(*(long *)(pMVar7 + 0x38) + 0x58));
					}
					iVar12 = iVar12 + 1;
				}
				if (__this_00 == null) goto LAB_02ab1ed8;
				UVar18 = System_Collections_Generic_List<Vector3>.get_Item(__this_00,iVar10 * 0xb,null);
				pMVar7 = Method_System_Collections_Generic_List<Vector3>_Add__;
				pUVar8 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pUVar8 == null) goto LAB_02ab1ed8;
				uVar3 = __this_00._size;
				if (uVar3 < (uint)pUVar8.Length) {
					__this_00._size = uVar3 + 1;
					if ((uint)pUVar8.Length <= uVar3) {
		LAB_02ab1edc:
						ThrowIndexOutOfRangeException();
					}
					pUVar8[(int)uVar3].x = UVar18.x;
					pUVar8[(int)uVar3].y = UVar18.y;
					pUVar8[(int)uVar3].z = UVar18.z;
				}
				else {
					System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,UVar18,*(MethodInfo_35C4B08 **)(*(long *)(pMVar7 + 0x38) + 0x58));
				}
				iVar10 = iVar10 + 1;
			} while (iVar10 != 8);
			if (__this_01 != null) {
				iVar12 = 0;
				iVar10 = 0;
				do {
					iVar11 = 0;
					do {
						pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar9 = __this_01._items;
						__this_01._version = __this_01._version + 1;
						if (pSVar9 == null) goto LAB_02ab1ed8;
						uVar3 = __this_01._size;
						iVar2 = iVar12 + iVar11;
						if (uVar3 < (uint)pSVar9.Length) {
							__this_01._size = uVar3 + 1;
							if ((uint)pSVar9.Length <= uVar3) goto LAB_02ab1edc;
							pSVar9[(int)uVar3] = iVar2;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar2,*(MethodInfo_34DA930 **)(*(long *)(pMVar7 + 0x38) + 0x58));
						}
						pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar9 = __this_01._items;
						__this_01._version = __this_01._version + 1;
						if (pSVar9 == null) goto LAB_02ab1ed8;
						uVar3 = __this_01._size;
						iVar1 = iVar12 + iVar11 + 1;
						if (uVar3 < (uint)pSVar9.Length) {
							__this_01._size = uVar3 + 1;
							if ((uint)pSVar9.Length <= uVar3) goto LAB_02ab1edc;
							pSVar9[(int)uVar3] = iVar1;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar1,*(MethodInfo_34DA930 **)(*(long *)(pMVar7 + 0x38) + 0x58));
						}
						pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar9 = __this_01._items;
						__this_01._version = __this_01._version + 1;
						if (pSVar9 == null) goto LAB_02ab1ed8;
						uVar3 = __this_01._size;
						iVar2 = iVar2 + 0xb;
						if (uVar3 < (uint)pSVar9.Length) {
							__this_01._size = uVar3 + 1;
							if ((uint)pSVar9.Length <= uVar3) goto LAB_02ab1edc;
							pSVar9[(int)uVar3] = iVar2;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar2,*(MethodInfo_34DA930 **)(*(long *)(pMVar7 + 0x38) + 0x58));
						}
						pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar9 = __this_01._items;
						__this_01._version = __this_01._version + 1;
						if (pSVar9 == null) goto LAB_02ab1ed8;
						uVar3 = __this_01._size;
						if (uVar3 < (uint)pSVar9.Length) {
							__this_01._size = uVar3 + 1;
							if ((uint)pSVar9.Length <= uVar3) goto LAB_02ab1edc;
							pSVar9[(int)uVar3] = iVar1;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar1,*(MethodInfo_34DA930 **)(*(long *)(pMVar7 + 0x38) + 0x58));
						}
						pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar9 = __this_01._items;
						__this_01._version = __this_01._version + 1;
						if (pSVar9 == null) goto LAB_02ab1ed8;
						uVar3 = __this_01._size;
						iVar1 = iVar12 + iVar11 + 0xc;
						if (uVar3 < (uint)pSVar9.Length) {
							__this_01._size = uVar3 + 1;
							if ((uint)pSVar9.Length <= uVar3) goto LAB_02ab1edc;
							pSVar9[(int)uVar3] = iVar1;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar1,*(MethodInfo_34DA930 **)(*(long *)(pMVar7 + 0x38) + 0x58));
						}
						pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar9 = __this_01._items;
						__this_01._version = __this_01._version + 1;
						if (pSVar9 == null) goto LAB_02ab1ed8;
						uVar3 = __this_01._size;
						if (uVar3 < (uint)pSVar9.Length) {
							__this_01._size = uVar3 + 1;
							if ((uint)pSVar9.Length <= uVar3) goto LAB_02ab1edc;
							pSVar9[(int)uVar3] = iVar2;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar2,*(MethodInfo_34DA930 **)(*(long *)(pMVar7 + 0x38) + 0x58));
						}
						iVar11 = iVar11 + 1;
					} while (iVar11 != 10);
					iVar10 = iVar10 + 1;
					iVar12 = iVar12 + 0xb;
					if (iVar10 == 7) {
						UnityEngine_Mesh.SetVertices(this,__this_00);
						UnityEngine_Mesh.SetTriangles(this,__this_01,0);
						UnityEngine_Mesh.RecalculateNormals(this);
						UnityEngine_Mesh.RecalculateBounds(this);
						return this;
					}
				} while( true );
			}
		}
		LAB_02ab1ed8:
		ThrowNullReferenceException();
	}

	private static void BloodEverywhere(Vector3 feet, Vector3 mid, float s)
	{
		UnityEngine_Vector3_o at;
		SunsetCourt_GunGibs_c *pSVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_LayerMask_o value;
		SunsetCourt_GunFx_c *method_00;
		UnityEngine_Texture_o *pUVar4;
		UnityEngine_Material_o *pUVar5;
		System___Canon_o *this;
		MethodInfo *method_01;
		UnityEngine_ParticleSystem_o *pUVar6;
		UnityEngine_Keyframe_array *keys;
		UnityEngine_AnimationCurve_o *__this_00;
		UnityEngine_Gradient_o *__this_01;
		UnityEngine_GradientColorKey_array *colorKeys;
		UnityEngine_GradientAlphaKey_array *alphaKeys;
		ulong uVar7;
		MethodInfo *method_02;
		MethodInfo *extraout_x0;
		SunsetCourt_GunBlood_c *extraout_x0_00;
		SunsetCourt_GunBlood_c *method_03;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_04;
		MethodInfo *in_x4;
		MethodInfo *pMVar8;
		MethodInfo *in_x5;
		Il2CppRuntimeInterfaceOffsetPair *pIVar9;
		Il2CppClass *pIVar10;
		int iVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o from;
		UnityEngine_Vector3_o at_00;
		UnityEngine_Vector3_o normal;
		UnityEngine_Vector3_o normal_00;
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		UnityEngine_Quaternion_o UVar19;
		undefined1 auStack_4c0 [288];
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_3a0;
		undefined1 auStack_360 [16];
		UnityEngine_Gradient_o *pUStack_350;
		UnityEngine_Color_o UStack_348;
		UnityEngine_Color_o UStack_338;
		UnityEngine_GradientAlphaKey_o UStack_328;
		UnityEngine_GradientAlphaKey_o UStack_320;
		UnityEngine_GradientAlphaKey_o UStack_318;
		UnityEngine_GradientColorKey_o UStack_310;
		UnityEngine_GradientColorKey_o UStack_2f8;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_2e0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_2c0;
		UnityEngine_Keyframe_o UStack_2a0;
		UnityEngine_Keyframe_o UStack_280;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_260;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_240;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_220;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_200;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_1e0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_1c0;
		UnityEngine_RaycastHit_o UStack_1a0;
		UnityEngine_RaycastHit_o UStack_170;
		undefined1 auStack_138 [144];
		UnityEngine_ParticleSystem_ColorOverLifetimeModule_o UStack_a8;
		UnityEngine_ParticleSystem_SizeOverLifetimeModule_o UStack_a0;
		UnityEngine_ParticleSystem_CollisionModule_o UStack_98;

		UStack_98.m_ParticleSystem = 0x0;
		UStack_a0.m_ParticleSystem = 0x0;
		UStack_a8.m_ParticleSystem = 0x0;
		func_0x05c33a50(auStack_138,0,0x90);
		UStack_1a0.m_Point.z = 0.0;
		UStack_1a0.m_Normal.x = 0.0;
		UStack_1a0.m_Point.x = 0.0;
		UStack_1a0.m_Point.y = 0.0;
		UStack_1a0.m_FaceID = 0;
		UStack_1a0.m_Distance = 0.0;
		UStack_1a0.m_Normal.y = 0.0;
		UStack_1a0.m_Normal.z = 0.0;
		UStack_1a0.m_Collider.m_rawData = 0;
		UStack_1a0.m_UV.x = 0.0;
		UStack_1a0.m_UV.y = 0.0;
		UStack_170.m_Point.z = 0.0;
		UStack_170.m_Normal.x = 0.0;
		UStack_170.m_Point.x = 0.0;
		UStack_170.m_Point.y = 0.0;
		UStack_170.m_FaceID = 0;
		UStack_170.m_Distance = 0.0;
		UStack_170.m_Normal.y = 0.0;
		UStack_170.m_Normal.z = 0.0;
		UStack_170.m_Collider.m_rawData = 0;
		UStack_170.m_UV.x = 0.0;
		UStack_170.m_UV.y = 0.0;
		if (*(int *)&SunsetCourt_GunGibs_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar10 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[9].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(pIVar10,null);
		if (bVar2) {
			method_00 = SunsetCourt_GunFx_TypeInfo;
			if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			pUVar4 = SunsetCourt_GunFx.get_Drop(method_00);
			pUVar5 = SunsetCourt_GunFx.Mat(pUVar4,false,true,0xbba,in_x4);
			pMVar8 = 0x0;
			pIVar10 =  SunsetCourt_GunPS.Make("GibSpray",pUVar5,700,1.0,1,0x0,in_x5);
			pSVar1 = SunsetCourt_GunGibs_TypeInfo;
			SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[9].interfaceType = pIVar10;
			func_0x02614f88(pSVar1.interfaceOffsets + 9,pIVar10);
			pIVar10 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[9].interfaceType;
			if ((pIVar10 == null) || (this = UnityEngine_Component.GetComponent<__Canon>(pIVar10,  Method_UnityEngine_Component_GetComponent<ParticleSystemRenderer>__), this == null)) goto LAB_02aaf110;
			UnityEngine_ParticleSystemRenderer.set_lengthScale(this,2.0);
			UnityEngine_ParticleSystemRenderer.set_velocityScale(this,0.04);
			pIVar10 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[9].interfaceType;
			if (pIVar10 == null) goto LAB_02aaf110;
			UStack_98 = UnityEngine_ParticleSystem.get_collision(pIVar10);
			UnityEngine_ParticleSystem_CollisionModule.set_enabled(&UStack_98,true);
			UnityEngine_ParticleSystem_CollisionModule.set_type(&UStack_98,1);
			UnityEngine_ParticleSystem_CollisionModule.set_mode(&UStack_98,0);
			UnityEngine_ParticleSystem_CollisionModule.set_quality(&UStack_98,1);
			UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_1c0,0.0);
			UStack_1e0.m_CurveMin = UStack_1c0.m_CurveMin;
			UStack_1e0.m_Mode = UStack_1c0.m_Mode;
			UStack_1e0.m_CurveMultiplier = UStack_1c0.m_CurveMultiplier;
			UStack_1e0.m_ConstantMin = UStack_1c0.m_ConstantMin;
			UStack_1e0.m_ConstantMax = UStack_1c0.m_ConstantMax;
			UStack_1e0.m_CurveMax = UStack_1c0.m_CurveMax;
			UnityEngine_ParticleSystem_CollisionModule.set_bounce(&UStack_98,&UStack_1e0);
			UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_200,1.0);
			UStack_220.m_CurveMin = UStack_200.m_CurveMin;
			UStack_220.m_Mode = UStack_200.m_Mode;
			UStack_220.m_CurveMultiplier = UStack_200.m_CurveMultiplier;
			UStack_220.m_ConstantMin = UStack_200.m_ConstantMin;
			UStack_220.m_ConstantMax = UStack_200.m_ConstantMax;
			UStack_220.m_CurveMax = UStack_200.m_CurveMax;
			UnityEngine_ParticleSystem_CollisionModule.set_lifetimeLoss(&UStack_98,&UStack_220);
			UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_240,1.0);
			UStack_260.m_CurveMin = UStack_240.m_CurveMin;
			UStack_260.m_Mode = UStack_240.m_Mode;
			UStack_260.m_CurveMultiplier = UStack_240.m_CurveMultiplier;
			UStack_260.m_ConstantMin = UStack_240.m_ConstantMin;
			UStack_260.m_ConstantMax = UStack_240.m_ConstantMax;
			UStack_260.m_CurveMax = UStack_240.m_CurveMax;
			UnityEngine_ParticleSystem_CollisionModule.set_dampen(&UStack_98,&UStack_260);
			value = UnityEngine_LayerMask.op_Implicit(-5);
			UnityEngine_ParticleSystem_CollisionModule.set_collidesWith(&UStack_98,value);
			pUVar4 = SunsetCourt_GunFx.get_Mist(method_01);
			pUVar5 = SunsetCourt_GunFx.Mat(pUVar4,false,true,0xbbb,pMVar8);
			pUVar6 = SunsetCourt_GunPS.Make("GibMist",pUVar5,0x3c,0.05,0,0x0, in_x5);
			pSVar1 = SunsetCourt_GunGibs_TypeInfo;
			*(UnityEngine_ParticleSystem_o **)&SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[9].offset = pUVar6;
			func_0x02614f88(&pSVar1.interfaceOffsets[9].offset,pUVar6);
			pUVar6 = *(UnityEngine_ParticleSystem_o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[9].offset;
			if (pUVar6 == null) goto LAB_02aaf110;
			UStack_a0 = UnityEngine_ParticleSystem.get_sizeOverLifetime(pUVar6);
			UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_enabled(&UStack_a0,true);
			keys = func_0x02614ff8(UnityEngine_Keyframe___TypeInfo,2);
			UStack_280.m_InTangent = 0.0;
			UStack_280.m_OutTangent = 0.0;
			UStack_280.m_Time = 0.0;
			UStack_280.m_Value = 0.0;
			UStack_280.m_OutWeight = 0.0;
			UStack_280.m_WeightedMode = 0;
			UStack_280.m_InWeight = 0.0;
			UnityEngine_Keyframe.ctor(&UStack_280,0.0,0.5);
			if (keys == null) goto LAB_02aaf110;
			if (*(int *)(keys + 0x18) == 0) {
		LAB_02aaf114:
				ThrowIndexOutOfRangeException();
			}
			*(float *)(keys + 0x38) = UStack_280.m_OutWeight;
			*(undefined8 *)(keys + 0x28) = UStack_280._8_8_;
			*(undefined8 *)(keys + 0x20) = UStack_280._0_8_;
			*(undefined8 *)(keys + 0x30) = UStack_280._16_8_;
			UStack_2a0.m_InTangent = 0.0;
			UStack_2a0.m_OutTangent = 0.0;
			UStack_2a0.m_Time = 0.0;
			UStack_2a0.m_Value = 0.0;
			UStack_2a0.m_OutWeight = 0.0;
			UStack_2a0.m_WeightedMode = 0;
			UStack_2a0.m_InWeight = 0.0;
			UnityEngine_Keyframe.ctor(&UStack_2a0,1.0,1.8);
			if ((*(uint *)(keys + 0x18) & 0xfffffffe) == 0) goto LAB_02aaf114;
			*(float *)(keys + 0x54) = UStack_2a0.m_OutWeight;
			*(undefined8 *)(keys + 0x4c) = UStack_2a0._16_8_;
			*(undefined8 *)(keys + 0x44) = UStack_2a0._8_8_;
			*(undefined8 *)(keys + 0x3c) = UStack_2a0._0_8_;
			__this_00 = func_0x02615454(UnityEngine_AnimationCurve_TypeInfo);
			UnityEngine_AnimationCurve.ctor(__this_00,keys);
			UStack_2c0.m_CurveMin = 0x0;
			UStack_2c0.m_Mode = 0;
			UStack_2c0.m_CurveMultiplier = 0.0;
			UStack_2c0.m_ConstantMin = 0.0;
			UStack_2c0.m_ConstantMax = 0.0;
			UStack_2c0.m_CurveMax = 0x0;
			UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_2c0,1.0,__this_00);
			UStack_2e0.m_CurveMin = UStack_2c0.m_CurveMin;
			UStack_2e0.m_Mode = UStack_2c0.m_Mode;
			UStack_2e0.m_CurveMultiplier = UStack_2c0.m_CurveMultiplier;
			UStack_2e0.m_ConstantMin = UStack_2c0.m_ConstantMin;
			UStack_2e0.m_ConstantMax = UStack_2c0.m_ConstantMax;
			UStack_2e0.m_CurveMax = UStack_2c0.m_CurveMax;
			UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_size(&UStack_a0,&UStack_2e0);
			pUVar6 = *(UnityEngine_ParticleSystem_o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[9].offset;
			if (pUVar6 == null) goto LAB_02aaf110;
			UStack_a8 = UnityEngine_ParticleSystem.get_colorOverLifetime(pUVar6);
			UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_enabled(&UStack_a8,true);
			__this_01 = func_0x02615454(UnityEngine_Gradient_TypeInfo);
			UnityEngine_Gradient.ctor(__this_01);
			colorKeys =  func_0x02614ff8(UnityEngine_GradientColorKey___TypeInfo,2);
			UStack_2f8.color.b = 0.0;
			UStack_2f8.color.a = 0.0;
			UStack_2f8.color.r = 0.0;
			UStack_2f8.color.g = 0.0;
			UStack_2f8.time = 0.0;
			col.b = 1.0;
			col.a = 1.0;
			col.r = 1.0;
			col.g = 1.0;
			UnityEngine_GradientColorKey.ctor(&UStack_2f8,col,0.0);
			if (colorKeys == null) goto LAB_02aaf110;
			if (*(int *)(colorKeys + 0x18) == 0) goto LAB_02aaf114;
			*(undefined8 *)(colorKeys + 0x28) = UStack_2f8.color._8_8_;
			*(undefined8 *)(colorKeys + 0x20) = UStack_2f8.color._0_8_;
			*(float *)(colorKeys + 0x30) = UStack_2f8.time;
			UStack_310.color.b = 0.0;
			UStack_310.color.a = 0.0;
			UStack_310.color.r = 0.0;
			UStack_310.color.g = 0.0;
			UStack_310.time = 0.0;
			col_00.b = 1.0;
			col_00.a = 1.0;
			col_00.r = 1.0;
			col_00.g = 1.0;
			UnityEngine_GradientColorKey.ctor(&UStack_310,col_00,1.0);
			if ((*(uint *)(colorKeys + 0x18) & 0xfffffffe) == 0) goto LAB_02aaf114;
			*(float *)(colorKeys + 0x44) = UStack_310.time;
			*(undefined8 *)(colorKeys + 0x3c) = UStack_310.color._8_8_;
			*(undefined8 *)(colorKeys + 0x34) = UStack_310.color._0_8_;
			alphaKeys =  func_0x02614ff8(UnityEngine_GradientAlphaKey___TypeInfo,3);
			UStack_318.alpha = 0.0;
			UStack_318.time = 0.0;
			UnityEngine_GradientAlphaKey.ctor(&UStack_318,1.0,0.0);
			if (alphaKeys == null) goto LAB_02aaf110;
			if (*(int *)(alphaKeys + 0x18) == 0) goto LAB_02aaf114;
			*(alphaKeys + 0x20) = UStack_318;
			UStack_320.alpha = 0.0;
			UStack_320.time = 0.0;
			UnityEngine_GradientAlphaKey.ctor(&UStack_320,0.6,0.4);
			if ((*(uint *)(alphaKeys + 0x18) & 0xfffffffe) == 0) goto LAB_02aaf114;
			*(alphaKeys + 0x28) = UStack_320;
			UStack_328.alpha = 0.0;
			UStack_328.time = 0.0;
			UnityEngine_GradientAlphaKey.ctor(&UStack_328,0.0,1.0);
			if (*(uint *)(alphaKeys + 0x18) < 3) goto LAB_02aaf114;
			*(alphaKeys + 0x30) = UStack_328;
			if (__this_01 == null) goto LAB_02aaf110;
			UnityEngine_Gradient.SetKeys(__this_01,colorKeys,alphaKeys);
			UnityEngine_ParticleSystem_MinMaxGradient.op_Implicit(auStack_360,__this_01);
			UStack_3a0._0_8_ = auStack_360._0_8_;
			UStack_3a0.m_ColorMin.r = UStack_348.r;
			UStack_3a0.m_ColorMin.g = UStack_348.g;
			UStack_3a0.m_GradientMax = pUStack_350;
			UStack_3a0.m_ColorMax.r = UStack_338.r;
			UStack_3a0.m_ColorMax.g = UStack_338.g;
			UStack_3a0.m_ColorMin.b = UStack_348.b;
			UStack_3a0.m_ColorMin.a = UStack_348.a;
			UStack_3a0.m_ColorMax.b = UStack_338.b;
			UStack_3a0.m_ColorMax.a = UStack_338.a;
			UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_color(&UStack_a8,&UStack_3a0);
		}
		iVar11 = 0x140;
		do {
			func_0x05c33a50(auStack_138,0,0x90);
			UVar17 = UnityEngine_Random.get_insideUnitSphere();
			UVar18.x = mid.x + UVar17.x * 0.3 * s;
			UVar18.y = mid.y + UVar17.y * 0.3 * s;
			UVar18.z = mid.z + UVar17.z * 0.3 * s;
			UnityEngine_ParticleSystem_EmitParams.set_position(auStack_138,UVar18);
			UVar17 = UnityEngine_Random.get_onUnitSphere();
			fVar12 = UnityEngine_Random.Range(2.0,13.0);
			pIVar9 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			fVar14 = (float)pIVar9[1].offset;
			fVar16 = *(float *)&pIVar9[1].field_0xc;
			fVar15 = *(float *)&pIVar9[2].interfaceType;
			fVar13 = UnityEngine_Random.Range(1.0,4.0);
			value_00.x = UVar17.x * fVar12 + fVar14 * fVar13;
			value_00.y = UVar17.y * fVar12 + fVar16 * fVar13;
			value_00.z = UVar17.z * fVar12 + fVar15 * fVar13;
			UnityEngine_ParticleSystem_EmitParams.set_velocity(auStack_138,value_00);
			fVar12 = UnityEngine_Random.Range(0.008,0.03);
			UnityEngine_ParticleSystem_EmitParams.set_startSize(auStack_138,fVar12);
			fVar12 = UnityEngine_Random.Range(0.8,2.0);
			UnityEngine_ParticleSystem_EmitParams.set_startLifetime(auStack_138,fVar12);
			fVar13 = UnityEngine_Random.get_value();
			fVar12 = 0.0;
			if ((0.0 <= fVar13) && (fVar12 = fVar13, 1.0 < fVar13)) {
				fVar12 = 1.0;
			}
			uVar7 = func_0x02793148(fVar12 * -0.23999998 + 0.52,fVar12 * -0.01 + 0.02,fVar12 * -0.015 + 0.03,fVar12 * 0.0 + 1.0,0);
			UnityEngine_ParticleSystem_EmitParams.set_startColor(auStack_138, (UnityEngine_Color32_o)(uVar7 & 0xffffffff));
			pIVar10 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[9].interfaceType;
			if (pIVar10 == null) goto LAB_02aaf110;
			func_0x05c33a00(auStack_4c0 + 0x90,auStack_138,0x90);
			UnityEngine_ParticleSystem.Emit(pIVar10, (auStack_4c0 + 0x90),1);
			iVar11 = iVar11 + -1;
		} while (iVar11 != 0);
		iVar11 = 0x14;
		while( true ) {
			func_0x05c33a50(auStack_138,0,0x90);
			UVar17 = UnityEngine_Random.get_insideUnitSphere();
			value_01.x = mid.x + UVar17.x * 0.5 * s;
			value_01.y = mid.y + UVar17.y * 0.5 * s;
			value_01.z = mid.z + UVar17.z * 0.5 * s;
			UnityEngine_ParticleSystem_EmitParams.set_position(auStack_138,value_01);
			UVar17 = UnityEngine_Random.get_insideUnitSphere();
			value_02.x = UVar17.x * 1.4;
			value_02.y = UVar17.y * 1.4;
			value_02.z = UVar17.z * 1.4;
			UnityEngine_ParticleSystem_EmitParams.set_velocity(auStack_138,value_02);
			fVar12 = UnityEngine_Random.Range(0.5,1.3);
			UnityEngine_ParticleSystem_EmitParams.set_startSize(auStack_138,fVar12 * s);
			fVar12 = UnityEngine_Random.Range(1.0,2.4);
			UnityEngine_ParticleSystem_EmitParams.set_startLifetime(auStack_138,fVar12);
			fVar12 = UnityEngine_Random.Range(0.35,0.6);
			uVar7 = func_0x02793148(0x3f000000,0x3cf5c28f,0x3d23d70a,fVar12,0);
			UnityEngine_ParticleSystem_EmitParams.set_startColor(auStack_138, (UnityEngine_Color32_o)(uVar7 & 0xffffffff));
			fVar12 = UnityEngine_Random.Range(0.0,360.0);
			UnityEngine_ParticleSystem_EmitParams.set_rotation(auStack_138,fVar12);
			pUVar6 = *(UnityEngine_ParticleSystem_o **) &SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[9].offset;
			if (pUVar6 == null) break;
			func_0x05c33a00(auStack_4c0,auStack_138,0x90);
			UnityEngine_ParticleSystem.Emit(pUVar6,auStack_4c0,1);
			iVar11 = iVar11 + -1;
			if (iVar11 == 0) {
				bVar2 = false;
				iVar11 = 0x10;
				do {
					fVar12 = UnityEngine_Random.get_value();
					fVar12 = (float)func_0x05c33a90(fVar12,0x3f333333);
					fVar13 = UnityEngine_Random.Range(0.0,360.0);
					auStack_360._8_4_ = 0.0;
					auStack_360._0_8_ = (ulong)(uint)(fVar13 * 0.017453292) << 0x20;
					UVar19 = UnityEngine_Quaternion.Internal_FromEulerRad(auStack_360);
					UVar18 = UnityEngine_Quaternion.op_Multiply(UVar19,* &UnityEngine_Vector3_TypeInfo.interfaceOffsets[4].offset);
					pIVar9 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
					fVar15 = (float)pIVar9[1].offset;
					fVar13 = *(float *)&pIVar9[1].field_0xc;
					fVar14 = *(float *)&pIVar9[2].interfaceType;
					UVar17 = *((long)&pIVar9[2].interfaceType + 4);
					pMVar8 = extraout_x1;
					if (!bVar2) {
						if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
							pMVar8 = extraout_x1_00;
						}
						bVar2 = true;
					}
					fVar12 = fVar12 * 3.4;
					from.x = feet.x + fVar12 * UVar18.x + fVar15 * 1.2;
					from.y = feet.y + fVar12 * UVar18.y + fVar13 * 1.2;
					from.z = feet.z + fVar12 * UVar18.z + fVar14 * 1.2;
					bVar3 = SunsetCourt_GunBlood.World(from,UVar17,3.0,&UStack_170,pMVar8);
					fVar13 = UStack_170.m_Normal.x;
					pMVar8 = (ulong)bVar3;
					if ((bVar3) && (fVar14 = UStack_170.m_Normal.y, 0.5 < UStack_170.m_Normal.y)) {
						fVar12 = fVar12 / 3.4;
						fVar15 = 0.0;
						if ((0.0 <= fVar12) && (fVar15 = fVar12, 1.0 < fVar12)) {
							fVar15 = 1.0;
						}
						fVar12 = UStack_170.m_Normal.z;
						UVar17.z = UStack_170.m_Point.z;
						UVar17.x = UStack_170.m_Point.x;
						UVar17.y = UStack_170.m_Point.y;
						fVar16 = UnityEngine_Random.Range(0.8,1.2);
						normal.y = fVar14;
						normal.x = fVar13;
						normal.z = fVar12;
						SunsetCourt_GunBlood.Splat(UVar17,normal,fVar16 * (fVar15 * -1.05 + 1.4),0.12,method_02);
						pMVar8 = extraout_x0;
					}
					iVar11 = iVar11 + -1;
				} while (iVar11 != 0);
				pIVar9 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				at_00.z = feet.z + *(float *)&pIVar9[2].interfaceType * 0.5;
				at_00.x = feet.x + (float)pIVar9[1].offset * 0.5;
				at_00.y = feet.y + *(float *)&pIVar9[1].field_0xc * 0.5;
				SunsetCourt_GunBlood.PoolUnder(at_00,0.7,2.5,pMVar8);
				iVar11 = 0xc;
				do {
					fVar12 = UnityEngine_Random.Range(-25.0,20.0);
					fVar13 = UnityEngine_Random.Range(0.0,360.0);
					auStack_360._8_4_ = 0.0;
					auStack_360._0_8_ = CONCAT44(fVar13 * 0.017453292,fVar12 * 0.017453292);
					UVar19 = UnityEngine_Quaternion.Internal_FromEulerRad(auStack_360);
					UVar17 = UnityEngine_Quaternion.op_Multiply(UVar19,* &UnityEngine_Vector3_TypeInfo.interfaceOffsets[4].offset);
					bVar3 = SunsetCourt_GunBlood.World(mid,UVar17,4.5,&UStack_1a0,method_04);
					fVar12 = UStack_1a0.m_Normal.x;
					if ((bVar3) && (fVar13 = UStack_1a0.m_Normal.y, ABS(UStack_1a0.m_Normal.y) < 0.6)) {
						fVar15 = UStack_1a0.m_Distance / 4.5;
						fVar14 = 0.0;
						if ((0.0 <= fVar15) && (fVar14 = fVar15, 1.0 < fVar15)) {
							fVar14 = 1.0;
						}
						fVar15 = UStack_1a0.m_Normal.z;
						at.z = UStack_1a0.m_Point.z;
						at.x = UStack_1a0.m_Point.x;
						at.y = UStack_1a0.m_Point.y;
						fVar16 = UnityEngine_Random.Range(0.8,1.2);
						method_03 = extraout_x0_00;
						if (!bVar2) {
							method_03 = SunsetCourt_GunBlood_TypeInfo;
							if (*(int *)&SunsetCourt_GunBlood_TypeInfo.field_0xdc == 0) {
								method_03 = func_0x02615088();
							}
							bVar2 = true;
						}
						normal_00.y = fVar13;
						normal_00.x = fVar12;
						normal_00.z = fVar15;
						SunsetCourt_GunBlood.Splat(at,normal_00,fVar16 * (fVar14 * -0.8000001 + 1.2),0.05,method_03);
					}
					iVar11 = iVar11 + -1;
				} while (iVar11 != 0);
				return;
			}
		}
		LAB_02aaf110:
		ThrowNullReferenceException();
	}

	internal static void TrailDrop(Vector3 at, Vector3 v, float size)
	{
		bool bVar1;
		ulong uVar2;
		Il2CppClass *pIVar3;
		float fVar4;
		float fVar5;
		UnityEngine_ParticleSystem_EmitParams_o UStack_180;

		if (*(int *)&SunsetCourt_GunGibs_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[9].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pIVar3,null);
		if (!bVar1) {
			func_0x05c33a50(&UStack_180.m_StartLifetimeSet,0,0x90);
			UnityEngine_ParticleSystem_EmitParams.set_position(&UStack_180.m_StartLifetimeSet,at);
			UnityEngine_ParticleSystem_EmitParams.set_velocity(&UStack_180.m_StartLifetimeSet,v);
			UnityEngine_ParticleSystem_EmitParams.set_startSize(&UStack_180.m_StartLifetimeSet,size);
			UnityEngine_ParticleSystem_EmitParams.set_startLifetime(&UStack_180.m_StartLifetimeSet,1.4);
			fVar4 = UnityEngine_Random.get_value();
			fVar5 = 0.0;
			if ((0.0 <= fVar4) && (fVar5 = fVar4, 1.0 < fVar4)) {
				fVar5 = 1.0;
			}
			uVar2 = func_0x02793148(fVar5 * -0.22 + 0.5,fVar5 * -0.01 + 0.02,fVar5 * -0.015 + 0.03, fVar5 * 0.0 + 1.0,0);
			UnityEngine_ParticleSystem_EmitParams.set_startColor(&UStack_180.m_StartLifetimeSet, (UnityEngine_Color32_o)(uVar2 & 0xffffffff));
			pIVar3 = SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[9].interfaceType;
			func_0x05c33a00(&UStack_180,&UStack_180.m_StartLifetimeSet,0x90);
			UnityEngine_ParticleSystem.Emit(pIVar3,&UStack_180,1);
		}
		return;
	}

	internal static bool SplatSoundNow()
	{
		float fVar1;
		float fVar2;
		float fVar3;

		fVar1 = UnityEngine_Time.get_time();
		if (*(int *)&SunsetCourt_GunGibs_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar3 = *(float *)&SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[10].interfaceType;
		if (fVar3 <= fVar1) {
			fVar2 = UnityEngine_Time.get_time();
			*(float *)&SunsetCourt_GunGibs_TypeInfo.interfaceOffsets[10].interfaceType = fVar2 + 0.06;
		}
		return fVar3 <= fVar1;
	}

	private static void .cctor()
	{
		Il2CppClass *this;

		this =  func_0x02615454(System_Collections_Generic_Dictionary<CourtworkAvatar,_float>_TypeInfo);
		System_Collections_Generic_Dictionary<__Canon,_float>.ctor(this,  Method_System_Collections_Generic_Dictionary<CourtworkAvatar,_float>__ctor__);
		SunsetCourt_GunGibs_TypeInfo.interfaceOffsets.interfaceType = this;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)SunsetCourt_GunGibs_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_GunGibs_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}
}

