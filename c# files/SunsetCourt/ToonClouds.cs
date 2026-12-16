// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private struct ToonClouds.<>c__DisplayClass11_0 // TypeDefIndex: 2644
{
	// Fields
	public Random rnd; // 0x0
}

// Namespace: 
[CompilerGenerated]
private struct ToonClouds.<>c__DisplayClass12_0 // TypeDefIndex: 2645
{
	// Fields
	public Random rnd; // 0x0
}

// Namespace: SunsetCourt
public class ToonClouds : MonoBehaviour // TypeDefIndex: 2646
{
	// Fields
	[Tooltip("How many clouds ring the map.")]
	public int count; // 0x20
	[Tooltip("Degrees a second the clouds drift round the court.")]
	public float drift; // 0x24
	private TimeOfDay tod; // 0x28
	private Material mat; // 0x30
	private Transform ring; // 0x38
	private int shownMode; // 0x40
	private Mesh mesh; // 0x48

	// Methods

	public static ToonClouds Attach(TimeOfDay t)
	{
		bool bVar1;
		SunsetCourt_ToonClouds_o *x;
		UnityEngine_GameObject_o *this;

		if (t != null) {
			x =  UnityEngine_Component.GetComponent<__Canon>(t, Method_UnityEngine_Component_GetComponent<ToonClouds>__);
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (bVar1) {
				this = UnityEngine_Component.get_gameObject(t);
				if (this == null) goto LAB_02964c5c;
				x =  UnityEngine_GameObject.AddComponent<__Canon>(this, Method_UnityEngine_GameObject_AddComponent<ToonClouds>__);
			}
			if (x != null) {
				x.tod = t;
				func_0x02614f88(&x.tod,t);
				return x;
			}
		}
		LAB_02964c5c:
		ThrowNullReferenceException();
	}

	private void Start()
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		UnityEngine_Material_o *pUVar4;
		UnityEngine_Material_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		uint uVar5;
		long lVar6;
		SunsetCourt_TimeOfDay_o *pSVar7;
		float fVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		UnityEngine_Color_o value;
		UnityEngine_Color_o value_00;
		UnityEngine_Color_o value_01;
		UnityEngine_Color_o value_02;
		UnityEngine_Color_o value_03;
		UnityEngine_Vector4_o value_04;
		float fStack_a0;
		undefined4 uStack_9c;
		undefined4 uStack_98;
		undefined4 uStack_94;
		undefined4 uStack_90;
		undefined4 uStack_8c;
		undefined4 uStack_88;
		undefined4 uStack_84;
		undefined4 uStack_80;
		undefined4 uStack_7c;
		undefined4 uStack_78;
		undefined4 uStack_74;
		float fStack_70;
		float fStack_6c;
		float fStack_68;
		undefined4 uStack_64;

