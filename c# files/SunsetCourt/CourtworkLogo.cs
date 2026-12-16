// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct CourtworkLogo.Blade // TypeDefIndex: 1992
{
	// Fields
	public float a0; // 0x0
	public float sweep; // 0x4
	public float r0; // 0x8
	public float r1; // 0xC
	public float w; // 0x10
	public float h; // 0x14
	public float tx; // 0x18
	public float ty; // 0x1C
	public float z; // 0x20
	public bool silver; // 0x24
}

// Namespace: SunsetCourt
[ExecuteAlways]
public class CourtworkLogo : MonoBehaviour // TypeDefIndex: 1993
{
	// Fields
	public Mesh ballMesh; // 0x20
	public Material ballMaterial; // 0x28
	public Material blackMaterial; // 0x30
	public Material silverMaterial; // 0x38
	[Tooltip("Ball radius in metres; the blades scale with it.")]
	public float radius; // 0x40
	public bool idleSpin; // 0x44
	[CompilerGenerated]
	private Transform <Ball>k__BackingField; // 0x48
	[CompilerGenerated]
	private Transform[] <Ribbons>k__BackingField; // 0x50
	[CompilerGenerated]
	private Quaternion[] <RibbonRest>k__BackingField; // 0x58
	public static readonly Quaternion BallRest; // 0x0
	private static readonly CourtworkLogo.Blade[] Blades; // 0x10

	// Properties
	public Transform Ball { get; set; }
	public Transform[] Ribbons { get; set; }
	public Quaternion[] RibbonRest { get; set; }
	public static int BladeCount { get; }

	// Methods

