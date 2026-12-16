// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public class ContactShadows : MonoBehaviour // TypeDefIndex: 1990
{
	// Fields
	private const int Max = 64;
	private const float PlayerRadius = 0.52;
	private const float PlayerAlpha = 0.68;
	private const float BallAlpha = 0.6;
	private const float Lift = 0.012;
	private const float Reach = 4;
	private static ContactShadows inst; // 0x0
	private static Texture2D blobTex; // 0x8
	private Mesh mesh; // 0x20
	private Material mat; // 0x28
	private readonly Vector3[] verts; // 0x30
	private readonly Color32[] cols; // 0x38
	private readonly Vector2[] uvs; // 0x40
	private readonly int[] tris; // 0x48
	private readonly RaycastHit[] hits; // 0x50
	private readonly List<CourtworkAvatar> avatars; // 0x58
	private float nextScan; // 0x60
	[TupleElementNames(new[] { "x", "z", "found", "at", "until" })]
	private readonly Dictionary<Object, ValueTuple<float, float, bool, Vector3, float>> groundCache; // 0x68
	private int count; // 0x70

	// Methods

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics()
	{
		UnityEngine_Events_UnityAction_Scene__LoadSceneMode__c *pUVar1;
		bool bVar2;
		System_Delegate_o *value;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Delegate_o *pSVar5;
		System_Delegate_o *source;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;

		SunsetCourt_ContactShadows_TypeInfo.interfaceOffsets.interfaceType = 0x0;
		func_0x02614f88(SunsetCourt_ContactShadows_TypeInfo.interfaceOffsets,0);
		value =  func_0x02615454(UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo);
		UnityEngine_Events_UnityAction<Scene,___Il2CppInt32Enum>.ctor(value,0x0, (longlong)Method_SunsetCourt_ContactShadows_OnLoaded__,null);
		if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		source = *(System_Delegate_o **) &UnityEngine_SceneManagement_SceneManager_TypeInfo.interfaceOffsets.offset;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pUVar1 = UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x0261508c(pSVar3,UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo);
				if (lVar4 == 0) {
					FUN_026156ac(pSVar3,pUVar1);
				}
			}
			pIVar6 = UnityEngine_SceneManagement_SceneManager_TypeInfo.interfaceOffsets;
			pSVar5 = func_0x02708750(source,lVar4,&pIVar6.offset);
			DataMemoryBarrier(2,3);
			pSVar3 = source;
			if (pSVar5 != source) {
				pSVar3 = pSVar5;
			}
			func_0x026166d0(&pIVar6.offset);
			bVar2 = pSVar3 != source;
			source = pSVar3;
		} while (bVar2);
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Boot()
	{
		bool bVar1;
		UnityEngine_Events_UnityAction_Scene__LoadSceneMode__o *pUVar2;
		System_String_o *scene;
		UnityEngine_GameObject_o *this;
		UnityEngine_Object_o *obj;
		Il2CppClass *pIVar3;
		UnityEngine_SceneManagement_Scene_o UStack_28;

		pUVar2 =  func_0x02615454(UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo);
		UnityEngine_Events_UnityAction<Scene,___Il2CppInt32Enum>.ctor(pUVar2,0x0, (longlong)Method_SunsetCourt_ContactShadows_OnLoaded__,null);
		if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UnityEngine_SceneManagement_SceneManager.remove_sceneLoaded(pUVar2);
		pUVar2 =  func_0x02615454(UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo);
		UnityEngine_Events_UnityAction<Scene,___Il2CppInt32Enum>.ctor(pUVar2,0x0, (longlong)Method_SunsetCourt_ContactShadows_OnLoaded__,null);
		UnityEngine_SceneManagement_SceneManager.add_sceneLoaded(pUVar2);
		UnityEngine_SceneManagement_SceneManager.GetActiveScene();
		if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UStack_28 = UnityEngine_SceneManagement_SceneManager.GetActiveScene();
		scene = UnityEngine_SceneManagement_Scene.get_name(&UStack_28);
		if (*(int *)&SunsetCourt_Style_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_Style_TypeInfo);
		}
		bVar1 = SunsetCourt_Style.V3(scene);
		pIVar3 = SunsetCourt_ContactShadows_TypeInfo.interfaceOffsets.interfaceType;
		if (bVar1) {
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Object.op_Equality(pIVar3,null);
			if (!bVar1) {
				return;
			}
			this = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(this,"ContactShadows");
			if (this == null) {
		LAB_029f2620:
				ThrowNullReferenceException();
			}
			pIVar3 =  UnityEngine_GameObject.AddComponent<__Canon>(this, Method_UnityEngine_GameObject_AddComponent<ContactShadows>__);
		}
		else {
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pIVar3,null);
			if (!bVar1) {
				return;
			}
			pIVar3 = SunsetCourt_ContactShadows_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar3 == null) goto LAB_029f2620;
			obj =  UnityEngine_Component.get_gameObject(pIVar3);
			UnityEngine_Object.Destroy(obj);
			pIVar3 = 0x0;
		}
		SunsetCourt_ContactShadows_TypeInfo.interfaceOffsets.interfaceType = pIVar3;
		func_0x02614f88(SunsetCourt_ContactShadows_TypeInfo.interfaceOffsets);
		return;
	}

	private static void OnLoaded(Scene s, LoadSceneMode mode)
	{
		bool bVar1;
		System_String_o *scene;
		UnityEngine_GameObject_o *this;
		UnityEngine_Object_o *obj;
		Il2CppClass *pIVar2;
		UnityEngine_SceneManagement_Scene_o UStack_28;

		if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UStack_28 = UnityEngine_SceneManagement_SceneManager.GetActiveScene();
		scene = UnityEngine_SceneManagement_Scene.get_name(&UStack_28);
		if (*(int *)&SunsetCourt_Style_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_Style_TypeInfo);
		}
		bVar1 = SunsetCourt_Style.V3(scene);
		pIVar2 = SunsetCourt_ContactShadows_TypeInfo.interfaceOffsets.interfaceType;
		if (bVar1) {
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Object.op_Equality(pIVar2,null);
			if (!bVar1) {
				return;
			}
			this = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(this,"ContactShadows");
			if (this == null) {
		LAB_029f2620:
				ThrowNullReferenceException();
			}
			pIVar2 =  UnityEngine_GameObject.AddComponent<__Canon>(this, Method_UnityEngine_GameObject_AddComponent<ContactShadows>__);
		}
		else {
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pIVar2,null);
			if (!bVar1) {
				return;
			}
			pIVar2 = SunsetCourt_ContactShadows_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar2 == null) goto LAB_029f2620;
			obj =  UnityEngine_Component.get_gameObject(pIVar2);
			UnityEngine_Object.Destroy(obj);
			pIVar2 = 0x0;
		}
		SunsetCourt_ContactShadows_TypeInfo.interfaceOffsets.interfaceType = pIVar2;
		func_0x02614f88(SunsetCourt_ContactShadows_TypeInfo.interfaceOffsets);
		return;
	}

	private void Awake()
	{
		ulong uVar1;
		UnityEngine_Object_o *__this_00;
		MethodInfo *method_00;
		UnityEngine_Texture_o *tex;
		UnityEngine_Material_o *pUVar2;
		UnityEngine_GameObject_o *pUVar3;
		UnityEngine_MeshFilter_o *__this_01;
		UnityEngine_Renderer_o *__this_02;
		MethodInfo *extraout_x1;
		int iVar4;
		ulong uVar5;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;
		ulong uVar7;
		UnityEngine_Vector2_array *pUVar8;
		System_Int32_array *pSVar9;
		UnityEngine_Mesh_o **ppUVar10;
		UnityEngine_Material_o **ppUVar11;
		UnityEngine_Vector2_o UVar12;
		Il2CppClass *pIStack_48;
		float fStack_40;
		UnityEngine_Vector3_o UStack_3c;

		__this_00 = func_0x02615454(UnityEngine_Mesh_TypeInfo,method);
		UnityEngine_Mesh.ctor(__this_00);
		if (__this_00 != null) {
			UnityEngine_Object.set_name(__this_00,"ContactShadows");
			ppUVar10 = &this.mesh;
			*ppUVar10 = __this_00;
			func_0x02614f88(ppUVar10,__this_00);
			if (*ppUVar10 != null) {
				UnityEngine_Mesh.MarkDynamic(*ppUVar10);
				UVar12 = (UnityEngine_Vector2_o)NEON_fmov(0x3f800000,4);
				uVar5 = 0;
				uVar7 = 0;
				do {
					pUVar8 = this.uvs;
					if (pUVar8 == null) goto LAB_029f29d0;
					if ((uint)pUVar8.Length <= uVar5) {
		LAB_029f29d4:
						ThrowIndexOutOfRangeException();
					}
					pUVar8[uVar5].x = 0.0;
					pUVar8[uVar5].y = 0.0;
					pUVar8 = this.uvs;
					if (pUVar8 == null) goto LAB_029f29d0;
					if ((ulong)(uint)pUVar8.Length <= uVar5 + 1) goto LAB_029f29d4;
					pUVar8[uVar5 + 1].x = 1.0;
					pUVar8[uVar5 + 1].y = 0.0;
					pUVar8 = this.uvs;
					if (pUVar8 == null) goto LAB_029f29d0;
					if ((ulong)(uint)pUVar8.Length <= uVar5 + 2) goto LAB_029f29d4;
					pUVar8[uVar5 + 2] = UVar12;
					pUVar8 = this.uvs;
					if (pUVar8 == null) goto LAB_029f29d0;
					if ((ulong)(uint)pUVar8.Length <= uVar5 + 3) goto LAB_029f29d4;
					pUVar8[uVar5 + 3].x = 0.0;
					pUVar8[uVar5 + 3].y = 1.0;
					pSVar9 = this.tris;
					if (pSVar9 == null) goto LAB_029f29d0;
					if ((uint)pSVar9.Length <= uVar7) goto LAB_029f29d4;
					iVar4 = (int)uVar5;
					pSVar9[uVar7] = iVar4;
					pSVar9 = this.tris;
					if (pSVar9 == null) goto LAB_029f29d0;
					if ((ulong)(uint)pSVar9.Length <= uVar7 + 1) goto LAB_029f29d4;
					pSVar9[uVar7 + 1] = iVar4 + 2;
					pSVar9 = this.tris;
					if (pSVar9 == null) goto LAB_029f29d0;
					if ((ulong)(uint)pSVar9.Length <= uVar7 + 2) goto LAB_029f29d4;
					pSVar9[uVar7 + 2] = iVar4 + 1;
					pSVar9 = this.tris;
					if (pSVar9 == null) goto LAB_029f29d0;
					if ((ulong)(uint)pSVar9.Length <= uVar7 + 3) goto LAB_029f29d4;
					pSVar9[uVar7 + 3] = iVar4;
					pSVar9 = this.tris;
					if (pSVar9 == null) goto LAB_029f29d0;
					if ((ulong)(uint)pSVar9.Length <= uVar7 + 4) goto LAB_029f29d4;
					pSVar9[uVar7 + 4] = iVar4 + 3;
					pSVar9 = this.tris;
					if (pSVar9 == null) goto LAB_029f29d0;
					if ((ulong)(uint)pSVar9.Length <= uVar7 + 5) goto LAB_029f29d4;
					uVar1 = uVar7 + 6;
					uVar5 = uVar5 + 4;
					pSVar9[uVar7 + 5] = iVar4 + 2;
					uVar7 = uVar1;
				} while (uVar1 != 0x180);
				if (*ppUVar10 != null) {
					UnityEngine_Mesh.set_vertices(*ppUVar10,this.verts);
					if (this.mesh != null) {
						UnityEngine_Mesh.set_uv(this.mesh,this.uvs);
						if (this.mesh != null) {
							UnityEngine_Mesh.set_colors32(this.mesh,this.cols);
							if (this.mesh != null) {
								UnityEngine_Mesh.set_triangles(this.mesh,this.tris);
								if (this.mesh != null) {
									pIVar6 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
									UStack_3c.x = (float)*(undefined8 *)&pIVar6.field_0xc * 2000.0 * 0.5;
									UStack_3c.y = (float)((ulong)*(undefined8 *)&pIVar6.field_0xc >> 0x20) * 2000.0 * 0.5;
									pIStack_48 = pIVar6.interfaceType;
									UStack_3c.z = *(float *)((long)&pIVar6[1].interfaceType + 4) * 2000.0 * 0.5;
									fStack_40 = (float)pIVar6.offset;
									UnityEngine_Mesh.set_bounds(this.mesh,&pIStack_48);
									tex = SunsetCourt_ContactShadows.BlobTex(method_00);
									pUVar2 = SunsetCourt_FxKit.Mat(tex,(UnityEngine_Color_o)(ZEXT816(0x3f80000000000000) << 0x40), true,false);
									ppUVar11 = &this.mat;
									*ppUVar11 = pUVar2;
									func_0x02614f88(ppUVar11,pUVar2);
									if (*ppUVar11 != null) {
										UnityEngine_Material.set_renderQueue(*ppUVar11,0xbb3);
										pUVar3 = UnityEngine_Component.get_gameObject(this);
										if ((pUVar3 != null) && (__this_01 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar3,

																										Method_UnityEngine_GameObject_AddComponent<MeshFilter>__), __this_01 != null)) {
											UnityEngine_MeshFilter.set_sharedMesh(__this_01,this.mesh);
											pUVar3 = UnityEngine_Component.get_gameObject(this);
											if ((pUVar3 != null) && (__this_02 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar3,

																										Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__), __this_02 != null)) {
												UnityEngine_Renderer.set_sharedMaterial(__this_02,*ppUVar11);
												SunsetCourt_FxKit.Plain(__this_02);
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
		LAB_029f29d0:
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		bool bVar1;
		UnityEngine_Material_o *pUVar2;
		MethodInfo *extraout_x1;
		undefined8 uVar3;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		longlong lVar4;
		Il2CppClass *x;

		x = SunsetCourt_ContactShadows_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,this);
		if (bVar1) {
			SunsetCourt_ContactShadows_TypeInfo.interfaceOffsets.interfaceType = 0x0;
			func_0x02614f88(SunsetCourt_ContactShadows_TypeInfo.interfaceOffsets,0);
		}
		bVar1 = UnityEngine_Object.op_Inequality(this.mesh,null);
		if (bVar1) {
			UnityEngine_Object.Destroy(this.mesh);
		}
		bVar1 = UnityEngine_Object.op_Inequality(this.mat,null);
		if (bVar1) {
			pUVar2 = this.mat;
			uVar3 = 0;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				uVar3 = extraout_x1_01;
			}
			lVar4 = 0;
			if (pUVar2 != null) {
				lVar4 = pUVar2.m_CachedPtr;
			}
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pcRam00000000063b9db8 == (code *)0x0) {
				pcRam00000000063b9db8 = (code *)func_0x02614fa0(&UNK_011474be /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			(*pcRam00000000063b9db8)(0,lVar4);
			return;
		}
		return;
	}

	private bool Ground(Object who, Vector3 p, out Vector3 at)
	{
		bool bVar1;
		int iVar2;
		System_ValueTuple_float__float__bool__Vector3__float__o *value;
		System_Collections_Generic_Dictionary_Object__ValueTuple_float__float__bool__Vector3__float___o *__this_00;
		float fVar3;
		float fVar4;
		float fVar5;
		System_ValueTuple_float__float__bool__Vector3__float__o SStack_b0;
		System_ValueTuple_float__float__bool__Vector3__float__o SStack_90;
		System_ValueTuple_float__float__bool__Vector3__float__o SStack_70;

		SStack_90.Item1 = 0.0;
		SStack_90.Item2 = 0.0;
		SStack_90.Item3 = false;
		SStack_90._9_3_ = 0;
		SStack_90.Item4.x = 0.0;
		SStack_90.Item5 = 0.0;
		SStack_90.Item4.y = 0.0;
		SStack_90.Item4.z = 0.0;
		fVar3 = UnityEngine_Time.get_unscaledTime();
		if (this.groundCache != null) {
			value = &SStack_90;
			bVar1 = System_Collections_Generic_Dictionary<__Canon,_ValueTuple<float,_float,_bool,_Vector3,_float>>.TryGetValue(this.groundCache, who,value,  Method_System_Collections_Generic_Dictionary<Object,_ValueTuple<float,_float,_bool,_Vector3,_float>>_TryGetValue__);
			if ((bVar1) && (fVar3 < SStack_90.Item5)) {
				fVar4 = SStack_90.Item1 - p.x;
				fVar5 = SStack_90.Item2 - p.z;
				if ((fVar4 * fVar4 + fVar5 * fVar5 < 0.0004) && (SStack_90.Item4.y + -0.05 <= p.y)) {
					at.z = SStack_90.Item4.z;
					at.x = SStack_90.Item4.x;
					at.y = SStack_90.Item4.y;
					return (bool)(SStack_90.Item3 & 1);
				}
			}
			bVar1 = SunsetCourt_ContactShadows.GroundRay(this,p,at,value);
			if (this.groundCache != null) {
				iVar2 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.get_Count( this.groundCache,null);
				if (0x60 < iVar2) {
					if (this.groundCache == null) goto LAB_029f2f24;
					System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear(this.groundCache, 0x0);
				}
				__this_00 = this.groundCache;
				SStack_b0.Item1 = 0.0;
				SStack_b0.Item2 = 0.0;
				SStack_b0.Item3 = false;
				SStack_b0._9_3_ = 0;
				SStack_b0.Item4.x = 0.0;
				SStack_b0.Item5 = 0.0;
				SStack_b0.Item4.y = 0.0;
				SStack_b0.Item4.z = 0.0;
				System_ValueTuple<float,_float,_bool,_Vector3,_float>.ctor(&SStack_b0,p.x,p.z,bVar1,*at,fVar3 + 1.0,null);
				if (__this_00 != null) {
					SStack_70.Item5 = SStack_b0.Item5;
					SStack_70.Item4.z = SStack_b0.Item4.z;
					SStack_70.Item3 = SStack_b0.Item3;
					SStack_70._9_3_ = SStack_b0._9_3_;
					SStack_70.Item1 = SStack_b0.Item1;
					SStack_70.Item2 = SStack_b0.Item2;
					SStack_70.Item4.x = SStack_b0.Item4.x;
					SStack_70.Item4.y = SStack_b0.Item4.y;
					System_Collections_Generic_Dictionary<__Canon,_ValueTuple<float,_float,_bool,_Vector3,_float>>.set_Item(__this_00, who,&SStack_70,  Method_System_Collections_Generic_Dictionary<Object,_ValueTuple<float,_float,_bool,_Vector3,_float>>_set_Item__);
					return bVar1;
				}
			}
		}
		LAB_029f2f24:
		ThrowNullReferenceException();
	}

	private bool GroundRay(Vector3 p, out Vector3 at)
	{
		undefined8 *puVar1;
		UnityEngine_Vector3_o direction;
		bool bVar2;
		bool bVar3;
		uint uVar4;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		Il2CppRuntimeInterfaceOffsetPair *pIVar5;
		UnityEngine_RaycastHit_array *pUVar6;
		ulong uVar7;
		bool bVar8;
		long lVar9;
		float fVar10;
		undefined8 uVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o origin;

		at.z = 0.0;
		at.x = 0.0;
		at.y = 0.0;
		pUVar6 = this.hits;
		pIVar5 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
		fVar10 = (float)pIVar5[1].offset;
		fVar12 = *(float *)&pIVar5[1].field_0xc;
		fVar13 = *(float *)&pIVar5[2].interfaceType;
		direction = *((long)&pIVar5[2].interfaceType + 4);
		if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		origin.y = p.y + fVar12 * 0.3;
		origin.x = p.x + fVar10 * 0.3;
		origin.z = p.z + fVar13 * 0.3;
		uVar4 = UnityEngine_Physics.RaycastNonAlloc(origin,direction,pUVar6,4.0,-1,1);
		if ((int)uVar4 < 1) {
			bVar8 = false;
		}
		else {
			fVar10 = 3.4028235e+38;
			uVar7 = 0;
			bVar8 = false;
			bVar2 = false;
			lVar9 = 0x20;
			do {
				pUVar6 = this.hits;
				if (pUVar6 == null) {
		LAB_029f3178:
					ThrowNullReferenceException();
				}
				if ((uint)pUVar6.Length <= uVar7) {
		LAB_029f317c:
					ThrowIndexOutOfRangeException();
				}
				x =  UnityEngine_RaycastHit.get_collider(((long)pUVar6.m_Items + lVar9 + -0x20));
				if (!bVar2) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar2 = true;
				}
				bVar3 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar3) {
					if (x == null) goto LAB_029f3178;
					x_00 =  UnityEngine_Collider.get_attachedRigidbody(x);
					bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
					if (!bVar3) {
						if (((byte)x.klass.field_0x128 < (byte)UnityEngine_CharacterController_TypeInfo.field_0x128) || (*(UnityEngine_CharacterController_c **) ((long)x.klass.rgctx_data + (ulong)(byte)UnityEngine_CharacterController_TypeInfo.field_0x128 * 8 + -8) != UnityEngine_CharacterController_TypeInfo)) {
							pUVar6 = this.hits;
							if (pUVar6 == null) goto LAB_029f3178;
							if ((uint)pUVar6.Length <= uVar7) goto LAB_029f317c;
							puVar1 = (undefined8 *)((long)pUVar6.m_Items + lVar9 + -0x20);
							fVar12 = *(float *)((long)puVar1 + 0x1c);
							if (fVar12 < fVar10) {
								uVar11 = *puVar1;
								fVar10 = *(float *)(puVar1 + 1);
								bVar8 = true;
								at.x = (float)(int)uVar11;
								at.y = (float)(int)((ulong)uVar11 >> 0x20);
								at.z = fVar10;
								fVar10 = fVar12;
							}
						}
					}
				}
				uVar7 = uVar7 + 1;
				lVar9 = lVar9 + 0x30;
			} while (uVar4 != uVar7);
		}
		return bVar8;
	}

	private void Put(Vector3 ground, float radius, float alpha)
	{
		uint uVar1;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;
		ulong uVar3;
		uint uVar4;
		UnityEngine_Vector3_array *pUVar5;
		uint uVar6;
		uint uVar7;
		UnityEngine_Color32_array *pUVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;

		if (((radius <= 0.01) || (alpha <= 0.01)) || (0x3f < this.count)) {
			return;
		}
		pUVar5 = this.verts;
		if (pUVar5 == null) {
		LAB_029f3344:
			ThrowNullReferenceException();
		}
		uVar1 = this.count << 2;
		if (uVar1 < (uint)pUVar5.Length) {
			pIVar2 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			uVar3 = (ulong)(int)uVar1;
			fVar11 = ground.z + *(float *)&pIVar2[2].interfaceType * 0.012;
			fVar12 = ground.x + (float)pIVar2[1].offset * 0.012;
			fVar9 = fVar12 - radius;
			fVar10 = ground.y + *(float *)&pIVar2[1].field_0xc * 0.012 + 0.0;
			fVar13 = fVar11 - radius;
			pUVar5[(int)uVar1].x = fVar9;
			pUVar5[(int)uVar1].y = fVar10;
			pUVar5[(int)uVar1].z = fVar13;
			pUVar5 = this.verts;
			if (pUVar5 == null) goto LAB_029f3344;
			uVar4 = (uint)(uVar3 | 1);
			if (uVar4 < (uint)pUVar5.Length) {
				fVar12 = fVar12 + radius;
				pUVar5[(int)uVar4].x = fVar12;
				pUVar5[(int)uVar4].y = fVar10;
				pUVar5[(int)uVar4].z = fVar13;
				pUVar5 = this.verts;
				if (pUVar5 == null) goto LAB_029f3344;
				uVar6 = (uint)(uVar3 | 2);
				if (uVar6 < (uint)pUVar5.Length) {
					fVar11 = fVar11 + radius;
					pUVar5[(int)uVar6].x = fVar12;
					pUVar5[(int)uVar6].y = fVar10;
					pUVar5[(int)uVar6].z = fVar11;
					pUVar5 = this.verts;
					if (pUVar5 == null) goto LAB_029f3344;
					uVar7 = (uint)(uVar3 | 3);
					if (uVar7 < (uint)pUVar5.Length) {
						pUVar5[(int)uVar7].x = fVar9;
						pUVar5[(int)uVar7].y = fVar10;
						pUVar5[(int)uVar7].z = fVar11;
						fVar9 = 0.0;
						if ((0.0 <= alpha) && (fVar9 = alpha, 1.0 < alpha)) {
							fVar9 = 1.0;
						}
						pUVar8 = this.cols;
						if (pUVar8 == null) goto LAB_029f3344;
						if (uVar7 < (uint)pUVar8.Length) {
							uVar7 = (int)(fVar9 * 255.0) << 0x18 | 0xffffff;
							(&pUVar8[0].rgba)[uVar3 | 3] = uVar7;
							if (((uVar6 < (uint)pUVar8.Length) && ((&pUVar8[0].rgba)[uVar3 | 2] = uVar7, uVar4 < (uint)pUVar8.Length)) && ((&pUVar8[0].rgba)[uVar3 | 1] = uVar7, uVar1 < (uint)pUVar8.Length))
							{
								(&pUVar8[0].rgba)[uVar3] = uVar7;
								this.count = this.count + 1;
								return;
							}
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private void LateUpdate()
	{
		uint uVar1;
		undefined8 x;
		System_Object_array *x_00;
		bool bVar2;
		bool bVar3;
		System_Collections_Generic_List_T__o *__this_00;
		UnityEngine_Transform_o *__this_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		System_Collections_Generic_List_CourtworkAvatar__o *pSVar4;
		ulong uVar5;
		long lVar6;
		long lVar7;
		UnityEngine_Vector3_array *pUVar8;
		Il2CppObject *pIVar9;
		float fVar10;
		int iVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o ground;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o ground_00;
		undefined1 auStack_e8 [8];
		void *pvStack_e0;
		char cStack_d8;
		undefined7 uStack_d7;
		UnityEngine_Vector3_o UStack_d0;
		undefined1 auStack_c0 [36];
		float fStack_9c;
		float fStack_98;
		System_Collections_Generic_List_T__c *pSStack_90;
		void *pvStack_88;
		System_Object_array *pSStack_80;

		pSStack_90 = 0x0;
		pvStack_88 = (void *)0x0;
		pSStack_80 = 0x0;
		fStack_98 = 0.0;
		stack0xffffffffffffff60 = (void *)0x0;
		auStack_c0._0_8_ = 0x0;
		auStack_c0._8_8_ = (void *)0x0;
		auStack_c0._16_8_ = 0x0;
		UStack_d0.z = 0.0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		fVar10 = UnityEngine_Time.get_unscaledTime();
		if (this.nextScan <= fVar10) {
			fVar10 = UnityEngine_Time.get_unscaledTime();
			pSVar4 = this.avatars;
			this.nextScan = fVar10 + 0.25;
			if (pSVar4 == null) goto LAB_029f3840;
			iVar11 = pSVar4._size;
			pSVar4._size = 0;
			pSVar4._version = pSVar4._version + 1;
			if (0 < iVar11) {
				in_x3 = 0x0;
				System_Array.Clear(pSVar4._items,0,iVar11);
			}
			pSVar4 = this.avatars;
			if (*(int *)&SunsetCourt_CourtworkAvatar_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pSVar4 == null) goto LAB_029f3840;
			System_Collections_Generic_List<__Canon>.AddRange(pSVar4, *(System_Collections_Generic_IEnumerable_T__o **) &SunsetCourt_CourtworkAvatar_TypeInfo.interfaceOffsets[0x4c].offset,  Method_System_Collections_Generic_List<CourtworkAvatar>_AddRange__);
		}
		this.count = 0;
		if (this.avatars != null) {
			System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_e8, this.avatars,null);
			pSStack_80 = CONCAT71(uStack_d7,cStack_d8);
			bVar2 = false;
			pvStack_88 = pvStack_e0;
			pSStack_90 = auStack_e8;
			pvStack_e0 = (void *)0x0;
			cStack_d8 = '\0';
			auStack_e8 = (undefined1  [8])&stack0xffffffffffffff70;
			while (bVar3 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext( &stack0xffffffffffffff70,null), x_00 = pSStack_80, bVar3) {
				if (!bVar2) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar2 = true;
				}
				bVar3 = UnityEngine_Object.op_Equality(x_00,null);
				if (!bVar3) {
					bVar3 = UnityEngine_Behaviour.get_isActiveAndEnabled(x_00);
					if (bVar3) {
						pIVar9 = x_00[0x72];
						if ((*(char *)((long)&pIVar9[5].klass + 3) == '\0') && (UVar14.z = *(float *)&pIVar9[1].monitor, UVar14.y = *(float *)&pIVar9[3].monitor + 0.2, UVar14.x = *(undefined4 *)&pIVar9[1].klass, bVar3 = SunsetCourt_ContactShadows.Ground(this,x_00,UVar14, (auStack_c0 + 0x20),in_x3), bVar3)) {
							fVar12 = *(float *)&pIVar9[3].monitor - fStack_9c;
							fVar10 = 0.0;
							if (0.0 <= fVar12) {
								fVar10 = fVar12;
							}
							fVar10 = fVar10 / 1.6;
							fVar12 = 0.0;
							if ((0.0 <= fVar10) && (fVar12 = fVar10, 1.0 < fVar10)) {
								fVar12 = 1.0;
							}
							ground.z = fStack_98;
							ground._0_8_ = stack0xffffffffffffff60;
							SunsetCourt_ContactShadows.Put(this,ground,((1.0 - fVar12) * 0.3 + 0.7) * 0.52,(1.0 - fVar12) * 0.68, method_00);
						}
					}
				}
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_e8, 0x0);
			if (cStack_d8 != '\0') {
		LAB_029f3854:
				FUN_0264fc44();
			}
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			__this_00 = *(System_Collections_Generic_List_T__o **) &SunsetCourt_Basketball_TypeInfo.interfaceOffsets[1].offset;
			if (__this_00 != null) {
				fVar10 = *(float *)&SunsetCourt_Basketball_TypeInfo.interfaceOffsets.interfaceType;
				System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_e8,__this_00, 0x0);
				auStack_c0._16_8_ = CONCAT71(uStack_d7,cStack_d8);
				auStack_c0._8_8_ = pvStack_e0;
				auStack_c0._0_8_ = auStack_e8;
				pvStack_e0 = (void *)0x0;
				cStack_d8 = '\0';
				auStack_e8 = (undefined1  [8])auStack_c0;
				while (bVar3 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_c0, 0x0), x = auStack_c0._16_8_, bVar3) {
					if (!bVar2) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar2 = true;
					}
					bVar3 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar3) {
						bVar3 = UnityEngine_Behaviour.get_isActiveAndEnabled(x);
						if (bVar3) {
							__this_01 = UnityEngine_Component.get_transform(x);
							UVar14 = UnityEngine_Transform.get_position(__this_01);
							bVar3 = SunsetCourt_ContactShadows.Ground(this,x,UVar14,&UStack_d0,in_x3);
							if (bVar3) {
								fVar13 = (UVar14.y - fVar10) - UStack_d0.y;
								fVar12 = 0.0;
								if (0.0 <= fVar13) {
									fVar12 = fVar13;
								}
								fVar12 = fVar12 / 3.0;
								fVar13 = 0.0;
								if ((0.0 <= fVar12) && (fVar13 = fVar12, 1.0 < fVar12)) {
									fVar13 = 1.0;
								}
								fVar13 = 1.0 - fVar13;
								ground_00.z = UStack_d0.z;
								ground_00.x = UStack_d0.x;
								ground_00.y = UStack_d0.y;
								SunsetCourt_ContactShadows.Put(this,ground_00,fVar10 * ((1.0 - fVar13) * 0.5 + 1.15), fVar13 * fVar13 * 0.6,method_01);
							}
						}
					}
				}
				System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_e8, 0x0);
				if (cStack_d8 != '\0') goto LAB_029f3854;
				uVar1 = this.count * 4;
				uVar5 = (ulong)uVar1;
				if ((int)uVar1 < 0x100) {
					lVar7 = (long)(int)uVar1 + -0x100;
					lVar6 = ((-(ulong)((this.count & 0x3fffffffU) >> 0x1d) & 0xfffffffe00000000 | uVar5 << 1) + (long)(int)uVar1) * 4;
					do {
						pUVar8 = this.verts;
						if (pUVar8 == null) goto LAB_029f3840;
						bVar2 = lVar7 != -1;
						lVar7 = lVar7 + 1;
						uVar5 = (ulong)((uint)uVar5 + 1);
						iVar11 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
						*(Il2CppClass **)((long)&pUVar8[0].x + lVar6) = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
						*(int *)((long)&pUVar8[0].z + lVar6) = iVar11;
						lVar6 = lVar6 + 0xc;
					} while (bVar2);
				}
				if (this.mesh != null) {
					UnityEngine_Mesh.set_vertices(this.mesh,this.verts);
					if (this.mesh != null) {
						UnityEngine_Mesh.set_colors32(this.mesh,this.cols);
						return;
					}
				}
			}
		}
		LAB_029f3840:
		ThrowNullReferenceException();
	}

	private static Texture2D BlobTex()
	{
		SunsetCourt_ContactShadows_c *pSVar1;
		bool bVar2;
		UnityEngine_Texture_o *this;
		UnityEngine_Color32_array *colors;
		UnityEngine_Texture2D_o *pUVar3;
		long lVar4;
		long lVar5;
		UnityEngine_Color32_o *pUVar6;
		long lVar7;
		UnityEngine_Object_o *x;
		float fVar8;
		float fVar9;
		float fVar10;

		x = *(UnityEngine_Object_o **)&SunsetCourt_ContactShadows_TypeInfo.interfaceOffsets.offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar2) {
			this = func_0x02615454(UnityEngine_Texture2D_TypeInfo);
			UnityEngine_Texture2D.ctor(this,0x40,0x40,4,true);
			if (this != null) {
				UnityEngine_Texture.set_wrapMode(this,1);
				UnityEngine_Object.set_hideFlags(this,0x34);
				UnityEngine_Object.set_name(this,"ContactBlob");
				pSVar1 = SunsetCourt_ContactShadows_TypeInfo;
				*(UnityEngine_Texture_o **)&SunsetCourt_ContactShadows_TypeInfo.interfaceOffsets.offset = this;
				func_0x02614f88(&pSVar1.interfaceOffsets.offset,this);
				colors = func_0x02614ff8(UnityEngine_Color32___TypeInfo,0x1000);
				lVar4 = 0;
				lVar5 = 0;
				pUVar6 = colors.m_Items;
				do {
					lVar7 = 0;
					fVar8 = ((float)(int)lVar5 + 0.5) * 0.015625;
					fVar8 = fVar8 + fVar8 + -1.0;
					do {
						fVar9 = ((float)(int)lVar7 + 0.5) * 0.015625;
						fVar9 = fVar9 + fVar9 + -1.0;
						fVar10 = (1.0 - SQRT(fVar8 * fVar8 + fVar9 * fVar9)) / 0.7;
						fVar9 = 0.0;
						if ((0.0 <= fVar10) && (fVar9 = fVar10, 1.0 < fVar10)) {
							fVar9 = 1.0;
						}
						if (colors == null) goto LAB_029f2c48;
						(&pUVar6.rgba)[lVar7] = (int)(fVar9 * fVar9 * (3.0 - (fVar9 + fVar9)) * 255.0) << 0x18 | 0xffffff;
						lVar7 = lVar7 + 1;
					} while (lVar7 != 0x40);
					lVar5 = lVar5 + 1;
					lVar4 = lVar4 + 0x40;
					pUVar6 = pUVar6 + 0x20;
				} while (lVar5 != 0x40);
				pUVar3 = *(UnityEngine_Texture2D_o **) &SunsetCourt_ContactShadows_TypeInfo.interfaceOffsets.offset;
				if (pUVar3 != null) {
					UnityEngine_Texture2D.SetPixels32(pUVar3,colors);
					pUVar3 = *(UnityEngine_Texture2D_o **) &SunsetCourt_ContactShadows_TypeInfo.interfaceOffsets.offset;
					if (pUVar3 != null) {
						UnityEngine_Texture2D.Apply(pUVar3,true,true);
						goto LAB_029f2c30;
					}
				}
			}
		LAB_029f2c48:
			ThrowNullReferenceException();
		}
		LAB_029f2c30:
		return *(UnityEngine_Texture2D_o **)&SunsetCourt_ContactShadows_TypeInfo.interfaceOffsets.offset;
	}

	public void .ctor()
	{
		UnityEngine_Vector3_array *pUVar1;
		UnityEngine_Color32_array *pUVar2;
		UnityEngine_Vector2_array *pUVar3;
		System_Int32_array *pSVar4;
		UnityEngine_RaycastHit_array *pUVar5;
		System_Collections_Generic_List_CourtworkAvatar__o *__this_00;
		System_Collections_Generic_Dictionary_Object__ValueTuple_float__float__bool__Vector3__float___o *__this_01;

		pUVar1 = func_0x02614ff8(UnityEngine_Vector3___TypeInfo,0x100);
		this.verts = pUVar1;
		func_0x02614f88();
		pUVar2 = func_0x02614ff8(UnityEngine_Color32___TypeInfo,0x100);
		this.cols = pUVar2;
		func_0x02614f88();
		pUVar3 = func_0x02614ff8(UnityEngine_Vector2___TypeInfo,0x100);
		this.uvs = pUVar3;
		func_0x02614f88();
		pSVar4 = func_0x02614ff8(int___TypeInfo,0x180);
		this.tris = pSVar4;
		func_0x02614f88();
		pUVar5 = func_0x02614ff8(UnityEngine_RaycastHit___TypeInfo,8);
		this.hits = pUVar5;
		func_0x02614f88();
		__this_00 =  func_0x02615454(System_Collections_Generic_List<CourtworkAvatar>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(__this_00, Method_System_Collections_Generic_List<CourtworkAvatar>__ctor__);
		this.avatars = __this_00;
		func_0x02614f88(&this.avatars,__this_00);
		__this_01 = func_0x02615454(System_Collections_Generic_Dictionary<Object,_ValueTuple<float,_float,_bool,_Vector3,_float>>_TypeInfo);
		System_Collections_Generic_Dictionary<__Canon,_ValueTuple<float,_float,_bool,_Vector3,_float>>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<Object,_ValueTuple<float,_float,_bool,_Vector3,_float>>__ctor__);
		this.groundCache = __this_01;
		func_0x02614f88(&this.groundCache,__this_01);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}
}