		pSVar7 = this.tod;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pSVar7,null);
		if (bVar2) {
			pSVar7 =  UnityEngine_Component.GetComponent<__Canon>(this, Method_UnityEngine_Component_GetComponent<TimeOfDay>__);
			this.tod = pSVar7;
			func_0x02614f88(&this.tod,pSVar7);
		}
		pUVar4 =  UnityEngine_Resources.Load<__Canon>("Clouds/ToonCloud", Method_UnityEngine_Resources_Load<Material>__);
		bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
		if (bVar2) {
			if (this == null) {
				ThrowNullReferenceException(0,0,0);
			}
			lVar6 = this.m_CachedPtr;
			if (lVar6 != 0) {
				if (pcRam00000000063b9b30 == (code *)0x0) {
					pcRam00000000063b9b30 = (code *)func_0x02614fa0(&UNK_01175591 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
				}
				(*pcRam00000000063b9b30)(lVar6,0);
				return;
			}
			FUN_05931ee8(this,0);
		}
		__this_00 = func_0x02615454(UnityEngine_Material_TypeInfo);
		UnityEngine_Material.ctor(__this_00,pUVar4);
		this.mat = __this_00;
		func_0x02614f88(&this.mat,__this_00);
		SunsetCourt_ToonClouds.Build(this,method_00);
		pUVar4 = this.mat;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
		if (bVar2) {
			return;
		}
		bVar2 = UnityEngine_Object.op_Inequality(this.tod,null);
		pSVar7 = this.tod;
		if (bVar2) {
			if (pSVar7 == null) goto LAB_02965e38;
			uVar5 = pSVar7.applied;
			if (2 < (int)uVar5) {
				uVar5 = 3;
			}
			uVar5 = uVar5 & ((int)uVar5 >> 0x1f ^ 0xffffffffU);
		}
		else {
			uVar5 = 1;
		}
		bVar2 = UnityEngine_Object.op_Inequality(pSVar7,null);
		pSVar7 = this.tod;
		uVar1 = uVar5;
		if (bVar2) {
			if (pSVar7 == null) goto LAB_02965e38;
			uVar1 = pSVar7.applied;
		}
		this.shownMode = uVar1;
		bVar2 = UnityEngine_Object.op_Inequality(pSVar7,null);
		fVar8 = 0.0;
		if (bVar2) {
			if (this.tod == null) goto LAB_02965e38;
			fVar8 = this.tod.sunAzimuth;
		}
		if (uVar5 == 1) {
			uVar11 = 0x3f23d70a;
			uVar9 = 0x3e0efa35;
			uVar13 = 0x3f7ae148;
			uStack_78 = 0x3f23d70a;
			uStack_88 = 0x3f800000;
			uStack_84 = 0x3f23d70a;
			uStack_94 = 0x3f051eb8;
			uStack_9c = 0x3f23d70a;
			uStack_8c = 0x3f6e147b;
			uVar12 = 0x3f1eb852;
			fStack_a0 = 0.45;
			uStack_90 = 0x3f1eb852;
			uStack_7c = 0x3ed70a3d;
			uStack_80 = 0x3f0f5c29;
			uStack_74 = 0x3f800000;
			uStack_98 = 0x3f800000;
			uVar10 = 0x3f570a3d;
		}
		else if (uVar5 == 3) {
			uVar9 = 0x3d8efa35;
			uVar13 = 0x3f0a3d71;
			uStack_88 = 0x3f800000;
			uStack_78 = 0x3f000000;
			fStack_a0 = 0.4;
			uStack_94 = 0x3f23d70a;
			uStack_9c = 0x3ec28f5c;
			uStack_98 = 0x3ee147ae;
			uStack_8c = 0x3f3851ec;
			uStack_84 = 0x3f051eb8;
			uVar12 = 0x3f3d70a4;
			uStack_7c = 0x3e9eb852;
			uVar11 = 0x3f666666;
			uVar10 = 0x3f333333;
			uStack_90 = 0x3f3d70a4;
			uStack_80 = 0x3ea3d70a;
			uStack_74 = 0x3f47ae14;
		}
		else if (uVar5 == 2) {
			uVar12 = 0x3f7ae148;
			uVar9 = 0x3f5f66f3;
			uVar11 = 0x3f800000;
			fStack_a0 = 0.4;
			fVar8 = fVar8 + -70.0;
			uStack_94 = 0x3f75c28f;
			uStack_9c = 0x3f5c28f6;
			uStack_84 = 0x3f6147ae;
			uStack_98 = 0x3f428f5c;
			uStack_74 = 0x3f800000;
			uStack_7c = 0x3f3851ec;
			uVar13 = 0x3f666666;
			uStack_80 = 0x3f23d70a;
			uStack_8c = 0x3f800000;
			uStack_88 = 0x3f800000;
			uStack_90 = 0x3f800000;
			uStack_78 = 0x3f6e147b;
			uVar10 = 0x3f800000;
		}
		else {
			uVar9 = 0x3f32b8c2;
			uVar11 = 0x3f147ae1;
			uStack_78 = 0x3e800000;
			fStack_a0 = 0.35;
			fVar8 = fVar8 + 150.0;
			uStack_94 = 0x3e4ccccd;
			uStack_9c = 0x3dcccccd;
			uStack_98 = 0x3dcccccd;
			uStack_90 = 0x3f666666;
			uStack_8c = 0x3f2e147b;
			uStack_88 = 0x3f19999a;
			uStack_84 = 0x3e851eb8;
			uVar12 = 0x3ecccccd;
			uStack_7c = 0x3e051eb8;
			uVar13 = 0x3e6147ae;
			uStack_80 = 0x3df5c28f;
			uStack_74 = 0x3eb851ec;
			uVar10 = uVar12;
		}
		func_0x05c33a10(fVar8 * 0.017453292,&fStack_6c,&fStack_70);
		func_0x05c33a10(uVar9,&uStack_64,&fStack_68);
		if (this.mat != null) {
			value.g = (float)uVar10;
			value.r = (float)uStack_74;
			value.a = 1.0;
			value.b = (float)uVar11;
			UnityEngine_Material.SetColor(this.mat,"_Lit",value);
			if (this.mat != null) {
				value_00.g = (float)uStack_78;
				value_00.r = (float)uVar13;
				value_00.a = 1.0;
				value_00.b = (float)uVar12;
				UnityEngine_Material.SetColor(this.mat,"_Body",value_00);
				if (this.mat != null) {
					value_01.g = (float)uStack_7c;
					value_01.r = (float)uStack_80;
					value_01.a = 1.0;
					value_01.b = (float)uStack_84;
					UnityEngine_Material.SetColor(this.mat,"_Shade",value_01);
					if (this.mat != null) {
						value_02.g = (float)uStack_8c;
						value_02.r = (float)uStack_88;
						value_02.a = 1.0;
						value_02.b = (float)uStack_90;
						UnityEngine_Material.SetColor(this.mat,"_Rim",value_02);
						if (this.mat != null) {
							value_03.g = (float)uStack_9c;
							value_03.r = (float)uStack_98;
							value_03.a = 1.0;
							value_03.b = (float)uStack_94;
							UnityEngine_Material.SetColor(this.mat,"_Haze",value_03);
							if (this.mat != null) {
								UnityEngine_Material.SetFloat(this.mat,"_HazeAmount",fStack_a0);
								if (this.mat != null) {
									value_04.x = fStack_68 * fStack_6c;
									value_04.z = fStack_68 * fStack_70;
									value_04.y = (float)uStack_64;
									value_04.w = 0.0;
									UnityEngine_Material.SetVector(this.mat,"_SunDir",value_04);
									pUVar4 = this.mat;
									if (pUVar4 != null) {
										iVar3 = UnityEngine_Shader.PropertyToID("_OutlineColor","_OutlineColor");
										lVar6 = pUVar4.m_CachedPtr;
										if (lVar6 != 0) {
											if (*(int *)&UnityEngine_Material_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											if (pcRam00000000063b8f98 == (code *)0x0) {
												pcRam00000000063b8f98 = (code *)func_0x02614fa0(&UNK_0116ad9c /* constant table: int[] {1953066581, 1735279993, 778399337, 1702125901} */);
											}
											(*pcRam00000000063b8f98)(lVar6,iVar3,&stack0xffffffffffffffc0);
											return;
										}
										FUN_05931ee8(pUVar4,0);
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02965e38:
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		bool bVar1;
		UnityEngine_Mesh_o *pUVar2;
		MethodInfo *extraout_x1;
		undefined8 uVar3;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		longlong lVar4;
		UnityEngine_Material_o *x;

		x = this.mat;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			UnityEngine_Object.Destroy(this.mat);
		}
		bVar1 = UnityEngine_Object.op_Inequality(this.mesh,null);
		if (bVar1) {
			pUVar2 = this.mesh;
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

	private void Update()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_Transform_o *pUVar2;
		float fVar3;
		UnityEngine_Quaternion_o value;
		UnityEngine_Vector3_o UStack_2c;

		pUVar2 = this.ring;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			pUVar2 = this.ring;
			fVar3 = UnityEngine_Time.get_time();
			UStack_2c.x = 0.0;
			UStack_2c.z = 0.0;
			UStack_2c.y = fVar3 * this.drift * 0.017453292;
			value = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_2c);
			if (pUVar2 == null) goto LAB_02965fc4;
			UnityEngine_Transform.set_localRotation(pUVar2,value);
		}
		bVar1 = UnityEngine_Object.op_Inequality(this.tod,null);
		if (bVar1) {
			if (this.tod == null) {
		LAB_02965fc4:
				ThrowNullReferenceException();
			}
			if (this.tod.applied != this.shownMode) {
				SunsetCourt_ToonClouds.Colour(this,method_00);
			}
		}
		return;
	}

	private void Build()
	{
		undefined1 auVar1 [12];
		undefined1 auVar2 [12];
		bool bVar3;
		uint uVar4;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Component_o *pUVar6;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		System_String_o *pSVar7;
		System_Random_o *pSVar8;
		System_Collections_Generic_List_Vector3__o *__this_02;
		System_Collections_Generic_List_Vector3__o *__this_03;
		System_Collections_Generic_List_Color__o *__this_04;
		System_Collections_Generic_List_int__o *__this_05;
		UnityEngine_Object_o *pUVar9;
		UnityEngine_MeshFilter_o *__this_06;
		UnityEngine_Renderer_o *__this_07;
		MethodInfo *in_x5;
		System_Random_c *pSVar10;
		Il2CppClass *__this_08;
		UnityEngine_Transform_o **ppUVar11;
		UnityEngine_Transform_o *__this_09;
		SunsetCourt_TimeOfDay_o *x;
		UnityEngine_Mesh_o **ppUVar12;
		int iVar13;
		float fVar14;
		double dVar15;
		double dVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Quaternion_o UVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o UVar22;
		float fStack_c4;
		UnityEngine_SceneManagement_Scene_o UStack_c0;
		System_Random_o *pSStack_b8;
		UnityEngine_Vector3_o UStack_ac;

		UStack_c0.m_Handle.m_Value.m_rawData = (UnityEngine_SceneManagement_SceneHandle_o)(UnityEngine_EntityId_o)0x0;
		pSStack_b8 = 0x0;
		pUVar5 = UnityEngine_Component.get_transform(this);
		if (pUVar5 != null) {
			UVar21 = UnityEngine_Transform.get_position(pUVar5);
			fVar18 = UVar21.z;
			fVar14 = UVar21.y;
			fVar17 = UVar21.x;
			if (*(int *)&JapanCourt_HoopRim_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			__this_08 = JapanCourt_HoopRim_TypeInfo.interfaceOffsets.interfaceType;
			if (__this_08 != null) {
				iVar13 = *(int *)&__this_08.namespaze;
				if (iVar13 < 2) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					pUVar9 =  UnityEngine_Object.FindAnyObjectByType<__Canon>( Method_UnityEngine_Object_FindAnyObjectByType<VRPlayerRig>__);
					bVar3 = UnityEngine_Object.op_Inequality(pUVar9,null);
					if (bVar3) {
						if ((pUVar9 == null) || (pUVar5 = UnityEngine_Component.get_transform(pUVar9), pUVar5 == null)) goto LAB_02965880;
						UVar21 = UnityEngine_Transform.get_position(pUVar5);
						fVar18 = UVar21.z;
						fVar14 = UVar21.y;
						fVar17 = UVar21.x;
					}
				}
				else {
					pUVar6 =  System_Collections_Generic_List<__Canon>.get_Item(__this_08,0, 0x0);
					if ((pUVar6 == null) || (pUVar5 = UnityEngine_Component.get_transform(pUVar6), pUVar5 == null)) goto LAB_02965880;
					UVar21 = UnityEngine_Transform.get_position(pUVar5);
					pUVar6 =  System_Collections_Generic_List<__Canon>.get_Item(__this_08,1, 0x0);
					if ((pUVar6 == null) || (pUVar5 = UnityEngine_Component.get_transform(pUVar6), pUVar5 == null)) goto LAB_02965880;
					UVar22 = UnityEngine_Transform.get_position(pUVar5);
					fVar17 = (UVar21.x + UVar22.x) * 0.5;
					fVar18 = (UVar21.z + UVar22.z) * 0.5;
					fVar14 = SunsetCourt_MiniCourt.get_RimHeight();
					fVar14 = (UVar21.y + UVar22.y) * 0.5 - fVar14;
				}
				__this_00 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(__this_00,"ToonClouds");
				if (__this_00 != null) {
					pUVar5 = UnityEngine_GameObject.get_transform(__this_00);
					ppUVar11 = &this.ring;
					*ppUVar11 = pUVar5;
					func_0x02614f88(ppUVar11,pUVar5);
					__this_09 = *ppUVar11;
					pUVar5 = UnityEngine_Component.get_transform(this);
					if (__this_09 != null) {
						UnityEngine_Transform.SetParent(__this_09,pUVar5,false);
						if (*ppUVar11 != null) {
							UVar21.y = fVar14;
							UVar21.x = fVar17;
							UVar21.z = fVar18;
							UnityEngine_Transform.set_position(*ppUVar11,UVar21);
							__this_01 = UnityEngine_Component.get_gameObject(this);
							if (__this_01 != null) {
								UStack_c0 = UnityEngine_GameObject.get_scene(__this_01);
								pSVar7 = UnityEngine_SceneManagement_Scene.get_name(&UStack_c0);
								if ((pSVar7 != null) && (pSVar7 = System_String.Replace(pSVar7,"_Quest",""), pSVar7 != null)) {
									uVar4 = (*(code *)(pSVar7.klass.vtable)._1_Finalize.method) (pSVar7,(pSVar7.klass.vtable)._2_GetHashCode.methodPtr);
									pSVar8 = func_0x02615454(System_Random_TypeInfo);
									System_Random.ctor(pSVar8,uVar4 & 0x7fffffff ^ 0x1c09);
									pSStack_b8 = pSVar8;
									func_0x02614f88(&pSStack_b8,pSVar8);
									__this_02 =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo);
									System_Collections_Generic_List<Vector3>.ctor(__this_02,  Method_System_Collections_Generic_List<Vector3>__ctor__);
									__this_03 =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo);
									System_Collections_Generic_List<Vector3>.ctor(__this_03,  Method_System_Collections_Generic_List<Vector3>__ctor__);
									__this_04 =  func_0x02615454(System_Collections_Generic_List<Color>_TypeInfo);
									System_Collections_Generic_List<Color>.ctor(__this_04,  Method_System_Collections_Generic_List<Color>__ctor__);
									__this_05 =  func_0x02615454(System_Collections_Generic_List<int>_TypeInfo);
									System_Collections_Generic_List<int>.ctor(__this_05, Method_System_Collections_Generic_List<int>__ctor__);
									x = this.tod;
									if ((1 < iVar13) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
										func_0x02615088();
									}
									bVar3 = UnityEngine_Object.op_Inequality(x,null);
									fStack_c4 = 0.0;
									if (bVar3) {
										if (this.tod == null) goto LAB_02965880;
										fStack_c4 = this.tod.sunAzimuth;
									}
									if (0 < this.count) {
										iVar13 = 0;
										do {
											if (pSStack_b8 == null) goto LAB_02965880;
											dVar15 = (double)(*(code *)(pSStack_b8.klass.vtable)._7_Next.method) (pSStack_b8, (pSStack_b8.klass.vtable)._8_NextDouble.methodPtr);
											fVar18 = (((float)dVar15 * 0.79999995 + 0.1 + (float)iVar13) / (float)this.count) * 360.0;
											fVar14 = (fStack_c4 - fVar18) - (float)(int)((fStack_c4 - fVar18) / 360.0) * 360.0;
											fVar17 = 0.0;
											if ((0.0 <= fVar14) && ((fVar17 = 360.0, 360.0 < fVar14 || (fVar17 = fVar14, 180.0 < fVar14)))) {
												fVar17 = fVar17 + -360.0;
											}
											if (ABS(fVar17) < 14.0) {
												fVar14 = (fVar18 - fStack_c4) - (float)(int)((fVar18 - fStack_c4) / 360.0) * 360.0;
												fVar17 = 0.0;
												if ((0.0 <= fVar14) && ((fVar17 = 360.0, 360.0 < fVar14 || (fVar17 = fVar14, 180.0 < fVar14)))) {
													fVar17 = fVar17 + -360.0;
												}
												fVar14 = -22.0;
												if (0.0 <= fVar17 + 0.01) {
													fVar14 = 22.0;
												}
												fVar18 = fVar18 + fVar14;
											}
											if (((pSStack_b8 == null) || (dVar15 = (double)(*(code *)(pSStack_b8.klass.vtable)._7_Next.method) (pSStack_b8, (pSStack_b8.klass.vtable)._8_NextDouble. methodPtr), pSStack_b8 == null)) || (dVar16 = (double)(*(code *)(pSStack_b8.klass.vtable)._7_Next.method) (pSStack_b8, (pSStack_b8.klass.vtable)._8_NextDouble. methodPtr), pSVar8 = pSStack_b8, pSStack_b8 == null)) goto LAB_02965880;
											fVar19 = (float)dVar16 * 12.0 + 8.0;
											fVar14 = (float)dVar15 * 190.0 + 170.0;
											fVar17 = (float)func_0x05c33b10(fVar19 * 0.017453292);
											pSVar10 = pSVar8.klass;
											dVar15 = (double)(*(code *)(pSVar10.vtable)._7_Next.method) (pSVar8,(pSVar10.vtable)._8_NextDouble.methodPtr);
											UStack_ac.y = fVar18 * 0.017453292;
											UStack_ac.x = 0.0;
											UStack_ac.z = 0.0;
											UVar20 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_ac);
											auVar1._4_4_ = fVar14;
											auVar1._0_4_ = fVar14 * fVar17;
											auVar1._8_4_ = 0;
											UVar21 = UnityEngine_Quaternion.op_Multiply(UVar20,(UnityEngine_Vector3_o)(auVar1 << 0x20));
											if (pSStack_b8 == null) goto LAB_02965880;
											dVar16 = (double)(*(code *)(pSStack_b8.klass.vtable)._7_Next.method) (pSStack_b8, (pSStack_b8.klass.vtable)._8_NextDouble.methodPtr);
											UStack_ac.x = 0.0;
											UStack_ac.z = 0.0;
											UStack_ac.y = (fVar18 + (float)dVar16 * 40.0 + -20.0) * 0.017453292;
											UVar20 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_ac);
											fVar18 = (fVar19 + -8.0) / 18.0;
											fVar17 = 0.0;
											if ((0.0 <= fVar18) && (fVar17 = fVar18, 1.0 < fVar18)) {
												fVar17 = 1.0;
											}
											SunsetCourt_ToonClouds.Cloud(__this_02,__this_03,__this_04,__this_05,UVar21,UVar20, (fVar14 / 260.0) * ((float)dVar15 * 0.6 + 0.75),1.0 - fVar17, pSStack_b8,in_x5);
											iVar13 = iVar13 + 1;
										} while (iVar13 < this.count);
									}
									iVar13 = 3;
									do {
										if ((pSStack_b8 == null) || (dVar15 = (double)(*(code *)(pSStack_b8.klass.vtable)._7_Next.method) (pSStack_b8, (pSStack_b8.klass.vtable)._8_NextDouble. methodPtr), pSStack_b8 == null)) goto LAB_02965880;
										dVar16 = (double)(*(code *)(pSStack_b8.klass.vtable)._7_Next.method) (pSStack_b8, (pSStack_b8.klass.vtable)._8_NextDouble.methodPtr);
										UStack_ac.y = ((float)dVar15 * 360.0 + 0.0) * 0.017453292;
										UStack_ac.x = 0.0;
										UStack_ac.z = 0.0;
										UVar20 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_ac);
										if (pSStack_b8 == null) goto LAB_02965880;
										dVar15 = (double)(*(code *)(pSStack_b8.klass.vtable)._7_Next.method) (pSStack_b8, (pSStack_b8.klass.vtable)._8_NextDouble.methodPtr);
										auVar2._4_4_ = (float)dVar16 * 60.0 + 60.0;
										auVar2._0_4_ = (float)dVar15 * 30.0 + 110.0;
										auVar2._8_4_ = 0;
										UVar21 = UnityEngine_Quaternion.op_Multiply(UVar20,(UnityEngine_Vector3_o)(auVar2 << 0x20));
										if (pSStack_b8 == null) goto LAB_02965880;
										dVar15 = (double)(*(code *)(pSStack_b8.klass.vtable)._7_Next.method) (pSStack_b8, (pSStack_b8.klass.vtable)._8_NextDouble.methodPtr);
										UStack_ac.x = 0.0;
										UStack_ac.z = 0.0;
										UStack_ac.y = ((float)dVar15 * 360.0 + 0.0) * 0.017453292;
										UVar20 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_ac);
										if (pSStack_b8 == null) goto LAB_02965880;
										dVar15 = (double)(*(code *)(pSStack_b8.klass.vtable)._7_Next.method) (pSStack_b8, (pSStack_b8.klass.vtable)._8_NextDouble.methodPtr);
										SunsetCourt_ToonClouds.Cloud(__this_02,__this_03,__this_04,__this_05,UVar21,UVar20, (float)dVar15 * 0.25 + 0.55,0.0,pSStack_b8,in_x5);
										iVar13 = iVar13 + -1;
									} while (iVar13 != 0);
									pUVar9 = func_0x02615454(UnityEngine_Mesh_TypeInfo);
									UnityEngine_Mesh.ctor(pUVar9);
									if (((pUVar9 != null) && (UnityEngine_Object.set_name(pUVar9,"ToonClouds"), __this_02 != null)) && (UnityEngine_Mesh.set_indexFormat(pUVar9,(uint)(65000 < __this_02._size)), this != null)) {
										ppUVar12 = &this.mesh;
										*ppUVar12 = pUVar9;
										func_0x02614f88(ppUVar12,pUVar9);
										if (*ppUVar12 != null) {
											UnityEngine_Mesh.SetVertices(*ppUVar12,__this_02);
											if (*ppUVar12 != null) {
												UnityEngine_Mesh.SetNormals(*ppUVar12,__this_03);
												if (*ppUVar12 != null) {
													UnityEngine_Mesh.SetColors(*ppUVar12,__this_04);
													if (*ppUVar12 != null) {
														UnityEngine_Mesh.SetTriangles(*ppUVar12,__this_05,0);
														if (*ppUVar12 != null) {
															UnityEngine_Mesh.RecalculateBounds(*ppUVar12);
															__this_06 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00, 

																										Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
															if (__this_06 != null) {
																UnityEngine_MeshFilter.set_sharedMesh(__this_06,*ppUVar12);
																__this_07 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00, 

																										Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
																if (__this_07 != null) {
																	UnityEngine_Renderer.set_sharedMaterial(__this_07,this.mat);
																	UnityEngine_Renderer.set_shadowCastingMode(__this_07,0);
																	UnityEngine_Renderer.set_receiveShadows(__this_07,false);
																	UnityEngine_Renderer.set_lightProbeUsage(__this_07,0);
																	UnityEngine_Renderer.set_reflectionProbeUsage(__this_07,0);
																	UnityEngine_Renderer.set_allowOcclusionWhenDynamic(__this_07,false);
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
					}
				}
			}
		}
		LAB_02965880:
		ThrowNullReferenceException();
	}

	private static void Cloud(List<Vector3> v, List<Vector3> n, List<Color> c, List<int> t, Vector3 at, Quaternion yaw, float size, float haze, Random rnd)
	{
		double dVar1;
		double dVar2;
		bool bVar3;
		bool bVar4;
		int iVar5;
		int iVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		double dVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float r;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o centre;
		UnityEngine_Vector3_o centre_00;
		UnityEngine_Vector3_o centre_01;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o point_00;
		System_Random_o *pSStack_38;

		fVar12 = at.z;
		fVar11 = at.y;
		fVar7 = at.x;
		pSStack_38 = rnd;
		func_0x02614f88(&pSStack_38,rnd);
		if ((pSStack_38 != null) && (iVar5 = (*(code *)(pSStack_38.klass.vtable)._5_Next.method) (pSStack_38,8,0xc,(pSStack_38.klass.vtable)._6_Next.methodPtr), pSStack_38 != null)) {
			dVar10 = (double)(*(code *)(pSStack_38.klass.vtable)._7_Next.method) (pSStack_38,(pSStack_38.klass.vtable)._8_NextDouble.methodPtr);
			fVar8 = ((float)dVar10 * 60.0 + 95.0) * size;
			if (0 < iVar5) {
				iVar6 = 0;
				do {
					fVar9 = 0.0;
					if (iVar5 != 1) {
						fVar9 = (float)iVar6 / (float)(iVar5 + -1);
						fVar9 = fVar9 + fVar9 + -1.0;
					}
					if ((((pSStack_38 == null) || (dVar10 = (double)(*(code *)(pSStack_38.klass.vtable)._7_Next.method) (pSStack_38, (pSStack_38.klass.vtable)._8_NextDouble.methodPtr), pSStack_38 == null)) || (dVar1 = (double)(*(code *)(pSStack_38.klass.vtable)._7_Next.method) (pSStack_38, (pSStack_38.klass.vtable)._8_NextDouble.methodPtr), pSStack_38 == null)) || (dVar2 = (double)(*(code *)(pSStack_38.klass.vtable)._7_Next.method) (pSStack_38, (pSStack_38.klass.vtable)._8_NextDouble.methodPtr), pSStack_38 == null)) goto LAB_0296662c;
					fVar13 = 1.0 - fVar9 * fVar9;
					r = (fVar13 * 0.42 + (float)dVar10 * 0.18 + 0.5) * 15.0 * size;
					dVar10 = (double)(*(code *)(pSStack_38.klass.vtable)._7_Next.method) (pSStack_38,(pSStack_38.klass.vtable)._8_NextDouble.methodPtr);
					fVar14 = fVar8 * fVar9 * 0.5 + ((float)dVar1 * 8.0 + -4.0) * size;
					fVar9 = ((float)dVar10 * 24.0 + -12.0) * size;
					fVar15 = fVar13 * 5.0 * size + r * ((float)dVar2 * 0.25 + 0.1);
					UVar16.y = fVar15;
					UVar16.x = fVar14;
					UVar16.z = fVar9;
					UVar16 = UnityEngine_Quaternion.op_Multiply(yaw,UVar16);
					if ((pSStack_38 == null) || (dVar10 = (double)(*(code *)(pSStack_38.klass.vtable)._7_Next.method) (pSStack_38, (pSStack_38.klass.vtable)._8_NextDouble.methodPtr), pSStack_38 == null)) goto LAB_0296662c;
					dVar1 = (double)(*(code *)(pSStack_38.klass.vtable)._7_Next.method) (pSStack_38,(pSStack_38.klass.vtable)._8_NextDouble.methodPtr);
					centre.y = fVar11 + UVar16.y;
					centre.x = fVar7 + UVar16.x;
					centre.z = fVar12 + UVar16.z;
					SunsetCourt_ToonClouds.Puff(v,n,c,t,centre,r,fVar11 - ((float)dVar10 * 2.5 + 0.0) * size,(float)dVar1 + 0.0, haze,rnd);
					if (0.6 < fVar13) {
						if (pSStack_38 == null) goto LAB_0296662c;
						dVar10 = (double)(*(code *)(pSStack_38.klass.vtable)._7_Next.method) (pSStack_38,(pSStack_38.klass.vtable)._8_NextDouble.methodPtr);
						if (dVar10 < 0.5) {
							if (((pSStack_38 == null) || (dVar10 = (double)(*(code *)(pSStack_38.klass.vtable)._7_Next.method) (pSStack_38, (pSStack_38.klass.vtable)._8_NextDouble.methodPtr), pSStack_38 == null)) || (dVar1 = (double)(*(code *)(pSStack_38.klass.vtable)._7_Next.method) (pSStack_38, (pSStack_38.klass.vtable)._8_NextDouble.methodPtr), pSStack_38 == null)) goto LAB_0296662c;
							dVar2 = (double)(*(code *)(pSStack_38.klass.vtable)._7_Next.method) (pSStack_38, (pSStack_38.klass.vtable)._8_NextDouble.methodPtr);
							point.y = r * 0.75 + fVar15;
							point.x = fVar14 + ((float)dVar1 * 12.0 + -6.0) * size;
							point.z = fVar9 + ((float)dVar2 * 10.0 + -5.0) * size;
							UVar16 = UnityEngine_Quaternion.op_Multiply(yaw,point);
							if ((pSStack_38 == null) || (dVar1 = (double)(*(code *)(pSStack_38.klass.vtable)._7_Next.method) (pSStack_38, (pSStack_38.klass.vtable)._8_NextDouble.methodPtr), pSStack_38 == null)) goto LAB_0296662c;
							dVar2 = (double)(*(code *)(pSStack_38.klass.vtable)._7_Next.method) (pSStack_38, (pSStack_38.klass.vtable)._8_NextDouble.methodPtr);
							centre_00.y = fVar11 + UVar16.y;
							centre_00.x = fVar7 + UVar16.x;
							centre_00.z = fVar12 + UVar16.z;
							SunsetCourt_ToonClouds.Puff(v,n,c,t,centre_00,r * ((float)dVar10 * 0.17000002 + 0.55), fVar11 + ((float)dVar1 + (float)dVar1 + 1.0) * size,(float)dVar2 + 0.0,haze, rnd);
						}
					}
					iVar6 = iVar6 + 1;
				} while (iVar5 != iVar6);
			}
			bVar3 = true;
			while (pSStack_38 != null) {
				dVar10 = (double)(*(code *)(pSStack_38.klass.vtable)._7_Next.method) (pSStack_38,(pSStack_38.klass.vtable)._8_NextDouble.methodPtr);
				fVar13 = (float)dVar10 * 0.29999995 + 0.85;
				fVar9 = -fVar13;
				if (!bVar3) {
					fVar9 = fVar13;
				}
				if ((pSStack_38 == null) || (dVar10 = (double)(*(code *)(pSStack_38.klass.vtable)._7_Next.method) (pSStack_38,(pSStack_38.klass.vtable)._8_NextDouble.methodPtr), pSStack_38 == null)) break;
				fVar13 = ((float)dVar10 * 3.0 + 6.0) * size;
				dVar10 = (double)(*(code *)(pSStack_38.klass.vtable)._7_Next.method) (pSStack_38,(pSStack_38.klass.vtable)._8_NextDouble.methodPtr);
				point_00.y = fVar13 * 0.3;
				point_00.x = fVar8 * fVar9 * 0.5;
				point_00.z = ((float)dVar10 * 16.0 + -8.0) * size;
				UVar16 = UnityEngine_Quaternion.op_Multiply(yaw,point_00);
				if ((pSStack_38 == null) || (dVar10 = (double)(*(code *)(pSStack_38.klass.vtable)._7_Next.method) (pSStack_38,(pSStack_38.klass.vtable)._8_NextDouble.methodPtr), pSStack_38 == null)) break;
				dVar1 = (double)(*(code *)(pSStack_38.klass.vtable)._7_Next.method) (pSStack_38,(pSStack_38.klass.vtable)._8_NextDouble.methodPtr);
				centre_01.y = fVar11 + UVar16.y;
				centre_01.x = fVar7 + UVar16.x;
				centre_01.z = fVar12 + UVar16.z;
				SunsetCourt_ToonClouds.Puff(v,n,c,t,centre_01,fVar13,fVar11 + ((float)dVar10 + (float)dVar10 + 0.5) * size, (float)dVar1 + 0.0,haze,rnd);
				bVar4 = !bVar3;
				bVar3 = false;
				if (bVar4) {
					return;
				}
			}
		}
		LAB_0296662c:
		ThrowNullReferenceException();
	}

	private static void Puff(List<Vector3> v, List<Vector3> n, List<Color> c, List<int> t, Vector3 centre, float r, float baseY, float tone, float haze)
	{
		int iVar1;
		int iVar2;
		uint uVar3;
		MethodInfo *pMVar4;
		float fVar5;
		float fVar6;
		Il2CppRuntimeInterfaceOffsetPair *pIVar7;
		UnityEngine_Vector3_array *pUVar8;
		UnityEngine_Color_array *pUVar9;
		System_Int32_array *pSVar10;
		int iVar11;
		int iVar12;
		int iVar13;
		float t_00;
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
		UnityEngine_Vector3_o item;
		UnityEngine_Color_o item_00;
		float fStack_c8;
		float fStack_c4;
		float fStack_c0;
		float fStack_bc;
		UnityEngine_Vector3_o UStack_b8;
		UnityEngine_Vector3_o UStack_ac;

		if (v != null) {
			iVar13 = v._size;
			iVar11 = 0;
			do {
				func_0x05c33a10(((float)iVar11 / 6.0) * 3.1415927,&fStack_bc,&fStack_c0);
				fVar6 = fStack_bc;
				fVar5 = fStack_c0;
				iVar12 = 0;
				fVar20 = centre.y + fStack_c0 * 0.86 * r;
				fVar16 = (baseY - fVar20) / (r * 0.5);
				fVar14 = 1.0;
				if (fVar16 <= 1.0) {
					fVar14 = fVar16;
				}
				fVar17 = baseY + (baseY - fVar20) * -0.12;
				t_00 = 0.0;
				if (0.0 <= fVar16) {
					t_00 = fVar14;
				}
				do {
					fVar14 = ((float)iVar12 / 10.0) * 3.1415927;
					func_0x05c33a10(fVar14 + fVar14,&fStack_c4,&fStack_c8);
					fVar22 = fVar6 * fStack_c4;
					fVar18 = fVar6 * fStack_c8;
					fVar14 = fVar20;
					fVar16 = fVar5;
					fVar19 = fVar22;
					fVar21 = fVar18;
					if (fVar20 < baseY) {
						UStack_ac.y = fVar5;
						UStack_b8._0_8_ = *(undefined8 *) ((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType + 4);
						UStack_b8.z = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].field_0xc;
						UStack_ac.x = fVar18;
						UStack_ac.z = fVar22;
						UVar23 = UnityEngine_Vector3.Internal_Slerp(&UStack_ac,&UStack_b8,t_00);
						fVar19 = UVar23.z;
						fVar16 = UVar23.y;
						fVar21 = UVar23.x;
						if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						fVar15 = SQRT(fVar19 * fVar19 + fVar21 * fVar21 + fVar16 * fVar16);
						fVar14 = fVar17;
						if (fVar15 <= 1e-05) {
							pIVar7 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
							fVar21 = *(float *)&pIVar7.interfaceType;
							fVar16 = *(float *)((long)&pIVar7.interfaceType + 4);
							fVar19 = (float)pIVar7.offset;
						}
						else {
							fVar21 = fVar21 / fVar15;
							fVar16 = fVar16 / fVar15;
							fVar19 = fVar19 / fVar15;
						}
					}
					pMVar4 = Method_System_Collections_Generic_List<Vector3>_Add__;
					pUVar8 = v._items;
					v._version = v._version + 1;
					if (pUVar8 == null) goto LAB_02966cf4;
					uVar3 = v._size;
					UVar23.x = centre.x + fVar18 * r;
					UVar23.z = centre.z + fVar22 * r;
					if (uVar3 < (uint)pUVar8.Length) {
						v._size = uVar3 + 1;
						if ((uint)pUVar8.Length <= uVar3) goto LAB_02966cf8;
						pUVar8[(int)uVar3].x = UVar23.x;
						pUVar8[(int)uVar3].y = fVar14;
						pUVar8[(int)uVar3].z = UVar23.z;
					}
					else {
						UVar23.y = fVar14;
						System_Collections_Generic_List<Vector3>.AddWithResize(v,UVar23,*(MethodInfo_35C4B08 **)(*(long *)(pMVar4 + 0x38) + 0x58));
					}
					pMVar4 = Method_System_Collections_Generic_List<Vector3>_Add__;
					if (n == null) goto LAB_02966cf4;
					pUVar8 = n._items;
					n._version = n._version + 1;
					if (pUVar8 == null) goto LAB_02966cf4;
					uVar3 = n._size;
					if (uVar3 < (uint)pUVar8.Length) {
						n._size = uVar3 + 1;
						if ((uint)pUVar8.Length <= uVar3) goto LAB_02966cf8;
						pUVar8[(int)uVar3].x = fVar21;
						pUVar8[(int)uVar3].y = fVar16;
						pUVar8[(int)uVar3].z = fVar19;
					}
					else {
						item.y = fVar16;
						item.x = fVar21;
						item.z = fVar19;
						System_Collections_Generic_List<Vector3>.AddWithResize(n,item,*(MethodInfo_35C4B08 **)(*(long *)(pMVar4 + 0x38) + 0x58));
					}
					pMVar4 = Method_System_Collections_Generic_List<Color>_Add__;
					if (c == null) goto LAB_02966cf4;
					pUVar9 = c._items;
					c._version = c._version + 1;
					if (pUVar9 == null) goto LAB_02966cf4;
					uVar3 = c._size;
					if (uVar3 < (uint)pUVar9.Length) {
						c._size = uVar3 + 1;
						if ((uint)pUVar9.Length <= uVar3) goto LAB_02966cf8;
						pUVar9[(int)uVar3].r = tone;
						pUVar9[(int)uVar3].g = haze;
						pUVar9[(int)uVar3].b = 0.0;
						pUVar9[(int)uVar3].a = 1.0;
					}
					else {
						item_00.g = haze;
						item_00.r = tone;
						item_00.b = 0.0;
						item_00.a = 1.0;
						System_Collections_Generic_List<Color>.AddWithResize(c,item_00,*(MethodInfo_34A2A74 **)(*(long *)(pMVar4 + 0x38) + 0x58));
					}
					iVar12 = iVar12 + 1;
				} while (iVar12 != 0xb);
				iVar11 = iVar11 + 1;
			} while (iVar11 != 7);
			if (t != null) {
				iVar11 = 0;
				do {
					iVar12 = 0;
					do {
						pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar10 = t._items;
						t._version = t._version + 1;
						if (pSVar10 == null) goto LAB_02966cf4;
						uVar3 = t._size;
						iVar2 = iVar13 + iVar12;
						if (uVar3 < (uint)pSVar10.Length) {
							t._size = uVar3 + 1;
							if ((uint)pSVar10.Length <= uVar3) {
		LAB_02966cf8:
								ThrowIndexOutOfRangeException();
							}
							pSVar10[(int)uVar3] = iVar2;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(t,iVar2,*(MethodInfo_34DA930 **)(*(long *)(pMVar4 + 0x38) + 0x58));
						}
						pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar10 = t._items;
						t._version = t._version + 1;
						if (pSVar10 == null) goto LAB_02966cf4;
						uVar3 = t._size;
						iVar1 = iVar13 + iVar12 + 1;
						if (uVar3 < (uint)pSVar10.Length) {
							t._size = uVar3 + 1;
							if ((uint)pSVar10.Length <= uVar3) goto LAB_02966cf8;
							pSVar10[(int)uVar3] = iVar1;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(t,iVar1,*(MethodInfo_34DA930 **)(*(long *)(pMVar4 + 0x38) + 0x58));
						}
						pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar10 = t._items;
						t._version = t._version + 1;
						if (pSVar10 == null) goto LAB_02966cf4;
						uVar3 = t._size;
						iVar2 = iVar2 + 0xb;
						if (uVar3 < (uint)pSVar10.Length) {
							t._size = uVar3 + 1;
							if ((uint)pSVar10.Length <= uVar3) goto LAB_02966cf8;
							pSVar10[(int)uVar3] = iVar2;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(t,iVar2,*(MethodInfo_34DA930 **)(*(long *)(pMVar4 + 0x38) + 0x58));
						}
						pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar10 = t._items;
						t._version = t._version + 1;
						if (pSVar10 == null) goto LAB_02966cf4;
						uVar3 = t._size;
						if (uVar3 < (uint)pSVar10.Length) {
							t._size = uVar3 + 1;
							if ((uint)pSVar10.Length <= uVar3) goto LAB_02966cf8;
							pSVar10[(int)uVar3] = iVar1;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(t,iVar1,*(MethodInfo_34DA930 **)(*(long *)(pMVar4 + 0x38) + 0x58));
						}
						pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar10 = t._items;
						t._version = t._version + 1;
						if (pSVar10 == null) goto LAB_02966cf4;
						uVar3 = t._size;
						iVar1 = iVar13 + iVar12 + 0xc;
						if (uVar3 < (uint)pSVar10.Length) {
							t._size = uVar3 + 1;
							if ((uint)pSVar10.Length <= uVar3) goto LAB_02966cf8;
							pSVar10[(int)uVar3] = iVar1;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(t,iVar1,*(MethodInfo_34DA930 **)(*(long *)(pMVar4 + 0x38) + 0x58));
						}
						pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar10 = t._items;
						t._version = t._version + 1;
						if (pSVar10 == null) goto LAB_02966cf4;
						uVar3 = t._size;
						if (uVar3 < (uint)pSVar10.Length) {
							t._size = uVar3 + 1;
							if ((uint)pSVar10.Length <= uVar3) goto LAB_02966cf8;
							pSVar10[(int)uVar3] = iVar2;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(t,iVar2,*(MethodInfo_34DA930 **)(*(long *)(pMVar4 + 0x38) + 0x58));
						}
						iVar12 = iVar12 + 1;
					} while (iVar12 != 10);
					iVar11 = iVar11 + 1;
					iVar13 = iVar13 + 0xb;
					if (iVar11 == 6) {
						return;
					}
				} while( true );
			}
		}
		LAB_02966cf4:
		ThrowNullReferenceException();
	}

	private void Colour()
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		SunsetCourt_TimeOfDay_o *pSVar4;
		MethodInfo *extraout_x1;
		uint uVar5;
		UnityEngine_Material_o *pUVar6;
		long lVar7;
		float fVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		UnityEngine_Color_o value;
		UnityEngine_Color_o value_00;
		UnityEngine_Color_o value_01;
		UnityEngine_Color_o value_02;
		UnityEngine_Color_o value_03;
		UnityEngine_Vector4_o value_04;
		float fStack_a0;
		undefined4 uStack_9c;
		undefined4 uStack_98;
		undefined4 uStack_94;
		undefined4 uStack_90;
		undefined4 uStack_8c;
		undefined4 uStack_88;
		undefined4 uStack_84;
		undefined4 uStack_80;
		undefined4 uStack_7c;
		undefined4 uStack_78;
		undefined4 uStack_74;
		float fStack_70;
		float fStack_6c;
		float fStack_68;
		undefined4 uStack_64;

		pUVar6 = this.mat;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar6,null);
		if (bVar2) {
			return;
		}
		bVar2 = UnityEngine_Object.op_Inequality(this.tod,null);
		pSVar4 = this.tod;
		if (bVar2) {
			if (pSVar4 == null) goto LAB_02965e38;
			uVar5 = pSVar4.applied;
			if (2 < (int)uVar5) {
				uVar5 = 3;
			}
			uVar5 = uVar5 & ((int)uVar5 >> 0x1f ^ 0xffffffffU);
		}
		else {
			uVar5 = 1;
		}
		bVar2 = UnityEngine_Object.op_Inequality(pSVar4,null);
		pSVar4 = this.tod;
		uVar1 = uVar5;
		if (bVar2) {
			if (pSVar4 == null) goto LAB_02965e38;
			uVar1 = pSVar4.applied;
		}
		this.shownMode = uVar1;
		bVar2 = UnityEngine_Object.op_Inequality(pSVar4,null);
		fVar8 = 0.0;
		if (bVar2) {
			if (this.tod == null) goto LAB_02965e38;
			fVar8 = this.tod.sunAzimuth;
		}
		if (uVar5 == 1) {
			uVar11 = 0x3f23d70a;
			uVar9 = 0x3e0efa35;
			uVar13 = 0x3f7ae148;
			uStack_78 = 0x3f23d70a;
			uStack_88 = 0x3f800000;
			uStack_84 = 0x3f23d70a;
			uStack_94 = 0x3f051eb8;
			uStack_9c = 0x3f23d70a;
			uStack_8c = 0x3f6e147b;
			uVar12 = 0x3f1eb852;
			fStack_a0 = 0.45;
			uStack_90 = 0x3f1eb852;
			uStack_7c = 0x3ed70a3d;
			uStack_80 = 0x3f0f5c29;
			uStack_74 = 0x3f800000;
			uStack_98 = 0x3f800000;
			uVar10 = 0x3f570a3d;
		}
		else if (uVar5 == 3) {
			uVar9 = 0x3d8efa35;
			uVar13 = 0x3f0a3d71;
			uStack_88 = 0x3f800000;
			uStack_78 = 0x3f000000;
			fStack_a0 = 0.4;
			uStack_94 = 0x3f23d70a;
			uStack_9c = 0x3ec28f5c;
			uStack_98 = 0x3ee147ae;
			uStack_8c = 0x3f3851ec;
			uStack_84 = 0x3f051eb8;
			uVar12 = 0x3f3d70a4;
			uStack_7c = 0x3e9eb852;
			uVar11 = 0x3f666666;
			uVar10 = 0x3f333333;
			uStack_90 = 0x3f3d70a4;
			uStack_80 = 0x3ea3d70a;
			uStack_74 = 0x3f47ae14;
		}
		else if (uVar5 == 2) {
			uVar12 = 0x3f7ae148;
			uVar9 = 0x3f5f66f3;
			uVar11 = 0x3f800000;
			fStack_a0 = 0.4;
			fVar8 = fVar8 + -70.0;
			uStack_94 = 0x3f75c28f;
			uStack_9c = 0x3f5c28f6;
			uStack_84 = 0x3f6147ae;
			uStack_98 = 0x3f428f5c;
			uStack_74 = 0x3f800000;
			uStack_7c = 0x3f3851ec;
			uVar13 = 0x3f666666;
			uStack_80 = 0x3f23d70a;
			uStack_8c = 0x3f800000;
			uStack_88 = 0x3f800000;
			uStack_90 = 0x3f800000;
			uStack_78 = 0x3f6e147b;
			uVar10 = 0x3f800000;
		}
		else {
			uVar9 = 0x3f32b8c2;
			uVar11 = 0x3f147ae1;
			uStack_78 = 0x3e800000;
			fStack_a0 = 0.35;
			fVar8 = fVar8 + 150.0;
			uStack_94 = 0x3e4ccccd;
			uStack_9c = 0x3dcccccd;
			uStack_98 = 0x3dcccccd;
			uStack_90 = 0x3f666666;
			uStack_8c = 0x3f2e147b;
			uStack_88 = 0x3f19999a;
			uStack_84 = 0x3e851eb8;
			uVar12 = 0x3ecccccd;
			uStack_7c = 0x3e051eb8;
			uVar13 = 0x3e6147ae;
			uStack_80 = 0x3df5c28f;
			uStack_74 = 0x3eb851ec;
			uVar10 = uVar12;
		}
		func_0x05c33a10(fVar8 * 0.017453292,&fStack_6c,&fStack_70);
		func_0x05c33a10(uVar9,&uStack_64,&fStack_68);
		if (this.mat != null) {
			value.g = (float)uVar10;
			value.r = (float)uStack_74;
			value.a = 1.0;
			value.b = (float)uVar11;
			UnityEngine_Material.SetColor(this.mat,"_Lit",value);
			if (this.mat != null) {
				value_00.g = (float)uStack_78;
				value_00.r = (float)uVar13;
				value_00.a = 1.0;
				value_00.b = (float)uVar12;
				UnityEngine_Material.SetColor(this.mat,"_Body",value_00);
				if (this.mat != null) {
					value_01.g = (float)uStack_7c;
					value_01.r = (float)uStack_80;
					value_01.a = 1.0;
					value_01.b = (float)uStack_84;
					UnityEngine_Material.SetColor(this.mat,"_Shade",value_01);
					if (this.mat != null) {
						value_02.g = (float)uStack_8c;
						value_02.r = (float)uStack_88;
						value_02.a = 1.0;
						value_02.b = (float)uStack_90;
						UnityEngine_Material.SetColor(this.mat,"_Rim",value_02);
						if (this.mat != null) {
							value_03.g = (float)uStack_9c;
							value_03.r = (float)uStack_98;
							value_03.a = 1.0;
							value_03.b = (float)uStack_94;
							UnityEngine_Material.SetColor(this.mat,"_Haze",value_03);
							if (this.mat != null) {
								UnityEngine_Material.SetFloat(this.mat,"_HazeAmount",fStack_a0);
								if (this.mat != null) {
									value_04.x = fStack_68 * fStack_6c;
									value_04.z = fStack_68 * fStack_70;
									value_04.y = (float)uStack_64;
									value_04.w = 0.0;
									UnityEngine_Material.SetVector(this.mat,"_SunDir",value_04);
									pUVar6 = this.mat;
									if (pUVar6 != null) {
										iVar3 = UnityEngine_Shader.PropertyToID("_OutlineColor","_OutlineColor");
										lVar7 = pUVar6.m_CachedPtr;
										if (lVar7 != 0) {
											if (*(int *)&UnityEngine_Material_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											if (pcRam00000000063b8f98 == (code *)0x0) {
												pcRam00000000063b8f98 = (code *)func_0x02614fa0(&UNK_0116ad9c /* constant table: int[] {1953066581, 1735279993, 778399337, 1702125901} */);
											}
											(*pcRam00000000063b8f98)(lVar7,iVar3,&stack0xffffffffffffffc0);
											return;
										}
										FUN_05931ee8(pUVar6,0);
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02965e38:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.count = 0xc;
		this.drift = 0.22;
		this.shownMode = -2;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	[CompilerGenerated]
	internal static float <Build>g__R|11_0(float a, float b, ref ToonClouds.<>c__DisplayClass11_0 )
	{
		double dVar1;

		param_3 = (long *)*param_3;
		if (param_3 != (long *)0x0) {
			dVar1 = (double)(**(code **)(*param_3 + 0x1b0))(param_3,*(undefined8 *)(*param_3 + 0x1b8));
			return (param_2 - param_1) * (float)dVar1 + param_1;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static float <Cloud>g__R|12_0(float a, float b, ref ToonClouds.<>c__DisplayClass12_0 )
	{
		double dVar1;

		param_3 = (long *)*param_3;
		if (param_3 != (long *)0x0) {
			dVar1 = (double)(**(code **)(*param_3 + 0x1b0))(param_3,*(undefined8 *)(*param_3 + 0x1b8));
			return (param_2 - param_1) * (float)dVar1 + param_1;
		}
		ThrowNullReferenceException();
	}
}