	[CompilerGenerated]
	public Transform get_Ball()
	{
		return this._Ball_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Ball(Transform value)
	{
		UnityEngine_Transform_o **ppUVar1;

		ppUVar1 = &this._Ball_k__BackingField;
		*ppUVar1 = value;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)ppUVar1 >> 0xc & 0x3f), ((ulong)ppUVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	[CompilerGenerated]
	public Transform[] get_Ribbons()
	{
		return this._Ribbons_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Ribbons(Transform[] value)
	{
		UnityEngine_Transform_array **ppUVar1;

		ppUVar1 = &this._Ribbons_k__BackingField;
		*ppUVar1 = value;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)ppUVar1 >> 0xc & 0x3f), ((ulong)ppUVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	[CompilerGenerated]
	public Quaternion[] get_RibbonRest()
	{
		return this._RibbonRest_k__BackingField;
	}

	[CompilerGenerated]
	private void set_RibbonRest(Quaternion[] value)
	{
		UnityEngine_Quaternion_array **ppUVar1;

		ppUVar1 = &this._RibbonRest_k__BackingField;
		*ppUVar1 = value;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)ppUVar1 >> 0xc & 0x3f), ((ulong)ppUVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	public static int get_BladeCount()
	{
		Il2CppClass *pIVar1;

		if (*(int *)&SunsetCourt_CourtworkLogo_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar1 = SunsetCourt_CourtworkLogo_TypeInfo.interfaceOffsets[1].interfaceType;
		if (pIVar1 != null) {
			return *(int *)&pIVar1.namespaze;
		}
		ThrowNullReferenceException();
	}

	public static Mesh MakeBlade(int i, float ballRadius)
	{
		UnityEngine_Mesh_o *pUVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Il2CppClass *pIVar2;
		undefined1 auStack_60 [48];

		if (*(int *)&SunsetCourt_CourtworkLogo_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method = extraout_x1_00;
		}
		pIVar2 = SunsetCourt_CourtworkLogo_TypeInfo.interfaceOffsets[1].interfaceType;
		if (pIVar2 != null) {
			if ((uint)i < *(uint *)&pIVar2.namespaze) {
				auStack_60._8_8_ = *(undefined8 *)((long)&pIVar2.byval_arg + (long)i * 0x28 + 8);
				auStack_60._0_8_ = *(undefined8 *)((long)&pIVar2.byval_arg + (long)i * 0x28);
				auStack_60._24_8_ = *(undefined8 *)((long)&pIVar2.this_arg + (long)i * 0x28 + 8);
				auStack_60._16_8_ = *(undefined8 *)((long)&pIVar2.this_arg + (long)i * 0x28);
				auStack_60._32_8_ = (&pIVar2.element_class)[(long)i * 5];
				pUVar1 = SunsetCourt_CourtworkLogo.BladeMesh(auStack_60,ballRadius,method);
				return pUVar1;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public static Quaternion BladeTilt(int i)
	{
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar1;
		undefined8 uVar2;
		UnityEngine_Quaternion_o UVar3;
		UnityEngine_Vector3_o UStack_30;

		if (*(int *)&SunsetCourt_CourtworkLogo_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_CourtworkLogo_TypeInfo,method);
		}
		pIVar1 = SunsetCourt_CourtworkLogo_TypeInfo.interfaceOffsets[1].interfaceType;
		if (pIVar1 != null) {
			if ((uint)i < *(uint *)&pIVar1.namespaze) {
				uVar2 = *(undefined8 *)((long)&pIVar1.this_arg + (long)i * 0x28 + 8);
				UStack_30.z = 0.0;
				UStack_30.y = (float)((ulong)uVar2 >> 0x20) * 0.017453292;
				UStack_30.x = (float)uVar2 * 0.017453292;
				UVar3 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_30);
				return UVar3;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public static bool BladeIsSilver(int i)
	{
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar1;

		if (*(int *)&SunsetCourt_CourtworkLogo_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_CourtworkLogo_TypeInfo,method);
		}
		pIVar1 = SunsetCourt_CourtworkLogo_TypeInfo.interfaceOffsets[1].interfaceType;
		if (pIVar1 != null) {
			if ((uint)i < *(uint *)&pIVar1.namespaze) {
				return (bool)*(undefined1 *)((long)&pIVar1.element_class + (long)i * 0x28 + 4);
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	private void OnEnable()
	{
		uint uVar1;
		int iVar2;
		undefined1 auVar3 [12];
		bool bVar4;
		bool bVar5;
		bool bVar6;
		int index;
		UnityEngine_Object_o *pUVar7;
		UnityEngine_GameObject_o *pUVar8;
		UnityEngine_Transform_o *pUVar9;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_MeshFilter_o *pUVar10;
		UnityEngine_Renderer_o *pUVar11;
		UnityEngine_Transform_array *pUVar12;
		UnityEngine_Quaternion_array *pUVar13;
		System_String_o *pSVar14;
		UnityEngine_Mesh_o *value;
		long lVar15;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Il2CppRuntimeInterfaceOffsetPair *pIVar16;
		Il2CppClass *pIVar17;
		UnityEngine_Transform_o *pUVar18;
		UnityEngine_Quaternion_array **ppUVar19;
		long lVar20;
		float fVar21;
		undefined8 uVar22;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Quaternion_o value_02;
		SunsetCourt_CourtworkLogo_Blade_o SStack_100;
		UnityEngine_Bounds_o UStack_d8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		uint uStack_94;

		pUVar18 = this._Ball_k__BackingField;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar5 = UnityEngine_Object.op_Equality(pUVar18,null);
		if (!bVar5) {
			return;
		}
		uStack_94 = 0;
		uStack_c0._0_4_ = 0.0;
		uStack_c0._4_4_ = 0.0;
		uStack_b8._0_4_ = 0.0;
		uStack_b8._4_4_ = 0.0;
		uStack_b0._0_4_ = 0.0;
		uStack_b0._4_4_ = 0.0;
		pUVar18 = UnityEngine_Component.get_transform(this);
		if (pUVar18 != null) {
			index = UnityEngine_Transform.get_childCount(pUVar18);
			iVar2 = index + -1;
			if (-1 < iVar2) {
				bVar5 = false;
				bVar4 = false;
				do {
					pUVar18 = UnityEngine_Component.get_transform(this);
					if (pUVar18 == null) goto LAB_029f5de8;
					index = index + -1;
					pUVar18 = UnityEngine_Transform.GetChild(pUVar18,index);
					if (pUVar18 == null) goto LAB_029f5de8;
					pUVar7 =  UnityEngine_Component.get_gameObject(pUVar18);
					if (!bVar5) {
						if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar5 = true;
					}
					bVar6 = UnityEngine_Application.get_isPlaying();
					if (bVar6) {
						if (!bVar4) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar4 = true;
						}
						UnityEngine_Object.Destroy(pUVar7);
					}
					else {
						if (!bVar4) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar4 = true;
						}
						UnityEngine_Object.DestroyImmediate(pUVar7);
					}
				} while (0 < index);
			}
			pUVar8 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar8,"Ball");
			if (pUVar8 != null) {
				pUVar18 = UnityEngine_GameObject.get_transform(pUVar8);
				pUVar9 = UnityEngine_Component.get_transform(this);
				if (pUVar18 != null) {
					UnityEngine_Transform.SetParent(pUVar18,pUVar9,false);
					pUVar18 = UnityEngine_GameObject.get_transform(pUVar8);
					if (*(int *)&SunsetCourt_CourtworkLogo_TypeInfo.field_0xdc == 0) {
						func_0x02615088(SunsetCourt_CourtworkLogo_TypeInfo);
					}
					if (pUVar18 != null) {
						UnityEngine_Transform.set_localRotation(pUVar18,* SunsetCourt_CourtworkLogo_TypeInfo.interfaceOffsets);
						pUVar7 = this.ballMesh;
						if ((iVar2 < 0) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
							func_0x02615088();
						}
						bVar5 = UnityEngine_Object.op_Inequality(pUVar7,null);
						if (bVar5) {
							__this_00 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(__this_00,"Mesh");
							if (__this_00 == null) goto LAB_029f5de8;
							pUVar18 = UnityEngine_GameObject.get_transform(__this_00);
							pUVar9 = UnityEngine_GameObject.get_transform(pUVar8);
							if (pUVar18 == null) goto LAB_029f5de8;
							UnityEngine_Transform.SetParent(pUVar18,pUVar9,false);
							pUVar18 = UnityEngine_GameObject.get_transform(__this_00);
							if ((this.ballMesh == null) || (UnityEngine_Mesh.get_bounds(&UStack_d8,this.ballMesh), pUVar18 == null)) goto LAB_029f5de8;
							value_00.z = -UStack_d8.m_Center.z;
							value_00.y = -UStack_d8.m_Center.y;
							value_00.x = -UStack_d8.m_Center.x;
							UnityEngine_Transform.set_localPosition(pUVar18,value_00);
							pUVar10 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
							if (pUVar10 == null) goto LAB_029f5de8;
							UnityEngine_MeshFilter.set_sharedMesh(pUVar10,this.ballMesh);
							pUVar11 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
							if (pUVar11 == null) goto LAB_029f5de8;
							UnityEngine_Renderer.set_sharedMaterial(pUVar11,this.ballMaterial);
							if (this.ballMesh == null) goto LAB_029f5de8;
							UnityEngine_Mesh.get_bounds(&UStack_d8,this.ballMesh);
							if (this.ballMesh == null) goto LAB_029f5de8;
							UnityEngine_Mesh.get_bounds(&UStack_d8,this.ballMesh);
							if (this.ballMesh == null) goto LAB_029f5de8;
							UnityEngine_Mesh.get_bounds(&UStack_d8,this.ballMesh);
							pUVar18 = UnityEngine_GameObject.get_transform(pUVar8);
							if (pUVar18 == null) goto LAB_029f5de8;
							if (UStack_d8.m_Extents.y <= UStack_d8.m_Extents.z) {
								UStack_d8.m_Extents.y = UStack_d8.m_Extents.z;
							}
							if (UStack_d8.m_Extents.x <= UStack_d8.m_Extents.y) {
								UStack_d8.m_Extents.x = UStack_d8.m_Extents.y;
							}
							if (UStack_d8.m_Extents.x <= 0.0001) {
								UStack_d8.m_Extents.x = 0.0001;
							}
							UStack_d8.m_Extents.x = this.radius / UStack_d8.m_Extents.x;
							pIVar16 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
							value_01.z = *(float *)((long)&pIVar16[1].interfaceType + 4) * UStack_d8.m_Extents.x;
							value_01.y = *(float *)&pIVar16[1].interfaceType * UStack_d8.m_Extents.x;
							value_01.x = UStack_d8.m_Extents.x * *(float *)&pIVar16.field_0xc;
							UnityEngine_Transform.set_localScale(pUVar18,value_01);
						}
						pUVar18 = UnityEngine_GameObject.get_transform(pUVar8);
						this._Ball_k__BackingField = pUVar18;
						func_0x02614f88();
						pIVar17 = SunsetCourt_CourtworkLogo_TypeInfo.interfaceOffsets[1].interfaceType;
						if (pIVar17 != null) {
							pUVar12 =  func_0x02614ff8(UnityEngine_Transform___TypeInfo, *(undefined4 *)&pIVar17.namespaze);
							this._Ribbons_k__BackingField = pUVar12;
							func_0x02614f88();
							pIVar17 = SunsetCourt_CourtworkLogo_TypeInfo.interfaceOffsets[1].interfaceType;
							if (pIVar17 != null) {
								pUVar13 =  func_0x02614ff8(UnityEngine_Quaternion___TypeInfo, *(undefined4 *)&pIVar17.namespaze);
								ppUVar19 = &this._RibbonRest_k__BackingField;
								*ppUVar19 = pUVar13;
								func_0x02614f88(ppUVar19,pUVar13);
								uStack_94 = 0;
								pIVar17 = SunsetCourt_CourtworkLogo_TypeInfo.interfaceOffsets[1].interfaceType;
								while (pIVar17 != null) {
									if ((int)*(uint *)&pIVar17.namespaze <= (int)uStack_94) {
										return;
									}
									if (*(uint *)&pIVar17.namespaze <= uStack_94) {
		LAB_029f5e1c:
										ThrowIndexOutOfRangeException();
									}
									uStack_b8 = *(undefined8 *) ((long)&pIVar17.byval_arg + (long)(int)uStack_94 * 0x28 + 8);
									uStack_c0 = *(undefined8 *)((long)&pIVar17.byval_arg + (long)(int)uStack_94 * 0x28);
									uStack_b0 = *(undefined8 *)((long)&pIVar17.this_arg + (long)(int)uStack_94 * 0x28);
									uVar22 = *(undefined8 *)((long)&pIVar17.this_arg + (long)(int)uStack_94 * 0x28 + 8);
									fVar21 = *(float *)(&pIVar17.element_class + (long)(int)uStack_94 * 5);
									uVar1 = *(uint *)((long)&pIVar17.element_class + (long)(int)uStack_94 * 0x28 + 4);
									pSVar14 = System_Int32.ToString((int)&uStack_94);
									pSVar14 = System_String.Concat("Blade",pSVar14);
									pUVar8 =  func_0x02615454(UnityEngine_GameObject_TypeInfo);
									UnityEngine_GameObject.ctor(pUVar8,pSVar14);
									if (pUVar8 == null) break;
									pUVar18 = UnityEngine_GameObject.get_transform(pUVar8);
									pUVar9 = UnityEngine_Component.get_transform(this);
									if (pUVar18 == null) break;
									UnityEngine_Transform.SetParent(pUVar18,pUVar9,false);
									pUVar18 = UnityEngine_GameObject.get_transform(pUVar8);
									if (pUVar18 == null) break;
									auVar3._4_8_ = 0;
									auVar3._0_4_ = fVar21 * this.radius;
									UnityEngine_Transform.set_localPosition(pUVar18,(UnityEngine_Vector3_o)(auVar3 << 0x40));
									UStack_d8.m_Center.x = (float)uVar22 * 0.017453292;
									UStack_d8.m_Center.y = SUB84(uVar22,4) * 0.017453292;
									UStack_d8.m_Center.z = 0.0;
									value_02 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_d8.m_Center);
									pUVar18 = UnityEngine_GameObject.get_transform(pUVar8);
									if (pUVar18 == null) break;
									UnityEngine_Transform.set_localRotation(pUVar18,value_02);
									pUVar10 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar8, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
									SStack_100.r0 = (float)uStack_b8;
									SStack_100.r1 = uStack_b8._4_4_;
									SStack_100.a0 = (float)uStack_c0;
									SStack_100.sweep = uStack_c0._4_4_;
									SStack_100.w = (float)uStack_b0;
									SStack_100.h = uStack_b0._4_4_;
									SStack_100._24_8_ = uVar22;
									SStack_100.z = fVar21;
									SStack_100._36_4_ = uVar1;
									value = SunsetCourt_CourtworkLogo.BladeMesh(&SStack_100,this.radius,method_00);
									if (pUVar10 == null) break;
									UnityEngine_MeshFilter.set_sharedMesh(pUVar10,value);
									pUVar11 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar8, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
									if (pUVar11 == null) break;
									lVar20 = 0x30;
									if ((uVar1 & 1) != 0) {
										lVar20 = 0x38;
									}
									UnityEngine_Renderer.set_sharedMaterial(pUVar11,*(UnityEngine_Material_o **)((long)&this.klass + lVar20));
									uVar1 = uStack_94;
									pUVar12 = this._Ribbons_k__BackingField;
									lVar20 = (long)(int)uStack_94;
									pUVar18 = UnityEngine_GameObject.get_transform(pUVar8);
									if (pUVar12 == null) break;
									if ((uint)pUVar12.Length <= uVar1) goto LAB_029f5e1c;
									pUVar12[lVar20] = pUVar18;
									func_0x02614f88(pUVar12.m_Items + lVar20,pUVar18);
									pUVar13 = *ppUVar19;
									if (pUVar13 == null) break;
									if ((uint)pUVar13.Length <= uStack_94) goto LAB_029f5e1c;
									pUVar13[(int)uStack_94].x = value_02.x;
									pUVar13[(int)uStack_94].y = value_02.y;
									pUVar13[(int)uStack_94].z = value_02.z;
									pUVar13[(int)uStack_94].w = value_02.w;
									uStack_94 = uStack_94 + 1;
									pIVar17 = SunsetCourt_CourtworkLogo_TypeInfo.interfaceOffsets[1].interfaceType;
								}
							}
						}
					}
				}
			}
		}
		LAB_029f5de8:
		ThrowNullReferenceException();
	}

	public void Build()
	{
		uint uVar1;
		int iVar2;
		undefined1 auVar3 [12];
		bool bVar4;
		bool bVar5;
		bool bVar6;
		int index;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Object_o *pUVar8;
		UnityEngine_GameObject_o *pUVar9;
		UnityEngine_Transform_o *pUVar10;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_MeshFilter_o *pUVar11;
		UnityEngine_Renderer_o *pUVar12;
		UnityEngine_Transform_array *pUVar13;
		UnityEngine_Quaternion_array *pUVar14;
		System_String_o *pSVar15;
		UnityEngine_Mesh_o *value;
		long lVar16;
		MethodInfo *method_00;
		Il2CppRuntimeInterfaceOffsetPair *pIVar17;
		Il2CppClass *pIVar18;
		UnityEngine_Quaternion_array **ppUVar19;
		long lVar20;
		float fVar21;
		undefined8 uVar22;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Quaternion_o value_02;
		SunsetCourt_CourtworkLogo_Blade_o SStack_100;
		UnityEngine_Bounds_o UStack_d8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		uint uStack_94;

		uStack_94 = 0;
		uStack_c0._0_4_ = 0.0;
		uStack_c0._4_4_ = 0.0;
		uStack_b8._0_4_ = 0.0;
		uStack_b8._4_4_ = 0.0;
		uStack_b0._0_4_ = 0.0;
		uStack_b0._4_4_ = 0.0;
		pUVar7 = UnityEngine_Component.get_transform(this);
		if (pUVar7 != null) {
			index = UnityEngine_Transform.get_childCount(pUVar7);
			iVar2 = index + -1;
			if (-1 < iVar2) {
				bVar6 = false;
				bVar4 = false;
				do {
					pUVar7 = UnityEngine_Component.get_transform(this);
					if (pUVar7 == null) goto LAB_029f5de8;
					index = index + -1;
					pUVar7 = UnityEngine_Transform.GetChild(pUVar7,index);
					if (pUVar7 == null) goto LAB_029f5de8;
					pUVar8 =  UnityEngine_Component.get_gameObject(pUVar7);
					if (!bVar6) {
						if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar6 = true;
					}
					bVar5 = UnityEngine_Application.get_isPlaying();
					if (bVar5) {
						if (!bVar4) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar4 = true;
						}
						UnityEngine_Object.Destroy(pUVar8);
					}
					else {
						if (!bVar4) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar4 = true;
						}
						UnityEngine_Object.DestroyImmediate(pUVar8);
					}
				} while (0 < index);
			}
			pUVar9 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar9,"Ball");
			if (pUVar9 != null) {
				pUVar7 = UnityEngine_GameObject.get_transform(pUVar9);
				pUVar10 = UnityEngine_Component.get_transform(this);
				if (pUVar7 != null) {
					UnityEngine_Transform.SetParent(pUVar7,pUVar10,false);
					pUVar7 = UnityEngine_GameObject.get_transform(pUVar9);
					if (*(int *)&SunsetCourt_CourtworkLogo_TypeInfo.field_0xdc == 0) {
						func_0x02615088(SunsetCourt_CourtworkLogo_TypeInfo);
					}
					if (pUVar7 != null) {
						UnityEngine_Transform.set_localRotation(pUVar7,* SunsetCourt_CourtworkLogo_TypeInfo.interfaceOffsets);
						pUVar8 = this.ballMesh;
						if ((iVar2 < 0) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
							func_0x02615088();
						}
						bVar6 = UnityEngine_Object.op_Inequality(pUVar8,null);
						if (bVar6) {
							__this_00 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(__this_00,"Mesh");
							if (__this_00 == null) goto LAB_029f5de8;
							pUVar7 = UnityEngine_GameObject.get_transform(__this_00);
							pUVar10 = UnityEngine_GameObject.get_transform(pUVar9);
							if (pUVar7 == null) goto LAB_029f5de8;
							UnityEngine_Transform.SetParent(pUVar7,pUVar10,false);
							pUVar7 = UnityEngine_GameObject.get_transform(__this_00);
							if ((this.ballMesh == null) || (UnityEngine_Mesh.get_bounds(&UStack_d8,this.ballMesh), pUVar7 == null)) goto LAB_029f5de8;
							value_00.z = -UStack_d8.m_Center.z;
							value_00.y = -UStack_d8.m_Center.y;
							value_00.x = -UStack_d8.m_Center.x;
							UnityEngine_Transform.set_localPosition(pUVar7,value_00);
							pUVar11 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
							if (pUVar11 == null) goto LAB_029f5de8;
							UnityEngine_MeshFilter.set_sharedMesh(pUVar11,this.ballMesh);
							pUVar12 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
							if (pUVar12 == null) goto LAB_029f5de8;
							UnityEngine_Renderer.set_sharedMaterial(pUVar12,this.ballMaterial);
							if (this.ballMesh == null) goto LAB_029f5de8;
							UnityEngine_Mesh.get_bounds(&UStack_d8,this.ballMesh);
							if (this.ballMesh == null) goto LAB_029f5de8;
							UnityEngine_Mesh.get_bounds(&UStack_d8,this.ballMesh);
							if (this.ballMesh == null) goto LAB_029f5de8;
							UnityEngine_Mesh.get_bounds(&UStack_d8,this.ballMesh);
							pUVar7 = UnityEngine_GameObject.get_transform(pUVar9);
							if (pUVar7 == null) goto LAB_029f5de8;
							if (UStack_d8.m_Extents.y <= UStack_d8.m_Extents.z) {
								UStack_d8.m_Extents.y = UStack_d8.m_Extents.z;
							}
							if (UStack_d8.m_Extents.x <= UStack_d8.m_Extents.y) {
								UStack_d8.m_Extents.x = UStack_d8.m_Extents.y;
							}
							if (UStack_d8.m_Extents.x <= 0.0001) {
								UStack_d8.m_Extents.x = 0.0001;
							}
							UStack_d8.m_Extents.x = this.radius / UStack_d8.m_Extents.x;
							pIVar17 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
							value_01.z = *(float *)((long)&pIVar17[1].interfaceType + 4) * UStack_d8.m_Extents.x;
							value_01.y = *(float *)&pIVar17[1].interfaceType * UStack_d8.m_Extents.x;
							value_01.x = UStack_d8.m_Extents.x * *(float *)&pIVar17.field_0xc;
							UnityEngine_Transform.set_localScale(pUVar7,value_01);
						}
						pUVar7 = UnityEngine_GameObject.get_transform(pUVar9);
						this._Ball_k__BackingField = pUVar7;
						func_0x02614f88();
						pIVar18 = SunsetCourt_CourtworkLogo_TypeInfo.interfaceOffsets[1].interfaceType;
						if (pIVar18 != null) {
							pUVar13 =  func_0x02614ff8(UnityEngine_Transform___TypeInfo, *(undefined4 *)&pIVar18.namespaze);
							this._Ribbons_k__BackingField = pUVar13;
							func_0x02614f88();
							pIVar18 = SunsetCourt_CourtworkLogo_TypeInfo.interfaceOffsets[1].interfaceType;
							if (pIVar18 != null) {
								pUVar14 =  func_0x02614ff8(UnityEngine_Quaternion___TypeInfo, *(undefined4 *)&pIVar18.namespaze);
								ppUVar19 = &this._RibbonRest_k__BackingField;
								*ppUVar19 = pUVar14;
								func_0x02614f88(ppUVar19,pUVar14);
								uStack_94 = 0;
								pIVar18 = SunsetCourt_CourtworkLogo_TypeInfo.interfaceOffsets[1].interfaceType;
								while (pIVar18 != null) {
									if ((int)*(uint *)&pIVar18.namespaze <= (int)uStack_94) {
										return;
									}
									if (*(uint *)&pIVar18.namespaze <= uStack_94) {
		LAB_029f5e1c:
										ThrowIndexOutOfRangeException();
									}
									uStack_b8 = *(undefined8 *) ((long)&pIVar18.byval_arg + (long)(int)uStack_94 * 0x28 + 8);
									uStack_c0 = *(undefined8 *)((long)&pIVar18.byval_arg + (long)(int)uStack_94 * 0x28);
									uStack_b0 = *(undefined8 *)((long)&pIVar18.this_arg + (long)(int)uStack_94 * 0x28);
									uVar22 = *(undefined8 *)((long)&pIVar18.this_arg + (long)(int)uStack_94 * 0x28 + 8);
									fVar21 = *(float *)(&pIVar18.element_class + (long)(int)uStack_94 * 5);
									uVar1 = *(uint *)((long)&pIVar18.element_class + (long)(int)uStack_94 * 0x28 + 4);
									pSVar15 = System_Int32.ToString((int)&uStack_94);
									pSVar15 = System_String.Concat("Blade",pSVar15);
									pUVar9 =  func_0x02615454(UnityEngine_GameObject_TypeInfo);
									UnityEngine_GameObject.ctor(pUVar9,pSVar15);
									if (pUVar9 == null) break;
									pUVar7 = UnityEngine_GameObject.get_transform(pUVar9);
									pUVar10 = UnityEngine_Component.get_transform(this);
									if (pUVar7 == null) break;
									UnityEngine_Transform.SetParent(pUVar7,pUVar10,false);
									pUVar7 = UnityEngine_GameObject.get_transform(pUVar9);
									if (pUVar7 == null) break;
									auVar3._4_8_ = 0;
									auVar3._0_4_ = fVar21 * this.radius;
									UnityEngine_Transform.set_localPosition(pUVar7,(UnityEngine_Vector3_o)(auVar3 << 0x40));
									UStack_d8.m_Center.x = (float)uVar22 * 0.017453292;
									UStack_d8.m_Center.y = SUB84(uVar22,4) * 0.017453292;
									UStack_d8.m_Center.z = 0.0;
									value_02 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_d8.m_Center);
									pUVar7 = UnityEngine_GameObject.get_transform(pUVar9);
									if (pUVar7 == null) break;
									UnityEngine_Transform.set_localRotation(pUVar7,value_02);
									pUVar11 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar9, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
									SStack_100.r0 = (float)uStack_b8;
									SStack_100.r1 = uStack_b8._4_4_;
									SStack_100.a0 = (float)uStack_c0;
									SStack_100.sweep = uStack_c0._4_4_;
									SStack_100.w = (float)uStack_b0;
									SStack_100.h = uStack_b0._4_4_;
									SStack_100._24_8_ = uVar22;
									SStack_100.z = fVar21;
									SStack_100._36_4_ = uVar1;
									value = SunsetCourt_CourtworkLogo.BladeMesh(&SStack_100,this.radius,method_00);
									if (pUVar11 == null) break;
									UnityEngine_MeshFilter.set_sharedMesh(pUVar11,value);
									pUVar12 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar9, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
									if (pUVar12 == null) break;
									lVar20 = 0x30;
									if ((uVar1 & 1) != 0) {
										lVar20 = 0x38;
									}
									UnityEngine_Renderer.set_sharedMaterial(pUVar12,*(UnityEngine_Material_o **)((long)&this.klass + lVar20));
									uVar1 = uStack_94;
									pUVar13 = this._Ribbons_k__BackingField;
									lVar20 = (long)(int)uStack_94;
									pUVar7 = UnityEngine_GameObject.get_transform(pUVar9);
									if (pUVar13 == null) break;
									if ((uint)pUVar13.Length <= uVar1) goto LAB_029f5e1c;
									pUVar13[lVar20] = pUVar7;
									func_0x02614f88(pUVar13.m_Items + lVar20,pUVar7);
									pUVar14 = *ppUVar19;
									if (pUVar14 == null) break;
									if ((uint)pUVar14.Length <= uStack_94) goto LAB_029f5e1c;
									pUVar14[(int)uStack_94].x = value_02.x;
									pUVar14[(int)uStack_94].y = value_02.y;
									pUVar14[(int)uStack_94].z = value_02.z;
									pUVar14[(int)uStack_94].w = value_02.w;
									uStack_94 = uStack_94 + 1;
									pIVar18 = SunsetCourt_CourtworkLogo_TypeInfo.interfaceOffsets[1].interfaceType;
								}
							}
						}
					}
				}
			}
		}
		LAB_029f5de8:
		ThrowNullReferenceException();
	}

	private void Update()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;
		UnityEngine_Transform_o *pUVar3;
		float fVar4;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Quaternion_o UVar12;
		UnityEngine_Vector3_o UStack_4c;
		float fVar5;
		float fVar6;
		float fVar7;

		if (this.idleSpin != false) {
			if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Application_TypeInfo,method);
			}
			bVar1 = UnityEngine_Application.get_isPlaying();
			if (bVar1) {
				pUVar3 = this._Ball_k__BackingField;
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
				if (bVar1) {
					pUVar3 = this._Ball_k__BackingField;
					if (*(int *)&SunsetCourt_CourtworkLogo_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					pIVar2 = SunsetCourt_CourtworkLogo_TypeInfo.interfaceOffsets;
					fVar9 = *(float *)&pIVar2.interfaceType;
					fVar10 = *(float *)((long)&pIVar2.interfaceType + 4);
					fVar8 = (float)pIVar2.offset;
					fVar11 = *(float *)&pIVar2.field_0xc;
					fVar4 = UnityEngine_Time.get_time();
					fVar4 = (float)func_0x05c33a30(fVar4 * 0.6);
					UStack_4c.x = 0.0;
					UStack_4c.z = 0.0;
					UStack_4c.y = fVar4 * 12.0 * 0.017453292;
					UVar12 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_4c);
					fVar7 = UVar12.w;
					fVar6 = UVar12.z;
					fVar5 = UVar12.y;
					fVar4 = UVar12.x;
					UVar12.w = ((fVar11 * fVar7 - fVar9 * fVar4) - fVar10 * fVar5) - fVar8 * fVar6;
					UVar12.z = (fVar9 * fVar5 + fVar11 * fVar6 + fVar8 * fVar7) - fVar10 * fVar4;
					UVar12.y = (fVar8 * fVar4 + fVar11 * fVar5 + fVar10 * fVar7) - fVar9 * fVar6;
					UVar12.x = (fVar10 * fVar6 + fVar11 * fVar4 + fVar9 * fVar7) - fVar8 * fVar5;
					UnityEngine_Transform.set_localRotation(pUVar3,UVar12);
				}
			}
		}
		return;
	}

	private static Mesh BladeMesh(CourtworkLogo.Blade s, float R)
	{
		float *pfVar1;
		bool bVar2;
		ulonglong uVar3;
		float fVar4;
		UnityEngine_Vector3_array *value;
		UnityEngine_Vector3_array *value_00;
		System_Collections_Generic_List_int__o *this;
		UnityEngine_Object_o *__this_00;
		MethodInfo *in_x6;
		ulong uVar5;
		ulong uVar6;
		Il2CppRuntimeInterfaceOffsetPair *pIVar7;
		int iVar8;
		ulong uVar9;
		ulong uVar10;
		ulong uVar11;
		long lVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		undefined4 uVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		undefined1 auVar24 [16];
		undefined1 auVar25 [16];
		int iVar26;
		undefined4 uVar27;
		float fStack_a8;
		float fStack_a4;

		value = func_0x02614ff8(UnityEngine_Vector3___TypeInfo,0x248);
		if (value != null) {
			value_00 =  func_0x02614ff8(UnityEngine_Vector3_.TypeInfo,(int)value.Length);
			this =  func_0x02615454(System_Collections_Generic_List<int>_TypeInfo);
			System_Collections_Generic_List<int>.ctor(this,Method_System_Collections_Generic_List<int>__ctor__);
			bVar2 = false;
			lVar12 = 0;
			iVar8 = 0;
			uVar9 = 7;
			fVar21 = s.h * R * 0.5;
			do {
				fVar20 = (float)iVar8 / 72.0;
				func_0x05c33a10((s.a0 + fVar20 * s.sweep) * 0.017453292,&fStack_a4,&fStack_a8);
				fVar4 = fStack_a4;
				fVar19 = fStack_a8;
				fVar23 = s.r0;
				fVar18 = s.r1;
				fVar14 = 0.0;
				if ((0.0 <= fVar20) && (fVar14 = fVar20, 1.0 < fVar20)) {
					fVar14 = 1.0;
				}
				fVar22 = s.w;
				fVar20 = (float)func_0x05c33a90(fVar20,0x3f4ccccd);
				fVar13 = (float)func_0x05c33a30(fVar20 * 3.1415927);
				fVar20 = 0.0;
				if (0.0 <= fVar13) {
					fVar20 = fVar13;
				}
				fVar20 = (float)func_0x05c33a90(fVar20,0x3f400000);
				uVar5 = (ulong)(uint)value.Length;
				if (uVar5 <= uVar9 - 7) {
		code_r0x029f5520:
					ThrowIndexOutOfRangeException();
				}
				uVar10 = uVar9 - 6;
				fVar20 = fVar20 * fVar22 * R * 0.5;
				fVar14 = (fVar23 + (fVar18 - fVar23) * fVar14) * R;
				fVar18 = fVar14 + fVar20;
				fVar23 = fVar19 * fVar18 + 0.0;
				fVar13 = fVar4 * fVar18 + 0.0;
				fVar22 = fVar18 * 0.0 - fVar21;
				*(float *)((long)&value[0].x + lVar12) = fVar23;
				*(float *)((long)&value[0].y + lVar12) = fVar13;
				*(float *)((long)&value[0].z + lVar12) = fVar22;
				if (uVar5 <= uVar10) goto code_r0x029f5520;
				fVar14 = fVar14 - fVar20;
				fVar20 = fVar19 * fVar14 + 0.0;
				fVar15 = fVar4 * fVar14 + 0.0;
				fVar16 = fVar14 * 0.0 - fVar21;
				*(float *)((long)&value[1].x + lVar12) = fVar20;
				*(float *)((long)&value[1].y + lVar12) = fVar15;
				*(float *)((long)&value[1].z + lVar12) = fVar16;
				if (value_00 == null) break;
				uVar5 = (ulong)(uint)value_00.Length;
				if (uVar5 <= uVar10) goto code_r0x029f5520;
				pIVar7 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				uVar17 = *(undefined4 *)((long)&pIVar7[5].interfaceType + 4);
				iVar26 = pIVar7[5].offset;
				uVar27 = *(undefined4 *)&pIVar7[5].field_0xc;
				*(undefined4 *)((long)&value_00[1].z + lVar12) = uVar27;
				*(undefined4 *)((long)&value_00[1].x + lVar12) = uVar17;
				*(int *)((long)&value_00[1].y + lVar12) = iVar26;
				if (uVar5 <= uVar9 - 7) goto code_r0x029f5520;
				*(undefined4 *)((long)&value_00[0].x + lVar12) = uVar17;
				*(int *)((long)&value_00[0].y + lVar12) = iVar26;
				*(undefined4 *)((long)&value_00[0].z + lVar12) = uVar27;
				if ((ulong)(uint)value.Length <= uVar9 - 5) goto code_r0x029f5520;
				fVar18 = fVar21 + fVar18 * 0.0;
				uVar3 = value.Length;
				uVar5 = uVar9 - 4;
				pfVar1 = (float *)((long)&value[2].z + lVar12);
				pfVar1[-2] = fVar23;
				pfVar1[-1] = fVar13;
				*pfVar1 = fVar18;
				if ((uint)uVar3 <= uVar5) goto code_r0x029f5520;
				fVar14 = fVar21 + fVar14 * 0.0;
				pfVar1[1] = fVar20;
				pfVar1[2] = fVar15;
				pfVar1[3] = fVar14;
				if ((uint)value_00.Length <= uVar5) goto code_r0x029f5520;
				auVar25 = ZEXT416((uint)UnityEngine_Vector3_TypeInfo.interfaceOffsets[4].offset);
				uVar11 = *(ulong *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[4].field_0xc;
				auVar24 = NEON_ext(auVar25,auVar25,4,1);
				*(ulong *)((long)&value_00[3].y + lVar12) = uVar11;
				auVar25._8_8_ = 0;
				auVar25._0_8_ = uVar11;
				auVar25 = NEON_ext(auVar24,auVar25,0xc,1);
				auVar24._0_12_ = auVar25._0_12_;
				auVar24._12_4_ = auVar25._0_4_;
				*(long *)((long)&value_00[2].z + lVar12) = auVar24._8_8_;
				*(long *)((long)&value_00[2].x + lVar12) = auVar25._0_8_;
				if ((ulong)(uint)value.Length <= uVar9 - 3) goto code_r0x029f5520;
				uVar3 = value.Length;
				uVar11 = uVar9 - 2;
				*(float *)((long)&value[4].x + lVar12) = fVar23;
				*(float *)((long)&value[4].y + lVar12) = fVar13;
				*(float *)((long)&value[4].z + lVar12) = fVar22;
				if ((uint)uVar3 <= uVar11) goto code_r0x029f5520;
				*(float *)((long)&value[5].x + lVar12) = fVar23;
				*(float *)((long)&value[5].y + lVar12) = fVar13;
				*(float *)((long)&value[5].z + lVar12) = fVar18;
				if ((uint)value_00.Length <= uVar11) goto code_r0x029f5520;
				uVar3 = value_00.Length;
				*(float *)((long)&value_00[5].x + lVar12) = fVar19;
				*(float *)((long)&value_00[5].y + lVar12) = fVar4;
				*(undefined4 *)((long)&value_00[5].z + lVar12) = 0;
				if ((ulong)(uint)uVar3 <= uVar9 - 3) goto code_r0x029f5520;
				*(float *)((long)&value_00[4].x + lVar12) = fVar19;
				*(float *)((long)&value_00[4].y + lVar12) = fVar4;
				*(undefined4 *)((long)&value_00[4].z + lVar12) = 0;
				uVar6 = (ulong)(uint)value.Length;
				if (uVar6 <= uVar9 - 1) goto code_r0x029f5520;
				*(float *)((long)&value[6].x + lVar12) = fVar20;
				*(float *)((long)&value[6].y + lVar12) = fVar15;
				*(float *)((long)&value[6].z + lVar12) = fVar16;
				if (uVar6 <= uVar9) goto code_r0x029f5520;
				*(float *)((long)&value[7].x + lVar12) = fVar20;
				*(float *)((long)&value[7].y + lVar12) = fVar15;
				*(float *)((long)&value[7].z + lVar12) = fVar14;
				if ((uint)value_00.Length <= uVar9) goto code_r0x029f5520;
				uVar3 = value_00.Length;
				*(undefined4 *)((long)&value_00[7].z + lVar12) = 0x80000000;
				*(float *)((long)&value_00[7].x + lVar12) = -fVar19;
				*(float *)((long)&value_00[7].y + lVar12) = -fVar4;
				if ((ulong)(uint)uVar3 <= uVar9 - 1) goto code_r0x029f5520;
				*(float *)((long)&value_00[6].x + lVar12) = -fVar19;
				*(float *)((long)&value_00[6].y + lVar12) = -fVar4;
				*(undefined4 *)((long)&value_00[6].z + lVar12) = 0x80000000;
				if (uVar9 == 0x247) goto code_r0x029f5474;
				fVar19 = s.sweep;
				if (!bVar2) {
					if (*(int *)&SunsetCourt_CourtworkLogo_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar2 = true;
				}
				iVar26 = (int)uVar9;
				SunsetCourt_CourtworkLogo.Quad(this,iVar26 + -7,(int)uVar10,iVar26 + 1,iVar26 + 2,0.0 < fVar19,in_x6);
				SunsetCourt_CourtworkLogo.Quad(this,iVar26 + -5,(int)uVar5,iVar26 + 3,iVar26 + 4,fVar19 <= 0.0,in_x6);
				SunsetCourt_CourtworkLogo.Quad(this,iVar26 + -3,(int)uVar11,iVar26 + 5,iVar26 + 6,fVar19 <= 0.0,in_x6);
				uVar9 = uVar9 + 8;
				SunsetCourt_CourtworkLogo.Quad(this,iVar26 + -1,iVar26,iVar26 + 7,(int)uVar9,0.0 < fVar19,in_x6);
				lVar12 = lVar12 + 0x60;
				iVar8 = iVar8 + 1;
			} while( true );
		}
		code_r0x029f5524:
		ThrowNullReferenceException();
		code_r0x029f5474:
		__this_00 = func_0x02615454(UnityEngine_Mesh_TypeInfo);
		UnityEngine_Mesh.ctor(__this_00);
		if (__this_00 != null) {
			UnityEngine_Object.set_name(__this_00,"LogoBlade");
			UnityEngine_Mesh.set_vertices(__this_00,value);
			UnityEngine_Mesh.set_normals(__this_00,value_00);
			UnityEngine_Mesh.SetTriangles(__this_00,this,0);
			UnityEngine_Mesh.RecalculateBounds(__this_00);
			return __this_00;
		}
		goto code_r0x029f5524;
	}

	private static void Quad(List<int> t, int a0, int a1, int b0, int b1, bool flip)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		System_Int32_array *pSVar3;
		long lVar4;

		pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
		if (!flip) {
			if (t == null) goto LAB_029f64b4;
			pSVar3 = t._items;
			t._version = t._version + 1;
			if (pSVar3 == null) goto LAB_029f64b4;
			uVar1 = t._size;
			if (uVar1 < (uint)pSVar3.Length) {
				t._size = uVar1 + 1;
				if ((uint)pSVar3.Length <= uVar1) goto LAB_029f64b8;
				pSVar3[(int)uVar1] = a0;
			}
			else {
				System_Collections_Generic_List<int>.AddWithResize(t,a0,*(MethodInfo_34DA930 **)(*(long *)(pMVar2 + 0x38) + 0x58));
			}
			pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
			pSVar3 = t._items;
			t._version = t._version + 1;
			if (pSVar3 == null) goto LAB_029f64b4;
			uVar1 = t._size;
			if (uVar1 < (uint)pSVar3.Length) {
				t._size = uVar1 + 1;
				if ((uint)pSVar3.Length <= uVar1) goto LAB_029f64b8;
				pSVar3[(int)uVar1] = b0;
			}
			else {
				System_Collections_Generic_List<int>.AddWithResize(t,b0,*(MethodInfo_34DA930 **)(*(long *)(pMVar2 + 0x38) + 0x58));
			}
			pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
			pSVar3 = t._items;
			t._version = t._version + 1;
			if (pSVar3 == null) goto LAB_029f64b4;
			uVar1 = t._size;
			if (uVar1 < (uint)pSVar3.Length) {
				t._size = uVar1 + 1;
				if ((uint)pSVar3.Length <= uVar1) goto LAB_029f64b8;
				pSVar3[(int)uVar1] = a1;
			}
			else {
				System_Collections_Generic_List<int>.AddWithResize(t,a1,*(MethodInfo_34DA930 **)(*(long *)(pMVar2 + 0x38) + 0x58));
			}
			pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
			pSVar3 = t._items;
			t._version = t._version + 1;
			if (pSVar3 == null) goto LAB_029f64b4;
			uVar1 = t._size;
			if (uVar1 < (uint)pSVar3.Length) {
				t._size = uVar1 + 1;
				if ((uint)pSVar3.Length <= uVar1) goto LAB_029f64b8;
				pSVar3[(int)uVar1] = a1;
			}
			else {
				System_Collections_Generic_List<int>.AddWithResize(t,a1,*(MethodInfo_34DA930 **)(*(long *)(pMVar2 + 0x38) + 0x58));
			}
			pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
			pSVar3 = t._items;
			t._version = t._version + 1;
			if (pSVar3 == null) goto LAB_029f64b4;
			uVar1 = t._size;
			if (uVar1 < (uint)pSVar3.Length) {
				t._size = uVar1 + 1;
				if ((uint)pSVar3.Length <= uVar1) goto LAB_029f64b8;
				pSVar3[(int)uVar1] = b0;
			}
			else {
				System_Collections_Generic_List<int>.AddWithResize(t,b0,*(MethodInfo_34DA930 **)(*(long *)(pMVar2 + 0x38) + 0x58));
			}
			pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
			pSVar3 = t._items;
			t._version = t._version + 1;
			if (pSVar3 == null) goto LAB_029f64b4;
			uVar1 = t._size;
			if (uVar1 < (uint)pSVar3.Length) {
				t._size = uVar1 + 1;
				if (uVar1 < (uint)pSVar3.Length) {
					pSVar3[(int)uVar1] = b1;
					return;
				}
				goto LAB_029f64b8;
			}
			lVar4 = *(long *)(pMVar2 + 0x38);
			b0 = b1;
		LAB_029f649c:
			uVar1 = t._size;
			FUN_035da994(t,uVar1 + 1,*(undefined8 *)(*(long *)(*(long *)(lVar4 + 0x58) + 0x38) + 0x60));
			pSVar3 = t._items;
			t._size = uVar1 + 1;
			pSVar3[(int)uVar1] = b0;
			return;
		}
		if (t != null) {
			pSVar3 = t._items;
			t._version = t._version + 1;
			if (pSVar3 == null) goto LAB_029f64b4;
			uVar1 = t._size;
			if (uVar1 < (uint)pSVar3.Length) {
				t._size = uVar1 + 1;
				if ((uint)pSVar3.Length <= uVar1) goto LAB_029f64b8;
				pSVar3[(int)uVar1] = a0;
			}
			else {
				System_Collections_Generic_List<int>.AddWithResize(t,a0,*(MethodInfo_34DA930 **)(*(long *)(pMVar2 + 0x38) + 0x58));
			}
			pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
			pSVar3 = t._items;
			t._version = t._version + 1;
			if (pSVar3 == null) goto LAB_029f64b4;
			uVar1 = t._size;
			if (uVar1 < (uint)pSVar3.Length) {
				t._size = uVar1 + 1;
				if ((uint)pSVar3.Length <= uVar1) goto LAB_029f64b8;
				pSVar3[(int)uVar1] = a1;
			}
			else {
				System_Collections_Generic_List<int>.AddWithResize(t,a1,*(MethodInfo_34DA930 **)(*(long *)(pMVar2 + 0x38) + 0x58));
			}
			pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
			pSVar3 = t._items;
			t._version = t._version + 1;
			if (pSVar3 == null) goto LAB_029f64b4;
			uVar1 = t._size;
			if (uVar1 < (uint)pSVar3.Length) {
				t._size = uVar1 + 1;
				if ((uint)pSVar3.Length <= uVar1) goto LAB_029f64b8;
				pSVar3[(int)uVar1] = b0;
			}
			else {
				System_Collections_Generic_List<int>.AddWithResize(t,b0,*(MethodInfo_34DA930 **)(*(long *)(pMVar2 + 0x38) + 0x58));
			}
			pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
			pSVar3 = t._items;
			t._version = t._version + 1;
			if (pSVar3 == null) goto LAB_029f64b4;
			uVar1 = t._size;
			if (uVar1 < (uint)pSVar3.Length) {
				t._size = uVar1 + 1;
				if ((uint)pSVar3.Length <= uVar1) goto LAB_029f64b8;
				pSVar3[(int)uVar1] = a1;
			}
			else {
				System_Collections_Generic_List<int>.AddWithResize(t,a1,*(MethodInfo_34DA930 **)(*(long *)(pMVar2 + 0x38) + 0x58));
			}
			pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
			pSVar3 = t._items;
			t._version = t._version + 1;
			if (pSVar3 == null) goto LAB_029f64b4;
			uVar1 = t._size;
			if (uVar1 < (uint)pSVar3.Length) {
				t._size = uVar1 + 1;
				if ((uint)pSVar3.Length <= uVar1) goto LAB_029f64b8;
				pSVar3[(int)uVar1] = b1;
			}
			else {
				System_Collections_Generic_List<int>.AddWithResize(t,b1,*(MethodInfo_34DA930 **)(*(long *)(pMVar2 + 0x38) + 0x58));
			}
			pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
			pSVar3 = t._items;
			t._version = t._version + 1;
			if (pSVar3 != null) {
				uVar1 = t._size;
				if (uVar1 < (uint)pSVar3.Length) {
					t._size = uVar1 + 1;
					if (uVar1 < (uint)pSVar3.Length) {
						pSVar3[(int)uVar1] = b0;
						return;
					}
		LAB_029f64b8:
					ThrowIndexOutOfRangeException();
				}
				lVar4 = *(long *)(pMVar2 + 0x38);
				goto LAB_029f649c;
			}
		}
		LAB_029f64b4:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.radius = 0.5;
		this.idleSpin = true;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		uint uVar1;
		SunsetCourt_CourtworkLogo_c *pSVar2;
		Il2CppClass *pIVar3;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;
		UnityEngine_Quaternion_o UVar5;
		UnityEngine_Vector3_o UStack_30;

		UStack_30.x = 0.31415927;
		UStack_30.y = -0.55850536;
		UStack_30.z = 0.6632251;
		UVar5 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_30);
		pIVar4 = SunsetCourt_CourtworkLogo_TypeInfo.interfaceOffsets;
		*(float *)&pIVar4.interfaceType = UVar5.x;
		*(float *)((long)&pIVar4.interfaceType + 4) = UVar5.y;
		pIVar3 = SunsetCourt_CourtworkLogo_Blade___TypeInfo;
		pIVar4.offset = (int)UVar5.z;
		*(float *)&pIVar4.field_0xc = UVar5.w;
		pIVar3 = func_0x02614ff8(pIVar3,5);
		if (pIVar3 != null) {
			uVar1 = *(uint *)&pIVar3.namespaze;
			if (uVar1 != 0) {
				*(undefined8 *)&(pIVar3.byval_arg).bits = 0x3fbae1483f947ae1;
				(pIVar3.byval_arg).data = (void *)0xc36e000043440000;
				*(undefined8 *)&(pIVar3.this_arg).bits = 0xc1b0000041600000;
				(pIVar3.this_arg).data = (void *)0x3d8f5c293e99999a;
				pIVar3.element_class = 0x3ca3d70a;
				if (uVar1 != 1) {
					*(undefined4 *)&pIVar3.field_0x68 = 0xbd23d70a;
					pIVar3.field_0x6c = 1;
					*(undefined8 *)&pIVar3.field_0x50 = 0x3fa666663f8ccccd;
					pIVar3.castClass = 0xc34d0000433e0000;
					*(undefined8 *)&pIVar3.field_0x60 = 0xc190000041400000;
					*(undefined8 *)&pIVar3.field_0x58 = 0x3d99999a3e19999a;
					*(undefined2 *)&pIVar3.field_0x6d = 0;
					pIVar3.field_0x6f = 0;
					if (2 < uVar1) {
						*(undefined8 *)&pIVar3.field_0x90 = 0;
						*(undefined8 *)&pIVar3.field_0x78 = 0x3fd47ae13fc66666;
						*(undefined8 *)&pIVar3.field_0x70 = 0xc280000043000000;
						*(undefined8 *)&pIVar3.field_0x88 = 0xc120000041000000;
						*(undefined8 *)&pIVar3.field_0x80 = 0x3d75c28f3e051eb8;
						if (uVar1 != 3) {
							pIVar3.static_fields = (void *)0x3fb333333f8f5c29;
							pIVar3.interfaceOffsets = (Il2CppRuntimeInterfaceOffsetPair *)0xc3300000c2000000;
							pIVar3.typeHierarchy = (Il2CppClass **)0x41b00000c1800000;
							pIVar3.rgctx_data = (void *)0x3d8f5c293e851eb8;
							*(undefined8 *)&pIVar3.field_0xb8 = 0x3ca3d70a;
							if (4 < uVar1) {
								*(undefined2 *)((long)&pIVar3.cctor_finished_or_no_cctor + 1) = 0;
								*(undefined4 *)&pIVar3.field_0xe0 = 0xbd4ccccd;
								*(undefined1 *)&pIVar3.cctor_finished_or_no_cctor = 1;
								*(undefined8 *)&pIVar3.field_0xc8 = 0x3f9c28f63f88f5c3;
								*(undefined8 *)&pIVar3.field_0xc0 = 0xc3160000c1c00000;
								*(undefined8 *)&pIVar3.field_0xd8 = 0x41900000c1500000;
								*(undefined8 *)&pIVar3.field_0xd0 = 0x3d99999a3df5c28f;
								*(undefined1 *)((long)&pIVar3.cctor_finished_or_no_cctor + 3) = 0;
								pSVar2 = SunsetCourt_CourtworkLogo_TypeInfo;
								SunsetCourt_CourtworkLogo_TypeInfo.interfaceOffsets[1].interfaceType = pIVar3;
								func_0x02614f88(pSVar2.interfaceOffsets + 1);
								return;
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

